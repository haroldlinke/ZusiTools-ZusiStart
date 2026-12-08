// MainWindow.Zugsuche.cs - Version: 8.8.6-osm.109 (2026-12-08) - ZusiKlassenLib 8.1.0 (NuGet) statt eigenem Ordner ZusiKlassenlib2
// MainWindow.Zugsuche.cs - Version: 8.8.4-osm.39 (2026-11-27) - Absturz beim JSON-Text behoben; Auswahllisten Von/Nach/Ueber nur Bahnhoefe
// MainWindow.Zugsuche.cs - Version: 8.8.4-osm.38 (2026-11-26) - neu: Suchformular (ersetzt die KI-Zugsuche, KI fuellt optional das Formular aus)
// Name:        MainWindow.Zugsuche.cs
// Path:        MainWindow.Zugsuche.cs
// Author:      Harold Linke
// History of Change:
//   8.8.4-osm.38  2026-11-26  neu: Formular erzeugt die JSON-Struktur der CombineEngine, Auswahllisten,
//                             Live-Trefferzahl, Uebernahme des KI-Ergebnisses ins Formular
//   8.8.4-osm.39  2026-11-27  JsonSerializerOptions ohne TypeInfoResolver fuehrte zum Absturz (InvalidOperationException)
//                             bei mehreren Ueber-Orten; Listen Von/Nach/Ueber enthalten nur noch Bahnhoefe

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using ZusiStart.Data;

namespace ZusiStart
{
  /// <summary>
  /// Suchformular im Fenster "Suchformular" (frueher "KI-Zugsuche").
  /// Die Felder werden in dieselbe JSON-Struktur umgesetzt, die bisher die KI erzeugt hat:
  ///   { "action": "combine", "parameters": { "logical": "and", "conditions": [ ... ] } }
  /// und mit ZusiLocalKiEngine.ExecuteLocalTool2 (CombineEngine) ausgewertet.
  /// Alle ausgefuellten Felder sind mit UND verknuepft; mehrere Zugarten oder Gattungen mit ODER.
  /// </summary>
  public partial class MainWindow
  {
    private readonly ObservableCollection<string> m_zsUeber = new();
    private readonly List<JsonNode> m_zsZusatz = new();   // Bedingungen aus der KI, die das Formular nicht darstellen kann
    private DispatcherTimer? m_zsTimer;
    private int m_zsGeneration;
    private bool m_zsInit;
    private bool m_zsFuelleGerade;
    private int m_zsListenStand = -1;                     // Anzahl Zuege beim letzten Aufbau der Auswahllisten
    private bool m_zsBaureihenGeladen;
    private bool m_zsListenLaden;

    //private static readonly JsonSerializerOptions s_zsJsonOptionen = new() { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping }; // 8.8.4-osm.39
    private static readonly JsonSerializerOptions s_zsJsonOptionen = new()                                   // 8.8.4-osm.39
    {
      WriteIndented = true,
      Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
      TypeInfoResolver = new System.Text.Json.Serialization.Metadata.DefaultJsonTypeInfoResolver()  // 8.8.4-osm.39: sonst InvalidOperationException
    };

    // ------------------------------------------------------------ Initialisierung

    private void ZsFormular_Init()
    {
      if (m_zsInit)
      {
        ZsAktualisiereListen();
        return;
      }
      m_zsInit = true;
      icZsUeber.ItemsSource = m_zsUeber;
      m_zsUeber.CollectionChanged += (s, e) => ZsPlaneAktualisierung();
      m_zsTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(450) };
      m_zsTimer.Tick += (s, e) =>
      {
        m_zsTimer.Stop();
        ZsAktualisiereTreffer();
      };
      ZsAktualisiereListen();
      ZsAktualisiereJson();
      tbZsTreffer.Text = "Felder ausfüllen – die Trefferzahl erscheint hier";
    }

