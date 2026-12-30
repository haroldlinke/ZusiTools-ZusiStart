// BildfahrplanControl.xaml.cs - Version: 8.8.7-osm.224 (2026-12-29) - Halt ohne Abfahrtszeit erzeugt keinen Punkt ausserhalb des Plans mehr (Issue 90)
// BildfahrplanControl.xaml.cs - Version: 8.8.6-osm.168 (2026-12-18) - Compiler-Warnungen: unbenutzte Variablen/Felder, abgeschalteter Code
// BildfahrplanControl.xaml.cs - Version: 8.8.6-osm.167 (2026-12-17) - alle Buchfahrplan-Teile einer Datei (ZusiKlassenLib 8.1.1)
// BildfahrplanControl.xaml.cs - Version: 8.8.6-osm.166 (2026-12-17) - Strecke aus dem Buchfahrplan: unplausible km-Wechsel nicht mitzaehlen
// BildfahrplanControl.xaml.cs - Version: 8.8.6-osm.161 (2026-12-17) - Wendezuege: Strecke aus dem Buchfahrplan nur bis zum Wendebahnhof
// BildfahrplanControl.xaml.cs - Version: 8.8.6-osm.160 (2026-12-16) - Stations- und Zeitleiste beim Scrollen fixiert (BildfahrplanControl.Leisten.cs)
// BildfahrplanControl.xaml.cs - Version: 8.8.6-osm.154 (2026-12-16) - Gleisbild-Band zeichnen (Platz ueber Gleisschemalinie und km)
// BildfahrplanControl.xaml.cs - Version: 8.8.6-osm.151 (2026-12-16) - Gleisbild-Band Stufe 1+2 anstossen (BildfahrplanControl.Gleisbild.cs)
// BildfahrplanControl.xaml.cs - Version: 8.8.6-osm.150 (2026-12-16) - Gleisschemalinie (BildfahrplanControl.Gleisschema.cs), Gegengleis-Zeilen aus der km-Strecke gefiltert
// BildfahrplanControl.xaml.cs - Version: 8.8.6-osm.149 (2026-12-16) - Zoomleiste einrichten (ZoomLeisteEinrichten)
// BildfahrplanControl.xaml.cs - Version: 8.8.6-osm.144 (2026-12-16) - getrennter Zoom horizontal (_ppmX) und vertikal (_ppm), Zoomleiste in BildfahrplanControl.Zoom.cs
// BildfahrplanControl.xaml.cs - Version: 8.8.6-osm.141 (2026-12-16) - Fahrtenschreiber (Live-Zuglinie, Zeitlinie, Infozeile) in BildfahrplanControl.Fahrtenschreiber.cs angebunden
// BildfahrplanControl.xaml.cs - Version: 8.8.6-osm.139 (2026-12-15) - Strecke aus dem Buchfahrplan (km), alle Zugfolgestellen, Pfeile fuer ein-/ausbrechende Zuege, Stationsauswahl
// BildfahrplanControl.xaml.cs - Version: 8.8.6-osm.137 (2026-12-15) - Experten-Einstellungen: Gleislinienabstand, Zugnummer-Optionen, Zugfolgestellen-Linie, Zuege nach Richtung
// BildfahrplanControl.xaml.cs - Version: 8.8.6-osm.136 (2026-12-15) - Ansicht-Einstellungen (Farben, Linien, Schriftgroessen, Zuggattungen, Zugnummer-Position, Richtung der Stationsnamen)
// BildfahrplanControl.xaml.cs - Version: 8.8.6-osm.109 (2026-12-08) - ZusiKlassenLib 8.1.0 (NuGet) statt eigenem Ordner ZusiKlassenlib2
// BildfahrplanControl.xaml.cs - Version: 8.8.5-osm.100 (2026-12-05) - Gleisbelegung: kleine Gleisnummern an den Gleislinien entfallen
// BildfahrplanControl.xaml.cs - Version: 8.8.5-osm.99 (2026-12-05) - Gleisbelegung einzeichnen (BFP_GleiseEinzeichnen), Gleisbelegung aus vorhandener Zugliste, Absturz ohne Fahrplan behoben
// BildfahrplanControl.xaml.cs - Version: 8.8.5-osm.98 (2026-12-05) - Option "Bildfahrplan automatisch erstellen" (BFP_AutoErzeugen, Standard aus)
// BildfahrplanControl.xaml.cs - Version: 8.8.5-osm.90 (2026-12-02) - ausgewaehlten Zug hervorheben (gelb, dicker, im Vordergrund), folgt der Zugauswahl
using log4net;
using Microsoft.AspNetCore.WebUtilities;
using System;
using System.Collections.Generic;
using System.ComponentModel; // 8.8.5-osm.90
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using ZusiKlassenLib; // 8.8.6-osm.109
using ZusiKlassenLib.Fahrplan; // 8.8.6-osm.109
using ZusiKlassenLib.TimeTable; // 8.8.6-osm.109
using ZusiStart.Data;
using ZusiStart.Gleisbelegung;

namespace ZusiStart.Controls
{
  public partial class BildfahrplanControl : UserControl
  {
    private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    public BildfahrplanControl()
    {
      InitializeComponent();
      UeberwacheZugauswahl(this); // 8.8.5-osm.90
      SetzeAutoCheckbox(ZusiStart.Properties.Settings.Default.BFP_AutoErzeugen); // 8.8.5-osm.98
      _autoAusstehend = ZusiStart.Properties.Settings.Default.BFP_AutoErzeugen; // 8.8.5-osm.98
      IsVisibleChanged += BildfahrplanControl_IsVisibleChanged; // 8.8.5-osm.98
      _setzeCheckbox = true; // 8.8.5-osm.99
      ChkGleise.IsChecked = ZusiStart.Properties.Settings.Default.BFP_GleiseEinzeichnen; // 8.8.5-osm.99
      _setzeCheckbox = false; // 8.8.5-osm.99
      SetzeHintergrund(); // 8.8.6-osm.136
      ZoomLeisteAktualisieren(); // 8.8.6-osm.144
      ZoomLeisteEinrichten(); // Mausrad am Regler, Hervorhebung, helle Schrift der Checkboxen // 8.8.6-osm.149
    }

    // --------------------------------------------------------- // 8.8.5-osm.99
    // Gleisbelegung im Bildfahrplan einzeichnen // 8.8.5-osm.99
    // --------------------------------------------------------- // 8.8.5-osm.99

    //private const double GleisAbstand = 12.0; // Pixel zwischen den Gleislinien eines Bahnhofs // 8.8.5-osm.99 // 8.8.6-osm.137
    private static double GleisAbstand => BildfahrplanEinstellungen.Aktuell.GleisAbstand; // Pixel zwischen den Gleislinien eines Bahnhofs (Experten-Einstellung) // 8.8.6-osm.137
    private bool GleiseEinzeichnen => ChkGleise.IsChecked == true; // 8.8.5-osm.99
    // je Bahnhof die benutzten Gleise (aufsteigend), nur wenn "Gleisbelegung einzeichnen" an ist // 8.8.5-osm.99
    private readonly Dictionary<string, List<int>> _gleiseJeStation = new Dictionary<string, List<int>>(); // 8.8.5-osm.99
    // Gleisbestimmung wie im Gleisbelegungsplan, je Bahnhof einmal pro Zeichnen geladen // 8.8.5-osm.99
    private readonly Dictionary<string, GleisZuordnung> _zuordnungen = new Dictionary<string, GleisZuordnung>(); // 8.8.5-osm.99
    private readonly HashSet<string> _ohneGleisGemeldet = new HashSet<string>(); // 8.8.5-osm.99

    private void ChkGleise_Changed(object sender, RoutedEventArgs e) // 8.8.5-osm.99
    {
      if (_setzeCheckbox) // 8.8.5-osm.99
        return; // 8.8.5-osm.99
      bool an = ChkGleise.IsChecked == true; // 8.8.5-osm.99
      ZusiStart.Properties.Settings.Default.BFP_GleiseEinzeichnen = an; // 8.8.5-osm.99
      ZusiStart.Properties.Settings.Default.Save(); // 8.8.5-osm.99
      _log.Info($"Bildfahrplan: Gleisbelegung einzeichnen = {an}"); // 8.8.5-osm.99
      if (SelectedZug != null && Zugliste != null) // 8.8.5-osm.99
      {
        try // 8.8.5-osm.99
        {
          RenderBildfahrplan(fullPlan: ChkFullPlan.IsChecked == true); // 8.8.5-osm.99
        }
        catch (Exception ex) // 8.8.5-osm.99
        {
          _log.Error($"Bildfahrplan Gleisbelegung einzeichnen ERROR: {ex}"); // 8.8.5-osm.99
        }
      }
    }

    private GleisZuordnung HoleZuordnung(string station) // 8.8.5-osm.99
    {
      if (!_zuordnungen.TryGetValue(station, out var z)) // 8.8.5-osm.99
      {
        z = new GleisZuordnung(station); // 8.8.5-osm.99
        _zuordnungen[station] = z; // 8.8.5-osm.99
      }
      return z; // 8.8.5-osm.99
    }

    // Gleis eines Zuges in einem Bahnhof: Fahrplansignal des Halts (Eintrag mit Ankunft) bevorzugt, sonst des ersten Eintrags mit Signal // 8.8.5-osm.99
    private int? BestimmeGleis(string station, List<FahrplanEintrag> eintraege) // 8.8.5-osm.99
    {
      if (string.IsNullOrWhiteSpace(station)) // 8.8.5-osm.99
        return null; // 8.8.5-osm.99
      var zuordnung = HoleZuordnung(station); // 8.8.5-osm.99
      string ersterSignalname = null; // 8.8.5-osm.99
      foreach (var e in eintraege.OrderByDescending(x => x.Arrival.HasValue)) // 8.8.5-osm.99
      {
        string signal = e.FahrplanSignalEintraege?.FirstOrDefault()?.FahrplanSignal; // 8.8.5-osm.99
        if (string.IsNullOrWhiteSpace(signal)) // 8.8.5-osm.99
          continue; // 8.8.5-osm.99
        ersterSignalname ??= signal; // 8.8.5-osm.99
        int? gleis = zuordnung.GleisFuerSignal(signal); // 8.8.5-osm.99
        if (gleis != null) // 8.8.5-osm.99
          return gleis; // 8.8.5-osm.99
      }
      if (ersterSignalname != null && _ohneGleisGemeldet.Add(station + "|" + ersterSignalname)) // 8.8.5-osm.99
        _log.Info($"Bildfahrplan: kein Gleis erkannt fuer {station}, Signal {ersterSignalname}"); // 8.8.5-osm.99
      return null; // 8.8.5-osm.99
    }

    // benutzte Gleise je Bahnhof aus den Zuegen im Zeitfenster sammeln // 8.8.5-osm.99
    private void SammleGleise(List<StationPoint> stations, List<(Zug Zug, List<StationPoint> Punkte)> zugPunkte) // 8.8.5-osm.99
    {
      _gleiseJeStation.Clear(); // 8.8.5-osm.99
      var namen = new HashSet<string>(stations.Select(s => s.Name)); // 8.8.5-osm.99
      foreach (var zp in zugPunkte) // 8.8.5-osm.99
      {
        foreach (var p in zp.Punkte) // 8.8.5-osm.99
        {
          if (!p.Gleis.HasValue || p.Name == null || !namen.Contains(p.Name)) // 8.8.5-osm.99
            continue; // 8.8.5-osm.99
          if (!_gleiseJeStation.TryGetValue(p.Name, out var liste)) // 8.8.5-osm.99
          {
            liste = new List<int>(); // 8.8.5-osm.99
            _gleiseJeStation[p.Name] = liste; // 8.8.5-osm.99
          }
          if (!liste.Contains(p.Gleis.Value)) // 8.8.5-osm.99
            liste.Add(p.Gleis.Value); // 8.8.5-osm.99
        }
      }
      foreach (var liste in _gleiseJeStation.Values) // 8.8.5-osm.99
        liste.Sort(); // 8.8.5-osm.99
    }

    // halbe Breite der Gleisgruppe eines Bahnhofs (0, wenn nicht eingezeichnet oder nur ein Gleis) // 8.8.5-osm.99
    private double HalbeGleisBreite(string station) // 8.8.5-osm.99
    {
      if (!GleiseEinzeichnen || station == null || !_gleiseJeStation.TryGetValue(station, out var gl) || gl.Count < 2) // 8.8.5-osm.99
        return 0; // 8.8.5-osm.99
      return (gl.Count - 1) * GleisAbstand / 2.0 + GleisAbstand / 2.0; // 8.8.5-osm.99
    }

    // X-Position eines Gleises; ohne erkanntes Gleis die Mitte des Bahnhofs // 8.8.5-osm.99
    private double GleisX(string station, int? gleis, double mitte) // 8.8.5-osm.99
    {
      if (!GleiseEinzeichnen || gleis == null || station == null || !_gleiseJeStation.TryGetValue(station, out var gl)) // 8.8.5-osm.99
        return mitte; // 8.8.5-osm.99
      int idx = gl.IndexOf(gleis.Value); // 8.8.5-osm.99
      if (idx < 0) // 8.8.5-osm.99
        return mitte; // 8.8.5-osm.99
      return mitte - (gl.Count - 1) * GleisAbstand / 2.0 + idx * GleisAbstand; // 8.8.5-osm.99
    }

