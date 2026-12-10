// MainWindow.ReiterSchutz.cs - Version: 8.8.6-osm.125 (2026-12-10) - neu: Reiter "ZusiMeter" und "ZusiMeterApp" springen beim Anklicken nicht mehr heraus
// Name:        MainWindow.ReiterSchutz.cs
// Path:        MainWindow.ReiterSchutz.cs
// Author:      Harold Linke
// History of Change:
//   8.8.6-osm.125  2026-12-10  neu: gleicher Schutz wie im Routegraph (RouteGraph2Control, 8.8.5-osm.94/8.8.6-osm.113) fuer die ZusiMeter-Reiter.
//                              Beim ersten Anzeigen baut sich ZusiMeter auf (einige 100 ms). Verlaesst die Maus in dieser Zeit die Reiterleiste,
//                              waehrend WPF die Taste noch als gedrueckt kennt, startet AvalonDock (AnchorablePaneTabPanel.OnMouseLeave) ein Ziehen
//                              und macht aus dem Reiter ein schwebendes Fenster. Darum ist Abdocken (CanFloat) ab dem Klick gesperrt, bis die Maus
//                              wirklich bewegt (mindestens die Windows-Ziehdistanz) oder die Taste losgelassen wird.

using AvalonDock.Layout;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace ZusiStart
{
  public partial class MainWindow
  {
    private LayoutAnchorable? m_gesperrterZmReiter = null;        // 8.8.6-osm.125
    private ZmPunkt m_zmKlickPosition;                            // 8.8.6-osm.125

    // ZusiStart hat kein Windows Forms: Mauszeiger und Maustasten direkt ueber Win32 abfragen
    [StructLayout(LayoutKind.Sequential)]
    private struct ZmPunkt { public int X; public int Y; }

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out ZmPunkt punkt);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int taste);

    private static ZmPunkt ZmMausPosition() { GetCursorPos(out ZmPunkt p); return p; }

    // VK_LBUTTON 0x01, VK_RBUTTON 0x02, VK_MBUTTON 0x04
    private static bool ZmMaustasteGedrueckt() => (GetAsyncKeyState(0x01) & 0x8000) != 0 || (GetAsyncKeyState(0x02) & 0x8000) != 0 || (GetAsyncKeyState(0x04) & 0x8000) != 0;

    // nach InitializeComponent aufrufen
    private void ZusiMeterReiterSchutzAnmelden() // 8.8.6-osm.125
    {
      try
      {
        DockManager.PreviewMouseLeftButtonDown += ZmReiter_PreviewMouseLeftButtonDown;
        DockManager.PreviewMouseMove += ZmReiter_PreviewMouseMove;
      }
      catch (Exception ex)
      {
        _log.Error("ZusiMeter-Reiterschutz anmelden: " + ex.Message);
      }
    }

    private void ZmReiter_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e) // 8.8.6-osm.125
    {
      try
      {
        LayoutAnchorable? anchorable = null;
        DependencyObject? d = e.OriginalSource as DependencyObject;
        for (int i = 0; d != null && i < 30 && anchorable == null; i++)
        {
          if (d is AvalonDock.Controls.LayoutAnchorableTabItem tabItem)
            anchorable = tabItem.Model as LayoutAnchorable;
          else if (d is TabItem ti && ti.Content is LayoutAnchorable la)
            anchorable = la;
          d = (d is Visual || d is System.Windows.Media.Media3D.Visual3D) ? VisualTreeHelper.GetParent(d) : LogicalTreeHelper.GetParent(d);
        }
        // nur die beiden ZusiMeter-Reiter (der Routegraph hat seinen eigenen Schutz)
        if (anchorable == null || !anchorable.CanFloat)
          return;
        if (!ReferenceEquals(anchorable.Content, ZusiMeterControl) && !ReferenceEquals(anchorable.Content, ZusiMeterAppControl))
          return;
        m_zmKlickPosition = ZmMausPosition();
        m_gesperrterZmReiter = anchorable;
        anchorable.CanFloat = false;
        _log.Debug($"ZusiMeter-Reiter '{anchorable.Title}' angeklickt - Abdocken bis zum Ziehen oder Loslassen der Maustaste gesperrt");
        ZmAbdockenFreigebenNachLoslassen(anchorable);
      }
      catch (Exception ex)
      {
        _log.Error("ZusiMeter-Reiterklick: " + ex.Message);
      }
    }

    private void ZmReiter_PreviewMouseMove(object sender, MouseEventArgs e) // 8.8.6-osm.125
    {
      var reiter = m_gesperrterZmReiter;
      if (reiter == null || e.LeftButton != MouseButtonState.Pressed)
        return;
      var pos = ZmMausPosition();
      if (Math.Abs(pos.X - m_zmKlickPosition.X) < SystemParameters.MinimumHorizontalDragDistance
          && Math.Abs(pos.Y - m_zmKlickPosition.Y) < SystemParameters.MinimumVerticalDragDistance)
        return;
      m_gesperrterZmReiter = null;
      reiter.CanFloat = true;
      _log.Debug("ZusiMeter-Reiter wird gezogen - Abdocken freigegeben");
    }

    // wartet, bis keine Maustaste mehr gedrueckt ist (hoechstens 30 s) und die Anwendung ruhig ist, und gibt das Abdocken wieder frei
    private async void ZmAbdockenFreigebenNachLoslassen(LayoutAnchorable anchorable) // 8.8.6-osm.125
    {
      var sw = Stopwatch.StartNew();
      try
      {
        while (ZmMaustasteGedrueckt() && sw.ElapsedMilliseconds < 30000)
          await Task.Delay(50);
        await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.ContextIdle);
      }
      catch (Exception ex)
      {
        _log.Error("ZusiMeter-Reiter freigeben: " + ex.Message);
      }
      finally
      {
        if (ReferenceEquals(m_gesperrterZmReiter, anchorable))
          m_gesperrterZmReiter = null;
        anchorable.CanFloat = true;
        _log.Debug($"ZusiMeter-Reiter: Abdocken wieder freigegeben ({sw.ElapsedMilliseconds} ms)");
      }
    }
  }
}
