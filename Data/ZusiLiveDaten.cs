// ZusiLiveDaten.cs - Version: 8.8.7-osm.246 (2027-01-01) - Weg zaehlt auch bei "Abschnitt fahren" ab dem Start laut Fahrplan
// ZusiLiveDaten.cs - Version: 8.8.6-osm.142 (2026-12-16) - gefahrenen Zug beim Verbinden merken
// ZusiLiveDaten.cs - Version: 8.8.6-osm.141 (2026-12-16) - neu: Live-Daten aus Zusi (Uhrzeit, Geschwindigkeit, Weg, Streckenkilometer) fuer den Fahrtenschreiber im Bildfahrplan
using log4net;
using System;
using ZusiFahrpultLib;
using ZusiKlassenLib.Fahrplan; // 8.8.6-osm.142

namespace ZusiStart.Data
{
  // Live-Daten der Fahrpult-Verbindung (Connection/Fahrpult.cs); wird im UI-Thread aus MainWindow.Fahrpult_DataProcessor gefuellt // 8.8.6-osm.141
  public static class ZusiLiveDaten // 8.8.6-osm.141
  {
    private static readonly ILog _log = LogManager.GetLogger(typeof(ZusiLiveDaten)); // 8.8.6-osm.141

    // Kennungen der Fuehrerstandsanzeigen (Zusi-TCP, Gruppe 0x000A) wie im Python-Programm ZusiTimeTableGraph // 8.8.6-osm.141
    public const int IdGeschwindigkeit = 0x0001; // m/s // 8.8.6-osm.141
    public const int IdStunde = 0x0010; // 8.8.6-osm.141
    public const int IdMinute = 0x0011; // 8.8.6-osm.141
    public const int IdSekunde = 0x0012; // 8.8.6-osm.141
    public const int IdWeg = 0x0019; // zurueckgelegter Weg in m // 8.8.6-osm.141
    public const int IdStreckenKm = 0x0061; // Streckenkilometer in km // 8.8.6-osm.141

    public static readonly ZFtdID[] BenoetigteDaten = // 8.8.6-osm.141
    {
      (ZFtdID)IdGeschwindigkeit, (ZFtdID)IdStunde, (ZFtdID)IdMinute, (ZFtdID)IdSekunde, (ZFtdID)IdWeg, (ZFtdID)IdStreckenKm // 8.8.6-osm.141
    };

    public static bool Verbunden { get; private set; } // 8.8.6-osm.141
    public static bool HatDaten { get; private set; } // mindestens eine Uhrzeit empfangen // 8.8.6-osm.141
    public static TimeSpan Uhrzeit { get; private set; } // Simulationszeit (Tageszeit) // 8.8.6-osm.141
    public static double GeschwindigkeitKmh { get; private set; } // 8.8.6-osm.141
    public static double WegM { get; private set; } = double.NaN; // 8.8.6-osm.141
    /// <summary>Zusi zaehlt den Weg ab dem Beginn des Abschnitts, der ungekuerzte Buchfahrplan ab dem Start laut Fahrplan: Unterschied in m.</summary> // 8.8.7-osm.246
    public static double LaufwegAmStart { get; set; } // 8.8.7-osm.246
    public static double StreckenKm { get; private set; } = double.NaN; // 8.8.6-osm.141
    public static Zug GefahrenerZug { get; private set; } // beim Verbinden ausgewaehlter (gestarteter) Zug // 8.8.6-osm.142

    // nach jedem empfangenen Datenpaket mit mindestens einem der Werte // 8.8.6-osm.141
    public static event EventHandler Aktualisiert; // 8.8.6-osm.141

    private static double _stunde, _minute, _sekunde; // 8.8.6-osm.141

    public static void Verbindung(bool verbunden) // 8.8.6-osm.141
    {
      Verbunden = verbunden; // 8.8.6-osm.141
      if (verbunden) // neue Verbindung: alte Werte verwerfen // 8.8.6-osm.141
      {
        HatDaten = false; // 8.8.6-osm.141
        WegM = double.NaN; // 8.8.6-osm.141
        StreckenKm = double.NaN; // 8.8.6-osm.141
        GeschwindigkeitKmh = 0; // 8.8.6-osm.141
        GefahrenerZug = DataManager.Instance?.SelectedZug; // 8.8.6-osm.142
      }
      //_log.Info($"Fahrtenschreiber: Zusi-Verbindung {(verbunden ? "aufgebaut" : "getrennt")}"); // 8.8.6-osm.141 // 8.8.6-osm.142
      _log.Info($"Fahrtenschreiber: Zusi-Verbindung {(verbunden ? "aufgebaut" : "getrennt")}, Zug {GefahrenerZug?.Gattung}{GefahrenerZug?.Nummer}"); // 8.8.6-osm.142
      Melden(); // 8.8.6-osm.141
    }

