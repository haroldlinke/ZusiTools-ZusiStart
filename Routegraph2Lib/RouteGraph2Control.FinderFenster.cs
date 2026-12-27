// RouteGraph2Control.FinderFenster.cs - Version: 8.8.7-osm.210 (2026-12-27) - groessere Mindestbreite
// RouteGraph2Control.FinderFenster.cs - Version: 8.8.7-osm.198 (2026-12-27) - Esc im Finder-Fenster beendet das Vollbild
// RouteGraph2Control.FinderFenster.cs - Version: 8.8.7-osm.197 (2026-12-27) - neu: Fahrstrassen-Finder in eigenes Fenster auslagern
//
// Die Seitenleiste selbst wandert zwischen Routegraph und Fenster, Auswahl und Ergebnisse bleiben dabei erhalten.
// Schliessen des Fensters (X) holt sie in den Routegraph zurueck.
using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AvalonDock.Layout;

namespace ZusiCLIProject.Routegraph2
{
  public partial class RouteGraph2Control
  {
    private Window? m_finderFenster;
    private Panel? m_finderPlatz;           // Platz im Routegraph
    private int m_finderPlatzIndex;
    private double m_finderBreite;
    private Thickness m_finderRand;
    private Window? m_finderHauptfensterSichtbar; // Fenster, dessen Sichtbarkeit verfolgt wird

    private void FinderFensterUmschalten()
    {
      if (m_finderFenster != null)
        m_finderFenster.Close();
      else
        LagereFinderAus();
    }

    private void LagereFinderAus()
    {
      if (m_finder.Parent is not Panel platz)
        return;
      var fenster = new Window
      {
        Title = "Fahrstraßen-Finder",
        //MinWidth = 420, // 8.8.7-osm.210
        MinWidth = 580, // 8.8.7-osm.210: Platz fuer die Spalte Hinweis
        MinHeight = 520,
        WindowStartupLocation = WindowStartupLocation.Manual,
        FontFamily = FontFamily,
        FontSize = FontSize,
        ShowActivated = true,
      };
      SetzeFinderFensterLage(fenster);

      m_finderPlatz = platz;
      m_finderPlatzIndex = platz.Children.IndexOf(m_finder);
      m_finderBreite = m_finder.Width;
      m_finderRand = m_finder.Margin;
      platz.Children.Remove(m_finder);
      m_finder.Width = double.NaN;
      m_finder.Margin = new Thickness(0);
      m_finder.ZeigeAusgelagert(true);
      fenster.Content = m_finder;
      fenster.Closing += (s, e) => HoleFinderZurueck();
      fenster.Closed += (s, e) => HoleFinderZurueck(); // Closing kommt nicht, wenn der Besitzer geschlossen wird
      fenster.KeyDown += (s, e) => // 8.8.7-osm.198: nicht Preview, damit Esc zuerst offene Auswahllisten schliesst
      {
        if (m_imVollbild)
          Vollbild_KeyDown(fenster, e);
      };
      m_finderFenster = fenster;
      AktualisiereFinderFensterBesitzer();
      VerfolgeHauptfenster();
      fenster.Show();
      Log.Info("Fahrstrassen-Finder: in eigenes Fenster ausgelagert");
    }

    // Fenster wird geschlossen: Seitenleiste zurueck in den Routegraph
    private void HoleFinderZurueck()
    {
      if (m_finderFenster is not { } fenster || m_finderPlatz is not { } platz)
        return;
      MerkeFinderFensterLage(fenster);
      m_finderFenster = null;
      fenster.Content = null;
      m_finder.Width = m_finderBreite;
      m_finder.Margin = m_finderRand;
      m_finder.ZeigeAusgelagert(false);
      platz.Children.Insert(Math.Min(m_finderPlatzIndex, platz.Children.Count), m_finder);
      Log.Info("Fahrstrassen-Finder: Fenster geschlossen, wieder im Routegraph");
    }

    /// <summary>Finder und "Bedingungen" sollen ueber dem Routegraph liegen, auch wenn dieser im Vollbild auf demselben Monitor steht.</summary>
    private void AktualisiereFinderFensterBesitzer() => SetzeFinderFensterBesitzer(FinderBesitzer());

    // vor dem Andocken des Vollbildfensters aufrufen: es schliesst sonst alle Fenster, die ihm gehoeren
    private void LoeseFinderFensterVomVollbild() => SetzeFinderFensterBesitzer(RoutegraphHost.Current.HauptFenster);

    private void SetzeFinderFensterBesitzer(Window? besitzer)
    {
      if (besitzer is not { IsLoaded: true })
        return;
      foreach (var fenster in new[] { m_finderFenster, m_bedingungenFenster })
        if (fenster != null && !ReferenceEquals(fenster.Owner, besitzer))
        {
          fenster.Owner = besitzer;
          // Windows ordnet ein schon sichtbares Fenster beim Besitzerwechsel nicht neu ein
          var handle = new System.Windows.Interop.WindowInteropHelper(fenster).Handle;
          if (handle != IntPtr.Zero)
            SetWindowPos(handle, IntPtr.Zero, 0, 0, 0, 0, SwpNoSize | SwpNoMove | SwpNoActivate); // IntPtr.Zero = HWND_TOP
        }
    }

