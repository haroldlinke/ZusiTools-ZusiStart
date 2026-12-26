// FahrstrassenFinderLeiste.xaml.cs - Version: 8.8.7-osm.195 (2026-12-26) - neu: Seitenleiste "Fahrstrassen-Finder" im Routegraph
//
// Startsignal waehlen (Liste oder Klick im Gleisplan), alle Fahrwege mit Vmax durchblaettern (Pfeiltasten) und den
// gewuenschten in die Bedingungsdatei von fahrstr_gen uebernehmen (Eingabetaste). Das Zeichnen im Gleisplan macht
// RouteGraph2Control (RouteGraph2Control.Finder.cs).
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;
using ZusiCLIProject.Routegraph2.Modell;

namespace ZusiCLIProject.Routegraph2
{
  /// <summary>Anzeigetexte eines Fahrwegs (Finder und Fenster "Bedingungen").</summary>
  public sealed class FahrwegZeile
  {
    public FahrwegZeile(Fahrweg weg, string gruppe, bool gewaehlt, bool perBedingung)
    {
      Weg = weg;
      Gewaehlt = gewaehlt;
      Gruppe = gruppe;
      VmaxSignal = Geschwindigkeiten(weg);
      VmaxGleis = weg.VmaxGleis > 0 ? Fahrweg.KmH(weg.VmaxGleis).ToString() : "–";
      Laenge = $"{weg.Laenge:0} m";
      Abzweigend = weg.Abzweigend.ToString();
      var hinweise = new List<string>();
      if (weg.IstSchnellster)
        hinweise.Add("★ schnellster");
      if (weg.IstStandard && weg.AnzahlZumZiel > 1)
        hinweise.Add("Standard");
      if (perBedingung)
        hinweise.Add("Bedingung");
      Hinweis = string.Join(", ", hinweise);
      Tooltip = ErzeugeTooltip();
    }

    public Fahrweg Weg { get; }
    /// <summary>Diesen Weg richtet fahrstr_gen mit den aktuellen Bedingungen ein.</summary>
    public bool Gewaehlt { get; }
    public string Gruppe { get; }
    public string VmaxSignal { get; }
    public string VmaxGleis { get; }
    public string Laenge { get; }
    public string Abzweigend { get; }
    public string Hinweis { get; }
    public string Tooltip { get; }
    public string Zusammenfassung => $"{VmaxSignal} km/h, {Laenge}" + (Hinweis.Length > 0 ? ", " + Hinweis : "");

    private static string Geschwindigkeiten(Fahrweg weg)
      => string.Join(" / ", weg.Abschnitte.Select(v => v < 0 ? "–" : Fahrweg.KmH(v).ToString()));

    private string ErzeugeTooltip()
    {
      var zeilen = new List<string>();
      if (Weg.Abschnitte.Count > 1)
        zeilen.Add("Vmax Signal je Abschnitt (getrennt durch allein stehende Zs 3)");
      float? zeigt = Weg.Start.Signale[0].ZeigtGeschwindigkeit(Weg.Typ, Weg.Abschnitte[0]);
      if (zeigt != null && zeigt != Weg.Abschnitte[0])
        zeilen.Add(zeigt < 0 ? "Das Startsignal zeigt keine Geschwindigkeitsbeschränkung." : $"Das Startsignal zeigt {Fahrweg.KmH(zeigt.Value)} km/h.");
      if (Weg.VmaxGleisOrt != null)
        zeilen.Add($"Langsamstes Gleis: {VmaxGleis} km/h an Element {Weg.VmaxGleisOrt.ParentBuffer.Nummer}");
      if (Weg.Weichen.Count > 0)
      {
        zeilen.Add("Weichen:");
        zeilen.AddRange(Weg.Weichen.Take(30).Select(w => $"  {w.Name}  Lage {w.Lage}"));
        if (Weg.Weichen.Count > 30)
          zeilen.Add($"  ... und {Weg.Weichen.Count - 30} weitere");
      }
      return string.Join("\n", zeilen);
    }