    private ContextMenu ErzeugeStationsMenue(string station) // 8.8.5-osm.99
    {
      var cm = new ContextMenu(); // 8.8.5-osm.99
      var mi = new MenuItem // 8.8.5-osm.99
      {
        Header = "Gleisbelegung anzeigen", // 8.8.5-osm.99
        Tag = station // 8.8.5-osm.99
      };
      mi.Click += StationContextMenu_Click; // 8.8.5-osm.99
      cm.Items.Add(mi); // 8.8.5-osm.99
      return cm; // 8.8.5-osm.99
    }

    //je Gleis eine duenne Linie mit Gleisnummer oben und unten // 8.8.5-osm.99 // 8.8.5-osm.100
    // je Gleis eine duenne Linie ohne Gleisnummer (Gleis im Tooltip) // 8.8.5-osm.100
    private void ZeichneGleislinien(StationPoint p, List<int> gleise, double yStart, double yEnd) // 8.8.5-osm.99
    {
      if (!E.Gleislinie.Sichtbar) // 8.8.6-osm.136
        return; // 8.8.6-osm.136
      foreach (int g in gleise) // 8.8.5-osm.99
      {
        double x = GleisX(p.Name, g, p.X); // 8.8.5-osm.99
        var line = new Line // 8.8.5-osm.99
        {
          X1 = x, // 8.8.5-osm.99
          X2 = x, // 8.8.5-osm.99
          Y1 = yStart, // 8.8.5-osm.99
          Y2 = yEnd, // 8.8.5-osm.99
          //Stroke = Brushes.Gray, // 8.8.5-osm.99 // 8.8.6-osm.136
          //StrokeThickness = 1.0, // 8.8.5-osm.99 // 8.8.6-osm.136
          ToolTip = $"Station: {p.Name}\nGleis: {g}", // 8.8.5-osm.99
          Cursor = Cursors.Hand, // 8.8.5-osm.99
          ContextMenu = ErzeugeStationsMenue(p.Name) // 8.8.5-osm.99
        };
        Gestalte(line, E.Gleislinie, Colors.Gray); // 8.8.6-osm.136
        PlanCanvas.Children.Add(line); // 8.8.5-osm.99

        // kleine Gleisnummern oben und unten entfallen; das Gleis steht im Tooltip der Linie // 8.8.5-osm.100
        //foreach (double y in new[] { yStart + 2, yEnd + 2 }) // 8.8.5-osm.99 // 8.8.5-osm.100
        //{
        //  var tb = new TextBlock // 8.8.5-osm.99
        //  {
        //    Text = g.ToString(), // 8.8.5-osm.99
        //    Foreground = Brushes.LightGray, // 8.8.5-osm.99
        //    FontSize = 10, // 8.8.5-osm.99
        //    ToolTip = $"Station: {p.Name}\nGleis: {g}" // 8.8.5-osm.99
        //  };
        //  tb.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); // 8.8.5-osm.99
        //  Canvas.SetLeft(tb, x - tb.DesiredSize.Width / 2.0); // 8.8.5-osm.99
        //  Canvas.SetTop(tb, y); // 8.8.5-osm.99
        //  PlanCanvas.Children.Add(tb); // 8.8.5-osm.99
        //}
      }
    }

    // ---------------------------------------------------------
    // Bildfahrplan automatisch erstellen // 8.8.5-osm.98
    // ---------------------------------------------------------

    private System.Windows.Threading.DispatcherTimer _autoTimer; // 8.8.5-osm.98
    private bool _autoAusstehend = false; // 8.8.5-osm.98
    private bool _setzeCheckbox = false; // 8.8.5-osm.98
    private ZusiKlassenLib.TimeTable.TimeTable _letzterFahrplan = null; // 8.8.5-osm.98 // 8.8.6-osm.109

    private void SetzeAutoCheckbox(bool an) // 8.8.5-osm.98
    {
      _setzeCheckbox = true; // 8.8.5-osm.98
      try // 8.8.5-osm.98
      {
        ChkAutoErzeugen.IsChecked = an; // 8.8.5-osm.98
      }
      finally // 8.8.5-osm.98
      {
        _setzeCheckbox = false; // 8.8.5-osm.98
      }
    }

    private void ChkAutoErzeugen_Changed(object sender, RoutedEventArgs e) // 8.8.5-osm.98
    {
      if (_setzeCheckbox) // 8.8.5-osm.98
        return; // 8.8.5-osm.98
      bool an = ChkAutoErzeugen.IsChecked == true; // 8.8.5-osm.98
      ZusiStart.Properties.Settings.Default.BFP_AutoErzeugen = an; // 8.8.5-osm.98
      ZusiStart.Properties.Settings.Default.Save(); // 8.8.5-osm.98
      _log.Info($"Bildfahrplan: automatisch erstellen = {an}"); // 8.8.5-osm.98
      foreach (var w in _instanzen.ToList()) // 8.8.5-osm.98
        if (w.TryGetTarget(out var c) && c != this) // 8.8.5-osm.98
          c.SetzeAutoCheckbox(an); // 8.8.5-osm.98
      if (an) // 8.8.5-osm.98
        ZugauswahlGeaendert(); // 8.8.5-osm.98
    }

    // Zugauswahl geaendert (oder Option eingeschaltet): neu erstellen, sobald der Reiter sichtbar ist // 8.8.5-osm.98
    private void ZugauswahlGeaendert() // 8.8.5-osm.98
    {
      if (!ZusiStart.Properties.Settings.Default.BFP_AutoErzeugen) // 8.8.5-osm.98
        return; // 8.8.5-osm.98
      if (DataManager.Instance.SelectedZug == null) // 8.8.5-osm.98
        return; // 8.8.5-osm.98
      _autoAusstehend = true; // 8.8.5-osm.98
      if (!IsVisible) // 8.8.5-osm.98
        return; // wird beim Sichtbarwerden nachgeholt // 8.8.5-osm.98
      if (_autoTimer == null) // 8.8.5-osm.98
      {
        _autoTimer = new System.Windows.Threading.DispatcherTimer(System.Windows.Threading.DispatcherPriority.Background, Dispatcher); // 8.8.5-osm.98
        _autoTimer.Interval = TimeSpan.FromMilliseconds(300); // 8.8.5-osm.98
        _autoTimer.Tick += AutoTimer_Tick; // 8.8.5-osm.98
      }
      _autoTimer.Stop(); // schnelles Durchklicken: nur einmal am Ende erstellen // 8.8.5-osm.98
      _autoTimer.Start(); // 8.8.5-osm.98
    }

    private void AutoTimer_Tick(object sender, EventArgs e) // 8.8.5-osm.98
    {
      _autoTimer.Stop(); // 8.8.5-osm.98
      if (!_autoAusstehend || !IsVisible || !ZusiStart.Properties.Settings.Default.BFP_AutoErzeugen) // 8.8.5-osm.98
        return; // 8.8.5-osm.98
      _autoAusstehend = false; // 8.8.5-osm.98
      var sw = System.Diagnostics.Stopwatch.StartNew(); // 8.8.5-osm.98
      try // 8.8.5-osm.98
      {
        ErzeugeBildfahrplan(meldung: false, zuglisteWiederverwenden: true); // 8.8.5-osm.98
        _log.Info($"Bildfahrplan automatisch erstellt: {sw.ElapsedMilliseconds} ms"); // 8.8.5-osm.98
      }
      catch (Exception ex) // 8.8.5-osm.98
      {
        _log.Error($"Bildfahrplan automatisch erstellen ERROR: {ex}"); // 8.8.5-osm.98
      }
    }

    private void BildfahrplanControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e) // 8.8.5-osm.98
    {
      if (IsVisible && _autoAusstehend) // 8.8.5-osm.98
        ZugauswahlGeaendert(); // 8.8.5-osm.98
    }

    // ---------------------------------------------------------
    // Hervorhebung des ausgewaehlten Zuges // 8.8.5-osm.90
    // ---------------------------------------------------------

    //private static readonly Brush FarbeNormal = Brushes.Red; // 8.8.5-osm.90 // 8.8.6-osm.136
    private static readonly Brush FarbeHervorgehoben = Brushes.Yellow; // 8.8.5-osm.90
    private const double StrichNormal = 2.0; // 8.8.5-osm.90 (nur noch Ersatzwert) // 8.8.6-osm.136
    private const double StrichHervorgehoben = 4.0; // 8.8.5-osm.90

    // alle gezeichneten Zuglinien mit ihren Beschriftungen // 8.8.5-osm.90
    private class ZugLinie // 8.8.5-osm.90
    {
      public Zug Zug; // 8.8.5-osm.90
      public Polyline Linie; // 8.8.5-osm.90
      public List<TextBlock> Zeiten = new List<TextBlock>(); // 8.8.5-osm.90
      //public TextBlock Name; // 8.8.5-osm.90 // 8.8.6-osm.136
      public List<TextBlock> Namen = new List<TextBlock>(); // Zugnummern, je nach Einstellung mehrere // 8.8.6-osm.136
      public Brush Farbe = Brushes.Red; // Farbe der Zuggattung // 8.8.6-osm.136
      public double Breite = StrichNormal; // Linienbreite der Zuggattung // 8.8.6-osm.136
      public List<Shape> Pfeile = new List<Shape>(); // Pfeile fuer ein-/ausbrechende Zuege // 8.8.6-osm.139
    }
    private readonly List<ZugLinie> _zugLinien = new List<ZugLinie>(); // 8.8.5-osm.90

    // Zugauswahl zentral einmal ueberwachen; die Controls nur schwach referenzieren, // 8.8.5-osm.90
    // damit wiederverwendete/entfernte Dock-Fenster nicht festgehalten werden // 8.8.5-osm.90
    private static readonly List<WeakReference<BildfahrplanControl>> _instanzen = new List<WeakReference<BildfahrplanControl>>(); // 8.8.5-osm.90
    private static bool _auswahlUeberwacht = false; // 8.8.5-osm.90

    private static void UeberwacheZugauswahl(BildfahrplanControl ctrl) // 8.8.5-osm.90
    {
      _instanzen.RemoveAll(w => !w.TryGetTarget(out _)); // 8.8.5-osm.90
      _instanzen.Add(new WeakReference<BildfahrplanControl>(ctrl)); // 8.8.5-osm.90
      if (_auswahlUeberwacht) // 8.8.5-osm.90
        return; // 8.8.5-osm.90
      _auswahlUeberwacht = true; // 8.8.5-osm.90
      UeberwacheLiveDaten(); // Fahrtenschreiber // 8.8.6-osm.141
      DependencyPropertyDescriptor dpd = DependencyPropertyDescriptor.FromProperty(DataManager.SelectedZugProperty, typeof(DataManager)); // 8.8.5-osm.90
      dpd?.AddValueChanged(DataManager.Instance, (s, e) => // 8.8.5-osm.90
      {
        foreach (var w in _instanzen.ToList()) // 8.8.5-osm.90
          if (w.TryGetTarget(out var c)) // 8.8.5-osm.90
            c.AktualisiereHervorhebung(); // 8.8.5-osm.90
        foreach (var w in _instanzen.ToList()) // 8.8.5-osm.98
          if (w.TryGetTarget(out var c)) // 8.8.5-osm.98
            c.ZugauswahlGeaendert(); // 8.8.5-osm.98
      });
    }

    private static bool IstGleicherZug(Zug a, Zug b) // 8.8.5-osm.90
    {
      if (a == null || b == null) // 8.8.5-osm.90
        return false; // 8.8.5-osm.90
      if (ReferenceEquals(a, b)) // 8.8.5-osm.90
        return true; // 8.8.5-osm.90
      // die Zuege des Bildfahrplans werden neu eingelesen und sind andere Objekte als in der Zugauswahl // 8.8.5-osm.90
      return a.Gattung == b.Gattung && a.Nummer == b.Nummer; // 8.8.5-osm.90
    }

    private bool IstHervorgehoben(ZugLinie zl) => IstGleicherZug(zl.Zug, DataManager.Instance.SelectedZug); // 8.8.5-osm.90

    //private double GrundStrich(ZugLinie zl) => IstHervorgehoben(zl) ? StrichHervorgehoben : StrichNormal; // 8.8.5-osm.90 // 8.8.6-osm.136
    private double GrundStrich(ZugLinie zl) => IstHervorgehoben(zl) ? Math.Max(StrichHervorgehoben, zl.Breite + 2.0) : zl.Breite; // 8.8.6-osm.136

