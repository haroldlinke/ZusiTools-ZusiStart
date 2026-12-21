// Fahrpult.cs - Version: 8.8.7-osm.186 (2026-12-21) - Laufende Fahrt erkennen (Fuehrerstandsdaten); dann erst "Simulationsende", sonst stuerzt Zusi beim Fahrplan-Neustart ab
// Fahrpult.cs - Version: 8.8.7-osm.185 (2026-12-21) - Lief in Zusi schon eine Fahrt: vor dem Zugstart "Fahrplan neu starten" schicken (Zusi gibt die Zugauswahl sonst nicht frei); Neuverbinden aus osm.184 zurueckgenommen
// Fahrpult.cs - Version: 8.8.7-osm.184 (2026-12-21) - Zugstart ueber bestehende Verbindung: Verbindung erst neu aufbauen (Zusi ignoriert sonst den Startbefehl); Programmdaten immer anfordern und protokollieren
// Fahrpult.cs - Version: 8.8.7-osm.183 (2026-12-21) - Zusi laeuft, Fahrpult getrennt: Zug merken und nach dem Verbinden starten (vorher erst beim zweiten Klick)
// Fahrpult.cs - Version: 8.8.7-osm.182 (2026-12-21) - Nach getrennter/gescheiterter Verbindung neuen Verbindungsaufbau zulassen (ZusiStart blieb sonst beim naechsten Zugstart versteckt)
// Fahrpult.cs - Version: 8.8.6-osm.141 (2026-12-16) - Live-Daten fuer den Fahrtenschreiber (Uhrzeit, Geschwindigkeit, Weg, km) anfordern
// Fahrpult.cs - Version: 8.8.6-osm.109 (2026-12-08) - ZusiKlassenLib 8.1.0 (NuGet) statt eigenem Ordner ZusiKlassenlib2
using log4net;
using Sovoma;
using Sovoma.WPF.Converter;
//using SovomaLib.Converter;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Sockets;

//using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using ZusiFahrpultLib;
using ZusiKlassenLib; // 8.8.6-osm.109
using ZusiKlassenLib.Common; // 8.8.6-osm.109
using ZusiStart.Data;
using static ZusiCLIProject.FileLibrary.Zusi3.Strecke;
using static ZusiKlassenLib.Zusi; // 8.8.6-osm.109

namespace ZusiStart.Connection
{
  public enum StartTrainResult
  {
    Success,
    InvalidTrainFile,
    Disconnected,
    Pending
  }

  public struct TrainStartInfo
  {
    public string TimetableFile { get; set; }
    public string TrainNumber { get; set; }

    public override string ToString()
    {
      return $"{{{TimetableFile}, {TrainNumber}}}";
    }
  }

  public class Fahrpult : INotifyPropertyChanged, IDisposable
  {
    private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    private FahrpultClient _fahrpult;
    private TrainStartInfo? _pendingTrain;
    private readonly object _lock = new();
    private bool _pendingStart;
    private int _status = 0;
    private volatile bool _fahrtGelaufen; // 8.8.7-osm.185: in diesem Zusi-Prozess lief schon eine Fahrt
    private const int WarteNachFahrplanNeustartMs = 2000; // 8.8.7-osm.185
    private long _letzteFtdDatenTicks; // 8.8.7-osm.186: Zeitpunkt (Environment.TickCount64) der letzten Fuehrerstandsdaten
    private const int FahrtLaeuftSchwelleMs = 3000; // 8.8.7-osm.186: so lange nach den letzten Fuehrerstandsdaten gilt die Fahrt als laufend
    private const int WarteAufSimulationsendeMaxMs = 15000; // 8.8.7-osm.186

    //---------------------------------------------------------------------
    // 8.8.7-osm.186: Waehrend einer Fahrt schickt Zusi laufend Fuehrerstandsdaten (mindestens die Uhrzeit), im Hauptmenue nicht.
    public bool FahrtLaeuft => _status == 3 && _letzteFtdDatenTicks != 0
                               && Environment.TickCount64 - Interlocked.Read(ref _letzteFtdDatenTicks) < FahrtLaeuftSchwelleMs;

