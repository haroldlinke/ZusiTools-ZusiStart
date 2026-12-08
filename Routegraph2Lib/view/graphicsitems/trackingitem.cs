// trackingitem.cs - Version: 8.8.6-osm.110 (2026-12-08) - Routegraph2Lib: Zugriffe auf ZusiStart ueber RoutegraphHost/RoutegraphDaten
// trackingitem.cs - Version: 8.8.6-osm.109 (2026-12-08) - ZusiKlassenLib 8.1.0 (NuGet) statt eigenem Ordner ZusiKlassenlib2
// trackingitem.cs
// Version: 8.8.4-osm.65 (2026-11-28) - Datenmodell Routegraph2.Modell (ZusiKlassenlib2) statt ZusiBfpl.dll
// Version: 8.8.4-osm.6 (2026-11-24) - Karte folgt dem Zug (ueber main_window.RouteGraphControl statt Tabs)
//using Sovoma; // 8.8.6-osm.110
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
//using ZusiCLIProject.FileLibrary.Zusi3; // 8.8.4-osm.65
using ZusiCLIProject.Routegraph2.Modell; // 8.8.4-osm.65
using ZusiCLIProject.Routegraph2;
using ZusiKlassenLib.Buchfahrplan; // 8.8.6-osm.109
using ZusiKlassenLib.Common; // 8.8.6-osm.109
//using ZusiStart.Data; // 8.8.6-osm.110
//using ZusiStart.ViewModels; // 8.8.6-osm.110

namespace ZusiCLIProject.Routegraph2
{
  public class TrackingItem : Canvas, IIgnoreTransformation
  {

    public TrackingItem(string text, int radius, Strecke.UTM umtRefPunkt, DpiScale predetectDpi)
    {
      m_utmRefPunkt = umtRefPunkt;

      // Erzeuge das Path-Element für Fadenkreuz + Kreis
      Path crosshair = new Path
      {
        Stroke = Brushes.Red,
        StrokeThickness = 3,
        Opacity = 0.75,
        Data = new GeometryGroup
        {
          Children = new GeometryCollection
        {
            // Horizontale Linie
            new LineGeometry(new Point(-20, 0), new Point(20, 0)),
            // Vertikale Linie
            new LineGeometry(new Point(0, -20), new Point(0, 20)),
            // Kreis um das Zentrum (Radius = 12)
            new EllipseGeometry(new Point(0, 0), 12, 12)
        }
        }
      };

      this.Children.Add(crosshair);

      var tgr = new TransformGroup();
      tgr.Children.Add(new ScaleTransform(1, -1));
      tgr.Children.Add(new MatrixTransform(Matrix.Identity));
      tgr.Children.Add(new MatrixTransform(Matrix.Identity));
      tgr.Children.Add(new MatrixTransform(Matrix.Identity));
      this.RenderTransform = tgr;

    }


    private Strecke.UTM m_utmRefPunkt = new Strecke.UTM();
    public string Text { get; private set; }
    public double WidthCalculated { get; private set; }
    private TextBlock m_textBlock = new();

    //private DreieckItem m_dreieck = new(0,"Zug", Colors.Chocolate,true);

    public System.Windows.Media.Color Farbe
    {
      get { return m_farbe; }
      set
      {
        m_farbe = value;
        m_textBlock.Foreground = new System.Windows.Media.SolidColorBrush(value);
      }
    }
    private System.Windows.Media.Color m_farbe;

    private System.Windows.Point m_pos;
    public System.Windows.Point Pos
    {
      get { return m_pos; }
      set
      {
        m_pos = value;
        ((TransformGroup)this.RenderTransform).Children[2] = new TranslateTransform(value.X, value.Y);
        this.RenderTransform = this.RenderTransform;
      }
    }

    public void MoveBy(double x, double y)
    {
      Pos = new Point(Pos.X + x, Pos.Y + y);
    }

    public void UpdateMarkerPosition(double utmX, double utmY, double phi)
    {
      double d_utmX = utmX - m_utmRefPunkt.WE;
      double d_utmY = utmY - m_utmRefPunkt.NS;
      Pos = new Point(d_utmX * 1000, d_utmY * 1000);

      // 8.8.4-osm.6: Ansicht nachfuehren. Das Routegraph-Control liegt im Dock-Fenster des Hauptfensters,
      // nicht in DataManager.Instance.Tabs - die bisherige Suche lief immer ins (leere) catch.
      //try
      //{
      //  TabViewModel? zdbTab = DataManager.Instance.Tabs.FirstOrDefault(t => t.Title == DataManager.Instance.tab_title_routegraph);
      //  if (zdbTab.RouteGraphContent != null) // **TEST * *
      //  {
      //    RouteGraph2Control routeGraph2Control = zdbTab.RouteGraphContent as RouteGraph2Control;
      //    routeGraph2Control.ZentriereView(Pos.X, Pos.Y);
      //  }
      //}
      //catch
      //{
      //}
      try
      {
        RouteGraph2Control.Aktiv?.FolgeZug(Pos); // 8.8.4-osm.6 // 8.8.6-osm.110
      }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine("Routegraph: Nachfuehren fehlgeschlagen: " + ex.Message); // 8.8.4-osm.6
      }
    }

    public void AssignInverseTransform(System.Windows.Media.Transform transform)
    {
      //((TransformGroup)this.RenderTransform).Children[1] = transform;
      this.LayoutTransform = transform;
    }
    public void AssignLocalTransform(System.Windows.Media.Transform transform)
    {
      ((TransformGroup)this.RenderTransform).Children[3] = transform;
    }
    public float MinLod { get; set; } = 0;
    bool m_opaque = true;
    public void SetLod(double value)
    {
      bool opaque = (value > MinLod);
      if (opaque == m_opaque)
        return;
      m_opaque = opaque;
      this.Visibility = m_opaque ? Visibility.Visible : Visibility.Collapsed;
    }
  }
}
