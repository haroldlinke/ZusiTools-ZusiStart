// SichereDatei.cs - Version: 8.8.7-osm.215 (2026-12-29) - neu: Dateien ueber eine Zwischendatei speichern, beschaedigte Dateien aus der Sicherung lesen
using log4net;
using System;
using System.Collections.Generic;
using System.IO;
using ZusiStart.Data;

namespace ZusiStart.Miscellaneous
{
  /// <summary>
  /// Speichern und Lesen von Einstellungen und Listen ohne Datenverlust:
  /// geschrieben wird in "Datei.tmp", erst eine vollstaendige Datei ersetzt das Original; der vorige Stand bleibt als "Datei.bak".
  /// </summary>
  public static class SichereDatei
  {
    private static readonly ILog _log = LogManager.GetLogger(typeof(SichereDatei));
    private static readonly HashSet<string> _nichtGelesen = new(StringComparer.OrdinalIgnoreCase); // vorhandene Dateien, deren Inhalt nicht uebernommen ist

    /// <summary>Speichert ueber eine Zwischendatei; schreiben bekommt deren Pfad. Bei einem Fehler bleibt das Original unveraendert.</summary>
    public static void Schreibe(string pfad, Action<string> schreiben, bool sicherung = true)
    {
      string? ordner = Path.GetDirectoryName(Path.GetFullPath(pfad));
      if (!string.IsNullOrEmpty(ordner))
        Directory.CreateDirectory(ordner);

      string tmp = pfad + ".tmp";
      try
      {
        schreiben(tmp);
        using (var fs = new FileStream(tmp, FileMode.Open, FileAccess.ReadWrite))
        {
          if (fs.Length == 0)
            throw new IOException("Die Zwischendatei ist leer: " + tmp);
          fs.Flush(true); // auf den Datentraeger, bevor das Original ersetzt wird
        }
        lock (_nichtGelesen)
        {
          // der Inhalt fehlt im Programm (z. B. Datei war gesperrt): vor dem Ueberschreiben aufheben
          if (_nichtGelesen.Contains(pfad) && File.Exists(pfad))
            File.Copy(pfad, pfad + ".defekt", overwrite: true);
          _nichtGelesen.Remove(pfad);
        }
        if (sicherung && File.Exists(pfad))
          File.Copy(pfad, pfad + ".bak", overwrite: true);
        File.Move(tmp, pfad, overwrite: true);
      }
      catch
      {
        try
        {
          File.Delete(tmp);
        }
        catch (Exception ex)
        {
          _log.Error("Zwischendatei nicht geloescht: " + ex.Message);
        }
        throw;
      }
    }

    public static void SchreibeText(string pfad, string text)
    {
      Schreibe(pfad, tmp => File.WriteAllText(tmp, text));
    }

    /// <summary>
    /// Liest eine Datei; ist sie beschaedigt, wird der vorige Stand (.bak) gelesen und wiederhergestellt.
    /// Die beschaedigte Datei bleibt als ".defekt" liegen, der Anwender bekommt einen Hinweis.
    /// false: keine Datei vorhanden oder nichts davon lesbar - dann gelten die Standardwerte.
    /// </summary>
    public static bool Lies<T>(string pfad, string bezeichnung, Func<string, T> lesen, out T? ergebnis)
    {
      ergebnis = default;
      if (!File.Exists(pfad))
        return false;

      bool nurGesperrt;
      try
      {
        ergebnis = lesen(pfad);
        return true;
      }
      catch (Exception ex)
      {
        _log.Error($"{bezeichnung}: {pfad} ist nicht lesbar: {ex}");
        nurGesperrt = ex is IOException || ex is UnauthorizedAccessException; // Datei selbst ist vermutlich in Ordnung
      }

      bool aufgehoben = false;
      if (!nurGesperrt)
      {
        try
        {
          File.Copy(pfad, pfad + ".defekt", overwrite: true);
          aufgehoben = true;
        }
        catch (Exception ex)
        {
          _log.Error($"{bezeichnung}: beschaedigte Datei nicht aufgehoben: {ex.Message}");
        }
      }

      string bak = pfad + ".bak";
      if (File.Exists(bak))
      {
        try
        {
          ergebnis = lesen(bak);
          if (aufgehoben)
            File.Copy(bak, pfad, overwrite: true);
          Meldung.Zeige(string.Format(LocalizationManager.Translate("{0}: Die Datei war nicht lesbar. ZusiStart verwendet den vorigen gespeicherten Stand."), bezeichnung) + "\n" + pfad);
          return true;
        }
        catch (Exception ex)
        {
          _log.Error($"{bezeichnung}: Sicherung {bak} ist nicht verwendbar: {ex}");
          ergebnis = default;
        }
      }

      if (aufgehoben)
      {
        try
        {
          File.Delete(pfad);
        }
        catch (Exception ex)
        {
          _log.Error($"{bezeichnung}: beschaedigte Datei nicht entfernt: {ex.Message}");
        }
      }
      else
      {
        lock (_nichtGelesen)
          _nichtGelesen.Add(pfad);
      }
      Meldung.Zeige(string.Format(LocalizationManager.Translate("{0}: Die Datei ist nicht lesbar und es gibt keine Sicherung. ZusiStart verwendet die Standardwerte."), bezeichnung) + "\n" + pfad);
      return false;
    }
  }
}
