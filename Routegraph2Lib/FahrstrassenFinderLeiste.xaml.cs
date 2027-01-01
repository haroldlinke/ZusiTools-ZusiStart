// FahrstrassenFinderLeiste.xaml.cs - Version: 8.8.7-osm.238 (2027-01-01) - Haken "Weichennummern anzeigen"
// FahrstrassenFinderLeiste.xaml.cs - Version: 8.8.7-osm.211 (2026-12-27) - Spalte Hinweis folgt der Breite sofort
// FahrstrassenFinderLeiste.xaml.cs - Version: 8.8.7-osm.210 (2026-12-27) - Spalte Hinweis passt sich der Breite an
// FahrstrassenFinderLeiste.xaml.cs - Version: 8.8.7-osm.207 (2026-12-27) - Fahrstrassen ueber Kennlichtsignale, Hinweis auf fehlende Geschwindigkeit
// FahrstrassenFinderLeiste.xaml.cs - Version: 8.8.7-osm.206 (2026-12-27) - Hinweisfenster: Signalgeschwindigkeit im Fahrweg vor der Anzeige des Startsignals
// FahrstrassenFinderLeiste.xaml.cs - Version: 8.8.7-osm.205 (2026-12-27) - Hinweisfenster trennt Signal- und Streckengeschwindigkeit
// FahrstrassenFinderLeiste.xaml.cs - Version: 8.8.7-osm.203 (2026-12-27) - abzweigend befahrene Weichen am Gleisverlauf erkennen
// FahrstrassenFinderLeiste.xaml.cs - Version: 8.8.7-osm.201 (2026-12-27) - Geschwindigkeit je Weiche im Hinweisfenster
// FahrstrassenFinderLeiste.xaml.cs - Version: 8.8.7-osm.197 (2026-12-27) - Kontextmenue der Fahrwege, eigenes Fenster
// FahrstrassenFinderLeiste.xaml.cs - Version: 8.8.7-osm.196 (2026-12-26) - Ausschluesse: Spalte "Sperrt", Rangfolge, Liste der gesperrten Verbindungen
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
    //public FahrwegZeile(Fahrweg weg, string gruppe, bool gewaehlt, bool perBedingung) // 8.8.7-osm.196
    public FahrwegZeile(Fahrweg weg, string gruppe, bool gewaehlt, bool perBedingung, AusschlussZahl? ausschluesse, bool wenigsteAusschluesse) // 8.8.7-osm.196
    {
      Ausschluesse = (wenigsteAusschluesse ? "★ " : "") + (ausschluesse?.ToString() ?? "…"); // 8.8.7-osm.196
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
      if (weg.GeschwindigkeitFehlt) // 8.8.7-osm.207
        hinweise.Add("Geschwindigkeit fehlt"); // 8.8.7-osm.207
      Hinweis = string.Join(", ", hinweise);
      //Tooltip = ErzeugeTooltip(); // 8.8.7-osm.196
      Tooltip = (Hinweis.Length > 0 ? Hinweis + "\n" : "") + ErzeugeTooltip() + (ausschluesse == null ? "" : "\n" + ausschluesse.Value.Erklaerung) + (wenigsteAusschluesse ? "\n★ wenigste Ausschlüsse zu diesem Ziel" : ""); // 8.8.7-osm.196
    }

    public Fahrweg Weg { get; }
    /// <summary>Diesen Weg richtet fahrstr_gen mit den aktuellen Bedingungen ein.</summary>
    public bool Gewaehlt { get; }
    public string Gruppe { get; }
    public string VmaxSignal { get; }
    public string VmaxGleis { get; }
    public string Laenge { get; }
    public string Abzweigend { get; }
    /// <summary>Gesperrte Verbindungen (★ = am wenigsten), "…" solange noch gerechnet wird.</summary>
    public string Ausschluesse { get; } // 8.8.7-osm.196
    public string Hinweis { get; }
    public string Tooltip { get; }
    public string Zusammenfassung => $"{VmaxSignal} km/h, {Laenge}" + (Hinweis.Length > 0 ? ", " + Hinweis : "");

    private static string Geschwindigkeiten(Fahrweg weg)
      => string.Join(" / ", weg.Abschnitte.Select(v => v < 0 ? "–" : Fahrweg.KmH(v).ToString()));

    private string ErzeugeTooltip()
    {
      var zeilen = new List<string>();
      if (Weg.Teile.Count > 0) // 8.8.7-osm.207
        zeilen.Add("Fahrstraße über Kennlichtsignal " + string.Join(", ", Weg.Zwischensignale.Select(er => er.Signale[0].Beschreibung))); // 8.8.7-osm.207
      if (Weg.Abschnitte.Count > 1)
        zeilen.Add("Vmax Signal je Abschnitt (getrennt durch allein stehende Zs 3)");
      if (Weg.VmaxSignal >= 0) // 8.8.7-osm.206: vor der Anzeige des Startsignals, die davon abweichen kann
        zeilen.Add($"Signalgeschwindigkeit im Fahrweg: {VmaxSignal} km/h"); // 8.8.7-osm.206
      float? zeigt = Weg.Start.Signale[0].ZeigtGeschwindigkeit(Weg.Typ, Weg.Abschnitte[0]);
      if (zeigt != null && zeigt != Weg.Abschnitte[0])
        zeilen.Add(zeigt < 0 ? "Das Startsignal zeigt keine Geschwindigkeitsbeschränkung." : $"Das Startsignal zeigt {Fahrweg.KmH(zeigt.Value)} km/h.");
      //if (Weg.VmaxGleisOrt != null) // 8.8.7-osm.205
      //  zeilen.Add($"Langsamstes Gleis: {VmaxGleis} km/h an Element {Weg.VmaxGleisOrt.ParentBuffer.Nummer}"); // 8.8.7-osm.205
      // 8.8.7-osm.205: zwei verschiedene Angaben im Modul; in Weichen fehlt die Streckengeschwindigkeit meist
      //if (Weg.VmaxSignal >= 0) // 8.8.7-osm.206
      //  zeilen.Add($"Für die Fahrstraße gilt die Signalgeschwindigkeit: {VmaxSignal} km/h"); // 8.8.7-osm.206
      if (Weg.VmaxGleisOrt != null)
      {
        int ohne = Weg.Pfad.Count(er => er.vMax <= 0);
        zeilen.Add($"Niedrigste eingetragene Streckengeschwindigkeit: {VmaxGleis} km/h an Element {Weg.VmaxGleisOrt.ParentBuffer.Nummer}"
                   + (ohne > 0 ? $" ({ohne} von {Weg.Pfad.Count} Elementen ohne Angabe)" : ""));
      }
      if (Weg.Weichen.Count > 0)
      {
        //zeilen.Add("Weichen:"); // 8.8.7-osm.201
        //zeilen.AddRange(Weg.Weichen.Take(30).Select(w => $"  {w.Name}  Lage {w.Lage}")); // 8.8.7-osm.201
        zeilen.Add("Weichen mit Signalgeschwindigkeit des befahrenen Strangs:"); // 8.8.7-osm.201
        zeilen.AddRange(Weg.Weichen.Take(30).Select(w => "  " + WeichenText(Weg, w))); // 8.8.7-osm.201
        if (Weg.Weichen.Count > 30)
          zeilen.Add($"  ... und {Weg.Weichen.Count - 30} weitere");
      }
      // 8.8.7-osm.201: Ereignisse abseits der Weichen und wirkungslose sind haeufig Fehler im Modul
      zeilen.AddRange(Weg.GeschwindigkeitsEreignisse.Where(e => e.Weiche == null).Take(5)
        .Select(e => $"Signalgeschwindigkeit {Fahrweg.KmH(e.V)} km/h an Element {e.Ort.ParentBuffer.Nummer} liegt nicht bei einer Weiche"));
      return string.Join("\n", zeilen);
    }

    // 8.8.7-osm.201
    /// <summary>Weiche mit Lage und Signalgeschwindigkeit, die langsamste gekennzeichnet.</summary>
    public static string WeichenText(Fahrweg weg, FahrwegWeiche weiche)
    {
      string text = $"{weiche.Name}, Lage {weiche.Lage}";
      if (weiche.Zusaetzlich)
        return text + " (nicht befahren)";
      if (weg.VmaxWeiche(weiche) is not { } ereignis)
        return text + (weiche.Abzweigend ? ": keine Geschwindigkeit angegeben" : ""); // im geraden Strang ueblich // 8.8.7-osm.203
      text += $": {Fahrweg.KmH(ereignis.V)} km/h (Element {ereignis.Ort.ParentBuffer.Nummer}"
              + (ereignis.Weiche!.Name == weiche.Name ? ")" : $", bei {ereignis.Weiche.Name})");
      if (!ereignis.Zaehlt)
        text += " (nach Ende Weichenbereich, zählt nicht)";
      var alle = weg.GeschwindigkeitsEreignisse.Where(e => e.Weiche != null).Select(e => e.V).ToList();
      return text + (ereignis.V == alle.Min() && ereignis.V < alle.Max() ? "  ◄ langsamste" : "");
    }

    /// <summary>Zeilen fuer eine Liste von Fahrwegen; je Ziel der schnellste Weg oder der mit den wenigsten Ausschluessen zuerst.</summary>
    //public static List<FahrwegZeile> Erzeuge(IEnumerable<Fahrweg> fahrwege, BedingungsDatei? datei) // 8.8.7-osm.196
    public static List<FahrwegZeile> Erzeuge(IEnumerable<Fahrweg> fahrwege, BedingungsDatei? datei, // 8.8.7-osm.196
                                             Func<Fahrweg, AusschlussZahl?>? ausschluesse = null, bool nachAusschluessen = false) // 8.8.7-osm.196
    {
      var result = new List<FahrwegZeile>();
      var gruppen = new HashSet<string>();
      //foreach (var gruppe in fahrwege.GroupBy(f => f.Ziel) // 8.8.7-osm.207
      //                               .OrderBy(g => BedingungsVerwaltung.SortierSchluessel(g.First().ZielName), StringComparer.CurrentCultureIgnoreCase)) // 8.8.7-osm.207
      foreach (var gruppe in fahrwege.GroupBy(f => f, VerbindungsVergleich.Standard) // 8.8.7-osm.207
                                     .OrderBy(g => BedingungsVerwaltung.SortierSchluessel(g.Key.ZielName), StringComparer.CurrentCultureIgnoreCase).ThenBy(g => g.Key.Teile.Count)) // 8.8.7-osm.207
      {
        var wege = gruppe.ToList();
        string titel = wege[0].ZielName + (wege[0].Teile.Count == 0 ? "" : " über " + string.Join(", ", wege[0].Zwischensignale.Select(er => er.Signale[0].Beschreibung))) + // 8.8.7-osm.207
                       (wege[0].AnzahlZumZiel > 1 ? $"  ({wege[0].AnzahlZumZiel} Wege)" : "");
        if (!gruppen.Add(titel)) // zwei Zielsignale mit gleichem Namen
          gruppen.Add(titel += $" – Element {wege[0].Ziel.ParentBuffer.Nummer}");
        //var bedingung = datei?.Weichen(wege[0].Name); // 8.8.7-osm.207
        //var wirksam = BedingungsDatei.Wirksam(wege, bedingung); // 8.8.7-osm.207
        //bool erfuellt = bedingung != null && BedingungsDatei.Filtere(wege, bedingung).Count > 0; // 8.8.7-osm.207
        // 8.8.7-osm.207: fahrstr_gen waehlt je Abschnitt
        bool erfuellt = false;
        var eingerichtet = new HashSet<Fahrweg>();
        for (int i = 0; i < wege[0].Einzelwege.Count; i++)
        {
          var abschnitte = wege.Select(f => f.Einzelwege[i]).Distinct().OrderBy(t => t.Nummer).ToList();
          var bedingung = datei?.Weichen(abschnitte[0].Name);
          eingerichtet.Add(BedingungsDatei.Wirksam(abschnitte, bedingung)!);
          erfuellt |= bedingung != null && BedingungsDatei.Filtere(abschnitte, bedingung).Count > 0;
        }
        var wirksam = wege.FirstOrDefault(f => f.Einzelwege.All(eingerichtet.Contains));
        //result.AddRange(wege.OrderByDescending(f => f.Rang).ThenByDescending(f => f.VmaxGleis).ThenBy(f => f.Abzweigend).ThenBy(f => f.Nummer) // 8.8.7-osm.196
        //                    .Select(f => new FahrwegZeile(f, titel, ReferenceEquals(f, wirksam), erfuellt && ReferenceEquals(f, wirksam)))); // 8.8.7-osm.196
        // 8.8.7-osm.196: bei Gleichstand zaehlt der jeweils andere Wert, dann die Laenge
        var zahlen = wege.ToDictionary(f => f, f => ausschluesse?.Invoke(f));
        var wenigste = zahlen.Values.Min();
        bool unterschiede = zahlen.Values.Any(z => z != null && !z.Equals(wenigste));
        var sortiert = nachAusschluessen
          ? wege.OrderBy(f => zahlen[f] ?? default).ThenByDescending(f => f.Rang).ThenByDescending(f => f.VmaxGleis)
          : wege.OrderByDescending(f => f.Rang).ThenByDescending(f => f.VmaxGleis).ThenBy(f => zahlen[f] ?? default);
        result.AddRange(sortiert.ThenBy(f => f.Laenge).ThenBy(f => f.Nummer)
                                .Select(f => new FahrwegZeile(f, titel, ReferenceEquals(f, wirksam), erfuellt && ReferenceEquals(f, wirksam),
                                                              zahlen[f], unterschiede && zahlen[f].Equals(wenigste))));
      }
      return result;
    }
  }

  // 8.8.7-osm.196
  /// <summary>Zahl der Verbindungen, die ein Fahrweg sperrt; kleiner = besser.</summary>
  /// <param name="Gesperrt">Kein Weg der Verbindung ist mehr frei.</param>
  /// <param name="NurUmweg">Der eingerichtete Weg ist gesperrt, ein anderer waere frei.</param>
  public readonly record struct AusschlussZahl(int Gesperrt, int NurUmweg) : IComparable<AusschlussZahl>, IComparable
  {
    public int CompareTo(AusschlussZahl other) => (Gesperrt, NurUmweg).CompareTo((other.Gesperrt, other.NurUmweg));
    public int CompareTo(object? obj) => obj is AusschlussZahl z ? CompareTo(z) : 1;
    public override string ToString() => NurUmweg == 0 ? Gesperrt.ToString() : $"{Gesperrt} (+{NurUmweg})";
    public string Erklaerung => $"Sperrt {Gesperrt} andere Verbindungen ganz" +
      (NurUmweg == 0 ? "." : $", bei {NurUmweg} weiteren den eingerichteten Weg (ein anderer Weg wäre frei).");
  }

  // 8.8.7-osm.196
  /// <summary>Zeile der Liste gesperrter Verbindungen.</summary>
  public sealed class AusschlussZeile // kein record: die ListBox wuerde gleiche Zeilen der naechsten Liste ausgewaehlt lassen
  {
    public AusschlussZeile(string text, string tooltip, Fahrweg weg)
    {
      Text = text;
      Tooltip = tooltip;
      Weg = weg;
    }

    public string Text { get; }
    public string Tooltip { get; }
    public Fahrweg Weg { get; }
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
    /// <summary>In eigenes Fenster auslagern oder zurueckholen.</summary>
    public event Action? FensterUmschalten; // 8.8.7-osm.197
    /// <summary>Haken "Weichennummern anzeigen" geaendert.</summary>
    public event Action? WeichennummernGeaendert; // 8.8.7-osm.238

    private FahrwegErgebnis? m_ergebnis;
    private Strecke.ElementInfo? m_zielFilter;
    private bool m_intern;      // Auswahl wird gerade im Code gesetzt
    private string m_meldung = "";
    private AusschlussRechner? m_rechner;                 // 8.8.7-osm.196
    private AusschlussErgebnis? m_ausschluesse;           // 8.8.7-osm.196: zu m_ergebnis, null = wird noch berechnet
    private CancellationTokenSource? m_ausschlussAbbruch; // 8.8.7-osm.196

    // zum Wiederfinden nach "Aktualisieren" (Module neu gelesen, andere Objekte)
    private (string Modul, string Name, int Nr, bool Norm)? m_gemerkterStart;

    public FahrstrassenFinderLeiste()
    {
      InitializeComponent();
      Verwaltung.Geaendert += () => ZeigeListe(Auswahl);
      ZeigeStatus();
      ZeigeAusgelagert(false); // 8.8.7-osm.197
    }

    // 8.8.7-osm.210: WPF verteilt die Breite nicht immer neu (z.B. beim Auslagern in ein Fenster); der Wechsel der Spaltenbreite erzwingt es
    //private void Liste_SizeChanged(object sender, SizeChangedEventArgs e) // 8.8.7-osm.211
    // 8.8.7-osm.211: ScrollChanged, weil die Liste bei SizeChanged noch mit ihrer alten inneren Breite rechnet
    private void Liste_ScrollChanged(object sender, ScrollChangedEventArgs e)
    {
      //if (!e.WidthChanged) // 8.8.7-osm.211
      if (e.ViewportWidthChange == 0) // 8.8.7-osm.211
        return;
      m_hinweisSpalte.Width = new DataGridLength(m_hinweisSpalte.MinWidth);
      m_hinweisSpalte.Width = new DataGridLength(1, DataGridLengthUnitType.Star);
    }

    public BedingungsVerwaltung Verwaltung { get; } = new();
    public Fahrweg? Auswahl => (m_liste.SelectedItem as FahrwegZeile)?.Weg;
    /// <summary>In der Liste der gesperrten Verbindungen ausgewaehlte Fahrwege.</summary>
    public IEnumerable<Fahrweg> GezeigteAusschluesse => m_ausschlussListe.SelectedItems.OfType<AusschlussZeile>().Select(z => z.Weg); // 8.8.7-osm.196
    public Strecke.ElementInfo? Start => m_ergebnis?.Start;
    public int Typ => m_art.SelectedItem is ComboBoxItem i && int.TryParse(i.Tag as string, out int t) ? t : FahrstrTyp.Zug;
    public Strecke? Modul => (m_modul.SelectedItem as ModulZeile)?.Strecke;

    /// <summary>Ziele der angezeigten Fahrwege.</summary>
    public IEnumerable<Strecke.ElementInfo> Ziele
      => m_ergebnis == null ? Enumerable.Empty<Strecke.ElementInfo>() : m_ergebnis.Fahrwege.Select(f => f.Ziel).Distinct();

    // 8.8.7-osm.238
    public bool WeichennummernZeigen
    {
      get => m_weichennummern.IsChecked == true;
      set => m_weichennummern.IsChecked = value;
    }

    /// <summary>Gewaehltes Modul und die Module, in denen die angezeigten Fahrwege beginnen und enden.</summary>
    public IEnumerable<Strecke> BeteiligteModule
      => Ziele.Append(Start).Select(er => er?.ParentBuffer.Strecke).Append(Modul).OfType<Strecke>().Distinct();

    //-------------------------------------------------------------------
    /// <summary>Neues oder neu geladenes Streckennetz; das bisherige Startsignal wird nach Moeglichkeit wieder gewaehlt.</summary>
    public void SetzeNetz(Streckennetz netz)
    {
      string zielName = m_zielFilter?.Signale[0].Beschreibung ?? "";
      m_ergebnis = null;
      m_zielFilter = null;
      m_meldung = "";
      Verwaltung.SetzeNetz(netz);
      BrichAusschluesseAb(); // 8.8.7-osm.196
      m_rechner = new AusschlussRechner(netz); // 8.8.7-osm.196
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
      //m_ergebnis = Verwaltung.Suche(start, Typ); // 8.8.7-osm.207
      m_ergebnis = Verwaltung.SucheMitKennlicht(start, Typ); // 8.8.7-osm.207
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

      BerechneAusschluesse(); // 8.8.7-osm.196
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
      BrichAusschluesseAb(); // 8.8.7-osm.196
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
                                      //strecke == null ? null : Verwaltung.Datei(strecke)); // 8.8.7-osm.196
                                      strecke == null ? null : Verwaltung.Datei(strecke), ZahlVon, m_rang.SelectedIndex == 1); // 8.8.7-osm.196
      }
      var ansicht = new ListCollectionView(zeilen);
      ansicht.GroupDescriptions.Add(new PropertyGroupDescription(nameof(FahrwegZeile.Gruppe)));
      m_intern = true;
      m_liste.ItemsSource = ansicht;
      m_liste.SelectedItem = zeilen.FirstOrDefault(z => ReferenceEquals(z.Weg, auswahl)) ?? zeilen.FirstOrDefault();
      m_intern = false;
      if (m_liste.SelectedItem != null)
        m_liste.ScrollIntoView(m_liste.SelectedItem);
      ZeigeAusschlussListe(); // 8.8.7-osm.196
      ZeigeStatus();
      AnzeigeGeaendert?.Invoke();
    }

    //-------------------------------------------------------------------
    // 8.8.7-osm.196: Ausschluesse
    private void BrichAusschluesseAb()
    {
      m_ausschlussAbbruch?.Cancel();
      m_ausschlussAbbruch = null;
      m_ausschluesse = null;
    }

    // im Hintergrund, weil dafuer die Fahrwege aller Startsignale der Umgebung gesucht werden
    private async void BerechneAusschluesse()
    {
      BrichAusschluesseAb();
      if (m_rechner is not { } rechner || m_ergebnis is not { } ergebnis || ergebnis.Fahrwege.Count == 0)
        return;
      var quelle = m_ausschlussAbbruch = new CancellationTokenSource();
      int typen = FahrstrTyp.Zug | (m_mitRangier.IsChecked == true ? FahrstrTyp.Rangier : 0);
      var sw = Stopwatch.StartNew();
      try
      {
        var ausschluesse = await Task.Run(() => rechner.Berechne(ergebnis, typen, quelle.Token));
        if (quelle.IsCancellationRequested)
          return; // inzwischen anderes Startsignal
        m_ausschluesse = ausschluesse;
        Log.Info($"Fahrstrassen-Finder: Ausschluesse gegen {ausschluesse.AnzahlVerbindungen} Verbindungen, {sw.ElapsedMilliseconds} ms");
        bool fokus = m_liste.IsKeyboardFocusWithin;
        ZeigeListe(m_liste.SelectedIndex > 0 ? Auswahl : null); // wer noch nichts gewaehlt hat, bekommt den besten Weg
        if (fokus)
          FokusAufListe();
      }
      catch (OperationCanceledException)
      {
      }
      catch (Exception ex)
      {
        Log.Error("Fahrstrassen-Finder: Ausschluesse nicht berechnet", ex);
        if (!quelle.IsCancellationRequested)
          ZeigeMeldung("Die Ausschlüsse konnten nicht berechnet werden, Einzelheiten stehen in der Logdatei.");
      }
    }

    private IReadOnlyList<Ausschluss> AusschluesseVon(Fahrweg? weg)
      => weg != null && m_ausschluesse?.JeFahrweg.TryGetValue(weg, out var liste) == true ? liste : Array.Empty<Ausschluss>();

    private AusschlussZahl? ZahlVon(Fahrweg weg)
    {
      if (m_ausschluesse == null)
        return null;
      var liste = AusschluesseVon(weg);
      return new AusschlussZahl(liste.Count(a => a.Gesperrt), liste.Count(a => !a.Gesperrt && a.KonfliktMit(EingerichteterWeg(a.Verbindung)) != null));
    }

    // Weg, den fahrstr_gen mit den aktuellen Bedingungen fuer diese Verbindung nimmt
    private Fahrweg EingerichteterWeg(Verbindung verbindung)
    {
      if (verbindung.Wege.Count == 1)
        return verbindung.Wege[0];
      var bedingung = verbindung.Start.ParentBuffer.Strecke is { } strecke ? Verwaltung.Datei(strecke)?.Weichen(verbindung.Name) : null;
      return BedingungsDatei.Wirksam(verbindung.Wege, bedingung) ?? verbindung.Wege[0];
    }

    // gesperrte Verbindungen des gewaehlten Fahrwegs
    private void ZeigeAusschlussListe()
    {
      var zeilen = new List<AusschlussZeile>();
      foreach (var a in AusschluesseVon(Auswahl).OrderByDescending(a => a.Gesperrt)
                 .ThenBy(a => BedingungsVerwaltung.SortierSchluessel(a.Verbindung.Name), StringComparer.CurrentCultureIgnoreCase))
      {
        var weg = EingerichteterWeg(a.Verbindung);
        if (a.KonfliktMit(weg) is not { } konflikt)
          continue; // betrifft nur einen Weg, der gar nicht eingerichtet wird
        string text = a.Verbindung.Name + (a.Verbindung.Typ == FahrstrTyp.Rangier ? " (Rangier)" : "") + (a.Gesperrt ? "" : " – anderer Weg frei");
        zeilen.Add(new AusschlussZeile(text, "Grund: " + konflikt.Text + (konflikt.Register ? "" : "\nOhne gemeinsames Register: Zusi verhindert das nicht."), weg));
      }
      m_intern = true;
      m_ausschlussListe.ItemsSource = zeilen;
      m_intern = false;
      m_ausschlussBereich.Header = m_ausschluesse == null ? "Gesperrte Verbindungen" : $"Gesperrte Verbindungen ({zeilen.Count})";
      m_ausschlussBereich.Visibility = m_ergebnis?.Fahrwege.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    // Stellen, an denen sich Fahrwege ohne gemeinsames Register in die Quere kommen
    private List<string> FehlendeRegister()
    {
      const int Hoechstens = 10;
      if (m_ausschluesse == null)
        return new List<string>();
      var stellen = m_ausschluesse.JeFahrweg.Values.SelectMany(l => l)
        .SelectMany(a => a.Verbindung.Wege.Select(a.KonfliktMit)).OfType<Konflikt>().Where(k => !k.Register).Select(k => k.Text).Distinct().ToList();
      var result = stellen.Take(Hoechstens).Select(s => $"Gemeinsames Register fehlt, Zusi schließt die Fahrstraßen nicht gegenseitig aus: {s}.").ToList();
      if (stellen.Count > Hoechstens)
        result.Add($"... und {stellen.Count - Hoechstens} weitere Stellen ohne gemeinsames Register.");
      return result;
    }

    private void Rang_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (!IsInitialized)
        return;
      ZeigeListe(null);
      FokusAufListe();
    }

    private void MitRangier_Click(object sender, RoutedEventArgs e)
    {
      var auswahl = Auswahl;
      BerechneAusschluesse();
      ZeigeListe(auswahl);
    }

    private void Weichennummern_Click(object sender, RoutedEventArgs e) => WeichennummernGeaendert?.Invoke(); // 8.8.7-osm.238

    private void AusschlussListe_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (!m_intern)
        AnzeigeGeaendert?.Invoke();
    }

    private void AusschlussListe_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
      if (m_ausschlussListe.SelectedItem is AusschlussZeile zeile)
        Zoomen?.Invoke(zeile.Weg);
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
                  (m_ausschluesse?.Unvollstaendig == true ? ", Ausschlüsse unvollständig" : "") + // 8.8.7-osm.196
                  ". Fett: diesen Weg richtet fahrstr_gen ein. Doppelklick zoomt auf den Weg.");
      if (Auswahl?.Teile.Count > 0) // 8.8.7-osm.207
        texte.Add($"Kennlicht-Fahrstraße aus {Auswahl.Teile.Count} Abschnitten: Übernehmen legt jeden Abschnitt fest. Das gilt dann für alle Fahrstraßen über diese Abschnitte."); // 8.8.7-osm.207
      if (strecke != null)
      {
        if (Verwaltung.AblageVon(strecke) == ModulAblage.Ausserhalb)
          texte.Add("Das Modul liegt außerhalb der Zusi-Datenverzeichnisse. fahrstr_gen kann die Weichen einer Bedingung dann nicht zuordnen.");
        if (Verwaltung.FehlerVon(strecke) is { Length: > 0 } fehler)
          texte.Add(fehler);
      }
      m_status.Text = string.Join("\n", texte);
      //m_hinweise.Visibility = m_ergebnis?.Hinweise.Count > 0 ? Visibility.Visible : Visibility.Collapsed; // 8.8.7-osm.196
      //m_hinweise.Header = $"Hinweise zum Modul ({m_ergebnis?.Hinweise.Count ?? 0})"; // 8.8.7-osm.196
      //m_hinweisText.Text = m_ergebnis == null ? "" : string.Join("\n", m_ergebnis.Hinweise); // 8.8.7-osm.196
      var hinweise = m_ergebnis == null ? new List<string>() : m_ergebnis.Hinweise.Concat(FehlendeRegister()).ToList(); // 8.8.7-osm.196
      m_hinweise.Visibility = hinweise.Count > 0 ? Visibility.Visible : Visibility.Collapsed; // 8.8.7-osm.196
      m_hinweise.Header = $"Hinweise zum Modul ({hinweise.Count})"; // 8.8.7-osm.196
      m_hinweisText.Text = string.Join("\n", hinweise); // 8.8.7-osm.196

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
        if (m_ausgelagert && Window.GetWindow(this) is { IsActive: false } fenster) // 8.8.7-osm.197: Klick im Gleisplan, Finder in eigenem Fenster
          fenster.Activate(); // 8.8.7-osm.197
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
      ZeigeAusschlussListe(); // 8.8.7-osm.196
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

    //-------------------------------------------------------------------
    // 8.8.7-osm.197: Kontextmenue der Fahrwege, eigenes Fenster
    // Rechtsklick waehlt die Zeile; auf Ueberschriften und leerer Flaeche gibt es kein Menue
    private void Liste_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
    {
      if (ZeileVon(e.OriginalSource) is { } zeile)
      {
        m_liste.SelectedItem = zeile.Item;
        FokusAufListe();
      }
    }

    private void Liste_ContextMenuOpening(object sender, ContextMenuEventArgs e)
    {
      bool perTaste = e.CursorLeft < 0 && e.CursorTop < 0;
      if (Auswahl == null || (!perTaste && ZeileVon(e.OriginalSource) == null))
      {
        e.Handled = true;
        return;
      }
      m_menueEntfernen.IsEnabled = Verwaltung.HatBedingung(Auswahl);
    }

    private static DataGridRow? ZeileVon(object quelle)
    {
      var element = quelle as DependencyObject;
      while (element != null && element is not DataGridRow)
        element = element is System.Windows.Media.Visual ? System.Windows.Media.VisualTreeHelper.GetParent(element) : LogicalTreeHelper.GetParent(element);
      return element as DataGridRow;
    }

    private void BedingungEntfernen_Click(object sender, RoutedEventArgs e)
    {
      if (Auswahl is not { } weg)
        return;
      string text = Verwaltung.Entferne(weg); // baut ueber Geaendert die Liste neu auf
      Log.Info($"Fahrstrassen-Finder: {weg.Name}: {text}");
      ZeigeMeldung(text);
      FokusAufListe();
    }

    private void ZoomeAufWeg_Click(object sender, RoutedEventArgs e)
    {
      if (Auswahl != null)
        Zoomen?.Invoke(Auswahl);
    }

    private bool m_ausgelagert;

    /// <summary>Beschriftung der Fenstertaste anpassen.</summary>
    public void ZeigeAusgelagert(bool imFenster)
    {
      m_ausgelagert = imFenster;
      m_fensterTaste.Content = imFenster ? "Zurück in den Routegraph" : "Eigenes Fenster";
      m_fensterTaste.ToolTip = imFenster ? "Finder wieder rechts im Routegraph anzeigen (auch mit dem X des Fensters)"
                                         : "Finder als eigenes Fenster anzeigen, z. B. auf einem zweiten Bildschirm. Der Gleisplan bekommt dann die volle Breite.";
    }

    private void FensterTaste_Click(object sender, RoutedEventArgs e) => FensterUmschalten?.Invoke();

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