    private const uint SwpNoSize = 0x0001;
    private const uint SwpNoMove = 0x0002;
    private const uint SwpNoActivate = 0x0010;

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint flags);

    // Im Vollbild das schwebende Dock-Fenster; Window.GetWindow liefert auch dann das Hauptfenster
    private Window? FinderBesitzer()
    {
      if (m_imVollbild && RouteGraphAnchorable() is { IsFloating: true } anchorable
          && RoutegraphHost.Current.DockManager?.FloatingWindows.FirstOrDefault(w =>
               (w.Model as ILayoutContainer)?.Descendents().OfType<LayoutAnchorable>().Contains(anchorable) == true) is { } schwebend)
        return schwebend;
      return RoutegraphHost.Current.HauptFenster ?? Window.GetWindow(this);
    }

    // ZusiStart blendet sich waehrend einer Zugfahrt aus
    private void VerfolgeHauptfenster()
    {
      if (m_finderHauptfensterSichtbar != null || RoutegraphHost.Current.HauptFenster is not { } haupt)
        return;
      m_finderHauptfensterSichtbar = haupt;
      haupt.IsVisibleChanged += (s, e) =>
      {
        if (m_finderFenster != null)
          m_finderFenster.Visibility = haupt.IsVisible ? Visibility.Visible : Visibility.Hidden;
      };
      haupt.Closing += (s, e) =>
      {
        if (m_finderFenster != null)
          MerkeFinderFensterLage(m_finderFenster);
      };
    }

    //-------------------------------------------------------------------
    // Groesse und Position: "Links;Oben;Breite;Hoehe;Maximiert"
    private void SetzeFinderFensterLage(Window fenster)
    {
      var teile = (RoutegraphHost.Einstellungen.RG_FinderFenster ?? "").Split(';');
      var zahlen = teile.Take(4).Select(t => double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out double z) ? z : double.NaN).ToArray();
      Rect lage;
      bool gemerkt = zahlen.Length == 4 && zahlen.All(double.IsFinite) && zahlen[2] > 0 && zahlen[3] > 0
                     && TitelleisteErreichbar(new Point(zahlen[0], zahlen[1])); // sonst fehlt z.B. der zweite Bildschirm
      if (gemerkt)
        lage = new Rect(zahlen[0], zahlen[1], zahlen[2], zahlen[3]);
      else if (BildschirmBereich() is { } bereich) // beim ersten Mal dort, wo die Seitenleiste gerade steht
        lage = new Rect(Math.Max(bereich.Left, bereich.Right - 640), bereich.Top, 640, Math.Max(500, bereich.Height));
      else
        lage = new Rect(100, 100, 640, 800);

      var schirm = new Rect(SystemParameters.VirtualScreenLeft, SystemParameters.VirtualScreenTop, SystemParameters.VirtualScreenWidth, SystemParameters.VirtualScreenHeight);
      fenster.Width = Math.Min(lage.Width, schirm.Width);
      fenster.Height = Math.Min(lage.Height, schirm.Height);
      fenster.Left = Math.Clamp(lage.Left, schirm.Left, Math.Max(schirm.Left, schirm.Right - 200));
      fenster.Top = Math.Clamp(lage.Top, schirm.Top, Math.Max(schirm.Top, schirm.Bottom - 100));
      if (gemerkt && teile.Length > 4 && teile[4] == "1") // erst nach dem Oeffnen, damit es auf dem gemerkten Bildschirm geschieht
        fenster.SourceInitialized += (s, e) => fenster.WindowState = WindowState.Maximized;
    }

    // Liegt der Anfang der Titelleiste auf einem Bildschirm? (Bildschirme koennen verschieden gross sein)
    private bool TitelleisteErreichbar(Point obenLinks)
    {
      var dpi = System.Windows.Media.VisualTreeHelper.GetDpi(this);
      var p = new System.Drawing.Point((int)Math.Clamp((obenLinks.X + 60) * dpi.DpiScaleX, -1e6, 1e6), (int)Math.Clamp((obenLinks.Y + 15) * dpi.DpiScaleY, -1e6, 1e6));
      return System.Windows.Forms.Screen.AllScreens.Any(s => s.WorkingArea.Contains(p));
    }

    private static void MerkeFinderFensterLage(Window fenster)
    {
      var lage = fenster.RestoreBounds;
      if (lage.IsEmpty)
        return;
      var einstellungen = RoutegraphHost.Einstellungen;
      einstellungen.RG_FinderFenster = string.Format(CultureInfo.InvariantCulture, "{0:0};{1:0};{2:0};{3:0};{4}",
        lage.Left, lage.Top, lage.Width, lage.Height, fenster.WindowState == WindowState.Maximized ? 1 : 0);
      einstellungen.Save();
    }
  }
}
