// BildfahrplanControl.Gleisbild.cs - Version: 8.8.6-osm.159 (2026-12-16) - Bahnhofskasten mit Gleisbelegung so breit wie vom ersten bis zum letzten Gleis
// BildfahrplanControl.Gleisbild.cs - Version: 8.8.6-osm.158 (2026-12-16) - Bahnhofskaesten gleich gross (20 px) an der Stationsspalte, Tooltip nur Name und Hinweis
// BildfahrplanControl.Gleisbild.cs - Version: 8.8.6-osm.157 (2026-12-16) - statt Spurplan Bahnhofskaesten auf der Gleisschemalinie (Klick zeigt den Bahnhof im Routegraph)
// BildfahrplanControl.Gleisbild.cs - Version: 8.8.6-osm.156 (2026-12-16) - Spurplan aus der Topologie, grosse Bahnhoefe als Rechteck mit Klick in den Routegraph
// BildfahrplanControl.Gleisbild.cs - Version: 8.8.6-osm.155 (2026-12-16) - Gleisbild als Spurplan: feste Spuren, Schraegen an Weichen, Hoehe nach Spuren, +-40 m
// BildfahrplanControl.Gleisbild.cs - Version: 8.8.6-osm.154 (2026-12-16) - Stufe 3: Gleisbild-Band zeichnen (Weg, Nachbargleise, Abzweige), neu zeichnen nach der Berechnung
// BildfahrplanControl.Gleisbild.cs - Version: 8.8.6-osm.153 (2026-12-16) - Signale eines Fahrplaneintrags als Alternativen, Log mit Streckenkm
// BildfahrplanControl.Gleisbild.cs - Version: 8.8.6-osm.152 (2026-12-16) - Fahrplandatei ueber den geladenen Fahrplan bestimmen (FullPath war leer)
// BildfahrplanControl.Gleisbild.cs - Version: 8.8.6-osm.151 (2026-12-16) - neu: Gleisbild-Band Stufe 1+2: Weg des Bezugszugs im Streckennetz bestimmen und Gleise begradigen (zunaechst nur Auswertung im Log)
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Controls; // 8.8.6-osm.154
using System.Windows.Media; // 8.8.6-osm.154
using ZusiCLIProject.Routegraph2;
using ZusiKlassenLib;
using ZusiKlassenLib.Fahrplan;

namespace ZusiStart.Controls
{
  // Gleisbild-Band (begradigter Routegraph) im Bildfahrplan // 8.8.6-osm.151
  // Stufe 1+2: Streckennetz des Fahrplans laden (Routegraph-Cache), Weg des Bezugszugs von Fahrplansignal zu Fahrplansignal suchen, // 8.8.6-osm.151
  // Gleise daneben auf den Weg projizieren. Ergebnis zunaechst nur im Log; gezeichnet wird in Stufe 3. // 8.8.6-osm.151
  public partial class BildfahrplanControl // 8.8.6-osm.151
  {
    private static readonly object _gbSperre = new object(); // 8.8.6-osm.151
    private static string _gbNetzFpn; // Fahrplan, zu dem _gbNetz geladen ist (nur eines behalten, Speicher) // 8.8.6-osm.151
    private static Streckennetz _gbNetz; // 8.8.6-osm.151

    private string _gbSchluessel; // Fahrplan + Zug des berechneten Gleisbilds // 8.8.6-osm.151
    private BegradigterWeg _gbWeg; // Ergebnis fuer Stufe 3 (Zeichnen) // 8.8.6-osm.151
    private string _gbStatus; // Hinweis im Band, solange kein Gleisbild da ist // 8.8.6-osm.154
    //private const double GbZeile = 90; // Hoehe des Bands (Pixel) // 8.8.6-osm.154 // 8.8.6-osm.155
    //private const double GbSeitlich = 30; // m links/rechts des Weges, die im Band Platz haben // 8.8.6-osm.154 // 8.8.6-osm.155
    private const double GbSeitlich = 40; // m links/rechts der Strecke, die im Band Platz haben // 8.8.6-osm.155
    //private double GbPlatz => E.GleisbildZeigen ? GbZeile : 0; // 8.8.6-osm.154 // 8.8.6-osm.155
    //private double GbPlatz => E.GleisbildZeigen ? GbHoehe : 0; // Hoehe nach Anzahl der Spuren // 8.8.6-osm.155 // 8.8.6-osm.157
    private double GbPlatz => E.GleisbildZeigen && !_gsZeigen ? GbKastenZeile : 0; // Bahnhofskaesten liegen auf der Gleisschemalinie, sonst eigene Zeile // 8.8.6-osm.157

    // beim Zeichnen des Bildfahrplans: Gleisbild im Hintergrund berechnen (einmal je Zug) // 8.8.6-osm.151
    private void GleisbildAnstossen(Zug zug, List<StationPoint> stations) // 8.8.6-osm.151
    {
      if (!E.GleisbildZeigen || zug == null) // 8.8.6-osm.151
        return; // 8.8.6-osm.151
      //string fpn = null; // 8.8.6-osm.151 // 8.8.6-osm.152
      //try { fpn = zug.FahrplanDatei?.FullPath; } catch { } // 8.8.6-osm.151 // 8.8.6-osm.152
      string fpn = FahrplanDateiVon(zug); // FullPath ist bei geladenen Zuegen leer // 8.8.6-osm.152
      if (string.IsNullOrEmpty(fpn) || !System.IO.File.Exists(fpn)) // 8.8.6-osm.151
      {
        _log.Info($"Bildfahrplan Gleisbild: Fahrplandatei von {ZugAnzeigeName(zug)} nicht gefunden ({fpn})"); // 8.8.6-osm.151
        _gbWeg = null; // 8.8.6-osm.154
        _gbSchluessel = null; // 8.8.6-osm.154
        _gbStatus = "Gleisbild: Fahrplandatei nicht gefunden"; // 8.8.6-osm.154
        return; // 8.8.6-osm.151
      }
      string zugName = ZugAnzeigeName(zug); // 8.8.6-osm.151
      string schluessel = fpn + "|" + zugName; // 8.8.6-osm.151
      if (schluessel == _gbSchluessel) // 8.8.6-osm.151
        return; // schon berechnet oder in Arbeit // 8.8.6-osm.151
      _gbSchluessel = schluessel; // 8.8.6-osm.151
      _gbWeg = null; // 8.8.6-osm.151
      _gbStatus = "Gleisbild wird berechnet ..."; // 8.8.6-osm.154

      // Fahrplansignale in Fahrplanreihenfolge // 8.8.6-osm.151
      //var anker = new List<(string, string)>(); // 8.8.6-osm.151 // 8.8.6-osm.153
      var anker = new List<IReadOnlyList<(string, string)>>(); // je Eintrag alle Signale = Alternativen (z. B. Gleis 2 oder 3) // 8.8.6-osm.153
      foreach (var e in zug.FahrplanEintraege) // 8.8.6-osm.151
      {
        if (e.FahrplanSignalEintraege == null) // 8.8.6-osm.151
          continue; // 8.8.6-osm.151
        var gruppe = new List<(string, string)>(); // 8.8.6-osm.153
        foreach (var s in e.FahrplanSignalEintraege) // 8.8.6-osm.151
          if (!string.IsNullOrWhiteSpace(s?.FahrplanSignal)) // 8.8.6-osm.151
            //anker.Add((e.Bestrst, s.FahrplanSignal)); // 8.8.6-osm.151 // 8.8.6-osm.153
            gruppe.Add((e.Bestrst, s.FahrplanSignal)); // 8.8.6-osm.153
        if (gruppe.Count > 0) // 8.8.6-osm.153
          anker.Add(gruppe); // 8.8.6-osm.153
      }
      var stationKm = (_kmModus ? stations : new List<StationPoint>()).Select(st => (st.Name, st.Strecke)).ToList(); // zum Vergleich im Log // 8.8.6-osm.151

      Task.Run(() => // 8.8.6-osm.151
      {
        try // 8.8.6-osm.151
        {
          var sw = System.Diagnostics.Stopwatch.StartNew(); // 8.8.6-osm.151
          var netz = HoleNetz(fpn); // 8.8.6-osm.151
          long msNetz = sw.ElapsedMilliseconds; // 8.8.6-osm.151
          //if (netz == null) // 8.8.6-osm.151 // 8.8.6-osm.154
          //  return; // 8.8.6-osm.151 // 8.8.6-osm.154
          //var weg = Begradigung.Ermittle(netz, anker); // 8.8.6-osm.151 // 8.8.6-osm.154
          //SchreibeGleisbildLog(zugName, weg, anker.Count, stationKm, msNetz); // 8.8.6-osm.151 // 8.8.6-osm.154
          BegradigterWeg weg = null; // 8.8.6-osm.154
          string status = "Gleisbild: Streckennetz des Fahrplans nicht geladen"; // 8.8.6-osm.154
          if (netz != null) // 8.8.6-osm.154
          {
            weg = Begradigung.Ermittle(netz, anker, GbSeitlich); // 8.8.6-osm.154
            if (weg.Weg.Count >= 2) // 8.8.6-osm.156
              //Begradigung.BaueSpurplan(weg, GbMaxGleise); // Abschnitte, Spuren, grosse Bahnhoefe // 8.8.6-osm.156 // 8.8.6-osm.157
              Begradigung.BaueSpurplan(weg, int.MaxValue); // nur Abschnitte (fuer die Gleiszahl), keine Rechtecke // 8.8.6-osm.157
            _log.Info($"Bildfahrplan Gleisbild: Spurplan {weg.Abschnitte.Count} Abschnitte ({weg.Abschnitte.Count(x => x.Verbindung)} Verbindungsstuecke), {weg.SpurAnzahl} Spuren, Bahnhofsrechtecke: {string.Join(", ", weg.Bahnhoefe.Select(x => $"{x.Name} ({x.Gleise} Gleise)"))}; {weg.MsSpurplan} ms"); // 8.8.6-osm.156
            SchreibeGleisbildLog(zugName, weg, anker.Count, stationKm, msNetz); // 8.8.6-osm.154
            status = weg.Weg.Count < 2 ? "Gleisbild: kein Weg des Zuges im Streckennetz gefunden" : null; // 8.8.6-osm.154
            if (weg.Weg.Count < 2) // 8.8.6-osm.154
              weg = null; // 8.8.6-osm.154
          }
          Dispatcher.BeginInvoke(new Action(() => // 8.8.6-osm.151
          {
            if (_gbSchluessel != schluessel) // 8.8.6-osm.154
              return; // inzwischen anderer Zug // 8.8.6-osm.154
            _gbWeg = weg; // 8.8.6-osm.151
            _gbStatus = status; // 8.8.6-osm.154
            //_gbZeileVonSpur = weg == null ? null : BestimmeSpuren(weg); // 8.8.6-osm.155 // 8.8.6-osm.157
            _gbBahnhoefe = weg == null ? null : Begradigung.Bahnhofsbereiche(weg); // 8.8.6-osm.157
            RenderBildfahrplan(fullPlan: ChkFullPlan.IsChecked == true); // Band mit dem Ergebnis neu zeichnen // 8.8.6-osm.154
          }));
        }
        catch (Exception ex) // 8.8.6-osm.151
        {
          _log.Error($"Bildfahrplan Gleisbild: {ex}"); // 8.8.6-osm.151
          Dispatcher.BeginInvoke(new Action(() => { if (_gbSchluessel == schluessel) _gbStatus = "Gleisbild: Fehler bei der Berechnung (siehe Log)"; })); // 8.8.6-osm.154
        }
      });
    }

