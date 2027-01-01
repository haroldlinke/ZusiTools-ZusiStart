// ZusiSim.cs - Version: 8.8.7-osm.248 (2027-01-01) - Zug starten, sobald Zusi Verbindungen dauerhaft annimmt, statt immer 11 Sekunden zu warten
// ZusiSim.cs - Version: 8.8.7-osm.220 (2026-12-29) - Abfrage, ob Zusi gerade gestartet wird (Issue 78)
// ZusiSim.cs - Version: 8.8.7-osm.218 (2026-12-29) - Fehler abfangen und melden, statt ZusiStart zu beenden (Issue 76)
// ZusiSim.cs - Version: 8.8.7-osm.181 (2026-12-21) - Zusi lief schon (von Zusi aus gestartet): Prozessende ueberwachen, damit der naechste Zugstart Zusi neu startet
using IpcCommLib;
using log4net;
using Sovoma;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using ZusiStart.Data; // 8.8.7-osm.218
using ZusiStart.Miscellaneous;

namespace ZusiStart.Connection
{
    class ZusiSim
    {
        private const string _ZusiProcessName = "ZusiSim.64";
        private static readonly TimeSpan WarteHoechstens = TimeSpan.FromSeconds(11); // so lange wurde bis 8.8.7-osm.247 immer gewartet // 8.8.7-osm.248
        private static readonly TimeSpan VerbindungHaelt = TimeSpan.FromSeconds(2); // die erste Verbindung trennt Zusi nach weniger als einer Sekunde // 8.8.7-osm.248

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

        //--------------------------------------------------------------------- // 8.8.7-osm.248
        private static bool HatFenster() // 8.8.7-osm.248
        { // 8.8.7-osm.248
            foreach (Process p in Process.GetProcessesByName(_ZusiProcessName)) // 8.8.7-osm.248
                using (p) // 8.8.7-osm.248
                    if (p.MainWindowHandle != IntPtr.Zero) // 8.8.7-osm.248
                        return true; // 8.8.7-osm.248
            return false; // 8.8.7-osm.248
        } // 8.8.7-osm.248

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
                var warten = Stopwatch.StartNew(); // 8.8.7-osm.248
                if (!string.IsNullOrEmpty(trainFile)) // Start ueber die Befehlszeile: kein TCP-Server, auf den sich warten liesse // 8.8.7-osm.248
                { // 8.8.7-osm.248
                    Thread.Sleep(WarteHoechstens); // 8.8.7-osm.248
                } // 8.8.7-osm.248
                else if (ZusiBereitschaft.Warte(ZusiBereitschaft.TcpPort, VerbindungHaelt, WarteHoechstens, HatFenster)) // 8.8.7-osm.248
                { // 8.8.7-osm.248
                    _log.Info($"Zusi ist nach {warten.ElapsedMilliseconds} ms bereit"); // 8.8.7-osm.248
                } // 8.8.7-osm.248
                else // 8.8.7-osm.248
                { // 8.8.7-osm.248
                    _log.Info($"Zusi hat sich nicht bereit gemeldet, Zugstart nach {warten.ElapsedMilliseconds} ms wie bisher"); // 8.8.7-osm.248
                } // 8.8.7-osm.248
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