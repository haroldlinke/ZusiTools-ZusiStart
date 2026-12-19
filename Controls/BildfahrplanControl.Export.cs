// BildfahrplanControl.Export.cs - Version: 8.8.6-osm.175 (2026-12-19) - Aufruf aus dem Menue Exportieren, Dateityp aus dem Menuepunkt vorgewaehlt
// BildfahrplanControl.Export.cs - Version: 8.8.6-osm.160 (2026-12-16) - fixierte Leisten beim Export an ihren eigentlichen Platz
// BildfahrplanControl.Export.cs - Version: 8.8.6-osm.148 (2026-12-16) - PDF als Vektorgrafik (BildfahrplanControl.Vektor.cs), neuer Dateityp SVG
// BildfahrplanControl.Export.cs - Version: 8.8.6-osm.147 (2026-12-16) - ganzer Inhalt (auch ueberstehende Stationsnamen), keine doppelte Vergroesserung, A4/A3 quer auf mehrere Seiten mit Stationskopf und Seitenzahl
// BildfahrplanControl.Export.cs - Version: 8.8.6-osm.146 (2026-12-16) - neu: Bildfahrplan als PDF (A4/A3 quer, Originalgroesse), PNG oder JPG exportieren
using System;
using System.Collections.Generic; // 8.8.6-osm.147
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
      int format = 1; // Dateityp aus dem Menuepunkt (Tag 1..6 = Reihenfolge im Filter) // 8.8.6-osm.175
      if ((sender as FrameworkElement)?.Tag is string tag && int.TryParse(tag, out int f) && f >= 1 && f <= 6) // 8.8.6-osm.175
        format = f; // 8.8.6-osm.175
      var dlg = new Microsoft.Win32.SaveFileDialog // 8.8.6-osm.146
      {
        Title = "Bildfahrplan exportieren", // 8.8.6-osm.146
        FileName = $"Bildfahrplan_{string.Join("_", zug.Split(System.IO.Path.GetInvalidFileNameChars()))}_{DateTime.Now:yyyy-MM-dd}", // 8.8.6-osm.146
        //Filter = "PDF, A4 quer (*.pdf)|*.pdf|PDF, A3 quer (*.pdf)|*.pdf|PDF, Originalgröße (*.pdf)|*.pdf|PNG-Bild (*.png)|*.png|JPG-Bild (*.jpg)|*.jpg", // 8.8.6-osm.146 // 8.8.6-osm.148
        Filter = "PDF, A4 quer (*.pdf)|*.pdf|PDF, A3 quer (*.pdf)|*.pdf|PDF, Originalgröße (*.pdf)|*.pdf|SVG-Vektorgrafik (*.svg)|*.svg|PNG-Bild (*.png)|*.png|JPG-Bild (*.jpg)|*.jpg", // 8.8.6-osm.148
        //FilterIndex = 1, // 8.8.6-osm.146 // 8.8.6-osm.175
        FilterIndex = format, // 8.8.6-osm.175
        AddExtension = true, // 8.8.6-osm.146
      };
      if (dlg.ShowDialog(Window.GetWindow(this)) != true) // 8.8.6-osm.146
        return; // 8.8.6-osm.146
      try // 8.8.6-osm.146
      {
        using var leisten = LeistenFuerExport(); // fixierte Leisten fuer den Export an ihren Platz // 8.8.6-osm.160
        var sw = System.Diagnostics.Stopwatch.StartNew(); // 8.8.6-osm.146
        string datei = dlg.FileName; // 8.8.6-osm.146
        switch (dlg.FilterIndex) // 8.8.6-osm.146
        {
          //case 1: SpeicherePdf(datei, 842, 595); break; // A4 quer in Punkt // 8.8.6-osm.146 // 8.8.6-osm.148
          //case 2: SpeicherePdf(datei, 1191, 842); break; // A3 quer // 8.8.6-osm.146 // 8.8.6-osm.148
          //case 3: SpeicherePdf(datei, 0, 0); break; // Seite so gross wie der Plan // 8.8.6-osm.146 // 8.8.6-osm.148
          //case 4: SpeichereBild(datei, new PngBitmapEncoder(), 1.0); break; // 8.8.6-osm.146 // 8.8.6-osm.148
          case 1: SpeichereVektorPdf(datei, 842, 595); break; // A4 quer in Punkt, als Vektorgrafik (Bild-PDF SpeicherePdf bleibt als Reserve) // 8.8.6-osm.148
          case 2: SpeichereVektorPdf(datei, 1191, 842); break; // A3 quer // 8.8.6-osm.148
          case 3: SpeichereVektorPdf(datei, 0, 0); break; // Seite so gross wie der Plan // 8.8.6-osm.148
          case 4: SpeichereSvg(datei); break; // 8.8.6-osm.148
          case 5: SpeichereBild(datei, new PngBitmapEncoder(), 1.0); break; // 8.8.6-osm.148
          default: SpeichereBild(datei, new JpegBitmapEncoder { QualityLevel = 92 }, 1.0); break; // 8.8.6-osm.146
        }
        leisten.Dispose(); // Leisten vor der Rueckfrage wieder fixieren // 8.8.6-osm.160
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

    // sichtbarer Inhalt des Plans: Zeichenflaeche plus alles, was darueber hinausragt (z. B. schraege Stationsnamen rechts) // 8.8.6-osm.147
    private Rect PlanBereich() // 8.8.6-osm.147
    {
      var r = new Rect(0, 0, PlanCanvas.Width, PlanCanvas.Height); // 8.8.6-osm.147
      Rect inhalt = VisualTreeHelper.GetDescendantBounds(PlanCanvas); // 8.8.6-osm.147
      if (!inhalt.IsEmpty) // 8.8.6-osm.147
        r.Union(inhalt); // 8.8.6-osm.147
      r.Intersect(new Rect(-50, -50, PlanCanvas.Width + 1000, PlanCanvas.Height + 1000)); // Ausreisser begrenzen // 8.8.6-osm.147
      r = new Rect(Math.Floor(r.X), Math.Floor(r.Y), Math.Ceiling(r.Width) + 10, Math.Ceiling(r.Height) + 5); // 8.8.6-osm.147
      return r; // 8.8.6-osm.147
    }

    // Ausschnitt des Plans in ein Bild zeichnen; maszstab = Bildpixel je Planpixel // 8.8.6-osm.147
    private BitmapSource PlanAlsBild(Rect bereich, double maszstab) // 8.8.6-osm.147
    {
      double w = bereich.Width, h = bereich.Height; // 8.8.6-osm.147
      if (w * h * maszstab * maszstab > MaxPixel) // 8.8.6-osm.147
        maszstab = Math.Sqrt(MaxPixel / (w * h)); // 8.8.6-osm.147
      int pw = Math.Max(1, (int)Math.Ceiling(w * maszstab)); // 8.8.6-osm.147
      int ph = Math.Max(1, (int)Math.Ceiling(h * maszstab)); // 8.8.6-osm.147
      var dv = new DrawingVisual(); // 8.8.6-osm.147
      using (var dc = dv.RenderOpen()) // 8.8.6-osm.147
      {
        dc.PushTransform(new ScaleTransform(maszstab, maszstab)); // 8.8.6-osm.147
        dc.DrawRectangle(PlanCanvas.Background ?? Brushes.Black, null, new Rect(0, 0, w, h)); // 8.8.6-osm.147
        dc.DrawRectangle(new VisualBrush(PlanCanvas) { Stretch = Stretch.Fill, ViewboxUnits = BrushMappingMode.Absolute, Viewbox = bereich }, null, new Rect(0, 0, w, h)); // 8.8.6-osm.147
        dc.Pop(); // 8.8.6-osm.147
      }
      // 96 dpi: die Vergroesserung steckt schon in der Transformation (vorher doppelt) // 8.8.6-osm.147
      var bmp = new RenderTargetBitmap(pw, ph, 96, 96, PixelFormats.Pbgra32); // 8.8.6-osm.147
      bmp.Render(dv); // 8.8.6-osm.147
      bmp.Freeze(); // 8.8.6-osm.147
      return bmp; // 8.8.6-osm.147
    }

    private BitmapSource PlanAlsBild(double maszstab) // 8.8.6-osm.147
    {
      Rect b = PlanBereich(); // 8.8.6-osm.147
      var bmp = PlanAlsBild(b, maszstab); // 8.8.6-osm.147
      _log.Info($"Bildfahrplan exportieren: Plan {b.Width:0} x {b.Height:0}, Bild {bmp.PixelWidth} x {bmp.PixelHeight} Pixel"); // 8.8.6-osm.147
      return bmp; // 8.8.6-osm.147
    }

    private void SpeichereBild(string datei, BitmapEncoder encoder, double maszstab) // 8.8.6-osm.147
    {
      BitmapSource bild = PlanAlsBild(maszstab); // 8.8.6-osm.147
      if (encoder is JpegBitmapEncoder) // JPG ohne Alphakanal // 8.8.6-osm.147
        bild = new FormatConvertedBitmap(bild, PixelFormats.Bgr24, null, 0); // 8.8.6-osm.147
      encoder.Frames.Add(BitmapFrame.Create(bild)); // 8.8.6-osm.147
      using var fs = File.Create(datei); // 8.8.6-osm.147
      encoder.Save(fs); // 8.8.6-osm.147
    }

    private static byte[] AlsJpeg(BitmapSource bild) // 8.8.6-osm.147
    {
      using var ms = new MemoryStream(); // 8.8.6-osm.147
      var enc = new JpegBitmapEncoder { QualityLevel = 90 }; // 8.8.6-osm.147
      enc.Frames.Add(BitmapFrame.Create(new FormatConvertedBitmap(bild, PixelFormats.Bgr24, null, 0))); // 8.8.6-osm.147
      enc.Save(ms); // 8.8.6-osm.147
      return ms.ToArray(); // 8.8.6-osm.147
    }

    private class PdfBild { public byte[] Jpg; public int Px, Py; } // 8.8.6-osm.147
    private class PdfSeite { public List<(int Bild, double X, double Y, double B, double H)> Bilder = new(); public string Fusszeile; } // 8.8.6-osm.147

    // PDF: seiteB x seiteH in Punkt; 0 = eine Seite in Originalgroesse. // 8.8.6-osm.147
    // Feste Seitengroesse: Plan auf Seitenbreite, Zeitachse auf mehrere Seiten verteilt, Stationskopf auf jeder Seite // 8.8.6-osm.147
    private void SpeicherePdf(string datei, double seiteB, double seiteH) // 8.8.6-osm.147
    {
      Rect b = PlanBereich(); // 8.8.6-osm.147
      const double rand = 20; // Punkt // 8.8.6-osm.147
      string titel = SelectedZug != null ? "Bildfahrplan " + ZugAnzeigeName(SelectedZug) : "Bildfahrplan"; // 8.8.6-osm.147
      var bilder = new List<PdfBild>(); // 8.8.6-osm.147
      var seiten = new List<PdfSeite>(); // 8.8.6-osm.147
      int NeuesBild(Rect bereich, double ptJePx) // 8.8.6-osm.147
      {
        double maszstab = Math.Clamp(ptJePx / 72.0 * PdfDpi, 0.5, 3.0); // Bildpixel je Planpixel fuer PdfDpi // 8.8.6-osm.147
        var bmp = PlanAlsBild(bereich, maszstab); // 8.8.6-osm.147
        bilder.Add(new PdfBild { Jpg = AlsJpeg(bmp), Px = bmp.PixelWidth, Py = bmp.PixelHeight }); // 8.8.6-osm.147
        return bilder.Count - 1; // 8.8.6-osm.147
      }

      if (seiteB <= 0 || seiteH <= 0) // Originalgroesse: 96 Pixel = 72 Punkt, eine Seite // 8.8.6-osm.147
      {
        double s = 72.0 / 96.0; // 8.8.6-osm.147
        seiteB = b.Width * s + 2 * rand; // 8.8.6-osm.147
        seiteH = b.Height * s + 2 * rand; // 8.8.6-osm.147
        var seite = new PdfSeite(); // 8.8.6-osm.147
        seite.Bilder.Add((NeuesBild(b, s), rand, rand, b.Width * s, b.Height * s)); // 8.8.6-osm.147
        seiten.Add(seite); // 8.8.6-osm.147
      }
      else // 8.8.6-osm.147
      {
        double fuss = 14; // Platz fuer die Seitenzahl // 8.8.6-osm.147
        double s = (seiteB - 2 * rand) / b.Width; // Punkt je Planpixel: volle Seitenbreite // 8.8.6-osm.147
        double schnitt = Math.Clamp(TopOffset - 12, b.Top + 1, b.Bottom - 1); // Kopf mit Stationsnamen und km bis knapp ueber der ersten Zeitlinie // 8.8.6-osm.147
        var kopf = new Rect(b.Left, b.Top, b.Width, schnitt - b.Top); // 8.8.6-osm.147
        double kopfPt = kopf.Height * s; // 8.8.6-osm.147
        double proSeitePx = (seiteH - 2 * rand - fuss - kopfPt) / s; // Zeitachse je Seite in Planpixeln // 8.8.6-osm.147
        if (proSeitePx < 100) // Kopf zu hoch fuer die Seite: Plan verkleinern // 8.8.6-osm.147
        {
          s = (seiteH - 2 * rand - fuss) / (kopf.Height + 100); // 8.8.6-osm.147
          kopfPt = kopf.Height * s; // 8.8.6-osm.147
          proSeitePx = 100; // 8.8.6-osm.147
        }
        int kopfBild = NeuesBild(kopf, s); // einmal, auf jeder Seite verwendet // 8.8.6-osm.147
        double koerperH = b.Bottom - schnitt; // 8.8.6-osm.147
        int anzahl = Math.Max(1, (int)Math.Ceiling(koerperH / proSeitePx)); // 8.8.6-osm.147
        for (int i = 0; i < anzahl; i++) // 8.8.6-osm.147
        {
          double y0 = schnitt + i * proSeitePx; // 8.8.6-osm.147
          double hoehe = Math.Min(proSeitePx, b.Bottom - y0); // 8.8.6-osm.147
          var teil = new Rect(b.Left, y0, b.Width, hoehe); // 8.8.6-osm.147
          var seite = new PdfSeite { Fusszeile = $"{titel}  -  Seite {i + 1} von {anzahl}" }; // 8.8.6-osm.147
          double oben = seiteH - rand; // PDF zaehlt von unten // 8.8.6-osm.147
          seite.Bilder.Add((kopfBild, rand, oben - kopfPt, b.Width * s, kopfPt)); // 8.8.6-osm.147
          seite.Bilder.Add((NeuesBild(teil, s), rand, oben - kopfPt - hoehe * s, b.Width * s, hoehe * s)); // 8.8.6-osm.147
          seiten.Add(seite); // 8.8.6-osm.147
        }
      }
      _log.Info($"Bildfahrplan exportieren: PDF {seiteB:0} x {seiteH:0} pt, {seiten.Count} Seite(n), Plan {b.Width:0} x {b.Height:0}"); // 8.8.6-osm.147
      SchreibePdf(datei, bilder, seiten, seiteB, seiteH, titel); // 8.8.6-osm.147
    }

    // PDF 1.4: Katalog, Seitenbaum, Schrift (Helvetica fuer die Fusszeile), Bilder (JPEG/DCTDecode), je Seite Inhalt und Seite // 8.8.6-osm.147
    private static void SchreibePdf(string datei, List<PdfBild> bilder, List<PdfSeite> seiten, double seiteB, double seiteH, string titel) // 8.8.6-osm.147
    {
      string F(double d) => d.ToString("0.###", CultureInfo.InvariantCulture); // 8.8.6-osm.147
      string PdfText(string t) => t.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)"); // 8.8.6-osm.147
      var latin = Encoding.Latin1; // 8.8.6-osm.147
      using var fs = File.Create(datei); // 8.8.6-osm.147
      var offsets = new List<long> { 0 }; // Objekt 0 // 8.8.6-osm.147
      void Text(string s) { var bytes = latin.GetBytes(s); fs.Write(bytes, 0, bytes.Length); } // 8.8.6-osm.147
      // Objektnummern: 1 Katalog, 2 Seiten, 3 Schrift, 4 Info, dann Bilder, dann je Seite Inhalt + Seite // 8.8.6-osm.147
      int ersterBild = 5; // 8.8.6-osm.147
      int ersteSeite = ersterBild + bilder.Count; // 8.8.6-osm.147
      int anzahl = ersteSeite + 2 * seiten.Count; // naechste freie Nummer // 8.8.6-osm.147
      void Beginn(int nr) { while (offsets.Count <= nr) offsets.Add(0); offsets[nr] = fs.Position; Text($"{nr} 0 obj\n"); } // 8.8.6-osm.147

      Text("%PDF-1.4\n%\u00e2\u00e3\u00cf\u00d3\n"); // 8.8.6-osm.147
      Beginn(1); Text("<< /Type /Catalog /Pages 2 0 R >>\nendobj\n"); // 8.8.6-osm.147
      var kids = new StringBuilder(); // 8.8.6-osm.147
      for (int i = 0; i < seiten.Count; i++) kids.Append($"{ersteSeite + 2 * i + 1} 0 R "); // 8.8.6-osm.147
      Beginn(2); Text($"<< /Type /Pages /Kids [{kids}] /Count {seiten.Count} >>\nendobj\n"); // 8.8.6-osm.147
      Beginn(3); Text("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>\nendobj\n"); // 8.8.6-osm.147
      Beginn(4); Text($"<< /Title ({PdfText(titel)}) /Producer (ZusiStart) /CreationDate (D:{DateTime.Now:yyyyMMddHHmmss}) >>\nendobj\n"); // 8.8.6-osm.147
      for (int i = 0; i < bilder.Count; i++) // 8.8.6-osm.147
      {
        var bi = bilder[i]; // 8.8.6-osm.147
        Beginn(ersterBild + i); // 8.8.6-osm.147
        Text($"<< /Type /XObject /Subtype /Image /Width {bi.Px} /Height {bi.Py} /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {bi.Jpg.Length} >>\nstream\n"); // 8.8.6-osm.147
        fs.Write(bi.Jpg, 0, bi.Jpg.Length); // 8.8.6-osm.147
        Text("\nendstream\nendobj\n"); // 8.8.6-osm.147
      }
      var xobj = new StringBuilder(); // 8.8.6-osm.147
      for (int i = 0; i < bilder.Count; i++) xobj.Append($"/Im{i} {ersterBild + i} 0 R "); // 8.8.6-osm.147
      for (int i = 0; i < seiten.Count; i++) // 8.8.6-osm.147
      {
        var sb = new StringBuilder(); // 8.8.6-osm.147
        foreach (var bi in seiten[i].Bilder) // 8.8.6-osm.147
          sb.Append($"q {F(bi.B)} 0 0 {F(bi.H)} {F(bi.X)} {F(bi.Y)} cm /Im{bi.Bild} Do Q\n"); // 8.8.6-osm.147
        if (!string.IsNullOrEmpty(seiten[i].Fusszeile)) // 8.8.6-osm.147
          sb.Append($"BT /F1 8 Tf 20 8 Td ({PdfText(seiten[i].Fusszeile)}) Tj ET\n"); // 8.8.6-osm.147
        byte[] inhalt = latin.GetBytes(sb.ToString()); // 8.8.6-osm.147
        int nrInhalt = ersteSeite + 2 * i; // 8.8.6-osm.147
        Beginn(nrInhalt); // 8.8.6-osm.147
        Text($"<< /Length {inhalt.Length} >>\nstream\n"); // 8.8.6-osm.147
        fs.Write(inhalt, 0, inhalt.Length); // 8.8.6-osm.147
        Text("endstream\nendobj\n"); // 8.8.6-osm.147
        Beginn(nrInhalt + 1); // 8.8.6-osm.147
        Text($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {F(seiteB)} {F(seiteH)}] /Resources << /Font << /F1 3 0 R >> /XObject << {xobj}>> >> /Contents {nrInhalt} 0 R >>\nendobj\n"); // 8.8.6-osm.147
      }
      long xref = fs.Position; // 8.8.6-osm.147
      var x = new StringBuilder(); // 8.8.6-osm.147
      x.Append($"xref\n0 {anzahl}\n0000000000 65535 f \n"); // 8.8.6-osm.147
      for (int i = 1; i < anzahl; i++) // 8.8.6-osm.147
        x.Append(offsets[i].ToString("0000000000", CultureInfo.InvariantCulture)).Append(" 00000 n \n"); // 8.8.6-osm.147
      x.Append($"trailer\n<< /Size {anzahl} /Root 1 0 R /Info 4 0 R >>\nstartxref\n{xref}\n%%EOF\n"); // 8.8.6-osm.147
      Text(x.ToString()); // 8.8.6-osm.147
    }
  }
}

