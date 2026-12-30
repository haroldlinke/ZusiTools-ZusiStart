// GleisZuordnung.cs - Version: 8.8.7-osm.228 (2026-12-30) - Signalnamen mit Komma und alle in Dateinamen verbotenen Zeichen (Fund 32)
// GleisZuordnung.cs - Version: 8.8.5-osm.99 (2026-12-05) - neu: gemeinsame Gleisbestimmung (Signal -> Gleis/Richtung) fuer Gleisbelegungsplan und Bildfahrplan
using log4net; // 8.8.7-osm.228
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text; // 8.8.7-osm.228
using System.Text.RegularExpressions;
using ZusiStart.Miscellaneous; // 8.8.7-osm.228

namespace ZusiStart.Gleisbelegung
{
  /// <summary>
  /// Bestimmt zu einem Fahrplansignal eines Bahnhofs die Gleisnummer und die Richtung. // 8.8.5-osm.99
  /// 1. benutzerdefinierte Zuordnung aus SignalGleisMapping_&lt;Bahnhof&gt;.csv (Signal-Gleis-Editor) // 8.8.5-osm.99
  /// 2. sonst automatisch: letzte Ziffernfolge im Signalnamen = Gleis, Buchstabe davor = Richtung // 8.8.5-osm.99
  /// Wird vom Gleisbelegungsplan und vom Bildfahrplan benutzt, damit beide dieselben Gleise zeigen. // 8.8.5-osm.99
  /// </summary>
  public class GleisZuordnung // 8.8.5-osm.99
  {
    private class SignalMapping // 8.8.5-osm.99
    {
      public int Gleis { get; set; } // 8.8.5-osm.99
      public string Richtung { get; set; } // 8.8.5-osm.99
    }

    private static readonly ILog _log = LogManager.GetLogger(typeof(GleisZuordnung)); // 8.8.7-osm.228
    private const string Kopfzeile = "Signal,Gleis,Richtung"; // 8.8.7-osm.228
    private readonly Dictionary<string, SignalMapping> _signalMap = new(); // 8.8.5-osm.99

    public string StationName { get; } // 8.8.5-osm.99
    public string MappingDatei { get; } // 8.8.5-osm.99

    public GleisZuordnung(string stationName) // 8.8.5-osm.99
    {
      StationName = stationName ?? ""; // 8.8.5-osm.99
      MappingDatei = GetMappingFileForStation(StationName); // 8.8.5-osm.99
      Laden(); // 8.8.5-osm.99
    }

    // Datei der benutzerdefinierten Zuordnung je Bahnhof (unveraendert aus GleisbelegungControl uebernommen) // 8.8.5-osm.99
    public static string GetMappingFileForStation(string stationName) // 8.8.5-osm.99
    {
      //string safe = (stationName ?? "") // 8.8.5-osm.99 // 8.8.7-osm.228
          //.Trim() // 8.8.5-osm.99 // 8.8.7-osm.228
          //.Replace(" ", "_") // 8.8.5-osm.99 // 8.8.7-osm.228
          //.Replace("/", "_") // 8.8.5-osm.99 // 8.8.7-osm.228
          //.Replace("\\", "_"); // 8.8.5-osm.99 // 8.8.7-osm.228
      string safe = SichererName(stationName); // 8.8.7-osm.228

      string dir = Path.Combine( // 8.8.5-osm.99
          Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), // 8.8.5-osm.99
          "ZusiStart", // 8.8.5-osm.99
          "SignalMappings"); // 8.8.5-osm.99

      if (!Directory.Exists(dir)) // 8.8.5-osm.99
        Directory.CreateDirectory(dir); // 8.8.5-osm.99

      return Path.Combine(dir, $"SignalGleisMapping_{safe}.csv"); // 8.8.5-osm.99
    }

    // Bahnhofsname als Teil eines Dateinamens; Leerzeichen und Schraegstriche wie bisher, damit vorhandene Dateien gefunden werden
    public static string SichererName(string stationName) // 8.8.7-osm.228
    { // 8.8.7-osm.228
      var sb = new StringBuilder(); // 8.8.7-osm.228
      foreach (char c in (stationName ?? "").Trim()) // 8.8.7-osm.228
        sb.Append(c == ' ' || c < ' ' || "<>:\"/\\|?*".Contains(c) ? '_' : c); // 8.8.7-osm.228
      return sb.ToString(); // 8.8.7-osm.228
    } // 8.8.7-osm.228

