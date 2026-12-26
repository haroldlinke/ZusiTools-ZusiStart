// streckeview.cs
// Version: 8.8.7-osm.195 (2026-12-26) - Ereignis LinksKlick (Linksklick ohne Verschieben) fuer den Fahrstrassen-Finder
// Version: 8.8.6-osm.177 (2026-12-19) - KarteAlsBild(): OSM-Hintergrund des sichtbaren Bereichs als Bild (Export), MeterJeBildpunkt()
// Version: 8.8.4-osm.79 (2026-12-01) - Zoom in Prozent (0 % = Gesamtansicht, 100 % = MaxLod) fuer Zoomregler und Zoomtasten
// Version: 8.8.4-osm.76 (2026-11-30) - SetzeAnsicht(): Bildmitte und Zoom setzen (letzte Ansicht wiederherstellen)
// Version: 8.8.4-osm.69 (2026-11-28) - AktuellerLod(), ZeigeBereich(): auf einen Szenenbereich zoomen (Fahrstrasse)
// Version: 8.8.4-osm.67 (2026-11-28) - Ereignis RechtsKlick (Rechtsklick ohne Verschieben) und ViewNachSzene() fuer das Kontextmenue "Nachbarmodul laden"
// Version: 8.8.4-osm.66 (2026-11-28) - SichtbareMitte(): Bildmitte in Szenenkoordinaten (Ansicht nach dem Neuzeichnen wiederherstellen)
// Version: 8.8.4-osm.12 (2026-11-24) - Strichbreiten nach dem Zoomen verzoegert und in Haeppchen nachzeichnen (Zoom bleibt fluessig)
// Version: 8.8.4-osm.7 (2026-11-24) - Kachel-Nachladen gedrosselt statt entprellt (laedt auch bei Dauerbewegung), ZentriereSofort()
// Version: 8.8.4-osm.6 (2026-11-24) - HalteSichtbar(): Ansicht folgt dem Zug-Fadenkreuz
// Version: 8.8.4-osm.1 (2026-11-23) - OpenStreetMap-Hintergrund (OsmBackgroundLayer) eingebunden
using System;
using System.Linq; // 8.8.4-osm.12
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading; // 8.8.4-osm.1
using ZusiCLIProject.Routegraph2;

namespace ZusiCLIProject.Routegraph2
{
  public class StreckeView : ScrollViewer
  {
    public StreckeView()
    {
      this.HorizontalScrollBarVisibility = ScrollBarVisibility.Visible;
      this.VerticalScrollBarVisibility = ScrollBarVisibility.Visible;
      this.CanContentScroll = true;
      this.Cursor = System.Windows.Input.Cursors.SizeAll;
      //this->setTransformationAnchor(QGraphicsView::AnchorUnderMouse);
      //this->setRenderHint(QPainter::Antialiasing);
      this.PreviewMouseWheel += StreckeView_MouseWheel;
      this.PreviewMouseDoubleClick += StreckeView_MouseDoubleClick;
      this.PreviewMouseMove += StreckeView_MouseMove;
      this.PreviewMouseUp += StreckeView_MouseUp;
      this.PreviewMouseDown += StreckeView_MouseDown;
      this.MouseEnter += delegate (object sender, System.Windows.Input.MouseEventArgs e) { m_currentMouseLoc = e.GetPosition(this); };
      this.MouseLeave += delegate (object sender, System.Windows.Input.MouseEventArgs e) { m_currentMouseLoc = null; };
      this.Background = Brushes.Transparent; //new SolidColorBrush(Colors.White);
      m_reverseTransform.Matrix = Matrix.Identity;

      // 8.8.4-osm.1: OSM-Kacheln nach Scrollen/Zoomen/Groessenaenderung gebuendelt nachladen
      m_osmUpdateTimer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(150) };
      m_osmUpdateTimer.Tick += (s, e) => { m_osmUpdateTimer.Stop(); UpdateOsmLayer(); };
      this.ScrollChanged += (s, e) => ScheduleOsmUpdate();
      this.SizeChanged += (s, e) => ScheduleOsmUpdate();
    }

    // ------------------------------------------------------------ 8.8.4-osm.1: OpenStreetMap-Hintergrund
    private readonly DispatcherTimer m_osmUpdateTimer;
    private OsmBackgroundLayer? m_osmLayer;
    private bool m_osmEnabled = false;
    private double m_osmOpacity = 0.6;

    public bool OsmHintergrundAktiv => m_osmEnabled;

    /// <summary>OSM-Hintergrund ein-/ausschalten und Deckkraft (0..1) setzen.</summary>
    public void SetzeOsmHintergrund(bool aktiv, double deckkraft)
    {
      m_osmEnabled = aktiv;
      m_osmOpacity = Math.Clamp(deckkraft, 0.05, 1.0);
      if (m_osmLayer != null)
      {
        m_osmLayer.Visibility = aktiv ? Visibility.Visible : Visibility.Collapsed;
        m_osmLayer.Opacity = m_osmOpacity;
      }
      // Raster nur ohne Karte anzeigen
      m_grid.Visibility = aktiv ? Visibility.Collapsed : Visibility.Visible;
      if (aktiv)
        ScheduleOsmUpdate();
    }