    /// <summary>Baut die Auswahllisten (Betriebsstellen, Gattungen, Baureihen) aus den geladenen Daten auf.</summary>
    private async void ZsAktualisiereListen()
    {
      var dm = DataManager.Instance;

      if (!m_zsBaureihenGeladen && dm.AllVehicles_loaded)
      {
        var br = dm.HoleBaureihen();
        if (br.Count > 0)
        {
          ZsSetzeListe(cbZsBaureihe, br);
          m_zsBaureihenGeladen = true;
        }
      }

      int anzahl = dm._allTrains.Count;
      if (anzahl == 0 || anzahl == m_zsListenStand || m_zsListenLaden)
        return;
      m_zsListenLaden = true;
      try
      {
        var zuege = dm._allTrains.ToArray();
        var ergebnis = await System.Threading.Tasks.Task.Run(() =>
        {
          var st = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
          var ga = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
          foreach (var z in zuege)
          {
            if (z == null)
              continue;
            if (!string.IsNullOrWhiteSpace(z.Gattung))
              ga.Add(z.Gattung.Trim());
            var eintraege = z.FahrplanEintraege;
            if (eintraege == null)
              continue;
            foreach (var f in eintraege)
            {
              //if (f?.Bestrst != null && DataManager.IsValidName(f.Bestrst)) // 8.8.4-osm.39
              //  st.Add(f.Bestrst.Trim());                                    // 8.8.4-osm.39
              // 8.8.4-osm.39: nur Bahnhoefe/Haltepunkte: mindestens ein Zug hat dort eine Ankunftszeit (haelt dort),
              //   kein Hilfseintrag, und der Name ist kein Abzw, Bk, Signal usw. Andere Betriebsstellen kann man von Hand eingeben.
              if (f?.Bestrst != null && f.Arrival != null && f.FplEintrag != ZusiKlassenLib.Fahrplan.TimeTableItemType.Helper // 8.8.6-osm.109
                  && DataManager.IsValidName(f.Bestrst) && ZusiCLIProject.Routegraph2.StreckeScene.IsStationName(f.Bestrst))
                st.Add(f.Bestrst.Trim());
            }
          }
          var vergleich = StringComparer.Create(CultureInfo.CurrentCulture, true);
          return (Stationen: st.OrderBy(x => x, vergleich).ToList(), Gattungen: ga.OrderBy(x => x, vergleich).ToList());
        });
        ZsSetzeListe(cbZsVon, ergebnis.Stationen);
        ZsSetzeListe(cbZsNach, ergebnis.Stationen);
        ZsSetzeListe(cbZsUeber, ergebnis.Stationen);
        ZsSetzeListe(cbZsGattung, ergebnis.Gattungen);
        m_zsListenStand = anzahl;
        _log.Debug($"Suchformular: {ergebnis.Stationen.Count} Bahnhöfe, {ergebnis.Gattungen.Count} Gattungen");
      }
      catch (Exception ex)
      {
        _log.Error("Suchformular: Auswahllisten: " + ex);
      }
      finally
      {
        m_zsListenLaden = false;
      }
    }

    /// <summary>Setzt die Liste einer editierbaren ComboBox, ohne den eingegebenen Text zu verlieren.</summary>
    private void ZsSetzeListe(ComboBox cb, List<string> liste)
    {
      bool alt = m_zsFuelleGerade;
      m_zsFuelleGerade = true;
      try
      {
        string text = cb.Text;
        cb.ItemsSource = liste;
        cb.SelectedItem = null;
        cb.Text = text;
      }
      finally
      {
        m_zsFuelleGerade = alt;
      }
    }

    private void ZsListe_DropDownOpened(object sender, EventArgs e) => ZsAktualisiereListen();

    // ------------------------------------------------------------ Aenderungen / Live-Trefferzahl

    private void ZsFormular_Geaendert(object sender, RoutedEventArgs e) => ZsPlaneAktualisierung();

    private void ZsPlaneAktualisierung()
    {
      if (!m_zsInit || m_zsFuelleGerade)
        return;
      ZsAktualisiereJson();
      m_zsTimer?.Stop();
      m_zsTimer?.Start();
    }

    private void ZsAktualisiereJson()
    {
      try // 8.8.4-osm.39: ein Fehler bei der Anzeige darf das Programm nicht beenden
      {
        var json = ZsErzeugeJson(out _, out _);
        tbxZsJson.Text = json.ToJsonString(s_zsJsonOptionen);
      }
      catch (Exception ex)
      {
        _log.Error("Suchformular: JSON anzeigen: " + ex);
        tbxZsJson.Text = ex.Message;
      }
    }

    private async void ZsAktualisiereTreffer()
    {
      var dm = DataManager.Instance;
      var json = ZsErzeugeJson(out int anzahlBedingungen, out var fehler);
      tbZsTreffer.Foreground = Brushes.AntiqueWhite;
      if (fehler.Count > 0)
      {
        tbZsTreffer.Text = string.Join(" ", fehler);
        tbZsTreffer.Foreground = Brushes.Orange;
        return;
      }
      if (anzahlBedingungen == 0)
      {
        tbZsTreffer.Text = "Felder ausfüllen – die Trefferzahl erscheint hier";
        return;
      }
      if (dm._allTrains.IsEmpty)
      {
        tbZsTreffer.Text = "Zugdaten werden noch geladen …";
        return;
      }

      int generation = ++m_zsGeneration;
      tbZsTreffer.Text = "zähle …";
      string text = json.ToJsonString();
      var engine = dm.KiEngine;
      int? anzahl = await System.Threading.Tasks.Task.Run(() =>
      {
        bool alt = DataManager.KiProtokollStumm;
        DataManager.KiProtokollStumm = true;
        try
        {
          using var doc = JsonDocument.Parse(text);
          return (int?)engine.ExecuteLocalTool2(doc.RootElement).Count;
        }
        catch (Exception ex)
        {
          _log.Warn("Suchformular: Trefferzahl: " + ex.Message);
          return null;
        }
        finally
        {
          DataManager.KiProtokollStumm = alt;
        }
      });
      if (generation != m_zsGeneration)
        return; // inzwischen wurde weiter getippt
      ZsZeigeTrefferzahl(anzahl);
    }

