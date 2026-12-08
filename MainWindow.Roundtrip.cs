// MainWindow.Roundtrip.cs - Version: 8.8.6-osm.109 (2026-12-08) - ZusiKlassenLib 8.1.0 (NuGet) statt eigenem Ordner ZusiKlassenlib2
// MainWindow.Roundtrip.cs - Version: 8.8.4-osm.40 (2026-11-27) - neu: Menue Tools > "Fahrplandateien prüfen (Lesen/Schreiben)…"
// Name:        MainWindow.Roundtrip.cs
// Path:        MainWindow.Roundtrip.cs
// Author:      Harold Linke
// History of Change:
//   8.8.4-osm.40  2026-11-27  neu: liest alle .fpn/.trn-Dateien, schreibt sie mit der Klassenbibliothek in den Speicher,
//                             vergleicht mit dem Original und zeigt einen Bericht an

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using ZusiKlassenLib; // 8.8.6-osm.109
using ZusiKlassenLib.Common; // 8.8.6-osm.109

namespace ZusiStart
{
  public partial class MainWindow
  {
    private bool m_roundtripLaeuft;

    private async void RoundtripPruefung_Click(object sender, RoutedEventArgs e)
    {
      if (m_roundtripLaeuft)
        return;

      // alle Fahrplan- und Zugdateien aus den Zusi-Datenverzeichnissen
      var verzeichnisse = Zusi.DataPath
          .Where(p => !string.IsNullOrEmpty(p))
          .Select(p => Path.Combine(p, "Timetables"))
          .Where(Directory.Exists)
          .Distinct(StringComparer.OrdinalIgnoreCase)
          .ToList();
      if (verzeichnisse.Count == 0)
      {
        System.Windows.MessageBox.Show("Es wurde kein Zusi-Fahrplanverzeichnis gefunden.", "Fahrplandateien prüfen");
        return;
      }

      var antwort = System.Windows.MessageBox.Show(
          "Alle Fahrplan- (.fpn) und Zugdateien (.trn) werden gelesen und mit der Klassenbibliothek wieder geschrieben " +
          "(nur im Speicher, keine Datei wird verändert). Danach wird ein Bericht mit allen Unterschieden angezeigt.\n\n" +
          "Verzeichnisse:\n" + string.Join("\n", verzeichnisse) + "\n\nDas kann einige Minuten dauern. Starten?",
          "Fahrplandateien prüfen", MessageBoxButton.YesNo, MessageBoxImage.Question);
      if (antwort != MessageBoxResult.Yes)
        return;

      m_roundtripLaeuft = true;
      using var cts = new CancellationTokenSource();
      var (fenster, text, balken) = ErzeugeRoundtripFortschritt(cts);
      fenster.Show();
      var stoppuhr = Stopwatch.StartNew();
      try
      {
        text.Text = "Dateien suchen …";
        var dateien = await System.Threading.Tasks.Task.Run(() => verzeichnisse
            .SelectMany(v => Directory.EnumerateFiles(v, "*.*", SearchOption.AllDirectories))
            .Where(RoundtripPruefung.KannPruefen)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList());

        balken.Maximum = Math.Max(1, dateien.Count);
        var ergebnisse = new ConcurrentBag<RoundtripErgebnis>();
        int fertig = 0;

        var fortschritt = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        fortschritt.Tick += (s, a) =>
        {
          balken.Value = fertig;
          text.Text = $"{fertig} von {dateien.Count} Dateien geprüft …";
        };
        fortschritt.Start();

        await System.Threading.Tasks.Task.Run(() =>
        {
          var optionen = new System.Threading.Tasks.ParallelOptions
          {
            CancellationToken = cts.Token,
            MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2)
          };
          try
          {
            System.Threading.Tasks.Parallel.ForEach(dateien, optionen, datei =>
            {
              ergebnisse.Add(RoundtripPruefung.PruefeDatei(datei));
              Interlocked.Increment(ref fertig);
            });
          }
          catch (OperationCanceledException)
          {
            // abgebrochen: Bericht ueber die bisher geprueften Dateien
          }
        });
        fortschritt.Stop();

        string titel = $"ZusiStart – Roundtrip-Prüfung der Fahrplandateien, {DateTime.Now:dd.MM.yyyy HH:mm}"
            + (cts.IsCancellationRequested ? " (abgebrochen)" : "")
            + $", Dauer {stoppuhr.Elapsed:mm\\:ss}";
        string bericht = RoundtripPruefung.ErstelleBericht(ergebnisse.ToList(), titel);

        string ordner = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ZusiStart");
        Directory.CreateDirectory(ordner);
        string datei = Path.Combine(ordner, $"Roundtrip_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
        await File.WriteAllTextAsync(datei, bericht, System.Text.Encoding.UTF8);
        _log.Info($"Roundtrip-Prüfung: {ergebnisse.Count} Dateien, Bericht: {datei}");

        fenster.Close();
        try
        {
          Process.Start(new ProcessStartInfo(datei) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
          _log.Warn("Bericht öffnen: " + ex.Message);
          System.Windows.MessageBox.Show("Der Bericht wurde gespeichert:\n" + datei, "Fahrplandateien prüfen");
        }
      }
      catch (Exception ex)
      {
        _log.Error("Roundtrip-Prüfung: " + ex);
        System.Windows.MessageBox.Show("Fehler bei der Prüfung: " + ex.Message, "Fahrplandateien prüfen");
      }
      finally
      {
        if (fenster.IsVisible)
          fenster.Close();
        m_roundtripLaeuft = false;
      }
    }

    /// <summary>Kleines Fenster mit Fortschrittsbalken und Abbrechen-Button.</summary>
    private (System.Windows.Window Fenster, TextBlock Text, ProgressBar Balken) ErzeugeRoundtripFortschritt(CancellationTokenSource cts)
    {
      var text = new TextBlock { Text = "…", Margin = new Thickness(0, 0, 0, 8) };
      var balken = new ProgressBar { Height = 18, Minimum = 0, Maximum = 1 };
      var abbrechen = new System.Windows.Controls.Button
      {
        Content = "Abbrechen",
        Padding = new Thickness(12, 2, 12, 2),
        Margin = new Thickness(0, 12, 0, 0),
        HorizontalAlignment = System.Windows.HorizontalAlignment.Right
      };
      var panel = new StackPanel { Margin = new Thickness(16) };
      panel.Children.Add(text);
      panel.Children.Add(balken);
      panel.Children.Add(abbrechen);
      var fenster = new System.Windows.Window
      {
        Title = "Fahrplandateien prüfen",
        Content = panel,
        Width = 420,
        SizeToContent = SizeToContent.Height,
        ResizeMode = ResizeMode.NoResize,
        WindowStartupLocation = WindowStartupLocation.CenterOwner,
        Owner = this,
        ShowInTaskbar = false
      };
      abbrechen.Click += (s, a) =>
      {
        cts.Cancel();
        abbrechen.IsEnabled = false;
        text.Text = "Wird abgebrochen …";
      };
      return (fenster, text, balken);
    }
  }
}
