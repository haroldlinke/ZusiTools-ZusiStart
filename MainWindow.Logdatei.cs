// MainWindow.Logdatei.cs - Version: 8.8.4-osm.72 (2026-11-30) - neu: Menue Info > "Logdatei öffnen", "Log-Ordner öffnen"
// Name:        MainWindow.Logdatei.cs
// Path:        MainWindow.Logdatei.cs
// Author:      Harold Linke
// History of Change:
//   8.8.4-osm.72  2026-11-30  neu: oeffnet die aktuelle log4net-Logdatei im Standard-Editor bzw. den Ordner im Explorer

using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;

namespace ZusiStart
{
  public partial class MainWindow
  {
    /// <summary>Pfad der Logdatei, in die log4net gerade schreibt (null, wenn keine Datei konfiguriert ist).</summary>
    private static string? AktuelleLogdatei()
    {
      try
      {
        var repo = log4net.LogManager.GetRepository(System.Reflection.Assembly.GetEntryAssembly() ?? typeof(MainWindow).Assembly);
        return repo.GetAppenders()
                   .OfType<log4net.Appender.FileAppender>()
                   .Select(a => a.File)
                   .FirstOrDefault(f => !string.IsNullOrEmpty(f));
      }
      catch (Exception ex)
      {
        _log.Error("Logdatei ermitteln fehlgeschlagen", ex);
        return null;
      }
    }

    private void LogdateiOeffnen_Click(object sender, RoutedEventArgs e)
    {
      var datei = AktuelleLogdatei();
      if (datei == null || !File.Exists(datei))
      {
        MessageBox.Show(this, "Die Logdatei wurde nicht gefunden." + (datei != null ? "\r\n" + datei : ""), "Logdatei öffnen",
                        MessageBoxButton.OK, MessageBoxImage.Information);
        return;
      }
      try
      {
        _log.Info("Logdatei öffnen: " + datei);
        // log4net schreibt mit MinimalLock, die Datei kann daher parallel gelesen werden
        Process.Start(new ProcessStartInfo(datei) { UseShellExecute = true });
      }
      catch (Exception)
      {
        // keine Verknuepfung fuer .log vorhanden: mit Notepad oeffnen
        try { Process.Start(new ProcessStartInfo("notepad.exe", "\"" + datei + "\"") { UseShellExecute = true }); }
        catch (Exception ex2)
        {
          _log.Error("Logdatei öffnen fehlgeschlagen", ex2);
          MessageBox.Show(this, "Die Logdatei konnte nicht geöffnet werden:\r\n" + ex2.Message, "Logdatei öffnen",
                          MessageBoxButton.OK, MessageBoxImage.Warning);
        }
      }
    }

    private void LogOrdnerOeffnen_Click(object sender, RoutedEventArgs e)
    {
      var datei = AktuelleLogdatei();
      var ordner = datei != null ? Path.GetDirectoryName(datei) : null;
      if (string.IsNullOrEmpty(ordner) || !Directory.Exists(ordner))
      {
        MessageBox.Show(this, "Der Log-Ordner wurde nicht gefunden.", "Log-Ordner öffnen",
                        MessageBoxButton.OK, MessageBoxImage.Information);
        return;
      }
      try
      {
        // Explorer oeffnen und die aktuelle Logdatei markieren
        var args = File.Exists(datei) ? "/select,\"" + datei + "\"" : "\"" + ordner + "\"";
        Process.Start(new ProcessStartInfo("explorer.exe", args) { UseShellExecute = true });
      }
      catch (Exception ex)
      {
        _log.Error("Log-Ordner öffnen fehlgeschlagen", ex);
      }
    }
  }
}