    /// <summary>Zeilen fuer eine Liste von Fahrwegen; je Ziel der schnellste Weg zuerst.</summary>
    public static List<FahrwegZeile> Erzeuge(IEnumerable<Fahrweg> fahrwege, BedingungsDatei? datei)
    {
      var result = new List<FahrwegZeile>();
      var gruppen = new HashSet<string>();
      foreach (var gruppe in fahrwege.GroupBy(f => f.Ziel)
                                     .OrderBy(g => BedingungsVerwaltung.SortierSchluessel(g.First().ZielName), StringComparer.CurrentCultureIgnoreCase))
      {
        var wege = gruppe.ToList();
        string titel = wege[0].ZielName + (wege[0].AnzahlZumZiel > 1 ? $"  ({wege[0].AnzahlZumZiel} Wege)" : "");
        if (!gruppen.Add(titel)) // zwei Zielsignale mit gleichem Namen
          gruppen.Add(titel += $" – Element {wege[0].Ziel.ParentBuffer.Nummer}");
        var bedingung = datei?.Weichen(wege[0].Name);
        var wirksam = BedingungsDatei.Wirksam(wege, bedingung);
        bool erfuellt = bedingung != null && BedingungsDatei.Filtere(wege, bedingung).Count > 0;
        result.AddRange(wege.OrderByDescending(f => f.Rang).ThenByDescending(f => f.VmaxGleis).ThenBy(f => f.Abzweigend).ThenBy(f => f.Nummer)
                            .Select(f => new FahrwegZeile(f, titel, ReferenceEquals(f, wirksam), erfuellt && ReferenceEquals(f, wirksam))));
      }
      return result;
    }
  }

  /// <summary>Signal in einer Auswahlliste.</summary>
  public sealed record SignalZeileAuswahl(string Name, Strecke.ElementInfo? Ort)
  {
    /// <summary>Auswahlliste; gleiche Namen werden durch die Elementnummer unterschieden.</summary>
    public static List<SignalZeileAuswahl> Erzeuge(IEnumerable<Strecke.ElementInfo> signale)
    {
      var liste = signale.ToList();
      var doppelt = liste.GroupBy(er => er.Signale[0].Beschreibung).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();
      return liste.Select(er =>
      {
        string name = er.Signale[0].Beschreibung;
        return new SignalZeileAuswahl(doppelt.Contains(name) ? $"{name} (Element {er.ParentBuffer.Nummer})" : name, er);
      }).ToList();
    }
  }

  //---------------------------------------------------------------------
  public partial class FahrstrassenFinderLeiste : UserControl
  {
    private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(FahrstrassenFinderLeiste));

    /// <summary>Anderer Fahrweg oder anderes Startsignal: Hervorhebung im Gleisplan erneuern.</summary>
    public event Action? AnzeigeGeaendert;
    public event Action<Fahrweg>? Zoomen;
    public event Action<Strecke.ElementInfo>? StartZeigen;
    public event Action? BedingungenOeffnen;
    public event Action? Schliessen;
    /// <summary>Module laden; true = an den angezeigten Routegraph anfuegen.</summary>
    public event Action<bool>? ModuleLaden;

    private FahrwegErgebnis? m_ergebnis;
    private Strecke.ElementInfo? m_zielFilter;
    private bool m_intern;      // Auswahl wird gerade im Code gesetzt
    private string m_meldung = "";

    // zum Wiederfinden nach "Aktualisieren" (Module neu gelesen, andere Objekte)
    private (string Modul, string Name, int Nr, bool Norm)? m_gemerkterStart;

    public FahrstrassenFinderLeiste()
    {
      InitializeComponent();
      Verwaltung.Geaendert += () => ZeigeListe(Auswahl);
      ZeigeStatus();
    }

    public BedingungsVerwaltung Verwaltung { get; } = new();
    public Fahrweg? Auswahl => (m_liste.SelectedItem as FahrwegZeile)?.Weg;
    public Strecke.ElementInfo? Start => m_ergebnis?.Start;
    public int Typ => m_art.SelectedItem is ComboBoxItem i && int.TryParse(i.Tag as string, out int t) ? t : FahrstrTyp.Zug;
    public Strecke? Modul => (m_modul.SelectedItem as ModulZeile)?.Strecke;

