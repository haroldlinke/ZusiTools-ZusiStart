// ZusiSim.cs - Version: 8.8.7-osm.250 (2027-01-01) - Zug starten, sobald Zusi seinen Startbildschirm geschlossen hat und sein Hauptfenster antwortet
// ZusiSim.cs - Version: 8.8.7-osm.249 (2027-01-01) - wieder feste Wartezeit (Zusi stuerzt bei zu fruehem Zugstart ab), waehrenddessen die Fenster von Zusi protokollieren
// ZusiSim.cs - Version: 8.8.7-osm.220 (2026-12-29) - Abfrage, ob Zusi gerade gestartet wird (Issue 78)
// ZusiSim.cs - Version: 8.8.7-osm.218 (2026-12-29) - Fehler abfangen und melden, statt ZusiStart zu beenden (Issue 76)
// ZusiSim.cs - Version: 8.8.7-osm.181 (2026-12-21) - Zusi lief schon (von Zusi aus gestartet): Prozessende ueberwachen, damit der naechste Zugstart Zusi neu startet
using IpcCommLib;
using log4net;
using Sovoma;
using System;
using System.Collections.Generic; // 8.8.7-osm.249
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text; // 8.8.7-osm.249
using System.Threading;
using System.Threading.Tasks;
using ZusiStart.Data; // 8.8.7-osm.218
using ZusiStart.Miscellaneous;

namespace ZusiStart.Connection
{
    class ZusiSim
    {
        private const string _ZusiProcessName = "ZusiSim.64";
        // Vor Ablauf dieser Zeit darf kein Zugstart zu Zusi: Nach 2,7 s stuerzte Zusi 3.5.15.21 mit einer Zugriffsverletzung ab, // 8.8.7-osm.249
        // obwohl es schon Verbindungen annahm und ein Fenster hatte (01.01.2027) // 8.8.7-osm.249
        private static readonly TimeSpan WarteHoechstens = TimeSpan.FromSeconds(12); // 8.8.7-osm.249
        private static readonly TimeSpan WarteNachHauptfenster = TimeSpan.FromSeconds(2); // Reserve; das Hauptfenster kommt nach etwa 3,7 s // 8.8.7-osm.250
        private static readonly TimeSpan WarteNachStartbildschirm = TimeSpan.FromSeconds(5); // 8.8.7-osm.250
        private static readonly TimeSpan WarteAllerhoechstens = TimeSpan.FromSeconds(60); // 8.8.7-osm.250
        private const string StartbildschirmKlasse = "TFormIntro"; // in dieser Zeit stuerzt Zusi bei einem Zugstart ab // 8.8.7-osm.250
        private const string HauptfensterKlasse = "TFormSimHauptfenster"; // 8.8.7-osm.250

        //const int SW_HIDE = 0;
        //const int SW_SHOWNORMAL = 1;
        //const int SW_SHOWMINIMIZED = 2;
        const int SW_MAXIMIZE = 3;
        //const int SW_SHOWMAXIMIZED = 3;
        //const int SW_SHOWNOACTIVATE = 4;
        //const int SW_SHOW = 5;
        const int SW_MINIMIZE = 6;
        //const int SW_SHOWMINNOACTIVE = 7;
        //const int SW_SHOWNA = 8;
        const int SW_RESTORE = 9;
        //const int SW_SHOWDEFAULT = 10;
        //const int SW_FORCEMINIMIZE = 11;

        class NativeMethods
        {
            [DllImport("User32.dll")]
            public static extern bool BringWindowToTop(IntPtr hWnd);

            [DllImport("User32.dll")]
            public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

            public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam); // 8.8.7-osm.249

            [DllImport("User32.dll")] // 8.8.7-osm.249
            public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam); // 8.8.7-osm.249

