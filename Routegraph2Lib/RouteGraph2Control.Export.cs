// RouteGraph2Control.Export.cs - Version: 8.8.6-osm.177 (2026-12-19) - neu: sichtbaren Ausschnitt des Routegraphen exportieren (PDF/SVG als Vektorgrafik mit OSM-Karte als Bild dahinter, PNG, JPG)
using System; // 8.8.6-osm.177
using System.Collections.Generic; // 8.8.6-osm.177
using System.Globalization; // 8.8.6-osm.177
using System.Windows; // 8.8.6-osm.177
using System.Windows.Controls; // 8.8.6-osm.177
using System.Windows.Input; // 8.8.6-osm.177
using System.Windows.Media; // 8.8.6-osm.177
using System.Windows.Media.Imaging; // 8.8.6-osm.177

namespace ZusiCLIProject.Routegraph2 // 8.8.6-osm.177
{
  public partial class RouteGraph2Control // 8.8.6-osm.177
  {
    private const double ExportMaxPixel = 60_000_000; // Obergrenze fuer Bilder (Speicher) // 8.8.6-osm.177

    // Tag des Menuepunkts: "pdf:a4", "pdf:a3", "pdf:0" (Originalgroesse), "svg", "png:<Faktor>", "jpg:<Faktor>"
    private void Exportieren_Click(object sender, RoutedEventArgs e) // 8.8.6-osm.177
    {
      if (sender is not MenuItem mi || mi.Tag is not string tag) // 8.8.6-osm.177
        return; // 8.8.6-osm.177
      if (m_streckeView.m_scaler.Content is not StreckeScene || m_streckeView.ViewportWidth <= 0 || m_streckeView.ViewportHeight <= 0) // 8.8.6-osm.177
      {
        System.Windows.MessageBox.Show("Es wird gerade kein Routegraph angezeigt.", "Routegraph exportieren", MessageBoxButton.OK, MessageBoxImage.Information); // 8.8.6-osm.177
        return; // 8.8.6-osm.177
      }
      string[] teile = tag.Split(':'); // 8.8.6-osm.177
      string art = teile[0]; // 8.8.6-osm.177
      string arg = teile.Length > 1 ? teile[1] : ""; // 8.8.6-osm.177
      var dlg = new Microsoft.Win32.SaveFileDialog // 8.8.6-osm.177
      {
        Title = "Routegraph exportieren", // 8.8.6-osm.177
        FileName = $"Routegraph_{DateTime.Now:yyyyMMdd_HHmm}", // 8.8.6-osm.177
        Filter = art switch // 8.8.6-osm.177
        {
          "pdf" => "PDF-Datei (*.pdf)|*.pdf", // 8.8.6-osm.177
          "svg" => "SVG-Grafik (*.svg)|*.svg", // 8.8.6-osm.177
          "png" => "PNG-Bild (*.png)|*.png", // 8.8.6-osm.177
          _ => "JPG-Bild (*.jpg)|*.jpg", // 8.8.6-osm.177
        },
      };
      if (dlg.ShowDialog() != true) // 8.8.6-osm.177
        return; // 8.8.6-osm.177
      var sw = System.Diagnostics.Stopwatch.StartNew(); // 8.8.6-osm.177
      Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait; // 8.8.6-osm.177
      try // 8.8.6-osm.177
      {
        Rect ansicht = new Rect(0, 0, m_streckeView.ViewportWidth, m_streckeView.ViewportHeight); // 8.8.6-osm.177
        double faktor = 2; // 8.8.6-osm.177
        if (art == "png" || art == "jpg") // 8.8.6-osm.177
          faktor = double.TryParse(arg, NumberStyles.Float, CultureInfo.InvariantCulture, out double f) && f > 0 ? f : 1; // 8.8.6-osm.177
        double flaeche = ansicht.Width * ansicht.Height; // 8.8.6-osm.177
        if (flaeche * faktor * faktor > ExportMaxPixel) // 8.8.6-osm.177
          faktor = Math.Max(0.25, Math.Sqrt(ExportMaxPixel / flaeche)); // 8.8.6-osm.177

        var exp = ErstelleExport(ansicht, faktor); // 8.8.6-osm.177
        switch (art) // 8.8.6-osm.177
        {
          case "pdf": // 8.8.6-osm.177
            double b = arg == "a3" ? 841.89 : arg == "a4" ? 595.28 : 0; // 8.8.6-osm.177
            double h = arg == "a3" ? 1190.55 : arg == "a4" ? 841.89 : 0; // 8.8.6-osm.177
            exp.SpeicherePdf(dlg.FileName, b, h, $"{exp.Titel}  -  {DateTime.Now:dd.MM.yyyy HH:mm}"); // 8.8.6-osm.177
            break; // 8.8.6-osm.177
          case "svg": // 8.8.6-osm.177
            exp.SpeichereSvg(dlg.FileName); // 8.8.6-osm.177
            break; // 8.8.6-osm.177
          case "png": // 8.8.6-osm.177
            exp.SpeichereBild(dlg.FileName, new PngBitmapEncoder(), faktor); // 8.8.6-osm.177
            break; // 8.8.6-osm.177
          default: // 8.8.6-osm.177
            exp.SpeichereBild(dlg.FileName, new JpegBitmapEncoder { QualityLevel = 92 }, faktor); // 8.8.6-osm.177
            break; // 8.8.6-osm.177
        }
        Log.Info($"Routegraph exportiert ({tag}, Faktor {faktor:0.##}): {dlg.FileName}, {exp.Elemente.Count} Elemente, Karte {(exp.HintergrundBild != null ? "mit" : "ohne")}, {sw.ElapsedMilliseconds} ms"); // 8.8.6-osm.177
      }
      catch (Exception ex) // 8.8.6-osm.177
      {
        Log.Error("Routegraph exportieren: " + ex); // 8.8.6-osm.177
        System.Windows.MessageBox.Show("Der Routegraph konnte nicht exportiert werden:\r\n" + ex.Message, "Routegraph exportieren", MessageBoxButton.OK, MessageBoxImage.Error); // 8.8.6-osm.177
      }
      finally // 8.8.6-osm.177
      {
        Mouse.OverrideCursor = null; // 8.8.6-osm.177
      }
    }