    //---------------------------------------------------------------------
    public bool IsReady => _status == 3;

    //---------------------------------------------------------------------
    public int Status
    {
      get => _status;
      private set
      {
        if (_status != value)
        {
          _status = value;
          OnPropertyChanged("Status");
          OnPropertyChanged("IsReady");
        }
      }
    }

    //---------------------------------------------------------------------
    public event PropertyChangedEventHandler PropertyChanged;
    //public event EventHandler Connected;
    //public event EventHandler Disonnected;

    //---------------------------------------------------------------------
    public Fahrpult()
    {
      ZusiSim.Started += ZusiSim_Started;
      ZusiSim.Terminated += ZusiSim_Terminated;
    }

    //---------------------------------------------------------------------
    public void Dispose()
    {
      Dispose(true);
      GC.SuppressFinalize(this);
    }

    public void SendKeyboardCommand(KeyboardCommand cmd)
    {
      _fahrpult.SendKeyboardCommand(cmd);
    }

    //---------------------------------------------------------------------
    public void SendCombiSwitchCommand(CombiSwitchCommand cmd)
    {
      _fahrpult.SendCombiSwitchCommand(cmd);
    }

    //---------------------------------------------------------------------
    public void SendControlCommand(ControlCommand cmd, params object[] attributes)
    {
      _fahrpult.SendControlCommand(cmd, attributes);
    }


    public void SetNeededData(IEnumerable<ZFtdID> ids)
    {
      _fahrpult.SetNeededData(ids);
    }

    //---------------------------------------------------------------------
    public void SetNeededData(bool needed)
    {
      _fahrpult.SetNeededData(needed);
    }

    //---------------------------------------------------------------------
    public void SetNeededData(IEnumerable<ZProgID> ids)
    {
      _fahrpult.SetNeededData(ids);
    }

    //---------------------------------------------------------------------
    public void SetNeededData(IEnumerable<ZFtdID> ftdIds, IEnumerable<ZProgID> progIds, bool operatingNeeded)
    {
      _fahrpult.SetNeededData(ftdIds, progIds, operatingNeeded);
    }




    //---------------------------------------------------------------------
    public StartTrainResult TryStartTrain(TrainStartInfo startInfo, bool zusiremote = false, bool onlymonitor=false)
    {
      _log.Debug($"TryStartTrain: {startInfo}");

      if (zusiremote)
      {
        _pendingTrain = startInfo;
        _pendingStart = true;
        StartFahrpultAsync();

        if (onlymonitor)
        {
          _pendingTrain = null;
          return StartTrainResult.Success;
        }

        StartTrain(startInfo);
        return StartTrainResult.Success;
      }
      else
      {
        if (!ZusiSim.IsStarted)
        {
          lock (_lock)
          {
            _pendingTrain = startInfo;
          }
          _pendingStart = true;
          ZusiSim.Start(null);
          return StartTrainResult.Pending;
        }

        if (_status != 3)
        {
          lock (_lock) // 8.8.7-osm.183
          {
            _pendingTrain = startInfo; // 8.8.7-osm.183: wird in Fahrpult_ClientConnected gestartet
          }
          _log.Debug($"Zusi laeuft, Fahrpult nicht verbunden - Zug {startInfo.TrainNumber} wird nach dem Verbinden gestartet"); // 8.8.7-osm.183
          if (!_pendingStart)
          {
            _pendingStart = true;
            StartFahrpultAsync();
          }
          return StartTrainResult.Pending;
        }

        StartTrain(startInfo); // 8.8.7-osm.185
        return StartTrainResult.Success; // 8.8.7-osm.185
        // 8.8.7-osm.185: Neuverbinden aus osm.184 hat nicht geholfen - Zusi gibt die Zugauswahl erst nach "Fahrplan neu starten" frei
        //// 8.8.7-osm.184: Ueber eine Verbindung, die schon waehrend der vorigen Fahrt bestand, ignoriert Zusi den // 8.8.7-osm.185
        //// Startbefehl (auch im Hauptmenue). Deshalb Verbindung trennen, neu aufbauen und erst danach starten. // 8.8.7-osm.185
        //_log.Info($"Fahrpult bereits verbunden - Verbindung wird fuer Zug {startInfo.TrainNumber} neu aufgebaut"); // 8.8.7-osm.184 // 8.8.7-osm.185
        //lock (_lock) // 8.8.7-osm.184 // 8.8.7-osm.185
        //{ // 8.8.7-osm.185
        //  _pendingTrain = startInfo; // 8.8.7-osm.184: wird in Fahrpult_ClientConnected gestartet // 8.8.7-osm.185
        //  _pendingStart = true; // 8.8.7-osm.184 // 8.8.7-osm.185
        //} // 8.8.7-osm.185
        //VerbindungSchliessenOhneMeldung(); // 8.8.7-osm.184 // 8.8.7-osm.185
        //StartFahrpultAsync(); // 8.8.7-osm.184 // 8.8.7-osm.185
        //return StartTrainResult.Pending; // 8.8.7-osm.184 // 8.8.7-osm.185
      }
    }