    /// <summary>Ziele der angezeigten Fahrwege.</summary>
    public IEnumerable<Strecke.ElementInfo> Ziele
      => m_ergebnis == null ? Enumerable.Empty<Strecke.ElementInfo>() : m_ergebnis.Fahrwege.Select(f => f.Ziel).Distinct();

    //-------------------------------------------------------------------
    /// <summary>Neues oder neu geladenes Streckennetz; das bisherige Startsignal wird nach Moeglichkeit wieder gewaehlt.</summary>
    public void SetzeNetz(Streckennetz netz)
    {
      string zielName = m_zielFilter?.Signale[0].Beschreibung ?? "";
      m_ergebnis = null;
      m_zielFilter = null;
      m_meldung = "";
      Verwaltung.SetzeNetz(netz);
      m_intern = true;
      m_modul.ItemsSource = Verwaltung.Module();
      m_intern = false;

      Strecke.ElementInfo? start = null;
      if (m_gemerkterStart is { } alt && netz.Get(alt.Modul) is { } strecke)
      {
        var signale = Verwaltung.Startsignale(strecke, Typ);
        start = signale.FirstOrDefault(er => er.Signale[0].Beschreibung == alt.Name && er.ParentBuffer.Nummer == alt.Nr && er.IstNorm == alt.Norm)
                ?? signale.FirstOrDefault(er => er.Signale[0].Beschreibung == alt.Name);
      }
      if (start != null)
      {
        SetzeStart(start, zeigen: false);
        if (Ziele.FirstOrDefault(z => z.Signale[0].Beschreibung == zielName) is { } ziel)
          SetzeZielFilter(ziel);
      }
      else
        m_modul.SelectedIndex = m_modul.Items.Count > 0 ? 0 : -1;
      if (m_modul.Items.Count == 0)
        FuelleStartliste();
    }

    /// <summary>Modul in der Auswahlliste einstellen (nach dem Laden).</summary>
    public void WaehleModul(Strecke strecke)
      => m_modul.SelectedItem = m_modul.Items.OfType<ModulZeile>().FirstOrDefault(m => ReferenceEquals(m.Strecke, strecke));

    /// <summary>Sucht alle Fahrwege ab diesem Signal.</summary>
    public void SetzeStart(Strecke.ElementInfo start, bool zeigen)
    {
      var sw = Stopwatch.StartNew();
      m_zielFilter = null;
      m_meldung = "";
      m_ergebnis = Verwaltung.Suche(start, Typ);
      var strecke = start.ParentBuffer.Strecke;
      m_gemerkterStart = (strecke?.Pfad ?? "", start.Signale[0].Beschreibung, start.ParentBuffer.Nummer, start.IstNorm);
      Log.Info($"Fahrstrassen-Finder: {start.Signale[0].Beschreibung} (Typ {Typ}): {m_ergebnis.Fahrwege.Count} Fahrwege, " +
               $"{m_ergebnis.Hinweise.Count} Hinweise, {sw.ElapsedMilliseconds} ms");

      m_intern = true;
      if (!ReferenceEquals(Modul, strecke))
        m_modul.SelectedItem = m_modul.Items.OfType<ModulZeile>().FirstOrDefault(m => ReferenceEquals(m.Strecke, strecke));
      FuelleStartliste();
      m_start.SelectedItem = m_start.Items.OfType<SignalZeileAuswahl>().FirstOrDefault(s => ReferenceEquals(s.Ort, start));
      var ziele = SignalZeileAuswahl.Erzeuge(Ziele.OrderBy(z => BedingungsVerwaltung.SortierSchluessel(z.Signale[0].Beschreibung), StringComparer.CurrentCultureIgnoreCase));
      ziele.Insert(0, new SignalZeileAuswahl($"(alle {ziele.Count} Ziele)", null));
      m_ziel.ItemsSource = ziele;
      m_ziel.SelectedIndex = 0;
      m_intern = false;

      ZeigeListe(null);
      if (zeigen)
        StartZeigen?.Invoke(start);
    }

