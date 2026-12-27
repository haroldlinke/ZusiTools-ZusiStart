// BedingungenFenster.xaml.cs - Version: 8.8.7-osm.208 (2026-12-27) - Bedingung mit dem Namen einer Kennlicht-Fahrstrasse erklaeren
// BedingungenFenster.xaml.cs - Version: 8.8.7-osm.207 (2026-12-27) - Fahrstrassen ueber Kennlichtsignale
// BedingungenFenster.xaml.cs - Version: 8.8.7-osm.203 (2026-12-27) - abzweigend befahrene Weichen am Gleisverlauf erkennen
// BedingungenFenster.xaml.cs - Version: 8.8.7-osm.201 (2026-12-27) - Geschwindigkeit je Weiche
// BedingungenFenster.xaml.cs - Version: 8.8.7-osm.195 (2026-12-26) - neu: Bedingungsdatei von fahrstr_gen bearbeiten
//
// Liste aller Bedingungen eines Moduls mit Pruefung gegen die tatsaechlich moeglichen Fahrwege; Bedingungen anlegen,
// aendern und loeschen; Kopfangaben der Datei. Aenderungen teilt sich das Fenster mit dem Fahrstrassen-Finder
// (BedingungsVerwaltung); geschrieben wird erst beim Speichern (bisheriger Stand als .bak).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ZusiCLIProject.Routegraph2.Modell;

namespace ZusiCLIProject.Routegraph2
{
  public partial class BedingungenFenster : Window
  {
    private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(BedingungenFenster));

    /// <summary>Zeile der Bedingungsliste.</summary>
    public sealed class BedingungsZeile
    {
      public BedingungsZeile(string name, int weichen, BedingungsStatus status)
      {
        Name = name;
        Weichen = weichen;
        (Pruefung, Erklaerung, Fehler) = status switch
        {
          BedingungsStatus.Ok => ("ok", "Genau ein Fahrweg erfüllt die Bedingung.", false),
          BedingungsStatus.OhneWirkung => ("ohne Wirkung", "Diesen Fahrweg nimmt fahrstr_gen auch ohne die Bedingung.", false),
          BedingungsStatus.Mehrdeutig => ("mehrdeutig", "Mehrere Fahrwege erfüllen die Bedingung, fahrstr_gen nimmt den ersten.", false),
          BedingungsStatus.PasstNicht => ("passt nicht", "Kein Fahrweg erfüllt die Bedingung, fahrstr_gen beachtet sie nicht.", true),
          _ when name.Split(" -> ").Length > 2 => ("wirkungslos", "Bedingungen gelten nur von Signal zu Signal. Für Fahrstraßen über Kennlichtsignale braucht fahrstr_gen je Abschnitt eine eigene.", true), // 8.8.7-osm.208
          _ => ("unbekannt", "Start oder Ziel nicht gefunden: Signal umbenannt, anderer Fahrstraßentyp oder Nachbarmodul nicht geladen.", true),
        };
        Erklaerung = name + "\n" + Erklaerung; // lange Namen sind in der Liste gekuerzt
      }
      public string Name { get; }
      public int Weichen { get; }
      public string Pruefung { get; }
      public string Erklaerung { get; }
      public bool Fehler { get; }
    }

    /// <summary>Weiche mit Haken.</summary>
    public sealed class WeichenZeile
    {
      public BedingungsWeiche Weiche { get; init; } = null!;
      public bool Gewaehlt { get; set; }
      public string Text { get; init; } = "";
      public string Erklaerung { get; init; } = "";
    }

    /// <summary>Fahrweg im Gleisplan hervorheben.</summary>
    public event Action<Fahrweg>? FahrwegZeigen;
    public event Action<Fahrweg>? Zoomen;

    private readonly BedingungsVerwaltung m_verwaltung;
    private bool m_intern;
    private string m_unbekannterName = ""; // Bedingung ohne auffindbare Fahrstrasse