    //---------------------------------------------------------------------
    // 8.8.7-osm.184: bestehende Verbindung schliessen, ohne dass das Hauptfenster wieder erscheint
    // und ohne den gerade gemerkten Zugstart zu verwerfen (Ereignisse vorher abmelden)
    private void VerbindungSchliessenOhneMeldung()
    {
      FahrpultClient alt = _fahrpult;
      if (alt == null)
      {
        return;
      }
      try
      {
        alt.ClientConnected -= Fahrpult_ClientConnected;
        alt.ClientConnected -= DataManager.Instance.main_window.Fahrpult_Connected;
        alt.Disconnected -= Fahrpult_Disconnected;
        alt.Disconnected -= DataManager.Instance.main_window.Fahrpult_Disconnected;
        alt.FtdDataReceived -= DataManager.Instance.main_window.Fahrpult_FtdDataReceived;
        alt.ProgDataReceived -= DataManager.Instance.main_window.Fahrpult_ProgDataReceived;
        alt.ProgDataReceived -= Fahrpult_ProgDataReceived;
        alt.FtdDataReceived -= Fahrpult_FtdDataReceived; // 8.8.7-osm.186
        _fahrpult = null;
        Disposable.Dispose(ref alt);
      }
      catch (Exception ex)
      {
        _log.Error("Fahrpult-Verbindung konnte nicht geschlossen werden", ex);
        _fahrpult = null;
      }
      Status = 0;
    }

    //---------------------------------------------------------------------
    private void Dispose(bool disposing)
    {
      if (disposing)
      {
        if (_fahrpult != null)
        {
          Disposable.Dispose(ref _fahrpult);
        }
      }
    }

