// BildfahrplanControl.Leisten.cs - Version: 8.8.6-osm.160 (2026-12-16) - neu: Stationsleiste (oben) und Zeitleiste (links) bleiben beim Scrollen sichtbar
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace ZusiStart.Controls
{
  // Fixierte Leisten: Die Elemente des Kopfes (Stationsnamen, km, Gleisschemalinie, Bahnhofskaesten) und die Uhrzeiten links // 8.8.6-osm.160
  // bleiben direkte Kinder von PlanCanvas (Export unveraendert), bekommen aber eine gemeinsame Verschiebung um den Scrollversatz. // 8.8.6-osm.160
  // Beim Zoomen wird alles neu gezeichnet, die Leisten passen damit immer zum Inhalt. // 8.8.6-osm.160
  public partial class BildfahrplanControl // 8.8.6-osm.160
  {
    private const int ZKopfHintergrund = 900; // ueber allen Inhalten (Zuglinien, Fahrtenschreiber 20) // 8.8.6-osm.160
    private const int ZZeitHintergrund = 800; // unter dem Kopf, damit die Ecke oben links zum Kopf gehoert // 8.8.6-osm.160
    private readonly TranslateTransform _kopfVerschiebung = new TranslateTransform(); // senkrecht um VerticalOffset // 8.8.6-osm.160
    private readonly TranslateTransform _zeitVerschiebung = new TranslateTransform(); // waagerecht um HorizontalOffset // 8.8.6-osm.160
    private readonly List<TextBlock> _zeitTexte = new List<TextBlock>(); // Uhrzeiten aus DrawTimeGrid // 8.8.6-osm.160
    private readonly List<UIElement> _leistenHintergruende = new List<UIElement>(); // 8.8.6-osm.160
    private bool _leistenScrollAngemeldet; // 8.8.6-osm.160

    // am Ende von RenderBildfahrplan: Kopf- und Zeitelemente an die Verschiebungen haengen // 8.8.6-osm.160
    private void LeistenFixieren() // 8.8.6-osm.160
    {
      if (!_leistenScrollAngemeldet) // 8.8.6-osm.160
      {
        Scroll.ScrollChanged += (s, a) => LeistenVerschieben(); // 8.8.6-osm.160
        _leistenScrollAngemeldet = true; // 8.8.6-osm.160
      }
      _leistenHintergruende.Clear(); // 8.8.6-osm.160
      if (double.IsNaN(PlanCanvas.Width) || double.IsNaN(PlanCanvas.Height) || PlanCanvas.Children.Count == 0) // 8.8.6-osm.160
        return; // 8.8.6-osm.160
      var sw = System.Diagnostics.Stopwatch.StartNew(); // 8.8.6-osm.160
      var zeitSet = new HashSet<UIElement>(_zeitTexte.Where(t => t.Parent == PlanCanvas)); // 8.8.6-osm.160
      var kinder = PlanCanvas.Children.Cast<UIElement>().ToList(); // 8.8.6-osm.160
      int kopf = 0; // 8.8.6-osm.160
      double zeitBreite = 0; // 8.8.6-osm.160
      foreach (var kind in kinder) // 8.8.6-osm.160
      {
        if (zeitSet.Contains(kind)) // 8.8.6-osm.160
        {
          kind.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); // 8.8.6-osm.160
          zeitBreite = Math.Max(zeitBreite, Canvas.GetLeft(kind) + kind.DesiredSize.Width); // 8.8.6-osm.160
          AnLeisteHaengen(kind, _zeitVerschiebung, ZZeitHintergrund + 1); // 8.8.6-osm.160
        }
        else if (IstKopfElement(kind)) // 8.8.6-osm.160
        {
          AnLeisteHaengen(kind, _kopfVerschiebung, ZKopfHintergrund + 1 + Math.Max(0, Panel.GetZIndex(kind))); // 8.8.6-osm.160
          kopf++; // 8.8.6-osm.160
        }
      }

      Brush hg = PlanCanvas.Background ?? Brushes.Black; // 8.8.6-osm.160
      if (zeitBreite > 0) // 8.8.6-osm.160
      {
        var zeitHg = new Rectangle { Width = zeitBreite + 4, Height = PlanCanvas.Height, Fill = hg }; // 8.8.6-osm.160
        Canvas.SetLeft(zeitHg, 0); // 8.8.6-osm.160
        Canvas.SetTop(zeitHg, 0); // 8.8.6-osm.160
        AnLeisteHaengen(zeitHg, _zeitVerschiebung, ZZeitHintergrund); // 8.8.6-osm.160
        PlanCanvas.Children.Add(zeitHg); // 8.8.6-osm.160
        _leistenHintergruende.Add(zeitHg); // 8.8.6-osm.160
      }
      if (kopf > 0) // 8.8.6-osm.160
      {
        var kopfHg = new Rectangle { Width = PlanCanvas.Width, Height = TopOffset, Fill = hg }; // 8.8.6-osm.160
        Canvas.SetLeft(kopfHg, 0); // 8.8.6-osm.160
        Canvas.SetTop(kopfHg, 0); // 8.8.6-osm.160
        AnLeisteHaengen(kopfHg, _kopfVerschiebung, ZKopfHintergrund); // 8.8.6-osm.160
        PlanCanvas.Children.Add(kopfHg); // 8.8.6-osm.160
        _leistenHintergruende.Add(kopfHg); // 8.8.6-osm.160
      }
      LeistenVerschieben(); // 8.8.6-osm.160
      _log.Debug($"Bildfahrplan: Leisten fixiert, {kopf} Kopf-, {zeitSet.Count} Zeitelemente, {sw.ElapsedMilliseconds} ms"); // 8.8.6-osm.160
    }

    // Live-Uhrzeit des Fahrtenschreibers gehoert zur Zeitleiste // 8.8.6-osm.160
    private void AnZeitleisteHaengen(UIElement element) // 8.8.6-osm.160
    {
      AnLeisteHaengen(element, _zeitVerschiebung, ZZeitHintergrund + 2); // 8.8.6-osm.160
    }

    // vorhandene RenderTransform (z. B. diagonale Stationsnamen) bleibt erhalten, die Verschiebung kommt danach // 8.8.6-osm.160
    private static void AnLeisteHaengen(UIElement element, TranslateTransform verschiebung, int zIndex) // 8.8.6-osm.160
    {
      Transform alt = element.RenderTransform; // 8.8.6-osm.160
      if (alt == null || alt == Transform.Identity || (alt is MatrixTransform mt && mt.Matrix.IsIdentity)) // 8.8.6-osm.160
        element.RenderTransform = verschiebung; // 8.8.6-osm.160
      else // 8.8.6-osm.160
      {
        var gruppe = new TransformGroup(); // 8.8.6-osm.160
        gruppe.Children.Add(alt); // 8.8.6-osm.160
        gruppe.Children.Add(verschiebung); // 8.8.6-osm.160
        element.RenderTransform = gruppe; // 8.8.6-osm.160
      }
      Panel.SetZIndex(element, zIndex); // 8.8.6-osm.160
    }

    // liegt das Element ganz im Kopf ueber dem Zeitbereich? // 8.8.6-osm.160
    private bool IstKopfElement(UIElement kind) // 8.8.6-osm.160
    {
      double grenze = TopOffset + 1; // 8.8.6-osm.160
      switch (kind) // 8.8.6-osm.160
      {
        case Line l: // 8.8.6-osm.160
          return Math.Max(l.Y1, l.Y2) <= grenze; // 8.8.6-osm.160
        case Polyline pl: // 8.8.6-osm.160
          return pl.Points.Count > 0 && pl.Points.Max(p => p.Y) <= grenze; // 8.8.6-osm.160
        case Polygon pg: // 8.8.6-osm.160
          return pg.Points.Count > 0 && pg.Points.Max(p => p.Y) <= grenze; // 8.8.6-osm.160
        case Path pa: // 8.8.6-osm.160
          return pa.Data != null && !pa.Data.Bounds.IsEmpty && pa.Data.Bounds.Bottom + (double.IsNaN(Canvas.GetTop(pa)) ? 0 : Canvas.GetTop(pa)) <= grenze; // 8.8.6-osm.160
      }
      double top = Canvas.GetTop(kind); // 8.8.6-osm.160
      if (double.IsNaN(top)) // 8.8.6-osm.160
        return false; // 8.8.6-osm.160
      double hoehe; // 8.8.6-osm.160
      if (kind is FrameworkElement fe && !double.IsNaN(fe.Height)) // 8.8.6-osm.160
        hoehe = fe.Height; // 8.8.6-osm.160
      else // 8.8.6-osm.160
      {
        kind.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); // 8.8.6-osm.160
        hoehe = kind.DesiredSize.Height; // 8.8.6-osm.160
      }
      Transform rt = kind.RenderTransform; // 8.8.6-osm.160
      bool gedreht = rt != null && rt != Transform.Identity && !(rt is MatrixTransform m && m.Matrix.IsIdentity); // 8.8.6-osm.160
      if (gedreht) // gedrehte Stationsnamen: nach der Mitte beurteilen // 8.8.6-osm.160
        return top + hoehe / 2 < TopOffset; // 8.8.6-osm.160
      return top + hoehe <= grenze; // 8.8.6-osm.160
    }

    private void LeistenVerschieben() // 8.8.6-osm.160
    {
      _kopfVerschiebung.Y = Scroll.VerticalOffset; // 8.8.6-osm.160
      _zeitVerschiebung.X = Scroll.HorizontalOffset; // 8.8.6-osm.160
    }

    // fuer den Export: Leisten an ihren eigentlichen Platz, Abdeckflaechen ausblenden; Rueckgabe stellt den Zustand wieder her // 8.8.6-osm.160
    private IDisposable LeistenFuerExport() // 8.8.6-osm.160
    {
      _kopfVerschiebung.Y = 0; // 8.8.6-osm.160
      _zeitVerschiebung.X = 0; // 8.8.6-osm.160
      foreach (var hg in _leistenHintergruende) // 8.8.6-osm.160
        hg.Visibility = Visibility.Collapsed; // 8.8.6-osm.160
      PlanCanvas.UpdateLayout(); // 8.8.6-osm.160
      return new LeistenZurueck(this); // 8.8.6-osm.160
    }

    private sealed class LeistenZurueck : IDisposable // 8.8.6-osm.160
    {
      private readonly BildfahrplanControl _c; // 8.8.6-osm.160
      public LeistenZurueck(BildfahrplanControl c) { _c = c; } // 8.8.6-osm.160
      public void Dispose() // 8.8.6-osm.160
      {
        foreach (var hg in _c._leistenHintergruende) // 8.8.6-osm.160
          hg.Visibility = Visibility.Visible; // 8.8.6-osm.160
        _c.LeistenVerschieben(); // 8.8.6-osm.160
      }
    }
  }
}
