// VektorExport.cs - Version: 8.8.6-osm.178 (2026-12-19) - Linienzuege ohne WPF-Glaettung uebernehmen (Gleise fehlten im PDF), Diagnose je Elementtyp im Log
// VektorExport.cs - Version: 8.8.6-osm.177 (2026-12-19) - neu: Ausschnitt eines WPF-Visualbaums als Vektorgrafik (SVG, Vektor-PDF) oder Bild (PNG/JPG), optional mit Rasterbild als Hintergrund (OSM-Karte); ohne Zusatzbibliothek
using System; // 8.8.6-osm.177
using System.Collections.Generic; // 8.8.6-osm.177
using System.Globalization; // 8.8.6-osm.177
using System.IO; // 8.8.6-osm.177
using System.Linq; // 8.8.6-osm.177
using System.Text; // 8.8.6-osm.177
using System.Windows; // 8.8.6-osm.177
using System.Windows.Controls; // 8.8.6-osm.177
using System.Windows.Media; // 8.8.6-osm.177
using System.Windows.Media.Imaging; // 8.8.6-osm.177
using System.Windows.Shapes; // 8.8.6-osm.177

namespace ZusiCLIProject.Routegraph2 // 8.8.6-osm.177
{
  /// <summary>
  /// Elemente, die anders zeichnen als ihre RenderedGeometry/StrokeThickness (z. B. eigene OnRender-Methode),
  /// liefern hier Geometrie und Strichbreite so, wie sie gerade auf dem Bildschirm stehen.
  /// </summary>
  public interface IVektorExportGeometrie // 8.8.6-osm.177
  {
    Geometry ExportGeometrie { get; } // 8.8.6-osm.177
    double ExportStrichbreite { get; } // 8.8.6-osm.177
  }

  /// <summary>
  /// Sammelt alle sichtbaren Linien, Flaechen und Texte eines Bereichs (Koordinaten eines Bezugs-Elements, z. B. der Ansicht)
  /// und schreibt sie als SVG, als Vektor-PDF oder als Bild. Ein Rasterbild (Karte) kann darunter gelegt werden.
  /// </summary>
  public sealed class VektorExport // 8.8.6-osm.177
  {
    public sealed class Element // 8.8.6-osm.177
    {
      public List<(List<Point> Punkte, bool Geschlossen)>? Figuren; // Linienzuege in Bereichskoordinaten (null bei Text) // 8.8.6-osm.177
      public Color? Strich, Fuellung; // 8.8.6-osm.177
      public double Breite; // 8.8.6-osm.177
      public double[]? Muster; // Strichmuster in Bereichskoordinaten (null = durchgezogen) // 8.8.6-osm.177
      public PenLineCap Kappe = PenLineCap.Flat; // 8.8.6-osm.177
      public PenLineJoin Verbindung = PenLineJoin.Round; // 8.8.6-osm.177
      public string? Text; // 8.8.6-osm.177
      public double Schriftgroesse; // 8.8.6-osm.177
      public bool Fett; // 8.8.6-osm.177
      public string Schrift = "Segoe UI"; // 8.8.6-osm.177
      public Matrix TextMatrix; // Textraum (Grundlinie bei y = 0, y nach unten) -> Bereichskoordinaten // 8.8.6-osm.177
    }

    private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(VektorExport)); // 8.8.6-osm.177
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture; // 8.8.6-osm.177
    private static string Z(double d) => Math.Round(d, 2).ToString("0.##", Inv); // 8.8.6-osm.177

    public Rect Bereich { get; } // 8.8.6-osm.177
    public List<Element> Elemente { get; } = new(); // 8.8.6-osm.177
    public Color Hintergrund { get; set; } = Colors.White; // 8.8.6-osm.177
    public BitmapSource? HintergrundBild { get; set; } // 8.8.6-osm.177
    public Rect HintergrundBildRect { get; set; } = Rect.Empty; // Lage des Bildes in Bereichskoordinaten // 8.8.6-osm.177
    public string Titel { get; set; } = ""; // 8.8.6-osm.177
    /// <summary>Meter je Einheit der Bereichskoordinaten (0 = unbekannt); fuer die Massstabsangabe im PDF.</summary>
    public double MeterJeEinheit { get; set; } = 0; // 8.8.6-osm.177
    public int Uebersprungen { get; private set; } // 8.8.6-osm.177

    public VektorExport(Rect bereich) // 8.8.6-osm.177
    {
      Bereich = bereich; // 8.8.6-osm.177
    }

    // ---------------------------------------------------------------- Sammeln

    private static Color? Farbe(Brush? b, double deckkraft) // 8.8.6-osm.177
    {
      if (b is SolidColorBrush sc && sc.Color.A > 0) // 8.8.6-osm.177
      {
        var c = sc.Color; // 8.8.6-osm.177
        double a = c.A * Math.Clamp(sc.Opacity * deckkraft, 0, 1); // 8.8.6-osm.177
        if (a < 1) // 8.8.6-osm.177
          return null; // 8.8.6-osm.177
        return Color.FromArgb((byte)Math.Round(a), c.R, c.G, c.B); // 8.8.6-osm.177
      }
      return null; // 8.8.6-osm.177
    }

    private static bool BezugsMatrix(Visual v, Visual bezug, out Matrix m) // 8.8.6-osm.177
    {
      m = Matrix.Identity; // 8.8.6-osm.177
      try // 8.8.6-osm.177
      {
        if (v.TransformToVisual(bezug) is Transform t) // 8.8.6-osm.177
        {
          m = t.Value; // 8.8.6-osm.177
          return true; // 8.8.6-osm.177
        }
      }
      catch (InvalidOperationException) // 8.8.6-osm.177
      {
      }
      return false; // 8.8.6-osm.177
    }