    private void WendeHervorhebungAn(ZugLinie zl) // 8.8.5-osm.90
    {
      bool h = IstHervorgehoben(zl); // 8.8.5-osm.90
      //Brush farbe = h ? FarbeHervorgehoben : FarbeNormal; // 8.8.5-osm.90 // 8.8.6-osm.136
      Brush farbe = h ? FarbeHervorgehoben : zl.Farbe; // 8.8.6-osm.136
      int z = h ? 10 : 0; // 8.8.5-osm.90
      zl.Linie.Stroke = farbe; // 8.8.5-osm.90
      if (_selectedLine != zl.Linie) // 8.8.5-osm.90
        zl.Linie.StrokeThickness = GrundStrich(zl); // 8.8.5-osm.90
      Panel.SetZIndex(zl.Linie, z); // 8.8.5-osm.90
      foreach (var tb in zl.Zeiten) // 8.8.5-osm.90
      {
        //tb.Foreground = h ? FarbeHervorgehoben : Brushes.White; // 8.8.5-osm.90 // 8.8.6-osm.136
        tb.Foreground = h ? FarbeHervorgehoben : Textfarbe; // 8.8.6-osm.136
        tb.FontWeight = h ? FontWeights.Bold : FontWeights.Normal; // 8.8.5-osm.90
        Panel.SetZIndex(tb, z); // 8.8.5-osm.90
      }
      //if (zl.Name != null) // 8.8.5-osm.90 // 8.8.6-osm.136
      //{
      //  zl.Name.Foreground = farbe; // 8.8.5-osm.90 // 8.8.6-osm.136
      //  Panel.SetZIndex(zl.Name, z + 1); // 8.8.5-osm.90 // 8.8.6-osm.136
      //}
      foreach (var name in zl.Namen) // 8.8.6-osm.136
      {
        name.Foreground = farbe; // 8.8.6-osm.136
        Panel.SetZIndex(name, z + 1); // 8.8.6-osm.136
      }
      foreach (var pf in zl.Pfeile) // 8.8.6-osm.139
      {
        pf.Stroke = farbe; // 8.8.6-osm.139
        pf.Fill = farbe; // 8.8.6-osm.139
        Panel.SetZIndex(pf, z); // 8.8.6-osm.139
      }
    }

    private void AktualisiereHervorhebung() // 8.8.5-osm.90
    {
      foreach (var zl in _zugLinien) // 8.8.5-osm.90
        WendeHervorhebungAn(zl); // 8.8.5-osm.90
    }

    // ---------------------------------------------------------
    // Ansicht-Einstellungen // 8.8.6-osm.136
    // ---------------------------------------------------------

    private static BildfahrplanEinstellungen E => BildfahrplanEinstellungen.Aktuell; // 8.8.6-osm.136
    private Brush Textfarbe = Brushes.White; // aus den Einstellungen, je Zeichnen gesetzt // 8.8.6-osm.136

    // Linie mit Farbe, Breite und Linientyp aus den Einstellungen versehen // 8.8.6-osm.136
    private static void Gestalte(Shape s, BfpLinie l, Color ersatz) // 8.8.6-osm.136
    {
      s.Stroke = BildfahrplanEinstellungen.ZuPinsel(l.Farbe, ersatz); // 8.8.6-osm.136
      s.StrokeThickness = l.Breite; // 8.8.6-osm.136
      s.StrokeDashArray = BfpLinientyp.Muster(l.Linientyp); // 8.8.6-osm.136
    }

    private void SetzeHintergrund() // 8.8.6-osm.136
    {
      Brush hg = BildfahrplanEinstellungen.ZuPinsel(E.Hintergrund, Color.FromRgb(0x11, 0x11, 0x11)); // 8.8.6-osm.136
      PlanCanvas.Background = hg; // 8.8.6-osm.136
      Scroll.Background = hg; // 8.8.6-osm.136
      Textfarbe = BildfahrplanEinstellungen.ZuPinsel(E.Textfarbe, Colors.White); // 8.8.6-osm.136
    }

    // nach "Übernehmen" im Einstellungsfenster alle Bildfahrplaene neu zeichnen // 8.8.6-osm.136
    public static void EinstellungenGeaendert() // 8.8.6-osm.136
    {
      foreach (var w in _instanzen.ToList()) // 8.8.6-osm.136
      {
        if (!w.TryGetTarget(out var c)) // 8.8.6-osm.136
          continue; // 8.8.6-osm.136
        try // 8.8.6-osm.136
        {
          c.SetzeHintergrund(); // 8.8.6-osm.136
          if (c.SelectedZug != null && c.Zugliste != null) // 8.8.6-osm.136
            c.RenderBildfahrplan(fullPlan: c.ChkFullPlan.IsChecked == true); // 8.8.6-osm.136
        }
        catch (Exception ex) // 8.8.6-osm.136
        {
          _log.Error($"Bildfahrplan: Neuzeichnen nach Einstellungen ERROR: {ex}"); // 8.8.6-osm.136
        }
      }
    }

    private void OnEinstellungen(object sender, RoutedEventArgs e) // 8.8.6-osm.136
    {
      var win = new BildfahrplanEinstellungenWindow { Owner = Window.GetWindow(this) }; // 8.8.6-osm.136
      win.ShowDialog(); // 8.8.6-osm.136
    }

    // ---------------------------------------------------------
    // Dependency Properties
    // ---------------------------------------------------------

    public static readonly DependencyProperty SelectedZugProperty =
        DependencyProperty.Register(nameof(SelectedZug), typeof(Zug),
            typeof(BildfahrplanControl), new PropertyMetadata(null));

    public Zug SelectedZug
    {
      get => (Zug)GetValue(SelectedZugProperty);
      set => SetValue(SelectedZugProperty, value);
    }

    public static readonly DependencyProperty ZuglisteProperty =
        DependencyProperty.Register(nameof(Zugliste), typeof(IEnumerable<Zug>),
            typeof(BildfahrplanControl), new PropertyMetadata(null));

    public IEnumerable<Zug> Zugliste
    {
      get => (IEnumerable<Zug>)GetValue(ZuglisteProperty);
      set => SetValue(ZuglisteProperty, value);
    }

    // ---------------------------------------------------------
    // Zeitsteuerung
    // ---------------------------------------------------------

    private DateTime _absoluteStartTime;
    private DateTime _displayStartTime;
    private DateTime _displayEndTime;

    //private const double TopOffset = 100; // 8.8.6-osm.136
    private const double TopOffsetMin = 100; // 8.8.6-osm.136
    private double TopOffset = TopOffsetMin; // waechst bei senkrechten Stationsnamen // 8.8.6-osm.136

    double LeftOffset = 50;

    // ---------------------------------------------------------
    // Zoom / Pan
    // ---------------------------------------------------------

    //private double _zoom = 1.0; // 8.8.6-osm.168
    private const double ZoomMin = 0.2;
    private const double ZoomMax = 5.0;

    //private Point _lastPanPoint; // 8.8.6-osm.168
    //private bool _isPanning = false; // 8.8.6-osm.168

    private double _ppm = 2.0; // Pixel pro Minute
    private double PxPerMinuteX = 20.0;
    private double PxPerMinuteY = 8.0;

    private Polyline _selectedLine = null;



    private void ChkFullPlan_Checked(object sender, RoutedEventArgs e)
    {
      //RenderBildfahrplan(fullPlan: true);
    }

    private void ChkFullPlan_Unchecked(object sender, RoutedEventArgs e)
    {
     // RenderBildfahrplan(fullPlan: false);
    }



    // ---------------------------------------------------------
    // Button
    // ---------------------------------------------------------

    private void OnGenerateBildfahrplan(object sender, RoutedEventArgs e)
    {
      _autoAusstehend = false; // 8.8.5-osm.98
      ErzeugeBildfahrplan(meldung: true, zuglisteWiederverwenden: false); // 8.8.5-osm.98
    }

    // meldung: Hinweis, wenn kein Zug ausgewaehlt ist; zuglisteWiederverwenden: Zuege nicht neu einlesen, wenn der Fahrplan derselbe ist // 8.8.5-osm.98
    private void ErzeugeBildfahrplan(bool meldung, bool zuglisteWiederverwenden) // 8.8.5-osm.98
    {
      SelectedZug = DataManager.Instance.SelectedZug;

      TimeTableRelation timetablerelation = DataManager.Instance.SelectedTimeTableRelation;
      ZusiKlassenLib.TimeTable.TimeTable timeTable = timetablerelation?.TimeTable; // 8.8.6-osm.109

      bool zuglisteNeu = !(zuglisteWiederverwenden && timeTable != null && ReferenceEquals(timeTable, _letzterFahrplan) && Zugliste != null); // 8.8.5-osm.98

      var new_zug_list = new List<Zug>();

      //if (timeTable != null) // 8.8.5-osm.98
      if (timeTable != null && zuglisteNeu) // 8.8.5-osm.98
      {
        foreach (var train in timeTable.Trains)
        {
          try
          {
            if (train.Train != null)
              new_zug_list.Add(train.Train);

            if (train.Link != null)
            {
              ZugDatei zd = train.Link.ZugDatei;
              zd.Parse();
              if (zd.Root != null)
                new_zug_list.Add(zd.Root);
            }
          }
          catch (Exception ex)
          {
            _log.Error($"OnGenerateBildfahrplan ERROR: {ex}");
          }
        }
      }

      //Zugliste = new_zug_list; // 8.8.5-osm.98
      if (zuglisteNeu) // 8.8.5-osm.98
      {
        Zugliste = new_zug_list; // 8.8.5-osm.98
        _letzterFahrplan = timeTable; // 8.8.5-osm.98
      }

      if (SelectedZug == null)
      {
        //MessageBox.Show("Bitte zuerst einen Zug auswählen."); // 8.8.5-osm.98
        if (meldung) // 8.8.5-osm.98
          MessageBox.Show("Bitte zuerst einen Zug auswählen."); // 8.8.5-osm.98
        return;
      }

      RenderBildfahrplan(fullPlan: ChkFullPlan.IsChecked == true);
    }

    // ---------------------------------------------------------
    // Rendering
    // ---------------------------------------------------------

    private List<(string Name, DateTime Time)> GetRawEntries(Zug zug)
    {
      return zug.FahrplanEintraege
          .Select(e => new { e.Bestrst, Time = (e.Arrival ?? e.Departure), e.FplEintrag })
          .Where(x => x.Time != null && x.FplEintrag != TimeTableItemType.Helper)
          .Select(x => (Name: x.Bestrst, Time: x.Time.Value))
          .OrderBy(x => x.Time)
          .ToList();
    }

    private void InitTimeWindowFromSelected(List<(string Name, DateTime Time)> selRaw)
    {
      _absoluteStartTime = selRaw.First().Time;

      int m = _absoluteStartTime.Minute;
      int rounded = (m / 15) * 15;

      _displayStartTime = new DateTime(
          _absoluteStartTime.Year,
          _absoluteStartTime.Month,
          _absoluteStartTime.Day,
          _absoluteStartTime.Hour,
          rounded,
          0);

      _displayEndTime = selRaw.Last().Time + TimeSpan.FromHours(1);
    }


    private class StationPoint
    {
      public string Name;
      public TimeSpan Time;
      public double X;

      public bool IsArrival;
      public bool IsDeparture;
      public int? Gleis; // Gleis im Bahnhof (nur bei "Gleisbelegung einzeichnen") // 8.8.5-osm.99
      public double? Km; // Streckenkilometer aus dem Buchfahrplan (nur bei Strecke aus Buchfahrplan) // 8.8.6-osm.139
      public double Strecke; // zurueckgelegte km seit der ersten Station (km-Spruenge beruecksichtigt) // 8.8.6-osm.139
    }

    private List<StationPoint> BuildStations(List<(string Name, DateTime Time)> raw)
    {
      // nur Einträge im Zeitfenster
      var filtered = raw
          .Where(r => r.Time >= _displayStartTime && r.Time <= _displayEndTime)
          .ToList();

      var result = new List<StationPoint>();

      int i = 0;
      while (i < filtered.Count)
      {
        string name = filtered[i].Name;

        // alle Einträge mit gleichem Stationsnamen sammeln
        var same = new List<(string Name, DateTime Time)>();
        same.Add(filtered[i]);
        int j = i + 1;

        while (j < filtered.Count && filtered[j].Name == name)
        {
          same.Add(filtered[j]);
          j++;
        }

        // Regel:
        // 1. Eintrag mit Ankunftszeit (Halt)
        // 2. sonst letzter Eintrag
        (string Name, DateTime Time) chosen;

        var halt = same.FirstOrDefault(x =>
            SelectedZug.FahrplanEintraege.Any(e =>
                e.Bestrst == x.Name &&
                e.Arrival.HasValue &&
                e.Arrival.Value == x.Time));

        if (halt.Name != null)
          chosen = halt;
        else
          chosen = same.Last();

        result.Add(new StationPoint
        {
          Name = chosen.Name,
          Time = chosen.Time - _displayStartTime
        });

        i = j;
      }

      return result;
    }

