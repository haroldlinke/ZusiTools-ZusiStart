// streckensegmentitem.cs - Version: 8.8.4-osm.83 (2026-12-01) - GleisSammelItem: Detailstufen je Zoom (Punkte, die naeher als ein halber Bildpunkt beieinander liegen, entfallen) - breite Linien im gesamten Netz zeichnen schnell
// streckensegmentitem.cs - Version: 8.8.4-osm.74 (2026-11-30) - sammelt nur noch die Punkte; gezeichnet wird ueber GleisSammelItem (eine Geometrie je Modul und Stift), kein Tooltip mehr
// streckensegmentitem.cs - Version: 8.8.4-osm.65 (2026-11-28) - Datenmodell Routegraph2.Modell (ZusiKlassenlib2) statt ZusiBfpl.dll
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using ZusiCLIProject.Routegraph2.Modell; // 8.8.4-osm.65
using ZusiCLIProject.Routegraph2;

namespace ZusiCLIProject.Routegraph2
{
  /// <summary>
  /// Ein Gleissegment (Polylinie von Weiche zu Weiche bzw. bis sich die Darstellung aendert).
  /// 8.8.4-osm.74: Die Visualisierungen setzen hier weiterhin Stroke/StrokeDashArray/Breite. In der Szene wird das
  /// Segment aber nicht mehr als eigenes WPF-Element eingefuegt, sondern seine Punkte werden in ein GleisSammelItem
  /// uebernommen. Als eigenes Element (Legende) wird die Geometrie erst bei Bedarf erzeugt.
  /// </summary>
  public class StreckensegmentItem : MinBreiteGraphicsShape
  {
    public StreckensegmentItem(Strecke.ElementInfo start, Segmentierer segmentierer, float offset)
    {
      Start = start;
      var p1 = start.ParentBuffer.GreenDirectionInfo != start ? start.ParentBuffer.GreenLocation : start.ParentBuffer.BlueLocation; //Start
      var p2 = start.ParentBuffer.GreenDirectionInfo == start ? start.ParentBuffer.GreenLocation : start.ParentBuffer.BlueLocation; //Ende

      if (offset == 0.0f)
      {
        Punkte.Add(new Point(p1.X, p1.Y));
        Punkte.Add(new Point(p2.X, p2.Y));
      }
      else
      {
        var vec = p2.Subtract(p1);
        float veclen = (float)Math.Sqrt(vec.X * vec.X + vec.Y * vec.Y);
        Punkte.Add(new Point(p1.X + (vec.Y * offset / veclen), p1.Y - (vec.X * offset / veclen)));
        Punkte.Add(new Point(p2.X + (vec.Y * offset / veclen), p2.Y - (vec.X * offset / veclen)));
      }

      var cur = start;
      while (!segmentierer.IstSegmentEnde(cur))
      {
        cur = cur.NachfolgerBuffer.Single();
        p1 = p2;
        p2 = cur.ParentBuffer.GreenDirectionInfo == cur ? cur.ParentBuffer.GreenLocation : cur.ParentBuffer.BlueLocation; //Ende
        if (offset == 0.0f)
        {
          Punkte.Add(new Point(p2.X, p2.Y));
        }
        else
        {
          var vec = p2.Subtract(p1);
          float veclen = (float)Math.Sqrt(vec.X * vec.X + vec.Y * vec.Y);
          Punkte.Add(new Point(p2.X + (vec.Y * offset / veclen), p2.Y - (vec.X * offset / veclen)));
        }
      }
      //this.ToolTip = string.Format("Element {0}ff.", start.ParentBuffer.Nummer); // 8.8.4-osm.74 entfaellt
      Ende = cur;
    }

    public Strecke.ElementInfo Start { get; private set; }
    public Strecke.ElementInfo Ende { get; private set; }

    /// <summary>8.8.4-osm.74: Punkte der Polylinie (ohne Verschiebung).</summary>
    public List<Point> Punkte { get; } = new();

    /// <summary>8.8.4-osm.74: Verschiebung (MoveBy), wird beim Erzeugen der Geometrie bzw. beim Sammeln addiert.</summary>
    public Vector Verschiebung { get; private set; }

    private PathGeometry? m_path;
    /// <summary>Geometrie als eigenes Element (z.B. Legende) - wird erst bei Bedarf erzeugt.</summary>
    public PathGeometry Path
    {
      get
      {
        if (m_path == null)
        {
          var figur = new PathFigure { StartPoint = Punkte[0] + Verschiebung };
          figur.Segments.Add(new PolyLineSegment(Punkte.Skip(1).Select(p => p + Verschiebung), true));
          m_path = new PathGeometry(new[] { figur });
        }
        return m_path;
      }
    }
    protected override System.Windows.Media.Geometry DefiningGeometry => Path;

    public void MoveBy(double x, double y)
    {
      Verschiebung += new Vector(x, y);
      m_path = null;
    }