    /// <summary>
    /// Alle sichtbaren Elemente unter 'wurzel' einsammeln (Koordinaten relativ zu 'bezug'); 'auslassen' blendet Teilbaeume aus.
    /// </summary>
    public void Sammle(Visual wurzel, Visual bezug, Func<DependencyObject, bool>? auslassen = null) // 8.8.6-osm.177
    {
      int vorher = Elemente.Count; // 8.8.6-osm.177
      Rect sichtbar = Bereich; // 8.8.6-osm.177
      sichtbar.Inflate(20, 20); // 8.8.6-osm.177
      Besuche(wurzel, bezug, 1.0, sichtbar, auslassen); // 8.8.6-osm.177
      Log.Info($"Vektor-Export: {Elemente.Count - vorher} Elemente aus {wurzel.GetType().Name}, {Uebersprungen} uebersprungen"); // 8.8.6-osm.177
      foreach (var kv in m_statistik) // 8.8.6-osm.178
        Log.Info($"Vektor-Export:   {kv.Key}: {kv.Value.Anzahl} Elemente, {kv.Value.Figuren} Linienzuege, {kv.Value.Punkte} Punkte, Strichbreite {kv.Value.MinBreite:0.##}-{kv.Value.MaxBreite:0.##}"); // 8.8.6-osm.178
      m_statistik.Clear(); // 8.8.6-osm.178
    }

    private void Besuche(DependencyObject d, Visual bezug, double deckkraft, Rect sichtbar, Func<DependencyObject, bool>? auslassen) // 8.8.6-osm.177
    {
      if (d is UIElement u) // 8.8.6-osm.177
      {
        if (u.Visibility != Visibility.Visible) // 8.8.6-osm.177
          return; // 8.8.6-osm.177
        deckkraft *= u.Opacity; // 8.8.6-osm.177
        if (deckkraft < 0.004) // 8.8.6-osm.177
          return; // 8.8.6-osm.177
      }
      if (auslassen != null && auslassen(d)) // 8.8.6-osm.177
        return; // 8.8.6-osm.177
      if (d is not Visual v) // 8.8.6-osm.177
        return; // 8.8.6-osm.177

      if (!BezugsMatrix(v, bezug, out Matrix m)) // 8.8.6-osm.177
      {
        Uebersprungen++; // 8.8.6-osm.177
        return; // 8.8.6-osm.177
      }
      // ausserhalb des Bereichs: ganzen Teilbaum ueberspringen
      Rect grenzen = VisualTreeHelper.GetDescendantBounds(v); // 8.8.6-osm.177
      if (!grenzen.IsEmpty) // 8.8.6-osm.177
      {
        grenzen.Transform(m); // 8.8.6-osm.177
        if (!grenzen.IntersectsWith(sichtbar)) // 8.8.6-osm.177
          return; // 8.8.6-osm.177
      }

      if (d is Shape sh) // 8.8.6-osm.177
      {
        SammleForm(sh, m, deckkraft, sichtbar); // 8.8.6-osm.177
        return; // 8.8.6-osm.177
      }
      if (d is TextBlock tb) // 8.8.6-osm.177
      {
        SammleText(tb, m, deckkraft); // 8.8.6-osm.177
        return; // 8.8.6-osm.177
      }
      if (d is FrameworkElement fe && fe.ActualWidth > 0 && fe.ActualHeight > 0) // 8.8.6-osm.177
      {
        Brush? hg = (d as Panel)?.Background ?? (d as Border)?.Background; // 8.8.6-osm.177
        Color? c = Farbe(hg, deckkraft); // 8.8.6-osm.177
        if (c != null) // 8.8.6-osm.177
          Elemente.Add(new Element // 8.8.6-osm.177
          {
            Figuren = new() { (new List<Point> { m.Transform(new Point(0, 0)), m.Transform(new Point(fe.ActualWidth, 0)), m.Transform(new Point(fe.ActualWidth, fe.ActualHeight)), m.Transform(new Point(0, fe.ActualHeight)) }, true) }, // 8.8.6-osm.177
            Fuellung = c, // 8.8.6-osm.177
          });
      }
      int n = VisualTreeHelper.GetChildrenCount(v); // 8.8.6-osm.177
      if (v is Panel p) // 8.8.6-osm.177
      {
        // Zeichenreihenfolge wie auf dem Bildschirm (ZIndex)
        var kinder = p.Children.Cast<UIElement>().Select((k, i) => (k, i)).OrderBy(t => Panel.GetZIndex(t.k)).ThenBy(t => t.i).Select(t => t.k).ToList(); // 8.8.6-osm.177
        foreach (var k in kinder) // 8.8.6-osm.177
          Besuche(k, bezug, deckkraft, sichtbar, auslassen); // 8.8.6-osm.177
        return; // 8.8.6-osm.177
      }
      for (int i = 0; i < n; i++) // 8.8.6-osm.177
        Besuche(VisualTreeHelper.GetChild(v, i), bezug, deckkraft, sichtbar, auslassen); // 8.8.6-osm.177
    }