    //// Band ueber der Gleisschemalinie: Weg als Gerade in der Mitte, Nachbargleise nach seitlichem Abstand (oben = links in Fahrtrichtung), // 8.8.6-osm.154 // 8.8.6-osm.155
    //// Abzweige als kurze Stummel. Entlang der Strecke zwischen den Halten (letztes Fahrplansignal je Station) an die Stationsspalten angepasst. // 8.8.6-osm.154 // 8.8.6-osm.155
    //private void ZeichneGleisbild(List<StationPoint> stations) // 8.8.6-osm.154 // 8.8.6-osm.155
    //{ // 8.8.6-osm.155
    //  if (!E.GleisbildZeigen || stations.Count < 2) // 8.8.6-osm.154 // 8.8.6-osm.155
    //    return; // 8.8.6-osm.154 // 8.8.6-osm.155
    //  double top = TopOffset - (_kmModus ? KmZeile : 0) - GsPlatz - GbZeile; // 8.8.6-osm.154 // 8.8.6-osm.155
    //  double yMitte = top + GbZeile / 2; // 8.8.6-osm.154 // 8.8.6-osm.155
    //  double pxProM = (GbZeile / 2 - 4) / GbSeitlich; // 8.8.6-osm.154 // 8.8.6-osm.155
    //  double xMin = stations.Min(st => st.X), xMax = stations.Max(st => st.X); // 8.8.6-osm.154 // 8.8.6-osm.155
    //  Brush farbe = BildfahrplanEinstellungen.ZuPinsel(E.Gleisschemalinie?.Farbe ?? "#FF8040", Colors.Orange); // 8.8.6-osm.154 // 8.8.6-osm.155
    //  var weg = _gbWeg; // 8.8.6-osm.154 // 8.8.6-osm.155

    //  // Stuetzpunkte Lage auf dem Weg -> x der Station // 8.8.6-osm.154 // 8.8.6-osm.155
    //  var stuetz = new List<(double S, double X)>(); // 8.8.6-osm.154 // 8.8.6-osm.155
    //  if (weg != null) // 8.8.6-osm.154 // 8.8.6-osm.155
    //    foreach (var st in stations.OrderBy(st => st.X)) // 8.8.6-osm.154 // 8.8.6-osm.155
    //    { // 8.8.6-osm.155
    //      var a = weg.Anker.LastOrDefault(an => an.Betriebsstelle == st.Name && !double.IsNaN(an.S)); // 8.8.6-osm.154 // 8.8.6-osm.155
    //      if (a != null && (stuetz.Count == 0 || (a.S > stuetz[^1].S && st.X > stuetz[^1].X))) // 8.8.6-osm.154 // 8.8.6-osm.155
    //        stuetz.Add((a.S, st.X)); // 8.8.6-osm.154 // 8.8.6-osm.155
    //    } // 8.8.6-osm.155
    //  if (weg == null || stuetz.Count < 2) // 8.8.6-osm.154 // 8.8.6-osm.155
    //  { // 8.8.6-osm.155
    //    var hinweis = new TextBlock { Text = _gbStatus ?? "Gleisbild: Stationen nicht auf dem Weg des Zuges gefunden", Foreground = Textfarbe, FontSize = 11, Opacity = 0.7 }; // 8.8.6-osm.154 // 8.8.6-osm.155
    //    Canvas.SetLeft(hinweis, xMin); // 8.8.6-osm.154 // 8.8.6-osm.155
    //    Canvas.SetTop(hinweis, yMitte - 8); // 8.8.6-osm.154 // 8.8.6-osm.155
    //    PlanCanvas.Children.Add(hinweis); // 8.8.6-osm.154 // 8.8.6-osm.155
    //    return; // 8.8.6-osm.154 // 8.8.6-osm.155
    //  } // 8.8.6-osm.155

    //  double XvonS(double s) // stueckweise linear, ausserhalb mit der Steigung des Randabschnitts // 8.8.6-osm.154 // 8.8.6-osm.155
    //  { // 8.8.6-osm.155
    //    int i = 1; // 8.8.6-osm.154 // 8.8.6-osm.155
    //    while (i < stuetz.Count - 1 && s > stuetz[i].S) // 8.8.6-osm.154 // 8.8.6-osm.155
    //      i++; // 8.8.6-osm.154 // 8.8.6-osm.155
    //    var (s0, x0) = stuetz[i - 1]; // 8.8.6-osm.154 // 8.8.6-osm.155
    //    var (s1, x1) = stuetz[i]; // 8.8.6-osm.154 // 8.8.6-osm.155
    //    return x0 + (s - s0) * (x1 - x0) / (s1 - s0); // 8.8.6-osm.154 // 8.8.6-osm.155
    //  } // 8.8.6-osm.155
    //  double YvonD(double d) => yMitte - Math.Max(-GbSeitlich, Math.Min(GbSeitlich, d)) * pxProM; // 8.8.6-osm.154 // 8.8.6-osm.155
    //  bool Sichtbar(double x1, double x2) => Math.Min(x1, x2) >= xMin - 2 && Math.Max(x1, x2) <= xMax + 2; // 8.8.6-osm.154 // 8.8.6-osm.155

