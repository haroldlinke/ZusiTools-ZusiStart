// LogVerwaltung.cs - Version: 8.8.7-osm.225 (2026-12-29) - neu: ausfuehrliches Log per Option, alte Tageslogs loeschen (Issue 93)
using System;
using System.IO;
using System.Text.RegularExpressions;
using log4net;
using log4net.Core;
using log4net.Repository.Hierarchy;

namespace ZusiStart
{
  /// <summary>Umfang und Aufbewahrung der Logdateien.</summary>
  public static class LogVerwaltung
  {
    public const int AufbewahrungTage = 30;

    private static Level? s_vorgabe; // Stufe aus der log4net-Datei

    /// <summary>Schaltet die Debug-Zeilen ein oder zurueck auf die Vorgabe der log4net-Datei.</summary>
    public static void SetzeAusfuehrlich(bool ausfuehrlich)
    {
      if (LogManager.GetRepository(typeof(LogVerwaltung).Assembly) is not Hierarchy log)
        return;
      s_vorgabe ??= log.Root.Level;
      log.Root.Level = ausfuehrlich ? Level.Debug : s_vorgabe;
      log.RaiseConfigurationChanged(EventArgs.Empty);
    }

    /// <summary>Loescht Tageslogs (ZusiStart.log.JJJJ-MM-TT), die seit der angegebenen Zahl von Tagen nicht geaendert wurden.</summary>
    /// <returns>Anzahl der geloeschten Dateien</returns>
    public static int LoescheAlte(string ordner, int tage = AufbewahrungTage)
    {
      int anzahl = 0;
      try
      {
        if (!Directory.Exists(ordner))
          return 0;
        DateTime grenze = DateTime.UtcNow.AddDays(-tage);
        foreach (var datei in new DirectoryInfo(ordner).GetFiles("ZusiStart.log.*"))
        {
          if (!Regex.IsMatch(datei.Name, @"^ZusiStart\.log\.\d{4}-\d{2}-\d{2}$", RegexOptions.IgnoreCase) || datei.LastWriteTimeUtc >= grenze)
            continue;
          try
          {
            datei.Delete();
            anzahl++;
          }
          catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { } // naechstes Mal
        }
      }
      catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { } // Aufraeumen ist optional
      return anzahl;
    }
  }
}
