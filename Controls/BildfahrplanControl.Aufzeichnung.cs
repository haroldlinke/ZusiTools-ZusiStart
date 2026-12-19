// BildfahrplanControl.Aufzeichnung.cs - Version: 8.8.6-osm.175 (2026-12-19) - Menuepunkte im Untermenue "Aufzeichnung" statt Kontextmenue an der Schaltflaeche
// BildfahrplanControl.Aufzeichnung.cs - Version: 8.8.6-osm.174 (2026-12-19) - Aufzeichnung des Bezugszuges ueber den Laufweg zuordnen
// BildfahrplanControl.Aufzeichnung.cs - Version: 8.8.6-osm.169 (2026-12-18) - Zuordnung der km ab der Start-Betriebsstelle entlang des gefahrenen Weges (FahrtWeg)
// BildfahrplanControl.Aufzeichnung.cs - Version: 8.8.6-osm.143 (2026-12-16) - neu: Fahrtenschreiber-Aufzeichnungen von Zusi (*.result.xml) in den Bildfahrplan laden
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Xml.Linq;
using ZusiKlassenLib.Fahrplan;

namespace ZusiStart.Controls
{
  // Fahrtenschreiber Stufe C: Zusi schreibt nach jeder Fahrt bzw. jedem Fahrplantest je Zug eine Datei // 8.8.6-osm.143
  // <Zusi-Daten>\Temp\Test###\<Fahrplan>.fpn\Fahrtenschreiber_<Datum>_<Zeit>_<GattungNummer>.result.xml // 8.8.6-osm.143
  // Die Messpunkte (FahrtZeit, Fahrtkm) werden wie beim Live-Fahrtenschreiber ueber den Streckenkilometer eingezeichnet // 8.8.6-osm.143
  public partial class BildfahrplanControl // 8.8.6-osm.143
  {
    private class FsAufzeichnung // 8.8.6-osm.143
    {
      public string Datei; // 8.8.6-osm.143
      public string Zugnummer; // 8.8.6-osm.143
      public Zug Zug; // 8.8.6-osm.143
      //public readonly List<(DateTime Zeit, double Km)> Punkte = new List<(DateTime, double)>(); // 8.8.6-osm.143 // 8.8.6-osm.169
      //public readonly List<(DateTime Zeit, double Km, string Text)> Ereignisse = new List<(DateTime, double, string)>(); // Halte und Meldungen // 8.8.6-osm.143 // 8.8.6-osm.169
      public readonly List<(DateTime Zeit, double Km, double Weg)> Punkte = new List<(DateTime, double, double)>(); // Weg in m // 8.8.6-osm.169
      public readonly List<(DateTime Zeit, double Km, double Weg, string Text)> Ereignisse = new List<(DateTime, double, double, string)>(); // Halte und Meldungen // 8.8.6-osm.169
    }

    private readonly List<FsAufzeichnung> _fsAufzeichnungen = new List<FsAufzeichnung>(); // 8.8.6-osm.143

    // ---------------------------------------------------------
    // Menue // 8.8.6-osm.143
    // ---------------------------------------------------------

    // Untermenue "Aufzeichnung" beim Oeffnen neu fuellen (Zugname und Anzahl aktuell) // 8.8.6-osm.175
    private void OnAufzeichnungSubmenuOpened(object sender, RoutedEventArgs e) // 8.8.6-osm.175
    {
      if (e.OriginalSource != MenueAufzeichnung) // 8.8.6-osm.175
        return; // 8.8.6-osm.175
      MenueAufzeichnung.Items.Clear(); // 8.8.6-osm.175
      FuelleAufzeichnungMenue(MenueAufzeichnung.Items); // 8.8.6-osm.175
    }

    private void OnAufzeichnungMenue(object sender, RoutedEventArgs e) // 8.8.6-osm.143
    {
      var menue = new ContextMenu { PlacementTarget = sender as UIElement, Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom }; // 8.8.6-osm.143
      FuelleAufzeichnungMenue(menue.Items); // 8.8.6-osm.175
      menue.IsOpen = true; // 8.8.6-osm.175
    }