    private List<StationPoint> BuildStationsFromZug(Zug zug)
    {
      var entries = zug.FahrplanEintraege
          .OrderBy(e => e.Arrival ?? e.Departure ?? DateTime.MaxValue)
          .ToList();

      var result = new List<StationPoint>();

      int i = 0;
      while (i < entries.Count)
      {
        string name = entries[i].Bestrst;

        // alle aufeinanderfolgenden Einträge mit gleichem Stationsnamen sammeln
        var group = new List<FahrplanEintrag>();
        group.Add(entries[i]);
        int j = i + 1;
        while (j < entries.Count && entries[j].Bestrst == name)
        {
          group.Add(entries[j]);
          j++;
        }

        // Ankunfts- und Abfahrtszeit bestimmen
        DateTime? arr = group
            .Where(e => e.Arrival.HasValue && e.FplEintrag != TimeTableItemType.Helper)
            .Select(e => e.Arrival.Value)
            .OrderBy(t => t)
            .FirstOrDefault();

        DateTime? dep = group
            .Where(e => e.Departure.HasValue && e.FplEintrag != TimeTableItemType.Helper)
            .Select(e => e.Departure.Value)
            .OrderBy(t => t)
            .LastOrDefault();

        int? gleis = GleiseEinzeichnen ? BestimmeGleis(name, group) : null; // 8.8.5-osm.99
        int vorher = result.Count; // 8.8.5-osm.99

        // 1) Wenn Ankunft vorhanden → StationPoint für Ankunft
        if (arr.HasValue &&
            arr.Value >= _displayStartTime &&
            arr.Value <= _displayEndTime)
        {
          result.Add(new StationPoint
          {
            Name = name,
            Time = arr.Value - _displayStartTime,
            IsArrival = true,
            IsDeparture = false
          });
        }
        else
        {
          if (arr.HasValue && ChkFullPlan.IsChecked == true && arr.Value != DateTime.MinValue)
          {
            // error in time
            _log.Error($"Error in time for train {zug.Gattung}{zug.Nummer} at station {name} at {arr.Value}");
            result.Add(new StationPoint
            {
              Name = name,
              Time = arr.Value - _displayStartTime,
              IsArrival = true,
              IsDeparture = false
            });
          }
        }

        // 2) Wenn Abfahrt vorhanden → StationPoint für Abfahrt
        //    (kann dieselbe Zeit sein wie Ankunft, dann liegen die Punkte übereinander)
        if (dep.HasValue &&
            dep.Value >= _displayStartTime &&
            dep.Value <= _displayEndTime)
        {
          result.Add(new StationPoint
          {
            Name = name,
            Time = dep.Value - _displayStartTime,
            IsArrival = false,
            IsDeparture = true
          });
        }
        else
        {
          //if (dep.HasValue && ChkFullPlan.IsChecked == true && arr.Value != DateTime.MinValue) // 8.8.7-osm.224
          if (dep.HasValue && ChkFullPlan.IsChecked == true && dep.Value != DateTime.MinValue) // 8.8.7-osm.224
          {
            // error in time
            //_log.Error($"Error in time for train {zug.Gattung}{zug.Nummer} at station {name} at {arr.Value}"); // 8.8.7-osm.224
            _log.Error($"Error in time for train {zug.Gattung}{zug.Nummer} at station {name} at {dep.Value}"); // 8.8.7-osm.224
            result.Add(new StationPoint
            {
              Name = name,
              Time = dep.Value - _displayStartTime,
              IsArrival = false,
              IsDeparture = true
            });
          }
        }

        for (int k = vorher; k < result.Count; k++) // 8.8.5-osm.99
          result[k].Gleis = gleis; // 8.8.5-osm.99

        i = j;
      }

      return result;
    }

    private void ComputeStationPositions(List<StationPoint> st)
    {
      //st[0].X = LeftOffset; // 8.8.5-osm.99
      st[0].X = LeftOffset + HalbeGleisBreite(st[0].Name); // 8.8.5-osm.99

      for (int i = 1; i < st.Count; i++)
      {
        var dt = st[i].Time - st[i - 1].Time;
        //st[i].X = st[i - 1].X + dt.TotalMinutes * PxPerMinuteX * _ppm; // 8.8.5-osm.99
        //st[i].X = st[i - 1].X + dt.TotalMinutes * PxPerMinuteX * _ppm + HalbeGleisBreite(st[i - 1].Name) + HalbeGleisBreite(st[i].Name); // 8.8.5-osm.99 // 8.8.6-osm.144
        st[i].X = st[i - 1].X + dt.TotalMinutes * PxPerMinuteX * _ppmX + HalbeGleisBreite(st[i - 1].Name) + HalbeGleisBreite(st[i].Name); // horizontaler Zoom getrennt // 8.8.6-osm.144
      }
    }

    private void InitTimeWindowFullPlan()
    {
      var allTimes = Zugliste
          .SelectMany(z => z.FahrplanEintraege)
          .SelectMany(e => new[]
          {
            e.Arrival,
            e.Departure
          })
          .Where(t => t.HasValue)
          .Select(t => t.Value)
          .OrderBy(t => t)
          .ToList();

      if (allTimes.Count == 0)
        return;

      var first = allTimes.First();

      var last = allTimes.Last();

      if (first.AddDays(2) < last)
      {
        first = last.AddDays(-2);
      }

      // Startzeit auf 00/15/30/45 runden
      int m = first.Minute;
      int rounded = (m / 15) * 15;

      _displayStartTime = new DateTime(
          first.Year, first.Month, first.Day,
          first.Hour, rounded, 0);

      _displayEndTime = last + TimeSpan.FromHours(1);
    }


    private void RenderBildfahrplan(bool fullPlan)
    {
      PlanCanvas.Children.Clear();
      _zugLinien.Clear(); // 8.8.5-osm.90
      SetzeHintergrund(); // 8.8.6-osm.136
      
      // 1) Zeitfenster aus SelectedZug bestimmen
      var selRaw = GetRawEntries(SelectedZug);
      if (selRaw.Count < 2)
        return;

      if (fullPlan)
        InitTimeWindowFullPlan();
      else
        InitTimeWindowFromSelected(selRaw);

      // 2) StationPoints für SelectedZug mit Ankunft/Abfahrt-Regel
      var stations = BuildStations(selRaw);
      if (stations.Count < 2)
        return;

      // Strecke: aus dem Buchfahrplan (km) oder wie bisher aus den Fahrzeiten des ausgewaehlten Zuges // 8.8.6-osm.139
      var zeitStationen = stations; // 8.8.6-osm.139
      var kmStrecke = E.StreckeAusBuchfahrplan ? BaueStreckeAusBuchfahrplan(SelectedZug, zeitStationen) : null; // 8.8.6-osm.139
      _kmModus = kmStrecke != null; // 8.8.6-osm.139
      if (_kmModus) // 8.8.6-osm.139
        stations = kmStrecke; // 8.8.6-osm.139
      LetzteStationen = stations.Select(st => st.Name).Distinct().ToList(); // fuer die Stationsauswahl im Einstellungsfenster // 8.8.6-osm.139
      stations = WendeStationsauswahlAn(stations); // 8.8.6-osm.139

      // Fahrplanpunkte aller Zuege vorab bestimmen (inkl. Gleis), damit die Gleise je Bahnhof vor dem Positionieren bekannt sind // 8.8.5-osm.99
      _zuordnungen.Clear(); // 8.8.5-osm.99
      _gleiseJeStation.Clear(); // 8.8.5-osm.99
      _ohneGleisGemeldet.Clear(); // 8.8.5-osm.99
      var zugPunkte = new List<(Zug Zug, List<StationPoint> Punkte)>(); // 8.8.5-osm.99
      foreach (var zug in Zugliste) // 8.8.5-osm.99
        zugPunkte.Add((zug, BuildStationsFromZug(zug))); // 8.8.5-osm.99
      if (GleiseEinzeichnen) // 8.8.5-osm.99
        SammleGleise(stations, zugPunkte); // 8.8.5-osm.99

      //ComputeStationPositions(stations); // 8.8.6-osm.139
      if (_kmModus) // 8.8.6-osm.139
      {
        ComputeStationPositions(zeitStationen); // nur fuer die Gesamtbreite wie bisher // 8.8.6-osm.139
        PositioniereNachKm(stations, zeitStationen.Max(st => st.X)); // 8.8.6-osm.139
      }
      else // 8.8.6-osm.139
        ComputeStationPositions(stations); // 8.8.6-osm.139
      GleisschemaVorbereiten(); // 8.8.6-osm.150
      GleisbildAnstossen(SelectedZug, stations); // Gleisbild-Band: Weg und begradigte Gleise im Hintergrund berechnen // 8.8.6-osm.151
      TopOffset = BerechneTopOffset(stations); // 8.8.6-osm.136

      double _maxX = stations.Max(s => s.X);
      
      double maxY = (_displayEndTime - _displayStartTime).TotalMinutes * PxPerMinuteY *_ppm;

      
      PlanCanvas.Width = _maxX + 200; // Stationsbreite + Puffer
      PlanCanvas.Height = TopOffset + (_displayEndTime - _displayStartTime).TotalMinutes * PxPerMinuteY * _ppm + 200;

      DrawStationLines(stations);
      DrawStationLabels(stations);
      ZeichneGleisschema(stations); // ein-/zweigleisige Abschnitte // 8.8.6-osm.150
      ZeichneGleisbild(stations); // Gleisbild-Band (begradigter Routegraph) // 8.8.6-osm.154
      DrawTimeGrid();

      string selName = $"{SelectedZug.Gattung}{SelectedZug.Nummer}";
      //DrawTrainLine(stations, Brushes.Yellow, selName);

      // 3) Andere Züge
      //foreach (var zug in Zugliste) // 8.8.5-osm.99
      foreach (var zp in zugPunkte) // 8.8.5-osm.99
      {
        //if (zug == SelectedZug)
        //  continue;

        //var pts = BuildStationsFromZug(zug); // 8.8.5-osm.99
        var zug = zp.Zug; // 8.8.5-osm.99
        var pts = zp.Punkte; // 8.8.5-osm.99
        if (pts.Count < 2)
          continue;

        ComputeStationPositionsForOtherTrain(pts, stations);

        //string zugName = $"{zug.Gattung}{zug.Nummer}"; // 8.8.6-osm.137
        if (!RichtungAnzeigen(zug, pts)) // 8.8.6-osm.137
          continue; // 8.8.6-osm.137
        string zugName = ZugAnzeigeName(zug); // 8.8.6-osm.137
        //DrawTrainLine(pts, Brushes.Red, zugName, zug); // 8.8.5-osm.90
        //DrawTrainLine(pts, FarbeNormal, zugName, zug); // 8.8.5-osm.90 // 8.8.6-osm.136
        var stil = E.FuerGattung(zug.Gattung); // 8.8.6-osm.136
        if (stil.Linientyp == BfpLinientyp.Keine && !IstGleicherZug(zug, DataManager.Instance.SelectedZug)) // Gattung ausgeblendet // 8.8.6-osm.136
          continue; // 8.8.6-osm.136
        DrawTrainLine(pts, BildfahrplanEinstellungen.ZuPinsel(stil.Farbe, Colors.Red), zugName, zug, stil); // 8.8.6-osm.136
        if (_zugLinien.Count > 0 && !IstGleicherZug(zug, SelectedZug)) // 8.8.6-osm.139
          ZeichneEinAusPfeile(_zugLinien[_zugLinien.Count - 1], zug, pts, stations); // 8.8.6-osm.139
      }

      FahrtenschreiberNachZeichnen(stations); // Live-Zuglinie und Zeitlinie wieder einzeichnen // 8.8.6-osm.141
      LeistenFixieren(); // Stationsleiste oben und Zeitleiste links bleiben beim Scrollen sichtbar // 8.8.6-osm.160
    }


    private static string ZugAnzeigeName(Zug zug) => E.ZugName(zug.Gattung, Convert.ToString(zug.Nummer)); // 8.8.6-osm.137

    // Filter "Zeige Zuege in Richtung": Richtung aus der Lage der ersten und letzten gemeinsamen Station // 8.8.6-osm.137
    private bool RichtungAnzeigen(Zug zug, List<StationPoint> pts) // 8.8.6-osm.137
    {
      string wahl = E.ZugRichtung; // 8.8.6-osm.137
      if (wahl == BfpZugrichtung.Beide || IstGleicherZug(zug, DataManager.Instance.SelectedZug)) // 8.8.6-osm.137
        return true; // 8.8.6-osm.137
      var gueltig = pts.Where(p => p.X >= 0).ToList(); // 8.8.6-osm.137
      if (gueltig.Count < 2 || gueltig.First().Name == gueltig.Last().Name) // nur eine gemeinsame Station: Richtung unbekannt // 8.8.6-osm.137
        return true; // 8.8.6-osm.137
      bool gleich = gueltig.Last().X > gueltig.First().X; // Stationen liegen in Fahrtrichtung des ausgewaehlten Zuges // 8.8.6-osm.137
      return wahl == BfpZugrichtung.Gleich ? gleich : !gleich; // 8.8.6-osm.137
    }

    private void ComputeStationPositionsForOtherTrain(List<StationPoint> train, List<StationPoint> reference)
    {
      foreach (var p in train)
      {
        var refStation = reference.FirstOrDefault(r => r.Name == p.Name);
        if (refStation != null)
          //p.X = refStation.X; // 8.8.5-osm.99
          p.X = GleisX(p.Name, p.Gleis, refStation.X); // 8.8.5-osm.99
        else
          p.X = -1; // Default X-Position, falls Station nicht gefunden wird
      }
    }

    private double TimeToY(TimeSpan t) => t.TotalMinutes * PxPerMinuteY * _ppm;

    // ---------------------------------------------------------
    // Zeichnen
    // ---------------------------------------------------------

    

