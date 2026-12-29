// kachelcache.cs - Version: 8.8.7-osm.225 (2026-12-29) - neu: Kartenspeicher auf der Platte begrenzen (Issue 93)
using System;
using System.IO;
using System.Linq;

/// <summary>Begrenzt den Plattenplatz der gespeicherten Kartenkacheln.</summary>
public static class KachelCache
{
  /// <summary>Loescht die aeltesten Kacheln, bis noch 80 % der Grenze belegt sind; darunter bleibt alles.</summary>
  /// <returns>Anzahl der geloeschten Dateien</returns>
  public static int Begrenze(string ordner, long maxBytes)
  {
    try
    {
      if (!Directory.Exists(ordner))
        return 0;
      var dateien = new DirectoryInfo(ordner).EnumerateFiles("*.png", SearchOption.AllDirectories)
        .Select(f => (Pfad: f.FullName, Groesse: f.Length, Zeit: f.LastWriteTimeUtc)).ToList();
      long summe = dateien.Sum(d => d.Groesse);
      if (summe <= maxBytes)
        return 0;
      long ziel = maxBytes / 5 * 4;
      int anzahl = 0;
      foreach (var datei in dateien.OrderBy(d => d.Zeit))
      {
        if (summe <= ziel)
          break;
        try
        {
          File.Delete(datei.Pfad);
          summe -= datei.Groesse;
          anzahl++;
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { } // gerade benutzt: bleibt
      }
      return anzahl;
    }
    catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
    {
      return 0; // Aufraeumen ist optional
    }
  }
}