    private void ZsZeigeTrefferzahl(int? anzahl)
    {
      if (anzahl == null)
      {
        tbZsTreffer.Text = "Trefferzahl nicht ermittelbar";
        tbZsTreffer.Foreground = Brushes.Orange;
      }
      else if (anzahl == 0)
      {
        tbZsTreffer.Text = "keine Züge";
        tbZsTreffer.Foreground = Brushes.Orange;
      }
      else
      {
        tbZsTreffer.Text = anzahl == 1 ? "1 Zug" : anzahl.Value.ToString("N0", CultureInfo.CurrentCulture) + " Züge";
        tbZsTreffer.Foreground = Brushes.LightGreen;
      }
    }

    // ------------------------------------------------------------ Formular -> JSON

    private static List<string> ZsTeile(string? text, params char[] trenner)
    {
      if (string.IsNullOrWhiteSpace(text))
        return new List<string>();
      return text.Split(trenner, StringSplitOptions.RemoveEmptyEntries)
                 .Select(t => t.Trim())
                 .Where(t => t.Length > 0)
                 .Distinct(StringComparer.OrdinalIgnoreCase)
                 .ToList();
    }

    /// <summary>Liest eine ganze Zahl aus einem Feld; markiert das Feld rot, wenn die Eingabe ungueltig ist.</summary>
    private static int? ZsZahl(TextBox tb, int min, int max, string name, List<string> fehler)
    {
      string t = tb.Text.Trim();
      if (t.Length == 0)
      {
        tb.ClearValue(Control.BorderBrushProperty);
        return null;
      }
      if (int.TryParse(t, NumberStyles.Integer, CultureInfo.CurrentCulture, out int wert) && wert >= min && wert <= max)
      {
        tb.ClearValue(Control.BorderBrushProperty);
        return wert;
      }
      tb.BorderBrush = Brushes.Red;
      fehler.Add($"{name}: bitte eine Zahl von {min} bis {max} eingeben.");
      return null;
    }

    private static JsonObject ZsOderGruppe(IEnumerable<JsonObject> bedingungen)
    {
      var arr = new JsonArray();
      foreach (var b in bedingungen)
        arr.Add(b);
      return new JsonObject { ["type"] = "group", ["logical"] = "or", ["conditions"] = arr };
    }

    private static JsonArray ZsArray(IEnumerable<string> werte)
    {
      var arr = new JsonArray();
      foreach (var w in werte)
        //arr.Add(w); // 8.8.4-osm.39
        arr.Add(JsonValue.Create(w)); // 8.8.4-osm.39
      return arr;
    }

