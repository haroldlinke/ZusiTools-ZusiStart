// TempFahrplanDateien.cs - Version: 8.8.7-osm.222 (2026-12-29) - neu: eindeutige Dateinamen und sichere Ordner fuer den Startfahrplan im Temp-Ordner (Issues 87, 88)
using System;
using System.Collections.Generic;
using System.IO;

namespace ZusiStart.Data
{
  /// <summary>
  /// Dateinamen und Ordner fuer den Fahrplan, den ZusiStart zum Zugstart im Temp-Ordner von Zusi zusammenstellt.
  /// Ein Objekt gilt fuer einen Fahrplan und merkt sich die schon vergebenen Namen.
  /// </summary>
  public class TempFahrplanDateien
  {
    private readonly Dictionary<string, string> _vergeben = new(StringComparer.OrdinalIgnoreCase); // Dateiname -> Quelldatei

    /// <summary>Name der Zugdatei aus Gattung und Nummer; bei gleichem Namen mit laufender Nummer.</summary>
    public string Zugdatei(string? gattung, string? nummer)
    {
      string name = (gattung ?? "") + (nummer ?? "");
      foreach (char c in "\\/:*?\"<>|")
        name = name.Replace(c, '_');
      if (string.IsNullOrWhiteSpace(name))
        name = Guid.NewGuid().ToString("N");
      return Eindeutig(name, ".trn", null);
    }

    /// <summary>Name fuer die Kopie einer Datei; dieselbe Quelle bekommt immer denselben Namen.</summary>
    public string Kopie(string quelle)
    {
      string datei = quelle.Substring(quelle.LastIndexOfAny(new[] { '\\', '/' }) + 1);
      int punkt = datei.IndexOf('.'); // "RB1234.timetable.xml"
      return punkt > 0 ? Eindeutig(datei.Substring(0, punkt), datei.Substring(punkt), quelle) : Eindeutig(datei, "", quelle);
    }

    private string Eindeutig(string name, string endung, string? quelle)
    {
      for (int i = 1; ; i++)
      {
        string datei = (i == 1 ? name : name + "_" + i) + endung;
        if (!_vergeben.TryGetValue(datei, out string? vorhanden))
        {
          _vergeben[datei] = quelle ?? "";
          return datei;
        }
        if (quelle != null && string.Equals(vorhanden, quelle, StringComparison.OrdinalIgnoreCase))
          return datei;
      }
    }

    /// <summary>
    /// "Timetables\Land\Gruppe" -> "Temp\Land\Gruppe" (Gross-/Kleinschreibung egal);
    /// null, wenn der Ordner nicht unter "Timetables" liegt.
    /// </summary>
    public static string? TempOrdnerZu(string? relativerOrdner)
    {
      const string Fahrplaene = "Timetables\\";
      string ordner = (relativerOrdner ?? "").Replace('/', '\\').Trim('\\');
      return ordner.StartsWith(Fahrplaene, StringComparison.OrdinalIgnoreCase) ? "Temp\\" + ordner.Substring(Fahrplaene.Length) : null;
    }

    /// <summary>Darf der Ordner geleert werden? Nur Unterordner von "Temp" im Zusi-Datenordner, nie "Temp" selbst.</summary>
    public static bool DarfGeleertWerden(string ordner, string zusiDatenordner)
    {
      if (string.IsNullOrWhiteSpace(ordner) || string.IsNullOrWhiteSpace(zusiDatenordner))
        return false;
      string temp = Path.GetFullPath(Path.Combine(zusiDatenordner, "Temp")).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
      string ziel = Path.GetFullPath(ordner).TrimEnd(Path.DirectorySeparatorChar);
      return ziel.Length > temp.Length && ziel.StartsWith(temp, StringComparison.OrdinalIgnoreCase);
    }
  }
}
