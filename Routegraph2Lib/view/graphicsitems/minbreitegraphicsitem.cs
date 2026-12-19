// minbreitegraphicsitem.cs
// Version: 8.8.6-osm.177 (2026-12-19) - IVektorExportGeometrie: Geometrie und Strichbreite fuer den Export (PDF/SVG/Bild)
// Version: 8.8.4-osm.83 (2026-12-01) - BrauchtNeuzeichnen virtuell, Lod fuer abgeleitete Klassen (Detailstufen der Gleisgeometrie)
// Version: 8.8.4-osm.82 (2026-12-01) - Linienverbindungen abgeschraegt (Bevel) statt Gehrung: breite Striche ueber zusammengefasste Gleise zeichnen schneller
// Version: 8.8.4-osm.12 (2026-11-24) - SetLod zeichnet nicht mehr sofort neu; StreckeView aktualisiert verzoegert und in Haeppchen
// Version: 8.8.4-osm.11 (2026-11-24) - Pens eingefroren und nach Strichbreite gepuffert (vorher geteilte, veraenderliche Pens:
//          quadratischer Aufwand beim Ein-/Aushaengen der Szene, z.B. Reiterwechsel oder Layout laden), Geometrie wird eingefroren
// Version: 8.8.4-osm.8 (2026-11-24) - kein teures Ausmessen der Geometrie mehr (MeasureOverride/ArrangeOverride)
using System.Windows.Media;
using System.Windows.Shapes;

namespace ZusiCLIProject.Routegraph2
{
  //public abstract class MinBreiteGraphicsShape : Shape, IIgnoreTransformation // 8.8.6-osm.177
  public abstract class MinBreiteGraphicsShape : Shape, IIgnoreTransformation, IVektorExportGeometrie // 8.8.6-osm.177
  {
    // 8.8.6-osm.177: Export zeichnet so, wie OnRender gerade zeichnet (Detailstufe, gestufte Strichbreite)
    public Geometry ExportGeometrie => DefiningGeometry; // 8.8.6-osm.177
    public double ExportStrichbreite => Stroke != null ? QuantisierteDicke() : 0; // 8.8.6-osm.177

    /** Ein GraphicsItem, das auf dem Bildschirm immer mindestens 0.5 Pixel breit ist.
     *  T muss von QAbstractGraphicsShapeItem ableiten. */
    public MinBreiteGraphicsShape(double breite = 1.0) { m_minBreite = breite; }

    //Skalierung muss in dieser Implementierung Zentral gemacht werden.
    public double Breite
    {
      get
      { return m_breite; }
      set
      {
        m_breite = value;
        //this.StrokeThickness = ((m_minBreite * m_lod) > 1 ) ? m_breite : (m_minBreite / m_lod);
        this.InvalidateVisual();
      }
    }

    public double MinBreite
    {
      get
      { return m_minBreite; }
      set
      {
        m_minBreite = value;
        this.StrokeThickness = ((m_minBreite * m_lod) > 1) ? m_breite : (m_minBreite / m_lod);
        this.InvalidateVisual();
      }
    }

    private double m_breite = 1;
    private double m_lod = 1;
    private double m_minBreite;


    public void AssignInverseTransform(System.Windows.Media.Transform transform) { }
    public void SetLod(double value)
    {
      double alteDicke = QuantisierteDicke(); // 8.8.4-osm.11
      m_lod = value;
      //this.StrokeThickness = ((m_minBreite * m_lod) > 1) ? m_breite : (m_minBreite / m_lod); //ToDo: Performance-Hezard
      //if (m_pen != null)                                                                       // 8.8.4-osm.11: geteilten Pen nicht mehr veraendern
      //  m_pen.Thickness = ((m_minBreite * m_lod) > 1) ? m_breite : (m_minBreite / m_lod);      // 8.8.4-osm.11
      // 8.8.4-osm.11: nur neu zeichnen, wenn sich die (gestufte) Strichbreite wirklich aendert
      //if (Stroke != null && m_pen != null && QuantisierteDicke() != alteDicke) // 8.8.4-osm.12: synchron bei jedem Zoomschritt zu langsam
      //  InvalidateVisual();                                                     // 8.8.4-osm.12
    }