    /// <summary>Setzt die Formularfelder in die JSON-Struktur der CombineEngine um.</summary>
    private JsonObject ZsErzeugeJson(out int anzahlBedingungen, out List<string> fehler)
    {
      fehler = new List<string>();
      var bed = new List<JsonNode>();

      // --- Strecke
      string von = cbZsVon.Text?.Trim() ?? "";
      string nach = cbZsNach.Text?.Trim() ?? "";
      var ueber = m_zsUeber.ToList();
      string offen = cbZsUeber.Text?.Trim() ?? "";
      if (offen.Length > 0 && !ueber.Contains(offen, StringComparer.OrdinalIgnoreCase))
        ueber.Add(offen); // eingegeben, aber noch nicht mit + uebernommen
      bool nichtUeber = chkZsNichtUeber.IsChecked == true;

      if (von.Length > 0 && nach.Length > 0 && ueber.Count > 0 && !nichtUeber)
      {
        bed.Add(new JsonObject { ["type"] = "von_nach_ueber", ["from"] = von, ["to"] = nach, ["via"] = ZsArray(ueber) });
      }
      else
      {
        if (von.Length > 0 || nach.Length > 0)
          bed.Add(new JsonObject { ["type"] = "von_nach", ["from"] = von, ["to"] = nach });
        if (ueber.Count > 0)
        {
          var u = new JsonObject { ["type"] = "ueber", ["stations"] = ZsArray(ueber) };
          if (nichtUeber)
            u["negate"] = true;
          bed.Add(u);
        }
      }

      // --- Zugart (mehrere = ODER, alle drei = keine Einschraenkung)
      var arten = new List<string>();
      if (chkZsPersonen.IsChecked == true) arten.Add("personen");
      if (chkZsGueter.IsChecked == true) arten.Add("gueter");
      if (chkZsDeko.IsChecked == true) arten.Add("deko");
      if (arten.Count == 1)
        bed.Add(new JsonObject { ["type"] = "zugart", ["value"] = arten[0] });
      else if (arten.Count == 2)
        bed.Add(ZsOderGruppe(arten.Select(a => new JsonObject { ["type"] = "zugart", ["value"] = a })));

      // --- Gattung (mehrere mit Komma = ODER)
      var gattungen = ZsTeile(cbZsGattung.Text, ',', ';');
      if (gattungen.Count == 1)
        bed.Add(new JsonObject { ["type"] = "zuggattung", ["value"] = gattungen[0] });
      else if (gattungen.Count > 1)
        bed.Add(ZsOderGruppe(gattungen.Select(g => new JsonObject { ["type"] = "zuggattung", ["value"] = g })));

      // --- Zugnummer
      var nummern = ZsTeile(tbxZsNummer.Text, ',', ';');
      if (nummern.Count > 0)
        bed.Add(new JsonObject { ["type"] = "zugnummer", ["patterns"] = ZsArray(nummern) });

      // --- Fahrzeug
      string br = cbZsBaureihe.Text?.Trim() ?? "";
      if (br.Length > 0)
      {
        var f = new JsonObject { ["type"] = "fahrzeug", ["pattern"] = br };
        if (chkZsNichtBaureihe.IsChecked == true)
          f["negate"] = true;
        bed.Add(f);
      }

      // --- Fahrplanjahr (einschliesslich)
      int? j1 = ZsZahl(tbxZsJahrVon, 1800, 2200, "Jahr von", fehler);
      int? j2 = ZsZahl(tbxZsJahrBis, 1800, 2200, "Jahr bis", fehler);
      if (j1 != null && j2 != null && j1 > j2)
        fehler.Add("Jahr: „von“ ist größer als „bis“.");
      else if (j1 != null && j2 != null)
        bed.Add(new JsonObject { ["type"] = "datum_zwischen", ["from"] = $"{j1}-01-01", ["to"] = $"{j2}-12-31" });
      else if (j1 != null)
        bed.Add(new JsonObject { ["type"] = "datum_nach", ["value"] = $"{j1 - 1}-12-31" });  // nach dem 31.12. des Vorjahres
      else if (j2 != null)
        bed.Add(new JsonObject { ["type"] = "datum_vor", ["value"] = $"{j2 + 1}-01-01" });   // vor dem 1.1. des Folgejahres

      // --- Fahrzeit in Minuten (die CombineEngine rechnet in Sekunden)
      int? d1 = ZsZahl(tbxZsDauerMin, 0, 100000, "Fahrzeit min", fehler);
      int? d2 = ZsZahl(tbxZsDauerMax, 0, 100000, "Fahrzeit max", fehler);
      if (d1 != null && d2 != null && d1 > d2)
        fehler.Add("Fahrzeit: „min“ ist größer als „max“.");
      else if (d1 != null && d2 != null)
        bed.Add(new JsonObject { ["type"] = "dauer_zwischen", ["from"] = d1 * 60, ["to"] = d2 * 60 });
      else if (d1 != null)
        bed.Add(new JsonObject { ["type"] = "dauer_min", ["value"] = d1 * 60 });
      else if (d2 != null)
        bed.Add(new JsonObject { ["type"] = "dauer_max", ["value"] = d2 * 60 });

      // --- weitere Bedingungen aus der KI
      foreach (var z in m_zsZusatz)
        bed.Add(z.DeepClone());

      anzahlBedingungen = bed.Count;
      var conditions = new JsonArray();
      foreach (var b in bed)
        conditions.Add(b);
      return new JsonObject
      {
        ["action"] = "combine",
        ["parameters"] = new JsonObject { ["logical"] = "and", ["conditions"] = conditions }
      };
    }

    // ------------------------------------------------------------ Buttons