    /// <summary>8.8.4-osm.74: Segmente mit gleichem Schluessel werden mit demselben Stift gezeichnet und koennen zusammengefasst werden.</summary>
    public string StiftSchluessel =>
      (Stroke?.ToString() ?? "") + "//" + MinBreite.ToString("R") + "//" + Breite.ToString("R") + "//" +
      ((StrokeDashArray == null) ? "" : StrokeDashArray.ToString()) + "//" + StrokeDashOffset.ToString("R");
  }

  /// <summary>
  /// 8.8.4-osm.74: Alle Gleissegmente eines Streckenmoduls mit demselben Stift (Farbe, Strichart, Breite) in einer
  /// einzigen Geometrie. Statt zehntausender WPF-Elemente gibt es so nur wenige pro Modul; Strichbreite beim Zoomen
  /// wie bisher ueber MinBreiteGraphicsShape. Nicht klickbar (keine Tooltips auf Gleisen, schnelleres Hit-Testing).
  /// </summary>
  public class GleisSammelItem : MinBreiteGraphicsShape
  {
    private readonly List<Point[]> m_figuren = new();
    private StreamGeometry? m_geometrie; // volle Aufloesung (Stufe -1)
    // 8.8.4-osm.83: Detailstufen - Stufe k: Punkte mit weniger als 2^k Metern Abstand zum vorigen entfallen
    private readonly Dictionary<int, StreamGeometry> m_stufen = new();
    private int m_gezeichneteStufe = int.MinValue;
    private const int MaxStufe = 16;

    public GleisSammelItem(StreckensegmentItem vorlage)
    {
      Stroke = vorlage.Stroke;
      StrokeDashArray = vorlage.StrokeDashArray;
      StrokeDashOffset = vorlage.StrokeDashOffset;
      Breite = vorlage.Breite;
      MinBreite = vorlage.MinBreite;
      IsHitTestVisible = false;
    }

    public int AnzahlSegmente { get; private set; }

    public void Fuege(StreckensegmentItem segment, double dx, double dy)
    {
      var v = segment.Verschiebung + new Vector(dx, dy);
      var punkte = new Point[segment.Punkte.Count];
      for (int i = 0; i < punkte.Length; i++)
        punkte[i] = segment.Punkte[i] + v;
      m_figuren.Add(punkte);
      AnzahlSegmente++;
      m_geometrie = null;
    }

    /// <summary>Baut die Geometrie in voller Aufloesung (einmalig) und friert sie ein.</summary>
    public void Abschliessen()
    {
      m_geometrie = BaueGeometrie(-1);
      //m_figuren.Clear();       // 8.8.4-osm.83: Punkte bleiben fuer die Detailstufen erhalten
      //m_figuren.TrimExcess();  // 8.8.4-osm.83
      m_figuren.TrimExcess();
    }

    /// <summary>8.8.4-osm.83: Geometrie einer Detailstufe (-1 = alle Punkte). Erster und letzter Punkt jeder Linie bleiben immer.</summary>
    private StreamGeometry BaueGeometrie(int stufe)
    {
      double mindestAbstand = stufe < 0 ? 0.0 : Math.Pow(2.0, stufe);
      double mindestQuadrat = mindestAbstand * mindestAbstand;
      var geo = new StreamGeometry();
      var puffer = new List<Point>();
      using (var ctx = geo.Open())
      {
        foreach (var f in m_figuren)
        {
          if (f.Length < 2)
            continue;
          ctx.BeginFigure(f[0], false, false);
          if (stufe < 0)
          {
            ctx.PolyLineTo(new ArraySegment<Point>(f, 1, f.Length - 1), true, true);
            continue;
          }
          puffer.Clear();
          Point letzter = f[0];
          for (int i = 1; i < f.Length - 1; i++)
          {
            if ((f[i] - letzter).LengthSquared >= mindestQuadrat)
            {
              puffer.Add(f[i]);
              letzter = f[i];
            }
          }
          puffer.Add(f[f.Length - 1]);
          ctx.PolyLineTo(puffer, true, true);
        }
      }
      geo.Freeze();
      return geo;
    }

    /// <summary>8.8.4-osm.83: Detailstufe fuer den aktuellen Zoom - Punkte unter einem halben Bildpunkt Abstand sind unsichtbar.</summary>
    private int AktuelleStufe()
    {
      double lod = Lod;
      if (lod <= 0 || double.IsNaN(lod) || double.IsInfinity(lod))
        return -1;
      double halberPixelInMetern = 0.5 / lod;
      if (halberPixelInMetern < 1.0)
        return -1;
      return Math.Min(MaxStufe, (int)Math.Floor(Math.Log(halberPixelInMetern, 2.0)));
    }

    public override bool BrauchtNeuzeichnen => base.BrauchtNeuzeichnen || (Stroke != null && m_gezeichneteStufe != AktuelleStufe());

