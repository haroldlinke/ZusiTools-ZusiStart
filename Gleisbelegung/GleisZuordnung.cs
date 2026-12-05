// GleisZuordnung.cs - Version: 8.8.5-osm.99 (2026-12-05) - neu: gemeinsame Gleisbestimmung (Signal -> Gleis/Richtung) fuer Gleisbelegungsplan und Bildfahrplan
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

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
      string safe = (stationName ?? "") // 8.8.5-osm.99
          .Trim() // 8.8.5-osm.99
          .Replace(" ", "_") // 8.8.5-osm.99
          .Replace("/", "_") // 8.8.5-osm.99
          .Replace("\\", "_"); // 8.8.5-osm.99

      string dir = Path.Combine( // 8.8.5-osm.99
          Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), // 8.8.5-osm.99
          "ZusiStart", // 8.8.5-osm.99
          "SignalMappings"); // 8.8.5-osm.99

      if (!Directory.Exists(dir)) // 8.8.5-osm.99
        Directory.CreateDirectory(dir); // 8.8.5-osm.99

      return Path.Combine(dir, $"SignalGleisMapping_{safe}.csv"); // 8.8.5-osm.99
    }

    public void Laden() // 8.8.5-osm.99
    {
      _signalMap.Clear(); // 8.8.5-osm.99

      if (!File.Exists(MappingDatei)) // 8.8.5-osm.99
        return; // 8.8.5-osm.99

      foreach (var line in File.ReadAllLines(MappingDatei).Skip(1)) // 8.8.5-osm.99
      {
        var parts = line.Split(','); // 8.8.5-osm.99
        if (parts.Length >= 2 && int.TryParse(parts[1], out int gleis)) // 8.8.5-osm.99
        {
          string richtung = parts.Length >= 3 ? parts[2] : ""; // 8.8.5-osm.99
          _signalMap[parts[0]] = new SignalMapping // 8.8.5-osm.99
          {
            Gleis = gleis, // 8.8.5-osm.99
            Richtung = richtung // 8.8.5-osm.99
          };
        }
      }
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
      if (!File.Exists(MappingDatei)) // 8.8.5-osm.99
        File.WriteAllText(MappingDatei, "Signal,Gleis,Richtung\n"); // 8.8.5-osm.99

      using (var sw = new StreamWriter(MappingDatei, append: true)) // 8.8.5-osm.99
      {
        sw.WriteLine($"{signal},{gleis},{richtung}"); // 8.8.5-osm.99
      }
    }
  }
}