    private async void ZsSuchen_Click(object sender, RoutedEventArgs e)
    {
      var dm = DataManager.Instance;
      var json = ZsErzeugeJson(out int anzahlBedingungen, out var fehler);
      if (fehler.Count > 0)
      {
        System.Windows.MessageBox.Show(string.Join("\n", fehler), "Suchformular");
        return;
      }
      if (anzahlBedingungen == 0)
      {
        System.Windows.MessageBox.Show("Bitte mindestens ein Feld ausfüllen.", "Suchformular");
        return;
      }
      if (dm._allTrains.IsEmpty)
      {
        System.Windows.MessageBox.Show("Die Zugdaten sind noch nicht geladen. Bitte später erneut versuchen.", "Suchformular");
        return;
      }

      m_zsTimer?.Stop();
      ++m_zsGeneration; // laufende Zaehlung verwerfen
      btnZsSuchen.IsEnabled = false;
      Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
      tbZsTreffer.Text = "suche …";
      try
      {
        string text = json.ToJsonString();
        var engine = dm.KiEngine;
        _log.Debug("Suchformular: " + text);
        var ids = await System.Threading.Tasks.Task.Run(() =>
        {
          using var doc = JsonDocument.Parse(text);
          return engine.ExecuteLocalTool2(doc.RootElement);
        });
        dm.ZeigeSuchergebnis(ids);
        ZsZeigeTrefferzahl(ids.Count);
        if (ids.Count == 0)
          System.Windows.MessageBox.Show("Es wurden keine Züge gefunden, die alle Bedingungen erfüllen.", "Suchformular");
      }
      catch (Exception ex)
      {
        _log.Error("Suchformular: Suche: " + ex);
        tbZsTreffer.Text = "";
        System.Windows.MessageBox.Show("Fehler bei der Suche: " + ex.Message, "Suchformular");
      }
      finally
      {
        Mouse.OverrideCursor = null;
        btnZsSuchen.IsEnabled = true;
      }
    }

    private void ZsZuruecksetzen_Click(object sender, RoutedEventArgs e)
    {
      ZsLeeren();
      ZsPlaneAktualisierung();
    }

    private void ZsLeeren()
    {
      bool alt = m_zsFuelleGerade;
      m_zsFuelleGerade = true;
      try
      {
        foreach (var cb in new[] { cbZsVon, cbZsNach, cbZsUeber, cbZsGattung, cbZsBaureihe })
        {
          cb.SelectedItem = null;
          cb.Text = "";
        }
        m_zsUeber.Clear();
        foreach (var chk in new[] { chkZsNichtUeber, chkZsPersonen, chkZsGueter, chkZsDeko, chkZsNichtBaureihe })
          chk.IsChecked = false;
        foreach (var tb in new[] { tbxZsNummer, tbxZsJahrVon, tbxZsJahrBis, tbxZsDauerMin, tbxZsDauerMax })
        {
          tb.Text = "";
          tb.ClearValue(Control.BorderBrushProperty);
        }
        m_zsZusatz.Clear();
        ZsZeigeZusatz();
      }
      finally
      {
        m_zsFuelleGerade = alt;
      }
    }

    private void ZsUeberHinzufuegen_Click(object sender, RoutedEventArgs e) => ZsUeberHinzufuegen();

    private void ZsUeberHinzufuegen()
    {
      string t = cbZsUeber.Text?.Trim() ?? "";
      if (t.Length == 0)
        return;
      bool alt = m_zsFuelleGerade;
      m_zsFuelleGerade = true;
      try
      {
        cbZsUeber.SelectedItem = null;
        cbZsUeber.Text = "";
      }
      finally
      {
        m_zsFuelleGerade = alt;
      }
      if (!m_zsUeber.Contains(t, StringComparer.OrdinalIgnoreCase))
        m_zsUeber.Add(t); // loest ZsPlaneAktualisierung aus
      else
        ZsPlaneAktualisierung();
      cbZsUeber.Focus();
    }

    private void ZsUeberEntfernen_Click(object sender, RoutedEventArgs e)
    {
      if (sender is FrameworkElement fe && fe.Tag is string t)
        m_zsUeber.Remove(t);
    }

    private void ZsZusatzEntfernen_Click(object sender, RoutedEventArgs e)
    {
      m_zsZusatz.Clear();
      ZsZeigeZusatz();
      ZsPlaneAktualisierung();
    }

    private static string ZsBeschreibe(JsonNode? n)
    {
      if (n is not JsonObject o)
        return "?";
      string typ = o["type"]?.ToString() ?? "?";
      bool neg = o["negate"] is JsonValue v && v.TryGetValue<bool>(out bool b) && b;
      if (typ == "group")
      {
        string log = o["logical"]?.ToString() == "or" ? " oder " : " und ";
        var teile = (o["conditions"] as JsonArray)?.Select(ZsBeschreibe) ?? Enumerable.Empty<string>();
        typ = "(" + string.Join(log, teile) + ")";
      }
      return neg ? "nicht " + typ : typ;
    }