    /// <summary>Klick im Gleisplan auf ein Signal: Ziel des aktuellen Starts oder neuer Start.</summary>
    public void SignalAngeklickt(Strecke.ElementInfo er)
    {
      if (IstZiel(er) && !ReferenceEquals(er, m_zielFilter))
        SetzeZielFilter(er);
      else if (FahrwegSuche.IstStart(er, Typ))
        SetzeStart(er, zeigen: false);
      FokusAufListe();
    }

    public bool IstZiel(Strecke.ElementInfo er) => m_ergebnis != null && m_ergebnis.Fahrwege.Any(f => ReferenceEquals(f.Ziel, er));

    public void ZeigeMeldung(string text)
    {
      m_meldung = text;
      ZeigeStatus();
    }

    private void SetzeZielFilter(Strecke.ElementInfo? ziel)
    {
      m_zielFilter = ziel;
      m_intern = true;
      m_ziel.SelectedItem = m_ziel.Items.OfType<SignalZeileAuswahl>().FirstOrDefault(z => ReferenceEquals(z.Ort, ziel));
      m_intern = false;
      m_meldung = "";
      ZeigeListe(null);
    }

    private void FuelleStartliste()
    {
      bool vorher = m_intern;
      m_intern = true;
      m_start.ItemsSource = Modul == null ? null : SignalZeileAuswahl.Erzeuge(Verwaltung.Startsignale(Modul, Typ));
      m_intern = vorher;
    }

    private void LeereErgebnis()
    {
      m_ergebnis = null;
      m_zielFilter = null;
      m_meldung = "";
      m_intern = true;
      m_ziel.ItemsSource = null;
      m_intern = false;
      FuelleStartliste();
      ZeigeListe(null);
    }

    // Liste neu aufbauen und den Fahrweg (sonst den ersten) auswaehlen
    private void ZeigeListe(Fahrweg? auswahl)
    {
      var zeilen = new List<FahrwegZeile>();
      if (m_ergebnis != null)
      {
        var strecke = m_ergebnis.Start.ParentBuffer.Strecke;
        zeilen = FahrwegZeile.Erzeuge(m_ergebnis.Fahrwege.Where(f => m_zielFilter == null || ReferenceEquals(f.Ziel, m_zielFilter)),
                                      strecke == null ? null : Verwaltung.Datei(strecke));
      }
      var ansicht = new ListCollectionView(zeilen);
      ansicht.GroupDescriptions.Add(new PropertyGroupDescription(nameof(FahrwegZeile.Gruppe)));
      m_intern = true;
      m_liste.ItemsSource = ansicht;
      m_liste.SelectedItem = zeilen.FirstOrDefault(z => ReferenceEquals(z.Weg, auswahl)) ?? zeilen.FirstOrDefault();
      m_intern = false;
      if (m_liste.SelectedItem != null)
        m_liste.ScrollIntoView(m_liste.SelectedItem);
      ZeigeStatus();
      AnzeigeGeaendert?.Invoke();
    }