    // eine Zeile der Zuordnungsdatei; Werte mit Komma oder Anfuehrungszeichen stehen in Anfuehrungszeichen
    public static string CsvZeile(string signal, int gleis, string richtung) // 8.8.7-osm.228
    { // 8.8.7-osm.228
      return $"{CsvFeld(signal)},{gleis},{CsvFeld(richtung)}"; // 8.8.7-osm.228
    } // 8.8.7-osm.228

    private static string CsvFeld(string wert) // 8.8.7-osm.228
    { // 8.8.7-osm.228
      wert = (wert ?? "").Replace("\r", " ").Replace("\n", " "); // 8.8.7-osm.228
      return wert.IndexOfAny(new[] { ',', '"' }) >= 0 ? "\"" + wert.Replace("\"", "\"\"") + "\"" : wert; // 8.8.7-osm.228
    } // 8.8.7-osm.228

    public static bool LiesCsvZeile(string zeile, out string signal, out int gleis, out string richtung) // 8.8.7-osm.228
    { // 8.8.7-osm.228
      signal = ""; // 8.8.7-osm.228
      gleis = 0; // 8.8.7-osm.228
      richtung = ""; // 8.8.7-osm.228
      var felder = new List<string>(); // 8.8.7-osm.228
      bool mitAnfuehrung = zeile.StartsWith("\""); // 8.8.7-osm.228
      if (mitAnfuehrung) // 8.8.7-osm.228
      { // 8.8.7-osm.228
        var feld = new StringBuilder(); // 8.8.7-osm.228
        bool innen = false; // 8.8.7-osm.228
        for (int i = 0; i < zeile.Length; i++) // 8.8.7-osm.228
        { // 8.8.7-osm.228
          char c = zeile[i]; // 8.8.7-osm.228
          if (innen && c == '"' && i + 1 < zeile.Length && zeile[i + 1] == '"') // 8.8.7-osm.228
          { // 8.8.7-osm.228
            feld.Append('"'); // 8.8.7-osm.228
            i++; // 8.8.7-osm.228
          } // 8.8.7-osm.228
          else if (c == '"' && (innen || feld.Length == 0)) // 8.8.7-osm.228
            innen = !innen; // 8.8.7-osm.228
          else if (c == ',' && !innen) // 8.8.7-osm.228
          { // 8.8.7-osm.228
            felder.Add(feld.ToString()); // 8.8.7-osm.228
            feld.Clear(); // 8.8.7-osm.228
          } // 8.8.7-osm.228
          else // 8.8.7-osm.228
            feld.Append(c); // 8.8.7-osm.228
        } // 8.8.7-osm.228
        felder.Add(feld.ToString()); // 8.8.7-osm.228
      } // 8.8.7-osm.228
      else // 8.8.7-osm.228
      { // 8.8.7-osm.228
        felder.AddRange(zeile.Split(',')); // 8.8.7-osm.228
        // Dateien frueherer Versionen: Signalname mit Komma ohne Anfuehrungszeichen
        if (felder.Count > 3 && int.TryParse(felder[^2], out _)) // 8.8.7-osm.228
          felder = new List<string> { string.Join(",", felder.Take(felder.Count - 2)), felder[^2], felder[^1] }; // 8.8.7-osm.228
      } // 8.8.7-osm.228
      if (felder.Count < 2 || !int.TryParse(felder[1], out gleis)) // 8.8.7-osm.228
        return false; // 8.8.7-osm.228
      signal = felder[0]; // 8.8.7-osm.228
      if (felder.Count >= 3) // 8.8.7-osm.228
        richtung = felder[2].Trim('"'); // 8.8.7-osm.228
      return true; // 8.8.7-osm.228
    } // 8.8.7-osm.228

    public static List<(string Signal, int Gleis, string Richtung)> LiesDatei(string pfad) // 8.8.7-osm.228
    { // 8.8.7-osm.228
      var zeilen = new List<(string Signal, int Gleis, string Richtung)>(); // 8.8.7-osm.228
      if (!File.Exists(pfad)) // 8.8.7-osm.228
        return zeilen; // 8.8.7-osm.228
      foreach (var zeile in File.ReadAllLines(pfad).Skip(1)) // 8.8.7-osm.228
      { // 8.8.7-osm.228
        if (LiesCsvZeile(zeile, out string signal, out int gleis, out string richtung)) // 8.8.7-osm.228
          zeilen.Add((signal, gleis, richtung)); // 8.8.7-osm.228
      } // 8.8.7-osm.228
      return zeilen; // 8.8.7-osm.228
    } // 8.8.7-osm.228