// alter Stand 8.8.6-osm.146, ersetzt durch 8.8.6-osm.147:
//    // ganzen Plan mit Hintergrund in ein Bild zeichnen; maszstab 1 = 96 dpi (Bildschirmgroesse) // 8.8.6-osm.146
//    private BitmapSource PlanAlsBild(double maszstab) // 8.8.6-osm.146
//    {
//      double w = PlanCanvas.Width, h = PlanCanvas.Height; // 8.8.6-osm.146
//      if (w * h * maszstab * maszstab > MaxPixel) // 8.8.6-osm.146
//        maszstab = Math.Sqrt(MaxPixel / (w * h)); // 8.8.6-osm.146
//      int pw = Math.Max(1, (int)Math.Ceiling(w * maszstab)); // 8.8.6-osm.146
//      int ph = Math.Max(1, (int)Math.Ceiling(h * maszstab)); // 8.8.6-osm.146
//      var dv = new DrawingVisual(); // 8.8.6-osm.146
//      using (var dc = dv.RenderOpen()) // 8.8.6-osm.146
//      {
//        dc.PushTransform(new ScaleTransform(maszstab, maszstab)); // 8.8.6-osm.146
//        dc.DrawRectangle(PlanCanvas.Background ?? Brushes.Black, null, new Rect(0, 0, w, h)); // 8.8.6-osm.146
//        // VisualBrush statt RenderTargetBitmap(PlanCanvas): unabhaengig von Bildlaufposition und Lage im Fenster // 8.8.6-osm.146
//        dc.DrawRectangle(new VisualBrush(PlanCanvas) { Stretch = Stretch.None, AlignmentX = AlignmentX.Left, AlignmentY = AlignmentY.Top, ViewboxUnits = BrushMappingMode.Absolute, Viewbox = new Rect(0, 0, w, h) }, null, new Rect(0, 0, w, h)); // 8.8.6-osm.146
//        dc.Pop(); // 8.8.6-osm.146
//      }
//      var bmp = new RenderTargetBitmap(pw, ph, 96 * maszstab, 96 * maszstab, PixelFormats.Pbgra32); // 8.8.6-osm.146
//      bmp.Render(dv); // 8.8.6-osm.146
//      bmp.Freeze(); // 8.8.6-osm.146
//      _log.Info($"Bildfahrplan exportieren: Plan {w:0} x {h:0}, Bild {pw} x {ph} Pixel"); // 8.8.6-osm.146
//      return bmp; // 8.8.6-osm.146
//    }