    /// <summary>8.8.4-osm.12: true, wenn das Element mit einer anderen Strichbreite gezeichnet wurde als jetzt noetig.</summary>
    //public bool BrauchtNeuzeichnen => Stroke != null && m_pen != null && m_pen.Thickness != QuantisierteDicke(); // 8.8.4-osm.83
    public virtual bool BrauchtNeuzeichnen => Stroke != null && m_pen != null && m_pen.Thickness != QuantisierteDicke(); // 8.8.4-osm.83 virtuell

    /// <summary>8.8.4-osm.83: aktuelle Vergroesserung (Bildpunkte je Meter).</summary>
    protected double Lod => m_lod;

    // 8.8.4-osm.11: Strichbreite in Stufen von ca. 25 %, damit beim Zoomen nicht staendig alles neu gezeichnet wird
    // und der Pen-Puffer klein bleibt
    private const double DickenStufe = 1.25;
    private double QuantisierteDicke()
    {
      double d = ((m_minBreite * m_lod) > 1) ? m_breite : (m_minBreite / m_lod);
      if (d <= 0 || double.IsNaN(d) || double.IsInfinity(d))
        return d;
      return System.Math.Pow(DickenStufe, System.Math.Round(System.Math.Log(d) / System.Math.Log(DickenStufe)));
    }
    // 8.8.4-osm.8: Shape.MeasureOverride/ArrangeOverride berechnen die Umrisse der Geometrie inkl. Strichbreite
    // (Widening) - bei zehntausenden Gleissegmenten dauert das Minuten. Die Elemente liegen in einem Canvas,
    // ihre Groesse wird nirgends benoetigt (Szenengroesse kommt aus den Koordinaten), gezeichnet wird in OnRender.
    protected override System.Windows.Size MeasureOverride(System.Windows.Size constraint)
    {
      return new System.Windows.Size(0, 0);
    }
    protected override System.Windows.Size ArrangeOverride(System.Windows.Size finalSize)
    {
      return finalSize;
    }

    private Pen? m_pen = null;
    // 8.8.4-osm.11: nur eingefrorene Pens im Puffer. Ein veraenderlicher Pen, den zehntausende Elemente teilen,
    // sammelt fuer jedes Element einen Change-Handler - An-/Abmelden kostet dann jeweils O(n), insgesamt O(n^2).
    private static System.Collections.Generic.Dictionary<string, Pen> m_penBuffer = new();
    protected override void OnRender(DrawingContext drawingContext)
    {
      if (Stroke != null)
      {
        double dicke = QuantisierteDicke(); // 8.8.4-osm.11
        string penKey = Stroke.ToString() + "//" + m_minBreite.ToString() + "//" + m_breite.ToString() + "//" + ((StrokeDashArray == null) ? "" : StrokeDashArray.ToString()) + "//" + StrokeDashOffset.ToString()
                        + "//" + dicke.ToString("R"); // 8.8.4-osm.11: Strichbreite gehoert in den Schluessel
        if (!m_penBuffer.TryGetValue(penKey, out m_pen))
        {
          var brush = Stroke.CloneCurrentValue(); // 8.8.4-osm.11: eigene Kopie einfrieren, nicht den Brush des Elements
          brush.Freeze();
          m_pen = new Pen(brush, dicke); // 8.8.4-osm.11: war Pen(Stroke, ...)
          m_pen.LineJoin = PenLineJoin.Bevel; // 8.8.4-osm.82: Gehrung (Standard) ist bei breiten Strichen und vielen Punkten teuer
          if ((StrokeDashArray != null) && (StrokeDashArray.Count > 0))
            m_pen.DashStyle = new DashStyle(StrokeDashArray, StrokeDashOffset);
          m_pen.Freeze(); // 8.8.4-osm.11
          m_penBuffer.Add(penKey, m_pen);
        }
        // 8.8.4-osm.11: Geometrie wird nach dem Aufbau nicht mehr veraendert -> einfrieren (spart Change-Handler und Speicher)
        var geometrie = DefiningGeometry;
        if (geometrie != null && !geometrie.IsFrozen && geometrie.CanFreeze)
          geometrie.Freeze();
        drawingContext.DrawGeometry(Fill, m_pen, geometrie);
      }
    }
  }
}