    //  // Nachbargleise und Abzweige in einer Geometrie (schnell, auch beim Export) // 8.8.6-osm.154 // 8.8.6-osm.155
    //  var geo = new StreamGeometry(); // 8.8.6-osm.154 // 8.8.6-osm.155
    //  int nGleise = 0, nAbzweige = 0; // 8.8.6-osm.154 // 8.8.6-osm.155
    //  using (var ctx = geo.Open()) // 8.8.6-osm.154 // 8.8.6-osm.155
    //  { // 8.8.6-osm.155
    //    foreach (var e in weg.Elemente) // 8.8.6-osm.154 // 8.8.6-osm.155
    //    { // 8.8.6-osm.155
    //      if (e.Art != BegradigtArt.Nah) // 8.8.6-osm.154 // 8.8.6-osm.155
    //        continue; // 8.8.6-osm.154 // 8.8.6-osm.155
    //      double x1 = XvonS(e.S1), x2 = XvonS(e.S2); // 8.8.6-osm.154 // 8.8.6-osm.155
    //      if (!Sichtbar(x1, x2)) // 8.8.6-osm.154 // 8.8.6-osm.155
    //        continue; // 8.8.6-osm.154 // 8.8.6-osm.155
    //      ctx.BeginFigure(new System.Windows.Point(x1, YvonD(e.D1)), false, false); // 8.8.6-osm.154 // 8.8.6-osm.155
    //      ctx.LineTo(new System.Windows.Point(x2, YvonD(e.D2)), true, false); // 8.8.6-osm.154 // 8.8.6-osm.155
    //      nGleise++; // 8.8.6-osm.154 // 8.8.6-osm.155
    //    } // 8.8.6-osm.155
    //    var gezeichnet = new HashSet<(int, int, int)>(); // 8.8.6-osm.154 // 8.8.6-osm.155
    //    foreach (var ab in weg.Abzweige) // 8.8.6-osm.154 // 8.8.6-osm.155
    //    { // 8.8.6-osm.155
    //      double x = XvonS(ab.S); // 8.8.6-osm.154 // 8.8.6-osm.155
    //      if (!Sichtbar(x, x) || !gezeichnet.Add(((int)Math.Round(x / 4), ab.Seite, ab.Richtung))) // 8.8.6-osm.154 // 8.8.6-osm.155
    //        continue; // mehrere Elemente desselben Abzweigs nur einmal // 8.8.6-osm.154 // 8.8.6-osm.155
    //      double y = YvonD(ab.D); // 8.8.6-osm.154 // 8.8.6-osm.155
    //      double ende = Math.Max(top + 1, Math.Min(top + GbZeile - 1, y - ab.Seite * 7)); // 8.8.6-osm.154 // 8.8.6-osm.155
    //      ctx.BeginFigure(new System.Windows.Point(x, y), false, false); // 8.8.6-osm.154 // 8.8.6-osm.155
    //      ctx.LineTo(new System.Windows.Point(x + ab.Richtung * 7, ende), true, false); // 8.8.6-osm.154 // 8.8.6-osm.155
    //      nAbzweige++; // 8.8.6-osm.154 // 8.8.6-osm.155
    //    } // 8.8.6-osm.155
    //  } // 8.8.6-osm.155
    //  geo.Freeze(); // 8.8.6-osm.154 // 8.8.6-osm.155
    //  PlanCanvas.Children.Add(new System.Windows.Shapes.Path { Data = geo, Stroke = farbe, StrokeThickness = 1, IsHitTestVisible = false }); // 8.8.6-osm.154 // 8.8.6-osm.155

    //  // Weg des Zuges = Gerade in der Mitte // 8.8.6-osm.154 // 8.8.6-osm.155
    //  double wx1 = Math.Max(xMin, XvonS(0)), wx2 = Math.Min(xMax, XvonS(weg.Laenge)); // 8.8.6-osm.154 // 8.8.6-osm.155
    //  if (wx2 > wx1) // 8.8.6-osm.154 // 8.8.6-osm.155
    //    PlanCanvas.Children.Add(new System.Windows.Shapes.Line { X1 = wx1, X2 = wx2, Y1 = yMitte, Y2 = yMitte, Stroke = farbe, StrokeThickness = Math.Max(2, E.Gleisschemalinie?.Breite ?? 2), IsHitTestVisible = false }); // 8.8.6-osm.154 // 8.8.6-osm.155

    //  // Tooltip fuer das ganze Band // 8.8.6-osm.154 // 8.8.6-osm.155
    //  var flaeche = new System.Windows.Shapes.Rectangle { Width = Math.Max(1, xMax - xMin), Height = GbZeile, Fill = Brushes.Transparent, // 8.8.6-osm.154 // 8.8.6-osm.155
    //    ToolTip = $"Gleisbild (begradigter Routegraph)\nWeg des Zuges {weg.Laenge / 1000:0.0} km als Gerade in der Mitte, " + // 8.8.6-osm.154 // 8.8.6-osm.155
    //              $"Nachbargleise bis {GbSeitlich:0} m daneben (oben = links in Fahrtrichtung), Abzweige als kurze Striche.\n" + // 8.8.6-osm.154 // 8.8.6-osm.155
    //              $"{nGleise} Gleiselemente, {nAbzweige} Abzweige" }; // 8.8.6-osm.154 // 8.8.6-osm.155
    //  Canvas.SetLeft(flaeche, xMin); // 8.8.6-osm.154 // 8.8.6-osm.155
    //  Canvas.SetTop(flaeche, top); // 8.8.6-osm.154 // 8.8.6-osm.155
    //  PlanCanvas.Children.Add(flaeche); // 8.8.6-osm.154 // 8.8.6-osm.155
    //} // 8.8.6-osm.155

    // 8.8.6-osm.155: Gleisbild als Spurplan. Jedes Gleis liegt auf einer festen Spur (seitlicher Abstand gerundet auf Spurbreite), // 8.8.6-osm.155
    // nur belegte Spuren werden gezeichnet (oben = links in Fahrtrichtung). Wechselt ein Element die Spur (Weiche, Gleisverbindung), // 8.8.6-osm.155
    // wird es als Schraege gezeichnet. Der Weg des Zuges ist dicker, Abzweige sind kurze Stummel. // 8.8.6-osm.155
    private const double GbSpurbreite = 4.5; // m je Spur // 8.8.6-osm.155
    private const double GbZeilenHoehe = 10; // Pixel je Spur // 8.8.6-osm.155
    //private Dictionary<int, int> _gbZeileVonSpur; // belegte Spur -> Zeile im Band (0 = oben) // 8.8.6-osm.155 // 8.8.6-osm.157
    private static int GbSpur(double d) => (int)Math.Round(d / GbSpurbreite); // 8.8.6-osm.155

    // belegte Spuren bestimmen (nach der Berechnung, vor dem Zeichnen) // 8.8.6-osm.155
    private static Dictionary<int, int> BestimmeSpuren(BegradigterWeg weg) // 8.8.6-osm.155
    {
      var spuren = new SortedSet<int>(); // 8.8.6-osm.155
      foreach (var e in weg.Elemente) // 8.8.6-osm.155
      {
        spuren.Add(GbSpur(e.D1)); // 8.8.6-osm.155
        spuren.Add(GbSpur(e.D2)); // 8.8.6-osm.155
      }
      var map = new Dictionary<int, int>(); // 8.8.6-osm.155
      int zeile = 0; // 8.8.6-osm.155
      foreach (int sp in spuren.Reverse()) // links (positiv) oben // 8.8.6-osm.155
        map[sp] = zeile++; // 8.8.6-osm.155
      return map; // 8.8.6-osm.155
    }

    //private double GbHoehe => _gbWeg != null && _gbZeileVonSpur != null && _gbZeileVonSpur.Count > 0 ? _gbZeileVonSpur.Count * GbZeilenHoehe + 10 : 24; // 8.8.6-osm.155 // 8.8.6-osm.156

    //private void ZeichneGleisbild(List<StationPoint> stations) // 8.8.6-osm.155 // 8.8.6-osm.156
    //{ // 8.8.6-osm.156
    //  if (!E.GleisbildZeigen || stations.Count < 2) // 8.8.6-osm.155 // 8.8.6-osm.156
    //    return; // 8.8.6-osm.155 // 8.8.6-osm.156
    //  double hoehe = GbHoehe; // 8.8.6-osm.155 // 8.8.6-osm.156
    //  double top = TopOffset - (_kmModus ? KmZeile : 0) - GsPlatz - hoehe; // 8.8.6-osm.155 // 8.8.6-osm.156
    //  double xMin = stations.Min(st => st.X), xMax = stations.Max(st => st.X); // 8.8.6-osm.155 // 8.8.6-osm.156
    //  Brush farbe = BildfahrplanEinstellungen.ZuPinsel(E.Gleisschemalinie?.Farbe ?? "#FF8040", Colors.Orange); // 8.8.6-osm.155 // 8.8.6-osm.156
    //  var weg = _gbWeg; // 8.8.6-osm.155 // 8.8.6-osm.156
    //  var zeilen = _gbZeileVonSpur; // 8.8.6-osm.155 // 8.8.6-osm.156