    /// <summary>8.8.6-osm.177: Karte (OSM-Kacheln, mit eingestellter Deckkraft auf Weiss) fuer 'bereich' (Ansichtskoordinaten) als Bild; null ohne Karte.</summary>
    public System.Windows.Media.Imaging.BitmapSource? KarteAlsBild(Rect bereich, double faktor) // 8.8.6-osm.177
    {
      if (!m_osmEnabled || m_osmLayer == null || m_osmLayer.Visibility != Visibility.Visible) // 8.8.6-osm.177
        return null; // 8.8.6-osm.177
      Matrix m; // 8.8.6-osm.177
      try // 8.8.6-osm.177
      {
        if (m_osmLayer.TransformToVisual(this) is not Transform t) // 8.8.6-osm.177
          return null; // 8.8.6-osm.177
        m = t.Value; // 8.8.6-osm.177
      }
      catch (InvalidOperationException) // 8.8.6-osm.177
      {
        return null; // 8.8.6-osm.177
      }
      int px = Math.Max(1, (int)Math.Ceiling(bereich.Width * faktor)); // 8.8.6-osm.177
      int py = Math.Max(1, (int)Math.Ceiling(bereich.Height * faktor)); // 8.8.6-osm.177
      var dv = new DrawingVisual(); // 8.8.6-osm.177
      RenderOptions.SetBitmapScalingMode(dv, BitmapScalingMode.HighQuality); // 8.8.6-osm.177
      RenderOptions.SetEdgeMode(dv, EdgeMode.Aliased); // 8.8.6-osm.177: keine Haarlinien zwischen den Kacheln
      using (var dc = dv.RenderOpen()) // 8.8.6-osm.177
      {
        dc.PushTransform(new ScaleTransform(faktor, faktor)); // 8.8.6-osm.177
        dc.PushTransform(new TranslateTransform(-bereich.X, -bereich.Y)); // 8.8.6-osm.177
        dc.DrawRectangle(Brushes.White, null, bereich); // 8.8.6-osm.177
        dc.PushClip(new RectangleGeometry(bereich)); // 8.8.6-osm.177
        dc.PushTransform(new MatrixTransform(m)); // 8.8.6-osm.177
        dc.PushOpacity(m_osmLayer.Opacity); // 8.8.6-osm.177
        m_osmLayer.ZeichneKacheln(dc); // 8.8.6-osm.177
        dc.Pop(); dc.Pop(); dc.Pop(); dc.Pop(); dc.Pop(); // 8.8.6-osm.177
      }
      var rtb = new System.Windows.Media.Imaging.RenderTargetBitmap(px, py, 96, 96, PixelFormats.Pbgra32); // 8.8.6-osm.177
      rtb.Render(dv); // 8.8.6-osm.177
      rtb.Freeze(); // 8.8.6-osm.177
      return rtb; // 8.8.6-osm.177
    }

    /// <summary>8.8.6-osm.177: Meter in der Szene je Bildpunkt der Ansicht (0, wenn keine Szene angezeigt wird).</summary>
    public double MeterJeBildpunkt() // 8.8.6-osm.177
    {
      if (m_scaler.Content is not StreckeScene scene) // 8.8.6-osm.177
        return 0; // 8.8.6-osm.177
      try // 8.8.6-osm.177
      {
        var t = this.TransformToDescendant(scene); // 8.8.6-osm.177
        if (t == null) return 0; // 8.8.6-osm.177
        return (t.Transform(new System.Windows.Point(1, 0)) - t.Transform(new System.Windows.Point(0, 0))).Length; // 8.8.6-osm.177
      }
      catch (InvalidOperationException) // 8.8.6-osm.177
      {
        return 0; // 8.8.6-osm.177
      }
    }

    private void ScheduleOsmUpdate()
    {
      if (!m_osmEnabled || m_osmLayer == null)
        return;
      //m_osmUpdateTimer.Stop(); // 8.8.4-osm.7: kein Neustart mehr, sonst wird bei staendigem Scrollen (Zug zentriert) nie geladen
      if (!m_osmUpdateTimer.IsEnabled) // 8.8.4-osm.7: hoechstens alle 150 ms aktualisieren
        m_osmUpdateTimer.Start();
    }

    private void UpdateOsmLayer()
    {
      if (!m_osmEnabled || m_osmLayer == null || m_scaler.Content is not StreckeScene scene)
        return;
      if (ViewportWidth <= 0 || ViewportHeight <= 0)
        return;

      GeneralTransform t;
      try
      {
        t = this.TransformToDescendant(scene);
      }
      catch (InvalidOperationException)
      {
        return; // Szene (noch) nicht im visuellen Baum
      }
      if (t == null)
        return;

      // Ecken des Sichtbereichs in Szenenkoordinaten (Ansicht kann gedreht sein -> Huelle bilden)
      var p0 = t.Transform(new Point(0, 0));
      var p1 = t.Transform(new Point(ViewportWidth, 0));
      var p2 = t.Transform(new Point(0, ViewportHeight));
      var p3 = t.Transform(new Point(ViewportWidth, ViewportHeight));
      var sichtbar = new Rect(p0, p1);
      sichtbar.Union(p2);
      sichtbar.Union(p3);

      double meterProPunkt = (t.Transform(new Point(1, 0)) - p0).Length;
      m_osmLayer.Update(sichtbar, meterProPunkt);
    }