    // Signale ohne Namen werden ausgelassen; der vorige Stand bleibt als .bak erhalten
    public static void SchreibeDatei(string pfad, IEnumerable<(string Signal, int Gleis, string Richtung)> zeilen) // 8.8.7-osm.228
    { // 8.8.7-osm.228
      var texte = zeilen.Where(z => !string.IsNullOrWhiteSpace(z.Signal)).Select(z => CsvZeile(z.Signal, z.Gleis, z.Richtung)); // 8.8.7-osm.228
      SichereDatei.SchreibeText(pfad, string.Join("\n", texte.Prepend(Kopfzeile)) + "\n"); // 8.8.7-osm.228
    } // 8.8.7-osm.228

    public void Laden() // 8.8.5-osm.99
    {
      _signalMap.Clear(); // 8.8.5-osm.99

      //if (!File.Exists(MappingDatei)) // 8.8.5-osm.99 // 8.8.7-osm.228
        //return; // 8.8.5-osm.99 // 8.8.7-osm.228

      //foreach (var line in File.ReadAllLines(MappingDatei).Skip(1)) // 8.8.5-osm.99 // 8.8.7-osm.228
      //{ // 8.8.7-osm.228
        //var parts = line.Split(','); // 8.8.5-osm.99 // 8.8.7-osm.228
        //if (parts.Length >= 2 && int.TryParse(parts[1], out int gleis)) // 8.8.5-osm.99 // 8.8.7-osm.228
        //{ // 8.8.7-osm.228
          //string richtung = parts.Length >= 3 ? parts[2] : ""; // 8.8.5-osm.99 // 8.8.7-osm.228
          //_signalMap[parts[0]] = new SignalMapping // 8.8.5-osm.99 // 8.8.7-osm.228
          //{ // 8.8.7-osm.228
            //Gleis = gleis, // 8.8.5-osm.99 // 8.8.7-osm.228
            //Richtung = richtung // 8.8.5-osm.99 // 8.8.7-osm.228
          //}; // 8.8.7-osm.228
        //} // 8.8.7-osm.228
      //} // 8.8.7-osm.228
      foreach (var zeile in LiesDatei(MappingDatei)) // 8.8.7-osm.228
        _signalMap[zeile.Signal] = new SignalMapping { Gleis = zeile.Gleis, Richtung = zeile.Richtung }; // 8.8.7-osm.228
    }

    // Gleis zu einem Signal: zuerst benutzerdefinierte Zuordnung, sonst automatisch; schreibt nichts // 8.8.5-osm.99
    public int? GleisFuerSignal(string signal) // 8.8.5-osm.99
    {
      if (string.IsNullOrWhiteSpace(signal)) // 8.8.5-osm.99
        return null; // 8.8.5-osm.99

      if (_signalMap.TryGetValue(signal, out var map)) // 8.8.5-osm.99
        return map.Gleis; // 8.8.5-osm.99

      return GleisAusSignalname(signal); // 8.8.5-osm.99
    }

    // Gleis und Richtung; neue, automatisch erkannte Signale werden in der CSV-Datei ergaenzt (wie bisher im Gleisbelegungsplan) // 8.8.5-osm.99
    public (int? gleis, string richtung) GetGleisUndRichtung(string signal, bool inDateiErgaenzen = true) // 8.8.5-osm.99
    {
      if (string.IsNullOrWhiteSpace(signal)) // 8.8.5-osm.99
        return (null, null); // 8.8.5-osm.99

      // 1. Benutzerdefinierte Zuordnung? // 8.8.5-osm.99
      if (_signalMap.TryGetValue(signal, out var map)) // 8.8.5-osm.99
        return (map.Gleis, map.Richtung); // 8.8.5-osm.99

      // 2. Automatische Gleisbestimmung // 8.8.5-osm.99
      int? gleis = GleisAusSignalname(signal); // 8.8.5-osm.99

      // 3. Automatische Richtungsbestimmung // 8.8.5-osm.99
      string richtung = RichtungAusSignalname(signal); // 8.8.5-osm.99

      if (gleis != null && inDateiErgaenzen) // 8.8.5-osm.99
      {
        // 4. Automatisch in CSV ergaenzen // 8.8.5-osm.99
        AppendMapping(signal, gleis.Value, richtung); // 8.8.5-osm.99

        _signalMap[signal] = new SignalMapping // 8.8.5-osm.99
        {
          Gleis = gleis.Value, // 8.8.5-osm.99
          Richtung = richtung // 8.8.5-osm.99
        };
      }

      return (gleis, richtung); // 8.8.5-osm.99
    }