    //  // Stuetzpunkte Lage auf dem Weg -> x der Station (letztes Fahrplansignal je Station) // 8.8.6-osm.155 // 8.8.6-osm.156
    //  var stuetz = new List<(double S, double X)>(); // 8.8.6-osm.155 // 8.8.6-osm.156
    //  if (weg != null) // 8.8.6-osm.155 // 8.8.6-osm.156
    //    foreach (var st in stations.OrderBy(st => st.X)) // 8.8.6-osm.155 // 8.8.6-osm.156
    //    { // 8.8.6-osm.156
    //      var a = weg.Anker.LastOrDefault(an => an.Betriebsstelle == st.Name && !double.IsNaN(an.S)); // 8.8.6-osm.155 // 8.8.6-osm.156
    //      if (a != null && (stuetz.Count == 0 || (a.S > stuetz[^1].S && st.X > stuetz[^1].X))) // 8.8.6-osm.155 // 8.8.6-osm.156
    //        stuetz.Add((a.S, st.X)); // 8.8.6-osm.155 // 8.8.6-osm.156
    //    } // 8.8.6-osm.156
    //  if (weg == null || zeilen == null || zeilen.Count == 0 || stuetz.Count < 2) // 8.8.6-osm.155 // 8.8.6-osm.156
    //  { // 8.8.6-osm.156
    //    var hinweis = new TextBlock { Text = _gbStatus ?? "Gleisbild: Stationen nicht auf dem Weg des Zuges gefunden", Foreground = Textfarbe, FontSize = 11, Opacity = 0.7 }; // 8.8.6-osm.155 // 8.8.6-osm.156
    //    Canvas.SetLeft(hinweis, xMin); // 8.8.6-osm.155 // 8.8.6-osm.156
    //    Canvas.SetTop(hinweis, top + 4); // 8.8.6-osm.155 // 8.8.6-osm.156
    //    PlanCanvas.Children.Add(hinweis); // 8.8.6-osm.155 // 8.8.6-osm.156
    //    return; // 8.8.6-osm.155 // 8.8.6-osm.156
    //  } // 8.8.6-osm.156

    //  double XvonS(double s) // stueckweise linear, ausserhalb mit der Steigung des Randabschnitts // 8.8.6-osm.155 // 8.8.6-osm.156
    //  { // 8.8.6-osm.156
    //    int i = 1; // 8.8.6-osm.155 // 8.8.6-osm.156
    //    while (i < stuetz.Count - 1 && s > stuetz[i].S) // 8.8.6-osm.155 // 8.8.6-osm.156
    //      i++; // 8.8.6-osm.155 // 8.8.6-osm.156
    //    var (s0, x0) = stuetz[i - 1]; // 8.8.6-osm.155 // 8.8.6-osm.156
    //    var (s1, x1) = stuetz[i]; // 8.8.6-osm.155 // 8.8.6-osm.156
    //    return x0 + (s - s0) * (x1 - x0) / (s1 - s0); // 8.8.6-osm.155 // 8.8.6-osm.156
    //  } // 8.8.6-osm.156
    //  double YvonD(double d) // Mitte der Zeile der Spur // 8.8.6-osm.155 // 8.8.6-osm.156
    //  { // 8.8.6-osm.156
    //    int sp = GbSpur(d); // 8.8.6-osm.155 // 8.8.6-osm.156
    //    if (!zeilen.TryGetValue(sp, out int z)) // 8.8.6-osm.155 // 8.8.6-osm.156
    //      z = zeilen.OrderBy(kv => Math.Abs(kv.Key - sp)).First().Value; // naechste belegte Spur // 8.8.6-osm.155 // 8.8.6-osm.156
    //    return top + 5 + z * GbZeilenHoehe + GbZeilenHoehe / 2; // 8.8.6-osm.155 // 8.8.6-osm.156
    //  } // 8.8.6-osm.156
    //  bool Sichtbar(double x1, double x2) => Math.Min(x1, x2) >= xMin - 2 && Math.Max(x1, x2) <= xMax + 2; // 8.8.6-osm.155 // 8.8.6-osm.156

    //  var geoGleise = new StreamGeometry(); // 8.8.6-osm.155 // 8.8.6-osm.156
    //  var geoWeg = new StreamGeometry(); // 8.8.6-osm.155 // 8.8.6-osm.156
    //  int nGleise = 0, nAbzweige = 0; // 8.8.6-osm.155 // 8.8.6-osm.156
    //  using (var ctxG = geoGleise.Open()) // 8.8.6-osm.155 // 8.8.6-osm.156
    //  using (var ctxW = geoWeg.Open()) // 8.8.6-osm.155 // 8.8.6-osm.156
    //  { // 8.8.6-osm.156
    //    foreach (var e in weg.Elemente) // 8.8.6-osm.155 // 8.8.6-osm.156
    //    { // 8.8.6-osm.156
    //      double x1 = XvonS(e.S1), x2 = XvonS(e.S2); // 8.8.6-osm.155 // 8.8.6-osm.156
    //      if (!Sichtbar(x1, x2)) // 8.8.6-osm.155 // 8.8.6-osm.156
    //        continue; // 8.8.6-osm.155 // 8.8.6-osm.156
    //      var ctx = e.Art == BegradigtArt.Weg ? ctxW : ctxG; // 8.8.6-osm.155 // 8.8.6-osm.156
    //      ctx.BeginFigure(new System.Windows.Point(x1, YvonD(e.D1)), false, false); // 8.8.6-osm.155 // 8.8.6-osm.156
    //      ctx.LineTo(new System.Windows.Point(x2, YvonD(e.D2)), true, false); // 8.8.6-osm.155 // 8.8.6-osm.156
    //      if (e.Art == BegradigtArt.Weg) // auch duenn, damit das Gleis unter dem Weg durchgeht // 8.8.6-osm.155 // 8.8.6-osm.156
    //      { // 8.8.6-osm.156
    //        ctxG.BeginFigure(new System.Windows.Point(x1, YvonD(e.D1)), false, false); // 8.8.6-osm.155 // 8.8.6-osm.156
    //        ctxG.LineTo(new System.Windows.Point(x2, YvonD(e.D2)), true, false); // 8.8.6-osm.155 // 8.8.6-osm.156
    //      } // 8.8.6-osm.156
    //      nGleise++; // 8.8.6-osm.155 // 8.8.6-osm.156
    //    } // 8.8.6-osm.156
    //    var gezeichnet = new HashSet<(int, int, int)>(); // 8.8.6-osm.155 // 8.8.6-osm.156
    //    foreach (var ab in weg.Abzweige) // 8.8.6-osm.155 // 8.8.6-osm.156
    //    { // 8.8.6-osm.156
    //      double x = XvonS(ab.S); // 8.8.6-osm.155 // 8.8.6-osm.156
    //      if (!Sichtbar(x, x) || !gezeichnet.Add(((int)Math.Round(x / 4), ab.Seite, ab.Richtung))) // 8.8.6-osm.155 // 8.8.6-osm.156
    //        continue; // mehrere Elemente desselben Abzweigs nur einmal // 8.8.6-osm.155 // 8.8.6-osm.156
    //      double y = YvonD(ab.D); // 8.8.6-osm.155 // 8.8.6-osm.156
    //      double ende = Math.Max(top + 1, Math.Min(top + hoehe - 1, y - ab.Seite * 7)); // 8.8.6-osm.155 // 8.8.6-osm.156
    //      ctxG.BeginFigure(new System.Windows.Point(x, y), false, false); // 8.8.6-osm.155 // 8.8.6-osm.156
    //      ctxG.LineTo(new System.Windows.Point(x + ab.Richtung * 7, ende), true, false); // 8.8.6-osm.155 // 8.8.6-osm.156
    //      nAbzweige++; // 8.8.6-osm.155 // 8.8.6-osm.156
    //    } // 8.8.6-osm.156
    //  } // 8.8.6-osm.156
    //  geoGleise.Freeze(); // 8.8.6-osm.155 // 8.8.6-osm.156
    //  geoWeg.Freeze(); // 8.8.6-osm.155 // 8.8.6-osm.156
    //  PlanCanvas.Children.Add(new System.Windows.Shapes.Path { Data = geoGleise, Stroke = farbe, StrokeThickness = 1, IsHitTestVisible = false }); // 8.8.6-osm.155 // 8.8.6-osm.156
    //  PlanCanvas.Children.Add(new System.Windows.Shapes.Path { Data = geoWeg, Stroke = farbe, StrokeThickness = Math.Max(2.5, E.Gleisschemalinie?.Breite ?? 2), // 8.8.6-osm.155 // 8.8.6-osm.156
    //    StrokeLineJoin = PenLineJoin.Round, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, IsHitTestVisible = false }); // 8.8.6-osm.155 // 8.8.6-osm.156

    //  var flaeche = new System.Windows.Shapes.Rectangle { Width = Math.Max(1, xMax - xMin), Height = hoehe, Fill = Brushes.Transparent, // 8.8.6-osm.155 // 8.8.6-osm.156
    //    ToolTip = $"Gleisbild (Spurplan aus dem Routegraph)\nDicke Linie = Weg des Zuges ({weg.Laenge / 1000:0.0} km), oben = links in Fahrtrichtung, " + // 8.8.6-osm.155 // 8.8.6-osm.156
    //              $"Gleise bis {GbSeitlich:0} m neben der Strecke, Abzweige als kurze Striche.\n" + // 8.8.6-osm.155 // 8.8.6-osm.156
    //              $"{zeilen.Count} Spuren, {nGleise} Gleiselemente, {nAbzweige} Abzweige" }; // 8.8.6-osm.155 // 8.8.6-osm.156
    //  Canvas.SetLeft(flaeche, xMin); // 8.8.6-osm.155 // 8.8.6-osm.156
    //  Canvas.SetTop(flaeche, top); // 8.8.6-osm.155 // 8.8.6-osm.156
    //  PlanCanvas.Children.Add(flaeche); // 8.8.6-osm.155 // 8.8.6-osm.156
    //} // 8.8.6-osm.156