    public BedingungenFenster(BedingungsVerwaltung verwaltung)
    {
      m_verwaltung = verwaltung;
      InitializeComponent();
      m_verwaltung.Geaendert += Verwaltung_Geaendert;
      Closed += (s, e) => m_verwaltung.Geaendert -= Verwaltung_Geaendert;
      PreviewKeyDown += (s, e) =>
      {
        if (e.Key == Key.S && Keyboard.Modifiers == ModifierKeys.Control)
        {
          Speichere();
          e.Handled = true;
        }
      };
    }

    private Strecke? Modul => (m_modul.SelectedItem as ModulZeile)?.Strecke;
    private BedingungsDatei? Datei => Modul == null ? null : m_verwaltung.Datei(Modul);
    private int Typ => m_art.SelectedItem is ComboBoxItem i && int.TryParse(i.Tag as string, out int t) ? t : FahrstrTyp.Zug;
    private Strecke.ElementInfo? Start => (m_start.SelectedItem as SignalZeileAuswahl)?.Ort;
    private Strecke.ElementInfo? Ziel => (m_ziel.SelectedItem as SignalZeileAuswahl)?.Ort;
    private Fahrweg? Weg => (m_wege.SelectedItem as FahrwegZeile)?.Weg;

    /// <summary>Name der Fahrstrasse, die gerade bearbeitet wird.</summary>
    private string AktuellerName => Start != null && Ziel != null ? Start.Signale[0].Beschreibung + " -> " + Ziel.Signale[0].Beschreibung : m_unbekannterName;

    private List<Fahrweg> Wege() => Start == null || Ziel == null ? new List<Fahrweg>()
      : m_verwaltung.Suche(Start, Typ).Fahrwege.Where(f => ReferenceEquals(f.Ziel, Ziel)).ToList();

    //-------------------------------------------------------------------
    /// <summary>Module neu anbieten (nach dem Laden) und das Modul waehlen; fahrweg = gleich zum Bearbeiten oeffnen.</summary>
    public void Zeige(Strecke? strecke, Fahrweg? fahrweg)
    {
      string vorher = Modul?.Pfad ?? "";
      m_intern = true;
      var module = m_verwaltung.Module();
      m_modul.ItemsSource = module;
      m_modul.SelectedItem = module.FirstOrDefault(m => ReferenceEquals(m.Strecke, strecke))
                             ?? module.FirstOrDefault(m => string.Equals(m.Strecke.Pfad, vorher, StringComparison.OrdinalIgnoreCase))
                             ?? module.FirstOrDefault();
      m_intern = false;
      ModulGewechselt();
      if (fahrweg != null)
      {
        fahrweg = fahrweg.Einzelwege.FirstOrDefault(t => !t.IstStandard) ?? fahrweg.Einzelwege[0]; // 8.8.7-osm.207: Bedingungen gibt es nur je Abschnitt
        WaehleFahrstrasse(fahrweg.Start, fahrweg.Ziel, fahrweg.Typ);
        if (Datei?.Enthaelt(fahrweg.Name) != true)
          m_wege.SelectedItem = m_wege.Items.OfType<FahrwegZeile>().FirstOrDefault(z => ReferenceEquals(z.Weg, fahrweg));
        WaehleInListe(fahrweg.Name);
      }
    }

    private void Verwaltung_Geaendert()
    {
      string name = AktuellerName;
      FuelleKopf();
      FuelleListe();
      WaehleInListe(name);
      FuelleWege();
    }

    private void ModulGewechselt()
    {
      FuelleKopf();
      FuelleListe();
      FuelleStarts(null);
    }

