// BildfahrplanControl.Vektor.cs - Version: 8.8.6-osm.148 (2026-12-16) - neu: Bildfahrplan als Vektorgrafik (SVG und Vektor-PDF) exportieren, ohne Zusatzbibliothek
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace ZusiStart.Controls
{
  // Vektor-Export: alle Linien, Formen und Texte der Zeichenflaeche werden ausgelesen (Lage inkl. Drehung ueber // 8.8.6-osm.148
  // TransformToAncestor) und als SVG bzw. als PDF-Zeichenbefehle geschrieben. Dadurch beliebig zoombar und scharf im Druck. // 8.8.6-osm.148
  public partial class BildfahrplanControl // 8.8.6-osm.148
  {
    private class VElement // 8.8.6-osm.148
    {
      public List<(List<Point> Punkte, bool Geschlossen)> Figuren; // Linienzuege in Plankoordinaten (null bei Text) // 8.8.6-osm.148
      public Color? Strich, Fuellung; // 8.8.6-osm.148
      public double Breite; // 8.8.6-osm.148
      public double[] Muster; // Strichmuster in Plankoordinaten (null = durchgezogen) // 8.8.6-osm.148
      public string Text; // 8.8.6-osm.148
      public double Schriftgroesse; // 8.8.6-osm.148
      public bool Fett; // 8.8.6-osm.148
      public string Schrift; // 8.8.6-osm.148
      public Matrix TextMatrix; // Textraum (Grundlinie bei y = 0, y nach unten) -> Plankoordinaten // 8.8.6-osm.148
      public Rect Grenzen; // 8.8.6-osm.148
    }

    private static readonly CultureInfo VInv = CultureInfo.InvariantCulture; // 8.8.6-osm.148
    private static string VZ(double d) => Math.Round(d, 2).ToString("0.##", VInv); // 8.8.6-osm.148

    private static Color? Farbe(Brush b) // 8.8.6-osm.148
    {
      if (b is SolidColorBrush sc && sc.Color.A > 0) // 8.8.6-osm.148
        return sc.Color; // 8.8.6-osm.148
      return null; // 8.8.6-osm.148
    }

    // alle sichtbaren Elemente der Zeichenflaeche als Vektoren // 8.8.6-osm.148
    private List<VElement> SammleVektoren() // 8.8.6-osm.148
    {
      var liste = new List<VElement>(); // 8.8.6-osm.148
      int uebersprungen = 0; // 8.8.6-osm.148
      var kinder = PlanCanvas.Children.Cast<UIElement>().Select((k, i) => (k, i)).OrderBy(t => Panel.GetZIndex(t.k)).ThenBy(t => t.i).Select(t => t.k); // Zeichenreihenfolge wie auf dem Bildschirm // 8.8.6-osm.148
      foreach (UIElement kind in kinder) // 8.8.6-osm.148
      {
        if (kind.Visibility != Visibility.Visible || kind.Opacity <= 0) // 8.8.6-osm.148
          continue; // 8.8.6-osm.148
        Matrix m; // 8.8.6-osm.148
        try // 8.8.6-osm.148
        {
          m = kind.TransformToAncestor(PlanCanvas) is Transform t ? t.Value : Matrix.Identity; // 8.8.6-osm.148
        }
        catch // 8.8.6-osm.148
        {
          uebersprungen++; // 8.8.6-osm.148
          continue; // 8.8.6-osm.148
        }
        double massstab = Math.Sqrt(Math.Abs(m.Determinant)); // 8.8.6-osm.148
        if (kind is Shape sh) // 8.8.6-osm.148
        {
          var geo = sh.RenderedGeometry?.GetFlattenedPathGeometry(0.05, ToleranceType.Absolute); // 8.8.6-osm.148
          if (geo == null || geo.IsEmpty()) // 8.8.6-osm.148
            continue; // 8.8.6-osm.148
          var el = new VElement // 8.8.6-osm.148
          {
            Figuren = new List<(List<Point>, bool)>(), // 8.8.6-osm.148
            Strich = sh.StrokeThickness > 0 ? Farbe(sh.Stroke) : null, // 8.8.6-osm.148
            Fuellung = Farbe(sh.Fill), // 8.8.6-osm.148
            Breite = sh.StrokeThickness * massstab, // 8.8.6-osm.148
          };
          if (sh.StrokeDashArray != null && sh.StrokeDashArray.Count > 0) // WPF: Vielfache der Strichbreite // 8.8.6-osm.148
            el.Muster = sh.StrokeDashArray.Select(d => Math.Max(0.01, d * sh.StrokeThickness * massstab)).ToArray(); // 8.8.6-osm.148
          if (el.Strich == null && el.Fuellung == null) // 8.8.6-osm.148
            continue; // 8.8.6-osm.148
          Rect grenzen = Rect.Empty; // 8.8.6-osm.148
          foreach (var fig in geo.Figures) // 8.8.6-osm.148
          {
            var pts = new List<Point> { m.Transform(fig.StartPoint) }; // 8.8.6-osm.148
            foreach (var seg in fig.Segments) // 8.8.6-osm.148
            {
              if (seg is LineSegment ls) pts.Add(m.Transform(ls.Point)); // 8.8.6-osm.148
              else if (seg is PolyLineSegment pls) foreach (var p in pls.Points) pts.Add(m.Transform(p)); // 8.8.6-osm.148
            }
            foreach (var p in pts) grenzen.Union(p); // 8.8.6-osm.148
            el.Figuren.Add((pts, fig.IsClosed)); // 8.8.6-osm.148
          }
          grenzen.Inflate(el.Breite / 2 + 1, el.Breite / 2 + 1); // 8.8.6-osm.148
          el.Grenzen = grenzen; // 8.8.6-osm.148
          liste.Add(el); // 8.8.6-osm.148
        }
        else if (kind is TextBlock tb && !string.IsNullOrEmpty(tb.Text)) // 8.8.6-osm.148
        {
          Color? farbe = Farbe(tb.Foreground); // 8.8.6-osm.148
          if (farbe == null) // 8.8.6-osm.148
            continue; // 8.8.6-osm.148
          double grundlinie = tb.Padding.Top + tb.FontFamily.Baseline * tb.FontSize; // 8.8.6-osm.148
          string[] zeilen = tb.Text.Replace("\r", "").Split('\n'); // 8.8.6-osm.148
          double zeilenhoehe = double.IsNaN(tb.LineHeight) ? tb.FontFamily.LineSpacing * tb.FontSize : tb.LineHeight; // 8.8.6-osm.148
          for (int z = 0; z < zeilen.Length; z++) // 8.8.6-osm.148
          {
            if (zeilen[z].Length == 0) continue; // 8.8.6-osm.148
            var tm = new Matrix(1, 0, 0, 1, tb.Padding.Left, grundlinie + z * zeilenhoehe); // 8.8.6-osm.148
            tm.Append(m); // 8.8.6-osm.148
            var el = new VElement // 8.8.6-osm.148
            {
              Text = zeilen[z], // 8.8.6-osm.148
              Schriftgroesse = tb.FontSize, // 8.8.6-osm.148
              Fett = tb.FontWeight.ToOpenTypeWeight() >= 600, // 8.8.6-osm.148
              Schrift = tb.FontFamily.Source, // 8.8.6-osm.148
              Fuellung = farbe, // 8.8.6-osm.148
              TextMatrix = tm, // 8.8.6-osm.148
            };
            Rect lokal = new Rect(0, -tb.FontSize, Math.Max(tb.ActualWidth, zeilen[z].Length * tb.FontSize * 0.7), tb.FontSize * 1.4); // grob, nur zum Aussortieren je Seite // 8.8.6-osm.148
            lokal.Transform(tm); // 8.8.6-osm.148
            el.Grenzen = lokal; // 8.8.6-osm.148
            liste.Add(el); // 8.8.6-osm.148
          }
        }
        else // 8.8.6-osm.148
          uebersprungen++; // 8.8.6-osm.148
      }
      _log.Info($"Bildfahrplan Vektor-Export: {liste.Count} Elemente, {uebersprungen} uebersprungen"); // 8.8.6-osm.148
      return liste; // 8.8.6-osm.148
    }

    // ---------------------------------------------------------
    // SVG // 8.8.6-osm.148
    // ---------------------------------------------------------

    private static string SvgFarbe(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}"; // 8.8.6-osm.148
    private static string SvgDeckkraft(Color c) => c.A < 255 ? (c.A / 255.0).ToString("0.###", VInv) : null; // 8.8.6-osm.148

    private void SpeichereSvg(string datei) // 8.8.6-osm.148
    {
      Rect b = PlanBereich(); // 8.8.6-osm.148
      var el = SammleVektoren(); // 8.8.6-osm.148
      var sb = new StringBuilder(); // 8.8.6-osm.148
      sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n"); // 8.8.6-osm.148
      sb.Append($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{VZ(b.Width)}\" height=\"{VZ(b.Height)}\" viewBox=\"{VZ(b.X)} {VZ(b.Y)} {VZ(b.Width)} {VZ(b.Height)}\">\n"); // 8.8.6-osm.148
      string titel = SelectedZug != null ? "Bildfahrplan " + ZugAnzeigeName(SelectedZug) : "Bildfahrplan"; // 8.8.6-osm.148
      sb.Append($"<title>{System.Security.SecurityElement.Escape(titel)}</title>\n"); // 8.8.6-osm.148
      Color? hg = Farbe(PlanCanvas.Background); // 8.8.6-osm.148
      if (hg != null) // 8.8.6-osm.148
        sb.Append($"<rect x=\"{VZ(b.X)}\" y=\"{VZ(b.Y)}\" width=\"{VZ(b.Width)}\" height=\"{VZ(b.Height)}\" fill=\"{SvgFarbe(hg.Value)}\"/>\n"); // 8.8.6-osm.148
      foreach (var e in el) // 8.8.6-osm.148
      {
        if (e.Text != null) // 8.8.6-osm.148
        {
          var t = e.TextMatrix; // 8.8.6-osm.148
          sb.Append($"<text transform=\"matrix({VZ(t.M11)} {VZ(t.M12)} {VZ(t.M21)} {VZ(t.M22)} {VZ(t.OffsetX)} {VZ(t.OffsetY)})\" font-family=\"{System.Security.SecurityElement.Escape(e.Schrift)}, Segoe UI, Arial, sans-serif\" font-size=\"{VZ(e.Schriftgroesse)}\"{(e.Fett ? " font-weight=\"bold\"" : "")} fill=\"{SvgFarbe(e.Fuellung.Value)}\" xml:space=\"preserve\">{System.Security.SecurityElement.Escape(e.Text)}</text>\n"); // 8.8.6-osm.148
          continue; // 8.8.6-osm.148
        }
        var d = new StringBuilder(); // 8.8.6-osm.148
        foreach (var f in e.Figuren) // 8.8.6-osm.148
        {
          if (f.Punkte.Count == 0) continue; // 8.8.6-osm.148
          d.Append('M').Append(VZ(f.Punkte[0].X)).Append(' ').Append(VZ(f.Punkte[0].Y)); // 8.8.6-osm.148
          for (int i = 1; i < f.Punkte.Count; i++) d.Append(" L").Append(VZ(f.Punkte[i].X)).Append(' ').Append(VZ(f.Punkte[i].Y)); // 8.8.6-osm.148
          if (f.Geschlossen) d.Append(" Z"); // 8.8.6-osm.148
          d.Append(' '); // 8.8.6-osm.148
        }
        sb.Append($"<path d=\"{d.ToString().TrimEnd()}\" fill=\"{(e.Fuellung != null ? SvgFarbe(e.Fuellung.Value) : "none")}\""); // 8.8.6-osm.148
        if (e.Strich != null) // 8.8.6-osm.148
        {
          sb.Append($" stroke=\"{SvgFarbe(e.Strich.Value)}\" stroke-width=\"{VZ(e.Breite)}\" stroke-linejoin=\"round\""); // 8.8.6-osm.148
          string op = SvgDeckkraft(e.Strich.Value); // 8.8.6-osm.148
          if (op != null) sb.Append($" stroke-opacity=\"{op}\""); // 8.8.6-osm.148
          if (e.Muster != null) sb.Append($" stroke-dasharray=\"{string.Join(" ", e.Muster.Select(VZ))}\""); // 8.8.6-osm.148
        }
        sb.Append("/>\n"); // 8.8.6-osm.148
      }
      sb.Append("</svg>\n"); // 8.8.6-osm.148
      File.WriteAllText(datei, sb.ToString(), new UTF8Encoding(false)); // 8.8.6-osm.148
    }

    // ---------------------------------------------------------
    // Vektor-PDF // 8.8.6-osm.148
    // ---------------------------------------------------------

    private static Encoding _ansi; // 8.8.6-osm.148
    private static Encoding Ansi // Windows-1252 fuer die Standardschriften (WinAnsiEncoding) // 8.8.6-osm.148
    {
      get // 8.8.6-osm.148
      {
        if (_ansi == null) // 8.8.6-osm.148
        {
          try // 8.8.6-osm.148
          {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance); // 8.8.6-osm.148
            _ansi = Encoding.GetEncoding(1252, EncoderFallback.ReplacementFallback, DecoderFallback.ReplacementFallback); // 8.8.6-osm.148
          }
          catch // 8.8.6-osm.148
          {
            _ansi = Encoding.Latin1; // 8.8.6-osm.148
          }
        }
        return _ansi; // 8.8.6-osm.148
      }
    }

    private static string PdfFarbe(Color c, bool strich) => $"{VZ(c.R / 255.0)} {VZ(c.G / 255.0)} {VZ(c.B / 255.0)} {(strich ? "RG" : "rg")}"; // 8.8.6-osm.148

    // PDF-Zeichenbefehle fuer alle Elemente im Bereich (Plankoordinaten); die Seite hat vorher die Umrechnung gesetzt // 8.8.6-osm.148
    private static void PdfElemente(StringBuilder sb, List<VElement> el, Rect bereich) // 8.8.6-osm.148
    {
      foreach (var e in el) // 8.8.6-osm.148
      {
        if (!e.Grenzen.IntersectsWith(bereich)) // 8.8.6-osm.148
          continue; // 8.8.6-osm.148
        if (e.Text != null) // 8.8.6-osm.148
        {
          // Plankoordinaten haben y nach unten: Text zusaetzlich an der Grundlinie spiegeln // 8.8.6-osm.148
          var t = new Matrix(1, 0, 0, -1, 0, 0); // 8.8.6-osm.148
          t.Append(e.TextMatrix); // 8.8.6-osm.148
          byte[] bytes = Ansi.GetBytes(e.Text); // 8.8.6-osm.148
          var txt = new StringBuilder(); // 8.8.6-osm.148
          foreach (byte by in bytes) // 8.8.6-osm.148
          {
            char ch = (char)by; // Latin1: Byte = Zeichen // 8.8.6-osm.148
            if (ch == '(' || ch == ')' || ch == '\\') txt.Append('\\'); // 8.8.6-osm.148
            txt.Append(ch); // 8.8.6-osm.148
          }
          sb.Append(PdfFarbe(e.Fuellung.Value, false)).Append('\n'); // 8.8.6-osm.148
          sb.Append($"BT /{(e.Fett ? "F2" : "F1")} {VZ(e.Schriftgroesse)} Tf {VZ(t.M11)} {VZ(t.M12)} {VZ(t.M21)} {VZ(t.M22)} {VZ(t.OffsetX)} {VZ(t.OffsetY)} Tm ({txt}) Tj ET\n"); // 8.8.6-osm.148
          continue; // 8.8.6-osm.148
        }
        bool fuellen = e.Fuellung != null; // 8.8.6-osm.148
        bool strich = e.Strich != null && e.Breite > 0; // 8.8.6-osm.148
        if (fuellen) sb.Append(PdfFarbe(e.Fuellung.Value, false)).Append('\n'); // 8.8.6-osm.148
        if (strich) // 8.8.6-osm.148
        {
          sb.Append(PdfFarbe(e.Strich.Value, true)).Append(' ').Append(VZ(e.Breite)).Append(" w 1 j "); // 8.8.6-osm.148
          sb.Append(e.Muster != null ? $"[{string.Join(" ", e.Muster.Select(VZ))}] 0 d\n" : "[] 0 d\n"); // 8.8.6-osm.148
        }
        foreach (var f in e.Figuren) // 8.8.6-osm.148
        {
          if (f.Punkte.Count == 0) continue; // 8.8.6-osm.148
          sb.Append(VZ(f.Punkte[0].X)).Append(' ').Append(VZ(f.Punkte[0].Y)).Append(" m"); // 8.8.6-osm.148
          for (int i = 1; i < f.Punkte.Count; i++) sb.Append(' ').Append(VZ(f.Punkte[i].X)).Append(' ').Append(VZ(f.Punkte[i].Y)).Append(" l"); // 8.8.6-osm.148
          if (f.Geschlossen) sb.Append(" h"); // 8.8.6-osm.148
          sb.Append('\n'); // 8.8.6-osm.148
        }
        sb.Append(fuellen && strich ? "B\n" : fuellen ? "f\n" : strich ? "S\n" : "n\n"); // 8.8.6-osm.148
      }
    }

    // Vektor-PDF; seiteB x seiteH in Punkt, 0 = eine Seite in Originalgroesse. // 8.8.6-osm.148
    // Feste Seitengroesse: Plan auf Seitenbreite, Zeitachse auf mehrere Seiten, Stationskopf und Seitenzahl auf jeder Seite // 8.8.6-osm.148
    private void SpeichereVektorPdf(string datei, double seiteB, double seiteH) // 8.8.6-osm.148
    {
      Rect b = PlanBereich(); // 8.8.6-osm.148
      var el = SammleVektoren(); // 8.8.6-osm.148
      const double rand = 20; // 8.8.6-osm.148
      string titel = SelectedZug != null ? "Bildfahrplan " + ZugAnzeigeName(SelectedZug) : "Bildfahrplan"; // 8.8.6-osm.148
      Color hg = Farbe(PlanCanvas.Background) ?? Colors.Black; // 8.8.6-osm.148
      var seiten = new List<string>(); // Inhalt je Seite // 8.8.6-osm.148

      // Ausschnitt 'bereich' des Plans an die Stelle (x, yOben) der Seite zeichnen, Massstab s Punkt je Planpixel // 8.8.6-osm.148
      void Ausschnitt(StringBuilder sb, Rect bereich, double x, double yOben, double s) // 8.8.6-osm.148
      {
        double h = bereich.Height * s; // 8.8.6-osm.148
        sb.Append("q\n"); // 8.8.6-osm.148
        sb.Append($"{VZ(x)} {VZ(yOben - h)} {VZ(bereich.Width * s)} {VZ(h)} re W n\n"); // Beschnitt // 8.8.6-osm.148
        sb.Append(PdfFarbe(hg, false)).Append($" {VZ(x)} {VZ(yOben - h)} {VZ(bereich.Width * s)} {VZ(h)} re f\n"); // Hintergrund // 8.8.6-osm.148
        // Plankoordinaten (y nach unten) -> Seite (y nach oben) // 8.8.6-osm.148
        sb.Append($"{VZ(s)} 0 0 {VZ(-s)} {VZ(x - bereich.X * s)} {VZ(yOben + bereich.Y * s)} cm\n"); // 8.8.6-osm.148
        PdfElemente(sb, el, bereich); // 8.8.6-osm.148
        sb.Append("Q\n"); // 8.8.6-osm.148
      }

      if (seiteB <= 0 || seiteH <= 0) // Originalgroesse: 96 Pixel = 72 Punkt // 8.8.6-osm.148
      {
        double s = 72.0 / 96.0; // 8.8.6-osm.148
        seiteB = b.Width * s + 2 * rand; // 8.8.6-osm.148
        seiteH = b.Height * s + 2 * rand; // 8.8.6-osm.148
        var sb = new StringBuilder(); // 8.8.6-osm.148
        Ausschnitt(sb, b, rand, seiteH - rand, s); // 8.8.6-osm.148
        seiten.Add(sb.ToString()); // 8.8.6-osm.148
      }
      else // 8.8.6-osm.148
      {
        double fuss = 14; // 8.8.6-osm.148
        double s = (seiteB - 2 * rand) / b.Width; // 8.8.6-osm.148
        double schnitt = Math.Clamp(TopOffset - 12, b.Top + 1, b.Bottom - 1); // 8.8.6-osm.148
        var kopf = new Rect(b.Left, b.Top, b.Width, schnitt - b.Top); // 8.8.6-osm.148
        double proSeitePx = (seiteH - 2 * rand - fuss - kopf.Height * s) / s; // 8.8.6-osm.148
        if (proSeitePx < 100) // 8.8.6-osm.148
        {
          s = (seiteH - 2 * rand - fuss) / (kopf.Height + 100); // 8.8.6-osm.148
          proSeitePx = 100; // 8.8.6-osm.148
        }
        int anzahl = Math.Max(1, (int)Math.Ceiling((b.Bottom - schnitt) / proSeitePx)); // 8.8.6-osm.148
        for (int i = 0; i < anzahl; i++) // 8.8.6-osm.148
        {
          double y0 = schnitt + i * proSeitePx; // 8.8.6-osm.148
          var teil = new Rect(b.Left, y0, b.Width, Math.Min(proSeitePx, b.Bottom - y0)); // 8.8.6-osm.148
          var sb = new StringBuilder(); // 8.8.6-osm.148
          double oben = seiteH - rand; // 8.8.6-osm.148
          Ausschnitt(sb, kopf, rand, oben, s); // 8.8.6-osm.148
          Ausschnitt(sb, teil, rand, oben - kopf.Height * s, s); // 8.8.6-osm.148
          string fz = $"{titel}  -  Seite {i + 1} von {anzahl}"; // 8.8.6-osm.148
          var fzText = new StringBuilder(); // 8.8.6-osm.148
          foreach (byte by in Ansi.GetBytes(fz)) { char ch = (char)by; if (ch == '(' || ch == ')' || ch == '\\') fzText.Append('\\'); fzText.Append(ch); } // 8.8.6-osm.148
          sb.Append($"0 0 0 rg BT /F1 8 Tf {VZ(rand)} 8 Td ({fzText}) Tj ET\n"); // 8.8.6-osm.148
          seiten.Add(sb.ToString()); // 8.8.6-osm.148
        }
      }
      _log.Info($"Bildfahrplan Vektor-PDF: {seiteB:0} x {seiteH:0} pt, {seiten.Count} Seite(n), {el.Count} Elemente"); // 8.8.6-osm.148
      SchreibeVektorPdf(datei, seiten, seiteB, seiteH, titel); // 8.8.6-osm.148
    }

    // PDF 1.4: 1 Katalog, 2 Seiten, 3/4 Schriften (Helvetica, Helvetica-Bold), 5 Info, je Seite Inhalt (Flate) + Seite // 8.8.6-osm.148
    private static void SchreibeVektorPdf(string datei, List<string> seiten, double seiteB, double seiteH, string titel) // 8.8.6-osm.148
    {
      var latin = Encoding.Latin1; // Inhalte enthalten nur Zeichen 0..255 (Text schon als Windows-1252-Bytes) // 8.8.6-osm.148
      using var fs = File.Create(datei); // 8.8.6-osm.148
      var offsets = new List<long> { 0 }; // 8.8.6-osm.148
      void Text(string s) { var bytes = latin.GetBytes(s); fs.Write(bytes, 0, bytes.Length); } // 8.8.6-osm.148
      void Beginn(int nr) { while (offsets.Count <= nr) offsets.Add(0); offsets[nr] = fs.Position; Text($"{nr} 0 obj\n"); } // 8.8.6-osm.148
      int ersteSeite = 6; // 8.8.6-osm.148
      int anzahl = ersteSeite + 2 * seiten.Count; // 8.8.6-osm.148
      var titelText = new StringBuilder(); // 8.8.6-osm.148
      foreach (byte by in Ansi.GetBytes(titel)) { char ch = (char)by; if (ch == '(' || ch == ')' || ch == '\\') titelText.Append('\\'); titelText.Append(ch); } // 8.8.6-osm.148

      Text("%PDF-1.4\n%âãÏÓ\n"); // 8.8.6-osm.148
      Beginn(1); Text("<< /Type /Catalog /Pages 2 0 R >>\nendobj\n"); // 8.8.6-osm.148
      var kids = new StringBuilder(); // 8.8.6-osm.148
      for (int i = 0; i < seiten.Count; i++) kids.Append($"{ersteSeite + 2 * i + 1} 0 R "); // 8.8.6-osm.148
      Beginn(2); Text($"<< /Type /Pages /Kids [{kids}] /Count {seiten.Count} >>\nendobj\n"); // 8.8.6-osm.148
      Beginn(3); Text("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>\nendobj\n"); // 8.8.6-osm.148
      Beginn(4); Text("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>\nendobj\n"); // 8.8.6-osm.148
      Beginn(5); Text($"<< /Title ({titelText}) /Producer (ZusiStart) /CreationDate (D:{DateTime.Now:yyyyMMddHHmmss}) >>\nendobj\n"); // 8.8.6-osm.148
      string F(double d) => d.ToString("0.###", CultureInfo.InvariantCulture); // 8.8.6-osm.148
      for (int i = 0; i < seiten.Count; i++) // 8.8.6-osm.148
      {
        byte[] roh = latin.GetBytes(seiten[i]); // 8.8.6-osm.148
        byte[] gepackt; // 8.8.6-osm.148
        using (var ms = new MemoryStream()) // 8.8.6-osm.148
        {
          using (var z = new System.IO.Compression.ZLibStream(ms, System.IO.Compression.CompressionLevel.Optimal, true)) // FlateDecode // 8.8.6-osm.148
            z.Write(roh, 0, roh.Length); // 8.8.6-osm.148
          gepackt = ms.ToArray(); // 8.8.6-osm.148
        }
        int nr = ersteSeite + 2 * i; // 8.8.6-osm.148
        Beginn(nr); // 8.8.6-osm.148
        Text($"<< /Length {gepackt.Length} /Filter /FlateDecode >>\nstream\n"); // 8.8.6-osm.148
        fs.Write(gepackt, 0, gepackt.Length); // 8.8.6-osm.148
        Text("\nendstream\nendobj\n"); // 8.8.6-osm.148
        Beginn(nr + 1); // 8.8.6-osm.148
        Text($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {F(seiteB)} {F(seiteH)}] /Resources << /Font << /F1 3 0 R /F2 4 0 R >> >> /Contents {nr} 0 R >>\nendobj\n"); // 8.8.6-osm.148
      }
      long xref = fs.Position; // 8.8.6-osm.148
      var x = new StringBuilder(); // 8.8.6-osm.148
      x.Append($"xref\n0 {anzahl}\n0000000000 65535 f \n"); // 8.8.6-osm.148
      for (int i = 1; i < anzahl; i++) // 8.8.6-osm.148
        x.Append(offsets[i].ToString("0000000000", CultureInfo.InvariantCulture)).Append(" 00000 n \n"); // 8.8.6-osm.148
      x.Append($"trailer\n<< /Size {anzahl} /Root 1 0 R /Info 5 0 R >>\nstartxref\n{xref}\n%%EOF\n"); // 8.8.6-osm.148
      Text(x.ToString()); // 8.8.6-osm.148
    }
  }
}