    //private void DrawTimeGrid() // alter Stand siehe Dateiende // 8.8.6-osm.136
    // Stunden- und Minutenlinien mit Uhrzeit links; Minutenlinien im eingestellten Abstand // 8.8.6-osm.136
    private void DrawTimeGrid() // 8.8.6-osm.136
    {
      var e = E; // 8.8.6-osm.136
      int abstand = Math.Max(1, e.MinutenAbstand); // 8.8.6-osm.136
      _zeitTexte.Clear(); // 8.8.6-osm.160
      DateTime t = new DateTime(_displayStartTime.Year, _displayStartTime.Month, _displayStartTime.Day, _displayStartTime.Hour, 0, 0); // 8.8.6-osm.136

      while (t <= _displayEndTime) // 8.8.6-osm.136
      {
        if (t >= _displayStartTime) // 8.8.6-osm.136
        {
          bool stunde = t.Minute == 0; // 8.8.6-osm.136
          BfpLinie stil = stunde ? e.Stundenlinie : e.Minutenlinie; // 8.8.6-osm.136
          double minutes = (t - _displayStartTime).TotalMinutes; // 8.8.6-osm.136
          double y = TopOffset + minutes * PxPerMinuteY * _ppm; // 8.8.6-osm.136

          if (stil.Sichtbar) // 8.8.6-osm.136
          {
            var line = new Line // 8.8.6-osm.136
            {
              X1 = 0, // 8.8.6-osm.136
              X2 = PlanCanvas.Width, // 8.8.6-osm.136
              Y1 = y, // 8.8.6-osm.136
              Y2 = y, // 8.8.6-osm.136
              ToolTip = $"Datum/Uhrzeit: {t}", // 8.8.6-osm.136
              Cursor = Cursors.Hand // 8.8.6-osm.136
            };
            Gestalte(line, stil, Colors.DarkGray); // 8.8.6-osm.136
            PlanCanvas.Children.Add(line); // 8.8.6-osm.136
          }

          if (stil.Sichtbar || stunde) // Uhrzeit der Stunden immer, der Minuten nur mit Linie // 8.8.6-osm.136
          {
            double groesse = stunde ? e.StundenSchriftgroesse : Math.Max(6, e.StundenSchriftgroesse - 2); // 8.8.6-osm.136
            var tb = new TextBlock // 8.8.6-osm.136
            {
              Text = t.ToString("HH:mm"), // 8.8.6-osm.136
              Foreground = Textfarbe, // 8.8.6-osm.136
              FontSize = groesse, // 8.8.6-osm.136
              FontWeight = stunde ? FontWeights.Bold : FontWeights.Normal // 8.8.6-osm.136
            };
            Canvas.SetLeft(tb, 5); // 8.8.6-osm.136
            Canvas.SetTop(tb, y - groesse * 0.7); // 8.8.6-osm.136
            PlanCanvas.Children.Add(tb); // 8.8.6-osm.136
            _zeitTexte.Add(tb); // fuer die fixierte Zeitleiste // 8.8.6-osm.160
          }
        }
        t = t.AddMinutes(abstand); // 8.8.6-osm.136
        if (t.Minute != 0 && t.Minute < abstand) // naechste Stunde nicht ueberspringen (Abstand teilt 60 nicht) // 8.8.6-osm.136
          t = new DateTime(t.Year, t.Month, t.Day, t.Hour, 0, 0); // 8.8.6-osm.136
      }
    }

    //private void DrawStationLabels(List<StationPoint> stations) // alter Stand siehe Dateiende // 8.8.6-osm.136
    // Stationsnamen ueber dem Plan: waagerecht (zweireihig versetzt), senkrecht oder diagonal // 8.8.6-osm.136
    private void DrawStationLabels(List<StationPoint> stations) // 8.8.6-osm.136
    {
      var e = E; // 8.8.6-osm.136
      int nr = 0; // 8.8.6-osm.136
      foreach (var p in stations) // 8.8.6-osm.136
      {
        if (p.X < 0) // 8.8.6-osm.136
          continue; // 8.8.6-osm.136

        var tb = ErzeugeStationsName(p.Name); // 8.8.6-osm.136
        tb.ContextMenu = ErzeugeStationsMenue(p.Name); // 8.8.6-osm.136
        Size gr = tb.DesiredSize; // 8.8.6-osm.136

        switch (e.StationRichtung) // 8.8.6-osm.136
        {
          case BfpRichtung.Waagerecht: // 8.8.6-osm.136
            Canvas.SetLeft(tb, p.X - gr.Width / 2.0); // 8.8.6-osm.136
            //Canvas.SetTop(tb, TopOffset - 8 - gr.Height * (nr % 2 == 0 ? 1 : 2)); // 8.8.6-osm.136 // 8.8.6-osm.139
            Canvas.SetTop(tb, TopOffset - 8 - KmPlatz - gr.Height * (nr % 2 == 0 ? 1 : 2)); // 8.8.6-osm.139
            break; // 8.8.6-osm.136
          case BfpRichtung.Senkrecht: // 8.8.6-osm.136
            tb.LayoutTransform = new RotateTransform(-90); // 8.8.6-osm.136
            Canvas.SetLeft(tb, p.X - gr.Height / 2.0); // 8.8.6-osm.136
            //Canvas.SetTop(tb, TopOffset - 8 - gr.Width); // 8.8.6-osm.136 // 8.8.6-osm.139
            Canvas.SetTop(tb, TopOffset - 8 - KmPlatz - gr.Width); // 8.8.6-osm.139
            break; // 8.8.6-osm.136
          default: // diagonal wie bisher // 8.8.6-osm.136
            tb.RenderTransformOrigin = new Point(0.5, 0.5); // 8.8.6-osm.136
            tb.RenderTransform = new RotateTransform(-45); // 8.8.6-osm.136
            Canvas.SetLeft(tb, p.X - 6); // 8.8.6-osm.136
            Canvas.SetTop(tb, 40 - 6); // 8.8.6-osm.136
            break; // 8.8.6-osm.136
        }
        nr++; // 8.8.6-osm.136
        PlanCanvas.Children.Add(tb); // 8.8.6-osm.136
        if (p.Km.HasValue) // Streckenkilometer direkt ueber dem Plan // 8.8.6-osm.139
          ZeichneKm(p); // 8.8.6-osm.139
      }
    }

    // ---------------------------------------------------------
    // Strecke aus dem Buchfahrplan, Stationsauswahl, Pfeile // 8.8.6-osm.139
    // ---------------------------------------------------------

    private bool _kmModus = false; // Stationen und Abstaende aus dem Buchfahrplan // 8.8.6-osm.139
    private const double KmZeile = 18; // Hoehe der Zeile mit den km-Angaben // 8.8.6-osm.139
    //private double KmPlatz => _kmModus ? KmZeile : 0; // 8.8.6-osm.139 // 8.8.6-osm.150
    //private double KmPlatz => (_kmModus ? KmZeile : 0) + GsPlatz; // km-Angaben und Gleisschemalinie // 8.8.6-osm.150 // 8.8.6-osm.154
    private double KmPlatz => (_kmModus ? KmZeile : 0) + GsPlatz + GbPlatz; // km-Angaben, Gleisschemalinie und Gleisbild-Band // 8.8.6-osm.154

    // Stationen des zuletzt gezeichneten Bildfahrplans (vor der Stationsauswahl) // 8.8.6-osm.139
    public static List<string> LetzteStationen { get; private set; } = new List<string>(); // 8.8.6-osm.139

    // Stationen aus dem Buchfahrplan (timetable.xml) des ausgewaehlten Zuges; null = nicht moeglich, dann wie bisher nach Fahrzeit // 8.8.6-osm.139
    private List<StationPoint> BaueStreckeAusBuchfahrplan(Zug zug, List<StationPoint> zeitStationen) // 8.8.6-osm.139
    {
      ZusiKlassenLib.Buchfahrplan.Buchfahrplan bfp = null; // 8.8.6-osm.139
      try // 8.8.6-osm.139
      {
        bfp = zug?.Buchfahrplan; // 8.8.6-osm.139
      }
      catch (Exception ex) // 8.8.6-osm.139
      {
        _log.Error($"Bildfahrplan: Buchfahrplan von {zug?.Gattung}{zug?.Nummer} nicht lesbar: {ex.Message}"); // 8.8.6-osm.139
      }
      if (bfp?.FplZeilen == null || bfp.FplZeilen.Count == 0) // 8.8.6-osm.139
      {
        _log.Info($"Bildfahrplan: kein Buchfahrplan fuer {zug?.Gattung}{zug?.Nummer}, Abstaende aus den Fahrzeiten"); // 8.8.6-osm.139
        return null; // 8.8.6-osm.139
      }

      bool alleZfs = E.AlleZfsZeigen; // 8.8.6-osm.139
      var liste = new List<StationPoint>(); // 8.8.6-osm.139
      double? letzterKm = null; // 8.8.6-osm.139
      double strecke = 0; // 8.8.6-osm.139
      int ende = WendeEnde(bfp); // Wendezug: Strecke nur bis zum Wendebahnhof, die Rueckfahrt liegt auf denselben Stationen // 8.8.6-osm.161
      int nr = -1; // 8.8.6-osm.161
      //foreach (var z in bfp.FplZeilen) // 8.8.6-osm.139 // 8.8.6-osm.167
      foreach (var z in bfp.AlleFplZeilen) // alle Buchfahrplan-Teile der Datei // 8.8.6-osm.167
      {
        if (++nr >= ende) // 8.8.6-osm.161
          break; // 8.8.6-osm.161
        if (!RglGglErlaubt(z.RglGgl)) // Gegengleis-Zeilen (FplRglGgl 3) haben eigene, teils rueckwaerts laufende km (wie im Python-Programm) // 8.8.6-osm.150
          continue; // 8.8.6-osm.150
        if (z.Km == null || z.Km.Km == 0) // ohne km-Angabe nicht verwendbar (wie im Python-Programm) // 8.8.6-osm.139
          continue; // 8.8.6-osm.139
        double km = z.Km.Km; // 8.8.6-osm.139
        letzterKm ??= km; // 8.8.6-osm.139
        //strecke += Math.Abs(km - letzterKm.Value); // 8.8.6-osm.139 // 8.8.6-osm.166
        if (Math.Abs(km - letzterKm.Value) <= KmLuecke) // unplausible km-Wechsel (z. B. erste Zeile km -0,013) nicht mitzaehlen // 8.8.6-osm.166
          strecke += Math.Abs(km - letzterKm.Value); // 8.8.6-osm.166
        letzterKm = z.Km.Sprung && z.Km.KmNeu != 0 ? z.Km.KmNeu : km; // km-Sprung: ab hier mit dem neuen km weiterrechnen // 8.8.6-osm.139

        string name = z.Name?.Text; // 8.8.6-osm.139
        if (string.IsNullOrWhiteSpace(name)) // 8.8.6-osm.139
          continue; // 8.8.6-osm.139
        bool hatZeit = z.Ankunft?.Time != null || z.Abfahrt?.Time != null; // 8.8.6-osm.139
        if (!hatZeit && !alleZfs) // Zugfolgestellen ohne Zeit nur mit "Zeige alle ZFS" // 8.8.6-osm.139
          continue; // 8.8.6-osm.139
        if (liste.Count > 0 && liste[liste.Count - 1].Name == name) // 8.8.6-osm.139
          continue; // 8.8.6-osm.139
        var zs = zeitStationen.FirstOrDefault(st => st.Name == name); // 8.8.6-osm.139
        liste.Add(new StationPoint { Name = name, Km = km, Strecke = strecke, Time = zs?.Time ?? TimeSpan.Zero }); // 8.8.6-osm.139
      }

      int treffer = liste.Count(st => zeitStationen.Any(zs => zs.Name == st.Name)); // 8.8.6-osm.139
      if (liste.Count < 2 || treffer < 2 || liste[liste.Count - 1].Strecke <= 0) // 8.8.6-osm.139
      {
        _log.Info($"Bildfahrplan: Buchfahrplan von {zug.Gattung}{zug.Nummer} nicht verwendbar ({liste.Count} Stationen, {treffer} passend zum Fahrplan), Abstaende aus den Fahrzeiten"); // 8.8.6-osm.139
        return null; // 8.8.6-osm.139
      }
      //_log.Info($"Bildfahrplan: Strecke aus Buchfahrplan, {liste.Count} Stationen, {liste[liste.Count - 1].Strecke:0.0} km"); // 8.8.6-osm.139 // 8.8.6-osm.161
      _log.Info($"Bildfahrplan: Strecke aus Buchfahrplan, {liste.Count} Stationen, {liste[liste.Count - 1].Strecke:0.0} km" + (ende < int.MaxValue ? $", Wendezug: Strecke endet in {liste[liste.Count - 1].Name}" : "")); // 8.8.6-osm.161
      return liste; // 8.8.6-osm.139
    }

    // X-Positionen nach Kilometern; Gesamtbreite wie bei der Berechnung nach Fahrzeit // 8.8.6-osm.139
    private void PositioniereNachKm(List<StationPoint> st, double breiteNachZeit) // 8.8.6-osm.139
    {
      double laenge = st[st.Count - 1].Strecke - st[0].Strecke; // 8.8.6-osm.139
      double verfuegbar = Math.Max(breiteNachZeit - LeftOffset, 300); // 8.8.6-osm.139
      double proKm = laenge > 0 ? verfuegbar / laenge : 1; // 8.8.6-osm.139
      double gleise = 0; // Platz fuer die Gleisgruppen (Gleisbelegung) wie bisher zusaetzlich // 8.8.6-osm.139
      for (int i = 0; i < st.Count; i++) // 8.8.6-osm.139
      {
        if (i > 0) // 8.8.6-osm.139
          gleise += HalbeGleisBreite(st[i - 1].Name) + HalbeGleisBreite(st[i].Name); // 8.8.6-osm.139
        st[i].X = LeftOffset + HalbeGleisBreite(st[0].Name) + (st[i].Strecke - st[0].Strecke) * proKm + gleise; // 8.8.6-osm.139
      }
    }