    private void FuelleKopf()
    {
      var datei = Datei;
      m_kopf.IsEnabled = datei != null;
      m_inhalt.IsEnabled = datei != null;
      m_intern = true;
      m_pfad.Text = datei == null ? "" : (datei.Geaendert ? "* " : "") + datei.Pfad + (File.Exists(datei.Pfad) ? "" : "  (neu)");
      m_pfad.ToolTip = datei?.Pfad;
      if (datei != null)
      {
        m_typen.Text = datei.FahrstrTypen;
        m_flankenschutz.IsChecked = datei.Flankenschutz;
        m_alternative.IsChecked = datei.AlternativeFahrwege;
        m_deckungssignale.IsChecked = datei.KeineDeckungssignalNamen;
      }
      m_intern = false;
      m_status.Text = Modul == null ? "Kein Modul geladen."
        : datei == null ? m_verwaltung.FehlerVon(Modul)
        : m_verwaltung.AblageVon(Modul) switch
        {
          ModulAblage.Offiziell => "Das Modul liegt im offiziellen Datenverzeichnis. Dort wird nichts gespeichert; bitte „Speichern unter“ verwenden.",
          ModulAblage.Ausserhalb => "Das Modul liegt außerhalb der Zusi-Datenverzeichnisse. fahrstr_gen kann die Weichen dann nicht zuordnen.",
          _ => "",
        };
    }

    private void FuelleListe()
    {
      var datei = Datei;
      m_intern = true;
      m_liste.ItemsSource = datei == null || Modul == null ? null
        : datei.Namen.Select(n => new BedingungsZeile(n, datei.Weichen(n)?.Count ?? 0, m_verwaltung.Status(Modul, datei, n)))
                     .OrderBy(z => BedingungsVerwaltung.SortierSchluessel(z.Name), StringComparer.CurrentCultureIgnoreCase).ToList();
      m_intern = false;
      m_listeRahmen.Header = $"Bedingungen ({m_liste.Items.Count})";
      m_loeschen.IsEnabled = m_liste.SelectedItem != null;
    }

    private void WaehleInListe(string name)
    {
      m_intern = true;
      m_liste.SelectedItem = m_liste.Items.OfType<BedingungsZeile>().FirstOrDefault(z => z.Name == name);
      m_intern = false;
      if (m_liste.SelectedItem != null)
        m_liste.ScrollIntoView(m_liste.SelectedItem);
      m_loeschen.IsEnabled = m_liste.SelectedItem != null;
    }

    //-------------------------------------------------------------------
    // rechte Seite: Start, Ziel, Fahrwege, Weichen
    private void WaehleFahrstrasse(Strecke.ElementInfo start, Strecke.ElementInfo ziel, int typ)
    {
      m_unbekannterName = "";
      m_intern = true;
      m_art.SelectedItem = m_art.Items.OfType<ComboBoxItem>().FirstOrDefault(i => (string)i.Tag == typ.ToString());
      m_intern = false;
      FuelleStarts(start);
      FuelleZiele(ziel);
    }

    private void FuelleStarts(Strecke.ElementInfo? auswahl)
    {
      m_intern = true;
      //var starts = Modul == null ? new List<SignalZeileAuswahl>() : SignalZeileAuswahl.Erzeuge(m_verwaltung.Startsignale(Modul, Typ)); // 8.8.7-osm.207
      var signale = Modul == null ? Enumerable.Empty<Strecke.ElementInfo>() : m_verwaltung.Startsignale(Modul, Typ); // 8.8.7-osm.207
      var starts = SignalZeileAuswahl.Erzeuge(auswahl == null ? signale : signale.Union(new[] { auswahl })); // 8.8.7-osm.207: auch Kennlichtsignale
      m_start.ItemsSource = starts;
      m_start.SelectedItem = starts.FirstOrDefault(s => ReferenceEquals(s.Ort, auswahl));
      m_intern = false;
      FuelleZiele(null);
    }

    private void FuelleZiele(Strecke.ElementInfo? auswahl)
    {
      m_intern = true;
      var ziele = Start == null ? new List<SignalZeileAuswahl>()
        : SignalZeileAuswahl.Erzeuge(m_verwaltung.Suche(Start, Typ).Fahrwege.Select(f => f.Ziel).Distinct()
            .OrderBy(z => BedingungsVerwaltung.SortierSchluessel(z.Signale[0].Beschreibung), StringComparer.CurrentCultureIgnoreCase));
      m_ziel.ItemsSource = ziele;
      m_ziel.SelectedItem = ziele.FirstOrDefault(s => ReferenceEquals(s.Ort, auswahl)) ?? (ziele.Count == 1 ? ziele[0] : null);
      m_intern = false;
      FuelleWege();
    }

