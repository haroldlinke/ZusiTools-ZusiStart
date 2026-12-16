// BildfahrplanControl.Export.cs - Version: 8.8.6-osm.146 (2026-12-16) - neu: Bildfahrplan als PDF (A4/A3 quer, Originalgroesse), PNG oder JPG exportieren
using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ZusiStart.Controls
{
  // Export des ganzen Bildfahrplans (nicht nur des sichtbaren Ausschnitts) als Bild oder PDF // 8.8.6-osm.146
  // PDF ohne zusaetzliche Bibliothek: eine Seite mit dem Plan als JPEG-Bild // 8.8.6-osm.146
  public partial class BildfahrplanControl // 8.8.6-osm.146
  {
    private const double PdfDpi = 200; // Aufloesung des Bildes im PDF // 8.8.6-osm.146
    private const double MaxPixel = 50_000_000; // Obergrenze fuer die Bildgroesse (Speicher) // 8.8.6-osm.146

    private void OnExportieren(object sender, RoutedEventArgs e) // 8.8.6-osm.146
    {
      if (PlanCanvas.Children.Count == 0 || double.IsNaN(PlanCanvas.Width) || double.IsNaN(PlanCanvas.Height)) // 8.8.6-osm.146
      {
        MessageBox.Show("Bitte zuerst den Bildfahrplan erzeugen.", "Bildfahrplan"); // 8.8.6-osm.146
        return; // 8.8.6-osm.146
      }
      string zug = SelectedZug != null ? ZugAnzeigeName(SelectedZug) : "Zug"; // 8.8.6-osm.146
      var dlg = new Microsoft.Win32.SaveFileDialog // 8.8.6-osm.146
      {
        Title = "Bildfahrplan exportieren", // 8.8.6-osm.146
        FileName = $"Bildfahrplan_{string.Join("_", zug.Split(System.IO.Path.GetInvalidFileNameChars()))}_{DateTime.Now:yyyy-MM-dd}", // 8.8.6-osm.146
        Filter = "PDF, A4 quer (*.pdf)|*.pdf|PDF, A3 quer (*.pdf)|*.pdf|PDF, Originalgröße (*.pdf)|*.pdf|PNG-Bild (*.png)|*.png|JPG-Bild (*.jpg)|*.jpg", // 8.8.6-osm.146
        FilterIndex = 1, // 8.8.6-osm.146
        AddExtension = true, // 8.8.6-osm.146
      };
      if (dlg.ShowDialog(Window.GetWindow(this)) != true) // 8.8.6-osm.146
        return; // 8.8.6-osm.146
      try // 8.8.6-osm.146
      {
        var sw = System.Diagnostics.Stopwatch.StartNew(); // 8.8.6-osm.146
        string datei = dlg.FileName; // 8.8.6-osm.146
        switch (dlg.FilterIndex) // 8.8.6-osm.146
        {
          case 1: SpeicherePdf(datei, 842, 595); break; // A4 quer in Punkt // 8.8.6-osm.146
          case 2: SpeicherePdf(datei, 1191, 842); break; // A3 quer // 8.8.6-osm.146
          case 3: SpeicherePdf(datei, 0, 0); break; // Seite so gross wie der Plan // 8.8.6-osm.146
          case 4: SpeichereBild(datei, new PngBitmapEncoder(), 1.0); break; // 8.8.6-osm.146
          default: SpeichereBild(datei, new JpegBitmapEncoder { QualityLevel = 92 }, 1.0); break; // 8.8.6-osm.146
        }
        _log.Info($"Bildfahrplan exportiert: {datei} ({new FileInfo(datei).Length / 1024} KB, {sw.ElapsedMilliseconds} ms)"); // 8.8.6-osm.146
        if (MessageBox.Show($"Der Bildfahrplan wurde gespeichert:\n{datei}\n\nDatei jetzt öffnen?", "Bildfahrplan", MessageBoxButton.YesNo) == MessageBoxResult.Yes) // 8.8.6-osm.146
          System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(datei) { UseShellExecute = true }); // 8.8.6-osm.146
      }
      catch (Exception ex) // 8.8.6-osm.146
      {
        _log.Error($"Bildfahrplan exportieren: {ex}"); // 8.8.6-osm.146
        MessageBox.Show("Der Bildfahrplan konnte nicht gespeichert werden:\n" + ex.Message, "Bildfahrplan"); // 8.8.6-osm.146
      }
    }

    // ganzen Plan mit Hintergrund in ein Bild zeichnen; maszstab 1 = 96 dpi (Bildschirmgroesse) // 8.8.6-osm.146
    private BitmapSource PlanAlsBild(double maszstab) // 8.8.6-osm.146
    {
      double w = PlanCanvas.Width, h = PlanCanvas.Height; // 8.8.6-osm.146
      if (w * h * maszstab * maszstab > MaxPixel) // 8.8.6-osm.146
        maszstab = Math.Sqrt(MaxPixel / (w * h)); // 8.8.6-osm.146
      int pw = Math.Max(1, (int)Math.Ceiling(w * maszstab)); // 8.8.6-osm.146
      int ph = Math.Max(1, (int)Math.Ceiling(h * maszstab)); // 8.8.6-osm.146
      var dv = new DrawingVisual(); // 8.8.6-osm.146
      using (var dc = dv.RenderOpen()) // 8.8.6-osm.146
      {
        dc.PushTransform(new ScaleTransform(maszstab, maszstab)); // 8.8.6-osm.146
        dc.DrawRectangle(PlanCanvas.Background ?? Brushes.Black, null, new Rect(0, 0, w, h)); // 8.8.6-osm.146
        // VisualBrush statt RenderTargetBitmap(PlanCanvas): unabhaengig von Bildlaufposition und Lage im Fenster // 8.8.6-osm.146
        dc.DrawRectangle(new VisualBrush(PlanCanvas) { Stretch = Stretch.None, AlignmentX = AlignmentX.Left, AlignmentY = AlignmentY.Top, ViewboxUnits = BrushMappingMode.Absolute, Viewbox = new Rect(0, 0, w, h) }, null, new Rect(0, 0, w, h)); // 8.8.6-osm.146
        dc.Pop(); // 8.8.6-osm.146
      }
      var bmp = new RenderTargetBitmap(pw, ph, 96 * maszstab, 96 * maszstab, PixelFormats.Pbgra32); // 8.8.6-osm.146
      bmp.Render(dv); // 8.8.6-osm.146
      bmp.Freeze(); // 8.8.6-osm.146
      _log.Info($"Bildfahrplan exportieren: Plan {w:0} x {h:0}, Bild {pw} x {ph} Pixel"); // 8.8.6-osm.146
      return bmp; // 8.8.6-osm.146
    }

    private void SpeichereBild(string datei, BitmapEncoder encoder, double maszstab) // 8.8.6-osm.146
    {
      encoder.Frames.Add(BitmapFrame.Create(PlanAlsBild(maszstab))); // 8.8.6-osm.146
      using var fs = File.Create(datei); // 8.8.6-osm.146
      encoder.Save(fs); // 8.8.6-osm.146
    }

    // PDF mit einer Seite (seiteB x seiteH in Punkt; 0 = Groesse des Plans), Plan eingepasst mit Rand // 8.8.6-osm.146
    private void SpeicherePdf(string datei, double seiteB, double seiteH) // 8.8.6-osm.146
    {
      double w = PlanCanvas.Width, h = PlanCanvas.Height; // 8.8.6-osm.146
      double rand = 20; // Punkt // 8.8.6-osm.146
      if (seiteB <= 0 || seiteH <= 0) // Originalgroesse: 96 Pixel = 72 Punkt // 8.8.6-osm.146
      {
        seiteB = w * 72.0 / 96.0 + 2 * rand; // 8.8.6-osm.146
        seiteH = h * 72.0 / 96.0 + 2 * rand; // 8.8.6-osm.146
      }
      double passt = Math.Min((seiteB - 2 * rand) / w, (seiteH - 2 * rand) / h); // Punkt je Plan-Pixel // 8.8.6-osm.146
      double bildB = w * passt, bildH = h * passt; // 8.8.6-osm.146
      double x0 = (seiteB - bildB) / 2, y0 = (seiteH - bildH) / 2; // 8.8.6-osm.146
      // Bildaufloesung: PdfDpi bezogen auf die gedruckte Groesse, hoechstens 2-fache Bildschirmgroesse // 8.8.6-osm.146
      double maszstab = Math.Min(2.0, bildB / 72.0 * PdfDpi / w); // 8.8.6-osm.146
      maszstab = Math.Max(maszstab, 0.25); // 8.8.6-osm.146

      var bild = PlanAlsBild(maszstab); // 8.8.6-osm.146
      byte[] jpg; // 8.8.6-osm.146
      using (var ms = new MemoryStream()) // 8.8.6-osm.146
      {
        var enc = new JpegBitmapEncoder { QualityLevel = 90 }; // 8.8.6-osm.146
        enc.Frames.Add(BitmapFrame.Create(new FormatConvertedBitmap(bild, PixelFormats.Bgr24, null, 0))); // 8.8.6-osm.146
        enc.Save(ms); // 8.8.6-osm.146
        jpg = ms.ToArray(); // 8.8.6-osm.146
      }
      SchreibePdf(datei, jpg, bild.PixelWidth, bild.PixelHeight, seiteB, seiteH, x0, y0, bildB, bildH, SelectedZug != null ? "Bildfahrplan " + ZugAnzeigeName(SelectedZug) : "Bildfahrplan"); // 8.8.6-osm.146
    }

    // minimales PDF 1.4: Katalog, Seiten, eine Seite, Inhalt, JPEG-Bild (DCTDecode), Info // 8.8.6-osm.146
    private static void SchreibePdf(string datei, byte[] jpg, int px, int py, double seiteB, double seiteH, double x, double y, double b, double h, string titel) // 8.8.6-osm.146
    {
      string F(double d) => d.ToString("0.###", CultureInfo.InvariantCulture); // 8.8.6-osm.146
      var latin = Encoding.Latin1; // 8.8.6-osm.146
      using var fs = File.Create(datei); // 8.8.6-osm.146
      var offsets = new long[7]; // 8.8.6-osm.146
      void Text(string s) { var bytes = latin.GetBytes(s); fs.Write(bytes, 0, bytes.Length); } // 8.8.6-osm.146
      string inhalt = $"q {F(b)} 0 0 {F(h)} {F(x)} {F(y)} cm /Im1 Do Q"; // 8.8.6-osm.146
      string titelPdf = titel.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)"); // 8.8.6-osm.146

      Text("%PDF-1.4\n%âãÏÓ\n"); // 8.8.6-osm.146
      offsets[1] = fs.Position; Text("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n"); // 8.8.6-osm.146
      offsets[2] = fs.Position; Text("2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n"); // 8.8.6-osm.146
      offsets[3] = fs.Position; Text($"3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {F(seiteB)} {F(seiteH)}] /Resources << /XObject << /Im1 5 0 R >> >> /Contents 4 0 R >>\nendobj\n"); // 8.8.6-osm.146
      offsets[4] = fs.Position; Text($"4 0 obj\n<< /Length {inhalt.Length} >>\nstream\n{inhalt}\nendstream\nendobj\n"); // 8.8.6-osm.146
      offsets[5] = fs.Position; Text($"5 0 obj\n<< /Type /XObject /Subtype /Image /Width {px} /Height {py} /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {jpg.Length} >>\nstream\n"); // 8.8.6-osm.146
      fs.Write(jpg, 0, jpg.Length); // 8.8.6-osm.146
      Text("\nendstream\nendobj\n"); // 8.8.6-osm.146
      offsets[6] = fs.Position; Text($"6 0 obj\n<< /Title ({titelPdf}) /Producer (ZusiStart) /CreationDate (D:{DateTime.Now:yyyyMMddHHmmss}) >>\nendobj\n"); // 8.8.6-osm.146
      long xref = fs.Position; // 8.8.6-osm.146
      var sb = new StringBuilder(); // 8.8.6-osm.146
      sb.Append("xref\n0 7\n0000000000 65535 f \n"); // 8.8.6-osm.146
      for (int i = 1; i <= 6; i++) // 8.8.6-osm.146
        sb.Append(offsets[i].ToString("0000000000", CultureInfo.InvariantCulture)).Append(" 00000 n \n"); // 8.8.6-osm.146
      sb.Append($"trailer\n<< /Size 7 /Root 1 0 R /Info 6 0 R >>\nstartxref\n{xref}\n%%EOF\n"); // 8.8.6-osm.146
      Text(sb.ToString()); // 8.8.6-osm.146
    }
  }
}