    private void SammleForm(Shape sh, Matrix m, double deckkraft, Rect sichtbar) // 8.8.6-osm.177
    {
      Geometry? geo; // 8.8.6-osm.177
      double dicke; // 8.8.6-osm.177
      if (sh is IVektorExportGeometrie ex) // 8.8.6-osm.177
      {
        geo = ex.ExportGeometrie; // 8.8.6-osm.177
        dicke = ex.ExportStrichbreite; // 8.8.6-osm.177
      }
      else // 8.8.6-osm.177
      {
        geo = sh.RenderedGeometry; // 8.8.6-osm.177
        dicke = sh.StrokeThickness; // 8.8.6-osm.177
      }
      if (geo == null || geo.IsEmpty()) // 8.8.6-osm.177
        return; // 8.8.6-osm.177
      double massstab = Math.Sqrt(Math.Abs(m.Determinant)); // 8.8.6-osm.177
      if (massstab <= 0 || double.IsNaN(massstab)) // 8.8.6-osm.177
        return; // 8.8.6-osm.177
      var el = new Element // 8.8.6-osm.177
      {
        Figuren = new(), // 8.8.6-osm.177
        Strich = dicke > 0 ? Farbe(sh.Stroke, deckkraft) : null, // 8.8.6-osm.177
        Fuellung = Farbe(sh.Fill, deckkraft), // 8.8.6-osm.177
        Breite = dicke * massstab, // 8.8.6-osm.177
        Kappe = sh.StrokeStartLineCap, // 8.8.6-osm.177
        Verbindung = sh is MinBreiteGraphicsShape ? PenLineJoin.Bevel : sh.StrokeLineJoin, // 8.8.6-osm.177
      };
      if (el.Strich == null && el.Fuellung == null) // 8.8.6-osm.177
        return; // 8.8.6-osm.177
      if (el.Strich != null && sh.StrokeDashArray != null && sh.StrokeDashArray.Count > 0) // WPF: Vielfache der Strichbreite // 8.8.6-osm.177
        el.Muster = sh.StrokeDashArray.Select(x => Math.Max(0.01, x * el.Breite)).ToArray(); // 8.8.6-osm.177

      //var flach = geo.GetFlattenedPathGeometry(0.2 / massstab, ToleranceType.Absolute); // 8.8.6-osm.177 // 8.8.6-osm.178
      Rect rand = sichtbar; // 8.8.6-osm.177
      rand.Inflate(el.Breite + 2, el.Breite + 2); // 8.8.6-osm.177
      //foreach (var fig in flach.Figures) // 8.8.6-osm.177 // 8.8.6-osm.178
      foreach (var (fig, punkte) in Figuren(geo, 0.2 / massstab)) // 8.8.6-osm.178: Linienzuege unveraendert, nur Kurven glaetten
      {
        //var pts = new List<Point> { m.Transform(fig.StartPoint) }; // 8.8.6-osm.177 // 8.8.6-osm.178
        //foreach (var seg in fig.Segments) // 8.8.6-osm.177 // 8.8.6-osm.178
        //{ // 8.8.6-osm.178
        //  if (seg is LineSegment ls) pts.Add(m.Transform(ls.Point)); // 8.8.6-osm.177 // 8.8.6-osm.178
        //  else if (seg is PolyLineSegment pls) foreach (var p in pls.Points) pts.Add(m.Transform(p)); // 8.8.6-osm.177 // 8.8.6-osm.178
        //} // 8.8.6-osm.178
        var pts = new List<Point>(punkte.Count); // 8.8.6-osm.178
        foreach (var p in punkte) pts.Add(m.Transform(p)); // 8.8.6-osm.178
        if (pts.Count == 1) pts.Add(pts[0]); // 8.8.6-osm.178
        bool geschlossen = fig.IsClosed || (el.Fuellung != null && fig.IsFilled); // 8.8.6-osm.177
        if (geschlossen || el.Fuellung != null) // 8.8.6-osm.177
        {
          // Flaechen ganz uebernehmen, wenn sie den Bereich beruehren
          Rect r = Rect.Empty; // 8.8.6-osm.177
          foreach (var p in pts) r.Union(p); // 8.8.6-osm.177
          if (r.IntersectsWith(rand)) // 8.8.6-osm.177
            el.Figuren.Add((pts, fig.IsClosed)); // 8.8.6-osm.177
          continue; // 8.8.6-osm.177
        }
        // Linien: nur die Abschnitte, die den Bereich beruehren (lange Gleisnetze bleiben klein)
        List<Point>? lauf = null; // 8.8.6-osm.177
        for (int i = 0; i + 1 < pts.Count; i++) // 8.8.6-osm.177
        {
          Rect s = new Rect(pts[i], pts[i + 1]); // 8.8.6-osm.177
          if (s.IntersectsWith(rand)) // 8.8.6-osm.177
          {
            if (lauf == null) // 8.8.6-osm.177
            {
              lauf = new List<Point> { pts[i] }; // 8.8.6-osm.177
              el.Figuren.Add((lauf, false)); // 8.8.6-osm.177
            }
            lauf.Add(pts[i + 1]); // 8.8.6-osm.177
          }
          else // 8.8.6-osm.177
            lauf = null; // 8.8.6-osm.177
        }
      }
      if (el.Figuren.Count > 0) // 8.8.6-osm.177
      {
        Elemente.Add(el); // 8.8.6-osm.177
        Statistik(sh.GetType().Name, el); // 8.8.6-osm.178
      }
    }

    // 8.8.6-osm.178: Figuren einer Geometrie als Punktlisten (lokale Koordinaten). Linien und Linienzuege werden
    // unveraendert uebernommen; nur Figuren mit Kurven (Kreise, Boegen) werden mit 'toleranz' geglaettet.
    // (GetFlattenedPathGeometry auf das ganze Gleisnetz lieferte bei kleinem Zoom nur noch Punkte.)
    private static IEnumerable<(PathFigure Figur, List<Point> Punkte)> Figuren(Geometry geo, double toleranz) // 8.8.6-osm.178
    {
      PathGeometry pg = geo as PathGeometry ?? PathGeometry.CreateFromGeometry(geo); // 8.8.6-osm.178
      Matrix gt = pg.Transform?.Value ?? Matrix.Identity; // 8.8.6-osm.178: Transformation der Geometrie selbst
      foreach (var fig in pg.Figures) // 8.8.6-osm.178
      {
        var punkte = new List<Point> { fig.StartPoint }; // 8.8.6-osm.178
        bool kurve = false; // 8.8.6-osm.178
        foreach (var seg in fig.Segments) // 8.8.6-osm.178
        {
          if (seg is LineSegment ls) punkte.Add(ls.Point); // 8.8.6-osm.178
          else if (seg is PolyLineSegment pls) punkte.AddRange(pls.Points); // 8.8.6-osm.178
          else { kurve = true; break; } // 8.8.6-osm.178
        }
        if (!kurve) // 8.8.6-osm.178
        {
          if (!gt.IsIdentity) for (int i = 0; i < punkte.Count; i++) punkte[i] = gt.Transform(punkte[i]); // 8.8.6-osm.178
          yield return (fig, punkte); // 8.8.6-osm.178
          continue; // 8.8.6-osm.178
        }
        var einzeln = new PathGeometry(new[] { fig.Clone() }); // 8.8.6-osm.178
        foreach (var f in einzeln.GetFlattenedPathGeometry(toleranz, ToleranceType.Absolute).Figures) // 8.8.6-osm.178
        {
          var p2 = new List<Point> { f.StartPoint }; // 8.8.6-osm.178
          foreach (var seg in f.Segments) // 8.8.6-osm.178
          {
            if (seg is LineSegment ls) p2.Add(ls.Point); // 8.8.6-osm.178
            else if (seg is PolyLineSegment pls) p2.AddRange(pls.Points); // 8.8.6-osm.178
          }
          if (!gt.IsIdentity) for (int i = 0; i < p2.Count; i++) p2[i] = gt.Transform(p2[i]); // 8.8.6-osm.178
          yield return (f, p2); // 8.8.6-osm.178
        }
      }
    }