    public void Skalieren(double faktor)
    {
      if (m_scaler.LayoutTransform is MatrixTransform)
      {
        if (m_scaler.LayoutTransform == MatrixTransform.Identity) m_scaler.LayoutTransform = new MatrixTransform();
        var mTransf = (MatrixTransform)m_scaler.LayoutTransform;
        var mat = mTransf.Matrix;
        var matDownwards = m_currentMouseLoc.HasValue ? this.TransformToDescendant((System.Windows.Media.Visual)m_scaler.Content) : Transform.Identity;
        var scenePoint = m_currentMouseLoc.HasValue ? matDownwards.Transform(m_currentMouseLoc.Value) : new System.Windows.Point();
        //var scenePoint = m_currentMouseLoc.HasValue ? mTransf.Inverse.Transform(
        //    m_currentMouseLoc.Value + new System.Windows.Vector(this.ContentHorizontalOffset, this.ContentVerticalOffset)) : new System.Windows.Point();
        mat.Scale(faktor, faktor);
        mTransf.Matrix = mat;
        var mat2 = mat;
        mat2.Invert();
        m_reverseTransform.Matrix = mat2;

        if (m_currentMouseLoc.HasValue)
        {
          UpdateLayout();
          var matUpwards = ((System.Windows.Media.Visual)m_scaler.Content).TransformToAncestor(this);
          var newScenePoint = matUpwards.Transform(scenePoint);
          //var newScenePoint = mTransf.Transform(scenePoint);
          this.ScrollToHorizontalOffset(this.HorizontalOffset + newScenePoint.X - m_currentMouseLoc.Value.X/* - this.ContentHorizontalOffset*/);
          this.ScrollToVerticalOffset(this.VerticalOffset + newScenePoint.Y - m_currentMouseLoc.Value.Y/* - this.ContentVerticalOffset*/);
        }
      }
      else
        m_scaler.LayoutTransform = new ScaleTransform(faktor, faktor); //2x Center bei Bedarf.
    }
    public void Rotieren(double angle/*, System.Windows.Point center*/)
    {
      if (m_scaler.LayoutTransform is MatrixTransform)
      {
        if (m_scaler.LayoutTransform == MatrixTransform.Identity) m_scaler.LayoutTransform = new MatrixTransform();
        var mTransf = (MatrixTransform)m_scaler.LayoutTransform;
        var mat = mTransf.Matrix;
        var matDownwards = m_currentMouseLoc.HasValue ? this.TransformToDescendant((System.Windows.Media.Visual)m_scaler.Content) : Transform.Identity;
        var scenePoint = m_currentMouseLoc.HasValue ? matDownwards.Transform(m_currentMouseLoc.Value) : new System.Windows.Point();
        //var scenePoint = m_currentMouseLoc.HasValue ? mTransf.Inverse.Transform(
        //	m_currentMouseLoc.Value + new System.Windows.Vector(this.ContentHorizontalOffset, this.ContentVerticalOffset)) : new System.Windows.Point();
        mat.Rotate(angle);
        mTransf.Matrix = mat;
        var mat2 = mat;
        mat2.Invert();
        m_reverseTransform.Matrix = mat2;

        if (m_currentMouseLoc.HasValue)
        {
          UpdateLayout();
          var matUpwards = ((System.Windows.Media.Visual)m_scaler.Content).TransformToAncestor(this);
          var newScenePoint = matUpwards.Transform(scenePoint);
          //var newScenePoint = mTransf.Transform(scenePoint);
          //var oldScrPos = System.Windows.Forms.Cursor.Position;
          //var screenLoc = new System.Drawing.Point((int) (oldScrPos.X - m_currentMouseLoc.Value.X + newScenePoint.X),
          //	(int) (oldScrPos.Y - m_currentMouseLoc.Value.Y + newScenePoint.Y));
          this.ScrollToHorizontalOffset(this.HorizontalOffset + newScenePoint.X - m_currentMouseLoc.Value.X/* - this.ContentHorizontalOffset*/);
          this.ScrollToVerticalOffset(this.VerticalOffset + newScenePoint.Y - m_currentMouseLoc.Value.Y/* - this.ContentVerticalOffset*/);
        }
      }
      else
        m_scaler.LayoutTransform = new RotateTransform(angle, 0, 0 /*center.X, center.Y*/);
    }

    public void Vergroessern()
    {
      this.Skalieren(1.1);
    }