    // Fahrwege anzeigen; ausgewaehlt ist der, den fahrstr_gen zurzeit einrichtet
    private void FuelleWege()
    {
      var wege = Wege();
      var zeilen = FahrwegZeile.Erzeuge(wege, Datei);
      m_intern = true;
      m_wege.ItemsSource = zeilen;
      m_wege.SelectedItem = zeilen.FirstOrDefault(z => z.Gewaehlt);
      m_intern = false;
      FuelleWeichen(Datei?.Weichen(AktuellerName));
      if (Weg != null)
        FahrwegZeigen?.Invoke(Weg);
    }

    /// <summary>Weichen des gewaehlten Fahrwegs; dazu Weichen der Bedingung, die er nicht enthaelt.</summary>
    private void FuelleWeichen(IReadOnlyCollection<BedingungsWeiche>? gewaehlt)
    {
      gewaehlt ??= Array.Empty<BedingungsWeiche>();
      var zeilen = new List<WeichenZeile>();
      foreach (var w in Weg?.Weichen ?? Array.Empty<FahrwegWeiche>())
      {
        if (zeilen.Any(z => z.Weiche.PasstZu(w)))
          continue;
        string modul = ReferenceEquals(w.Ort.ParentBuffer.Strecke, Modul) || w.Ort.ParentBuffer.Strecke == null ? "" : ", " + BedingungsVerwaltung.KurzName(w.Ort.ParentBuffer.Strecke);
        zeilen.Add(new WeichenZeile
        {
          Weiche = BedingungsWeiche.Von(w),
          Gewaehlt = gewaehlt.Any(b => b.PasstZu(w)),
          //Text = $"{w.Name}, Lage {w.Lage}{(w.Lage == 1 ? "" : " (abzweigend)")}{modul}", // 8.8.7-osm.201
          Text = $"{w.Name}, Lage {w.Lage}{(w.Abzweigend ? " (abzweigend)" : "")}{(Weg?.VmaxWeiche(w) is { } v ? $", {Fahrweg.KmH(v.V)} km/h" : "")}{modul}", // 8.8.7-osm.201 // 8.8.7-osm.203
          Erklaerung = $"Element {w.Ort.ParentBuffer.Nummer}, Referenzpunkt {w.Referenz.Nr}",
        });
      }
      foreach (var b in gewaehlt.Where(b => Weg == null || !Weg.Weichen.Any(b.PasstZu)))
      {
        var referenz = m_verwaltung.Netz?.Get(b.Modul.Trim().TrimStart('\\'))?.ReferenzNr(b.Ref);
        zeilen.Add(new WeichenZeile
        {
          Weiche = b,
          Gewaehlt = true,
          Text = $"{(referenz == null ? "Ref " + b.Ref : FahrwegWeiche.NameVon(referenz))}, Lage {b.Lage} – nicht in diesem Fahrweg",
          Erklaerung = $"Referenzpunkt {b.Ref} in {b.Modul}",
        });
      }
      m_weichen.ItemsSource = zeilen;
      ZeigeWirkung();
    }

    private List<BedingungsWeiche> GewaehlteWeichen() => m_weichen.Items.OfType<WeichenZeile>().Where(z => z.Gewaehlt).Select(z => z.Weiche).ToList();

