// MainWindow.Gleisbild.cs - Version: 8.8.6-osm.156 (2026-12-16) - neu: Routegraph auf einen Bahnhof zentrieren (Klick auf ein Bahnhofsrechteck im Gleisbild des Bildfahrplans)
using System;

namespace ZusiStart
{
  public partial class MainWindow // 8.8.6-osm.156
  {
    /// <summary>Reiter Routegraph zeigen und auf eine UTM-Position (km) zentrieren, z. B. einen Bahnhof aus dem Gleisbild des Bildfahrplans. // 8.8.6-osm.156</summary>
    public void RoutegraphAufBahnhof(double weKm, double nsKm, int zone, string name) // 8.8.6-osm.156
    {
      try // 8.8.6-osm.156
      {
        _log.Info($"Bildfahrplan Gleisbild: Routegraph auf {name} (UTM {weKm:0.000}/{nsKm:0.000} Zone {zone})"); // 8.8.6-osm.156
        ZeigeDockFenster("IdRouteGraph"); // 8.8.6-osm.156
        RouteGraphControl?.ZentriereAufUtm(weKm, nsKm, zone); // 8.8.6-osm.156
      }
      catch (Exception ex) // 8.8.6-osm.156
      {
        _log.Error($"Routegraph auf Bahnhof {name}: {ex.Message}"); // 8.8.6-osm.156
      }
    }
  }
}