    public void Verkleinern()
    {
      this.Skalieren(1.0 / 1.1);
    }
    public void SkaliereAufAnsicht(bool drehungZuruckesetzen)
    {
      if (drehungZuruckesetzen)
      {
        m_scaler.LayoutTransform = DefaultTransform.Clone();
      }
      System.Diagnostics.Debug.WriteLine("UpdateLayout...");
      var timer = DateTime.Now;
      m_scaler.UpdateLayout();
      var timeDiff = DateTime.Now.Subtract(timer);
      System.Diagnostics.Debug.WriteLine("UpdateLayout in {0}", timeDiff);
      timer = DateTime.Now;
      this.InvalidateMeasure();
      timeDiff = DateTime.Now.Subtract(timer);
      System.Diagnostics.Debug.WriteLine("InvalidateMeasure in {0}", timeDiff);
      timer = DateTime.Now;
      this.UpdateLayout();
      timeDiff = DateTime.Now.Subtract(timer);
      System.Diagnostics.Debug.WriteLine("UpdateLayout in {0}", timeDiff);
      var sceneSize = m_scaler.DesiredSize;
      bool hasRun = false;

      SizeChangedEventHandler sizeChange = delegate (object sender, SizeChangedEventArgs e)
      {
        if (hasRun)
          return;
        hasRun = true;
        this.UpdateLayout();
        var mySize = new System.Windows.Size(this.ViewportWidth, this.ViewportHeight);
        if (mySize.Width == 0 || mySize.Height == 0 || sceneSize.Width == 0 || sceneSize.Height == 0)
          return;
        var scale = new System.Windows.Size(mySize.Width / sceneSize.Width, mySize.Height / sceneSize.Height);
        Skalieren(System.Math.Min(scale.Width, scale.Height));
      };

      if (this.ViewportWidth == 0)
      {
        this.SizeChanged += sizeChange;
      }
      else
        sizeChange(this, null);

    }

    public MatrixTransform DefaultTransform { set; get; } = new MatrixTransform(Matrix.Identity);

    private void StreckeView_MouseWheel(object sender, System.Windows.Input.MouseWheelEventArgs e)
    {
      if (System.Windows.Input.Keyboard.Modifiers == System.Windows.Input.ModifierKeys.None)
      {
        var t = DateTime.Now;
        this.Skalieren(Math.Pow(4.0 / 3.0, (e.Delta / 240.0)));
        System.Diagnostics.Debug.WriteLine("StreckeView_MouseWheel " + DateTime.Now.Subtract(t).ToString());
        e.Handled = true;
      }
    }

