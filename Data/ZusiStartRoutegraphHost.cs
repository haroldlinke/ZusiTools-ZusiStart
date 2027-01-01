// ZusiStartRoutegraphHost.cs - Version: 8.8.7-osm.238 (2027-01-01) - Einstellung RG_FinderWeichennummern
// ZusiStartRoutegraphHost.cs - Version: 8.8.7-osm.197 (2026-12-27) - Einstellung RG_FinderFenster
// ZusiStartRoutegraphHost.cs - Version: 8.8.6-osm.114 (2026-12-09) - Kontextmenue der Betriebsstellen einschalten
// ZusiStartRoutegraphHost.cs - Version: 8.8.6-osm.110 (2026-12-08) - neu: Anbindung des Routegraphen (Bibliothek Routegraph2Lib) an ZusiStart
// Ersetzt die direkten Zugriffe des bisherigen Ordners Routegraph2 auf Einstellungen, DataManager und Hauptfenster von ZusiStart.
using System.Windows;
using ZusiCLIProject.Routegraph2;

namespace ZusiStart.Data
{
  /// <summary>Routegraph-Einstellungen = die bisherigen Einstellungen RG_* von ZusiStart (bleiben erhalten).</summary>
  public class ZusiStartRoutegraphEinstellungen : IRoutegraphEinstellungen
  {
    private static Properties.Settings S => Properties.Settings.Default;

    public bool RG_OsmHintergrund { get => S.RG_OsmHintergrund; set => S.RG_OsmHintergrund = value; }
    public double RG_OsmDeckkraft { get => S.RG_OsmDeckkraft; set => S.RG_OsmDeckkraft = value; }
    public bool RG_SignaleImZusiNetz { get => S.RG_SignaleImZusiNetz; set => S.RG_SignaleImZusiNetz = value; }
    public bool RG_ZugFolgen { get => S.RG_ZugFolgen; set => S.RG_ZugFolgen = value; }
    public bool RG_ZugZentriert { get => S.RG_ZugZentriert; set => S.RG_ZugZentriert = value; }
    public bool RG_Betriebsstellennamen { get => S.RG_Betriebsstellennamen; set => S.RG_Betriebsstellennamen = value; }
    public bool RG_BetriebsstellenRot { get => S.RG_BetriebsstellenRot; set => S.RG_BetriebsstellenRot = value; }
    public bool RG_NurBahnhoefe { get => S.RG_NurBahnhoefe; set => S.RG_NurBahnhoefe = value; }
    public double RG_StrichbreiteFahrplan { get => S.RG_StrichbreiteFahrplan; set => S.RG_StrichbreiteFahrplan = value; }
    public double RG_StrichbreiteZusi { get => S.RG_StrichbreiteZusi; set => S.RG_StrichbreiteZusi = value; }
    public string RG_FarbeFahrplan { get => S.RG_FarbeFahrplan; set => S.RG_FarbeFahrplan = value; }
    public string RG_FarbeZusi { get => S.RG_FarbeZusi; set => S.RG_FarbeZusi = value; }
    public bool RG_Cache { get => S.RG_Cache; set => S.RG_Cache = value; }
    public string RG_LetzteAnsicht { get => S.RG_LetzteAnsicht; set => S.RG_LetzteAnsicht = value; }
    public string RG_ZoomTasten { get => S.RG_ZoomTasten; set => S.RG_ZoomTasten = value; }
    public bool RG_NetzVorladen { get => S.RG_NetzVorladen; set => S.RG_NetzVorladen = value; }
    public bool RG_FahrplanRoutegraph { get => S.RG_FahrplanRoutegraph; set => S.RG_FahrplanRoutegraph = value; }
    public string RG_Visualisierung { get => S.RG_Visualisierung; set => S.RG_Visualisierung = value; }
    public bool RG_GleiseOhneGleisfunktion { get => S.RG_GleiseOhneGleisfunktion; set => S.RG_GleiseOhneGleisfunktion = value; }
    public bool RG_Bahnsteige { get => S.RG_Bahnsteige; set => S.RG_Bahnsteige = value; }
    public bool RG_AutoErzeugen { get => S.RG_AutoErzeugen; set => S.RG_AutoErzeugen = value; }
    public string RG_FinderFenster { get => S.RG_FinderFenster; set => S.RG_FinderFenster = value; } // 8.8.7-osm.197
    public bool RG_FinderWeichennummern { get => S.RG_FinderWeichennummern; set => S.RG_FinderWeichennummern = value; } // 8.8.7-osm.238
    public void Save() => S.Save();
  }

  public class ZusiStartRoutegraphHost : StandardRoutegraphHost
  {
    private readonly ZusiStartRoutegraphEinstellungen _einstellungen = new();

    public override IRoutegraphEinstellungen Einstellungen => _einstellungen;
    public override Window? HauptFenster => DataManager.Instance?.main_window;
    public override AvalonDock.DockingManager? DockManager => DataManager.Instance?.main_window?.DockManager;
    public override string Uebersetze(string text) => LocalizationManager.Translate(text);
    public override IReadOnlyCollection<string> BenutzteStreckenmodule =>
      (IReadOnlyCollection<string>?)DataManager.Instance?.used_streckenmodule ?? Array.Empty<string>();

    public override void ZugnummerFiltern(string zugnummer)
    {
      var mw = DataManager.Instance?.main_window;
      if (mw != null)
        mw.tblFilterZugNummer.Text = zugnummer;
    }

    public override void GleisbelegungZeigen(string betriebsstelle) => DataManager.Instance?.show_gleisbelegung(betriebsstelle);
    public override void ZuegeUeberBetriebsstelleZeigen(string betriebsstelle) => DataManager.Instance?.ZeigeZuegeUeberBetriebsstelle(betriebsstelle);
    public override bool BetriebsstellenMenue => true; // 8.8.6-osm.114
  }
}