            [DllImport("User32.dll")] // 8.8.7-osm.249
            public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId); // 8.8.7-osm.249

            [DllImport("User32.dll")] // 8.8.7-osm.249
            public static extern bool IsWindowVisible(IntPtr hWnd); // 8.8.7-osm.249

            [DllImport("User32.dll", CharSet = CharSet.Unicode)] // 8.8.7-osm.249
            public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount); // 8.8.7-osm.249

            [DllImport("User32.dll")] // 8.8.7-osm.250
            private static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, uint flags, uint timeoutMs, out IntPtr ergebnis); // 8.8.7-osm.250

            // leere Nachricht: kommt erst zurueck, wenn das Programm seine Fenster wieder bedient // 8.8.7-osm.250
            public static bool Antwortet(IntPtr hWnd) => SendMessageTimeout(hWnd, 0 /* WM_NULL */, IntPtr.Zero, IntPtr.Zero, 2 /* SMTO_ABORTIFHUNG */, 500, out _) != IntPtr.Zero; // 8.8.7-osm.250
        }

        private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private static readonly Lazy<ZusiSim> _instance = new(() => new ZusiSim());

        private readonly Simulator _sim = new(SimulatorState.Minimized);
        //private bool _pendingStart; // 8.8.7-osm.220
        private volatile bool _pendingStart; // 8.8.7-osm.220
        private readonly ThreadSafeVar<Process> _zusi = new();
        private bool _vorhandenerProzess; // 8.8.7-osm.181: Zusi lief schon, nicht von ZusiStart gestartet

        //---------------------------------------------------------------------
        public static ZusiSim Instance => _instance.Value;
        public static bool CanStart => Instance._sim.CanStart;
        public static bool StartLaeuft => Instance._pendingStart; // 8.8.7-osm.220
        //public static bool IsStarted => Instance._zusi.Value != null; // 8.8.7-osm.181
        public static bool IsStarted => Instance.IsStarted_impl(); // 8.8.7-osm.181

        //---------------------------------------------------------------------
        public static event EventHandler Started;
        public static event EventHandler Terminated;

        //---------------------------------------------------------------------
        private ZusiSim()
        {
            _sim.Finished += Sim_Finished;
        }

        //---------------------------------------------------------------------
        // 8.8.7-osm.181: Ein gemerkter Zusi-Prozess, der inzwischen beendet ist, zaehlt nicht als gestartet
        private bool IsStarted_impl()
        {
            Process zusi = _zusi.Value;
            if (zusi == null)
            {
                return false;
            }
            try
            {
                if (!zusi.HasExited)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                _log.Debug($"Zusi-Prozess: HasExited nicht abfragbar ({ex.Message})");
                return true;
            }
            _log.Info("Zusi-Prozess ist bereits beendet - Zusi wird neu gestartet");
            _zusi.Value = null;
            return false;
        }

        //---------------------------------------------------------------------
        private void Sim_Finished(object sender, BackgroundProcessFinishedEventArgs e)
        {
            _zusi.Value = null;
            Terminated?.Invoke(this, EventArgs.Empty);
        }

        //---------------------------------------------------------------------
        private void Maximize_impl(bool bringToTop)
        {
            if (_zusi.Value != null)
            {
                _zusi.Value.Refresh(); // Zusi kann sein Fenster seit dem Start gewechselt haben // 8.8.7-osm.248
                NativeMethods.ShowWindow(_zusi.Value.MainWindowHandle, SW_MAXIMIZE);
                if (bringToTop)
                {
                    NativeMethods.BringWindowToTop(_zusi.Value.MainWindowHandle);
                }
            }
        }

        //---------------------------------------------------------------------
        private void Minimize_impl()
        {
            if (_zusi.Value != null)
            {
                NativeMethods.ShowWindow(_zusi.Value.MainWindowHandle, SW_MINIMIZE);
            }
        }

        //---------------------------------------------------------------------
        private void Quit_impl()
        {
            if (_zusi.Value != null)
            {
                if (_zusi.Value.CloseMainWindow())
                {
                    _zusi.Value.Close();
                }
                else
                {
                    _zusi.Value.Kill();
                }

                _log.Debug("Zusi has been terminated");
                Terminated?.Invoke(this, EventArgs.Empty);
            }
        }

        //---------------------------------------------------------------------
        private void Restore_impl(bool bringToTop)
        {
            if (_zusi.Value != null)
            {
                _zusi.Value.Refresh(); // Zusi kann sein Fenster seit dem Start gewechselt haben // 8.8.7-osm.248
                NativeMethods.ShowWindow(_zusi.Value.MainWindowHandle, SW_RESTORE);
                if (bringToTop)
                {
                    NativeMethods.BringWindowToTop(_zusi.Value.MainWindowHandle);
                }
            }
        }

        //---------------------------------------------------------------------
        private void Start_impl(string trainFile)
        {
            StartZusiAsync(trainFile);
            _log.Debug("starting Zusi has been requested");
        }

        //---------------------------------------------------------------------
        private async void StartZusiAsync(string trainFile)
        {
            if (!_pendingStart)
            {
                _pendingStart = true;
                //_zusi.Value = await Task.Run(() => RunZusi(trainFile)); // 8.8.7-osm.218
                //_pendingStart = false; // 8.8.7-osm.218
                try // 8.8.7-osm.218
                { // 8.8.7-osm.218
                    _zusi.Value = await Task.Run(() => RunZusi(trainFile)); // 8.8.7-osm.218
                } // 8.8.7-osm.218
                catch (Exception ex) // 8.8.7-osm.218
                { // 8.8.7-osm.218
                    _zusi.Value = null; // 8.8.7-osm.218
                    _pendingStart = false; // vor dem Ereignis, damit der offene Zugstart verworfen wird // 8.8.7-osm.220
                    Meldung.Zeige(LocalizationManager.Translate("Zusi konnte nicht gestartet werden."), ex); // 8.8.7-osm.218
                    Terminated?.Invoke(this, EventArgs.Empty); // Hauptfenster wieder zeigen // 8.8.7-osm.218
                    return; // 8.8.7-osm.218
                } // 8.8.7-osm.218
                finally // 8.8.7-osm.218
                { // 8.8.7-osm.218
                    _pendingStart = false; // 8.8.7-osm.218
                } // 8.8.7-osm.218
                _log.Debug("Zusi has been started");
                Started?.Invoke(this, EventArgs.Empty);

                //await Task.Run(() => _sim.WaitFor()); // 8.8.7-osm.181
                Process zusi = _zusi.Value; // 8.8.7-osm.181
                if (_vorhandenerProzess && zusi != null) // 8.8.7-osm.181: Zusi lief schon (z. B. ZusiStart von Zusi aus gestartet)
                {
                    _log.Info($"Zusi lief bereits (Prozess {zusi.Id}) - Ende des Prozesses wird ueberwacht"); // 8.8.7-osm.181
                    try // 8.8.7-osm.181
                    {
                        await zusi.WaitForExitAsync(); // 8.8.7-osm.181
                    }
                    catch (Exception ex) // 8.8.7-osm.181
                    {
                        _log.Error("Zusi-Prozess kann nicht ueberwacht werden", ex); // 8.8.7-osm.181
                        return; // 8.8.7-osm.181: IsStarted prueft dann HasExited
                    }
                    _log.Debug("vorhandener Zusi-Prozess wurde beendet"); // 8.8.7-osm.181
                    if (_zusi.Value == zusi) // 8.8.7-osm.181
                    {
                        _zusi.Value = null; // 8.8.7-osm.181
                        Terminated?.Invoke(this, EventArgs.Empty); // 8.8.7-osm.181
                    }
                }
                else // 8.8.7-osm.181
                {
                    //await Task.Run(() => _sim.WaitFor()); // 8.8.7-osm.181 // 8.8.7-osm.218
                    try // 8.8.7-osm.218
                    { // 8.8.7-osm.218
                        await Task.Run(() => _sim.WaitFor()); // 8.8.7-osm.181 // 8.8.7-osm.218
                    } // 8.8.7-osm.218
                    catch (Exception ex) // 8.8.7-osm.218
                    { // 8.8.7-osm.218
                        _log.Error("Ende von Zusi kann nicht ueberwacht werden", ex); // IsStarted prueft dann HasExited // 8.8.7-osm.218
                    } // 8.8.7-osm.218
                }
            }
        }

        //--------------------------------------------------------------------- // 8.8.7-osm.249
        // Wartet, bis Zusi einen Zugstart annimmt, hoechstens so lange wie frueher immer. Die Fenster stehen zur Kontrolle im Log. // 8.8.7-osm.250
        private static void WarteAufHauptfenster() // 8.8.7-osm.250
        { // 8.8.7-osm.250
            var uhr = Stopwatch.StartNew(); // 8.8.7-osm.250
            var hauptfensterDa = new Stopwatch(); // 8.8.7-osm.250
            string vorher = null; // 8.8.7-osm.250
            TimeSpan frist = WarteHoechstens; // 8.8.7-osm.250
            while (uhr.Elapsed < frist) // 8.8.7-osm.250
            { // 8.8.7-osm.250
                var fenster = Fenster(); // 8.8.7-osm.250
                string text = fenster.Count == 0 ? "keine" : string.Join(", ", fenster.ConvertAll(f => f.Klasse)); // 8.8.7-osm.250
                if (text != vorher) // 8.8.7-osm.250
                    _log.Info($"Zusi-Start nach {uhr.ElapsedMilliseconds} ms, Fenster: {text}"); // 8.8.7-osm.250
                vorher = text; // 8.8.7-osm.250

                bool startbildschirm = fenster.Exists(f => f.Klasse == StartbildschirmKlasse); // 8.8.7-osm.250
                IntPtr hauptfenster = fenster.Find(f => f.Klasse == HauptfensterKlasse).Fenster; // 8.8.7-osm.250
                // langsamer Rechner: Zusi faehrt noch hoch, danach bleibt die Reserve // 8.8.7-osm.250
                TimeSpan verlaengert = uhr.Elapsed + WarteNachStartbildschirm; // 8.8.7-osm.250
                if ((startbildschirm || hauptfenster != IntPtr.Zero) && verlaengert > frist && verlaengert < WarteAllerhoechstens) // 8.8.7-osm.250
                    frist = verlaengert; // 8.8.7-osm.250
                if (hauptfenster == IntPtr.Zero || startbildschirm) // 8.8.7-osm.250
                { // 8.8.7-osm.250
                    hauptfensterDa.Reset(); // 8.8.7-osm.250
                } // 8.8.7-osm.250
                else // 8.8.7-osm.250
                { // 8.8.7-osm.250
                    hauptfensterDa.Start(); // 8.8.7-osm.250
                    if (hauptfensterDa.Elapsed >= WarteNachHauptfenster && NativeMethods.Antwortet(hauptfenster)) // 8.8.7-osm.250
                    { // 8.8.7-osm.250
                        _log.Info($"Zusi ist nach {uhr.ElapsedMilliseconds} ms bereit"); // 8.8.7-osm.250
                        return; // 8.8.7-osm.250
                    } // 8.8.7-osm.250
                } // 8.8.7-osm.250
                Thread.Sleep(100); // 8.8.7-osm.250
            } // 8.8.7-osm.250
            _log.Info($"Hauptfenster von Zusi nicht erkannt, Zugstart nach {uhr.ElapsedMilliseconds} ms"); // 8.8.7-osm.250
        } // 8.8.7-osm.250

        // sichtbare Fenster aller Zusi-Prozesse // 8.8.7-osm.250
        private static List<(string Klasse, IntPtr Fenster)> Fenster() // 8.8.7-osm.250
        { // 8.8.7-osm.250
            var ids = new HashSet<uint>(); // 8.8.7-osm.250
            foreach (Process p in Process.GetProcessesByName(_ZusiProcessName)) // 8.8.7-osm.250
                using (p) // 8.8.7-osm.250
                    ids.Add((uint)p.Id); // 8.8.7-osm.250
            var liste = new List<(string, IntPtr)>(); // 8.8.7-osm.250
            NativeMethods.EnumWindows((hWnd, _) => // 8.8.7-osm.250
            { // 8.8.7-osm.250
                NativeMethods.GetWindowThreadProcessId(hWnd, out uint id); // 8.8.7-osm.250
                if (ids.Contains(id) && NativeMethods.IsWindowVisible(hWnd)) // 8.8.7-osm.250
                { // 8.8.7-osm.250
                    var klasse = new StringBuilder(256); // 8.8.7-osm.250
                    NativeMethods.GetClassName(hWnd, klasse, klasse.Capacity); // 8.8.7-osm.250
                    liste.Add((klasse.ToString(), hWnd)); // 8.8.7-osm.250
                } // 8.8.7-osm.250
                return true; // 8.8.7-osm.250
            }, IntPtr.Zero); // 8.8.7-osm.250
            return liste; // 8.8.7-osm.250
        } // 8.8.7-osm.250

        //---------------------------------------------------------------------
        private Process RunZusi(string trainFile)
        {
            int n = 0;
            Process[] processes = Process.GetProcessesByName(_ZusiProcessName);
            _vorhandenerProzess = processes != null && processes.Length > 0; // 8.8.7-osm.181
            if (processes == null || processes.Length == 0)
            {
                if (string.IsNullOrEmpty(trainFile))
                {
                    _sim.Start();
                }
                else
                {
                    _sim.Start(trainFile);
                }

                while (true)
                {
                    //Thread.Sleep(1000); // 8.8.7-osm.248
                    //if (n++ >= 120) // 8.8.7-osm.248
                    Thread.Sleep(200); // 8.8.7-osm.248
                    if (n++ >= 600) // 8.8.7-osm.248
                    {
                        throw new InvalidOperationException("Zusi has not been started within 120 seconds.");
                    }

                    processes = Process.GetProcessesByName(_ZusiProcessName);
                    if (processes != null && processes.Length > 0)
                    {
                        break;
                    }
                }
                //n = 0; // 8.8.7-osm.248
                //while (true) // 8.8.7-osm.248
                //{ // 8.8.7-osm.248
                    //Thread.Sleep(1000); // 8.8.7-osm.248
                    //if (n++ >= 10) // 8.8.7-osm.248
                    //{ // 8.8.7-osm.248

                        //break; // 8.8.7-osm.248
                    //} // 8.8.7-osm.248
                //} // 8.8.7-osm.248
                if (string.IsNullOrEmpty(trainFile)) // 8.8.7-osm.250
                    WarteAufHauptfenster(); // 8.8.7-osm.250
                else // 8.8.7-osm.250
                    Thread.Sleep(WarteHoechstens); // Start ueber die Befehlszeile wie bisher // 8.8.7-osm.250
                Process[] aktuell = Process.GetProcessesByName(_ZusiProcessName); // neu abfragen, damit das Fenster bekannt ist // 8.8.7-osm.248
                if (aktuell.Length > 0) // 8.8.7-osm.248
                    processes = aktuell; // 8.8.7-osm.248
            }

            return processes[0];
        }

        //---------------------------------------------------------------------
        public static void Maximize(bool bringToTop)
        {
            Instance.Maximize_impl(bringToTop);
        }

        //---------------------------------------------------------------------
        public static void Minimize()
        {
            Instance.Minimize_impl();
        }

        //---------------------------------------------------------------------
        public static void Quit()
        {
            Instance.Quit_impl();
        }

        //---------------------------------------------------------------------
        public static void Restore(bool bringToTop)
        {
            Instance.Restore_impl(bringToTop);
        }

        //---------------------------------------------------------------------
        public static void Start(string trainFile)
        {
            Instance.Start_impl(trainFile);
        }
    }
}