    private void FuelleAufzeichnungMenue(ItemCollection items) // 8.8.6-osm.175
    {
      Zug zug = DataManager_SelectedZug() ?? SelectedZug; // 8.8.6-osm.143
      string zugName = zug != null ? ZugAnzeigeName(zug) : "ausgewählter Zug"; // 8.8.6-osm.143
      //menue.Items.Add(MenuePunkt($"Neueste Aufzeichnung von {zugName} laden", () => LadeNeuesteAufzeichnung(zug), zug != null)); // 8.8.6-osm.143 // 8.8.6-osm.175
      items.Add(MenuePunkt($"Neueste Aufzeichnung von {zugName} laden", () => LadeNeuesteAufzeichnung(zug), zug != null)); // 8.8.6-osm.175
      //menue.Items.Add(MenuePunkt("Alle Züge des letzten Zusi-Laufs laden", LadeLetztenLauf, true)); // 8.8.6-osm.143 // 8.8.6-osm.175
      items.Add(MenuePunkt("Alle Züge des letzten Zusi-Laufs laden", LadeLetztenLauf, true)); // 8.8.6-osm.175
      //menue.Items.Add(MenuePunkt("Aufzeichnung aus Datei laden ...", LadeAufzeichnungAusDatei, true)); // 8.8.6-osm.143 // 8.8.6-osm.175
      items.Add(MenuePunkt("Aufzeichnung aus Datei laden ...", LadeAufzeichnungAusDatei, true)); // 8.8.6-osm.175
      //menue.Items.Add(new Separator()); // 8.8.6-osm.143 // 8.8.6-osm.175
      items.Add(new Separator()); // 8.8.6-osm.175
      //menue.Items.Add(MenuePunkt($"Aufzeichnungen entfernen ({_fsAufzeichnungen.Count})", () => { _fsAufzeichnungen.Clear(); NeuZeichnenNachAufzeichnung(); }, _fsAufzeichnungen.Count > 0)); // 8.8.6-osm.143 // 8.8.6-osm.175
      items.Add(MenuePunkt($"Aufzeichnungen entfernen ({_fsAufzeichnungen.Count})", () => { _fsAufzeichnungen.Clear(); NeuZeichnenNachAufzeichnung(); }, _fsAufzeichnungen.Count > 0)); // 8.8.6-osm.175
      //menue.IsOpen = true; // 8.8.6-osm.143 // 8.8.6-osm.175
    }

    private static MenuItem MenuePunkt(string text, Action aktion, bool aktiv) // 8.8.6-osm.143
    {
      var mi = new MenuItem { Header = text, IsEnabled = aktiv }; // 8.8.6-osm.143
      mi.Click += (s, e) => // 8.8.6-osm.143
      {
        try // 8.8.6-osm.143
        {
          aktion(); // 8.8.6-osm.143
        }
        catch (Exception ex) // 8.8.6-osm.143
        {
          _log.Error($"Fahrtenschreiber-Aufzeichnung: {ex}"); // 8.8.6-osm.143
          MessageBox.Show("Die Aufzeichnung konnte nicht geladen werden:\n" + ex.Message, "Bildfahrplan"); // 8.8.6-osm.143
        }
      };
      return mi; // 8.8.6-osm.143
    }

    private static Zug DataManager_SelectedZug() => ZusiStart.Data.DataManager.Instance?.SelectedZug; // 8.8.6-osm.143

    // ---------------------------------------------------------
    // Dateien finden // 8.8.6-osm.143
    // ---------------------------------------------------------

