// label.cs - Version: 8.8.7-osm.238 (2027-01-01) - SetzeNeben(): Text neben den Bezugspunkt setzen (Weichennummern)
// label.cs - Version: 8.8.6-osm.114 (2026-12-09) - Kontextmenue der Betriebsstellen nur, wenn die Anwendung es anbietet (RoutegraphHost.BetriebsstellenMenue)
// label.cs - Version: 8.8.6-osm.110 (2026-12-08) - Routegraph2Lib: Zugriffe auf ZusiStart ueber RoutegraphHost/RoutegraphDaten
// label.cs
// Version: 8.8.4-osm.78 (2026-11-30) - rote Kennzeichnung zentral ueber StreckeScene.FaerbeBetriebsstellen (keine Anmeldung je Label mehr:
//          Loaded/Unloaded kamen beim Ein-/Aushaengen der Szene in falscher Reihenfolge, die Labels waren dann abgemeldet)
// Version: 8.8.4-osm.13 (2026-11-25) - im ZUSI-Routegraph Kontextmenue "Züge anzeigen, die diese Betriebsstelle durchfahren" (gemeinsames Menue)
// Version: 8.8.4-osm.8 (2026-11-24) - Anmeldung an Betriebsstellenliste bei Loaded (Szene wird wiederverwendet)
//using Sovoma; // 8.8.6-osm.110
using System;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using ZusiCLIProject.Routegraph2;
//using ZusiStart.Data; // 8.8.6-osm.110
//using static ZusiStart.Data.DataManager; // 8.8.6-osm.110