//    private void SpeichereBild(string datei, BitmapEncoder encoder, double maszstab) // 8.8.6-osm.146
//    {
//      encoder.Frames.Add(BitmapFrame.Create(PlanAlsBild(maszstab))); // 8.8.6-osm.146
//      using var fs = File.Create(datei); // 8.8.6-osm.146
//      encoder.Save(fs); // 8.8.6-osm.146
//    }

//    // PDF mit einer Seite (seiteB x seiteH in Punkt; 0 = Groesse des Plans), Plan eingepasst mit Rand // 8.8.6-osm.146
//    private void SpeicherePdf(string datei, double seiteB, double seiteH) // 8.8.6-osm.146
//    {
//      double w = PlanCanvas.Width, h = PlanCanvas.Height; // 8.8.6-osm.146
//      double rand = 20; // Punkt // 8.8.6-osm.146
//      if (seiteB <= 0 || seiteH <= 0) // Originalgroesse: 96 Pixel = 72 Punkt // 8.8.6-osm.146
//      {
//        seiteB = w * 72.0 / 96.0 + 2 * rand; // 8.8.6-osm.146
//        seiteH = h * 72.0 / 96.0 + 2 * rand; // 8.8.6-osm.146
//      }
//      double passt = Math.Min((seiteB - 2 * rand) / w, (seiteH - 2 * rand) / h); // Punkt je Plan-Pixel // 8.8.6-osm.146
//      double bildB = w * passt, bildH = h * passt; // 8.8.6-osm.146
//      double x0 = (seiteB - bildB) / 2, y0 = (seiteH - bildH) / 2; // 8.8.6-osm.146
//      // Bildaufloesung: PdfDpi bezogen auf die gedruckte Groesse, hoechstens 2-fache Bildschirmgroesse // 8.8.6-osm.146
//      double maszstab = Math.Min(2.0, bildB / 72.0 * PdfDpi / w); // 8.8.6-osm.146
//      maszstab = Math.Max(maszstab, 0.25); // 8.8.6-osm.146