    private void ZsZeigeZusatz()
    {
      if (m_zsZusatz.Count == 0)
      {
        brdZsZusatz.Visibility = Visibility.Collapsed;
        tbZsZusatz.Text = "";
        return;
      }
      brdZsZusatz.Visibility = Visibility.Visible;
      tbZsZusatz.Text = (m_zsZusatz.Count == 1 ? "+ 1 weitere Bedingung" : $"+ {m_zsZusatz.Count} weitere Bedingungen")
          + " aus der KI, die das Formular nicht anzeigen kann: " + string.Join(", ", m_zsZusatz.Select(ZsBeschreibe));
    }

    // Enter startet die Suche; im Feld "Über" fuegt Enter die Betriebsstelle hinzu.
    private void ZsFormular_PreviewKeyDown(object sender, KeyEventArgs e)
    {
      if (e.Key != Key.Enter && e.Key != Key.Return)
        return;
      var cb = ZsFindeComboBox(e.OriginalSource as DependencyObject);
      if (cb != null && cb.IsDropDownOpen)
        return; // Enter waehlt den Eintrag in der Liste
      if (cb == cbZsUeber && !string.IsNullOrWhiteSpace(cbZsUeber.Text))
      {
        ZsUeberHinzufuegen();
        e.Handled = true;
        return;
      }
      e.Handled = true;
      ZsSuchen_Click(sender, e);
    }

    private static ComboBox? ZsFindeComboBox(DependencyObject? d)
    {
      while (d != null)
      {
        if (d is ComboBox cb)
          return cb;
        d = d is Visual || d is System.Windows.Media.Media3D.Visual3D
            ? VisualTreeHelper.GetParent(d)
            : LogicalTreeHelper.GetParent(d);
      }
      return null;
    }

    // ------------------------------------------------------------ KI -> Formular

    /// <summary>
    /// Uebernimmt das von der KI erzeugte JSON ins Formular. Was das Formular nicht darstellen kann,
    /// bleibt als "weitere Bedingung" erhalten und wird bei der Suche mit ausgewertet.
    /// </summary>
    public void ZsFuelleAusKi(JsonElement analyse)
    {
      ZsFormular_Init();
      ZsLeeren();
      m_zsFuelleGerade = true;
      try
      {
        string logical = ZsStr(analyse, "logical") ?? "and";
        var bedingungen = ZsBedingungsliste(analyse);
        if (logical == "or" && bedingungen.Count > 1)
        {
          // "A oder B" auf oberster Ebene kann das Formular nicht darstellen: als eine Gruppe uebernehmen
          var arr = new JsonArray();
          foreach (var c in bedingungen)
            arr.Add(JsonNode.Parse(c.GetRawText()));
          m_zsZusatz.Add(new JsonObject { ["type"] = "group", ["logical"] = "or", ["conditions"] = arr });
        }
        else
        {
          foreach (var c in bedingungen)
          {
            if (!ZsUebernehme(c))
              m_zsZusatz.Add(JsonNode.Parse(c.GetRawText())!);
          }
        }
      }
      catch (Exception ex)
      {
        _log.Error("Suchformular: KI-Ergebnis übernehmen: " + ex);
      }
      finally
      {
        m_zsFuelleGerade = false;
      }
      ZsZeigeZusatz();
      DataManager.Instance.AddKIResultMessage("* KI-Ergebnis: " + analyse.GetRawText());
      DataManager.Instance.AddKIResultMessage("* Formular ausgefüllt – bitte prüfen und auf „Suchen“ klicken."
          + (m_zsZusatz.Count > 0 ? $" {m_zsZusatz.Count} Bedingung(en) konnten nicht ins Formular übernommen werden und werden zusätzlich ausgewertet." : ""));
      ZsPlaneAktualisierung();
    }

    private static List<JsonElement> ZsBedingungsliste(JsonElement e)
    {
      if (e.ValueKind != JsonValueKind.Object)
        return new List<JsonElement>();
      if (e.TryGetProperty("parameters", out var p) && p.ValueKind == JsonValueKind.Object
          && p.TryGetProperty("conditions", out var a) && a.ValueKind == JsonValueKind.Array)
        return a.EnumerateArray().ToList();
      if (e.TryGetProperty("conditions", out var a2) && a2.ValueKind == JsonValueKind.Array)
        return a2.EnumerateArray().ToList();
      return new List<JsonElement>();
    }

    /// <summary>String- oder Zahlwert eines Schluessels (auch unter "parameters").</summary>
    private static string? ZsStr(JsonElement e, params string[] namen)
    {
      if (e.ValueKind != JsonValueKind.Object)
        return null;
      foreach (var n in namen)
      {
        if (e.TryGetProperty(n, out var v))
        {
          if (v.ValueKind == JsonValueKind.String) return v.GetString();
          if (v.ValueKind == JsonValueKind.Number) return v.GetRawText();
        }
      }
      if (e.TryGetProperty("parameters", out var p))
        return ZsStr(p, namen);
      return null;
    }