    //---------------------------------------------------------------------
    private async void StartFahrpultAsync()
    {
      System.Diagnostics.Debug.Assert(_fahrpult == null, "Das Fahrpult läuft noch!");

      _fahrpult = new(ParsingMode.Internal, AsmInfo.Product, AsmInfo.Version.ToString("%M.%m.%b"));
      _fahrpult.ClientConnected += Fahrpult_ClientConnected;
      _fahrpult.ClientConnected += DataManager.Instance.main_window.Fahrpult_Connected; ;
      _fahrpult.Disconnected += Fahrpult_Disconnected;
      _fahrpult.Disconnected += DataManager.Instance.main_window.Fahrpult_Disconnected;
      _fahrpult.FtdDataReceived += DataManager.Instance.main_window.Fahrpult_FtdDataReceived;
      _fahrpult.ProgDataReceived += DataManager.Instance.main_window.Fahrpult_ProgDataReceived;
      _fahrpult.ProgDataReceived += Fahrpult_ProgDataReceived; // 8.8.7-osm.184: Programmdaten protokollieren
      _fahrpult.FtdDataReceived += Fahrpult_FtdDataReceived; // 8.8.7-osm.186: laufende Fahrt erkennen
      var ftdIds = new List<ZFtdID>(); // 8.8.6-osm.141
      if (FeatureManager.feature_enabled(FeatureManager.Features.Tracking))
      {
        //_fahrpult.SetNeededData([ZFtdID.UTM_RefX, ZFtdID.UTM_RefY, ZFtdID.UTM_Zone, ZFtdID.UTM_Zone2, ZFtdID.xKoordinate, ZFtdID.yKoordinate, ZFtdID.Drehwinkel_z_Achse]); // 8.8.6-osm.141
        ftdIds.AddRange([ZFtdID.UTM_RefX, ZFtdID.UTM_RefY, ZFtdID.UTM_Zone, ZFtdID.UTM_Zone2, ZFtdID.xKoordinate, ZFtdID.yKoordinate, ZFtdID.Drehwinkel_z_Achse]); // 8.8.6-osm.141
        //_fahrpult.SetNeededData([ZProgID.Zugdatei]); // 8.8.7-osm.184
      }
      // 8.8.7-osm.184: Programmdaten immer anfordern, um das Fahrtende erkennen zu koennen (zunaechst nur Protokoll)
      _fahrpult.SetNeededData([ZProgID.Zugdatei, ZProgID.Zugnummer, ZProgID.Ladepause, ZProgID.ZugUebernommen]); // 8.8.7-osm.184
      // Fahrtenschreiber im Bildfahrplan: Uhrzeit, Geschwindigkeit, Weg, Streckenkilometer // 8.8.6-osm.141
      foreach (var id in ZusiLiveDaten.BenoetigteDaten) // 8.8.6-osm.141
        if (!ftdIds.Contains(id)) // 8.8.6-osm.141
          ftdIds.Add(id); // 8.8.6-osm.141
      _fahrpult.SetNeededData(ftdIds); // 8.8.6-osm.141
#if DEBUG
      _fahrpult.LogSocketExceptions = true;
#endif
      await Task.Run(new Action(() =>
      {
        if (_fahrpult != null)
        {
          try
          {
            if (DataManager.Instance.options.RemoteZusi)
            {
              string remoteZusiIP = DataManager.Instance.options.RemoteZusiIP;

              _fahrpult.Open(remoteZusiIP);

            }
            else
            {
              _fahrpult.Open();
            }
          }
          catch (Exception ex)
          {
            _log.Error(ex);
          }
        }
      }));
    }

