// gleisfunktionvisualisierung.cs - Version: 8.8.4-osm.65 (2026-11-28) - Datenmodell Routegraph2.Modell (ZusiKlassenlib2) statt ZusiBfpl.dll
using ZusiCLIProject.Routegraph2;
using ZusiCLIProject.Routegraph2.Modell; // 8.8.4-osm.65
using System.Windows.Media;

namespace ZusiCLIProject.Routegraph2
{
    public class GleisfunktionVisualisierung : Visualisierung
    {
        public GleisfunktionVisualisierung(Visualisierung? gleisdarstellung = null)
        {
            Gleisdarstellung = gleisdarstellung;
        }
        public override void SetzeDarstellung(StreckensegmentItem item)
        {
            if (item.Start.ParentBuffer.HasFunktion(Strecke.Element.Elementfunktion.KeineGleisfunktion)) // 8.8.4-osm.65
                item.Stroke = new SolidColorBrush(Colors.LightGray);
            else if (Gleisdarstellung == null)
                item.Stroke = new SolidColorBrush(Colors.Black);
            else
                Gleisdarstellung.SetzeDarstellung(item);
		}
		public Visualisierung? Gleisdarstellung { get; private set; }
		public override Segmentierer Segmentierer { get { return new GleisfunktionSegmentierer((Gleisdarstellung == null) ? null : Gleisdarstellung.Segmentierer); } }
        public override System.Windows.Controls.Canvas? Legende { get { return (Gleisdarstellung == null) ? null : Gleisdarstellung.Legende; } }
		public override float? LegendeWidth { get { return (Gleisdarstellung == null) ? null : Gleisdarstellung.LegendeWidth; } }
	}
}