    // 8.8.6-osm.178: Diagnose - je Elementtyp Anzahl, Linienzuege, Punkte und Strichbreite (Log nach dem Sammeln)
    private readonly Dictionary<string, (int Anzahl, int Figuren, long Punkte, double MinBreite, double MaxBreite)> m_statistik = new(); // 8.8.6-osm.178
    private void Statistik(string typ, Element el) // 8.8.6-osm.178
    {
      m_statistik.TryGetValue(typ, out var st); // 8.8.6-osm.178
      long punkte = 0; // 8.8.6-osm.178
      foreach (var f in el.Figuren!) punkte += f.Punkte.Count; // 8.8.6-osm.178
      double b = el.Strich != null ? el.Breite : 0; // 8.8.6-osm.178
      m_statistik[typ] = (st.Anzahl + 1, st.Figuren + el.Figuren.Count, st.Punkte + punkte, st.Anzahl == 0 ? b : Math.Min(st.MinBreite, b), Math.Max(st.MaxBreite, b)); // 8.8.6-osm.178
    }

    private void SammleText(TextBlock tb, Matrix m, double deckkraft) // 8.8.6-osm.177
    {
      string text = tb.Text; // 8.8.6-osm.177
      if (string.IsNullOrEmpty(text)) // 8.8.6-osm.177
        return; // 8.8.6-osm.177
      Color? farbe = Farbe(tb.Foreground, deckkraft); // 8.8.6-osm.177
      if (farbe == null) // 8.8.6-osm.177
        return; // 8.8.6-osm.177
      double grundlinie = tb.Padding.Top + tb.FontFamily.Baseline * tb.FontSize; // 8.8.6-osm.177
      string[] zeilen = text.Replace("\r", "").Split('\n'); // 8.8.6-osm.177
      double zeilenhoehe = double.IsNaN(tb.LineHeight) ? tb.FontFamily.LineSpacing * tb.FontSize : tb.LineHeight; // 8.8.6-osm.177
      for (int z = 0; z < zeilen.Length; z++) // 8.8.6-osm.177
      {
        if (zeilen[z].Length == 0) continue; // 8.8.6-osm.177
        var tm = new Matrix(1, 0, 0, 1, tb.Padding.Left, grundlinie + z * zeilenhoehe); // 8.8.6-osm.177
        tm.Append(m); // 8.8.6-osm.177
        Elemente.Add(new Element // 8.8.6-osm.177
        {
          Text = zeilen[z], // 8.8.6-osm.177
          Schriftgroesse = tb.FontSize, // 8.8.6-osm.177
          Fett = tb.FontWeight.ToOpenTypeWeight() >= 600, // 8.8.6-osm.177
          Schrift = tb.FontFamily.Source, // 8.8.6-osm.177
          Fuellung = farbe, // 8.8.6-osm.177
          TextMatrix = tm, // 8.8.6-osm.177
        });
      }
    }

    // ---------------------------------------------------------------- Zusaetzliche Elemente (Massstab, Quellenhinweis)

    public void FuegeText(string text, double x, double grundlinieY, double groesse, Color farbe, bool fett = false) // 8.8.6-osm.177
    {
      Elemente.Add(new Element { Text = text, Schriftgroesse = groesse, Fett = fett, Fuellung = farbe, TextMatrix = new Matrix(1, 0, 0, 1, x, grundlinieY) }); // 8.8.6-osm.177
    }

    public void FuegeRechteck(Rect r, Color? fuellung, Color? strich = null, double breite = 0) // 8.8.6-osm.177
    {
      Elemente.Add(new Element // 8.8.6-osm.177
      {
        Figuren = new() { (new List<Point> { r.TopLeft, r.TopRight, r.BottomRight, r.BottomLeft }, true) }, // 8.8.6-osm.177
        Fuellung = fuellung, // 8.8.6-osm.177
        Strich = strich, // 8.8.6-osm.177
        Breite = breite, // 8.8.6-osm.177
        Verbindung = PenLineJoin.Miter, // 8.8.6-osm.177
      });
    }

    public void FuegeLinie(IEnumerable<Point> punkte, Color farbe, double breite) // 8.8.6-osm.177
    {
      Elemente.Add(new Element { Figuren = new() { (punkte.ToList(), false) }, Strich = farbe, Breite = breite, Verbindung = PenLineJoin.Miter }); // 8.8.6-osm.177
    }