// bis 8.8.7-osm.249: feste Wartezeit mit Protokoll der Fenster // 8.8.7-osm.250
//        // Wartet und protokolliert jede Aenderung der Fenster von Zusi. Daran soll sich spaeter erkennen lassen, wann Zusi bereit ist. // 8.8.7-osm.249 // 8.8.7-osm.250
//        private static void WarteUndProtokolliereFenster() // 8.8.7-osm.249 // 8.8.7-osm.250
//        { // 8.8.7-osm.249 // 8.8.7-osm.250
//            var uhr = Stopwatch.StartNew(); // 8.8.7-osm.249 // 8.8.7-osm.250
//            string vorher = null; // 8.8.7-osm.249 // 8.8.7-osm.250
//            while (uhr.Elapsed < WarteNachStart) // 8.8.7-osm.249 // 8.8.7-osm.250
//            { // 8.8.7-osm.249 // 8.8.7-osm.250
//                string fenster = Fenster(); // 8.8.7-osm.249 // 8.8.7-osm.250
//                if (fenster != vorher) // 8.8.7-osm.249 // 8.8.7-osm.250
//                    _log.Info($"Zusi-Start nach {uhr.ElapsedMilliseconds} ms, Fenster: {fenster}"); // 8.8.7-osm.249 // 8.8.7-osm.250
//                vorher = fenster; // 8.8.7-osm.249 // 8.8.7-osm.250
//                Thread.Sleep(100); // 8.8.7-osm.249 // 8.8.7-osm.250
//            } // 8.8.7-osm.249 // 8.8.7-osm.250
//        } // 8.8.7-osm.249 // 8.8.7-osm.250
//        private static string Fenster() // 8.8.7-osm.249 // 8.8.7-osm.250
//        { // 8.8.7-osm.249 // 8.8.7-osm.250
//            var ids = new HashSet<uint>(); // 8.8.7-osm.249 // 8.8.7-osm.250
//            foreach (Process p in Process.GetProcessesByName(_ZusiProcessName)) // 8.8.7-osm.249 // 8.8.7-osm.250
//                using (p) // 8.8.7-osm.249 // 8.8.7-osm.250
//                    ids.Add((uint)p.Id); // 8.8.7-osm.249 // 8.8.7-osm.250
//            var liste = new List<string>(); // 8.8.7-osm.249 // 8.8.7-osm.250
//            NativeMethods.EnumWindows((hWnd, _) => // 8.8.7-osm.249 // 8.8.7-osm.250
//            { // 8.8.7-osm.249 // 8.8.7-osm.250
//                NativeMethods.GetWindowThreadProcessId(hWnd, out uint id); // 8.8.7-osm.249 // 8.8.7-osm.250
//                if (ids.Contains(id) && NativeMethods.IsWindowVisible(hWnd)) // 8.8.7-osm.249 // 8.8.7-osm.250
//                { // 8.8.7-osm.249 // 8.8.7-osm.250
//                    var klasse = new StringBuilder(256); // 8.8.7-osm.249 // 8.8.7-osm.250
//                    var titel = new StringBuilder(256); // 8.8.7-osm.249 // 8.8.7-osm.250
//                    NativeMethods.GetClassName(hWnd, klasse, klasse.Capacity); // 8.8.7-osm.249 // 8.8.7-osm.250
//                    NativeMethods.InternalGetWindowText(hWnd, titel, titel.Capacity); // wartet nicht auf Zusi // 8.8.7-osm.249 // 8.8.7-osm.250
//                    liste.Add($"{klasse} \"{titel}\"{(NativeMethods.IsIconic(hWnd) ? " minimiert" : "")}{(NativeMethods.IsWindowEnabled(hWnd) ? "" : " gesperrt")}"); // 8.8.7-osm.249 // 8.8.7-osm.250
//                } // 8.8.7-osm.249 // 8.8.7-osm.250
//                return true; // 8.8.7-osm.249 // 8.8.7-osm.250
//            }, IntPtr.Zero); // 8.8.7-osm.249 // 8.8.7-osm.250
//            return liste.Count == 0 ? "keine" : string.Join("; ", liste); // 8.8.7-osm.249 // 8.8.7-osm.250
//        } // 8.8.7-osm.249 // 8.8.7-osm.250
//                WarteUndProtokolliereFenster(); // 8.8.7-osm.249 // 8.8.7-osm.250