    //---------------------------------------------------------------------
    private void StartTrain(TrainStartInfo startInfo)
    {
      DataPathType dpt = DataPathType.Unknown;
      string relativeFileName = GetRelativePathOf(startInfo.TimetableFile, ref dpt);
      if (relativeFileName.Length == startInfo.TimetableFile.Length)
      {
        _log.Debug($"timetable file '{startInfo.TimetableFile}' is not relative to any zusi data directory");
        return;
      }

      _log.Debug($"StartTrain: {relativeFileName}, {startInfo.TrainNumber}");

      //_fahrpult.SendControlCommand(ControlCommand.StartTrain, relativeFileName, startInfo.TrainNumber); // 8.8.7-osm.185
      //if (ZusiSettings.IsMaximized) // 8.8.7-osm.185
      //... Fenster zeigen jetzt in ZusiFensterZeigen() // 8.8.7-osm.185
      FahrpultClient fahrpult = _fahrpult; // 8.8.7-osm.185
      if (fahrpult == null) // 8.8.7-osm.185
      {
        _log.Debug("StartTrain: keine Fahrpult-Verbindung"); // 8.8.7-osm.185
        return; // 8.8.7-osm.185
      }
      if (!_fahrtGelaufen) // 8.8.7-osm.185: erster Zug in diesem Zusi - wie bisher
      {
        fahrpult.SendControlCommand(ControlCommand.StartTrain, relativeFileName, startInfo.TrainNumber); // 8.8.7-osm.185
        _fahrtGelaufen = true; // 8.8.7-osm.185
        ZusiFensterZeigen(); // 8.8.7-osm.185
        return; // 8.8.7-osm.185
      }

      // 8.8.7-osm.185: Nach einer beendeten Fahrt laesst Zusi (auch im eigenen Hauptmenue) keinen anderen Zug starten,
      // bis der Fahrplan neu gestartet wurde. Deshalb erst "Fahrplan neu starten", kurz warten, dann "Zug starten".
      _log.Info($"In Zusi lief schon eine Fahrt - Fahrplan neu starten, dann Zug {startInfo.TrainNumber} starten"); // 8.8.7-osm.185
      bool fahrtLaeuft = FahrtLaeuft; // 8.8.7-osm.186
      Task.Run(async () => // 8.8.7-osm.185
      {
        try
        {
          if (fahrtLaeuft) // 8.8.7-osm.186: "Fahrplan neu starten" in eine laufende Fahrt bringt Zusi zum Absturz (Grafiktreiber)
          {
            _log.Info("Fahrt laeuft noch - zuerst Simulationsende"); // 8.8.7-osm.186
            fahrpult.SendControlCommand(ControlCommand.Quit); // 8.8.7-osm.186: CONTROL 00 04 = Simulationsende
            var warten = System.Diagnostics.Stopwatch.StartNew(); // 8.8.7-osm.186
            await Task.Delay(FahrtLaeuftSchwelleMs); // 8.8.7-osm.186
            while (FahrtLaeuft && warten.ElapsedMilliseconds < WarteAufSimulationsendeMaxMs) // 8.8.7-osm.186
            {
              await Task.Delay(500); // 8.8.7-osm.186
            }
            _log.Info($"Simulationsende: nach {warten.ElapsedMilliseconds} ms {(FahrtLaeuft ? "laeuft die Fahrt noch" : "keine Fuehrerstandsdaten mehr")}"); // 8.8.7-osm.186
            if (!ZusiSim.IsStarted || _fahrpult != fahrpult) // 8.8.7-osm.186: Zusi wurde beendet oder Verbindung ist weg - Zusi neu starten
            {
              _log.Info($"Zusi nach Simulationsende nicht mehr verbunden - Zusi wird fuer Zug {startInfo.TrainNumber} neu gestartet"); // 8.8.7-osm.186
              lock (_lock) // 8.8.7-osm.186
              {
                _pendingTrain = startInfo; // 8.8.7-osm.186
                _pendingStart = true; // 8.8.7-osm.186
              }
              ZusiSim.Start(null); // 8.8.7-osm.186
              return; // 8.8.7-osm.186
            }
          }
          fahrpult.SendControlCommand(ControlCommand.RestartTimeTable);
          await Task.Delay(WarteNachFahrplanNeustartMs);
          _log.Debug($"StartTrain nach Fahrplan-Neustart: {relativeFileName}, {startInfo.TrainNumber}");
          fahrpult.SendControlCommand(ControlCommand.StartTrain, relativeFileName, startInfo.TrainNumber);
          ZusiFensterZeigen();
        }
        catch (Exception ex)
        {
          _log.Error("Zugstart nach Fahrplan-Neustart fehlgeschlagen", ex);
        }
      });
    }

    //---------------------------------------------------------------------
    // 8.8.7-osm.185: bisheriger Code aus StartTrain
    private static void ZusiFensterZeigen()
    {
      if (ZusiSettings.IsMaximized)
      {
        ZusiSim.Maximize(true);
      }
      else
      {
        ZusiSim.Restore(true);
      }
    }