    protected override Geometry DefiningGeometry
    {
      get
      {
        if (m_geometrie == null)
          Abschliessen();
        int stufe = AktuelleStufe();
        m_gezeichneteStufe = stufe;
        if (stufe < 0)
          return m_geometrie!;
        if (!m_stufen.TryGetValue(stufe, out var geo))
        {
          geo = BaueGeometrie(stufe);
          m_stufen[stufe] = geo;
        }
        return geo;
      }
    }
  }
}

// ---------------------------------------------------------------- bis 8.8.4-osm.65 (ersetzt durch 8.8.4-osm.74)
// using System;
// using System.Linq;
// using System.Windows;
// using System.Windows.Media;
// using System.Windows.Shapes;
// //using ZusiCLIProject.FileLibrary.Zusi3; // 8.8.4-osm.65
// using ZusiCLIProject.Routegraph2.Modell; // 8.8.4-osm.65
// using ZusiCLIProject.Routegraph2;
//
// namespace ZusiCLIProject.Routegraph2
// {
//     public class StreckensegmentItem : MinBreiteGraphicsShape //Shape//MinBreiteGraphicsItem<QGraphicsPathItem>
// 	{
//         public StreckensegmentItem(Strecke.ElementInfo start,
//                                          Segmentierer segmentierer, float offset/*,
//                                          QGraphicsItem parent*/) //:
//             //MinBreiteGraphicsItem<QGraphicsPathItem>(parent, 1.0f), start_(start)
//         {
//             Start = start;
// 			//this->setZValue(ZWERT_GLEIS);
//             var path = new System.Windows.Media.PathFigure();
//             var p1 = start.ParentBuffer.GreenDirectionInfo != start ? start.ParentBuffer.GreenLocation : start.ParentBuffer.BlueLocation; //Start
//             var p2 = start.ParentBuffer.GreenDirectionInfo == start ? start.ParentBuffer.GreenLocation : start.ParentBuffer.BlueLocation; //Ende
//
//             var vec = new Location();
//             float veclen = 0;
//
//             if (offset == 0.0f)
//             {
//                 path.StartPoint = new Point(p1.X, p1.Y);
//                 path.Segments.Add(new LineSegment(new Point(p2.X, p2.Y), true));
//             }
//             else
//             {
//                 vec = p2.Subtract(p1); 
//                 // Der transformierte Punkt ist (p1.X - sin(phi) * offset, p1.Y - cos(phi) * offset)
//                 // Dabei ist phi der Winkel, den das Streckenelement bildet, also atan2(-vec.Y, vec.X).
//                 // Es gilt: sin(atan2(y, x)) = x / sqrt(x^2+y^2), analog fuer cos.
//                 veclen = (float)Math.Sqrt(vec.X * vec.X + vec.Y * vec.Y);
// 				path.StartPoint = new Point(p1.X + (vec.Y * offset / veclen), p1.Y - (vec.X * offset / veclen));
// 				path.Segments.Add(new LineSegment(new Point(p2.X + (vec.Y * offset / veclen), p2.Y - (vec.X * offset / veclen)), true));
//             }
//
//             var cur = start;
//             while (!segmentierer.IstSegmentEnde(cur))
//             {
//                 cur = cur.NachfolgerBuffer.Single();
//                 p1 = p2;
//                 p2 = cur.ParentBuffer.GreenDirectionInfo == cur ? cur.ParentBuffer.GreenLocation : cur.ParentBuffer.BlueLocation; //Ende
//
// 				if (offset == 0.0f)
//                 {
// 					path.Segments.Add(new LineSegment(new Point(p2.X, p2.Y), true));
// 				}
//                 else
// 				{
// 					vec = p2.Subtract(p1);
// 					veclen = (float)Math.Sqrt(vec.X * vec.X + vec.Y * vec.Y);
// 					path.Segments.Add(new LineSegment(new Point(p2.X + (vec.Y * offset / veclen), p2.Y - (vec.X * offset / veclen)), true));
// 				}
//             }
//
// 			Path = new PathGeometry(new PathFigure[]{ path });
//             this.ToolTip = string.Format("Element {0}ff.", start.ParentBuffer.Nummer);
// 			Ende = cur;
// 		}
//         public Strecke.ElementInfo Start { get; private set; }
//         public Strecke.ElementInfo Ende { get; private set; }
// 		public System.Windows.Media.PathGeometry Path { get; private set; }
// 		protected override System.Windows.Media.Geometry DefiningGeometry => Path;
//
// 		public void MoveBy(double x, double y)
// 		{
// 			var tgr = new TransformGroup();
//             tgr.Children.Add(Path.Transform);
//             tgr.Children.Add(new TranslateTransform(x, y));
//             Path.Transform = tgr;
// 		}
// 	}
// }
//
