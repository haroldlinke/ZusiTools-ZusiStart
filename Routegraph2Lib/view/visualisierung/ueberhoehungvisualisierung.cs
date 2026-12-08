// ueberhoehungvisualisierung.cs - Version: 8.8.4-osm.65 (2026-11-28) - Datenmodell Routegraph2.Modell (ZusiKlassenlib2) statt ZusiBfpl.dll
//using ZusiCLIProject.FileLibrary.Zusi3; // 8.8.4-osm.65
using ZusiCLIProject.Routegraph2.Modell; // 8.8.4-osm.65
using ZusiCLIProject.Routegraph2;
using Color = System.Windows.Media.Color;
using System;
using System.Windows.Media;

namespace ZusiCLIProject.Routegraph2
{
    public class UeberhoehungSegmentierer : Segmentierer
    {
        protected override bool IstSegmentGrenze(Strecke.ElementInfo vorgaenger, Strecke.ElementInfo nachfolger)
        {
            bool gleisfunktionGleich = vorgaenger.ParentBuffer.HasFunktion(Strecke.Element.Elementfunktion.KeineGleisfunktion) ==
                 nachfolger.ParentBuffer.HasFunktion(Strecke.Element.Elementfunktion.KeineGleisfunktion);
            float vorgaengerUeberhoehung = Math.Abs(vorgaenger.ParentBuffer.Ueberhoehung);
            float nachfolgerUeberhoehung = Math.Abs(nachfolger.ParentBuffer.Ueberhoehung);
            bool ueberhoehungGleich = vorgaengerUeberhoehung == nachfolgerUeberhoehung;
            return !gleisfunktionGleich || !ueberhoehungGleich;
        }
    }
    public class UeberhoehungVisualisierung : Visualisierung
    {
        private const double MaxUeberhoehung = 0.124;  // im Bogenmass, entspricht 7.1 Grad (max. Ueberhoehung Regelspur gem. EBO)
        public override void SetzeDarstellung(StreckensegmentItem item)
        {
            float ueberhoehung = Math.Abs(item.Start.ParentBuffer.Ueberhoehung);
            if (item.Start.ParentBuffer.HasFunktion(Strecke.Element.Elementfunktion.KeineGleisfunktion)) // 8.8.4-osm.65
                item.Stroke = new SolidColorBrush(Color.FromRgb(192, (byte)(192 + Math.Min(1.0f, ueberhoehung / MaxUeberhoehung) * (255-192)), 192));
            else
                item.Stroke = new SolidColorBrush(Color.FromRgb(0, (byte)(Math.Min(1.0f, ueberhoehung / MaxUeberhoehung) * 255), 0));
        }
        public override Segmentierer Segmentierer { get { return new GleisfunktionSegmentierer(); } }
        public override System.Windows.Controls.Canvas? Legende { get { return null; } }
    }
}