    // Stationsauswahl: nur die angehakten Stationen; weniger als 2 angehakt = alle // 8.8.6-osm.139
    private List<StationPoint> WendeStationsauswahlAn(List<StationPoint> st) // 8.8.6-osm.139
    {
      var auswahl = E.Stationsauswahl; // 8.8.6-osm.139
      if (auswahl == null || auswahl.Count == 0) // 8.8.6-osm.139
        return st; // 8.8.6-osm.139
      var gefiltert = st.Where(p => auswahl.Contains(p.Name)).ToList(); // 8.8.6-osm.139
      return gefiltert.Count >= 2 ? gefiltert : st; // 8.8.6-osm.139
    }

    private void ZeichneKm(StationPoint p) // 8.8.6-osm.139
    {
      var tb = new TextBlock // 8.8.6-osm.139
      {
        Text = p.Km.Value.ToString("0.0"), // 8.8.6-osm.139
        Foreground = Textfarbe, // 8.8.6-osm.139
        FontSize = Math.Max(8, E.StationSchriftgroesse - 3), // 8.8.6-osm.139
        ToolTip = $"{p.Name}\nkm {p.Km.Value:0.000}" // 8.8.6-osm.139
      };
      tb.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); // 8.8.6-osm.139
      Canvas.SetLeft(tb, p.X - tb.DesiredSize.Width / 2.0); // 8.8.6-osm.139
      Canvas.SetTop(tb, TopOffset - tb.DesiredSize.Height - 2); // 8.8.6-osm.139
      PlanCanvas.Children.Add(tb); // 8.8.6-osm.139
    }

    // Pfeile fuer Zuege, die von ausserhalb auf die Strecke kommen oder sie verlassen (wie im Python-Programm) // 8.8.6-osm.139
    private void ZeichneEinAusPfeile(ZugLinie zl, Zug zug, List<StationPoint> pts, List<StationPoint> strecke) // 8.8.6-osm.139
    {
      var e = E; // 8.8.6-osm.139
      if (!e.PfeileZeigen || zl.Linie.Points.Count < 2) // 8.8.6-osm.139
        return; // 8.8.6-osm.139
      var streckenNamen = new HashSet<string>(strecke.Select(st => st.Name)); // 8.8.6-osm.139

      // Stationsfolge des Zuges (aufeinanderfolgende gleiche Namen zusammengefasst) // 8.8.6-osm.139
      var namen = new List<string>(); // 8.8.6-osm.139
      foreach (var fe in zug.FahrplanEintraege.OrderBy(x => x.Arrival ?? x.Departure ?? DateTime.MaxValue)) // 8.8.6-osm.139
      {
        if (string.IsNullOrWhiteSpace(fe.Bestrst) || fe.FplEintrag == TimeTableItemType.Helper) // 8.8.6-osm.139
          continue; // 8.8.6-osm.139
        if (namen.Count == 0 || namen[namen.Count - 1] != fe.Bestrst) // 8.8.6-osm.139
          namen.Add(fe.Bestrst); // 8.8.6-osm.139
      }
      int erster = namen.FindIndex(n => streckenNamen.Contains(n)); // 8.8.6-osm.139
      int letzter = namen.FindLastIndex(n => streckenNamen.Contains(n)); // 8.8.6-osm.139
      if (erster < 0) // 8.8.6-osm.139
        return; // 8.8.6-osm.139
      bool nurKreuzend = namen.Where(n => streckenNamen.Contains(n)).Distinct().Count() < 2; // 8.8.6-osm.139
      if (nurKreuzend && e.PfeileNichtKreuzend) // 8.8.6-osm.139
        return; // 8.8.6-osm.139
      string start = strecke[0].Name, ende = strecke[strecke.Count - 1].Name; // 8.8.6-osm.139
      string name = ZugAnzeigeName(zug); // 8.8.6-osm.139

      var punkte = zl.Linie.Points; // 8.8.6-osm.139
      if (erster > 0 && !Ausgeschlossen(namen[erster], start, ende)) // 8.8.6-osm.139
      {
        var pf = ErzeugePfeil(punkte[0], punkte[1], ein: true, zl.Farbe, zl.Breite); // 8.8.6-osm.139
        pf.ToolTip = $"Zug: {name}\n{zug.Zuglauf}\nVon {namen[erster - 1]}"; // 8.8.6-osm.139
        PlanCanvas.Children.Add(pf); // 8.8.6-osm.139
        zl.Pfeile.Add(pf); // 8.8.6-osm.139
      }
      if (letzter >= 0 && letzter < namen.Count - 1 && !Ausgeschlossen(namen[letzter], start, ende)) // 8.8.6-osm.139
      {
        var pf = ErzeugePfeil(punkte[punkte.Count - 1], punkte[punkte.Count - 2], ein: false, zl.Farbe, zl.Breite); // 8.8.6-osm.139
        pf.ToolTip = $"Zug: {name}\n{zug.Zuglauf}\nNach {namen[letzter + 1]}"; // 8.8.6-osm.139
        PlanCanvas.Children.Add(pf); // 8.8.6-osm.139
        zl.Pfeile.Add(pf); // 8.8.6-osm.139
      }
    }

    // "Nicht in Startstation"/"Nicht in Endstation": kein Pfeil, wenn der Zug dort auf die Strecke kommt bzw. sie verlaesst // 8.8.6-osm.139
    private bool Ausgeschlossen(string station, string start, string ende) // 8.8.6-osm.139
    {
      return (station == start && E.PfeileNichtStart) || (station == ende && E.PfeileNichtEnde); // 8.8.6-osm.139
    }

    // Pfeil an einem Linienende: ein = Pfeil zeigt auf den Punkt (Zug kommt herein), sonst vom Punkt weg // 8.8.6-osm.139
    private static Shape ErzeugePfeil(Point endpunkt, Point nachbar, bool ein, Brush farbe, double breite) // 8.8.6-osm.139
    {
      Vector d = ein ? nachbar - endpunkt : endpunkt - nachbar; // Fahrtrichtung // 8.8.6-osm.139
      if (Math.Abs(d.X) < 0.5) // senkrecht (Halt): waagerecht zeichnen // 8.8.6-osm.139
        d = new Vector(1, 0); // 8.8.6-osm.139
      d = new Vector(Math.Sign(d.X), 0); // Pfeil waagerecht wie im Python-Programm // 8.8.6-osm.139
      const double laenge = 22, kopf = 8; // 8.8.6-osm.139
      Point a = ein ? endpunkt - d * laenge : endpunkt; // 8.8.6-osm.139
      Point b = ein ? endpunkt : endpunkt + d * laenge; // Spitze // 8.8.6-osm.139
      Vector n = new Vector(-d.Y, d.X); // 8.8.6-osm.139
      var geo = new StreamGeometry(); // 8.8.6-osm.139
      using (var ctx = geo.Open()) // 8.8.6-osm.139
      {
        ctx.BeginFigure(a, false, false); // 8.8.6-osm.139
        ctx.LineTo(b - d * kopf, true, false); // 8.8.6-osm.139
        ctx.BeginFigure(b, true, true); // 8.8.6-osm.139
        ctx.LineTo(b - d * kopf + n * kopf / 2, true, false); // 8.8.6-osm.139
        ctx.LineTo(b - d * kopf - n * kopf / 2, true, false); // 8.8.6-osm.139
      }
      geo.Freeze(); // 8.8.6-osm.139
      return new System.Windows.Shapes.Path { Data = geo, Stroke = farbe, Fill = farbe, StrokeThickness = Math.Max(1, breite), Cursor = Cursors.Hand }; // 8.8.6-osm.139
    }

    private TextBlock ErzeugeStationsName(string name) // 8.8.6-osm.136
    {
      var tb = new TextBlock // 8.8.6-osm.136
      {
        Text = name, // 8.8.6-osm.136
        Foreground = Textfarbe, // 8.8.6-osm.136
        FontSize = E.StationSchriftgroesse, // 8.8.6-osm.136
        //FontWeight = FontWeights.Bold // 8.8.6-osm.136 // 8.8.6-osm.137
        FontWeight = E.IstZugfolgestelle(name) ? FontWeights.Normal : FontWeights.Bold // Zugfolgestellen nicht fett // 8.8.6-osm.137
      };
      tb.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); // 8.8.6-osm.136
      return tb; // 8.8.6-osm.136
    }

    // Platz ueber dem Plan fuer die Stationsnamen // 8.8.6-osm.136
    private double BerechneTopOffset(List<StationPoint> stations) // 8.8.6-osm.136
    {
      var e = E; // 8.8.6-osm.136
      double noetig = TopOffsetMin; // 8.8.6-osm.136
      if (e.StationRichtung == BfpRichtung.Senkrecht) // 8.8.6-osm.136
      {
        foreach (var p in stations) // 8.8.6-osm.136
          noetig = Math.Max(noetig, ErzeugeStationsName(p.Name).DesiredSize.Width + 20); // 8.8.6-osm.136
      }
      else if (e.StationRichtung == BfpRichtung.Waagerecht) // 8.8.6-osm.136
      {
        noetig = Math.Max(noetig, ErzeugeStationsName("Xg").DesiredSize.Height * 2 + 20); // 8.8.6-osm.136
      }
      if (_kmModus) // Platz fuer die km-Angaben // 8.8.6-osm.139
        noetig += KmZeile; // 8.8.6-osm.139
      noetig += GsPlatz; // Platz fuer die Gleisschemalinie // 8.8.6-osm.150
      noetig += GbPlatz; // Platz fuer das Gleisbild-Band // 8.8.6-osm.154
      return noetig; // 8.8.6-osm.136
    }

    private void StationContextMenu_Click(object sender, RoutedEventArgs e)
    {
      if (sender is MenuItem mi && mi.Tag is string stationName)
      {
        // Hier öffnest du den Gleisbelegungsplan
        // Beispiel:
        TimeTableRelation timetablerelation = DataManager.Instance.SelectedTimeTableRelation;
        TimeTable timeTable = timetablerelation?.TimeTable;

        if (timeTable == null) // 8.8.5-osm.99
        {
          MessageBox.Show("Bitte zuerst einen Fahrplan auswählen."); // 8.8.5-osm.99
          return; // 8.8.5-osm.99
        }

        // Zuege des Bildfahrplans weiterverwenden, wenn sie zum gewaehlten Fahrplan gehoeren // 8.8.5-osm.99
        if (Zugliste != null && ReferenceEquals(timeTable, _letzterFahrplan)) // 8.8.5-osm.99
        {
          new GleisbelegungWindow(Zugliste.ToArray(), stationName).Show(); // 8.8.5-osm.99
          return; // 8.8.5-osm.99
        }

        var new_zug_list = new List<Zug>();

        foreach (var train in timeTable.Trains)
        {


          try
          {
            if (train.Train != null)
            {
              new_zug_list.Add(train.Train);
            }


            if (train.Link != null)
            {
              ZugDatei zd = train.Link.ZugDatei;
              zd.Parse();
              Zug zug = zd.Root;
              if (zd.Root != null)
              {
                new_zug_list.Add(zug);
              }
            }

          }

          catch (Exception ex)
          {
            _log.Error(string.Format("show_gleisbelegung2: \nERROR {0} ", ex.ToString()));
          }
        }

        new GleisbelegungWindow(new_zug_list.ToArray(), stationName).Show();



        //var win = new GleisbelegungWindow(stationName);
        //win.Show();
      }
    }

    private void TrainContextMenu_Click(object sender, RoutedEventArgs e)
    {
      if (sender is MenuItem mi && mi.Tag is Zug zug)
      {
        DataManager.Instance.CurrentTrain = zug;
      }
    }

    //private void DrawStationLines(List<StationPoint> st)
    //{
    //  foreach (var s in st)
    //  {
    //    double y = TopOffset + TimeToY(s.Time);

    //    var line = new Line
    //    {
    //      X1 = s.X,
    //      X2 = s.X,
    //      Y1 = y - 2000,   // weit nach oben
    //      Y2 = y + 2000,   // weit nach unten
    //      Stroke = new SolidColorBrush(Color.FromRgb(80, 80, 80)),
    //      StrokeThickness = 1.0 // / _zoom
    //    };

    //    PlanCanvas.Children.Add(line);
    //  }
    //}

    //private void DrawStationLines(List<StationPoint> stations)
    //{
    //  foreach (var p in stations)
    //  {
    //    if (p.X < 0)
    //      continue;

    //    double x = p.X;

    //    var line = new Line
    //    {
    //      X1 = x,
    //      X2 = x,
    //      Y1 = TopOffset,
    //      Y2 = TopOffset + TimeToY(_displayEndTime - _displayStartTime),
    //      Stroke = Brushes.Gray,
    //      StrokeThickness = 1.0,
    //      StrokeDashArray = new DoubleCollection { 2, 2 }
    //    };

    //    PlanCanvas.Children.Add(line);
    //  }
    //}

    private void DrawStationLines(List<StationPoint> stations)
    {
      foreach (var p in stations)
      {
        if (p.X < 0)
          continue;

        double yStart = TopOffset;
        double yEnd = TopOffset + (_displayEndTime - _displayStartTime).TotalMinutes * PxPerMinuteY * _ppm;

        if (GleiseEinzeichnen && _gleiseJeStation.TryGetValue(p.Name, out var gleise) && gleise.Count > 0) // 8.8.5-osm.99
        {
          ZeichneGleislinien(p, gleise, yStart, yEnd); // 8.8.5-osm.99
          continue; // 8.8.5-osm.99
        }

        var line = new Line
        {
          X1 = p.X,
          X2 = p.X,
          Y1 = yStart,
          Y2 = yEnd,
          //Stroke = Brushes.Gray, // 8.8.6-osm.136
          //StrokeThickness = 2.0, // 8.8.6-osm.136
          //StrokeDashArray = new DoubleCollection { 4, 4 }, // 8.8.6-osm.136
          ToolTip = $"Station: {p.Name}",
          Cursor = Cursors.Hand
        };
        line.ContextMenu = ErzeugeStationsMenue(p.Name); // 8.8.5-osm.99
        //if (!E.Stationslinie.Sichtbar) // 8.8.6-osm.136 // 8.8.6-osm.137
        //  continue; // 8.8.6-osm.136 // 8.8.6-osm.137
        //Gestalte(line, E.Stationslinie, Colors.Gray); // 8.8.6-osm.136 // 8.8.6-osm.137
        BfpLinie stil = E.IstZugfolgestelle(p.Name) ? E.Zugfolgestellenlinie : E.Stationslinie; // Zugfolgestellen mit eigener Linie // 8.8.6-osm.137
        if (!stil.Sichtbar) // 8.8.6-osm.137
          continue; // 8.8.6-osm.137
        Gestalte(line, stil, Colors.Gray); // 8.8.6-osm.137
        if (stil == E.Zugfolgestellenlinie) // 8.8.6-osm.137
          line.ToolTip = $"Zugfolgestelle: {p.Name}"; // 8.8.6-osm.137

        PlanCanvas.Children.Add(line);
      }
    }



    private int GetDirection(List<StationPoint> st, int index)
    {
      if (index == 0) return +1; // Start → Richtung nach rechts
      if (index == st.Count - 1) return -1; // Ende → Richtung nach links

      double prevX = st[index - 1].X;
      double nextX = st[index + 1].X;

      return nextX > prevX ? +1 : -1;
    }

    private bool IsArrivalPoint(Zug zug, StationPoint p)
    {
      return zug.FahrplanEintraege.Any(e =>
          e.Bestrst == p.Name &&
          e.Arrival.HasValue &&
          (e.Arrival.Value - _displayStartTime) == p.Time);
    }

    private bool IsDeparturePoint(Zug zug, StationPoint p)
    {
      return zug.FahrplanEintraege.Any(e =>
          e.Bestrst == p.Name &&
          e.Departure.HasValue &&
          (e.Departure.Value - _displayStartTime) == p.Time);
    }


    private double GetAngleBetween(StationPoint a, StationPoint b)
    {
      double dx = b.X - a.X;
      double dy = (TopOffset + TimeToY(b.Time)) - (TopOffset + TimeToY(a.Time));

      return Math.Atan2(dy, dx) * 180.0 / Math.PI;
    }

    private Point GetMidPoint(StationPoint a, StationPoint b)
    {
      double x = (a.X + b.X) / 2.0;
      double y = (TopOffset + TimeToY(a.Time) + TopOffset + TimeToY(b.Time)) / 2.0;

      return new Point(x, y);
    }

    private double NormalizeAngle(double angle)
    {
      // Text soll nie auf dem Kopf stehen
      if (angle > 90) angle -= 180;
      if (angle < -90) angle += 180;
      return angle;
    }

    private string BuildTrainTooltip(Zug zug, List<StationPoint> st)
    {
      var firstDep = st.FirstOrDefault(p => p.IsDeparture);
      var lastArr = st.LastOrDefault(p => p.IsArrival);

      string startStation = firstDep?.Name ?? st.First().Name;
      string endStation = lastArr?.Name ?? st.Last().Name;

      string startTime = firstDep != null
          ? (_displayStartTime + firstDep.Time).ToString("HH:mm")
          : "-";

      string endTime = lastArr != null
          ? (_displayStartTime + lastArr.Time).ToString("HH:mm")
          : "-";

      int halte = st.Count(p => p.IsArrival && p.IsDeparture == false);

      return
          //$"Zug:       {zug.Gattung}{zug.Nummer}\n" + // 8.8.6-osm.137
          $"Zug:       {ZugAnzeigeName(zug)}\n" + // 8.8.6-osm.137
          $"Start:     {startStation} {startTime}\n" +
          $"Ziel:      {endStation} {endTime}\n" +
          $"Fplgruppe: {zug.FahrplanGruppe}\n" +
          $"Zuglauf:   {zug.Zuglauf}\n" +
          $"Halte:     {halte}\n";
    }

    private string BuildTrainTooltipStation(Zug zug, StationPoint sp)
    {
      

      string startStation = sp.Name;
      string startTime = sp != null
         ? (_displayStartTime + sp.Time).ToString()
         : "-";


      return
          //$"Zug:       {zug.Gattung}{zug.Nummer}\n" + // 8.8.6-osm.137
          $"Zug:       {ZugAnzeigeName(zug)}\n" + // 8.8.6-osm.137
          $"Uhrzeit:   {startStation} {startTime}\n" +
          $"Fplgruppe: {zug.FahrplanGruppe}\n" +
          //$"Zuglauf:   {zug.Zuglauf}\n"; // 8.8.5-osm.99
          $"Zuglauf:   {zug.Zuglauf}\n" + // 8.8.5-osm.99
          (sp.Gleis.HasValue ? $"Gleis:     {sp.Gleis}\n" : ""); // 8.8.5-osm.99
          
    }



    //private void DrawTrainLine(List<StationPoint> st, Brush color, string zugName, Zug zug) // 8.8.6-osm.136
    private void DrawTrainLine(List<StationPoint> st, Brush color, string zugName, Zug zug, BfpZuggattung stil) // 8.8.6-osm.136
    {
      stil ??= E.AlleGattungen; // 8.8.6-osm.136
      double minSchrift = E.MinutenSchriftgroesse; // 8.8.6-osm.136
      var poly = new Polyline
      {
        Stroke = color,
        //StrokeThickness = 2.0, // / _zoom, // 8.8.6-osm.136
        StrokeThickness = stil.Breite, // 8.8.6-osm.136
        StrokeDashArray = BfpLinientyp.Muster(stil.Linientyp), // 8.8.6-osm.136
        ToolTip = BuildTrainTooltip(zug, st),
        Cursor = Cursors.Hand
      };

      //var zl = new ZugLinie { Zug = zug, Linie = poly }; // 8.8.5-osm.90 // 8.8.6-osm.136
      var zl = new ZugLinie { Zug = zug, Linie = poly, Farbe = color, Breite = stil.Breite }; // 8.8.6-osm.136
      _zugLinien.Add(zl); // 8.8.5-osm.90

      // Hover-Effekt
      poly.MouseEnter += (s, e) =>
      {
        if (_selectedLine != poly)
          //poly.StrokeThickness = 4.0;  // 8.8.5-osm.90
          poly.StrokeThickness = GrundStrich(zl) + 2.0; // 8.8.5-osm.90
      };

      poly.MouseLeave += (s, e) =>
      {
        if (_selectedLine != poly)
          //poly.StrokeThickness = 2.0;  // 8.8.5-osm.90
          poly.StrokeThickness = GrundStrich(zl); // 8.8.5-osm.90
      };

      // Klick-Effekt (dauerhafte Markierung)
      poly.MouseLeftButtonDown += (s, e) =>
      {
        // alte Markierung zurücksetzen
        if (_selectedLine != null)
        {
          //_selectedLine.StrokeThickness = 2.0;  // 8.8.5-osm.90
          var alt = _zugLinien.FirstOrDefault(x => x.Linie == _selectedLine); // 8.8.5-osm.90
          _selectedLine.StrokeThickness = alt != null ? GrundStrich(alt) : StrichNormal; // 8.8.5-osm.90
        }

        // neue Markierung setzen
        _selectedLine = poly;
        poly.StrokeThickness = 6.0;   // dauerhaft dick
        e.Handled = true;
      };

      poly.ToolTipOpening += (s, e) =>
      {
        if (poly.ToolTip is ToolTip tt)
        {
          tt.FontSize = 14;   // bleibt unskaliert
        }
      };



      foreach (var s in st)
      {
        if (s.X >= 0) // Nur hinzufügen, wenn die X-Position gültig ist
        {
          //double y = TopOffset + p.Time.TotalMinutes * _ppm;
          //poly.Points.Add(new Point(
          //    s.X,
          //    TopOffset + TimeToY(s.Time)));
          double y = TopOffset + s.Time.TotalMinutes * PxPerMinuteY * _ppm;
          poly.Points.Add(new Point(s.X, y));
        }
      }

      //Kontextmenü hinzufügen
      var cm = new ContextMenu();

      var mi = new MenuItem
      {
        Header = "Zug auswählen",
        Tag = zug   
      };
      mi.Click += TrainContextMenu_Click;

      cm.Items.Add(mi);
      poly.ContextMenu = cm;

      PlanCanvas.Children.Add(poly);

      for (int i = 0; i < st.Count; i++)
      {
        var p = st[i];
        if (p.X < 0)
          continue;
        //double y = TopOffset + TimeToY(p.Time);
        double y = TopOffset + p.Time.TotalMinutes * PxPerMinuteY * _ppm;

        int dir = GetDirection(st, i);

        // Minuten extrahieren
        string minute = (_displayStartTime + p.Time).ToString("mm");

        var tb = new TextBlock
        {
          Text = minute,
          //Foreground = Brushes.White, // 8.8.6-osm.136
          //FontSize = 12, // 8.8.6-osm.136
          Foreground = Textfarbe, // 8.8.6-osm.136
          FontSize = minSchrift, // 8.8.6-osm.136
          ToolTip = BuildTrainTooltipStation(zug, p),
        };
        zl.Zeiten.Add(tb); // 8.8.5-osm.90

        //tb.LayoutTransform = new ScaleTransform(1.0 / _zoom, 1.0 / _zoom);

        // Position:
        // Ankunft → unter der Linie auf der Seite von der der Zug kommt
        // Abfahrt → über der Linie auf der Seite in die der Zug fährt

        //double offsetX = dir > 0 ? -18 : +2; // 8.8.6-osm.136
        double breiteMin = minSchrift * 1.5; // Breite von zwei Ziffern // 8.8.6-osm.136
        double offsetX = dir > 0 ? -breiteMin : +2; // 8.8.6-osm.136

        // Ankunftszeit (wenn dieser Punkt eine Ankunft ist)
        if (p.IsArrival)
        {
          Canvas.SetLeft(tb, p.X + offsetX);
          //Canvas.SetTop(tb, y - 18); // über der Linie // 8.8.6-osm.136
          Canvas.SetTop(tb, y - (minSchrift + 6)); // über der Linie // 8.8.6-osm.136
          PlanCanvas.Children.Add(tb);
          
        }

        // Abfahrtszeit (wenn dieser Punkt eine Abfahrt ist)
        if (p.IsDeparture)
        {
          //offsetX = dir > 0 ? +2 : -18; // 8.8.6-osm.136
          offsetX = dir > 0 ? +2 : -breiteMin; // 8.8.6-osm.136
          Canvas.SetLeft(tb, p.X + offsetX);
          Canvas.SetTop(tb, y + 2); // unter der Linie
          PlanCanvas.Children.Add(tb);
        }
      }

      //// --- Zugnummer zwischen erster Abfahrt und nächstem Punkt ---
      //int depIndex = st.FindIndex(p => p.IsDeparture && p.X > 0);

      //if (depIndex >= 0 && depIndex < st.Count - 1)
      //{
      //  var p1 = st[depIndex];
      //  var p2 = st[depIndex + 1];

      //  if (p2.X >= 0)
      //  {

      //    double y1 = TopOffset + TimeToY(p1.Time);
      //    double y2 = TopOffset + TimeToY(p2.Time);

      //    // Mittelpunkt
      //    double midX = (p1.X + p2.X) / 2.0;
      //    double midY = (y1 + y2) / 2.0;

      //    // Winkel der Linie
      //    double dx = p2.X - p1.X;
      //    double dy = y2 - y1;
      //    double angle = Math.Atan2(dy, dx) * 180.0 / Math.PI;

      //    if (angle > 90) midY -= 10;
      //    if (angle < -90) midY -= 10;

      //    angle = NormalizeAngle(angle);

      //    var tb = new TextBlock
      //    {
      //      Text = zugName,
      //      Foreground = color,
      //      FontWeight = FontWeights.Bold,
      //      Background = new SolidColorBrush(Color.FromArgb(160, 0, 0, 0)),
      //      Padding = new Thickness(3, 1, 3, 1),
      //      FontSize = 12,
      //      ToolTip = BuildTrainTooltip(zug, st),
      //    };

      //    tb.RenderTransform = new RotateTransform(angle);
      //    tb.RenderTransformOrigin = new Point(0.5, 0.5);

      //    Canvas.SetLeft(tb, midX);
      //    Canvas.SetTop(tb, midY);

      //    //PlanCanvas.Children.Add(tb);
      //    PlanCanvas.Children.Add(tb);
      //    zl.Name = tb; // 8.8.5-osm.90
      //  }
      //} // 8.8.6-osm.136

      // --- Zugnummer an den eingestellten Abschnitten (Segmente zwischen zwei Stationen) --- // 8.8.6-osm.136
      foreach (int seg in WaehleSegmente(st, stil.Beschriftung)) // 8.8.6-osm.136
      {
        var tb = ErzeugeZugnummer(st[seg], st[seg + 1], zugName, color, stil.Schriftgroesse, BuildTrainTooltip(zug, st)); // 8.8.6-osm.136
        PlanCanvas.Children.Add(tb); // 8.8.6-osm.136
        zl.Namen.Add(tb); // 8.8.6-osm.136
      }

      WendeHervorhebungAn(zl); // 8.8.5-osm.90
    }

    // ---------------------------------------------------------

    // Indizes der Abschnitte (st[i] -> st[i+1]) zwischen zwei verschiedenen Stationen, ab der ersten Abfahrt // 8.8.6-osm.136
    private static List<int> WaehleSegmente(List<StationPoint> st, string beschriftung) // 8.8.6-osm.136
    {
      var seg = new List<int>(); // 8.8.6-osm.136
      int start = st.FindIndex(p => p.IsDeparture && p.X > 0); // 8.8.6-osm.136
      if (start < 0) // 8.8.6-osm.136
        return seg; // 8.8.6-osm.136
      for (int i = start; i < st.Count - 1; i++) // 8.8.6-osm.136
      {
        if (st[i].X < 0 || st[i + 1].X < 0) // 8.8.6-osm.136
          continue; // 8.8.6-osm.136
        if (st[i].Name == st[i + 1].Name) // Halt im Bahnhof, kein Streckenabschnitt // 8.8.6-osm.136
          continue; // 8.8.6-osm.136
        seg.Add(i); // 8.8.6-osm.136
      }
      if (seg.Count == 0) // 8.8.6-osm.136
        return seg; // 8.8.6-osm.136

      int anfang = seg[0], mitte = seg[seg.Count / 2], ende = seg[seg.Count - 1]; // 8.8.6-osm.136
      IEnumerable<int> wahl; // 8.8.6-osm.136
      switch (beschriftung) // 8.8.6-osm.136
      {
        case BfpBeschriftung.AlleSegmente: wahl = seg; break; // 8.8.6-osm.136
        case BfpBeschriftung.AnfangMitteEnde: wahl = new[] { anfang, mitte, ende }; break; // 8.8.6-osm.136
        case BfpBeschriftung.AnfangEnde: wahl = new[] { anfang, ende }; break; // 8.8.6-osm.136
        case BfpBeschriftung.Mitte: wahl = new[] { mitte }; break; // 8.8.6-osm.136
        case BfpBeschriftung.Ende: wahl = new[] { ende }; break; // 8.8.6-osm.136
        default: wahl = new[] { anfang }; break; // 8.8.6-osm.136
      }
      return wahl.Distinct().ToList(); // 8.8.6-osm.136
    }

    // Zugnummer mittig auf dem Abschnitt, in Richtung der Linie gedreht (wie bisher an der ersten Abfahrt) // 8.8.6-osm.136
    private TextBlock ErzeugeZugnummer(StationPoint p1, StationPoint p2, string zugName, Brush color, double schrift, string tooltip) // 8.8.6-osm.136
    {
      double y1 = TopOffset + TimeToY(p1.Time); // 8.8.6-osm.136
      double y2 = TopOffset + TimeToY(p2.Time); // 8.8.6-osm.136
      double midX = (p1.X + p2.X) / 2.0; // 8.8.6-osm.136
      double midY = (y1 + y2) / 2.0; // 8.8.6-osm.136
      double angle = Math.Atan2(y2 - y1, p2.X - p1.X) * 180.0 / Math.PI; // 8.8.6-osm.136
      if (angle > 90 || angle < -90) // 8.8.6-osm.136
        midY -= 10; // 8.8.6-osm.136
      angle = NormalizeAngle(angle); // 8.8.6-osm.136

      Color hg = BildfahrplanEinstellungen.ZuFarbe(E.Hintergrund, Colors.Black); // 8.8.6-osm.136
      var tb = new TextBlock // 8.8.6-osm.136
      {
        Text = zugName, // 8.8.6-osm.136
        Foreground = color, // 8.8.6-osm.136
        FontWeight = FontWeights.Bold, // 8.8.6-osm.136
        Background = new SolidColorBrush(Color.FromArgb(160, hg.R, hg.G, hg.B)), // 8.8.6-osm.136
        Padding = new Thickness(3, 1, 3, 1), // 8.8.6-osm.136
        FontSize = schrift, // 8.8.6-osm.136
        ToolTip = tooltip, // 8.8.6-osm.136
        RenderTransform = new RotateTransform(angle), // 8.8.6-osm.136
        RenderTransformOrigin = new Point(0.5, 0.5) // 8.8.6-osm.136
      };
      Canvas.SetLeft(tb, midX); // 8.8.6-osm.136
      Canvas.SetTop(tb, midY); // 8.8.6-osm.136
      return tb; // 8.8.6-osm.136
    }

    // ---------------------------------------------------------
    // Zoom / Pan
    // ---------------------------------------------------------

    //private const double ZoomStep = 0.1;

    protected override void OnPreviewMouseWheel(MouseWheelEventArgs e)
    {
      if (!(Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl)) && ZoomReglerMausrad(e)) // Zoomregler aktiv oder unter der Maus // 8.8.6-osm.149
        return; // 8.8.6-osm.149
      if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
      {
        e.Handled = true;

        // Strg = beide Richtungen, Strg+Umschalt = nur horizontal, Strg+Alt = nur vertikal // 8.8.6-osm.144
        bool nurX = Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift); // 8.8.6-osm.144
        bool nurY = Keyboard.IsKeyDown(Key.LeftAlt) || Keyboard.IsKeyDown(Key.RightAlt); // 8.8.6-osm.144
        double altX = _ppmX, altY = _ppm; // 8.8.6-osm.144
        double schritt = e.Delta > 0 ? 1.1 : 1 / 1.1; // 8.8.6-osm.144
        if (!nurY) _ppmX = Math.Clamp(_ppmX * schritt, PpmMin, PpmMax); // 8.8.6-osm.144
        if (!nurX) _ppm = Math.Clamp(_ppm * schritt, PpmMin, PpmMax); // 8.8.6-osm.144
        ZoomAnwenden(altX, altY, e.GetPosition(Scroll)); // 8.8.6-osm.144

        //double oldPPM = _ppm; // 8.8.6-osm.144

        //if (e.Delta > 0) // 8.8.6-osm.144
          //_ppm *= 1.1; // 8.8.6-osm.144
        //else // 8.8.6-osm.144
          //_ppm /= 1.1; // 8.8.6-osm.144

        //_ppm = Math.Clamp(_ppm, 0.1, 20.0); // 8.8.6-osm.144

        //Point mousePos = e.GetPosition(Scroll); // 8.8.6-osm.144

        //double oldOffset = Scroll.VerticalOffset; // 8.8.6-osm.144
        //double factor = _ppm / oldPPM; // 8.8.6-osm.144

        //double newOffset = // 8.8.6-osm.144
            //(mousePos.Y + oldOffset - TopOffset) * factor // 8.8.6-osm.144
            //+ TopOffset // 8.8.6-osm.144
            //- mousePos.Y; // 8.8.6-osm.144

        //Scroll.ScrollToVerticalOffset(newOffset); // 8.8.6-osm.144

        //double oldHOffset = Scroll.HorizontalOffset; // 8.8.6-osm.144

        //double newHOffset = // 8.8.6-osm.144
            //(mousePos.X + oldHOffset - LeftOffset) * factor // 8.8.6-osm.144
            //+ LeftOffset // 8.8.6-osm.144
            //- mousePos.X; // 8.8.6-osm.144

        //Scroll.ScrollToHorizontalOffset(newHOffset); // 8.8.6-osm.144

        //// Neu zeichnen // 8.8.6-osm.144
        //RenderBildfahrplan(fullPlan: ChkFullPlan.IsChecked == true); // 8.8.6-osm.144
      }
    }

    //protected override void OnPreviewMouseDown(MouseButtonEventArgs e)
    //{
    //  base.OnPreviewMouseDown(e);

    //  if (e.MiddleButton == MouseButtonState.Pressed ||
    //      e.RightButton == MouseButtonState.Pressed)
    //  {
    //    _isPanning = true;
    //    _lastPanPoint = e.GetPosition(this);
    //    Cursor = Cursors.Hand;
    //    CaptureMouse();
    //  }
    //}

    //protected override void OnPreviewMouseMove(MouseEventArgs e)
    //{
    //  base.OnPreviewMouseMove(e);

    //  if (_isPanning)
    //  {
    //    var pos = e.GetPosition(this);
    //    var delta = pos - _lastPanPoint;

    //    PanTransform.X += delta.X;
    //    PanTransform.Y += delta.Y;

    //    _lastPanPoint = pos;
    //  }
    //}

    //protected override void OnPreviewMouseUp(MouseButtonEventArgs e)
    //{
    //  base.OnPreviewMouseUp(e);

    //  if (_isPanning)
    //  {
    //    _isPanning = false;
    //    Cursor = Cursors.Arrow;
    //    ReleaseMouseCapture();
    //  }
    //}

    //private void RootGrid_MouseDown(object sender, MouseButtonEventArgs e)
    //{
    //  if (e.RightButton == MouseButtonState.Pressed)
    //  {
    //    _isPanning = true;
    //    _lastPanPoint = e.GetPosition(this);
    //    RootGrid.CaptureMouse();
    //  }
    //}

    //private void RootGrid_MouseMove(object sender, MouseEventArgs e)
    //{
    //  if (_isPanning)
    //  {
    //    Point pos = e.GetPosition(this);

    //    double dx = pos.X - _lastPanPoint.X;
    //    double dy = pos.Y - _lastPanPoint.Y;

    //    Scroll.ScrollToHorizontalOffset(Scroll.HorizontalOffset - dx);
    //    Scroll.ScrollToVerticalOffset(Scroll.VerticalOffset - dy);

    //    _lastPanPoint = pos;
    //  }
    //}

    //private void RootGrid_MouseUp(object sender, MouseButtonEventArgs e)
    //{
    //  if (_isPanning)
    //  {
    //    _isPanning = false;
    //    RootGrid.ReleaseMouseCapture();
    //  }
    //}


  }
}