    //// 8.8.6-osm.156: Spurplan aus der Topologie (Begradigung.BaueSpurplan): jeder Gleisabschnitt eine waagerechte Linie auf seiner Spur, // 8.8.6-osm.156 // 8.8.6-osm.157
    //// Weichen als kurze Schraegen, Gleise, die den Bereich verlassen, als Stummel. Bahnhoefe mit mehr als GbMaxGleise Gleisen nur als // 8.8.6-osm.156 // 8.8.6-osm.157
    //// Rechteck; ein Klick darauf zeigt den Bahnhof im Routegraph. // 8.8.6-osm.156 // 8.8.6-osm.157
    //private const int GbMaxGleise = 4; // 8.8.6-osm.156 // 8.8.6-osm.157
    //private double GbHoehe => _gbWeg != null && _gbWeg.SpurAnzahl > 0 ? Math.Max(_gbWeg.SpurAnzahl, 2) * GbZeilenHoehe + 10 : 24; // 8.8.6-osm.156 // 8.8.6-osm.157

    //private void ZeichneGleisbild(List<StationPoint> stations) // 8.8.6-osm.156 // 8.8.6-osm.157
    //{ // 8.8.6-osm.157
    //  if (!E.GleisbildZeigen || stations.Count < 2) // 8.8.6-osm.156 // 8.8.6-osm.157
    //    return; // 8.8.6-osm.156 // 8.8.6-osm.157
    //  double hoehe = GbHoehe; // 8.8.6-osm.156 // 8.8.6-osm.157
    //  double top = TopOffset - (_kmModus ? KmZeile : 0) - GsPlatz - hoehe; // 8.8.6-osm.156 // 8.8.6-osm.157
    //  double xMin = stations.Min(st => st.X), xMax = stations.Max(st => st.X); // 8.8.6-osm.156 // 8.8.6-osm.157
    //  var farbe = BildfahrplanEinstellungen.ZuPinsel(E.Gleisschemalinie?.Farbe ?? "#FF8040", Colors.Orange); // 8.8.6-osm.156 // 8.8.6-osm.157
    //  var weg = _gbWeg; // 8.8.6-osm.156 // 8.8.6-osm.157

    //  var stuetz = new List<(double S, double X)>(); // Lage auf dem Weg -> x der Station (letztes Fahrplansignal) // 8.8.6-osm.156 // 8.8.6-osm.157
    //  if (weg != null) // 8.8.6-osm.156 // 8.8.6-osm.157
    //    foreach (var st in stations.OrderBy(st => st.X)) // 8.8.6-osm.156 // 8.8.6-osm.157
    //    { // 8.8.6-osm.157
    //      var a = weg.Anker.LastOrDefault(an => an.Betriebsstelle == st.Name && !double.IsNaN(an.S)); // 8.8.6-osm.156 // 8.8.6-osm.157
    //      if (a != null && (stuetz.Count == 0 || (a.S > stuetz[^1].S && st.X > stuetz[^1].X))) // 8.8.6-osm.156 // 8.8.6-osm.157
    //        stuetz.Add((a.S, st.X)); // 8.8.6-osm.156 // 8.8.6-osm.157
    //    } // 8.8.6-osm.157
    //  if (weg == null || weg.SpurAnzahl == 0 || stuetz.Count < 2) // 8.8.6-osm.156 // 8.8.6-osm.157
    //  { // 8.8.6-osm.157
    //    var hinweis = new TextBlock { Text = _gbStatus ?? "Gleisbild: Stationen nicht auf dem Weg des Zuges gefunden", Foreground = Textfarbe, FontSize = 11, Opacity = 0.7 }; // 8.8.6-osm.156 // 8.8.6-osm.157
    //    Canvas.SetLeft(hinweis, xMin); // 8.8.6-osm.156 // 8.8.6-osm.157
    //    Canvas.SetTop(hinweis, top + 4); // 8.8.6-osm.156 // 8.8.6-osm.157
    //    PlanCanvas.Children.Add(hinweis); // 8.8.6-osm.156 // 8.8.6-osm.157
    //    return; // 8.8.6-osm.156 // 8.8.6-osm.157
    //  } // 8.8.6-osm.157

    //  double XvonS(double s) // 8.8.6-osm.156 // 8.8.6-osm.157
    //  { // 8.8.6-osm.157
    //    int i = 1; // 8.8.6-osm.156 // 8.8.6-osm.157
    //    while (i < stuetz.Count - 1 && s > stuetz[i].S) // 8.8.6-osm.156 // 8.8.6-osm.157
    //      i++; // 8.8.6-osm.156 // 8.8.6-osm.157
    //    var (s0, x0) = stuetz[i - 1]; // 8.8.6-osm.156 // 8.8.6-osm.157
    //    var (s1, x1) = stuetz[i]; // 8.8.6-osm.156 // 8.8.6-osm.157
    //    return x0 + (s - s0) * (x1 - x0) / (s1 - s0); // 8.8.6-osm.156 // 8.8.6-osm.157
    //  } // 8.8.6-osm.157
    //  double Y(int spur) => top + 5 + (weg.SpurAnzahl - 1 - spur) * GbZeilenHoehe + GbZeilenHoehe / 2; // Spur 0 = unten (rechts) // 8.8.6-osm.156 // 8.8.6-osm.157
    //  double Clip(double x) => Math.Max(xMin, Math.Min(xMax, x)); // 8.8.6-osm.156 // 8.8.6-osm.157

    //  // Tooltip fuer das ganze Band (unter den Bahnhofsrechtecken, damit deren Klick ankommt) // 8.8.6-osm.156 // 8.8.6-osm.157
    //  var flaeche = new System.Windows.Shapes.Rectangle { Width = Math.Max(1, xMax - xMin), Height = hoehe, Fill = Brushes.Transparent, // 8.8.6-osm.156 // 8.8.6-osm.157
    //    ToolTip = $"Gleisbild (Spurplan aus dem Routegraph)\nDicke Linie = Weg des Zuges ({weg.Laenge / 1000:0.0} km), oben = links in Fahrtrichtung.\n" + // 8.8.6-osm.156 // 8.8.6-osm.157
    //              $"Bahnhöfe mit mehr als {GbMaxGleise} Gleisen als Rechteck – Klick zeigt den Bahnhof im Routegraph.\n" + // 8.8.6-osm.156 // 8.8.6-osm.157
    //              $"{weg.SpurAnzahl} Spuren, {weg.Abschnitte.Count} Gleisabschnitte, {weg.Bahnhoefe.Count} Bahnhofsrechtecke" }; // 8.8.6-osm.156 // 8.8.6-osm.157
    //  Canvas.SetLeft(flaeche, xMin); // 8.8.6-osm.156 // 8.8.6-osm.157
    //  Canvas.SetTop(flaeche, top); // 8.8.6-osm.156 // 8.8.6-osm.157
    //  PlanCanvas.Children.Add(flaeche); // 8.8.6-osm.156 // 8.8.6-osm.157

    //  var geoGleise = new StreamGeometry(); // 8.8.6-osm.156 // 8.8.6-osm.157
    //  var geoWeg = new StreamGeometry(); // 8.8.6-osm.156 // 8.8.6-osm.157
    //  using (var ctxG = geoGleise.Open()) // 8.8.6-osm.156 // 8.8.6-osm.157
    //  using (var ctxW = geoWeg.Open()) // 8.8.6-osm.156 // 8.8.6-osm.157
    //  { // 8.8.6-osm.157
    //    void Linie(bool istWeg, double x1, double y1, double x2, double y2) // 8.8.6-osm.156 // 8.8.6-osm.157
    //    { // 8.8.6-osm.157
    //      if (Math.Max(x1, x2) < xMin || Math.Min(x1, x2) > xMax) // 8.8.6-osm.156 // 8.8.6-osm.157
    //        return; // 8.8.6-osm.156 // 8.8.6-osm.157
    //      var ctx = istWeg ? ctxW : ctxG; // 8.8.6-osm.156 // 8.8.6-osm.157
    //      ctx.BeginFigure(new System.Windows.Point(Clip(x1), y1), false, false); // 8.8.6-osm.156 // 8.8.6-osm.157
    //      ctx.LineTo(new System.Windows.Point(Clip(x2), y2), true, false); // 8.8.6-osm.156 // 8.8.6-osm.157
    //    } // 8.8.6-osm.157
    //    bool InBahnhof(double sPos) => weg.Bahnhoefe.Any(b => b.S0 < sPos && sPos < b.S1); // 8.8.6-osm.156 // 8.8.6-osm.157