    //---------------------------------------------------------------------
    private void Fahrpult_Disconnected(object sender, EventArgs e)
    {
      _log.Debug("throttle disconnected");

      if (_fahrpult != null)
      {
        try
        {
          Disposable.Dispose(ref _fahrpult);
          _fahrpult = null;
        }
        catch (Exception ex)
        {
          _log.Error(ex);
        }

      }

      lock (_lock) // 8.8.7-osm.182
      {
        if (_pendingStart || _pendingTrain != null) // 8.8.7-osm.182
        {
          _log.Debug($"throttle disconnected - offener Zugstart verworfen ({_pendingTrain?.TrainNumber})"); // 8.8.7-osm.182
        }
        _pendingStart = false; // 8.8.7-osm.182: sonst versucht der naechste TryStartTrain keine Verbindung mehr
        _pendingTrain = null; // 8.8.7-osm.182
      }

      Status = 0;
    }

    //---------------------------------------------------------------------
    private void Fahrpult_ClientConnected(object sender, ClientConnectedEventArgs e)
    {
      _log.Debug($"throttle connected ({e.ClientAccepted}, {e.NeededDataAccepted})");

      if (e.ClientAccepted)
      {
        Status |= 1;
      }
      if (e.NeededDataAccepted)
      {
        Status |= 2;
      }

      lock (_lock)
      {
        _pendingStart = false;
        if (_pendingTrain != null)
        {
          StartTrain(_pendingTrain.Value);
          _pendingTrain = null;
        }
      }
    }



    private void Fahrpult_FtdDataReceived(object sender, FtdDataReceivedEventArgs e)
    {
      Interlocked.Exchange(ref _letzteFtdDatenTicks, Environment.TickCount64); // 8.8.7-osm.186
      //_dataQueue.Enqueue((EventArgs)e);
      //_dataWakeUp.Set();

      //System.Windows.Point point = ToLatLon(e);
      //DataManager.Instance.main_window.UpdateMarkerPosition(point.Y, point.X);
    }

    private void Fahrpult_ProgDataReceived(object sender, ProgDataReceivedEventArgs e)
    {
      //this._dataQueue.Enqueue((EventArgs)e);
      //this._dataWakeUp.Set();
      // 8.8.7-osm.184: empfangene Programmdaten protokollieren (Diagnose Fahrtende)
      try
      {
        var teile = new List<string>();
        foreach (ProgIdValuePair fp in e.Values)
        {
          string wert;
          try
          {
            wert = fp.ID switch
            {
              ZProgID.Ladepause or ZProgID.ZugUebernommen => fp.GetValue<bool>().ToString(),
              _ => fp.GetValue<string>()
            };
            if (fp.ID == ZProgID.ZugUebernommen && fp.GetValue<bool>()) // 8.8.7-osm.185: auch eine direkt in Zusi gestartete Fahrt zaehlt
            {
              _fahrtGelaufen = true; // 8.8.7-osm.185
            }
          }
          catch (Exception ex)
          {
            wert = $"? ({ex.GetType().Name})";
          }
          teile.Add($"{fp.ID}={wert}");
        }
        _log.Info($"Zusi-Programmdaten: {string.Join(", ", teile)}");
      }
      catch (Exception ex)
      {
        _log.Debug($"Zusi-Programmdaten nicht lesbar: {ex.Message}");
      }
    }

    //---------------------------------------------------------------------
    private void OnPropertyChanged(string propertyName)
    {
      PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    //---------------------------------------------------------------------
    private void ZusiSim_Started(object sender, EventArgs e)
    {
      _log.Debug("Zusi started");
      _fahrtGelaufen = false; // 8.8.7-osm.185

      StartFahrpultAsync();
    }

    //---------------------------------------------------------------------
    private void ZusiSim_Terminated(object sender, EventArgs e)
    {
      _log.Debug("Zusi terminated");
      _fahrtGelaufen = false; // 8.8.7-osm.185
    }
  }
}