    /// <summary>Breite eines Textes in Bereichskoordinaten (Segoe UI, wie auf dem Bildschirm).</summary>
    public static double TextBreite(string text, double groesse, bool fett = false) // 8.8.6-osm.177
    {
      var ft = new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, // 8.8.6-osm.177
        new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, fett ? FontWeights.Bold : FontWeights.Normal, FontStretches.Normal), groesse, Brushes.Black, 1.0); // 8.8.6-osm.177
      return ft.WidthIncludingTrailingWhitespace; // 8.8.6-osm.177
    }

    // ---------------------------------------------------------------- Bild (PNG/JPG)

    public BitmapSource AlsBild(double faktor) // 8.8.6-osm.177
    {
      int px = Math.Max(1, (int)Math.Ceiling(Bereich.Width * faktor)); // 8.8.6-osm.177
      int py = Math.Max(1, (int)Math.Ceiling(Bereich.Height * faktor)); // 8.8.6-osm.177
      var dv = new DrawingVisual(); // 8.8.6-osm.177
      using (var dc = dv.RenderOpen()) // 8.8.6-osm.177
      {
        dc.PushTransform(new ScaleTransform(faktor, faktor)); // 8.8.6-osm.177
        dc.PushTransform(new TranslateTransform(-Bereich.X, -Bereich.Y)); // 8.8.6-osm.177
        dc.DrawRectangle(new SolidColorBrush(Hintergrund), null, Bereich); // 8.8.6-osm.177
        if (HintergrundBild != null && !HintergrundBildRect.IsEmpty) // 8.8.6-osm.177
          dc.DrawImage(HintergrundBild, HintergrundBildRect); // 8.8.6-osm.177
        foreach (var e in Elemente) // 8.8.6-osm.177
        {
          if (e.Text != null) // 8.8.6-osm.177
          {
            var ft = new FormattedText(e.Text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, // 8.8.6-osm.177
              new Typeface(new FontFamily(e.Schrift), FontStyles.Normal, e.Fett ? FontWeights.Bold : FontWeights.Normal, FontStretches.Normal), // 8.8.6-osm.177
              e.Schriftgroesse, new SolidColorBrush(e.Fuellung!.Value), 1.0); // 8.8.6-osm.177
            dc.PushTransform(new MatrixTransform(e.TextMatrix)); // 8.8.6-osm.177
            dc.DrawText(ft, new Point(0, -ft.Baseline)); // 8.8.6-osm.177
            dc.Pop(); // 8.8.6-osm.177
            continue; // 8.8.6-osm.177
          }
          var geo = new StreamGeometry(); // 8.8.6-osm.177
          using (var ctx = geo.Open()) // 8.8.6-osm.177
          {
            foreach (var f in e.Figuren!) // 8.8.6-osm.177
            {
              if (f.Punkte.Count == 0) continue; // 8.8.6-osm.177
              ctx.BeginFigure(f.Punkte[0], e.Fuellung != null, f.Geschlossen); // 8.8.6-osm.177
              if (f.Punkte.Count > 1) // 8.8.6-osm.177
                ctx.PolyLineTo(f.Punkte.Skip(1).ToList(), true, true); // 8.8.6-osm.177
            }
          }
          geo.Freeze(); // 8.8.6-osm.177
          Pen? pen = null; // 8.8.6-osm.177
          if (e.Strich != null && e.Breite > 0) // 8.8.6-osm.177
          {
            pen = new Pen(new SolidColorBrush(e.Strich.Value), e.Breite) { LineJoin = e.Verbindung, StartLineCap = e.Kappe, EndLineCap = e.Kappe }; // 8.8.6-osm.177
            if (e.Muster != null) // 8.8.6-osm.177
              pen.DashStyle = new DashStyle(e.Muster.Select(x => x / e.Breite), 0); // 8.8.6-osm.177
          }
          dc.DrawGeometry(e.Fuellung != null ? new SolidColorBrush(e.Fuellung.Value) : null, pen, geo); // 8.8.6-osm.177
        }
        dc.Pop(); // 8.8.6-osm.177
        dc.Pop(); // 8.8.6-osm.177
      }
      var rtb = new RenderTargetBitmap(px, py, 96, 96, PixelFormats.Pbgra32); // 8.8.6-osm.177
      rtb.Render(dv); // 8.8.6-osm.177
      rtb.Freeze(); // 8.8.6-osm.177
      return rtb; // 8.8.6-osm.177
    }

    public void SpeichereBild(string datei, BitmapEncoder encoder, double faktor) // 8.8.6-osm.177
    {
      encoder.Frames.Add(BitmapFrame.Create(AlsBild(faktor))); // 8.8.6-osm.177
      using var fs = File.Create(datei); // 8.8.6-osm.177
      encoder.Save(fs); // 8.8.6-osm.177
    }

    private static byte[] AlsJpeg(BitmapSource bild, int qualitaet = 90) // 8.8.6-osm.177
    {
      var enc = new JpegBitmapEncoder { QualityLevel = qualitaet }; // 8.8.6-osm.177
      enc.Frames.Add(BitmapFrame.Create(new FormatConvertedBitmap(bild, PixelFormats.Bgr24, null, 0))); // 8.8.6-osm.177
      using var ms = new MemoryStream(); // 8.8.6-osm.177
      enc.Save(ms); // 8.8.6-osm.177
      return ms.ToArray(); // 8.8.6-osm.177
    }

    // ---------------------------------------------------------------- SVG

    private static string SvgFarbe(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}"; // 8.8.6-osm.177
    private static string? SvgDeckkraft(Color c) => c.A < 255 ? (c.A / 255.0).ToString("0.###", Inv) : null; // 8.8.6-osm.177
    private static string Esc(string s) => System.Security.SecurityElement.Escape(s) ?? ""; // 8.8.6-osm.177

    public void SpeichereSvg(string datei) // 8.8.6-osm.177
    {
      Rect b = Bereich; // 8.8.6-osm.177
      var sb = new StringBuilder(); // 8.8.6-osm.177
      sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n"); // 8.8.6-osm.177
      sb.Append($"<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"{Z(b.Width)}\" height=\"{Z(b.Height)}\" viewBox=\"{Z(b.X)} {Z(b.Y)} {Z(b.Width)} {Z(b.Height)}\">\n"); // 8.8.6-osm.177
      sb.Append($"<title>{Esc(Titel)}</title>\n"); // 8.8.6-osm.177
      sb.Append($"<rect x=\"{Z(b.X)}\" y=\"{Z(b.Y)}\" width=\"{Z(b.Width)}\" height=\"{Z(b.Height)}\" fill=\"{SvgFarbe(Hintergrund)}\"/>\n"); // 8.8.6-osm.177
      if (HintergrundBild != null && !HintergrundBildRect.IsEmpty) // 8.8.6-osm.177
      {
        var r = HintergrundBildRect; // 8.8.6-osm.177
        sb.Append($"<image x=\"{Z(r.X)}\" y=\"{Z(r.Y)}\" width=\"{Z(r.Width)}\" height=\"{Z(r.Height)}\" preserveAspectRatio=\"none\" xlink:href=\"data:image/jpeg;base64,{Convert.ToBase64String(AlsJpeg(HintergrundBild))}\"/>\n"); // 8.8.6-osm.177
      }
      foreach (var e in Elemente) // 8.8.6-osm.177
      {
        if (e.Text != null) // 8.8.6-osm.177
        {
          var t = e.TextMatrix; // 8.8.6-osm.177
          string? op = SvgDeckkraft(e.Fuellung!.Value); // 8.8.6-osm.177
          sb.Append($"<text transform=\"matrix({Z(t.M11)} {Z(t.M12)} {Z(t.M21)} {Z(t.M22)} {Z(t.OffsetX)} {Z(t.OffsetY)})\" font-family=\"{Esc(e.Schrift)}, Segoe UI, Arial, sans-serif\" font-size=\"{Z(e.Schriftgroesse)}\"{(e.Fett ? " font-weight=\"bold\"" : "")} fill=\"{SvgFarbe(e.Fuellung.Value)}\"{(op != null ? $" fill-opacity=\"{op}\"" : "")} xml:space=\"preserve\">{Esc(e.Text)}</text>\n"); // 8.8.6-osm.177
          continue; // 8.8.6-osm.177
        }
        var d = new StringBuilder(); // 8.8.6-osm.177
        foreach (var f in e.Figuren!) // 8.8.6-osm.177
        {
          if (f.Punkte.Count == 0) continue; // 8.8.6-osm.177
          d.Append('M').Append(Z(f.Punkte[0].X)).Append(' ').Append(Z(f.Punkte[0].Y)); // 8.8.6-osm.177
          for (int i = 1; i < f.Punkte.Count; i++) d.Append(" L").Append(Z(f.Punkte[i].X)).Append(' ').Append(Z(f.Punkte[i].Y)); // 8.8.6-osm.177
          if (f.Geschlossen) d.Append(" Z"); // 8.8.6-osm.177
          d.Append(' '); // 8.8.6-osm.177
        }
        sb.Append($"<path d=\"{d.ToString().TrimEnd()}\" fill=\"{(e.Fuellung != null ? SvgFarbe(e.Fuellung.Value) : "none")}\""); // 8.8.6-osm.177
        if (e.Fuellung != null) // 8.8.6-osm.177
        {
          string? op = SvgDeckkraft(e.Fuellung.Value); // 8.8.6-osm.177
          if (op != null) sb.Append($" fill-opacity=\"{op}\""); // 8.8.6-osm.177
        }
        if (e.Strich != null && e.Breite > 0) // 8.8.6-osm.177
        {
          string join = e.Verbindung == PenLineJoin.Bevel ? "bevel" : e.Verbindung == PenLineJoin.Miter ? "miter" : "round"; // 8.8.6-osm.177
          string cap = e.Kappe == PenLineCap.Round ? "round" : e.Kappe == PenLineCap.Square ? "square" : "butt"; // 8.8.6-osm.177
          sb.Append($" stroke=\"{SvgFarbe(e.Strich.Value)}\" stroke-width=\"{Z(e.Breite)}\" stroke-linejoin=\"{join}\" stroke-linecap=\"{cap}\""); // 8.8.6-osm.177
          string? op = SvgDeckkraft(e.Strich.Value); // 8.8.6-osm.177
          if (op != null) sb.Append($" stroke-opacity=\"{op}\""); // 8.8.6-osm.177
          if (e.Muster != null) sb.Append($" stroke-dasharray=\"{string.Join(" ", e.Muster.Select(Z))}\""); // 8.8.6-osm.177
        }
        sb.Append("/>\n"); // 8.8.6-osm.177
      }
      sb.Append("</svg>\n"); // 8.8.6-osm.177
      File.WriteAllText(datei, sb.ToString(), new UTF8Encoding(false)); // 8.8.6-osm.177
    }

    // ---------------------------------------------------------------- Vektor-PDF

    private static Encoding? s_ansi; // 8.8.6-osm.177
    private static Encoding Ansi // Windows-1252 fuer die Standardschriften (WinAnsiEncoding) // 8.8.6-osm.177
    {
      get // 8.8.6-osm.177
      {
        if (s_ansi == null) // 8.8.6-osm.177
        {
          try // 8.8.6-osm.177
          {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance); // 8.8.6-osm.177
            s_ansi = Encoding.GetEncoding(1252, EncoderFallback.ReplacementFallback, DecoderFallback.ReplacementFallback); // 8.8.6-osm.177
          }
          catch // 8.8.6-osm.177
          {
            s_ansi = Encoding.Latin1; // 8.8.6-osm.177
          }
        }
        return s_ansi; // 8.8.6-osm.177
      }
    }

    private static string PdfText(string s) // 8.8.6-osm.177
    {
      var txt = new StringBuilder(); // 8.8.6-osm.177
      foreach (byte by in Ansi.GetBytes(s)) // 8.8.6-osm.177
      {
        char ch = (char)by; // Latin1: Byte = Zeichen // 8.8.6-osm.177
        if (ch == '(' || ch == ')' || ch == '\\') txt.Append('\\'); // 8.8.6-osm.177
        txt.Append(ch); // 8.8.6-osm.177
      }
      return txt.ToString(); // 8.8.6-osm.177
    }

    private static string PdfFarbe(Color c, bool strich) => $"{Z(c.R / 255.0)} {Z(c.G / 255.0)} {Z(c.B / 255.0)} {(strich ? "RG" : "rg")}"; // 8.8.6-osm.177

    // Deckkraft ueber ExtGState (/ca Flaeche, /CA Strich)
    private readonly Dictionary<(double, double), string> m_gs = new(); // 8.8.6-osm.177
    private string Gs(double fuellung, double strich) // 8.8.6-osm.177
    {
      var key = (Math.Round(fuellung, 3), Math.Round(strich, 3)); // 8.8.6-osm.177
      if (!m_gs.TryGetValue(key, out var name)) // 8.8.6-osm.177
      {
        name = "G" + m_gs.Count; // 8.8.6-osm.177
        m_gs[key] = name; // 8.8.6-osm.177
      }
      return name; // 8.8.6-osm.177
    }

    private void PdfElemente(StringBuilder sb) // 8.8.6-osm.177
    {
      foreach (var e in Elemente) // 8.8.6-osm.177
      {
        if (e.Text != null) // 8.8.6-osm.177
        {
          // Bereichskoordinaten haben y nach unten: Text zusaetzlich an der Grundlinie spiegeln
          var t = new Matrix(1, 0, 0, -1, 0, 0); // 8.8.6-osm.177
          t.Append(e.TextMatrix); // 8.8.6-osm.177
          var f = e.Fuellung!.Value; // 8.8.6-osm.177
          bool tq = f.A < 255; // 8.8.6-osm.177
          if (tq) sb.Append($"q /{Gs(f.A / 255.0, 1)} gs\n"); // 8.8.6-osm.177
          sb.Append(PdfFarbe(f, false)).Append('\n'); // 8.8.6-osm.177
          sb.Append($"BT /{(e.Fett ? "F2" : "F1")} {Z(e.Schriftgroesse)} Tf {Z(t.M11)} {Z(t.M12)} {Z(t.M21)} {Z(t.M22)} {Z(t.OffsetX)} {Z(t.OffsetY)} Tm ({PdfText(e.Text)}) Tj ET\n"); // 8.8.6-osm.177
          if (tq) sb.Append("Q\n"); // 8.8.6-osm.177
          continue; // 8.8.6-osm.177
        }
        bool fuellen = e.Fuellung != null; // 8.8.6-osm.177
        bool strich = e.Strich != null && e.Breite > 0; // 8.8.6-osm.177
        double fa = fuellen ? e.Fuellung!.Value.A / 255.0 : 1; // 8.8.6-osm.177
        double sa = strich ? e.Strich!.Value.A / 255.0 : 1; // 8.8.6-osm.177
        bool q = fa < 1 || sa < 1; // 8.8.6-osm.177
        if (q) sb.Append($"q /{Gs(fa, sa)} gs\n"); // 8.8.6-osm.177
        if (fuellen) sb.Append(PdfFarbe(e.Fuellung!.Value, false)).Append('\n'); // 8.8.6-osm.177
        if (strich) // 8.8.6-osm.177
        {
          int j = e.Verbindung == PenLineJoin.Miter ? 0 : e.Verbindung == PenLineJoin.Round ? 1 : 2; // 8.8.6-osm.177
          int c = e.Kappe == PenLineCap.Round ? 1 : e.Kappe == PenLineCap.Square ? 2 : 0; // 8.8.6-osm.177
          sb.Append(PdfFarbe(e.Strich!.Value, true)).Append(' ').Append(Z(e.Breite)).Append($" w {j} j {c} J "); // 8.8.6-osm.177
          sb.Append(e.Muster != null ? $"[{string.Join(" ", e.Muster.Select(Z))}] 0 d\n" : "[] 0 d\n"); // 8.8.6-osm.177
        }
        foreach (var f in e.Figuren!) // 8.8.6-osm.177
        {
          if (f.Punkte.Count == 0) continue; // 8.8.6-osm.177
          sb.Append(Z(f.Punkte[0].X)).Append(' ').Append(Z(f.Punkte[0].Y)).Append(" m"); // 8.8.6-osm.177
          for (int i = 1; i < f.Punkte.Count; i++) sb.Append(' ').Append(Z(f.Punkte[i].X)).Append(' ').Append(Z(f.Punkte[i].Y)).Append(" l"); // 8.8.6-osm.177
          if (f.Geschlossen) sb.Append(" h"); // 8.8.6-osm.177
          sb.Append('\n'); // 8.8.6-osm.177
        }
        sb.Append(fuellen && strich ? "B\n" : fuellen ? "f\n" : strich ? "S\n" : "n\n"); // 8.8.6-osm.177
        if (q) sb.Append("Q\n"); // 8.8.6-osm.177
      }
    }

    /// <summary>
    /// Vektor-PDF mit einer Seite. seiteB x seiteH in Punkt (Hoch-/Querformat wird passend zum Bereich gewaehlt),
    /// 0 = Originalgroesse (96 Bildpunkte = 72 Punkt). Fusszeile mit Titel und Massstab.
    /// </summary>
    public void SpeicherePdf(string datei, double seiteB, double seiteH, string fusszeile) // 8.8.6-osm.177
    {
      const double rand = 20, fuss = 16; // 8.8.6-osm.177
      Rect b = Bereich; // 8.8.6-osm.177
      double s; // 8.8.6-osm.177
      if (seiteB <= 0 || seiteH <= 0) // 8.8.6-osm.177
      {
        s = 72.0 / 96.0; // 8.8.6-osm.177
        seiteB = b.Width * s + 2 * rand; // 8.8.6-osm.177
        seiteH = b.Height * s + 2 * rand + fuss; // 8.8.6-osm.177
      }
      else // 8.8.6-osm.177
      {
        if ((b.Width >= b.Height) != (seiteB >= seiteH)) // 8.8.6-osm.177
          (seiteB, seiteH) = (seiteH, seiteB); // 8.8.6-osm.177
        s = Math.Min((seiteB - 2 * rand) / b.Width, (seiteH - 2 * rand - fuss) / b.Height); // 8.8.6-osm.177
      }
      double x = (seiteB - b.Width * s) / 2; // 8.8.6-osm.177
      double yOben = seiteH - rand; // 8.8.6-osm.177

      var sb = new StringBuilder(); // 8.8.6-osm.177
      sb.Append("q\n"); // 8.8.6-osm.177
      sb.Append($"{Z(x)} {Z(yOben - b.Height * s)} {Z(b.Width * s)} {Z(b.Height * s)} re W n\n"); // Beschnitt // 8.8.6-osm.177
      sb.Append(PdfFarbe(Hintergrund, false)).Append($" {Z(x)} {Z(yOben - b.Height * s)} {Z(b.Width * s)} {Z(b.Height * s)} re f\n"); // 8.8.6-osm.177
      // Bereichskoordinaten (y nach unten) -> Seite (y nach oben)
      sb.Append($"{Z(s)} 0 0 {Z(-s)} {Z(x - b.X * s)} {Z(yOben + b.Y * s)} cm\n"); // 8.8.6-osm.177
      byte[]? jpg = null; // 8.8.6-osm.177
      int bildB = 0, bildH = 0; // 8.8.6-osm.177
      if (HintergrundBild != null && !HintergrundBildRect.IsEmpty) // 8.8.6-osm.177
      {
        jpg = AlsJpeg(HintergrundBild); // 8.8.6-osm.177
        bildB = HintergrundBild.PixelWidth; // 8.8.6-osm.177
        bildH = HintergrundBild.PixelHeight; // 8.8.6-osm.177
        var r = HintergrundBildRect; // 8.8.6-osm.177
        sb.Append($"q {Z(r.Width)} 0 0 {Z(-r.Height)} {Z(r.X)} {Z(r.Y + r.Height)} cm /Im1 Do Q\n"); // 8.8.6-osm.177
      }
      PdfElemente(sb); // 8.8.6-osm.177
      sb.Append("Q\n"); // 8.8.6-osm.177
      string fz = fusszeile; // 8.8.6-osm.177
      if (MeterJeEinheit > 0) // 8.8.6-osm.177
      {
        double n = MeterJeEinheit / (s * 0.0254 / 72.0); // 1 Punkt = 1/72 Zoll // 8.8.6-osm.177
        double stelle = Math.Pow(10, Math.Floor(Math.Log10(n)) - 1); // 8.8.6-osm.177
        n = Math.Round(n / stelle) * stelle; // 8.8.6-osm.177
        fz += $"  -  Maßstab ca. 1 : {n.ToString("#,0", CultureInfo.GetCultureInfo("de-DE"))}"; // 8.8.6-osm.177
      }
      sb.Append($"0 0 0 rg BT /F1 8 Tf {Z(rand)} {Z(rand / 2 + 2)} Td ({PdfText(fz)}) Tj ET\n"); // 8.8.6-osm.177

      Log.Info($"Vektor-PDF: {seiteB:0} x {seiteH:0} pt, {Elemente.Count} Elemente, Karte {(jpg != null ? $"{bildB} x {bildH} Bildpunkte" : "ohne")}"); // 8.8.6-osm.177
      SchreibePdf(datei, sb.ToString(), seiteB, seiteH, jpg, bildB, bildH); // 8.8.6-osm.177
    }

    // PDF 1.4: 1 Katalog, 2 Seiten, 3/4 Schriften (Helvetica, Helvetica-Bold), 5 Info, 6 Inhalt (Flate), 7 Seite, 8 Bild (DCT)
    private void SchreibePdf(string datei, string inhalt, double seiteB, double seiteH, byte[]? jpg, int bildB, int bildH) // 8.8.6-osm.177
    {
      var latin = Encoding.Latin1; // Inhalte enthalten nur Zeichen 0..255 (Text schon als Windows-1252-Bytes) // 8.8.6-osm.177
      using var fs = File.Create(datei); // 8.8.6-osm.177
      var offsets = new List<long> { 0 }; // 8.8.6-osm.177
      void Text(string t) { var bytes = latin.GetBytes(t); fs.Write(bytes, 0, bytes.Length); } // 8.8.6-osm.177
      void Beginn(int nr) { while (offsets.Count <= nr) offsets.Add(0); offsets[nr] = fs.Position; Text($"{nr} 0 obj\n"); } // 8.8.6-osm.177
      string F(double d) => d.ToString("0.###", Inv); // 8.8.6-osm.177
      int anzahl = jpg != null ? 9 : 8; // 8.8.6-osm.177

      Text("%PDF-1.4\n%âãÏÓ\n"); // 8.8.6-osm.177
      Beginn(1); Text("<< /Type /Catalog /Pages 2 0 R >>\nendobj\n"); // 8.8.6-osm.177
      Beginn(2); Text("<< /Type /Pages /Kids [7 0 R] /Count 1 >>\nendobj\n"); // 8.8.6-osm.177
      Beginn(3); Text("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>\nendobj\n"); // 8.8.6-osm.177
      Beginn(4); Text("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>\nendobj\n"); // 8.8.6-osm.177
      Beginn(5); Text($"<< /Title ({PdfText(Titel)}) /Producer (ZusiStart) /CreationDate (D:{DateTime.Now:yyyyMMddHHmmss}) >>\nendobj\n"); // 8.8.6-osm.177
      byte[] roh = latin.GetBytes(inhalt); // 8.8.6-osm.177
      byte[] gepackt; // 8.8.6-osm.177
      using (var ms = new MemoryStream()) // 8.8.6-osm.177
      {
        using (var z = new System.IO.Compression.ZLibStream(ms, System.IO.Compression.CompressionLevel.Optimal, true)) // FlateDecode // 8.8.6-osm.177
          z.Write(roh, 0, roh.Length); // 8.8.6-osm.177
        gepackt = ms.ToArray(); // 8.8.6-osm.177
      }
      Beginn(6); // 8.8.6-osm.177
      Text($"<< /Length {gepackt.Length} /Filter /FlateDecode >>\nstream\n"); // 8.8.6-osm.177
      fs.Write(gepackt, 0, gepackt.Length); // 8.8.6-osm.177
      Text("\nendstream\nendobj\n"); // 8.8.6-osm.177
      var gs = new StringBuilder(); // 8.8.6-osm.177
      foreach (var kv in m_gs) // 8.8.6-osm.177
        gs.Append($"/{kv.Value} << /Type /ExtGState /ca {F(kv.Key.Item1)} /CA {F(kv.Key.Item2)} >> "); // 8.8.6-osm.177
      string res = "/Font << /F1 3 0 R /F2 4 0 R >>" + (gs.Length > 0 ? $" /ExtGState << {gs}>>" : "") + (jpg != null ? " /XObject << /Im1 8 0 R >>" : ""); // 8.8.6-osm.177
      Beginn(7); // 8.8.6-osm.177
      Text($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {F(seiteB)} {F(seiteH)}] /Resources << {res} >> /Contents 6 0 R >>\nendobj\n"); // 8.8.6-osm.177
      if (jpg != null) // 8.8.6-osm.177
      {
        Beginn(8); // 8.8.6-osm.177
        Text($"<< /Type /XObject /Subtype /Image /Width {bildB} /Height {bildH} /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {jpg.Length} >>\nstream\n"); // 8.8.6-osm.177
        fs.Write(jpg, 0, jpg.Length); // 8.8.6-osm.177
        Text("\nendstream\nendobj\n"); // 8.8.6-osm.177
      }
      long xref = fs.Position; // 8.8.6-osm.177
      var x = new StringBuilder(); // 8.8.6-osm.177
      x.Append($"xref\n0 {anzahl}\n0000000000 65535 f \n"); // 8.8.6-osm.177
      for (int i = 1; i < anzahl; i++) // 8.8.6-osm.177
        x.Append(offsets[i].ToString("0000000000", Inv)).Append(" 00000 n \n"); // 8.8.6-osm.177
      x.Append($"trailer\n<< /Size {anzahl} /Root 1 0 R /Info 5 0 R >>\nstartxref\n{xref}\n%%EOF\n"); // 8.8.6-osm.177
      Text(x.ToString()); // 8.8.6-osm.177
    }
  }
}