//      var bild = PlanAlsBild(maszstab); // 8.8.6-osm.146
//      byte[] jpg; // 8.8.6-osm.146
//      using (var ms = new MemoryStream()) // 8.8.6-osm.146
//      {
//        var enc = new JpegBitmapEncoder { QualityLevel = 90 }; // 8.8.6-osm.146
//        enc.Frames.Add(BitmapFrame.Create(new FormatConvertedBitmap(bild, PixelFormats.Bgr24, null, 0))); // 8.8.6-osm.146
//        enc.Save(ms); // 8.8.6-osm.146
//        jpg = ms.ToArray(); // 8.8.6-osm.146
//      }
//      SchreibePdf(datei, jpg, bild.PixelWidth, bild.PixelHeight, seiteB, seiteH, x0, y0, bildB, bildH, SelectedZug != null ? "Bildfahrplan " + ZugAnzeigeName(SelectedZug) : "Bildfahrplan"); // 8.8.6-osm.146
//    }

//    // minimales PDF 1.4: Katalog, Seiten, eine Seite, Inhalt, JPEG-Bild (DCTDecode), Info // 8.8.6-osm.146
//    private static void SchreibePdf(string datei, byte[] jpg, int px, int py, double seiteB, double seiteH, double x, double y, double b, double h, string titel) // 8.8.6-osm.146
//    {
//      string F(double d) => d.ToString("0.###", CultureInfo.InvariantCulture); // 8.8.6-osm.146
//      var latin = Encoding.Latin1; // 8.8.6-osm.146
//      using var fs = File.Create(datei); // 8.8.6-osm.146
//      var offsets = new long[7]; // 8.8.6-osm.146
//      void Text(string s) { var bytes = latin.GetBytes(s); fs.Write(bytes, 0, bytes.Length); } // 8.8.6-osm.146
//      string inhalt = $"q {F(b)} 0 0 {F(h)} {F(x)} {F(y)} cm /Im1 Do Q"; // 8.8.6-osm.146
//      string titelPdf = titel.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)"); // 8.8.6-osm.146