    //    // Abschnitte mit Spur: waagerecht // 8.8.6-osm.156 // 8.8.6-osm.157
    //    foreach (var ab in weg.Abschnitte.Where(a => a.Spur >= 0)) // 8.8.6-osm.156 // 8.8.6-osm.157
    //      foreach (var (von, bis) in ab.Sichtbar) // 8.8.6-osm.156 // 8.8.6-osm.157
    //      { // 8.8.6-osm.157
    //        double x1 = XvonS(von), x2 = XvonS(bis); // 8.8.6-osm.156 // 8.8.6-osm.157
    //        Linie(false, x1, Y(ab.Spur), x2, Y(ab.Spur)); // 8.8.6-osm.156 // 8.8.6-osm.157
    //        if (ab.Weg) // 8.8.6-osm.156 // 8.8.6-osm.157
    //          Linie(true, x1, Y(ab.Spur), x2, Y(ab.Spur)); // 8.8.6-osm.156 // 8.8.6-osm.157
    //      } // 8.8.6-osm.157

    //    // Weichen: Abschnitte mit verschiedener Spur, die direkt aneinanderstossen // 8.8.6-osm.156 // 8.8.6-osm.157
    //    foreach (var v in weg.Verbindungen) // 8.8.6-osm.156 // 8.8.6-osm.157
    //    { // 8.8.6-osm.157
    //      var a = weg.Abschnitte[v.A]; var b = weg.Abschnitte[v.B]; // 8.8.6-osm.156 // 8.8.6-osm.157
    //      if (a.Spur < 0 || b.Spur < 0 || a.Spur == b.Spur || InBahnhof(v.S)) // 8.8.6-osm.156 // 8.8.6-osm.157
    //        continue; // 8.8.6-osm.156 // 8.8.6-osm.157
    //      // Schraege vom durchgehenden Abschnitt zum abzweigenden (der kuerzer am Weichenpunkt beginnt) // 8.8.6-osm.156 // 8.8.6-osm.157
    //      var abzw = (Math.Abs(a.S0 - v.S) < 1 || Math.Abs(a.S1 - v.S) < 1) && !(Math.Abs(b.S0 - v.S) < 1 || Math.Abs(b.S1 - v.S) < 1) ? a : b; // 8.8.6-osm.156 // 8.8.6-osm.157
    //      var durch = abzw == a ? b : a; // 8.8.6-osm.156 // 8.8.6-osm.157
    //      double x = XvonS(v.S); // 8.8.6-osm.156 // 8.8.6-osm.157
    //      double richtung = (abzw.S0 + abzw.S1) / 2 >= v.S ? 1 : -1; // 8.8.6-osm.156 // 8.8.6-osm.157
    //      double dx = 5 * Math.Abs(a.Spur - b.Spur); // 8.8.6-osm.156 // 8.8.6-osm.157
    //      Linie(a.Weg && b.Weg, x, Y(durch.Spur), x + richtung * dx, Y(abzw.Spur)); // 8.8.6-osm.156 // 8.8.6-osm.157
    //      if (a.Weg && b.Weg) // 8.8.6-osm.156 // 8.8.6-osm.157
    //        Linie(false, x, Y(durch.Spur), x + richtung * dx, Y(abzw.Spur)); // 8.8.6-osm.156 // 8.8.6-osm.157
    //    } // 8.8.6-osm.157

    //    // kurze Verbindungsstuecke zwischen zwei Weichen (Gleiswechsel): Schraege von Spur zu Spur // 8.8.6-osm.156 // 8.8.6-osm.157
    //    foreach (var ab in weg.Abschnitte.Where(a => a.Verbindung)) // 8.8.6-osm.156 // 8.8.6-osm.157
    //    { // 8.8.6-osm.157
    //      if (InBahnhof(ab.SEndeA) || InBahnhof(ab.SEndeB)) // 8.8.6-osm.156 // 8.8.6-osm.157
    //        continue; // 8.8.6-osm.156 // 8.8.6-osm.157
    //      var na = ab.NachbarnA.Select(n => weg.Abschnitte[n]).FirstOrDefault(n => n.Spur >= 0); // 8.8.6-osm.156 // 8.8.6-osm.157
    //      var nb = ab.NachbarnB.Select(n => weg.Abschnitte[n]).FirstOrDefault(n => n.Spur >= 0); // 8.8.6-osm.156 // 8.8.6-osm.157
    //      if (na == null || nb == null) // 8.8.6-osm.156 // 8.8.6-osm.157
    //        continue; // 8.8.6-osm.156 // 8.8.6-osm.157
    //      double x1 = XvonS(ab.SEndeA), x2 = XvonS(ab.SEndeB); // 8.8.6-osm.156 // 8.8.6-osm.157
    //      if (Math.Abs(x2 - x1) < 4) // im kleinen Massstab mindestens etwas schraeg // 8.8.6-osm.156 // 8.8.6-osm.157
    //      { // 8.8.6-osm.157
    //        double m = (x1 + x2) / 2, h = x2 >= x1 ? 2 : -2; // 8.8.6-osm.156 // 8.8.6-osm.157
    //        x1 = m - h; x2 = m + h; // 8.8.6-osm.156 // 8.8.6-osm.157
    //      } // 8.8.6-osm.157
    //      Linie(false, x1, Y(na.Spur), x2, Y(nb.Spur)); // 8.8.6-osm.156 // 8.8.6-osm.157
    //    } // 8.8.6-osm.157

    //    // Gleise, die den Bereich verlassen (abzweigende Strecken, Anschluesse): kurzer Stummel nach aussen // 8.8.6-osm.156 // 8.8.6-osm.157
    //    foreach (var ab in weg.Abschnitte.Where(a => a.Spur >= 0)) // 8.8.6-osm.156 // 8.8.6-osm.157
    //      foreach (var (verl, sEnde) in new[] { (ab.VerlaesstA, ab.SEndeA), (ab.VerlaesstB, ab.SEndeB) }) // 8.8.6-osm.156 // 8.8.6-osm.157
    //      { // 8.8.6-osm.157
    //        if (!verl || InBahnhof(sEnde)) // 8.8.6-osm.156 // 8.8.6-osm.157
    //          continue; // 8.8.6-osm.156 // 8.8.6-osm.157
    //        double x = XvonS(sEnde); // 8.8.6-osm.156 // 8.8.6-osm.157
    //        double richtung = sEnde >= (ab.S0 + ab.S1) / 2 ? 1 : -1; // 8.8.6-osm.156 // 8.8.6-osm.157
    //        double oben = ab.D >= 0 ? -1 : 1; // links (oben) bzw. rechts (unten) hinaus // 8.8.6-osm.156 // 8.8.6-osm.157
    //        Linie(false, x, Y(ab.Spur), x + richtung * 6, Y(ab.Spur) + oben * 6); // 8.8.6-osm.156 // 8.8.6-osm.157
    //      } // 8.8.6-osm.157
    //  } // 8.8.6-osm.157
    //  geoGleise.Freeze(); // 8.8.6-osm.156 // 8.8.6-osm.157
    //  geoWeg.Freeze(); // 8.8.6-osm.156 // 8.8.6-osm.157
    //  PlanCanvas.Children.Add(new System.Windows.Shapes.Path { Data = geoGleise, Stroke = farbe, StrokeThickness = 1, IsHitTestVisible = false }); // 8.8.6-osm.156 // 8.8.6-osm.157
    //  PlanCanvas.Children.Add(new System.Windows.Shapes.Path { Data = geoWeg, Stroke = farbe, StrokeThickness = Math.Max(2.5, E.Gleisschemalinie?.Breite ?? 2), // 8.8.6-osm.156 // 8.8.6-osm.157
    //    StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, IsHitTestVisible = false }); // 8.8.6-osm.156 // 8.8.6-osm.157