    private static List<string> ZsListe(JsonElement e, params string[] namen)
    {
      foreach (var n in namen)
      {
        if (e.TryGetProperty(n, out var v))
        {
          if (v.ValueKind == JsonValueKind.Array)
            return v.EnumerateArray().Where(x => x.ValueKind == JsonValueKind.String)
                    .Select(x => x.GetString()!.Trim()).Where(x => x.Length > 0).ToList();
          if (v.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(v.GetString()))
            return new List<string> { v.GetString()!.Trim() };
        }
      }
      return new List<string>();
    }

    private static bool ZsIstNegiert(JsonElement c) =>
        c.TryGetProperty("negate", out var n) && n.ValueKind == JsonValueKind.True;

    private static bool ZsFeldFrei(ComboBox cb, string? wert) =>
        string.IsNullOrWhiteSpace(cb.Text) || string.IsNullOrWhiteSpace(wert)
        || string.Equals(cb.Text.Trim(), wert.Trim(), StringComparison.OrdinalIgnoreCase);

    private static bool ZsFeldFrei(TextBox tb) => string.IsNullOrWhiteSpace(tb.Text);

    private static void ZsSetze(ComboBox cb, string? wert)
    {
      if (!string.IsNullOrWhiteSpace(wert))
        cb.Text = wert.Trim();
    }

    private static DateTime? ZsDatum(string? s)
    {
      if (string.IsNullOrWhiteSpace(s))
        return null;
      if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
        return d;
      if (int.TryParse(s, out int jahr) && jahr > 1800 && jahr < 2200)
        return new DateTime(jahr, 1, 1);
      return null;
    }

    private static int? ZsMinuten(string? sekunden)
    {
      if (string.IsNullOrWhiteSpace(sekunden))
        return null;
      if (double.TryParse(sekunden, NumberStyles.Float, CultureInfo.InvariantCulture, out double s) && s >= 0)
        return (int)Math.Round(s / 60.0);
      return null;
    }

    private bool ZsSetzeZugart(string? wert)
    {
      switch ((wert ?? "").Trim().ToLowerInvariant())
      {
        case "personen": case "personenzug": chkZsPersonen.IsChecked = true; return true;
        case "gueter": case "güter": case "gueterzug": case "güterzug": chkZsGueter.IsChecked = true; return true;
        case "deko": case "dekozug": chkZsDeko.IsChecked = true; return true;
        default: return false;
      }
    }

    private void ZsFuegeGattungHinzu(string wert)
    {
      var liste = ZsTeile(cbZsGattung.Text, ',', ';');
      if (!liste.Contains(wert, StringComparer.OrdinalIgnoreCase))
        liste.Add(wert);
      cbZsGattung.Text = string.Join(", ", liste);
    }