//      Text("%PDF-1.4\n%âãÏÓ\n"); // 8.8.6-osm.146
//      offsets[1] = fs.Position; Text("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n"); // 8.8.6-osm.146
//      offsets[2] = fs.Position; Text("2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n"); // 8.8.6-osm.146
//      offsets[3] = fs.Position; Text($"3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {F(seiteB)} {F(seiteH)}] /Resources << /XObject << /Im1 5 0 R >> >> /Contents 4 0 R >>\nendobj\n"); // 8.8.6-osm.146
//      offsets[4] = fs.Position; Text($"4 0 obj\n<< /Length {inhalt.Length} >>\nstream\n{inhalt}\nendstream\nendobj\n"); // 8.8.6-osm.146
//      offsets[5] = fs.Position; Text($"5 0 obj\n<< /Type /XObject /Subtype /Image /Width {px} /Height {py} /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {jpg.Length} >>\nstream\n"); // 8.8.6-osm.146
//      fs.Write(jpg, 0, jpg.Length); // 8.8.6-osm.146
//      Text("\nendstream\nendobj\n"); // 8.8.6-osm.146
//      offsets[6] = fs.Position; Text($"6 0 obj\n<< /Title ({titelPdf}) /Producer (ZusiStart) /CreationDate (D:{DateTime.Now:yyyyMMddHHmmss}) >>\nendobj\n"); // 8.8.6-osm.146
//      long xref = fs.Position; // 8.8.6-osm.146
//      var sb = new StringBuilder(); // 8.8.6-osm.146
//      sb.Append("xref\n0 7\n0000000000 65535 f \n"); // 8.8.6-osm.146
//      for (int i = 1; i <= 6; i++) // 8.8.6-osm.146
//        sb.Append(offsets[i].ToString("0000000000", CultureInfo.InvariantCulture)).Append(" 00000 n \n"); // 8.8.6-osm.146
//      sb.Append($"trailer\n<< /Size 7 /Root 1 0 R /Info 6 0 R >>\nstartxref\n{xref}\n%%EOF\n"); // 8.8.6-osm.146
//      Text(sb.ToString()); // 8.8.6-osm.146
//    }
