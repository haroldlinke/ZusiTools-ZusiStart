// RouteGraph2Control.FinderFenster.cs - Version: 8.8.7-osm.197 (2026-12-27) - neu: Fahrstrassen-Finder in eigenes Fenster auslagern
//
// Die Seitenleiste selbst wandert zwischen Routegraph und Fenster, Auswahl und Ergebnisse bleiben dabei erhalten.
// Schliessen des Fensters (X) holt sie in den Routegraph zurueck.
using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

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
        MinWidth = 420,
        MinHeight = 300,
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
      fenster.Closing += FinderFenster_Closing;
      m_finderFenster = fenster;
      AktualisiereFinderFensterBesitzer();
      VerfolgeHauptfenster();
      fenster.Show();
      Log.Info("Fahrstrassen-Finder: in eigenes Fenster ausgelagert");
    }

    // auch wenn das Fenster zusammen mit seinem Besitzer geschlossen wird: Seitenleiste zurueck in den Routegraph
    private void FinderFenster_Closing(object? sender, CancelEventArgs e)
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

    /// <summary>Das Fenster soll ueber dem Routegraph liegen, auch wenn dieser im Vollbild auf demselben Monitor steht.</summary>
    private void AktualisiereFinderFensterBesitzer()
    {
      if (m_finderFenster is not { } fenster)
        return;
      var besitzer = Window.GetWindow(this) ?? RoutegraphHost.Current.HauptFenster;
      if (besitzer != null && besitzer.IsLoaded && !ReferenceEquals(besitzer, fenster) && !ReferenceEquals(besitzer, fenster.Owner))
        fenster.Owner = besitzer;
    }

    // vor dem Andocken des Vollbildfensters aufrufen: es schliesst sonst alle Fenster, die ihm gehoeren
    private void LoeseFinderFensterVomVollbild()
    {
      if (m_finderFenster is { } fenster && RoutegraphHost.Current.HauptFenster is { IsLoaded: true } haupt)
        fenster.Owner = haupt;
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
    }

    //-------------------------------------------------------------------
    // Groesse und Position: "Links;Oben;Breite;Hoehe;Maximiert"
    private void SetzeFinderFensterLage(Window fenster)
    {
      var teile = (RoutegraphHost.Einstellungen.RG_FinderFenster ?? "").Split(';');
      var zahlen = teile.Take(4).Select(t => double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out double z) ? z : double.NaN).ToArray();
      Rect lage;
      if (zahlen.Length == 4 && !zahlen.Any(double.IsNaN) && zahlen[2] > 0 && zahlen[3] > 0)
        lage = new Rect(zahlen[0], zahlen[1], zahlen[2], zahlen[3]);
      else if (BildschirmBereich() is { } bereich) // beim ersten Mal dort, wo die Seitenleiste gerade steht
        lage = new Rect(Math.Max(bereich.Left, bereich.Right - 640), bereich.Top, 640, Math.Max(500, bereich.Height));
      else
        lage = new Rect(100, 100, 640, 800);

      // Titelleiste muss erreichbar sein, z.B. wenn der zweite Bildschirm fehlt
      var schirm = new Rect(SystemParameters.VirtualScreenLeft, SystemParameters.VirtualScreenTop, SystemParameters.VirtualScreenWidth, SystemParameters.VirtualScreenHeight);
      fenster.Width = Math.Min(lage.Width, schirm.Width);
      fenster.Height = Math.Min(lage.Height, schirm.Height);
      fenster.Left = Math.Clamp(lage.Left, schirm.Left, Math.Max(schirm.Left, schirm.Right - 200));
      fenster.Top = Math.Clamp(lage.Top, schirm.Top, Math.Max(schirm.Top, schirm.Bottom - 100));
      if (teile.Length > 4 && teile[4] == "1") // erst nach dem Oeffnen, damit es auf dem gemerkten Bildschirm geschieht
        fenster.SourceInitialized += (s, e) => fenster.WindowState = WindowState.Maximized;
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