    /// <summary>Sichtbaren Ausschnitt (Ansichtskoordinaten) mit Legende, Karte, Massstab und Quellenhinweis einsammeln.</summary>
    private VektorExport ErstelleExport(Rect ansicht, double kartenFaktor) // 8.8.6-osm.177
    {
      double legendeHoehe = m_legendeStreifen.Visibility == Visibility.Visible ? m_legendeStreifen.ActualHeight : 0; // 8.8.6-osm.177
      var bereich = new Rect(ansicht.X, ansicht.Y - legendeHoehe, ansicht.Width, ansicht.Height + legendeHoehe); // 8.8.6-osm.177
      var exp = new VektorExport(bereich) // 8.8.6-osm.177
      {
        Titel = "Routegraph", // 8.8.6-osm.177
        MeterJeEinheit = m_streckeView.MeterJeBildpunkt(), // 8.8.6-osm.177
      };

      // Karte als Bild hinter den Vektoren
      var karte = m_streckeView.KarteAlsBild(ansicht, kartenFaktor); // 8.8.6-osm.177
      if (karte != null) // 8.8.6-osm.177
      {
        exp.HintergrundBild = karte; // 8.8.6-osm.177
        exp.HintergrundBildRect = ansicht; // 8.8.6-osm.177
      }

      // Gleise, Beschriftungen, Zugmarker, Fahrstrassen ... (die Kartenebene liegt schon im Bild)
      exp.Sammle(m_streckeView.m_scaler, m_streckeView, d => d is OsmBackgroundLayer); // 8.8.6-osm.177
      if (legendeHoehe > 0) // 8.8.6-osm.177
      {
        exp.FuegeRechteck(new Rect(bereich.X, bereich.Y, bereich.Width, legendeHoehe), Colors.White); // 8.8.6-osm.177
        exp.Sammle(m_legendeView, m_streckeView); // 8.8.6-osm.177
        exp.FuegeLinie(new[] { new Point(ansicht.Left, ansicht.Top), new Point(ansicht.Right, ansicht.Top) }, Colors.LightGray, 1); // 8.8.6-osm.177
      }

      // Massstabsleiste unten links
      double mpp = exp.MeterJeEinheit; // 8.8.6-osm.177
      if (mpp > 0) // 8.8.6-osm.177
      {
        double ziel = 120 * mpp; // etwa 120 Bildpunkte // 8.8.6-osm.177
        double basis = Math.Pow(10, Math.Floor(Math.Log10(ziel))); // 8.8.6-osm.177
        double meter = basis; // 8.8.6-osm.177
        foreach (double k in new[] { 1.0, 2.0, 5.0 }) // 8.8.6-osm.177
          if (k * basis <= ziel) meter = k * basis; // 8.8.6-osm.177
        double laenge = meter / mpp; // 8.8.6-osm.177
        string text = meter >= 1000 ? $"{(meter / 1000).ToString("0.###", CultureInfo.GetCultureInfo("de-DE"))} km" : $"{meter:0} m"; // 8.8.6-osm.177
        double x0 = ansicht.Left + 10, y0 = ansicht.Bottom - 12; // 8.8.6-osm.177
        exp.FuegeRechteck(new Rect(x0 - 4, y0 - 20, Math.Max(laenge, VektorExport.TextBreite(text, 11)) + 8, 26), Color.FromArgb(200, 255, 255, 255)); // 8.8.6-osm.177
        exp.FuegeLinie(new[] { new Point(x0, y0 - 5), new Point(x0, y0), new Point(x0 + laenge, y0), new Point(x0 + laenge, y0 - 5) }, Colors.Black, 1.5); // 8.8.6-osm.177
        exp.FuegeText(text, x0, y0 - 8, 11, Colors.Black); // 8.8.6-osm.177
      }

      // Quellenhinweis, von der OSM-Lizenz (ODbL) vorgeschrieben
      if (karte != null) // 8.8.6-osm.177
      {
        const string quelle = "© OpenStreetMap-Mitwirkende"; // 8.8.6-osm.177
        double tb = VektorExport.TextBreite(quelle, 10); // 8.8.6-osm.177
        double x = ansicht.Right - tb - 8, y = ansicht.Bottom - 6; // 8.8.6-osm.177
        exp.FuegeRechteck(new Rect(x - 3, y - 12, tb + 6, 16), Color.FromArgb(200, 255, 255, 255)); // 8.8.6-osm.177
        exp.FuegeText(quelle, x, y, 10, Color.FromRgb(60, 60, 60)); // 8.8.6-osm.177
      }
      return exp; // 8.8.6-osm.177
    }
  }
}
