// RoutegraphHost.cs - Version: 8.8.7-osm.238 (2027-01-01) - Einstellung RG_FinderWeichennummern
// RoutegraphHost.cs - Version: 8.8.7-osm.197 (2026-12-27) - Einstellung RG_FinderFenster
// RoutegraphHost.cs - Version: 8.8.6-osm.114 (2026-12-09) - BetriebsstellenMenue: Kontextmenue nur, wenn die Anwendung es anbietet
// RoutegraphHost.cs - Version: 8.8.6-osm.110 (2026-12-08) - neu: Anbindung von Routegraph2Lib an die Anwendung (ZusiStart, ZusiMeter)
// Ersetzt die direkten Zugriffe von Routegraph2 auf ZusiStart (Properties.Settings, DataManager, LocalizationManager, MainWindow).
// Die Anwendung setzt beim Start RoutegraphHost.Current auf eine eigene Implementierung (meist abgeleitet von StandardRoutegraphHost).
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace ZusiCLIProject.Routegraph2
{
  // frueher in ZusiStart.Data (DataManager.cs)
  public record UtmBounds(double MinE, double MinN, double MaxE, double MaxN);
  public record CanvasBounds(double MinX, double MinY, double MaxX, double MaxY);

  /// <summary>Einstellungen des Routegraphen. Die Namen entsprechen den Einstellungen RG_* von ZusiStart.</summary>
  public interface IRoutegraphEinstellungen
  {
    bool RG_OsmHintergrund { get; set; }
    double RG_OsmDeckkraft { get; set; }
    bool RG_SignaleImZusiNetz { get; set; }
    bool RG_ZugFolgen { get; set; }
    bool RG_ZugZentriert { get; set; }
    bool RG_Betriebsstellennamen { get; set; }
    bool RG_BetriebsstellenRot { get; set; }
    bool RG_NurBahnhoefe { get; set; }
    double RG_StrichbreiteFahrplan { get; set; }
    double RG_StrichbreiteZusi { get; set; }
    string RG_FarbeFahrplan { get; set; }
    string RG_FarbeZusi { get; set; }
    bool RG_Cache { get; set; }
    string RG_LetzteAnsicht { get; set; }
    string RG_ZoomTasten { get; set; }
    bool RG_NetzVorladen { get; set; }
    bool RG_FahrplanRoutegraph { get; set; }
    string RG_Visualisierung { get; set; }
    bool RG_GleiseOhneGleisfunktion { get; set; }
    bool RG_Bahnsteige { get; set; }
    bool RG_AutoErzeugen { get; set; }
    /// <summary>Lage des Fensters "Fahrstrassen-Finder" ("Links;Oben;Breite;Hoehe;Maximiert"), leer = noch nie benutzt.</summary>
    string RG_FinderFenster { get; set; } // 8.8.7-osm.197
    /// <summary>Fahrstrassen-Finder: Weichennummern im Gleisplan zeigen.</summary>
    bool RG_FinderWeichennummern { get; set; } // 8.8.7-osm.238
    void Save();
  }

  /// <summary>
  /// Einstellungen mit den Standardwerten von ZusiStart. Mit Dateiname werden sie als JSON gelesen und bei Save() geschrieben,
  /// ohne Dateiname nur im Speicher gehalten.
  /// </summary>
  public class StandardRoutegraphEinstellungen : IRoutegraphEinstellungen
  {
    private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(StandardRoutegraphEinstellungen));

    [System.Text.Json.Serialization.JsonIgnore]
    public string? Dateiname { get; set; }

    public bool RG_OsmHintergrund { get; set; } = false;
    public double RG_OsmDeckkraft { get; set; } = 0.5;
    public bool RG_SignaleImZusiNetz { get; set; } = false;
    public bool RG_ZugFolgen { get; set; } = true;
    public bool RG_ZugZentriert { get; set; } = false;
    public bool RG_Betriebsstellennamen { get; set; } = true;
    public bool RG_BetriebsstellenRot { get; set; } = true;
    public bool RG_NurBahnhoefe { get; set; } = false;
    public double RG_StrichbreiteFahrplan { get; set; } = 1;
    public double RG_StrichbreiteZusi { get; set; } = 1;
    public string RG_FarbeFahrplan { get; set; } = "#FF000000";
    public string RG_FarbeZusi { get; set; } = "#FF000000";
    public bool RG_Cache { get; set; } = true;
    public string RG_LetzteAnsicht { get; set; } = "";
    public string RG_ZoomTasten { get; set; } = "0;50;80";
    public bool RG_NetzVorladen { get; set; } = false;
    public bool RG_FahrplanRoutegraph { get; set; } = true;
    public string RG_Visualisierung { get; set; } = "KeineMenuItem";
    public bool RG_GleiseOhneGleisfunktion { get; set; } = true;
    public bool RG_Bahnsteige { get; set; } = true;
    public bool RG_AutoErzeugen { get; set; } = false;
    public string RG_FinderFenster { get; set; } = ""; // 8.8.7-osm.197
    public bool RG_FinderWeichennummern { get; set; } = false; // 8.8.7-osm.238

    /// <summary>Liest die Einstellungen aus der Datei; fehlt sie oder ist sie fehlerhaft, gelten die Standardwerte.</summary>
    public static StandardRoutegraphEinstellungen Laden(string dateiname)
    {
      StandardRoutegraphEinstellungen? e = null;
      try
      {
        if (File.Exists(dateiname))
          e = JsonSerializer.Deserialize<StandardRoutegraphEinstellungen>(File.ReadAllText(dateiname));
      }
      catch (Exception ex)
      {
        Log.Warn("Routegraph-Einstellungen konnten nicht gelesen werden: " + dateiname, ex);
      }
      e ??= new StandardRoutegraphEinstellungen();
      e.Dateiname = dateiname;
      return e;
    }

    public virtual void Save()
    {
      if (string.IsNullOrEmpty(Dateiname))
        return;
      try
      {
        var ordner = Path.GetDirectoryName(Dateiname);
        if (!string.IsNullOrEmpty(ordner))
          Directory.CreateDirectory(ordner);
        File.WriteAllText(Dateiname, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
      }
      catch (Exception ex)
      {
        Log.Warn("Routegraph-Einstellungen konnten nicht gespeichert werden: " + Dateiname, ex);
      }
    }
  }

  /// <summary>Was Routegraph2Lib von der Anwendung braucht.</summary>
  public interface IRoutegraphHost
  {
    IRoutegraphEinstellungen Einstellungen { get; }

    /// <summary>Besitzer fuer Fortschrittsfenster.</summary>
    Window? HauptFenster { get; }

    /// <summary>Dock-Verwaltung (AvalonDock), falls der Routegraph in einem Dock-Fenster liegt; sonst null.</summary>
    AvalonDock.DockingManager? DockManager { get; }

    /// <summary>Uebersetzt einen Anzeigetext.</summary>
    string Uebersetze(string text);

    /// <summary>Streckenmodule, die die Zuege des Fahrplans benutzen (fuer "nur benutzte Module").</summary>
    IReadOnlyCollection<string> BenutzteStreckenmodule { get; }

    /// <summary>Klick auf einen Zugnamen: Zugliste nach dieser Zugnummer filtern.</summary>
    void ZugnummerFiltern(string zugnummer);

    /// <summary>Gleisbelegung einer Betriebsstelle zeigen.</summary>
    void GleisbelegungZeigen(string betriebsstelle);

    /// <summary>Zuege zeigen, die ueber eine Betriebsstelle fahren.</summary>
    void ZuegeUeberBetriebsstelleZeigen(string betriebsstelle);

    /// <summary>Kontextmenue an Betriebsstellen (Zugliste filtern, Gleisbelegung, Zuege ueber Betriebsstelle) anzeigen. // 8.8.6-osm.114</summary>
    bool BetriebsstellenMenue { get; } // 8.8.6-osm.114
  }

  /// <summary>Standard: nichts angebunden, Einstellungen nur im Speicher.</summary>
  public class StandardRoutegraphHost : IRoutegraphHost
  {
    private IRoutegraphEinstellungen _einstellungen = new StandardRoutegraphEinstellungen();
    public virtual IRoutegraphEinstellungen Einstellungen => _einstellungen;
    public virtual Window? HauptFenster => Application.Current?.MainWindow;
    public virtual AvalonDock.DockingManager? DockManager => null;
    public virtual string Uebersetze(string text) => text;
    public virtual IReadOnlyCollection<string> BenutzteStreckenmodule => Array.Empty<string>();
    public virtual void ZugnummerFiltern(string zugnummer) { }
    public virtual void GleisbelegungZeigen(string betriebsstelle) { }
    public virtual void ZuegeUeberBetriebsstelleZeigen(string betriebsstelle) { }
    public virtual bool BetriebsstellenMenue => false; // 8.8.6-osm.114: nur Anwendungen mit Zugliste (ZusiStart)
  }

  public static class RoutegraphHost
  {
    public static IRoutegraphHost Current { get; set; } = new StandardRoutegraphHost();
    public static IRoutegraphEinstellungen Einstellungen => Current.Einstellungen;
  }

  /// <summary>Zustand des Routegraphen, der frueher im DataManager von ZusiStart lag.</summary>
  public sealed class RoutegraphDaten
  {
    public static RoutegraphDaten Instance { get; } = new();

    /// <summary>Fahrplan, fuer den der Routegraph beim naechsten Anzeigen erstellt werden soll.</summary>
    public string routeGraphOpenFile = "";
    public TrackingItem? rg_trackingItem = null;
    public int utm_dx = 0;
    public int utm_dy = 0;
    public UtmBounds utmBounds = new UtmBounds(0, 0, 0, 0);
    public CanvasBounds canvasBounds = new CanvasBounds(0, 0, 0, 0);
    public bool RO_show_optimised_Streckenmodule = false;

    /// <summary>Betriebsstellen des ausgewaehlten Zuges (rot gekennzeichnet).</summary>
    public ObservableCollection<string> Betriebsstellen { get; } = new();
    public static bool betriebstelle_in_rot = false;
  }
  // frueher ZusiStart.Miscellaneous.LogHelper
  internal static class LogHelper
  {
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(typeof(LogHelper));

    public static void LogException(Exception ex, string? message = null)
    {
      var capturedStack = new System.Diagnostics.StackTrace(true);
      log.Error($"{message}\nCaptured stack:\n{capturedStack}", ex);
    }
  }
}