    /// <summary>Uebernimmt eine Bedingung ins Formular. false = nicht darstellbar (oder Feld schon belegt).</summary>
    private bool ZsUebernehme(JsonElement c)
    {
      if (c.ValueKind != JsonValueKind.Object)
        return false;
      string typ = ZsStr(c, "type") ?? "";
      bool neg = ZsIstNegiert(c);

      switch (typ)
      {
        case "von_nach":
          {
            if (neg) return false;
            string? von = ZsStr(c, "from", "start", "von");
            string? nach = ZsStr(c, "to", "nach", "ziel");
            if (!ZsFeldFrei(cbZsVon, von) || !ZsFeldFrei(cbZsNach, nach)) return false;
            ZsSetze(cbZsVon, von);
            ZsSetze(cbZsNach, nach);
            return true;
          }
        case "von_nach_ueber":
          {
            if (neg || chkZsNichtUeber.IsChecked == true) return false;
            string? von = ZsStr(c, "from");
            string? nach = ZsStr(c, "to");
            if (!ZsFeldFrei(cbZsVon, von) || !ZsFeldFrei(cbZsNach, nach)) return false;
            ZsSetze(cbZsVon, von);
            ZsSetze(cbZsNach, nach);
            foreach (var v in ZsListe(c, "via"))
              if (!m_zsUeber.Contains(v, StringComparer.OrdinalIgnoreCase)) m_zsUeber.Add(v);
            return true;
          }
        case "ueber":
          {
            var stationen = ZsListe(c, "stations", "ueber", "via");
            if (stationen.Count == 0) return false;
            if (m_zsUeber.Count > 0 && (chkZsNichtUeber.IsChecked == true) != neg) return false;
            chkZsNichtUeber.IsChecked = neg;
            foreach (var v in stationen)
              if (!m_zsUeber.Contains(v, StringComparer.OrdinalIgnoreCase)) m_zsUeber.Add(v);
            return true;
          }
        case "fahrzeug":
          {
            string? br = ZsStr(c, "pattern", "fahrzeug", "baureihe");
            if (string.IsNullOrWhiteSpace(br) || !string.IsNullOrWhiteSpace(cbZsBaureihe.Text)) return false;
            ZsSetze(cbZsBaureihe, br);
            chkZsNichtBaureihe.IsChecked = neg;
            return true;
          }
        case "zugnummer":
          {
            var nr = ZsListe(c, "patterns", "nummern");
            if (neg || nr.Count == 0 || !ZsFeldFrei(tbxZsNummer)) return false;
            tbxZsNummer.Text = string.Join(", ", nr);
            return true;
          }
        case "zuggattung":
          {
            string? g = ZsStr(c, "value");
            if (neg || string.IsNullOrWhiteSpace(g)) return false;
            ZsFuegeGattungHinzu(g.Trim());
            return true;
          }
        case "zugart":
          {
            if (neg) return false;
            return ZsSetzeZugart(ZsStr(c, "value"));
          }
        case "datum_nach":
          {
            var d = ZsDatum(ZsStr(c, "value", "from"));
            if (neg || d == null || !ZsFeldFrei(tbxZsJahrVon)) return false;
            tbxZsJahrVon.Text = (d.Value.Month == 12 && d.Value.Day == 31 ? d.Value.Year + 1 : d.Value.Year).ToString();
            return true;
          }
        case "datum_vor":
          {
            var d = ZsDatum(ZsStr(c, "value", "to"));
            if (neg || d == null || !ZsFeldFrei(tbxZsJahrBis)) return false;
            tbxZsJahrBis.Text = (d.Value.Month == 1 && d.Value.Day == 1 ? d.Value.Year - 1 : d.Value.Year).ToString();
            return true;
          }
        case "datum_zwischen":
          {
            var d1 = ZsDatum(ZsStr(c, "from", "value"));
            var d2 = ZsDatum(ZsStr(c, "to"));
            if (neg || d1 == null || d2 == null || !ZsFeldFrei(tbxZsJahrVon) || !ZsFeldFrei(tbxZsJahrBis)) return false;
            tbxZsJahrVon.Text = d1.Value.Year.ToString();
            tbxZsJahrBis.Text = d2.Value.Year.ToString();
            return true;
          }
        case "dauer_min":
          {
            var m = ZsMinuten(ZsStr(c, "value", "from"));
            if (neg || m == null || !ZsFeldFrei(tbxZsDauerMin)) return false;
            tbxZsDauerMin.Text = m.ToString();
            return true;
          }
        case "dauer_max":
          {
            var m = ZsMinuten(ZsStr(c, "value", "to"));
            if (neg || m == null || !ZsFeldFrei(tbxZsDauerMax)) return false;
            tbxZsDauerMax.Text = m.ToString();
            return true;
          }
        case "dauer_zwischen":
          {
            var m1 = ZsMinuten(ZsStr(c, "from", "value"));
            var m2 = ZsMinuten(ZsStr(c, "to"));
            if (neg || m1 == null || m2 == null || !ZsFeldFrei(tbxZsDauerMin) || !ZsFeldFrei(tbxZsDauerMax)) return false;
            tbxZsDauerMin.Text = m1.ToString();
            tbxZsDauerMax.Text = m2.ToString();
            return true;
          }
        case "group":
          {
            if (neg || !c.TryGetProperty("conditions", out var arr) || arr.ValueKind != JsonValueKind.Array) return false;
            var kinder = arr.EnumerateArray().ToList();
            string logical = ZsStr(c, "logical") ?? "and";
            if (logical == "or")
            {
              // ODER-Gruppe nur, wenn sie ausschliesslich aus Zugarten oder ausschliesslich aus Gattungen besteht
              if (kinder.Count > 0 && kinder.All(k => ZsStr(k, "type") == "zugart" && !ZsIstNegiert(k)))
              {
                bool ok = kinder.All(k => ZsSetzeZugart(ZsStr(k, "value")));
                return ok;
              }
              if (kinder.Count > 0 && kinder.All(k => ZsStr(k, "type") == "zuggattung" && !ZsIstNegiert(k)
                                                  && !string.IsNullOrWhiteSpace(ZsStr(k, "value"))))
              {
                foreach (var k in kinder)
                  ZsFuegeGattungHinzu(ZsStr(k, "value")!.Trim());
                return true;
              }
              return false;
            }
            // UND-Gruppe: Teile einzeln uebernehmen, den Rest als weitere Bedingungen behalten
            foreach (var k in kinder)
            {
              if (!ZsUebernehme(k))
                m_zsZusatz.Add(JsonNode.Parse(k.GetRawText())!);
            }
            return true;
          }
        default:
          return false; // z.B. ml_* -> bleibt als weitere Bedingung erhalten
      }
    }
  }
}