// ---------------------------------------------------------
// alter Stand vor 8.8.6-osm.136 (Zeitlinien, Stationsnamen)
// ---------------------------------------------------------
//    private void DrawTimeGrid()
//    {
//      DateTime t = _displayStartTime;

//      while (t <= _displayEndTime)
//      {
//        double minutes = (t - _displayStartTime).TotalMinutes;
//        double y = TopOffset + minutes * PxPerMinuteY * _ppm;

//        var line = new Line
//        {
//          X1 = 0,
//          X2 = PlanCanvas.Width,
//          Y1 = y,
//          Y2 = y,
//          Stroke = Brushes.DarkGray,
//          StrokeThickness = 2.0,
//          StrokeDashArray = new DoubleCollection { 4, 4 },
//          ToolTip = $"Datum/Uhrzeit: {t.ToString()}",
//          Cursor = Cursors.Hand
//        };

//        PlanCanvas.Children.Add(line);

//        var tb = new TextBlock
//        {
//          Text = t.ToString("HH:mm"),
//          Foreground = Brushes.White,
//          FontSize = 14,
//          FontWeight = FontWeights.Bold
//        };

//        Canvas.SetLeft(tb, 5);
//        Canvas.SetTop(tb, y - 10);

//        PlanCanvas.Children.Add(tb);

//        t = t.AddMinutes(15);
//      }
//    }
//    private void DrawStationLabels(List<StationPoint> stations)
//    {
//      foreach (var p in stations)
//      {
//        if (p.X < 0)
//          continue;

//        double y = 40; // TopOffset + p.Time.TotalMinutes * _ppm;

//        var tb = new TextBlock
//        {
//          Text = p.Name,
//          Foreground = Brushes.White,
//          FontSize = 14,
//          FontWeight = FontWeights.Bold,
//          RenderTransformOrigin = new Point(0.5, 0.5)
//        };

//        tb.RenderTransform = new RotateTransform(-45);

//        //Kontextmenü hinzufügen
//        var cm = new ContextMenu();

//        var mi = new MenuItem
//        {
//          Header = "Gleisbelegung anzeigen",
//          Tag = p.Name   // Station mitgeben
//        };
//        mi.Click += StationContextMenu_Click;

//        cm.Items.Add(mi);
//        tb.ContextMenu = cm;

//        Canvas.SetLeft(tb, p.X - 6);
//        Canvas.SetTop(tb, y - 6);

//        PlanCanvas.Children.Add(tb);
//      }
//    }
