// BildfahrplanControl.Zoom.cs - Version: 8.8.6-osm.149 (2026-12-16) - aktiver Regler hervorgehoben, Mausrad bewegt den Regler, helle Schrift der Checkboxen
// BildfahrplanControl.Zoom.cs - Version: 8.8.6-osm.144 (2026-12-16) - neu: Zoomleiste mit getrennten Reglern fuer Strecke (horizontal) und Zeit (vertikal)
using System;
using System.Windows;
using System.Windows.Controls; // 8.8.6-osm.149
using System.Windows.Input; // 8.8.6-osm.149
using System.Windows.Media; // 8.8.6-osm.149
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

    private Slider _aktiverRegler; // Regler mit Fokus: Mausrad bewegt ihn // 8.8.6-osm.149
    private static readonly Brush AktivHintergrund = new SolidColorBrush(Color.FromRgb(0xFF, 0xD8, 0x60)); // 8.8.6-osm.149
    private static readonly Brush AktivRahmen = new SolidColorBrush(Color.FromRgb(0xFF, 0x8C, 0x00)); // 8.8.6-osm.149

    // einmal im Konstruktor: Mausrad und Hervorhebung der Zoomregler, helle Schrift an den Checkboxen // 8.8.6-osm.149
    private void ZoomLeisteEinrichten() // 8.8.6-osm.149
    {
      foreach (var cb in new[] { ChkFullPlan, ChkAutoErzeugen, ChkGleise }) // auf dem dunklen Kopf schlecht lesbar // 8.8.6-osm.149
        cb.Foreground = Brushes.White; // 8.8.6-osm.149
      foreach (var regler in new[] { ZoomReglerX, ZoomReglerY }) // 8.8.6-osm.149
      {
        regler.Focusable = true; // 8.8.6-osm.149
        regler.Padding = new Thickness(2, 0, 2, 0); // 8.8.6-osm.149
        regler.GotKeyboardFocus += (s, e) => { _aktiverRegler = regler; ReglerHervorheben(); }; // 8.8.6-osm.149
        regler.LostKeyboardFocus += (s, e) => { if (_aktiverRegler == regler) _aktiverRegler = null; ReglerHervorheben(); }; // 8.8.6-osm.149
        regler.MouseEnter += (s, e) => ReglerHervorheben(); // 8.8.6-osm.149
        regler.MouseLeave += (s, e) => ReglerHervorheben(); // 8.8.6-osm.149
        regler.PreviewMouseDown += (s, e) => regler.Focus(); // Klick auf den Regler macht ihn aktiv // 8.8.6-osm.149
      }
      Scroll.PreviewMouseDown += (s, e) => // Klick in den Plan: Regler nicht mehr aktiv // 8.8.6-osm.149
      {
        if (_aktiverRegler != null) // 8.8.6-osm.149
          Scroll.Focus(); // 8.8.6-osm.149
      };
      ReglerHervorheben(); // 8.8.6-osm.149
    }

    // aktiven Regler (Fokus) kraeftig, Regler unter der Maus leicht hervorheben // 8.8.6-osm.149
    private void ReglerHervorheben() // 8.8.6-osm.149
    {
      foreach (var (regler, prozent) in new[] { (ZoomReglerX, ZoomProzentX), (ZoomReglerY, ZoomProzentY) }) // 8.8.6-osm.149
      {
        bool aktiv = regler == _aktiverRegler; // 8.8.6-osm.149
        regler.Background = aktiv ? AktivHintergrund : regler.IsMouseOver ? new SolidColorBrush(Color.FromArgb(0x60, 0xFF, 0xD8, 0x60)) : Brushes.Transparent; // 8.8.6-osm.149
        prozent.FontWeight = aktiv ? FontWeights.Bold : FontWeights.Normal; // 8.8.6-osm.149
      }
      ZoomLeiste.BorderBrush = _aktiverRegler != null ? AktivRahmen : Brushes.LightGray; // 8.8.6-osm.149
      ZoomLeiste.BorderThickness = new Thickness(_aktiverRegler != null ? 2 : 1); // 8.8.6-osm.149
    }

    // Mausrad: ueber einem Regler oder bei aktivem Regler bewegt es den Regler (ohne Strg) // 8.8.6-osm.149
    private bool ZoomReglerMausrad(MouseWheelEventArgs e) // 8.8.6-osm.149
    {
      Slider regler = ZoomReglerX.IsMouseOver ? ZoomReglerX : ZoomReglerY.IsMouseOver ? ZoomReglerY : _aktiverRegler; // 8.8.6-osm.149
      if (regler == null) // 8.8.6-osm.149
        return false; // 8.8.6-osm.149
      regler.Value = Math.Clamp(regler.Value + (e.Delta > 0 ? 2 : -2), regler.Minimum, regler.Maximum); // 8.8.6-osm.149
      e.Handled = true; // 8.8.6-osm.149
      return true; // 8.8.6-osm.149
    }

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