    // Die LETZTE Ziffernfolge im Signalnamen ist die Gleisnummer // 8.8.5-osm.99
    public static int? GleisAusSignalname(string signal) // 8.8.5-osm.99
    {
      if (string.IsNullOrWhiteSpace(signal)) // 8.8.5-osm.99
        return null; // 8.8.5-osm.99

      var matches = Regex.Matches(signal, @"\d+"); // 8.8.5-osm.99
      if (matches.Count == 0) // 8.8.5-osm.99
        return null; // 8.8.5-osm.99

      string lastDigits = matches[matches.Count - 1].Value; // 8.8.5-osm.99
      if (int.TryParse(lastDigits, out int track)) // 8.8.5-osm.99
        return track; // 8.8.5-osm.99

      return null; // 8.8.5-osm.99
    }

    // Buchstabe direkt vor der letzten Ziffernfolge = Richtung // 8.8.5-osm.99
    public static string RichtungAusSignalname(string signal) // 8.8.5-osm.99
    {
      if (string.IsNullOrWhiteSpace(signal)) // 8.8.5-osm.99
        return null; // 8.8.5-osm.99

      var matches = Regex.Matches(signal, @"\d+"); // 8.8.5-osm.99
      if (matches.Count == 0) // 8.8.5-osm.99
        return null; // 8.8.5-osm.99

      var last = matches[matches.Count - 1]; // 8.8.5-osm.99
      int index = last.Index; // 8.8.5-osm.99

      if (index > 0) // 8.8.5-osm.99
      {
        char c = signal[index - 1]; // 8.8.5-osm.99
        if (char.IsLetter(c)) // 8.8.5-osm.99
        {
          char d = char.ToUpper(c); // 8.8.5-osm.99
          return d switch // 8.8.5-osm.99
          {
            'N' => "Norden", // 8.8.5-osm.99
            'P' => "Süden", // 8.8.5-osm.99
            'S' => "Süden", // 8.8.5-osm.99
            'A' => "Osten", // 8.8.5-osm.99
            'B' => "Westen", // 8.8.5-osm.99
            _ => "?" // 8.8.5-osm.99
          };
        }
      }

      return "?"; // 8.8.5-osm.99
    }

    private void AppendMapping(string signal, int gleis, string richtung) // 8.8.5-osm.99
    {
      //if (!File.Exists(MappingDatei)) // 8.8.5-osm.99 // 8.8.7-osm.228
        //File.WriteAllText(MappingDatei, "Signal,Gleis,Richtung\n"); // 8.8.5-osm.99 // 8.8.7-osm.228

      //using (var sw = new StreamWriter(MappingDatei, append: true)) // 8.8.5-osm.99 // 8.8.7-osm.228
      try // 8.8.7-osm.228
      {
        //sw.WriteLine($"{signal},{gleis},{richtung}"); // 8.8.5-osm.99 // 8.8.7-osm.228
        if (!File.Exists(MappingDatei)) // 8.8.7-osm.228
          File.WriteAllText(MappingDatei, Kopfzeile + "\n"); // 8.8.7-osm.228
        File.AppendAllText(MappingDatei, CsvZeile(signal, gleis, richtung) + Environment.NewLine); // 8.8.7-osm.228
      }
      catch (Exception ex) // z. B. Datei gerade in einem anderen Programm offen: Zuordnung gilt trotzdem // 8.8.7-osm.228
      { // 8.8.7-osm.228
        _log.Warn("Gleiszuordnung nicht ergaenzt: " + MappingDatei, ex); // 8.8.7-osm.228
      } // 8.8.7-osm.228
    }
  }
}