    private void ZeigeWirkung()
    {
      var datei = Datei;
      string name = AktuellerName;
      if (datei == null || name.Length == 0)
      {
        m_wirkung.Text = "Bedingung links auswählen oder Start und Ziel wählen.";
        m_uebernehmen.IsEnabled = false;
        return;
      }
      var wege = Wege();
      if (wege.Count == 0)
      {
        m_wirkung.Text = $"„{name}“ " + (name.Split(" -> ").Length > 2 ? "führt über ein Kennlichtsignal. fahrstr_gen beachtet Bedingungen nur je Abschnitt von Signal zu Signal." : "wurde nicht gefunden.") + " Die Bedingung lässt sich nur löschen."; // 8.8.7-osm.208
        m_uebernehmen.IsEnabled = false;
        return;
      }
      var weichen = GewaehlteWeichen();
      var passend = BedingungsDatei.Filtere(wege, weichen);
      string text = weichen.Count == 0 ? "Ohne Weichen gibt es keine Bedingung; fahrstr_gen nimmt den Standardweg."
        : passend.Count == 0 ? "Kein Fahrweg enthält alle diese Weichenlagen. fahrstr_gen würde die Bedingung nicht beachten."
        : passend.Count == 1 ? $"Eindeutig: 1 von {wege.Count} Wegen passt."
        : $"{passend.Count} von {wege.Count} Wegen passen, fahrstr_gen nimmt den ersten.";
      m_wirkung.Text = text;
      var bisher = datei.Weichen(name);
      m_uebernehmen.IsEnabled = !(bisher ?? new List<BedingungsWeiche>()).ToHashSet().SetEquals(weichen);
    }