    //  // grosse Bahnhoefe als Rechteck mit Klick in den Routegraph // 8.8.6-osm.156 // 8.8.6-osm.157
    //  System.Windows.Media.Color c = (farbe as SolidColorBrush)?.Color ?? Colors.Orange; // 8.8.6-osm.156 // 8.8.6-osm.157
    //  System.Windows.Media.Color hg = (BildfahrplanEinstellungen.ZuPinsel(E.Hintergrund, System.Windows.Media.Color.FromRgb(0x11, 0x11, 0x11)) as SolidColorBrush)?.Color ?? Colors.Black; // 8.8.6-osm.156 // 8.8.6-osm.157
    //  var fuellung = new SolidColorBrush(System.Windows.Media.Color.FromRgb((byte)((c.R * 35 + hg.R * 65) / 100), (byte)((c.G * 35 + hg.G * 65) / 100), (byte)((c.B * 35 + hg.B * 65) / 100))); // deckend (Export) // 8.8.6-osm.156 // 8.8.6-osm.157
    //  foreach (var bh in weg.Bahnhoefe) // 8.8.6-osm.156 // 8.8.6-osm.157
    //  { // 8.8.6-osm.157
    //    double x1 = Clip(XvonS(bh.S0)), x2 = Clip(XvonS(bh.S1)); // 8.8.6-osm.156 // 8.8.6-osm.157
    //    if (x2 - x1 < 1) // 8.8.6-osm.156 // 8.8.6-osm.157
    //      continue; // 8.8.6-osm.156 // 8.8.6-osm.157
    //    var r = new System.Windows.Shapes.Rectangle { Width = x2 - x1, Height = hoehe - 4, Fill = fuellung, Stroke = farbe, StrokeThickness = 1, // 8.8.6-osm.156 // 8.8.6-osm.157
    //      Cursor = System.Windows.Input.Cursors.Hand, ToolTip = $"{bh.Name}: {bh.Gleise} Gleise\nKlick zeigt den Bahnhof im Routegraph" }; // 8.8.6-osm.156 // 8.8.6-osm.157
    //    var ziel = bh; // 8.8.6-osm.156 // 8.8.6-osm.157
    //    r.MouseLeftButtonUp += (s, e) => // 8.8.6-osm.156 // 8.8.6-osm.157
    //    { // 8.8.6-osm.157
    //      e.Handled = true; // 8.8.6-osm.156 // 8.8.6-osm.157
    //      if (!double.IsNaN(ziel.WeKm) && ziel.Zone != 0) // 8.8.6-osm.156 // 8.8.6-osm.157
    //        (System.Windows.Application.Current?.MainWindow as MainWindow)?.RoutegraphAufBahnhof(ziel.WeKm, ziel.NsKm, ziel.Zone, ziel.Name); // 8.8.6-osm.156 // 8.8.6-osm.157
    //    }; // 8.8.6-osm.157
    //    Canvas.SetLeft(r, x1); // 8.8.6-osm.156 // 8.8.6-osm.157
    //    Canvas.SetTop(r, top + 2); // 8.8.6-osm.156 // 8.8.6-osm.157
    //    PlanCanvas.Children.Add(r); // 8.8.6-osm.156 // 8.8.6-osm.157
    //  } // 8.8.6-osm.157
    //} // 8.8.6-osm.157


    // 8.8.6-osm.157: statt Spurplan nur Bahnhofskaesten auf der Gleisschemalinie: je Bahnhof ein Kasten vom Einfahr- bis zum // 8.8.6-osm.157
    // Ausfahrsignal des Zuges mit der Gleiszahl im Tooltip; ein Klick zeigt den Bahnhof im Routegraph. // 8.8.6-osm.157
    private const double GbKastenZeile = 14; // eigene Zeile, wenn die Gleisschemalinie ausgeblendet ist // 8.8.6-osm.157
    private const double GbKastenBreite = 20; // Pixel, fuer alle Bahnhoefe gleich // 8.8.6-osm.158
    private List<BegradigterBahnhof> _gbBahnhoefe; // 8.8.6-osm.157

    private void ZeichneGleisbild(List<StationPoint> stations) // 8.8.6-osm.157
    {
      if (!E.GleisbildZeigen || stations.Count < 2) // 8.8.6-osm.157
        return; // 8.8.6-osm.157
      double yMitte = _gsZeigen ? TopOffset - (_kmModus ? KmZeile : 0) - GsZeile / 2 : TopOffset - (_kmModus ? KmZeile : 0) - GbKastenZeile / 2; // 8.8.6-osm.157
      double xMin = stations.Min(st => st.X), xMax = stations.Max(st => st.X); // 8.8.6-osm.157
      var weg = _gbWeg; // 8.8.6-osm.157
      var bahnhoefe = _gbBahnhoefe; // 8.8.6-osm.157
      var stuetz = new List<(double S, double X)>(); // Lage auf dem Weg -> x der Station (letztes Fahrplansignal) // 8.8.6-osm.157
      if (weg != null) // 8.8.6-osm.157
        foreach (var st in stations.OrderBy(st => st.X)) // 8.8.6-osm.157
        {
          var a = weg.Anker.LastOrDefault(an => an.Betriebsstelle == st.Name && !double.IsNaN(an.S)); // 8.8.6-osm.157
          if (a != null && (stuetz.Count == 0 || (a.S > stuetz[^1].S && st.X > stuetz[^1].X))) // 8.8.6-osm.157
            stuetz.Add((a.S, st.X)); // 8.8.6-osm.157
        }
      if (weg == null || bahnhoefe == null || stuetz.Count < 2) // 8.8.6-osm.157
      {
        if (_gbStatus != null) // nur waehrend der Berechnung bzw. bei Fehlern // 8.8.6-osm.157
        {
          var hinweis = new TextBlock { Text = _gbStatus, Foreground = Textfarbe, FontSize = 10, Opacity = 0.7 }; // 8.8.6-osm.157
          Canvas.SetLeft(hinweis, xMin); // 8.8.6-osm.157
          Canvas.SetTop(hinweis, yMitte - 7); // 8.8.6-osm.157
          PlanCanvas.Children.Add(hinweis); // 8.8.6-osm.157
        }
        return; // 8.8.6-osm.157
      }
    //  double XvonS(double s) // stueckweise linear zwischen den Stationen // 8.8.6-osm.157 // 8.8.6-osm.158
    //  { // 8.8.6-osm.158
    //    int i = 1; // 8.8.6-osm.157 // 8.8.6-osm.158
    //    while (i < stuetz.Count - 1 && s > stuetz[i].S) // 8.8.6-osm.157 // 8.8.6-osm.158
    //      i++; // 8.8.6-osm.157 // 8.8.6-osm.158
    //    var (s0, x0) = stuetz[i - 1]; // 8.8.6-osm.157 // 8.8.6-osm.158
    //    var (s1, x1) = stuetz[i]; // 8.8.6-osm.157 // 8.8.6-osm.158
    //    return x0 + (s - s0) * (x1 - x0) / (s1 - s0); // 8.8.6-osm.157 // 8.8.6-osm.158
    //  } // 8.8.6-osm.158

      var farbe = BildfahrplanEinstellungen.ZuPinsel(E.Gleisschemalinie?.Farbe ?? "#FF8040", Colors.Orange); // 8.8.6-osm.157
      System.Windows.Media.Color c = (farbe as SolidColorBrush)?.Color ?? Colors.Orange; // 8.8.6-osm.157
      System.Windows.Media.Color hg = (BildfahrplanEinstellungen.ZuPinsel(E.Hintergrund, System.Windows.Media.Color.FromRgb(0x11, 0x11, 0x11)) as SolidColorBrush)?.Color ?? Colors.Black; // 8.8.6-osm.157
      var fuellung = new SolidColorBrush(System.Windows.Media.Color.FromRgb((byte)((c.R * 45 + hg.R * 55) / 100), (byte)((c.G * 45 + hg.G * 55) / 100), (byte)((c.B * 45 + hg.B * 55) / 100))); // deckend (Export) // 8.8.6-osm.157
      double hoehe = 10; // 8.8.6-osm.157
      foreach (var bh in bahnhoefe) // 8.8.6-osm.157
      {
    //    double x1 = XvonS(bh.S0), x2 = XvonS(bh.S1); // 8.8.6-osm.157 // 8.8.6-osm.158
    //    if (x2 - x1 < 8) // mindestens 8 Pixel breit, um die Mitte // 8.8.6-osm.157 // 8.8.6-osm.158
    //    { // 8.8.6-osm.158
    //      double m = (x1 + x2) / 2; // 8.8.6-osm.157 // 8.8.6-osm.158
    //      x1 = m - 4; x2 = m + 4; // 8.8.6-osm.157 // 8.8.6-osm.158
    //    } // 8.8.6-osm.158
    //    if (x2 < xMin - 4 || x1 > xMax + 4) // 8.8.6-osm.157 // 8.8.6-osm.158
    //      continue; // 8.8.6-osm.157 // 8.8.6-osm.158
        var spalte = stations.FirstOrDefault(st => st.Name == bh.Name); // alle Kaesten gleich breit, mittig an der Stationsspalte // 8.8.6-osm.158
        if (spalte == null) // 8.8.6-osm.158
          continue; // 8.8.6-osm.158
    //    double x1 = spalte.X - GbKastenBreite / 2, x2 = spalte.X + GbKastenBreite / 2; // 8.8.6-osm.158 // 8.8.6-osm.159
        double halb = HalbeGleisBreite(bh.Name); // mit Gleisbelegung: vom ersten bis zum letzten Gleis (plus 2 Pixel Rand) // 8.8.6-osm.159
        double breite = halb > 0 ? Math.Max(GbKastenBreite, 2 * halb - GleisAbstand + 4) : GbKastenBreite; // 8.8.6-osm.159
        double x1 = spalte.X - breite / 2, x2 = spalte.X + breite / 2; // 8.8.6-osm.159
        var r = new System.Windows.Shapes.Rectangle { Width = x2 - x1, Height = hoehe, Fill = fuellung, Stroke = farbe, StrokeThickness = 1, // 8.8.6-osm.157
          Cursor = System.Windows.Input.Cursors.Hand, // 8.8.6-osm.157
    //      ToolTip = $"{bh.Name}: {bh.Gleise} Gleise\nKasten = Einfahr- bis Ausfahrsignal des Zuges\nKlick zeigt den Bahnhof im Routegraph" }; // 8.8.6-osm.157 // 8.8.6-osm.158
          ToolTip = $"{bh.Name}\nKlick zeigt den Bahnhof im Routegraph" }; // 8.8.6-osm.158
        var ziel = bh; // 8.8.6-osm.157
        r.MouseLeftButtonUp += (s, e) => // 8.8.6-osm.157
        {
          e.Handled = true; // 8.8.6-osm.157
          if (!double.IsNaN(ziel.WeKm) && ziel.Zone != 0) // 8.8.6-osm.157
            (System.Windows.Application.Current?.MainWindow as MainWindow)?.RoutegraphAufBahnhof(ziel.WeKm, ziel.NsKm, ziel.Zone, ziel.Name); // 8.8.6-osm.157
        };
        Canvas.SetLeft(r, x1); // 8.8.6-osm.157
        Canvas.SetTop(r, yMitte - hoehe / 2); // 8.8.6-osm.157
        PlanCanvas.Children.Add(r); // 8.8.6-osm.157
      }
    }