    private bool m_rechteMaustasteGedrueckt = false;
    private bool m_linkeMaustasteGedrueckt = false;
    private System.Windows.Point m_dragStart;
    private bool m_StreckeView_MouseDown_IgnoredByScrollBar = false;
    private void StreckeView_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
      if (e.GetPosition(this).X > this.ViewportWidth || e.GetPosition(this).Y > this.ViewportHeight)
      {
        e.Handled = false;
        m_StreckeView_MouseDown_IgnoredByScrollBar = true;
        return;
      }
      //this->setCursor(Qt::ClosedHandCursor);
      if (e.ChangedButton == System.Windows.Input.MouseButton.Right)
      {
        if (Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift))
        {
          // Shift + Mouse click
          this.Cursor = System.Windows.Input.Cursors.ScrollNS;
          this.m_rechteMaustasteGedrueckt = true;
          this.m_linkeMaustasteGedrueckt = false;
          this.m_dragStart = e.GetPosition(this);
          e.Handled = true;
        }
        else
        { // support move with right mouse key - like gmap
          this.m_rechteMaustasteGedrueckt = false;
          this.m_linkeMaustasteGedrueckt = true;
          this.m_dragStart = e.GetPosition(this);
          this.m_rechtsKlickStart = e.GetPosition(this); // 8.8.4-osm.67
          this.m_rechtsKlickQuelle = e.OriginalSource;    // 8.8.4-osm.67
          e.Handled = true;
        }
      }
      if (e.ChangedButton == System.Windows.Input.MouseButton.Left)
      {
        this.m_rechteMaustasteGedrueckt = false;
        this.m_linkeMaustasteGedrueckt = true;
        this.m_dragStart = e.GetPosition(this);
        this.m_linksKlickStart = e.GetPosition(this); // 8.8.7-osm.195
        this.m_linksKlickQuelle = e.OriginalSource;    // 8.8.7-osm.195
        e.Handled = true;
      }
    }

    // 8.8.7-osm.195: Linksklick ohne Verschieben (Position in View-Koordinaten)
    public event Action<System.Windows.Point>? LinksKlick;
    private System.Windows.Point? m_linksKlickStart;
    private object? m_linksKlickQuelle;

    // 8.8.4-osm.67: Rechtsklick ohne Verschieben (Position in View-Koordinaten)
    public event Action<System.Windows.Point>? RechtsKlick;
    private System.Windows.Point? m_rechtsKlickStart;
    private object? m_rechtsKlickQuelle;

    /// <summary>8.8.4-osm.67: View-Koordinaten -> Szenenkoordinaten (null ohne Szene).</summary>
    public System.Windows.Point? ViewNachSzene(System.Windows.Point viewPos)
    {
      if (m_scaler.Content is not StreckeScene scene)
        return null;
      try
      {
        return this.TransformToDescendant(scene)?.Transform(viewPos);
      }
      catch (InvalidOperationException)
      {
        return null;
      }
    }

    private System.Windows.Point? m_currentMouseLoc;
    private void StreckeView_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
    {
      if (m_currentMouseLoc != null)
        m_currentMouseLoc = e.GetPosition(this);
      if (m_StreckeView_MouseDown_IgnoredByScrollBar)
      {
        e.Handled = false;
        return;
      }
      if (this.m_rechteMaustasteGedrueckt)
      {
        var dxy = e.GetPosition(this) - this.m_dragStart;
        this.m_dragStart = e.GetPosition(this);
        this.Rotieren(dxy.Y);
        e.Handled = true;
      }

      if (this.m_linkeMaustasteGedrueckt)
      {
        // Unendliches Scrollen. Die Cursorposition wird an die gegenüberliegende Kante gesetzt,
        // wenn der Cursor den Rand des Bildschirms erreicht hat.
        // Adapted from Okular source code (ui/pageview.cpp).
        var mousePos = e.GetPosition(this);
        var delta = this.m_dragStart - mousePos;

        var mouseContainer = new System.Windows.Rect(this.RenderSize);
        // If the delta is huge it probably means we just wrapped in that direction
        var absDelta = new System.Windows.Point(Math.Abs(delta.X), Math.Abs(delta.Y));
        if (absDelta.Y > mouseContainer.Height / 2)
        {
          delta.Y = (mouseContainer.Height - absDelta.Y);
        }
        if (absDelta.X > mouseContainer.Width / 2)
        {
          delta.X = (mouseContainer.Width - absDelta.X);
        }

        // TODO: If we wrap both left/right and top/bottom, do not call QCursor::setPos() twice
        // wrap mouse from top to bottom
        if (mousePos.Y <= mouseContainer.Top + 4 &&
   VerticalOffset < ScrollableHeight - 10)
        {
          mousePos.Y = (mouseContainer.Bottom - 5);
          System.Windows.Forms.Cursor.Position = new System.Drawing.Point((int)PointToScreen(mousePos).X, (int)PointToScreen(mousePos).Y);
        }
        // wrap mouse from bottom to top
        else if (mousePos.Y >= mouseContainer.Bottom - 4 &&
      VerticalOffset > 10)
        {
          mousePos.Y = (mouseContainer.Top + 5);
          System.Windows.Forms.Cursor.Position = new System.Drawing.Point((int)PointToScreen(mousePos).X, (int)PointToScreen(mousePos).Y);
        }
        // wrap mouse from left to right
        if (mousePos.X <= mouseContainer.Left + 4 &&
             HorizontalOffset < ScrollableWidth - 10)
        {
          mousePos.X = (mouseContainer.Right - 5);
          System.Windows.Forms.Cursor.Position = new System.Drawing.Point((int)PointToScreen(mousePos).X, (int)PointToScreen(mousePos).Y);
        }
        // wrap mouse from right to left
        else if (mousePos.X >= mouseContainer.Right - 4 &&
      HorizontalOffset > 10)
        {
          mousePos.X = (mouseContainer.Left + 5);
          System.Windows.Forms.Cursor.Position = new System.Drawing.Point((int)PointToScreen(mousePos).X, (int)PointToScreen(mousePos).Y);
        }

        // remember last position
        this.m_dragStart = mousePos;

        // scroll page by position increment
        // TODO: Does this trigger two draw events?
        ScrollToHorizontalOffset(HorizontalOffset + delta.X);
        ScrollToVerticalOffset(VerticalOffset + delta.Y);
      }
    }

    private void StreckeView_MouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
      if (m_StreckeView_MouseDown_IgnoredByScrollBar)
      {
        e.Handled = false;
        m_StreckeView_MouseDown_IgnoredByScrollBar = false;
        return;
      }
      // 8.8.4-osm.67: Rechtsklick ohne Verschieben melden (nicht auf Elementen mit eigenem Kontextmenue, z.B. Betriebsstellen)
      if (e.ChangedButton == System.Windows.Input.MouseButton.Right && m_rechtsKlickStart.HasValue)
      {
        var pos = e.GetPosition(this);
        bool verschoben = (pos - m_rechtsKlickStart.Value).Length > 4;
        bool eigenesMenue = m_rechtsKlickQuelle is FrameworkElement fe && fe.ContextMenu != null;
        m_rechtsKlickStart = null;
        m_rechtsKlickQuelle = null;
        if (!verschoben && !eigenesMenue)
          RechtsKlick?.Invoke(pos);
      }
      // 8.8.7-osm.195: ebenso Linksklick (Fahrstrassen-Finder)
      if (e.ChangedButton == System.Windows.Input.MouseButton.Left && m_linksKlickStart.HasValue)
      {
        var pos = e.GetPosition(this);
        bool verschoben = (pos - m_linksKlickStart.Value).Length > 4;
        bool eigenesMenue = m_linksKlickQuelle is FrameworkElement fe && fe.ContextMenu != null;
        m_linksKlickStart = null;
        m_linksKlickQuelle = null;
        if (!verschoben && !eigenesMenue)
          LinksKlick?.Invoke(pos);
      }
      this.m_rechteMaustasteGedrueckt = false;
      this.m_linkeMaustasteGedrueckt = false;
      //this->setCursor(Qt::OpenHandCursor);
      this.Cursor = System.Windows.Input.Cursors.SizeAll;
    }

    private void StreckeView_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
      if (e.ChangedButton == System.Windows.Input.MouseButton.Right)
      {
        SkaliereAufAnsicht(true);
      }
    }

    public void Zentrieren(double x, double y)
    {
      if (m_scaler.LayoutTransform is MatrixTransform)
      {
        if (m_scaler.LayoutTransform == MatrixTransform.Identity) m_scaler.LayoutTransform = new MatrixTransform();
        var mTransf = (MatrixTransform)m_scaler.LayoutTransform;
        var mat = mTransf.Matrix;
        //var matDownwards = this.TransformToDescendant((System.Windows.Media.Visual)m_scaler.Content);
        var scenePoint = new System.Windows.Point(x, y);
        //var scenePoint = m_currentMouseLoc.HasValue ? mTransf.Inverse.Transform(
        //    m_currentMouseLoc.Value + new System.Windows.Vector(this.ContentHorizontalOffset, this.ContentVerticalOffset)) : new System.Windows.Point();
        mat.Scale(1, 1);
        mTransf.Matrix = mat;
        var mat2 = mat;
        mat2.Invert();
        m_reverseTransform.Matrix = mat2;
        UpdateLayout();
        var matUpwards = ((System.Windows.Media.Visual)m_scaler.Content).TransformToAncestor(this);
        var newScenePoint = matUpwards.Transform(scenePoint);
        double centerX = this.ViewportWidth / 2.0;
        double centerY = this.ViewportHeight / 2.0;
        //var newScenePoint = mTransf.Transform(scenePoint);
        this.ScrollToHorizontalOffset(this.HorizontalOffset + newScenePoint.X-centerX);
        this.ScrollToVerticalOffset(this.VerticalOffset + newScenePoint.Y-centerY);
      }
    }

    /// <summary>
    /// 8.8.4-osm.6: Haelt einen Szenenpunkt (z.B. das Zug-Fadenkreuz) sichtbar. Verlaesst er den inneren Bereich
    /// der Ansicht (randAnteil je Seite), wird er wieder in die Mitte gescrollt. Zoom und Drehung bleiben erhalten.
    /// </summary>
    public void HalteSichtbar(System.Windows.Point szenenPunkt, double randAnteil = 0.15)
    {
      if (m_scaler.Content is not StreckeScene scene || ViewportWidth <= 0 || ViewportHeight <= 0)
        return;

      GeneralTransform t;
      try
      {
        t = scene.TransformToAncestor(this);
      }
      catch (InvalidOperationException)
      {
        return; // Szene (noch) nicht im visuellen Baum
      }

      var p = t.Transform(szenenPunkt);  // Position relativ zum sichtbaren Bereich
      double randX = ViewportWidth * randAnteil;
      double randY = ViewportHeight * randAnteil;
      if (p.X >= randX && p.X <= ViewportWidth - randX && p.Y >= randY && p.Y <= ViewportHeight - randY)
        return; // noch gut sichtbar

      ScrollToHorizontalOffset(HorizontalOffset + p.X - ViewportWidth / 2.0);
      ScrollToVerticalOffset(VerticalOffset + p.Y - ViewportHeight / 2.0);
    }

    // ------------------------------------------------------------ 8.8.4-osm.12: Strichbreiten nach dem Zoomen
    private System.Windows.Threading.DispatcherTimer? m_strichTimer;
    private StreckeScene? m_strichSzene;
    private int m_strichGeneration = 0;
    private const int StrichHaeppchen = 2000;

    /// <summary>Wartet, bis das Zoomen 150 ms ruht, und zeichnet dann die Gleissegmente mit geaenderter Strichbreite neu.</summary>
    private void PlaneStrichbreitenUpdate(StreckeScene szene)
    {
      m_strichSzene = szene;
      m_strichGeneration++;  // laufendes Nachzeichnen abbrechen
      if (m_strichTimer == null)
      {
        m_strichTimer = new System.Windows.Threading.DispatcherTimer(System.Windows.Threading.DispatcherPriority.Background)
        { Interval = TimeSpan.FromMilliseconds(150) };
        m_strichTimer.Tick += (s, e) =>
        {
          m_strichTimer!.Stop();
          if (m_strichSzene == null || !ReferenceEquals(m_scaler.Content, m_strichSzene))
            return;
          var liste = m_strichSzene.IgnoreTransformations.OfType<MinBreiteGraphicsShape>().Where(x => x.BrauchtNeuzeichnen).ToList();
          ZeichneHaeppchen(liste, 0, m_strichGeneration);
        };
      }
      m_strichTimer.Stop();
      m_strichTimer.Start();
    }

    private void ZeichneHaeppchen(System.Collections.Generic.List<MinBreiteGraphicsShape> liste, int start, int generation)
    {
      if (generation != m_strichGeneration)
        return;  // inzwischen wieder gezoomt
      int ende = Math.Min(start + StrichHaeppchen, liste.Count);
      for (int i = start; i < ende; i++)
        liste[i].InvalidateVisual();
      if (ende < liste.Count)
        Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background,
          new Action(() => ZeichneHaeppchen(liste, ende, generation)));
    }

    /// <summary>8.8.4-osm.7: Szenenpunkt immer genau in die Mitte der Ansicht scrollen (Zug fest, Karte bewegt sich).</summary>
    public void ZentriereSofort(System.Windows.Point szenenPunkt)
    {
      HalteSichtbar(szenenPunkt, 0.5);  // innerer Bereich hat dann die Groesse 0 -> es wird immer zentriert
    }

    /// <summary>8.8.4-osm.69: Bildpunkte je Szeneneinheit (Meter) bei der aktuellen Vergroesserung.</summary>
    public double AktuellerLod()
    {
      var p1 = m_reverseTransform.Transform(new System.Windows.Point(0, 0));
      var p2 = m_reverseTransform.Transform(new System.Windows.Point(1, 0));
      double d = (p1 - p2).Length;
      return d > 0 ? 1.0 / d : 1.0;
    }

    /// <summary>8.8.4-osm.69: Zoom und Ausschnitt so setzen, dass der Szenenbereich ganz sichtbar ist.</summary>
    public void ZeigeBereich(Rect bereich)
    {
      if (bereich.IsEmpty || ViewportWidth <= 0 || ViewportHeight <= 0)
        return;
      double breite = Math.Max(bereich.Width, 1.0);
      double hoehe = Math.Max(bereich.Height, 1.0);
      double ziel = Math.Min(ViewportWidth / breite, ViewportHeight / hoehe);
      double faktor = ziel / AktuellerLod();
      if (faktor > 0 && !double.IsInfinity(faktor) && Math.Abs(faktor - 1.0) > 0.01)
      {
        var maus = m_currentMouseLoc;
        m_currentMouseLoc = null; // nicht um die Mausposition zoomen
        Skalieren(faktor);
        m_currentMouseLoc = maus;
      }
      UpdateLayout();
      ZentriereSofort(new System.Windows.Point(bereich.X + bereich.Width / 2.0, bereich.Y + bereich.Height / 2.0));
    }

    // ------------------------------------------------------------ 8.8.4-osm.79: Zoom in Prozent
    // 0 % = ganze Karte im Fenster, 100 % = MaxLod; dazwischen logarithmisch (gleiche Schritte = gleicher Zoomfaktor).
    /// <summary>Groesster Zoom fuer 100 % (Bildpunkte je Meter).</summary>
    public const double MaxLod = 10.0;
    private StreckeScene? m_szene;

    /// <summary>Zoom (Bildpunkte je Meter), bei dem die ganze Karte ins Fenster passt; 0, wenn unbekannt.</summary>
    public double GesamtLod()
    {
      if (m_szene == null || m_szene.DisplaArea.IsEmpty || ViewportWidth <= 0 || ViewportHeight <= 0)
        return 0;
      var bereich = m_szene.DisplaArea;
      return Math.Min(ViewportWidth / Math.Max(bereich.Width, 1.0), ViewportHeight / Math.Max(bereich.Height, 1.0));
    }

    /// <summary>Aktueller Zoom in Prozent (0..100); -1, wenn keine Karte angezeigt wird.</summary>
    public double ZoomProzent()
    {
      double lodGesamt = GesamtLod();
      if (lodGesamt <= 0)
        return -1;
      double lodMax = Math.Max(MaxLod, lodGesamt * 1.01);
      double p = 100.0 * Math.Log(AktuellerLod() / lodGesamt) / Math.Log(lodMax / lodGesamt);
      if (double.IsNaN(p))
        return -1;
      return Math.Max(0.0, Math.Min(100.0, p));
    }

    /// <summary>Zoom in Prozent setzen; die Bildmitte bleibt erhalten (0 % zeigt die ganze Karte).</summary>
    public void SetzeZoomProzent(double prozent)
    {
      double lodGesamt = GesamtLod();
      if (lodGesamt <= 0 || m_szene == null)
        return;
      prozent = Math.Max(0.0, Math.Min(100.0, prozent));
      if (prozent < 0.5)
      {
        ZeigeBereich(m_szene.DisplaArea);
        return;
      }
      double lodMax = Math.Max(MaxLod, lodGesamt * 1.01);
      double lod = lodGesamt * Math.Pow(lodMax / lodGesamt, prozent / 100.0);
      var mitte = SichtbareMitte();
      var bereich = m_szene.DisplaArea;
      SetzeAnsicht(mitte ?? new System.Windows.Point(bereich.X + bereich.Width / 2.0, bereich.Y + bereich.Height / 2.0), lod);
    }

    /// <summary>8.8.4-osm.76: Zoom (Bildpunkte je Meter) setzen und den Szenenpunkt in die Bildmitte scrollen.</summary>
    public void SetzeAnsicht(System.Windows.Point szenenMitte, double lod)
    {
      if (lod > 0 && !double.IsInfinity(lod) && !double.IsNaN(lod))
      {
        double faktor = lod / AktuellerLod();
        if (faktor > 0 && !double.IsInfinity(faktor) && Math.Abs(faktor - 1.0) > 0.001)
        {
          var maus = m_currentMouseLoc;
          m_currentMouseLoc = null; // nicht um die Mausposition zoomen
          Skalieren(faktor);
          m_currentMouseLoc = maus;
        }
      }
      UpdateLayout();
      ZentriereSofort(szenenMitte);
    }

    /// <summary>8.8.4-osm.66: Mitte des sichtbaren Bereichs in Szenenkoordinaten (null, wenn keine Szene angezeigt wird).</summary>
    public System.Windows.Point? SichtbareMitte()
    {
      if (m_scaler.Content is not StreckeScene scene || ViewportWidth <= 0 || ViewportHeight <= 0)
        return null;
      try
      {
        var t = this.TransformToDescendant(scene);
        return t?.Transform(new System.Windows.Point(ViewportWidth / 2.0, ViewportHeight / 2.0));
      }
      catch (InvalidOperationException)
      {
        return null;
      }
    }

    public System.Windows.Controls.ContentControl m_scaler = new();
    public System.Windows.Media.MatrixTransform m_reverseTransform = new();
    public EventHandler m_reverseTransform_Changed = null;
    public void ResetScene(StreckeScene p)//(System.Windows.Media.Visual p)
    {
      m_szene = p; // 8.8.4-osm.79
      m_scaler.Content = p;
      Content = m_scaler;
      Measure(new System.Windows.Size(Double.PositiveInfinity, Double.PositiveInfinity));
      Size desiredsize = p.DesiredSize;
      m_reverseTransform.Changed -= m_reverseTransform_Changed;
      m_reverseTransform_Changed = delegate (object? sender, EventArgs e)
            {
              var p1 = m_reverseTransform.Transform(new System.Windows.Point(0, 0));
              var p2 = m_reverseTransform.Transform(new System.Windows.Point(1, 0));
              var lod = 1 / ((((System.Windows.Vector)p1) - ((System.Windows.Vector)p2)).Length);
              foreach (IIgnoreTransformation itf in p.IgnoreTransformations)
              {
                itf.SetLod(lod);
              }
              UpdateBackgroundStrokeThickness(0.5 / lod);
              PlaneStrichbreitenUpdate(p); // 8.8.4-osm.12
            };
      m_reverseTransform.Changed += m_reverseTransform_Changed;

      foreach (IIgnoreTransformation itf in p.IgnoreTransformations)
      {
        itf.AssignInverseTransform(m_reverseTransform);
      }
      {
        var p1 = m_reverseTransform.Transform(new System.Windows.Point(0, 0));
        var p2 = m_reverseTransform.Transform(new System.Windows.Point(1, 0));
        var lod = 1 / ((((System.Windows.Vector)p1) - ((System.Windows.Vector)p2)).Length);
        foreach (IIgnoreTransformation itf in p.IgnoreTransformations)
        {
          itf.SetLod(lod);
        }
        UpdateBackgroundStrokeThickness(0.5 / lod);
      }
      ;
      if (m_grid.Parent != null)
      {
        ((StreckeScene)m_grid.Parent).Children.Remove(m_grid);
      }
      m_grid.Children.Clear();
      m_gridItems.Clear();
      m_gridItems = CreateBackground(p.DisplaArea);
      foreach (var i in m_gridItems) { m_grid.Children.Add(i); }
      p.Children.Insert(0, m_grid);

      // 8.8.4-osm.1: OSM-Layer neu aufbauen und ganz unten (unter dem Raster) einfuegen
      if (m_osmLayer != null)
      {
        m_osmLayer.Clear();
        (m_osmLayer.Parent as Panel)?.Children.Remove(m_osmLayer);
        m_osmLayer = null;
      }
      var osmLayer = new OsmBackgroundLayer(p.m_utmRefPunkt, p.DisplaArea, OsmTileProvider.Default);
      if (osmLayer.IsUsable)
      {
        m_osmLayer = osmLayer;
        m_osmLayer.Opacity = m_osmOpacity;
        m_osmLayer.Visibility = m_osmEnabled ? Visibility.Visible : Visibility.Collapsed;
        p.Children.Insert(0, m_osmLayer);
      }
      m_grid.Visibility = (m_osmEnabled && m_osmLayer != null) ? Visibility.Collapsed : Visibility.Visible;
      ScheduleOsmUpdate();
    }

    public System.Windows.Controls.Canvas m_grid = new();
    public System.Collections.Generic.List<System.Windows.Shapes.Line> m_gridItems = new();
    public static System.Collections.Generic.List<System.Windows.Shapes.Line> CreateBackground(System.Windows.Rect rect)
    {
      var value = new System.Collections.Generic.List<System.Windows.Shapes.Line>();

      int gridSize = 1000;

      float left = (int)(rect.Left) - ((int)(rect.Left) % gridSize);
      float top = (int)(rect.Top) - ((int)(rect.Top) % gridSize);

      List<System.Windows.Point> points = new();

      for (int i = 0; left + i * gridSize < rect.Right; ++i)
      {
        float x = left + i * gridSize;
        points.Add(new System.Windows.Point(x, rect.Top));
        points.Add(new System.Windows.Point(x, rect.Bottom));
      }
      for (int i = 0; top + i * gridSize < rect.Bottom; ++i)
      {
        float y = top + i * gridSize;
        points.Add(new System.Windows.Point(rect.Left, y));
        points.Add(new System.Windows.Point(rect.Right, y));
      }

      for (int i = 0; i < points.Count; i += 2)
      {
        var ln1 = new System.Windows.Shapes.Line();
        ln1.SetPts(points[i], points[i + 1]);
        ln1.Stroke = new SolidColorBrush(Color.FromRgb(220, 220, 220));
        value.Add(ln1);
      }
      return value;
    }
    public void UpdateBackgroundStrokeThickness(double strokeThickness)
    {
      foreach (var i in m_gridItems)
      {
        i.StrokeThickness = strokeThickness;
      }
    }
  }
  public static class LineExt
  {
    public static void SetPts(this System.Windows.Shapes.Line ln, System.Windows.Point p1, System.Windows.Point p2)
    {
      ln.X1 = p1.X;
      ln.X2 = p2.X;
      ln.Y1 = p1.Y;
      ln.Y2 = p2.Y;
    }
  }


}