    //-------------------------------------------------------------------
    // Bedienung
    private void Modul_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (m_intern)
        return;
      m_unbekannterName = "";
      ModulGewechselt();
    }

    private void Liste_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (m_intern)
        return;
      m_loeschen.IsEnabled = m_liste.SelectedItem != null;
      if (m_liste.SelectedItem is not BedingungsZeile zeile || Modul == null || Datei == null)
        return;
      var weg = m_verwaltung.WegeMitName(Modul, zeile.Name, BedingungsVerwaltung.TypenAus(Datei.FahrstrTypen)).FirstOrDefault()
                ?? m_verwaltung.WegeMitName(Modul, zeile.Name, FahrstrTyp.Zug | FahrstrTyp.Anzeige | FahrstrTyp.Rangier).FirstOrDefault();
      if (weg != null)
        WaehleFahrstrasse(weg.Start, weg.Ziel, weg.Typ);
      else
      {
        m_unbekannterName = zeile.Name;
        FuelleStarts(null);
      }
    }

    private void Liste_PreviewKeyDown(object sender, KeyEventArgs e)
    {
      if (e.Key == Key.Delete)
      {
        Loesche();
        e.Handled = true;
      }
    }

    private void Neu_Click(object sender, RoutedEventArgs e)
    {
      WaehleInListe("");
      m_unbekannterName = "";
      FuelleStarts(null);
      m_start.Focus();
      m_start.IsDropDownOpen = true;
    }

    private void Loeschen_Click(object sender, RoutedEventArgs e) => Loesche();

    private void Loesche()
    {
      if (m_liste.SelectedItem is not BedingungsZeile zeile || Datei == null)
        return;
      m_unbekannterName = "";
      Datei.Entferne(zeile.Name);
      m_verwaltung.MeldeAenderung();
    }

    private void Art_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (m_intern || !IsInitialized)
        return;
      m_unbekannterName = "";
      FuelleStarts(Start);
    }

    private void Start_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (m_intern)
        return;
      m_unbekannterName = "";
      FuelleZiele(null);
      WaehleInListe(AktuellerName);
    }

    private void Ziel_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (m_intern)
        return;
      FuelleWege();
      WaehleInListe(AktuellerName);
    }

    private void Wege_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (m_intern || Weg == null)
        return;
      // Standardweg braucht keine Bedingung, sonst die kennzeichnenden Weichen vorschlagen
      FuelleWeichen(Weg.IstStandard ? null : BedingungsDatei.KennzeichnendeWeichen(Weg, Wege()).Select(BedingungsWeiche.Von).ToList());
      FahrwegZeigen?.Invoke(Weg);
    }

    private void Wege_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
      if (Weg != null)
        Zoomen?.Invoke(Weg);
    }

    private void Weiche_Click(object sender, RoutedEventArgs e) => ZeigeWirkung();

    private void Uebernehmen_Click(object sender, RoutedEventArgs e)
    {
      string name = AktuellerName;
      if (Datei == null || name.Length == 0)
        return;
      Datei.Setze(name, GewaehlteWeichen());
      m_verwaltung.MeldeAenderung();
    }

    private void Kopf_Click(object sender, RoutedEventArgs e) => UebernimmKopf();
    private void Kopf_LostFocus(object sender, KeyboardFocusChangedEventArgs e) => UebernimmKopf();
    private void Typen_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (!m_intern && IsInitialized)
        Dispatcher.BeginInvoke(new Action(UebernimmKopf)); // Text ist erst danach gesetzt
    }

    private void UebernimmKopf()
    {
      var datei = Datei;
      if (m_intern || datei == null)
        return;
      bool vorher = datei.Geaendert;
      string typen = datei.FahrstrTypen;
      datei.Flankenschutz = m_flankenschutz.IsChecked == true;
      datei.AlternativeFahrwege = m_alternative.IsChecked == true;
      datei.KeineDeckungssignalNamen = m_deckungssignale.IsChecked == true;
      datei.FahrstrTypen = m_typen.Text;
      if (datei.Geaendert != vorher || typen != datei.FahrstrTypen)
        m_verwaltung.MeldeAenderung();
    }

    //-------------------------------------------------------------------
    // Datei
    private const string DateiFilter = "Bedingungsdateien|*.fahrstr_gen.xml|XML-Dateien|*.xml";

    private void Laden_Click(object sender, RoutedEventArgs e)
    {
      if (Modul == null || !DarfVerwerfen())
        return;
      var dialog = new Microsoft.Win32.OpenFileDialog { Title = "Bedingungsdatei laden", Filter = DateiFilter, InitialDirectory = Path.GetDirectoryName(Modul.Vollpfad) };
      if (dialog.ShowDialog(this) != true)
        return;
      try
      {
        m_verwaltung.SetzeDatei(Modul, BedingungsDatei.Lade(dialog.FileName));
      }
      catch (Exception ex)
      {
        Log.Warn("Bedingungsdatei nicht lesbar: " + dialog.FileName, ex);
        MessageBox.Show(this, "Die Datei ist nicht lesbar.\n\n" + ex.Message, Title, MessageBoxButton.OK, MessageBoxImage.Warning);
      }
    }

    private void NeuEinlesen_Click(object sender, RoutedEventArgs e)
    {
      if (Modul != null && DarfVerwerfen())
        m_verwaltung.LiesNeu(Modul);
    }

    private bool DarfVerwerfen()
      => Datei?.Geaendert != true
         || MessageBox.Show(this, "Nicht gespeicherte Änderungen verwerfen?", Title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

    private void Speichern_Click(object sender, RoutedEventArgs e) => Speichere();

    private void Speichere()
    {
      UebernimmKopf();
      if (Modul != null && Datei is { } datei && Speichere(this, m_verwaltung, Modul, datei, unter: false) is { Length: > 0 } text)
        m_status.Text = text;
    }

    private void SpeichernUnter_Click(object sender, RoutedEventArgs e)
    {
      UebernimmKopf();
      if (Modul != null && Datei is { } datei && Speichere(this, m_verwaltung, Modul, datei, unter: true) is { Length: > 0 } text)
        m_status.Text = text;
    }

    private void Vorschau_Click(object sender, RoutedEventArgs e)
    {
      UebernimmKopf();
      if (Datei == null)
        return;
      new Window
      {
        Title = "Vorschau: " + Path.GetFileName(Datei.Pfad),
        Owner = this,
        Width = 760,
        Height = 520,
        WindowStartupLocation = WindowStartupLocation.CenterOwner,
        Content = new TextBox
        {
          Text = Datei.AlsText(),
          IsReadOnly = true,
          FontFamily = new System.Windows.Media.FontFamily("Consolas"),
          HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
          VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        },
      }.Show();
    }

    private void Schliessen_Click(object sender, RoutedEventArgs e) => Close();

    /// <summary>Speichert alle geaenderten Bedingungsdateien; liefert die Meldung fuer den Anwender.</summary>
    public static string SpeichereAlle(Window? besitzer, BedingungsVerwaltung verwaltung)
    {
      var texte = new List<string>();
      foreach (var (modul, datei) in verwaltung.Ungespeicherte)
        texte.Add(Speichere(besitzer, verwaltung, verwaltung.Netz?.Get(modul), datei, unter: false));
      return string.Join("\n", texte.Where(t => t.Length > 0));
    }

    // strecke == null: Modul ist nicht mehr geladen
    private static string Speichere(Window? besitzer, BedingungsVerwaltung verwaltung, Strecke? strecke, BedingungsDatei datei, bool unter)
    {
      const string titel = "Bedingungen speichern";
      string pfad = datei.Pfad;
      // im offiziellen Datenverzeichnis nichts schreiben
      if (unter || (strecke != null && verwaltung.AblageVon(strecke) == ModulAblage.Offiziell && pfad == BedingungsDatei.PfadFuer(strecke.Vollpfad)))
      {
        var dialog = new Microsoft.Win32.SaveFileDialog { Title = titel, Filter = DateiFilter, FileName = Path.GetFileName(pfad), InitialDirectory = Path.GetDirectoryName(pfad) };
        if (strecke != null && verwaltung.AblageVon(strecke) == ModulAblage.Offiziell && ZusiDaten.EigenesVerzeichnis() is { Length: > 0 } eigenes)
        {
          string ordner = Path.Combine(eigenes, Path.GetDirectoryName(strecke.Pfad) ?? "");
          dialog.InitialDirectory = Directory.Exists(ordner) ? ordner : eigenes;
        }
        if ((besitzer == null ? dialog.ShowDialog() : dialog.ShowDialog(besitzer)) != true)
          return "";
        pfad = dialog.FileName;
      }
      else if (datei.ExternGeaendert)
      {
        string frage = $"{Path.GetFileName(pfad)} wurde inzwischen von einem anderen Programm geändert.\n\nTrotzdem überschreiben? (Der andere Stand bleibt als .bak erhalten.)";
        if (Frage(besitzer, frage, titel) != MessageBoxResult.Yes)
          return "Nicht gespeichert.";
      }
      try
      {
        datei.Speichere(pfad);
        Log.Info("Bedingungsdatei gespeichert: " + pfad);
        verwaltung.MeldeAenderung();
        string text = "Gespeichert: " + pfad;
        if (strecke != null && !string.Equals(pfad, BedingungsDatei.PfadFuer(strecke.Vollpfad), StringComparison.OrdinalIgnoreCase))
          text += "\nfahrstr_gen findet nur die Datei „" + Path.GetFileName(BedingungsDatei.PfadFuer(strecke.Vollpfad)) + "“ neben der Streckendatei von selbst; diese hier dort bitte auswählen.";
        return text;
      }
      catch (Exception ex)
      {
        Log.Warn("Bedingungsdatei nicht gespeichert: " + pfad, ex);
        string text = "Speichern fehlgeschlagen: " + ex.Message;
        if (besitzer == null)
          MessageBox.Show(text, titel, MessageBoxButton.OK, MessageBoxImage.Warning);
        else
          MessageBox.Show(besitzer, text, titel, MessageBoxButton.OK, MessageBoxImage.Warning);
        return text;
      }
    }

    private static MessageBoxResult Frage(Window? besitzer, string text, string titel)
      => besitzer == null ? MessageBox.Show(text, titel, MessageBoxButton.YesNo, MessageBoxImage.Question)
                          : MessageBox.Show(besitzer, text, titel, MessageBoxButton.YesNo, MessageBoxImage.Question);
  }
}