    // voller Pfad der .fpn eines Zuges: ueber den geladenen Fahrplan, sonst aus dem Zusi-Pfad // 8.8.6-osm.152
    private static string FahrplanDateiVon(Zug zug) // 8.8.6-osm.152
    {
      try // 8.8.6-osm.152
      {
        var tt = ZusiStart.Data.DataManager.Instance.GetTimeTableOfTrain(zug); // 8.8.6-osm.152
        string f = tt?.FindParent<ZusiKlassenLib.TimeTable.TimeTableFile>()?.Filename; // 8.8.6-osm.152
        if (!string.IsNullOrEmpty(f) && System.IO.File.Exists(f)) // 8.8.6-osm.152
          return f; // 8.8.6-osm.152
      }
      catch (Exception ex) // 8.8.6-osm.152
      {
        _log.Info($"Bildfahrplan Gleisbild: Fahrplan von {zug?.Gattung}{zug?.Nummer} nicht ermittelt: {ex.Message}"); // 8.8.6-osm.152
      }
      string voll = null; // 8.8.6-osm.152
      try { voll = zug?.FahrplanDatei?.FullPath; } catch { } // 8.8.6-osm.152
      if (!string.IsNullOrEmpty(voll) && System.IO.File.Exists(voll)) // 8.8.6-osm.152
        return voll; // 8.8.6-osm.152
      string rel = null; // 8.8.6-osm.152
      try { rel = zug?.FahrplanDatei?.Dateiname; } catch { } // 8.8.6-osm.152
      return string.IsNullOrEmpty(rel) ? null : ZusiCLIProject.Routegraph2.Modell.ZusiDaten.Aufloesen(rel); // 8.8.6-osm.152
    }

    // Streckennetz des Fahrplans (Module aus dem Routegraph-Cache), das zuletzt geladene wird behalten // 8.8.6-osm.151
    private static Streckennetz HoleNetz(string fpn) // 8.8.6-osm.151
    {
      lock (_gbSperre) // 8.8.6-osm.151
      {
        if (_gbNetz != null && string.Equals(_gbNetzFpn, fpn, StringComparison.OrdinalIgnoreCase)) // 8.8.6-osm.151
          return _gbNetz; // 8.8.6-osm.151
        _gbNetz = null; // 8.8.6-osm.151
        var netz = new Streckennetz(); // 8.8.6-osm.151
        var meldungen = new List<string>(); // 8.8.6-osm.151
        bool ok = ZusiCLIProject.Routegraph2.Modell.NetzLader.Lade(new[] { fpn }, netz, false, false, new ZusiCLIProject.Routegraph2.Modell.NetzLadeFortschritt(), meldungen, out bool fehler); // 8.8.6-osm.151
        foreach (var m in meldungen.Take(10)) // 8.8.6-osm.151
          _log.Info($"Bildfahrplan Gleisbild: {m}"); // 8.8.6-osm.151
        if (!ok || netz.Count == 0) // 8.8.6-osm.151
        {
          _log.Info($"Bildfahrplan Gleisbild: Streckennetz zu {fpn} nicht geladen"); // 8.8.6-osm.151
          return null; // 8.8.6-osm.151
        }
        _gbNetz = netz; // 8.8.6-osm.151
        _gbNetzFpn = fpn; // 8.8.6-osm.151
        return netz; // 8.8.6-osm.151
      }
    }

    private static void SchreibeGleisbildLog(string zugName, BegradigterWeg weg, int ankerGesamt, List<(string Name, double Strecke)> stationKm, long msNetz) // 8.8.6-osm.151
    {
      int gefunden = weg.Anker.Count(a => a.Gefunden); // 8.8.6-osm.151
      int nah = weg.Elemente.Count(e => e.Art == BegradigtArt.Nah); // 8.8.6-osm.151
      double maxD = weg.Elemente.Count > 0 ? weg.Elemente.Max(e => Math.Max(Math.Abs(e.D1), Math.Abs(e.D2))) : 0; // 8.8.6-osm.151
      _log.Info($"Bildfahrplan Gleisbild {zugName}: Weg {weg.Laenge / 1000:0.000} km, {weg.Weg.Count} Elemente, {weg.Luecken.Count} Luecken; " + // 8.8.6-osm.151
                $"Fahrplansignale {gefunden} von {weg.Anker.Count} gefunden ({ankerGesamt} Eintraege); " + // 8.8.6-osm.151
                $"daneben {nah} Gleiselemente (max. {maxD:0.0} m seitlich), {weg.Abzweige.Count} Abzweige; " + // 8.8.6-osm.151
                $"Netz {msNetz} ms, Weg {weg.MsWeg} ms, Projektion {weg.MsProjektion} ms"); // 8.8.6-osm.151
      foreach (var m in weg.Meldungen.Take(20)) // 8.8.6-osm.151
        _log.Info($"Bildfahrplan Gleisbild: {m}"); // 8.8.6-osm.151
      // Lage der Fahrplansignale entlang des Weges, zum Vergleich mit der km-Strecke aus dem Buchfahrplan // 8.8.6-osm.151
      double? bfp0 = stationKm.Count > 0 ? stationKm[0].Strecke : null; // 8.8.6-osm.151
      double? weg0 = null; // 8.8.6-osm.151
      foreach (var a in weg.Anker.Where(a => !double.IsNaN(a.S))) // 8.8.6-osm.151
      {
        weg0 ??= a.S; // 8.8.6-osm.151
        var st = stationKm.FirstOrDefault(s => s.Name == a.Betriebsstelle); // 8.8.6-osm.151
        string vergleich = st.Name != null && bfp0 != null ? $", Buchfahrplan {st.Strecke - bfp0.Value:0.000} km" : ""; // 8.8.6-osm.151
        //_log.Info($"Bildfahrplan Gleisbild:   {a.Betriebsstelle} {a.Signal}: {(a.S - weg0.Value) / 1000:0.000} km{vergleich}"); // 8.8.6-osm.151 // 8.8.6-osm.153
        string treffer = a.Signal.Contains('/') && a.Treffer.Length > 0 ? $" (an {a.Treffer})" : ""; // 8.8.6-osm.153
        string km = double.IsNaN(a.Km) ? "" : $", Streckenkm {a.Km:0.000}"; // 8.8.6-osm.153
        _log.Info($"Bildfahrplan Gleisbild:   {a.Betriebsstelle} {a.Signal}{treffer}: {(a.S - weg0.Value) / 1000:0.000} km{km}{vergleich}"); // 8.8.6-osm.153
      }
      // seitliche Lage der Nachbargleise grob verteilt (fuer die Hoehe des Bands in Stufe 3) // 8.8.6-osm.151
      var gruppen = weg.Elemente.Where(e => e.Art == BegradigtArt.Nah) // 8.8.6-osm.151
        .GroupBy(e => (int)Math.Round((e.D1 + e.D2) / 2 / 5) * 5).OrderBy(g => g.Key) // 8.8.6-osm.151
        .Select(g => $"{g.Key:+0;-0;0} m: {g.Count()}"); // 8.8.6-osm.151
      _log.Info($"Bildfahrplan Gleisbild: seitlicher Abstand (m: Elemente) {string.Join(", ", gruppen)}"); // 8.8.6-osm.151
    }
  }
}
