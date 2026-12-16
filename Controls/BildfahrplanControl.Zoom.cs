// BildfahrplanControl.Zoom.cs - Version: 8.8.6-osm.144 (2026-12-16) - neu: Zoomleiste mit getrennten Reglern fuer Strecke (horizontal) und Zeit (vertikal)
using System;
using System.Windows;
using System.Windows.Threading;

namespace ZusiStart.Controls
{
  // Zoomleiste unten links wie beim Routegraph: ein Regler je Richtung, Prozentanzeige, 100 % und Einpassen // 8.8.6-osm.144
  // _ppmX = Pixel pro Minute Fahrzeit fuer die Stationsabstaende (horizontal), _ppm = Pixel pro Minute fuer die Zeitachse (vertikal) // 8.8.6-osm.144
  public partial class BildfahrplanControl // 8.8.6-osm.144
  {
    private const double PpmStandard = 2.0; // entspricht 100 % // 8.8.6-osm.144
    private const double PpmMin = 0.1; // 5 % // 8.8.6-osm.144
    private const double PpmMax = 20.0; // 1000 % // 8.8.6-osm.144
    private double _ppmX = PpmStandard; // horizontaler Zoom // 8.8.6-osm.144

    private bool _zoomReglerSetzen; // Regler wird aus dem Code gesetzt: kein Neuzeichnen // 8.8.6-osm.144
    private DispatcherTimer _zoomTimer; // beim Ziehen nicht bei jedem Schritt neu zeichnen // 8.8.6-osm.144
    private double _zoomAltX = double.NaN, _zoomAltY = double.NaN; // Zoom vor dem Ziehen (fuer den Bildausschnitt) // 8.8.6-osm.144

    // Regler 0..100 logarithmisch auf PpmMin..PpmMax // 8.8.6-osm.144
    private static double ReglerZuPpm(double wert) => PpmMin * Math.Pow(PpmMax / PpmMin, wert / 100.0); // 8.8.6-osm.144
    private static double PpmZuRegler(double ppm) => 100.0 * Math.Log(Math.Clamp(ppm, PpmMin, PpmMax) / PpmMin) / Math.Log(PpmMax / PpmMin); // 8.8.6-osm.144

    // Regler und Prozentanzeige an den aktuellen Zoom anpassen // 8.8.6-osm.144
    private void ZoomLeisteAktualisieren() // 8.8.6-osm.144
    {
      if (ZoomReglerX == null) // 8.8.6-osm.144
        return; // 8.8.6-osm.144
      _zoomReglerSetzen = true; // 8.8.6-osm.144
      ZoomReglerX.Value = PpmZuRegler(_ppmX); // 8.8.6-osm.144
      ZoomReglerY.Value = PpmZuRegler(_ppm); // 8.8.6-osm.144
      _zoomReglerSetzen = false; // 8.8.6-osm.144
      ZoomProzentX.Text = $"{_ppmX / PpmStandard * 100:0} %"; // 8.8.6-osm.144
      ZoomProzentY.Text = $"{_ppm / PpmStandard * 100:0} %"; // 8.8.6-osm.144
    }