namespace ZusiCLIProject.Routegraph2
{
  public class Label : Canvas, IIgnoreTransformation
  {
    public Label(string text, DpiScale predetectDpi, bool show_contextmenu = false, bool zusiNetz = false) // 8.8.4-osm.13: zusiNetz
    {
      Text = text;
      m_textBlock.Text = text;
      System.Windows.Media.FormattedText formattedText = new(text, System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
        new System.Windows.Media.Typeface(m_textBlock.FontFamily, m_textBlock.FontStyle, m_textBlock.FontWeight, m_textBlock.FontStretch),
        m_textBlock.FontSize, m_textBlock.Foreground, predetectDpi.PixelsPerDip);
      m_rectangle.Fill = new SolidColorBrush(Colors.White);
      m_rectangle.Opacity = 0.75;
      m_rectangle.Height = formattedText.Height;
      m_rectangle.Width = formattedText.Width;
      WidthCalculated = formattedText.Width;
      this.Children.Add(m_rectangle);
      this.Children.Add(m_textBlock);
      var tgr = new TransformGroup();
      tgr.Children.Add(new ScaleTransform(1, -1));
      tgr.Children.Add(new MatrixTransform(Matrix.Identity));
      tgr.Children.Add(new MatrixTransform(Matrix.Identity));
      tgr.Children.Add(new MatrixTransform(Matrix.Identity));
      this.RenderTransform = tgr;
      //SetLeft(m_rectangle, -m_rectangle.Width);
      //SetLeft(m_textBlock, -m_rectangle.Width);
      //SetTop(m_rectangle, -m_rectangle.Height);
      //SetTop(m_textBlock, -m_rectangle.Height);

      //ToDo: Align, falls nötig.
      //Farbe = System.Windows.Media.Colors.Black;

      // Registrierung auf Änderungen der Betriebsstellenliste 
      //BetriebsstellenManager.Instance.Betriebsstellen.CollectionChanged += Betriebsstellen_Changed; // 8.8.4-osm.8: nach Label_Loaded verschoben

      // Initial prüfen
      UpdateColor();

      // 8.8.4-osm.8: bei Loaded (wieder) anmelden - die ZUSI-Szene wird zwischengespeichert und erneut eingehaengt,
      // nach dem ersten Unloaded waere das Label sonst nicht mehr angemeldet
      //this.Loaded += Label_Loaded;     // 8.8.4-osm.78
      //this.Unloaded += Label_Unloaded; // 8.8.4-osm.78

      //if (!show_contextmenu) // 8.8.6-osm.114
      if (!show_contextmenu || !RoutegraphHost.Current.BetriebsstellenMenue) // 8.8.6-osm.114: nur wenn die Anwendung die Eintraege ausfuehren kann (nicht in ZusiMeter)
        return;

      // 8.8.4-osm.13: im ZUSI-Routegraph funktionieren die fahrplanbezogenen Eintraege nicht -> eigenes Menue
      if (zusiNetz)
      {
        m_textBlock.ContextMenu = ZusiNetzKontextmenue;
        return;
      }

      // Create a ContextMenu
      ContextMenu contextMenu = new ContextMenu();

      // Create menu items
      MenuItem copyItem = new MenuItem { Header = "Zugliste nach Station filtern" };
      copyItem.Click += (s, e) =>
      {
        if (!string.IsNullOrEmpty(m_textBlock.Text))
        {
          //Clipboard.SetText(m_textBlock.Text);
          RoutegraphHost.Current.ZugnummerFiltern(m_textBlock.Text.ToUpper()); // 8.8.6-osm.110
          //MessageBox.Show("Text copied to clipboard:"+m_textBlock.Text, "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }
      };

      MenuItem clearItem = new MenuItem { Header = "Clear" };
      clearItem.Click += (s, e) =>
      {
        m_textBlock.Text = string.Empty;
      };

      MenuItem GleisbelegungItem = new MenuItem { Header = "Gleisbelegung anzeigen" };
      GleisbelegungItem.Click += (s, e) =>
      {
        if (!string.IsNullOrEmpty(m_textBlock.Text))
        {
          RoutegraphHost.Current.GleisbelegungZeigen(m_textBlock.Text.ToUpper()); // 8.8.6-osm.110
        }
      };

      // Add items to the context menu
      contextMenu.Items.Add(copyItem);
      contextMenu.Items.Add(GleisbelegungItem);



      // Assign the context menu to the TextBlock
      m_textBlock.ContextMenu = contextMenu;

    }

    // 8.8.4-osm.8
    private bool m_angemeldet = false;
    private void Label_Loaded(object sender, RoutedEventArgs e)
    {
      if (!m_angemeldet)
      {
        RoutegraphDaten.Instance.Betriebsstellen.CollectionChanged += Betriebsstellen_Changed; // 8.8.6-osm.110
        m_angemeldet = true;
      }
      UpdateColor(); // Liste kann sich geaendert haben, waehrend das Label nicht angezeigt war
    }

    private void Label_Unloaded(object sender, RoutedEventArgs e)
    {
      RoutegraphDaten.Instance.Betriebsstellen.CollectionChanged -= Betriebsstellen_Changed; // 8.8.6-osm.110
      m_angemeldet = false; // 8.8.4-osm.8
    }


    // 8.8.4-osm.13: ein gemeinsames Kontextmenue fuer alle Betriebsstellen im ZUSI-Routegraph (tausende Labels);
    // die Betriebsstelle wird beim Klick ueber PlacementTarget ermittelt.
    private static ContextMenu? s_zusiNetzKontextmenue = null;
    private static ContextMenu ZusiNetzKontextmenue
    {
      get
      {
        if (s_zusiNetzKontextmenue == null)
        {
          var menu = new ContextMenu();
          var item = new MenuItem { Header = "Züge anzeigen, die diese Betriebsstelle durchfahren" };
          item.Click += (s, e) =>
          {
            if (menu.PlacementTarget is TextBlock tb && !string.IsNullOrWhiteSpace(tb.Text))
              RoutegraphHost.Current.ZuegeUeberBetriebsstelleZeigen(tb.Text); // 8.8.6-osm.110
          };
          menu.Items.Add(item);
          s_zusiNetzKontextmenue = menu;
        }
        return s_zusiNetzKontextmenue;
      }
    }

    private void Betriebsstellen_Changed(object sender, NotifyCollectionChangedEventArgs e)
    {
      UpdateColor();
    }

    /// <summary>8.8.4-osm.78: Farbe nach der Namensliste des ausgewaehlten Zuges setzen (null = schwarz).</summary>
    public void SetzeFahrplanFarbe(System.Collections.Generic.HashSet<string>? fahrplanNamen)
    {
      bool rot = RoutegraphDaten.betriebstelle_in_rot && fahrplanNamen != null && fahrplanNamen.Contains(m_textBlock.Text); // 8.8.6-osm.110
      if (rot == m_istRot)
        return;
      m_istRot = rot;
      Farbe = rot ? Colors.Red : Colors.Black;
      Panel.SetZIndex(this, rot ? 10 : 0);
    }
    private bool m_istRot = false;

    private void UpdateColor()
    {
      //bool enthalten = BetriebsstellenManager.Instance.Betriebsstellen
      //    .Contains(m_textBlock.Text, StringComparer.OrdinalIgnoreCase);
      if (RoutegraphDaten.betriebstelle_in_rot) // 8.8.6-osm.110
      {
        if (RoutegraphDaten.Instance.Betriebsstellen // 8.8.6-osm.110
            .Contains(m_textBlock.Text, StringComparer.OrdinalIgnoreCase))
        {
          Farbe = Colors.Red;
          Panel.SetZIndex(this, 10);
          m_istRot = true; // 8.8.4-osm.78
        }
        else
        {
          Farbe = Colors.Black;
          Panel.SetZIndex(this, 0);
          m_istRot = false; // 8.8.4-osm.78
        }
      }
      else
      {
        Farbe = Colors.Black;
        Panel.SetZIndex(this, 0);
      }
      //m_textBlock.Foreground = new SolidColorBrush(Farbe);
    }


    public string Text { get; private set; }
    public double WidthCalculated { get; private set; }
    private TextBlock m_textBlock = new();
    private System.Windows.Shapes.Rectangle m_rectangle = new();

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
        //var grpTransf = new TransformGroup();
        //grpTransf.Children.Add(new ScaleTransform(1, -1));
        //grpTransf.Children.Add(new TranslateTransform(value.X, value.Y));
        //this.RenderTransform = grpTransf;
      }
    }
    public TextAlignment TextAlignment
    {
      get { return m_textBlock.TextAlignment; }
      set
      {
        m_textBlock.TextAlignment = value;
        m_textBlock.RenderTransform = new TranslateTransform(0
                    - (TextAlignment == TextAlignment.Right ? WidthCalculated : 0)
                    - (TextAlignment == TextAlignment.Center ? WidthCalculated / 2 : 0)
                    , 0
          - (VerticalAlignment == VerticalAlignment.Top ? m_textBlock.DesiredSize.Height : 0)
          - (VerticalAlignment == VerticalAlignment.Center ? m_textBlock.DesiredSize.Height / 2 : 0));
        m_rectangle.RenderTransform = m_textBlock.RenderTransform;
        this.RenderTransform = this.RenderTransform;
      }
    }
    public new VerticalAlignment VerticalAlignment
    {
      get { return m_textBlock.VerticalAlignment; }
      set
      {
        m_textBlock.VerticalAlignment = value;
        m_textBlock.RenderTransform = new TranslateTransform(0
          - (TextAlignment == TextAlignment.Right ? WidthCalculated : 0)
          - (TextAlignment == TextAlignment.Center ? WidthCalculated / 2 : 0)
          , 0
          - (VerticalAlignment == VerticalAlignment.Top ? m_textBlock.DesiredSize.Height : 0)
          - (VerticalAlignment == VerticalAlignment.Center ? m_textBlock.DesiredSize.Height / 2 : 0));
        m_rectangle.RenderTransform = m_textBlock.RenderTransform;
        this.RenderTransform = this.RenderTransform;
      }
    }

    // 8.8.7-osm.238
    /// <summary>Text neben den Bezugspunkt setzen. Richtung: Einheitsvektor in Bildschirmkoordinaten (y nach unten), Abstand in Bildpunkten.</summary>
    public void SetzeNeben(Vector richtung, double abstand)
    {
      double b = m_rectangle.Width / 2.0, h = m_rectangle.Height / 2.0;
      m_textBlock.RenderTransform = new TranslateTransform(richtung.X * (b + abstand) - b, richtung.Y * (h + abstand) - h);
      m_rectangle.RenderTransform = m_textBlock.RenderTransform;
    }

    public void MoveBy(double x, double y)
    {
      Pos = new Point(Pos.X + x, Pos.Y + y);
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