    private void ZeigeStatus()
    {
      var texte = new List<string>();
      var strecke = m_ergebnis?.Start.ParentBuffer.Strecke;
      if (m_meldung.Length > 0)
        texte.Add(m_meldung);
      if (m_modul.Items.Count == 0)
        texte.Add("Noch kein Modul geladen: oben „Laden ...“ wählen oder einen Routegraph erstellen.");
      else if (m_ergebnis == null)
        texte.Add("Startsignal wählen oder im Gleisplan anklicken.");
      else if (m_ergebnis.Fahrwege.Count == 0)
        texte.Add("Keine Fahrwege gefunden.");
      else
        texte.Add($"{m_ergebnis.Fahrwege.Count} Wege zu {Ziele.Count()} Zielen" + (m_ergebnis.Unvollstaendig ? " (abgebrochen, unvollständig)" : "") +
                  ". Fett: diesen Weg richtet fahrstr_gen ein. Doppelklick zoomt auf den Weg.");
      if (strecke != null)
      {
        if (Verwaltung.AblageVon(strecke) == ModulAblage.Ausserhalb)
          texte.Add("Das Modul liegt außerhalb der Zusi-Datenverzeichnisse. fahrstr_gen kann die Weichen einer Bedingung dann nicht zuordnen.");
        if (Verwaltung.FehlerVon(strecke) is { Length: > 0 } fehler)
          texte.Add(fehler);
      }
      m_status.Text = string.Join("\n", texte);
      m_hinweise.Visibility = m_ergebnis?.Hinweise.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
      m_hinweise.Header = $"Hinweise zum Modul ({m_ergebnis?.Hinweise.Count ?? 0})";
      m_hinweisText.Text = m_ergebnis == null ? "" : string.Join("\n", m_ergebnis.Hinweise);

      m_uebernehmen.IsEnabled = Auswahl != null;
      m_bedingungen.IsEnabled = Modul != null;
      int offen = Verwaltung.Ungespeicherte.Count();
      m_speichern.IsEnabled = offen > 0;
      m_speichern.Content = offen > 1 ? $"Speichern ({offen} Dateien)" : "Speichern";
    }

    private void FokusAufListe()
    {
      Dispatcher.BeginInvoke(DispatcherPriority.Input, new Action(() =>
      {
        if (m_liste.SelectedItem == null)
          return;
        m_liste.Focus();
        m_liste.CurrentCell = new DataGridCellInfo(m_liste.SelectedItem, m_liste.Columns[0]); // Pfeiltasten beginnen hier
      }));
    }

    //-------------------------------------------------------------------
    private void Art_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (m_intern || !IsInitialized || Verwaltung.Netz == null)
        return;
      var start = Start;
      LeereErgebnis();
      if (start != null && FahrwegSuche.IstStart(start, Typ))
        SetzeStart(start, zeigen: false);
    }

    private void Modul_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (!m_intern)
        LeereErgebnis();
    }

    private void Start_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (!m_intern && (m_start.SelectedItem as SignalZeileAuswahl)?.Ort is { } start)
        SetzeStart(start, zeigen: true);
    }

    private void Ziel_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (m_intern)
        return;
      m_zielFilter = (m_ziel.SelectedItem as SignalZeileAuswahl)?.Ort;
      m_meldung = "";
      ZeigeListe(null);
    }

    private void Liste_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (m_intern)
        return;
      m_meldung = "";
      ZeigeStatus();
      AnzeigeGeaendert?.Invoke();
    }

    private void Liste_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
      if (Auswahl != null)
        Zoomen?.Invoke(Auswahl);
    }

    private void Liste_PreviewKeyDown(object sender, KeyEventArgs e)
    {
      if (e.Key == Key.Enter)
      {
        Uebernimm();
        e.Handled = true;
      }
    }

    private void Uebernehmen_Click(object sender, RoutedEventArgs e) => Uebernimm();

    private void Uebernimm()
    {
      if (Auswahl == null)
        return;
      string text = Verwaltung.Uebernimm(Auswahl); // baut ueber Geaendert die Liste neu auf
      Log.Info($"Fahrstrassen-Finder: {Auswahl?.Name}: {text}");
      ZeigeMeldung(text);
      FokusAufListe();
    }

    private void Bedingungen_Click(object sender, RoutedEventArgs e) => BedingungenOeffnen?.Invoke();

    private void Speichern_Click(object sender, RoutedEventArgs e)
    {
      if (BedingungenFenster.SpeichereAlle(Window.GetWindow(this), Verwaltung) is { Length: > 0 } text)
        ZeigeMeldung(text);
    }

    private void Laden_Click(object sender, RoutedEventArgs e) => ModuleLaden?.Invoke(false);

    private void Anfuegen_Click(object sender, RoutedEventArgs e) => ModuleLaden?.Invoke(true);

    private void Schliessen_Click(object sender, RoutedEventArgs e) => Schliessen?.Invoke();
  }
}