    private void ZoomRegler_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) // 8.8.6-osm.144
    {
      if (_zoomReglerSetzen || ZoomProzentX == null) // 8.8.6-osm.144
        return; // 8.8.6-osm.144
      if (double.IsNaN(_zoomAltX)) // erster Schritt: Ausgangszoom fuer den Bildausschnitt merken // 8.8.6-osm.144
      {
        _zoomAltX = _ppmX; // 8.8.6-osm.144
        _zoomAltY = _ppm; // 8.8.6-osm.144
      }
      _ppmX = ReglerZuPpm(ZoomReglerX.Value); // 8.8.6-osm.144
      _ppm = ReglerZuPpm(ZoomReglerY.Value); // 8.8.6-osm.144
      ZoomProzentX.Text = $"{_ppmX / PpmStandard * 100:0} %"; // 8.8.6-osm.144
      ZoomProzentY.Text = $"{_ppm / PpmStandard * 100:0} %"; // 8.8.6-osm.144
      if (_zoomTimer == null) // 8.8.6-osm.144
      {
        _zoomTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) }; // 8.8.6-osm.144
        _zoomTimer.Tick += (s, a) => // 8.8.6-osm.144
        {
          _zoomTimer.Stop(); // 8.8.6-osm.144
          ZoomAnwenden(_zoomAltX, _zoomAltY); // 8.8.6-osm.144
          _zoomAltX = double.NaN; // 8.8.6-osm.144
          _zoomAltY = double.NaN; // 8.8.6-osm.144
        };
      }
      _zoomTimer.Stop(); // 8.8.6-osm.144
      _zoomTimer.Start(); // 8.8.6-osm.144
    }

    // neu zeichnen und den Bildausschnitt um die Mitte des sichtbaren Bereichs halten // 8.8.6-osm.144
    private void ZoomAnwenden(double altX, double altY) // 8.8.6-osm.144
    {
      ZoomAnwenden(altX, altY, new Point(Scroll.ViewportWidth / 2, Scroll.ViewportHeight / 2)); // 8.8.6-osm.144
    }

    private void ZoomAnwenden(double altX, double altY, Point bezug) // 8.8.6-osm.144
    {
      double fx = double.IsNaN(altX) || altX <= 0 ? 1 : _ppmX / altX; // 8.8.6-osm.144
      double fy = double.IsNaN(altY) || altY <= 0 ? 1 : _ppm / altY; // 8.8.6-osm.144
      double neuV = (bezug.Y + Scroll.VerticalOffset - TopOffset) * fy + TopOffset - bezug.Y; // 8.8.6-osm.144
      double neuH = (bezug.X + Scroll.HorizontalOffset - LeftOffset) * fx + LeftOffset - bezug.X; // 8.8.6-osm.144
      if (SelectedZug != null && Zugliste != null) // 8.8.6-osm.144
        RenderBildfahrplan(fullPlan: ChkFullPlan.IsChecked == true); // 8.8.6-osm.144
      Scroll.ScrollToVerticalOffset(Math.Max(0, neuV)); // 8.8.6-osm.144
      Scroll.ScrollToHorizontalOffset(Math.Max(0, neuH)); // 8.8.6-osm.144
      ZoomLeisteAktualisieren(); // 8.8.6-osm.144
    }

    private void Zoom100_Click(object sender, RoutedEventArgs e) // 8.8.6-osm.144
    {
      double altX = _ppmX, altY = _ppm; // 8.8.6-osm.144
      _ppmX = PpmStandard; // 8.8.6-osm.144
      _ppm = PpmStandard; // 8.8.6-osm.144
      ZoomAnwenden(altX, altY); // 8.8.6-osm.144
    }

    // ganzen Bildfahrplan in den sichtbaren Bereich einpassen (beide Richtungen getrennt) // 8.8.6-osm.144
    private void ZoomEinpassen_Click(object sender, RoutedEventArgs e) // 8.8.6-osm.144
    {
      if (SelectedZug == null || Zugliste == null || double.IsNaN(PlanCanvas.Width) || Scroll.ViewportWidth <= 0) // 8.8.6-osm.144
        return; // 8.8.6-osm.144
      // Breite und Hoehe wachsen etwa linear mit dem Zoom; die festen Raender (Beschriftung, Puffer) abziehen // 8.8.6-osm.144
      double inhaltB = Math.Max(1, PlanCanvas.Width - 200 - LeftOffset); // 8.8.6-osm.144
      double inhaltH = Math.Max(1, PlanCanvas.Height - 200 - TopOffset); // 8.8.6-osm.144
      double zielB = Math.Max(50, Scroll.ViewportWidth - LeftOffset - 120); // 8.8.6-osm.144
      double zielH = Math.Max(50, Scroll.ViewportHeight - TopOffset - 30); // 8.8.6-osm.144
      _ppmX = Math.Clamp(_ppmX * zielB / inhaltB, PpmMin, PpmMax); // 8.8.6-osm.144
      _ppm = Math.Clamp(_ppm * zielH / inhaltH, PpmMin, PpmMax); // 8.8.6-osm.144
      RenderBildfahrplan(fullPlan: ChkFullPlan.IsChecked == true); // 8.8.6-osm.144
      Scroll.ScrollToHorizontalOffset(0); // 8.8.6-osm.144
      Scroll.ScrollToVerticalOffset(0); // 8.8.6-osm.144
      ZoomLeisteAktualisieren(); // 8.8.6-osm.144
      _log.Info($"Bildfahrplan: eingepasst, Zoom horizontal {_ppmX / PpmStandard * 100:0} %, vertikal {_ppm / PpmStandard * 100:0} %"); // 8.8.6-osm.144
    }
  }
}