    public static void Verarbeite(FtdDataReceivedEventArgs f) // 8.8.6-osm.141
    {
      if (f?.Values == null) // 8.8.6-osm.141
        return; // 8.8.6-osm.141
      bool geaendert = false; // 8.8.6-osm.141
      foreach (FtdIdValuePair p in f.Values) // 8.8.6-osm.141
      {
        int id = Convert.ToInt32(p.ID); // 8.8.6-osm.141
        double wert; // 8.8.6-osm.141
        switch (id) // 8.8.6-osm.141
        {
          case IdGeschwindigkeit: // 8.8.6-osm.141
            if (Lese(p, out wert)) { GeschwindigkeitKmh = wert * 3.6; geaendert = true; } // 8.8.6-osm.141
            break; // 8.8.6-osm.141
          case IdStunde: // 8.8.6-osm.141
            if (Lese(p, out wert)) { _stunde = wert; } // 8.8.6-osm.141
            break; // 8.8.6-osm.141
          case IdMinute: // 8.8.6-osm.141
            if (Lese(p, out wert)) { _minute = wert; } // 8.8.6-osm.141
            break; // 8.8.6-osm.141
          case IdSekunde: // Sekunde kommt als letzter Zeitwert: Uhrzeit uebernehmen (wie im Python-Programm) // 8.8.6-osm.141
            if (Lese(p, out wert)) // 8.8.6-osm.141
            {
              _sekunde = wert; // 8.8.6-osm.141
              Uhrzeit = new TimeSpan(0, (int)_stunde, (int)_minute, (int)_sekunde); // 8.8.6-osm.141
              HatDaten = true; // 8.8.6-osm.141
              geaendert = true; // 8.8.6-osm.141
            }
            break; // 8.8.6-osm.141
          case IdWeg: // 8.8.6-osm.141
            //if (Lese(p, out wert)) { WegM = wert; geaendert = true; } // 8.8.6-osm.141 // 8.8.7-osm.246
            if (Lese(p, out wert)) { WegM = wert + LaufwegAmStart; geaendert = true; } // 8.8.7-osm.246
            break; // 8.8.6-osm.141
          case IdStreckenKm: // 8.8.6-osm.141
            if (Lese(p, out wert)) { StreckenKm = wert; geaendert = true; } // 8.8.6-osm.141
            break; // 8.8.6-osm.141
        }
      }
      if (geaendert) // 8.8.6-osm.141
      {
        Verbunden = true; // 8.8.6-osm.141
        Melden(); // 8.8.6-osm.141
      }
    }

    private static bool Lese(FtdIdValuePair p, out double wert) // 8.8.6-osm.141
    {
      try // 8.8.6-osm.141
      {
        wert = p.GetValue<double>(); // 8.8.6-osm.141
        return !double.IsNaN(wert); // 8.8.6-osm.141
      }
      catch // 8.8.6-osm.141
      {
        try // 8.8.6-osm.141
        {
          wert = p.GetValue<float>(); // 8.8.6-osm.141
          return true; // 8.8.6-osm.141
        }
        catch (Exception ex) // 8.8.6-osm.141
        {
          _log.Debug($"Fahrtenschreiber: Wert {p.ID} nicht lesbar: {ex.Message}"); // 8.8.6-osm.141
          wert = 0; // 8.8.6-osm.141
          return false; // 8.8.6-osm.141
        }
      }
    }

    private static void Melden() // 8.8.6-osm.141
    {
      try // 8.8.6-osm.141
      {
        Aktualisiert?.Invoke(null, EventArgs.Empty); // 8.8.6-osm.141
      }
      catch (Exception ex) // 8.8.6-osm.141
      {
        _log.Error($"Fahrtenschreiber: Fehler bei der Anzeige der Live-Daten: {ex}"); // 8.8.6-osm.141
      }
    }
  }
}