    // alle Temp-Ordner der Zusi-Datenverzeichnisse (und das Standardverzeichnis) // 8.8.6-osm.143
    private static List<string> ZusiTempOrdner() // 8.8.6-osm.143
    {
      var liste = new List<string>(); // 8.8.6-osm.143
      try // 8.8.6-osm.143
      {
        foreach (string p in ZusiKlassenLib.Zusi.DataPath) // 8.8.6-osm.143
          if (!string.IsNullOrWhiteSpace(p)) // 8.8.6-osm.143
            liste.Add(System.IO.Path.Combine(p, "Temp")); // 8.8.6-osm.143
      }
      catch (Exception ex) // 8.8.6-osm.143
      {
        _log.Debug($"Fahrtenschreiber-Aufzeichnung: Zusi-Datenverzeichnisse nicht lesbar: {ex.Message}"); // 8.8.6-osm.143
      }
      liste.Add(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments), "Zusi3", "Temp")); // 8.8.6-osm.143
      return liste.Select(o => o.TrimEnd('\\')).Distinct(StringComparer.OrdinalIgnoreCase).Where(Directory.Exists).ToList(); // 8.8.6-osm.143
    }

    // Ordner Temp\Test###\<Fahrplan>.fpn, neueste zuerst; ohne passenden Fahrplan alle Unterordner // 8.8.6-osm.143
    private List<string> AufzeichnungsOrdner() // 8.8.6-osm.143
    {
      string fpn = null; // 8.8.6-osm.143
      try // 8.8.6-osm.143
      {
        fpn = System.IO.Path.GetFileName(_letzterFahrplan?.GetDocument()?.Filename ?? ""); // 8.8.6-osm.143
      }
      catch { } // 8.8.6-osm.143
      var ordner = new List<DirectoryInfo>(); // 8.8.6-osm.143
      foreach (string temp in ZusiTempOrdner()) // 8.8.6-osm.143
        foreach (var test in new DirectoryInfo(temp).GetDirectories("Test*")) // 8.8.6-osm.143
          foreach (var u in test.GetDirectories()) // 8.8.6-osm.143
            if (string.IsNullOrEmpty(fpn) || string.Equals(u.Name, fpn, StringComparison.OrdinalIgnoreCase)) // 8.8.6-osm.143
              ordner.Add(u); // 8.8.6-osm.143
      _log.Info($"Fahrtenschreiber-Aufzeichnung: {ordner.Count} Ordner fuer Fahrplan '{fpn}' gefunden"); // 8.8.6-osm.143
      return ordner.OrderByDescending(d => d.LastWriteTime).Select(d => d.FullName).ToList(); // 8.8.6-osm.143
    }

    private void LadeNeuesteAufzeichnung(Zug zug) // 8.8.6-osm.143
    {
      string endung = $"_{zug.Gattung}{zug.Nummer}.result.xml"; // 8.8.6-osm.143
      var datei = AufzeichnungsOrdner() // 8.8.6-osm.143
        .SelectMany(o => Directory.GetFiles(o, "*.result.xml")) // 8.8.6-osm.143
        .Where(f => f.EndsWith(endung, StringComparison.OrdinalIgnoreCase) || DateiZugnummer(f) == ZugNr(zug.Nummer)) // 8.8.6-osm.143
        .OrderByDescending(f => File.GetLastWriteTime(f)) // 8.8.6-osm.143
        .FirstOrDefault(); // 8.8.6-osm.143
      if (datei == null) // 8.8.6-osm.143
      {
        MessageBox.Show($"Für {ZugAnzeigeName(zug)} wurde keine Fahrtenschreiber-Aufzeichnung von Zusi gefunden.\n\nZusi legt sie nach der Fahrt unter Temp\\Test###\\<Fahrplan> ab.", "Bildfahrplan"); // 8.8.6-osm.143
        return; // 8.8.6-osm.143
      }
      LadeAufzeichnungen(new[] { datei }); // 8.8.6-osm.143
    }

    private void LadeLetztenLauf() // 8.8.6-osm.143
    {
      string ordner = AufzeichnungsOrdner().FirstOrDefault(o => Directory.GetFiles(o, "*.result.xml").Length > 0); // 8.8.6-osm.143
      if (ordner == null) // 8.8.6-osm.143
      {
        MessageBox.Show("Es wurde keine Fahrtenschreiber-Aufzeichnung von Zusi für diesen Fahrplan gefunden.", "Bildfahrplan"); // 8.8.6-osm.143
        return; // 8.8.6-osm.143
      }
      LadeAufzeichnungen(Directory.GetFiles(ordner, "*.result.xml")); // 8.8.6-osm.143
    }

    private void LadeAufzeichnungAusDatei() // 8.8.6-osm.143
    {
      var dlg = new Microsoft.Win32.OpenFileDialog // 8.8.6-osm.143
      {
        Title = "Fahrtenschreiber-Aufzeichnung von Zusi laden", // 8.8.6-osm.143
        Filter = "Zusi-Fahrtenschreiber (*.result.xml)|*.result.xml|XML-Dateien (*.xml)|*.xml", // 8.8.6-osm.143
        Multiselect = true, // 8.8.6-osm.143
      };
      string start = AufzeichnungsOrdner().FirstOrDefault() ?? ZusiTempOrdner().FirstOrDefault(); // 8.8.6-osm.143
      if (start != null) // 8.8.6-osm.143
        dlg.InitialDirectory = start; // 8.8.6-osm.143
      if (dlg.ShowDialog(Window.GetWindow(this)) == true) // 8.8.6-osm.143
        LadeAufzeichnungen(dlg.FileNames); // 8.8.6-osm.143
    }

    // ---------------------------------------------------------
    // Einlesen // 8.8.6-osm.143
    // ---------------------------------------------------------

    private static string ZugNr(string nummer) => (nummer ?? "").Trim().TrimStart('0'); // 8.8.6-osm.143

    // Zugnummer aus dem Dateinamen ..._<Gattung><Nummer>.result.xml (nur die Ziffern am Ende) // 8.8.6-osm.143
    private static string DateiZugnummer(string datei) // 8.8.6-osm.143
    {
      string name = System.IO.Path.GetFileName(datei); // 8.8.6-osm.143
      int ende = name.IndexOf(".result.xml", StringComparison.OrdinalIgnoreCase); // 8.8.6-osm.143
      if (ende < 0) return null; // 8.8.6-osm.143
      name = name.Substring(0, ende); // 8.8.6-osm.143
      int i = name.Length; // 8.8.6-osm.143
      while (i > 0 && char.IsDigit(name[i - 1])) i--; // 8.8.6-osm.143
      return ZugNr(name.Substring(i)); // 8.8.6-osm.143
    }

    private void LadeAufzeichnungen(IEnumerable<string> dateien) // 8.8.6-osm.143
    {
      var sw = System.Diagnostics.Stopwatch.StartNew(); // 8.8.6-osm.143
      int geladen = 0, ohneZug = 0, ohneDaten = 0; // 8.8.6-osm.143
      foreach (string datei in dateien) // 8.8.6-osm.143
      {
        var a = LiesAufzeichnung(datei); // 8.8.6-osm.143
        if (a == null || a.Punkte.Count < 2) // 8.8.6-osm.143
        {
          ohneDaten++; // 8.8.6-osm.143
          continue; // 8.8.6-osm.143
        }
        string gattungNummer = System.IO.Path.GetFileName(datei); // 8.8.6-osm.143
        var kandidaten = Zugliste?.Where(z => ZugNr(z.Nummer) == ZugNr(a.Zugnummer)).ToList() ?? new List<Zug>(); // 8.8.6-osm.143
        a.Zug = kandidaten.FirstOrDefault(z => gattungNummer.EndsWith($"_{z.Gattung}{z.Nummer}.result.xml", StringComparison.OrdinalIgnoreCase)) ?? kandidaten.FirstOrDefault(); // 8.8.6-osm.143
        if (a.Zug == null) // 8.8.6-osm.143
          ohneZug++; // trotzdem zeichnen, falls die Strecke passt // 8.8.6-osm.143
        _fsAufzeichnungen.RemoveAll(x => string.Equals(x.Datei, datei, StringComparison.OrdinalIgnoreCase)); // 8.8.6-osm.143
        _fsAufzeichnungen.Add(a); // 8.8.6-osm.143
        geladen++; // 8.8.6-osm.143
      }
      _log.Info($"Fahrtenschreiber-Aufzeichnung: {geladen} geladen, {ohneDaten} ohne Messpunkte, {ohneZug} ohne passenden Zug im Bildfahrplan, {sw.ElapsedMilliseconds} ms"); // 8.8.6-osm.143
      if (!_kmModus) // 8.8.6-osm.143
        MessageBox.Show("Die Aufzeichnung wird über die Streckenkilometer eingezeichnet. Dafür muss der Bildfahrplan aus dem Buchfahrplan erstellt sein (Einstellungen, Reiter \"Experten\").", "Bildfahrplan"); // 8.8.6-osm.143
      else if (geladen == 0) // 8.8.6-osm.143
        MessageBox.Show("Die Datei enthält keine Messpunkte (der Zug ist in Zusi nicht gefahren).", "Bildfahrplan"); // 8.8.6-osm.143
      NeuZeichnenNachAufzeichnung(); // 8.8.6-osm.143
    }

    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture; // 8.8.6-osm.143

    private static double ZahlAttr(XElement x, string name) // 8.8.6-osm.143
    {
      string t = (string)x.Attribute(name); // 8.8.6-osm.143
      return t != null && double.TryParse(t, NumberStyles.Float, Inv, out double d) ? d : double.NaN; // 8.8.6-osm.143
    }

    private static DateTime? ZeitAttr(XElement x, string name) // 8.8.6-osm.143
    {
      string t = (string)x.Attribute(name); // 8.8.6-osm.143
      return t != null && DateTime.TryParse(t, Inv, DateTimeStyles.None, out DateTime d) ? d : (DateTime?)null; // 8.8.6-osm.143
    }

    // Soll-Zeit im OLE-Format (Tage seit 30.12.1899) // 8.8.6-osm.143
    private static TimeSpan? OleZeit(XElement x, string name) // 8.8.6-osm.143
    {
      double d = ZahlAttr(x, name); // 8.8.6-osm.143
      if (double.IsNaN(d) || d <= 0) return null; // 8.8.6-osm.143
      try { return DateTime.FromOADate(d).TimeOfDay; } catch { return null; } // 8.8.6-osm.143
    }

    private static string Abweichung(TimeSpan ist, TimeSpan? soll) // 8.8.6-osm.143
    {
      if (soll == null) return ""; // 8.8.6-osm.143
      int min = (int)Math.Round(MinutenDiff(ist, soll.Value)); // 8.8.6-osm.143
      string plan = $" (Plan {soll.Value:hh\\:mm}"; // 8.8.6-osm.143
      return plan + (min == 0 ? ", pünktlich)" : min > 0 ? $", +{min} min)" : $", {min} min)"); // 8.8.6-osm.143
    }

    private static FsAufzeichnung LiesAufzeichnung(string datei) // 8.8.6-osm.143
    {
      XElement res; // 8.8.6-osm.143
      try // 8.8.6-osm.143
      {
        res = XDocument.Load(datei).Root?.Element("result"); // 8.8.6-osm.143
      }
      catch (Exception ex) // 8.8.6-osm.143
      {
        _log.Error($"Fahrtenschreiber-Aufzeichnung: {datei} nicht lesbar: {ex.Message}"); // 8.8.6-osm.143
        return null; // 8.8.6-osm.143
      }
      if (res == null) // 8.8.6-osm.143
        return null; // 8.8.6-osm.143
      var a = new FsAufzeichnung { Datei = datei, Zugnummer = (string)res.Attribute("Zugnummer") ?? DateiZugnummer(datei) }; // 8.8.6-osm.143
      double letzterKm = double.NaN; // 8.8.6-osm.143
      double letzterWeg = double.NaN; // 8.8.6-osm.169
      var sollAb = new Dictionary<string, TimeSpan?>(); // Abfahrt je Station aus der Ankunftsmeldung // 8.8.6-osm.143
      foreach (var fe in res.Elements("FahrtEintrag")) // 8.8.6-osm.143
      {
        DateTime? zeit = ZeitAttr(fe, "FahrtZeit"); // 8.8.6-osm.143
        if (zeit == null) continue; // 8.8.6-osm.143
        double km = ZahlAttr(fe, "Fahrtkm"); // 8.8.6-osm.143
        double weg = ZahlAttr(fe, "FahrtWeg"); // 8.8.6-osm.143
        string typ = (string)fe.Attribute("FahrtTyp"); // 8.8.6-osm.143
        string text = (string)fe.Attribute("FahrtText") ?? ""; // 8.8.6-osm.143
        if (!double.IsNaN(km) && weg != -1) // 8.8.6-osm.143
        { // 8.8.6-osm.169
          letzterKm = km; // 8.8.6-osm.143
          letzterWeg = weg; // 8.8.6-osm.169
        } // 8.8.6-osm.169
        switch (typ) // 8.8.6-osm.143
        {
          case null: // Messpunkt // 8.8.6-osm.143
            if (!double.IsNaN(km)) // 8.8.6-osm.143
              //a.Punkte.Add((zeit.Value, km)); // 8.8.6-osm.143 // 8.8.6-osm.169
              a.Punkte.Add((zeit.Value, km, weg)); // 8.8.6-osm.169
            break; // 8.8.6-osm.143
          case "2": // Halt // 8.8.6-osm.143
            if (weg != -1) // Ankunft mit Ort und Soll-Zeiten // 8.8.6-osm.143
            {
              sollAb[text] = OleZeit(fe, "FahrtFplAbf"); // 8.8.6-osm.143
              //a.Ereignisse.Add((zeit.Value, letzterKm, $"{text} an {zeit.Value:HH:mm:ss}{Abweichung(zeit.Value.TimeOfDay, OleZeit(fe, "FahrtFplAnk"))}")); // 8.8.6-osm.143 // 8.8.6-osm.169
              a.Ereignisse.Add((zeit.Value, letzterKm, letzterWeg, $"{text} an {zeit.Value:HH:mm:ss}{Abweichung(zeit.Value.TimeOfDay, OleZeit(fe, "FahrtFplAnk"))}")); // 8.8.6-osm.169
            }
            else // Abfahrt // 8.8.6-osm.143
            {
              sollAb.TryGetValue(text, out TimeSpan? ab); // 8.8.6-osm.143
              //a.Ereignisse.Add((zeit.Value, letzterKm, $"{text} ab {zeit.Value:HH:mm:ss}{Abweichung(zeit.Value.TimeOfDay, ab)}")); // 8.8.6-osm.143 // 8.8.6-osm.169
              a.Ereignisse.Add((zeit.Value, letzterKm, letzterWeg, $"{text} ab {zeit.Value:HH:mm:ss}{Abweichung(zeit.Value.TimeOfDay, ab)}")); // 8.8.6-osm.169
            }
            break; // 8.8.6-osm.143
          case "4": // Meldung, z. B. "Starker Anhalteruck" // 8.8.6-osm.143
            if (!string.IsNullOrWhiteSpace(text)) // 8.8.6-osm.143
              //a.Ereignisse.Add((zeit.Value, letzterKm, $"{zeit.Value:HH:mm:ss} {text}")); // 8.8.6-osm.143 // 8.8.6-osm.169
              a.Ereignisse.Add((zeit.Value, letzterKm, letzterWeg, $"{zeit.Value:HH:mm:ss} {text}")); // 8.8.6-osm.169
            break; // 8.8.6-osm.143
        }
      }
      return a; // 8.8.6-osm.143
    }

    // ---------------------------------------------------------
    // Zeichnen // 8.8.6-osm.143
    // ---------------------------------------------------------

    private void NeuZeichnenNachAufzeichnung() // 8.8.6-osm.143
    {
      if (SelectedZug != null && Zugliste != null) // 8.8.6-osm.143
        RenderBildfahrplan(fullPlan: ChkFullPlan.IsChecked == true); // 8.8.6-osm.143
    }

    // aus FahrtenschreiberNachZeichnen: alle geladenen Aufzeichnungen einzeichnen // 8.8.6-osm.143
    private void ZeichneAufzeichnungen() // 8.8.6-osm.143
    {
      if (_fsAufzeichnungen.Count == 0 || _fsStationen == null || !E.FsAufzeichnung.Sichtbar) // 8.8.6-osm.143
        return; // 8.8.6-osm.143
      Brush farbe = BildfahrplanEinstellungen.ZuPinsel(E.FsAufzeichnung.Farbe, Colors.DeepSkyBlue); // 8.8.6-osm.143
      foreach (var a in _fsAufzeichnungen) // 8.8.6-osm.143
      {
        string name = a.Zug != null ? ZugAnzeigeName(a.Zug) : a.Zugnummer; // 8.8.6-osm.143
        string tipp = $"Aufzeichnung {name}\n{a.Punkte[0].Zeit:HH:mm:ss} bis {a.Punkte[a.Punkte.Count - 1].Zeit:HH:mm:ss}\n{System.IO.Path.GetFileName(a.Datei)}"; // 8.8.6-osm.143
        double vorher = double.NaN; // 8.8.6-osm.143
        var anker = new FsAnker(); // ab der Start-Betriebsstelle des aufgezeichneten Zuges dem Weg folgen // 8.8.6-osm.169
        Polyline linie = null; // 8.8.6-osm.143
        foreach (var p in a.Punkte) // 8.8.6-osm.143
        {
          //Point? pt = AufzeichnungsPunkt(p.Zeit, p.Km, ref vorher); // 8.8.6-osm.143 // 8.8.6-osm.169
          Point? pt = AufzeichnungsPunkt(p.Zeit, p.Km, p.Weg, a.Zug, ref anker, ref vorher); // 8.8.6-osm.169
          if (pt == null) // ausserhalb der Strecke: Linie unterbrechen // 8.8.6-osm.143
          {
            linie = null; // 8.8.6-osm.143
            continue; // 8.8.6-osm.143
          }
          if (linie == null) // 8.8.6-osm.143
          {
            linie = new Polyline { StrokeLineJoin = PenLineJoin.Round, ToolTip = tipp }; // 8.8.6-osm.143
            Gestalte(linie, E.FsAufzeichnung, Colors.DeepSkyBlue); // 8.8.6-osm.143
            Panel.SetZIndex(linie, 14); // 8.8.6-osm.143
            PlanCanvas.Children.Add(linie); // 8.8.6-osm.143
          }
          linie.Points.Add(pt.Value); // 8.8.6-osm.143
        }
        vorher = double.NaN; // 8.8.6-osm.143
        anker = new FsAnker(); // 8.8.6-osm.169
        foreach (var ev in a.Ereignisse) // 8.8.6-osm.143
        {
          //Point? pt = AufzeichnungsPunkt(ev.Zeit, ev.Km, ref vorher); // 8.8.6-osm.143 // 8.8.6-osm.169
          Point? pt = AufzeichnungsPunkt(ev.Zeit, ev.Km, ev.Weg, a.Zug, ref anker, ref vorher); // 8.8.6-osm.169
          if (pt == null) continue; // 8.8.6-osm.143
          double r = Math.Max(3, E.FsAufzeichnung.Breite + 1); // 8.8.6-osm.143
          var punkt = new Ellipse { Width = 2 * r, Height = 2 * r, Fill = farbe, ToolTip = $"{name}: {ev.Text}" }; // 8.8.6-osm.143
          Canvas.SetLeft(punkt, pt.Value.X - r); // 8.8.6-osm.143
          Canvas.SetTop(punkt, pt.Value.Y - r); // 8.8.6-osm.143
          Panel.SetZIndex(punkt, 16); // 8.8.6-osm.143
          PlanCanvas.Children.Add(punkt); // 8.8.6-osm.143
        }
      }
    }

    //private Point? AufzeichnungsPunkt(DateTime zeit, double km, ref double vorher) // 8.8.6-osm.143 // 8.8.6-osm.169
    private Point? AufzeichnungsPunkt(DateTime zeit, double km, double weg, Zug zug, ref FsAnker anker, ref double vorher) // 8.8.6-osm.169
    {
      //double s = StreckeAusKm(_fsProfil, km, vorher); // 8.8.6-osm.143 // 8.8.6-osm.169
      double v = vorher; // 8.8.6-osm.169
      //double s = FsZuordnen(_fsProfil, km, weg, ref anker, zug, () => StreckeAusKm(_fsProfil, km, v)); // 8.8.6-osm.169 // 8.8.6-osm.174
      double s = FsZuordnen(_fsProfil, km, weg, ref anker, zug, () => StreckeAusKm(_fsProfil, km, v), eigenesProfil: IstGleicherZug(zug, SelectedZug)); // 8.8.6-osm.174
      if (double.IsNaN(s)) return null; // 8.8.6-osm.143
      vorher = s; // 8.8.6-osm.143
      double x = XAusStrecke(s); // 8.8.6-osm.143
      DateTime t = ZeitImPlan(zeit.TimeOfDay); // 8.8.6-osm.143
      if (double.IsNaN(x) || t < _displayStartTime || t > _displayEndTime) return null; // 8.8.6-osm.143
      return new Point(x, TopOffset + TimeToY(t - _displayStartTime)); // 8.8.6-osm.143
    }
  }
}
