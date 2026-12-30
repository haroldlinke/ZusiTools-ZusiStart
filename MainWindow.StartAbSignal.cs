// MainWindow.StartAbSignal.cs - Version: 8.8.7-osm.233 (2026-12-30) - neu: "Fahrt ab Signal ..." (Startstelle auswaehlen, Zug gekuerzt starten)
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Xml.Linq;
using ZusiKlassenLib;
using ZusiKlassenLib.Fahrplan;
using ZusiKlassenLib.TimeTable;
using ZusiStart.Data;
using ZusiStart.Dialogs;
using ZusiStart.Miscellaneous;

namespace ZusiStart
{
  public partial class MainWindow
  {
    public static readonly RoutedUICommand StartAbSignalCommand = new("Fahrt ab Signal …", "StartAbSignalCommand", typeof(MainWindow));

    // Fahrstrassen je Modul: Schluessel ist der volle Pfad, gueltig solange sich die Datei nicht aendert
    private static readonly ConcurrentDictionary<string, (DateTime Stand, List<Startfahrstrasse> Liste)> s_startfahrstrassen = new(StringComparer.OrdinalIgnoreCase);
    private bool m_startstellenLaden;

    private void OnCanStartAbSignal(object sender, CanExecuteRoutedEventArgs e)
      => e.CanExecute = !m_startstellenLaden && DataManager.Instance.CurrentTrain != null && DataManager.Instance.options?.RemoteZusi != true;

    private async void OnStartAbSignal(object sender, ExecutedRoutedEventArgs e)
    {
      Zug zug = DataManager.Instance.CurrentTrain;
      if (zug == null || m_startstellenLaden)
        return;
      m_startstellenLaden = true;
      Mouse.OverrideCursor = Cursors.Wait;
      List<Startstelle> stellen;
      try
      {
        TimeTable timeTable = DataManager.Instance.GetTimeTableOfTrain(zug);
        string fahrplanDatei = timeTable?.GetDocument()?.Filename ?? zug.FahrplanDatei.FullPath;
        string zugDatei = zug.GetDocument().Filename;
        string gattung = zug.Gattung;
        string nummer = zug.Nummer;
        DateTime? startzeit = zug.Aufgleiszeit;
        stellen = await Task.Run(() => ErmittleStartstellen(fahrplanDatei, zugDatei, gattung, nummer, startzeit));
      }
      catch (Exception ex)
      {
        Meldung.Zeige(LocalizationManager.Translate("Die Startstellen des Zuges konnten nicht ermittelt werden."), ex);
        return;
      }
      finally
      {
        Mouse.OverrideCursor = null;
        m_startstellenLaden = false;
        CommandManager.InvalidateRequerySuggested();
      }

      if (stellen.Count == 0)
      {
        MessageBox.Show(this, LocalizationManager.Translate("Für diesen Zug gibt es kein Signal, an dem die Fahrt später beginnen kann."), "ZusiStart", MessageBoxButton.OK, MessageBoxImage.Information);
        return;
      }
      var dialog = new StartAbSignalDialog($"{zug.Gattung} {zug.Nummer}", stellen) { Owner = this };
      if (dialog.ShowDialog() == true && dialog.Auswahl is Startstelle stelle)
      {
        _log.Info($"Fahrt ab Signal: {zug.Gattung} {zug.Nummer} vor {stelle.Betriebsstelle} {stelle.Signal} um {stelle.ZeitText}, Startfahrstrasse \"{stelle.Fahrstrasse}\"");
        OnStartTrain(zug, stelle);
      }
    }

    private static List<Startstelle> ErmittleStartstellen(string fahrplanDatei, string zugDatei, string gattung, string nummer, DateTime? startzeit)
    {
      var sw = Stopwatch.StartNew();
      XDocument fahrplan = XDocument.Load(fahrplanDatei);
      XDocument zugDokument = string.Equals(fahrplanDatei, zugDatei, StringComparison.OrdinalIgnoreCase) ? fahrplan : XDocument.Load(zugDatei);
      // bei gleicher Nummer entscheidet die Startzeit
      XElement zug = StartAbSignal.Zuege(zugDokument, gattung, nummer).OrderByDescending(z => StartAbSignal.Startzeit(z) == startzeit).FirstOrDefault()
                     ?? throw new InvalidOperationException($"Zug {gattung} {nummer} steht nicht in {zugDatei}.");

      var module = StartAbSignal.Streckenmodule(fahrplan);
      var fahrstrassen = new ConcurrentBag<Startfahrstrasse>();
      int nichtGelesen = 0;
      Parallel.ForEach(module, modul =>
      {
        try
        {
          DataPathType art = DataPathType.Unknown;
          string pfad = Zusi.GetAbsolutePathOf(modul, ref art);
          DateTime stand = File.GetLastWriteTimeUtc(pfad);
          if (!s_startfahrstrassen.TryGetValue(pfad, out var gemerkt) || gemerkt.Stand != stand)
          {
            using var datei = new FileStream(pfad, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 1 << 16, FileOptions.SequentialScan);
            gemerkt = (stand, StartAbSignal.LeseFahrstrassen(datei));
            s_startfahrstrassen[pfad] = gemerkt;
          }
          foreach (var f in gemerkt.Liste)
            fahrstrassen.Add(f);
        }
        catch (Exception ex)
        {
          System.Threading.Interlocked.Increment(ref nichtGelesen);
          _log.Warn($"Fahrt ab Signal: Fahrstrassen von {modul} nicht lesbar: {ex.Message}");
        }
      });
      var stellen = StartAbSignal.Ermittle(zug, fahrstrassen);
      _log.Info($"Fahrt ab Signal: {gattung} {nummer}: {stellen.Count} Startstellen, {fahrstrassen.Count} Fahrstrassen aus {module.Count} Modulen ({nichtGelesen} nicht lesbar) in {sw.ElapsedMilliseconds} ms");
      return stellen;
    }
  }
}
