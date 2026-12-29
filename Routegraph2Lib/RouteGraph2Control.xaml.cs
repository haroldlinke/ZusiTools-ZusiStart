// RouteGraph2Control.xaml.cs - Version: 8.8.7-osm.225 (2026-12-29) - Fehler und Abbruch beim Laden: Wartefenster schliessen, bisherige Anzeige behalten (Issue 94)
// RouteGraph2Control.xaml.cs - Version: 8.8.7-osm.198 (2026-12-27) - Vollbild: Esc wirkt sofort, Routegraph bleibt danach der gewaehlte Reiter
// RouteGraph2Control.xaml.cs - Version: 8.8.7-osm.197 (2026-12-27) - Meldungstitel, Finder-Fenster beim Vollbild
// RouteGraph2Control.xaml.cs - Version: 8.8.7-osm.195 (2026-12-26) - Fahrstrassen-Finder eingebunden (RouteGraph2Control.Finder.cs)
// RouteGraph2Control.xaml.cs - Version: 8.8.6-osm.114 (2026-12-09) - Vollbild auch ohne Dock-Fenster (Routegraph direkt im Fenster, ZusiMeter)
// RouteGraph2Control.xaml.cs - Version: 8.8.6-osm.113 (2026-12-08) - Reiter springt beim Anklicken nicht mehr heraus, auch wenn er schon gewaehlt ist; Abdocken erst bei echter Mausbewegung
// RouteGraph2Control.xaml.cs - Version: 8.8.6-osm.112 (2026-12-08) - Reiter nach dem Erzeugen des Fahrplan-Routegraphen wieder abdockbar
// RouteGraph2Control.xaml.cs - Version: 8.8.6-osm.111 (2026-12-08) - LetzterFahrplan oeffentlich (Gleisbelegung aus dem Routegraph-Kontextmenue)
// RouteGraph2Control.xaml.cs - Version: 8.8.6-osm.110 (2026-12-08) - Routegraph2Lib: Zugriffe auf ZusiStart ueber RoutegraphHost/RoutegraphDaten
// RouteGraph2Control.xaml.cs
// Version: 8.8.5-osm.94 (2026-12-03) - Klick auf den Reiter RouteGraph: Abdocken bis zum Loslassen der Maustaste gesperrt (Reiter sprang als Fenster heraus)
// Version: 8.8.5-osm.91 (2026-12-02) - Fahrplan-Routegraph beim Klick auf den Reiter erst nach dem Loslassen der Maustaste erstellen (Fehler 'menuSite', Reiter wurde zum Fenster)
// Version: 8.8.4-osm.87 (2026-12-01) - Visualisierung und "Gleise ohne Gleisfunktion zeigen" werden gespeichert und beim Start wiederhergestellt
// Version: 8.8.4-osm.86 (2026-12-01) - Schliessen des Vollbildfensters dockt den Routegraph wieder an (statt ihn zu verstecken)
// Version: 8.8.4-osm.85 (2026-12-01) - Vollbild auf dem Monitor, auf dem der Routegraph gerade angezeigt wird
// Version: 8.8.4-osm.84 (2026-12-01) - Vollbild: Dock-Fenster als maximiertes Fenster abdocken und wieder andocken (Taste, Esc)
// Version: 8.8.4-osm.82 (2026-12-01) - Menues "Linien im ...-Routegraph": angezeigte Karte gekennzeichnet, Fahrplan-Menue ohne Fahrplan-Routegraph ausgeblendet
// Version: 8.8.4-osm.81 (2026-12-01) - Hinweis "Routegraph wird erstellt..." beim Vorladen; Option "Routegraph für einzelnen Fahrplan" (Menuepunkt und automatisches Erzeugen)
// Version: 8.8.4-osm.80 (2026-12-01) - gesamtes Netz beim Start im Hintergrund laden (LadeZusiNetzImHintergrund)
// Version: 8.8.4-osm.79 (2026-12-01) - Zoomregler mit Prozentanzeige, drei Zoomtasten (Rechtsklick: aktuellen Zoomfaktor uebernehmen)
// Version: 8.8.4-osm.78 (2026-11-30) - rote Betriebsstellen: zentral bei Aenderung der Zugliste und nach jedem Szenenwechsel faerben
// Version: 8.8.4-osm.76 (2026-11-30) - letzte Kartenposition und Zoom speichern und nach dem Erstellen der Karte wiederherstellen
// Version: 8.8.4-osm.74 (2026-11-30) - Log: Gleissegmente und Gleisobjekte
// Version: 8.8.4-osm.73 (2026-11-30) - Zwischenspeicher (Cache) pro Streckenmodul: Menuepunkte verwenden/loeschen
// Version: 8.8.4-osm.72 (2026-11-30) - Menuepunkte umbenannt ("Erstelle Routegraph für Fahrplan", "Erstelle Routegraph für gesamtes ZUSI Streckennetz"), Meldungstitel angepasst
// Version: 8.8.4-osm.69 (2026-11-28) - Fahrstrassen: Seitenleiste, Hervorhebung, Zoom auf Fahrstrasse, Detailfenster (routegraph2 0.1.22)
// Version: 8.8.4-osm.68 (2026-11-28) - Gleisfunktion aus: Elemente ohne Gleisfunktion werden nicht gezeichnet
// Version: 8.8.4-osm.67 (2026-11-28) - Bahnsteige (Ansicht), Kontextmenue "Nachbarmodul laden" an Modulgrenzen, Menuepunkt "Aktualisieren" (routegraph2 0.1.22)
// Version: 8.8.4-osm.66 (2026-11-28) - Neu zeichnen ohne Neueinlesen der Module, Ausschnitt und Zoom bleiben erhalten
// Version: 8.8.4-osm.65 (2026-11-28) - Strecken werden mit der ZusiKlassenlib2 gelesen (NetzLader) statt mit ZusiBfpl.dll
// Version: 8.8.4-osm.53 (2026-11-27) - Fahrplanwechsel: Fadenkreuz (Zugmarker) wird auf die Fahrplanposition gesetzt, auch wenn der Routegraph verdeckt ist
// Version: 8.8.4-osm.51 (2026-11-27) - ZentriereAufUtm(): beim Fahrplanwechsel auf den Fahrplan-Mittelpunkt positionieren (auch im ZUSI-Routegraph); verdeckt -> beim Einblenden
// Version: 8.8.4-osm.18 (2026-11-25) - Legende verdeckt die Karte nicht mehr (eigener Streifen)
// Version: 8.8.4-osm.17 (2026-11-25) - Strichbreite und Linienfarbe einstellbar (getrennt fuer Fahrplan- und ZUSI-Routegraph)
// Version: 8.8.4-osm.14 (2026-11-25) - Option "Nur Bahnhöfe anzeigen"; Betriebsstellen-Optionen der Ansicht werden gespeichert
// Version: 8.8.4-osm.13 (2026-11-25) - ZUSI-Netz an StreckeScene melden (eigenes Kontextmenue der Betriebsstellen)
// Version: 8.8.4-osm.11 (2026-11-24) - Zeitmessung beim Aus-/Einhaengen (Reiterwechsel, Layout laden) im Log
// Version: 8.8.4-osm.10 (2026-11-24) - Link "jetzt neu zeichnen" = gleiche Funktion wie der Menuepunkt; Fortschrittsfenster wird vor dem Aufbau gezeichnet
// Version: 8.8.4-osm.9 (2026-11-24) - Option "Routegraph automatisch erzeugen" (RG_AutoErzeugen, Standard aus), Hinweis bei geaenderten Einstellungen
// Version: 8.8.4-osm.8 (2026-11-24) - fertige Szene des ZUSI-Netzes wird wiederverwendet (keine Minuten-Sanduhr beim erneuten Anzeigen)
// Version: 8.8.4-osm.7 (2026-11-24) - Option "Zug immer in der Mitte" (RG_ZugZentriert)
// Version: 8.8.4-osm.6 (2026-11-24) - FolgeZug(): Karte dem Zug nachfuehren (Menue, Einstellung RG_ZugFolgen)
// Version: 8.8.4-osm.5 (2026-11-24) - Signale im ZUSI-Routegraph abschaltbar (Standard aus), Zeitmessung Szenenaufbau im Log
// Version: 8.8.4-osm.4 (2026-11-23) - ZUSI-Streckennetz wird fuer die Sitzung zwischengespeichert, Menue "ZUSI Routegraph neu laden"
// Version: 8.8.4-osm.3 (2026-11-23) - Menuepunkt "Generate ZUSI Routegraph" (alle Strecken aus Routes)
// Version: 8.8.4-osm.1 (2026-11-23) - Menue/Einstellungen fuer OpenStreetMap-Hintergrund
using AvalonDock.Layout;
using log4net;
//using Microsoft.VisualBasic.Logging; // 8.8.6-osm.110
using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using Z8Routegraph2n;
//using ZusiCLIProject.FileLibrary.Zusi3; // 8.8.4-osm.65
using ZusiCLIProject.Routegraph2;
using ZusiCLIProject.Routegraph2.Modell; // 8.8.4-osm.65
//using ZusiStart.Data; // 8.8.6-osm.110
//using ZusiStart.Miscellaneous; // 8.8.6-osm.110
//using ZusiMeter.Data;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window; // 8.8.6-osm.110
//using static ZusiCLIProject.FileLibrary.Zusi3.Strecke; // 8.8.4-osm.65

namespace ZusiCLIProject.Routegraph2
{
  /// <summary>
  /// Interaktionslogik für MainWindow.xaml
  /// </summary>
  public partial class RouteGraph2Control : System.Windows.Controls.UserControl
  {
    private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    private static bool routegraphinit = false;

    /// <summary>Zuletzt erzeugter Routegraph (Ziel fuer "Zug folgen" des Zugmarkers).</summary> // 8.8.6-osm.110
    public static RouteGraph2Control? Aktiv { get; private set; } // 8.8.6-osm.110

    public RouteGraph2Control()
    {
      Aktiv = this; // 8.8.6-osm.110
      isInCtor = true;
      InitializeComponent();
      //DefaultTitel = this.Title;
      //DataManager.Instance.routeGraph2Control = this;

      ActionModulAnfuegen.IsEnabled = !m_streckennetz.IsEmpty;
      ActionOrdnerAnfuegen.IsEnabled = !m_streckennetz.IsEmpty;

      //GleisfunktionMenuItem.IsChecked = true; **Test**
      //KeineMenuItem.IsChecked = true; // 8.8.4-osm.87
      // 8.8.4-osm.87: gespeicherte Visualisierung wiederherstellen ("optimierte Streckenmodule" haengt vom Fahrplan ab -> nicht)
      GleisfunktionMenuItem.IsChecked = RoutegraphHost.Einstellungen.RG_GleiseOhneGleisfunktion; // 8.8.6-osm.110
      var gespeicherteVisualisierung = VisualisierungMenu.Items.OfType<MenuItem>()
        .FirstOrDefault(m => m.IsCheckable && m != GleisfunktionMenuItem && m != StreckenModulMenuItem
                             && m.Name == RoutegraphHost.Einstellungen.RG_Visualisierung); // 8.8.6-osm.110
      (gespeicherteVisualisierung ?? KeineMenuItem).IsChecked = true;

      // 8.8.4-osm.4: "neu laden" nur anbieten, wenn bereits ein ZUSI-Netz zwischengespeichert ist
      ReloadZusiMenuItem.Visibility = (s_zusiNetzCache != null) ? Visibility.Visible : Visibility.Collapsed;

      SignaleImZusiNetzMenuItem.IsChecked = RoutegraphHost.Einstellungen.RG_SignaleImZusiNetz; // 8.8.4-osm.5 // 8.8.6-osm.110
      ZugFolgenMenuItem.IsChecked = RoutegraphHost.Einstellungen.RG_ZugFolgen; // 8.8.4-osm.6 // 8.8.6-osm.110
      AutoErzeugenMenuItem.IsChecked = RoutegraphHost.Einstellungen.RG_AutoErzeugen; // 8.8.4-osm.9 // 8.8.6-osm.110
      // 8.8.4-osm.14: gespeicherte Ansicht-Optionen wiederherstellen (Handler laufen, kehren aber wegen isInCtor vor dem Neuzeichnen zurueck)
      BetriebsstellennamenMenuItem.IsChecked = RoutegraphHost.Einstellungen.RG_Betriebsstellennamen; // 8.8.6-osm.110
      BetriebsstellennamenRotMenuItem.IsChecked = RoutegraphHost.Einstellungen.RG_BetriebsstellenRot; // 8.8.6-osm.110
      NurBahnhoefeMenuItem.IsChecked = RoutegraphHost.Einstellungen.RG_NurBahnhoefe; // 8.8.6-osm.110
      BahnsteigeMenuItem.IsChecked = RoutegraphHost.Einstellungen.RG_Bahnsteige; // 8.8.4-osm.67 // 8.8.6-osm.110
      CacheMenuItem.IsChecked = RoutegraphHost.Einstellungen.RG_Cache;           // 8.8.4-osm.73 // 8.8.6-osm.110
      VorladenMenuItem.IsChecked = RoutegraphHost.Einstellungen.RG_NetzVorladen;  // 8.8.4-osm.80 // 8.8.6-osm.110
      FahrplanRoutegraphMenuItem.IsChecked = RoutegraphHost.Einstellungen.RG_FahrplanRoutegraph; // 8.8.4-osm.81 // 8.8.6-osm.110
      ErstelleFahrplanMenuItem.Visibility = FahrplanRoutegraphMenuItem.IsChecked ? Visibility.Visible : Visibility.Collapsed; // 8.8.4-osm.81
      AktualisiereLinienMenueTitel(); // 8.8.4-osm.82
      m_streckeView.ScrollChanged += (s, e) => PlaneAnsichtMerken();                       // 8.8.4-osm.76
      m_streckeView.ScrollChanged += (s, e) => ZeigeZoom();                                // 8.8.4-osm.79
      //PreviewKeyDown += (s, e) =>                                                        // 8.8.4-osm.84: Esc beendet das Vollbild // 8.8.7-osm.198
      //{ if (e.Key == Key.Escape && IstVollbild()) { VollbildBeenden(); e.Handled = true; } }; // 8.8.7-osm.198
      PreviewKeyDown += Vollbild_KeyDown;                                                  // 8.8.7-osm.198
      Focusable = true;                                                                    // 8.8.7-osm.198: sonst bleibt Focus() im Vollbild ohne Wirkung
      IsTabStop = false;                                                                   // 8.8.7-osm.198
      FocusVisualStyle = null;                                                             // 8.8.7-osm.198
      m_streckeView.PreviewMouseDown += (s, e) =>                                          // 8.8.7-osm.198: Klick in den Plan holt den Tastaturfokus zurueck
      {
        if (m_imVollbild && !IsKeyboardFocusWithin)
          Focus();
      };
      m_streckeView.SizeChanged += (s, e) => ZeigeZoom();                                  // 8.8.4-osm.79
      ZeigeZoomTasten();                                                                   // 8.8.4-osm.79
      ZeigeZoom();                                                                         // 8.8.4-osm.79
      RoutegraphDaten.Instance.Betriebsstellen.CollectionChanged += (s, e) => PlaneBetriebsstellenFaerben(); // 8.8.4-osm.78 // 8.8.6-osm.110
      Dispatcher.ShutdownStarted += (s, e) => SpeichereAnsicht();                          // 8.8.4-osm.76
      RoutegraphCache.Aktiv = CacheMenuItem.IsChecked;                                     // 8.8.4-osm.73
      m_streckeView.RechtsKlick += StreckeView_RechtsKlick;                               // 8.8.4-osm.67
      InitFinder();                                                                        // 8.8.7-osm.195
      BaueLinienMenue(LinienFahrplanMenu, false); // 8.8.4-osm.17
      BaueLinienMenue(LinienZusiMenu, true);      // 8.8.4-osm.17
      m_zeigeBetriebsstellen = BetriebsstellennamenMenuItem.IsChecked;
      RoutegraphDaten.betriebstelle_in_rot = BetriebsstellennamenRotMenuItem.IsChecked; // 8.8.6-osm.110
      ZugZentriertMenuItem.IsChecked = RoutegraphHost.Einstellungen.RG_ZugZentriert; // 8.8.4-osm.7 // 8.8.6-osm.110
      ZugZentriertMenuItem.IsEnabled = ZugFolgenMenuItem.IsChecked; // 8.8.4-osm.7

      // 8.8.4-osm.1: OSM-Hintergrund aus den Einstellungen uebernehmen
      SetzeOsmDeckkraftHaken(RoutegraphHost.Einstellungen.RG_OsmDeckkraft); // 8.8.6-osm.110
      OsmHintergrundMenuItem.IsChecked = RoutegraphHost.Einstellungen.RG_OsmHintergrund; // 8.8.6-osm.110
      WendeOsmEinstellungAn();
      isInCtor = false;

      var grpTransf = new TransformGroup();
      grpTransf.Children.Add(new ScaleTransform(1, -1));
      grpTransf.Children.Add(new TranslateTransform(0, m_legendeView.Height));
      m_legendeView.RenderTransform = grpTransf;

      for (int i = 0; true; ++i)
      {
        object? val = Microsoft.Win32.Registry.GetValue("HKEY_CURRENT_USER\\SOFTWARE\\Zusi3\\Fahrsim\\Fahrplan", i.ToString(), null);
        if (val == null)
          break;
        string pfad = (string)val;
        if (string.IsNullOrEmpty(pfad))
          break;
        if (i == 0)
        {
          var sep = new Separator();
          MenuDatei.Items.Insert(MenuDatei.Items.IndexOf(ActionOrdnerAnfuegen) + 1, sep);
        }
        var men1 = new MenuItem();
        men1.Header = (i + 1).ToString() + " " + System.IO.Path.GetFileName(pfad);
        if (System.IO.File.Exists(ZusiDaten.FindeDatei(ZusiDaten.Verzeichnisse(), pfad))) // 8.8.4-osm.65
        {
          men1.Click += delegate (object sender, RoutedEventArgs e)
          {
            IEnumerable<string> dateinamen = new[] { ZusiDaten.FindeDatei(ZusiDaten.Verzeichnisse(), pfad) }; // 8.8.4-osm.65
            //LoadingWindow.OeffneDateien(ZusiDaten.Verzeichnisse(), dateinamen, EigenesStreckennetz(), false, false, delegate (LoadingWindow? loadingWindow) // 8.8.4-osm.4 // 8.8.4-osm.65 // 8.8.7-osm.225
            LadeStrecken(dateinamen, false, false, delegate () // 8.8.7-osm.225
            {
              SetzeTitel(dateinamen);
              AktualisiereDarstellung();
              //SetzeAnsichtZurueck(); // 8.8.4-osm.76
              SetzeAnsichtNachErstellen(); // 8.8.4-osm.76
            });
          };
        }
        else
          men1.IsEnabled = false;
        MenuDatei.Items.Insert(MenuDatei.Items.IndexOf(ActionOrdnerAnfuegen) + 2 + i, men1);
      }

      Loaded += RouteGraph2Control_Loaded;
      Loaded += (s, e) => MeldeReiterKlickAn(); // 8.8.5-osm.94
      Dispatcher.BeginInvoke(new Action(MeldeReiterKlickAn), System.Windows.Threading.DispatcherPriority.ApplicationIdle); // 8.8.5-osm.94 Reiter ist beim Start evtl. noch nicht eingeblendet
      Loaded += (s, e) => ProtokolliereEinhaengen("eingehaengt");   // 8.8.4-osm.11
      Unloaded += (s, e) => ProtokolliereEinhaengen("ausgehaengt"); // 8.8.4-osm.11
      IsVisibleChanged += (s, e) => // 8.8.4-osm.51 gemerkte Fahrplanposition beim Einblenden anwenden
      {
        if ((bool)e.NewValue)
        {
          // 8.8.4-osm.76: zuerst eine ausstehende letzte Ansicht, danach (falls vorhanden) die Fahrplanposition
          Dispatcher.BeginInvoke(new Action(() => { if (m_ansichtWiederherstellenAusstehend) StelleLetzteAnsichtHer(); }), System.Windows.Threading.DispatcherPriority.Loaded);
          Dispatcher.BeginInvoke(new Action(WendeWartendePositionAn), System.Windows.Threading.DispatcherPriority.Loaded);
        }
      };

      //if (DataManager.Instance.routeGraphOpenFile != "")
      //{
      //  ModulOeffnen([DataManager.Instance.routeGraphOpenFile]);
      //}
    }

    // 8.8.4-osm.11: misst, wie lange WPF nach dem Aus-/Einhaengen (Reiterwechsel, Layout laden) braucht, bis wieder Ruhe ist
    private void ProtokolliereEinhaengen(string was)
    {
      if (m_streckeScene == null)
        return;
      var sw = Stopwatch.StartNew();
      int anzahl = m_streckeScene.Children.Count;
      Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.ContextIdle, new Action(() =>
      {
        Log.Info($"Routegraph {was}: {anzahl} Elemente, bis Ruhe {sw.ElapsedMilliseconds} ms");
      }));
    }

    private void RouteGraph2Control_Loaded(object sender, RoutedEventArgs e)
    {
      try
      {
        if (!routegraphinit)
        {
          var layout = RoutegraphHost.Current.DockManager?.Layout; // 8.8.6-osm.110

          var routeGraphAnchorable =
              layout?.Descendents() // 8.8.6-osm.110
                    .OfType<LayoutAnchorable>()
                    .FirstOrDefault(a => ReferenceEquals(a.Content, this)); // 8.8.6-osm.110

          if (routeGraphAnchorable != null)
          {
            routeGraphAnchorable.CanFloat = true;
            routeGraphAnchorable.CanMove = true;
            routeGraphAnchorable.CanAutoHide = true;
            routeGraphAnchorable.CanClose = true;
            routeGraphAnchorable.CanDockAsTabbedDocument = true;
          }
        }

        // 8.8.4-osm.9: beim Oeffnen des Reiters nur noch automatisch erzeugen, wenn die Option eingeschaltet ist
        if (!RoutegraphHost.Einstellungen.RG_AutoErzeugen && !m_erzeugeAufAnforderung) // 8.8.6-osm.110
          return;
        // 8.8.4-osm.81: ohne Fahrplan-Routegraph nichts automatisch erzeugen
        if (!RoutegraphHost.Einstellungen.RG_FahrplanRoutegraph && !m_erzeugeAufAnforderung) // 8.8.6-osm.110
          return;

        // 8.8.5-osm.91: Beim Klick auf den Reiter ist die Maustaste hier noch gedrueckt. Das Fortschrittsfenster schiebt sich
        // unter die Maus, AvalonDock haelt das fuer ein Ziehen des Reiters und macht ein schwebendes Fenster daraus
        // (beim Umhaengen des Menues: "Value cannot be null (Parameter 'menuSite')"). Deshalb erst nach dem Loslassen erstellen.
        if (RoutegraphDaten.Instance.routeGraphOpenFile != "" && !m_erzeugeAufAnforderung                             // 8.8.5-osm.91 // 8.8.6-osm.110
            && System.Windows.Forms.Control.MouseButtons != System.Windows.Forms.MouseButtons.None)              // 8.8.5-osm.91
        {                                                                                                           // 8.8.5-osm.91
          ErzeugeNachMausLoslassen();                                                                               // 8.8.5-osm.91
          return;                                                                                                   // 8.8.5-osm.91
        }                                                                                                           // 8.8.5-osm.91

        if (RoutegraphDaten.Instance.routeGraphOpenFile != "") // 8.8.6-osm.110
        {
          routegraphinit = true;
          m_letzterFahrplan = RoutegraphDaten.Instance.routeGraphOpenFile; // 8.8.4-osm.9 // 8.8.6-osm.110
          ModulOeffnen([RoutegraphDaten.Instance.routeGraphOpenFile]); // 8.8.6-osm.110
          
          var layout = RoutegraphHost.Current.DockManager?.Layout; // 8.8.6-osm.110

          var routeGraphAnchorable =
              layout?.Descendents() // 8.8.6-osm.110
                    .OfType<LayoutAnchorable>()
                    .FirstOrDefault(a => ReferenceEquals(a.Content, this)); // 8.8.6-osm.110

          if (routeGraphAnchorable != null)
          {
            routeGraphAnchorable.CanFloat = false;
            routeGraphAnchorable.CanMove = false;
            routeGraphAnchorable.CanAutoHide = false;
            routeGraphAnchorable.CanClose = false;
            routeGraphAnchorable.CanDockAsTabbedDocument = false;
            GibDockRechteFreiNachErzeugen(routeGraphAnchorable); // 8.8.6-osm.112: Sperre war bisher dauerhaft - Abdocken ging danach gar nicht mehr
          }

          RoutegraphDaten.Instance.routeGraphOpenFile = ""; // 8.8.6-osm.110
        }

      }
      catch (Exception ex)
      {
        LogHelper.LogException(ex, "Something went wrong loading routegraph");
      }
    }

    // 8.8.5-osm.91: wartet, bis keine Maustaste mehr gedrueckt ist (hoechstens 30 s), und erstellt dann den Fahrplan-Routegraph
    private bool m_wartetAufMaus = false;
    private async void ErzeugeNachMausLoslassen()
    {
      if (m_wartetAufMaus)
        return;
      m_wartetAufMaus = true;
      try
      {
        var sw = Stopwatch.StartNew();
        while (System.Windows.Forms.Control.MouseButtons != System.Windows.Forms.MouseButtons.None && sw.ElapsedMilliseconds < 30000)
          await Task.Delay(50);
        await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.ContextIdle);
        Log.Info($"Routegraph: Erstellen nach Loslassen der Maustaste ({sw.ElapsedMilliseconds} ms gewartet)");
        if (IsLoaded && RoutegraphDaten.Instance.routeGraphOpenFile != "") // 8.8.6-osm.110
          RouteGraph2Control_Loaded(this, new RoutedEventArgs());
      }
      catch (Exception ex)
      {
        LogHelper.LogException(ex, "Routegraph nach Loslassen der Maustaste erstellen fehlgeschlagen");
      }
      finally
      {
        m_wartetAufMaus = false;
      }
    }

    // ------------------------------------------------------------ 8.8.5-osm.94: Reiter springt beim Anklicken heraus
    // Beim Anklicken des (noch nicht gewaehlten) Reiters wird der Routegraph eingehaengt; das dauert einige 100 ms.
    // Verlaesst die Maus in dieser Zeit (oder durch die geaenderte Anordnung) die Reiterleiste, waehrend WPF die Taste
    // noch als gedrueckt kennt, startet AvalonDock (AnchorablePaneTabPanel.OnMouseLeave) ein Ziehen und macht aus dem
    // Reiter ein schwebendes Fenster. Darum ist Abdocken (CanFloat) ab dem Klick bis zum Loslassen der Taste gesperrt.
    // Einen bereits gewaehlten Reiter kann man weiterhin herausziehen.
    private static bool s_reiterKlickAngemeldet = false; // 8.8.5-osm.94
    private void MeldeReiterKlickAn() // 8.8.5-osm.94
    { // 8.8.5-osm.94
      if (s_reiterKlickAngemeldet) // 8.8.5-osm.94
        return; // 8.8.5-osm.94
      var dock = RoutegraphHost.Current.DockManager; // 8.8.5-osm.94 // 8.8.6-osm.110
      if (dock == null) // 8.8.5-osm.94
        return; // 8.8.5-osm.94
      dock.PreviewMouseLeftButtonDown += DockManager_PreviewMouseLeftButtonDown; // 8.8.5-osm.94
      dock.PreviewMouseMove += DockManager_PreviewMouseMove; // 8.8.6-osm.113
      s_reiterKlickAngemeldet = true; // 8.8.5-osm.94
    } // 8.8.5-osm.94

    // 8.8.6-osm.113: Auch ein schon gewaehlter Reiter sprang beim blossen Anklicken heraus (nach dem Erzeugen eines
    // Fahrplan-Routegraphen beliebig oft). Darum ist Abdocken jetzt bei jedem Klick auf den Reiter gesperrt und wird erst
    // freigegeben, wenn der Mauszeiger wirklich bewegt wird (Bildschirmposition, mindestens die Windows-Ziehdistanz)
    // oder die Taste losgelassen wird. Verschiebt sich nur die Anordnung unter dem ruhenden Zeiger, bleibt die Sperre.
    private static LayoutAnchorable? s_gesperrterReiter = null;            // 8.8.6-osm.113
    private static System.Drawing.Point s_klickPosition;                   // 8.8.6-osm.113

    private void DockManager_PreviewMouseMove(object sender, System.Windows.Input.MouseEventArgs e) // 8.8.6-osm.113
    { // 8.8.6-osm.113
      var reiter = s_gesperrterReiter; // 8.8.6-osm.113
      if (reiter == null || e.LeftButton != MouseButtonState.Pressed) // 8.8.6-osm.113
        return; // 8.8.6-osm.113
      var pos = System.Windows.Forms.Cursor.Position; // 8.8.6-osm.113
      if (Math.Abs(pos.X - s_klickPosition.X) < SystemParameters.MinimumHorizontalDragDistance // 8.8.6-osm.113
          && Math.Abs(pos.Y - s_klickPosition.Y) < SystemParameters.MinimumVerticalDragDistance) // 8.8.6-osm.113
        return; // 8.8.6-osm.113
      s_gesperrterReiter = null; // 8.8.6-osm.113
      reiter.CanFloat = true; // 8.8.6-osm.113
      Log.Debug("Routegraph: Reiter wird gezogen - Abdocken freigegeben"); // 8.8.6-osm.113
    } // 8.8.6-osm.113

    private void DockManager_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e) // 8.8.5-osm.94
    { // 8.8.5-osm.94
      try // 8.8.5-osm.94
      { // 8.8.5-osm.94
        LayoutAnchorable? anchorable = null; // 8.8.5-osm.94
        DependencyObject? d = e.OriginalSource as DependencyObject; // 8.8.5-osm.94
        for (int i = 0; d != null && i < 30 && anchorable == null; i++) // 8.8.5-osm.94
        { // 8.8.5-osm.94
          if (d is AvalonDock.Controls.LayoutAnchorableTabItem tabItem) // 8.8.5-osm.94
            anchorable = tabItem.Model as LayoutAnchorable; // 8.8.5-osm.94
          else if (d is TabItem ti && ti.Content is LayoutAnchorable la) // 8.8.5-osm.94
            anchorable = la; // 8.8.5-osm.94
          d = (d is Visual || d is System.Windows.Media.Media3D.Visual3D) ? VisualTreeHelper.GetParent(d) : LogicalTreeHelper.GetParent(d); // 8.8.5-osm.94
        } // 8.8.5-osm.94
        //if (anchorable == null || !ReferenceEquals(anchorable.Content, this) || anchorable.IsSelected || !anchorable.CanFloat || m_imVollbild) // 8.8.5-osm.94 // 8.8.6-osm.113
        if (anchorable == null || !ReferenceEquals(anchorable.Content, this) || !anchorable.CanFloat || m_imVollbild) // 8.8.6-osm.113: auch gewaehlter Reiter
          return; // 8.8.5-osm.94
        s_klickPosition = System.Windows.Forms.Cursor.Position; // 8.8.6-osm.113
        s_gesperrterReiter = anchorable; // 8.8.6-osm.113
        anchorable.CanFloat = false; // 8.8.5-osm.94
        Log.Debug("Routegraph: Reiter angeklickt - Abdocken bis zum Loslassen der Maustaste gesperrt"); // 8.8.5-osm.94
        GibAbdockenFreiNachMausLoslassen(anchorable); // 8.8.5-osm.94
      } // 8.8.5-osm.94
      catch (Exception ex) // 8.8.5-osm.94
      { // 8.8.5-osm.94
        LogHelper.LogException(ex, "Routegraph: Reiterklick"); // 8.8.5-osm.94
      } // 8.8.5-osm.94
    } // 8.8.5-osm.94

    // 8.8.6-osm.112: Waehrend der Fahrplan-Routegraph erzeugt wird, ist der Reiter gesperrt (Abdocken, Verschieben, Schliessen).
    // Sobald die Anwendung wieder ruhig ist und keine Maustaste gedrueckt ist, wird alles wieder freigegeben.
    private async void GibDockRechteFreiNachErzeugen(LayoutAnchorable anchorable) // 8.8.6-osm.112
    { // 8.8.6-osm.112
      var sw = Stopwatch.StartNew(); // 8.8.6-osm.112
      try // 8.8.6-osm.112
      { // 8.8.6-osm.112
        await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.ContextIdle); // 8.8.6-osm.112
        while (System.Windows.Forms.Control.MouseButtons != System.Windows.Forms.MouseButtons.None && sw.ElapsedMilliseconds < 30000) // 8.8.6-osm.112
          await Task.Delay(50); // 8.8.6-osm.112
      } // 8.8.6-osm.112
      catch (Exception ex) // 8.8.6-osm.112
      { // 8.8.6-osm.112
        LogHelper.LogException(ex, "Routegraph: Reiter nach dem Erzeugen freigeben"); // 8.8.6-osm.112
      } // 8.8.6-osm.112
      finally // 8.8.6-osm.112
      { // 8.8.6-osm.112
        anchorable.CanFloat = true; // 8.8.6-osm.112
        anchorable.CanMove = true; // 8.8.6-osm.112
        anchorable.CanAutoHide = true; // 8.8.6-osm.112
        anchorable.CanClose = true; // 8.8.6-osm.112
        anchorable.CanDockAsTabbedDocument = true; // 8.8.6-osm.112
        Log.Debug($"Routegraph: Reiter nach dem Erzeugen wieder freigegeben ({sw.ElapsedMilliseconds} ms)"); // 8.8.6-osm.112
      } // 8.8.6-osm.112
    } // 8.8.6-osm.112

    private async void GibAbdockenFreiNachMausLoslassen(LayoutAnchorable anchorable) // 8.8.5-osm.94
    { // 8.8.5-osm.94
      var sw = Stopwatch.StartNew(); // 8.8.5-osm.94
      try // 8.8.5-osm.94
      { // 8.8.5-osm.94
        // zuerst die Maus-Ereignisse des Klicks verarbeiten lassen, dann warten, bis keine Taste mehr gedrueckt ist
        await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.Input); // 8.8.5-osm.94
        while (System.Windows.Forms.Control.MouseButtons != System.Windows.Forms.MouseButtons.None && sw.ElapsedMilliseconds < 30000) // 8.8.5-osm.94
          await Task.Delay(50); // 8.8.5-osm.94
        await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.ContextIdle); // 8.8.5-osm.94
      } // 8.8.5-osm.94
      catch (Exception ex) // 8.8.5-osm.94
      { // 8.8.5-osm.94
        LogHelper.LogException(ex, "Routegraph: Abdocken freigeben"); // 8.8.5-osm.94
      } // 8.8.5-osm.94
      finally // 8.8.5-osm.94
      { // 8.8.5-osm.94
        if (ReferenceEquals(s_gesperrterReiter, anchorable)) // 8.8.6-osm.113
          s_gesperrterReiter = null; // 8.8.6-osm.113
        anchorable.CanFloat = true; // 8.8.5-osm.94
        Log.Debug($"Routegraph: Abdocken wieder freigegeben ({sw.ElapsedMilliseconds} ms nach dem Klick)"); // 8.8.5-osm.94
      } // 8.8.5-osm.94
    } // 8.8.5-osm.94

    // 8.8.4-osm.9: zuletzt erzeugter Fahrplan (routeGraphOpenFile wird nach dem Erzeugen geleert)
    private static string m_letzterFahrplan = "";
    /// <summary>Fahrplan (.fpn), fuer den der Routegraph zuletzt erzeugt wurde; leer, wenn keiner.</summary> // 8.8.6-osm.111
    public static string LetzterFahrplan => m_letzterFahrplan; // 8.8.6-osm.111
    private bool m_erzeugeAufAnforderung = false;

    private void OnGenerateRouteGraph(object sender, RoutedEventArgs e)
    {
      // 8.8.4-osm.9: ohne neu gewaehlten Fahrplan den zuletzt erzeugten nochmal verwenden
      if (string.IsNullOrEmpty(RoutegraphDaten.Instance.routeGraphOpenFile)) // 8.8.6-osm.110
        RoutegraphDaten.Instance.routeGraphOpenFile = m_letzterFahrplan; // 8.8.6-osm.110
      if (string.IsNullOrEmpty(RoutegraphDaten.Instance.routeGraphOpenFile)) // 8.8.6-osm.110
      {
        System.Windows.Forms.MessageBox.Show("Bitte zuerst in der Zugliste einen Fahrplan auswählen.", "Generate RouteGraph");
        return;
      }
      m_erzeugeAufAnforderung = true; // 8.8.4-osm.9
      try
      {
        RouteGraph2Control_Loaded(sender, e);
      }
      finally
      {
        m_erzeugeAufAnforderung = false;
      }
    }

    // 8.8.4-osm.9: true = Einstellung sofort anwenden (neu zeichnen); false = nur merken und Hinweis anzeigen
    private bool AutomatischNeuZeichnen()
    {
      if (RoutegraphHost.Einstellungen.RG_AutoErzeugen) // 8.8.6-osm.110
        return true;
      if (m_streckeScene != null && m_hinweisVeraltet != null)
        m_hinweisVeraltet.Visibility = Visibility.Visible;
      return false;
    }

    // 8.8.4-osm.10: Klick auf den Hinweis macht genau dasselbe wie der zugehoerige Menuepunkt
    // (ZUSI-Netz: "ZUSI Routegraph neu laden", Fahrplan: "Generate RouteGraph") - inkl. Fortschrittsfenster.
    // war 8.8.4-osm.9: AktualisiereDarstellung() direkt, ohne Fortschrittsfenster
    // 8.8.4-osm.66: geaenderte Darstellungs-Einstellungen brauchen keine neu gelesenen Module - nur neu zeichnen,
    // Ausschnitt und Zoom bleiben erhalten. Neu gelesen wird nur noch, wenn noch nichts geladen ist.
    private void HinweisVeraltet_Click(object sender, RoutedEventArgs e)
    {
      if (m_streckeScene != null && !m_streckennetz.IsEmpty) // 8.8.4-osm.66
      {
        NeuZeichnenAnsichtBehalten();
        return;
      }
      if (s_zusiNetzCache != null && ReferenceEquals(m_streckennetz, s_zusiNetzCache))
        ErzeugeZusiRouteGraph(true);
      else
        OnGenerateRouteGraph(sender, e);
    }

    // 8.8.4-osm.66: Szene mit dem bereits geladenen Streckennetz neu aufbauen; die Bildmitte (Szenenkoordinaten) und der
    // Zoom (LayoutTransform des Scalers, bleibt beim Szenenwechsel erhalten) werden wiederhergestellt.
    private bool m_zeichneNeu = false;
    private async void NeuZeichnenAnsichtBehalten()
    {
      if (m_zeichneNeu)
        return;
      m_zeichneNeu = true;
      BusyOverlayWindow? overlay = null;
      try
      {
        System.Windows.Point? mitte = m_streckeView.SichtbareMitte();
        bool gross = m_streckennetz.Count > 50;
        if (gross) // beim grossen Netz dauert der Aufbau spuerbar
        {
          overlay = new BusyOverlayWindow { Owner = RoutegraphHost.Current.HauptFenster }; // 8.8.6-osm.110
          overlay.Message = RoutegraphHost.Current.Uebersetze("Routegraph wird neu gezeichnet"); // 8.8.6-osm.110
          overlay.Show();
          await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.Background);
        }
        AktualisiereDarstellung();
        if (mitte != null)
        {
          await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.Loaded);
          m_streckeView.UpdateLayout();
          m_streckeView.ZentriereSofort(mitte.Value);
        }
      }
      catch (Exception ex)
      {
        LogHelper.LogException(ex, "Routegraph neu zeichnen fehlgeschlagen");
      }
      finally
      {
        overlay?.Close();
        m_zeichneNeu = false;
      }
    }

    // 8.8.4-osm.9
    private void AutoErzeugenMenuItem_Changed(object sender, RoutedEventArgs e)
    {
      if (isInCtor)
        return;
      RoutegraphHost.Einstellungen.RG_AutoErzeugen = AutoErzeugenMenuItem.IsChecked; // 8.8.6-osm.110
      RoutegraphHost.Einstellungen.Save(); // 8.8.6-osm.110
    }

    // 8.8.4-osm.4: Zwischenspeicher fuer das komplette ZUSI-Streckennetz (gilt fuer die laufende Sitzung)
    private static Streckennetz? s_zusiNetzCache = null;
    private static string? s_zusiNetzCacheOrdner = null;
    private static DateTime s_zusiNetzCacheZeit;
    // 8.8.4-osm.8: fertig aufgebaute Szene des ZUSI-Netzes + Schluessel der Darstellungsoptionen
    private static StreckeScene? s_zusiSzene = null;
    private static string? s_zusiSzeneSchluessel = null;
    private static Streckennetz? s_zusiSzeneNetz = null;

    /** 8.8.4-osm.4: Liefert ein Streckennetz, das geleert/neu befuellt werden darf, ohne den ZUSI-Zwischenspeicher zu zerstoeren. */
    private Streckennetz EigenesStreckennetz()
    {
      if (s_zusiNetzCache != null && ReferenceEquals(m_streckennetz, s_zusiNetzCache))
        m_streckennetz = new Streckennetz();
      return m_streckennetz;
    }

    /** 8.8.4-osm.4: Wie EigenesStreckennetz(), behaelt aber die angezeigten Strecken (fuer "anfuegen"). */
    private Streckennetz EigenesStreckennetzFuerAnfuegen()
    {
      if (s_zusiNetzCache != null && ReferenceEquals(m_streckennetz, s_zusiNetzCache))
      {
        var kopie = new Streckennetz();
        kopie.AddFrom(s_zusiNetzCache);
        m_streckennetz = kopie;
      }
      return m_streckennetz;
    }

    private void OnGenerateZusiRouteGraph(object sender, RoutedEventArgs e)
    {
      ErzeugeZusiRouteGraph(false);  // 8.8.4-osm.4
    }

    private void OnReloadZusiRouteGraph(object sender, RoutedEventArgs e)
    {
      ErzeugeZusiRouteGraph(true);  // 8.8.4-osm.4
    }

    // 8.8.4-osm.3: alle Strecken des Zusi-Streckenverzeichnisses zeichnen
    // 8.8.4-osm.4: mit Zwischenspeicher; neuLaden = true erzwingt erneutes Einlesen
    private void ErzeugeZusiRouteGraph(bool neuLaden)  // 8.8.4-osm.4
    {
      try
      {
        // 8.8.4-osm.80: laeuft das Laden im Hintergrund noch, wird das Netz angezeigt, sobald es fertig ist
        if (!neuLaden && s_vorladenLaeuft)
        {
          m_nachVorladenAnzeigen = true;
          Mouse.OverrideCursor = System.Windows.Input.Cursors.AppStarting;
          ZeigeHinweisErstellen(true); // 8.8.4-osm.81
          Log.Info("Erstelle Routegraph für gesamtes ZUSI Streckennetz: wird gerade im Hintergrund geladen - Anzeige folgt");
          return;
        }

        // 8.8.4-osm.4: bereits geladenes Netz sofort anzeigen
        if (!neuLaden && s_zusiNetzCache != null && !s_zusiNetzCache.IsEmpty)
        {
          var cursor = Mouse.OverrideCursor;
          Mouse.OverrideCursor = System.Windows.Input.Cursors.Wait;
          try
          {
            m_streckennetz = s_zusiNetzCache;
            SetzeTitel(new[] { s_zusiNetzCacheOrdner ?? "" });
            AktualisiereDarstellung();
            //SetzeAnsichtZurueck(); // 8.8.4-osm.76
            SetzeAnsichtNachErstellen(); // 8.8.4-osm.76
          }
          finally
          {
            Mouse.OverrideCursor = cursor;
          }
          ActionModulAnfuegen.IsEnabled = !m_streckennetz.IsEmpty;
          ActionOrdnerAnfuegen.IsEnabled = !m_streckennetz.IsEmpty;
          // Log.Info($"Generate ZUSI Routegraph: Zwischenspeicher vom {s_zusiNetzCacheZeit:HH:mm:ss} verwendet ({s_zusiNetzCache.Count} Strecken)");  // 8.8.4-osm.72
          Log.Info($"Erstelle Routegraph für gesamtes ZUSI Streckennetz: Zwischenspeicher vom {s_zusiNetzCacheZeit:HH:mm:ss} verwendet ({s_zusiNetzCache.Count} Strecken)");  // 8.8.4-osm.72
          return;
        }

        var zusiDataDirs = ZusiDaten.Verzeichnisse(); // 8.8.4-osm.65
        // Verzeichnis "Routes" in den offiziellen bzw. eigenen Daten suchen.
        // Es genuegt eines davon zu uebergeben: LoadingWindow sucht denselben relativen Pfad in allen Datenverzeichnissen.
        string? routesDir = zusiDataDirs
          .Select(d => System.IO.Path.Combine(d, "Routes"))
          .FirstOrDefault(System.IO.Directory.Exists);

        if (routesDir == null)
        {
          System.Windows.Forms.MessageBox.Show(
            "Im Zusi-Datenverzeichnis wurde kein Ordner \"Routes\" gefunden.\r\nBitte den Streckenordner im folgenden Dialog auswählen.",
            // "Generate ZUSI Routegraph");  // 8.8.4-osm.72
            //"Erstelle Routegraph für gesamtes ZUSI Streckennetz");  // 8.8.4-osm.72 // 8.8.7-osm.197
            "Routegraph für alle Strecken");  // 8.8.7-osm.197
          OrdnerOeffnen_Click(this, new RoutedEventArgs());  // 8.8.4-osm.4
          return;
        }

        var antwort = System.Windows.Forms.MessageBox.Show(
          "Es werden alle Strecken aus\r\n" + routesDir + "\r\n(offizielle und eigene Daten) geladen und gezeichnet.\r\n\r\n" +
          "Das kann mehrere Minuten dauern und lässt sich im Ladefenster abbrechen.\r\n\r\nFortfahren?",
          // "Generate ZUSI Routegraph",  // 8.8.4-osm.72
          //"Erstelle Routegraph für gesamtes ZUSI Streckennetz",  // 8.8.4-osm.72 // 8.8.7-osm.197
          "Routegraph für alle Strecken",  // 8.8.7-osm.197
          System.Windows.Forms.MessageBoxButtons.YesNo,
          System.Windows.Forms.MessageBoxIcon.Question);
        if (antwort != System.Windows.Forms.DialogResult.Yes)
          return;

        var ordnernamen = new[] { routesDir };
        // Log.Info("Generate ZUSI Routegraph: " + routesDir);  // 8.8.4-osm.72
        Log.Info("Erstelle Routegraph für gesamtes ZUSI Streckennetz: " + routesDir);  // 8.8.4-osm.72
        // 8.8.4-osm.4: in ein eigenes Netz laden; erst bei Erfolg anzeigen und zwischenspeichern
        var zusiNetz = new Streckennetz();
        LoadingWindow.OeffneDateien(zusiDataDirs, ordnernamen, zusiNetz, false, true, delegate (LoadingWindow? loadingWindow)
        {
          if (zusiNetz.IsEmpty)
            return;  // abgebrochen oder nichts gefunden: bisherige Anzeige behalten
          s_zusiNetzCache = zusiNetz;
          s_zusiNetzCacheOrdner = routesDir;
          s_zusiNetzCacheZeit = DateTime.Now;
          ReloadZusiMenuItem.Visibility = Visibility.Visible;
          m_streckennetz = zusiNetz;
          SetzeTitel(ordnernamen);
          AktualisiereDarstellung();
          //SetzeAnsichtZurueck(); // 8.8.4-osm.76
          SetzeAnsichtNachErstellen(); // 8.8.4-osm.76
        });
        ActionModulAnfuegen.IsEnabled = !m_streckennetz.IsEmpty;
        ActionOrdnerAnfuegen.IsEnabled = !m_streckennetz.IsEmpty;
      }
      catch (Exception ex)
      {
        // LogHelper.LogException(ex, "Generate ZUSI Routegraph fehlgeschlagen");  // 8.8.4-osm.72
        LogHelper.LogException(ex, "Erstelle Routegraph für gesamtes ZUSI Streckennetz fehlgeschlagen");  // 8.8.4-osm.72
        System.Windows.Forms.MessageBox.Show("Fehler beim Erstellen des ZUSI-Routegraph: " + ex.Message, "Fehler");
      }
    }

    private bool isInCtor = false;

    private Streckennetz m_streckennetz = new();
    private StreckeScene? m_streckeScene = null;
    //private QGraphicsScene m_legendeScene;
    private bool m_zeigeBetriebsstellen = false;
    private bool m_zeigeBetriebsstelleninRot = false;

    ////---------------------------------------------------------------------
    //private static readonly DependencyPropertyKey _routeGraphVisibilityKey = DependencyProperty.RegisterReadOnly(
    //    "RouteGraphVisibility",
    //    typeof(Visibility),
    //    typeof(DataManager),
    //    new PropertyMetadata(Visibility.Collapsed));
    //public static readonly DependencyProperty RouteGraphVisibilityProperty = _routeGraphVisibilityKey.DependencyProperty;
    //public Visibility RouteGraphVisibility
    //{
    //  get { return (Visibility)GetValue(RouteGraphVisibilityProperty); }
    //  private set { SetValue(_routeGraphVisibilityKey, value); }
    //}

    //public Visibility m_routeGraphVisibility = Visibility.Collapsed;

    private string DefaultTitel;
    private void SetzeTitel(IEnumerable<string> dateinamen)
    {
      if (dateinamen.Count() != 1)
      {
        //this.Title = DefaultTitel;
        return;
      }
      string single = dateinamen.Single();
      string dateiname = System.IO.Path.GetFileName(single);
      //if (string.IsNullOrEmpty(dateiname))
      //	this.Title = DefaultTitel;
      //else
      //	this.Title = DefaultTitel + " [" + dateiname + "]";
    }

    // ------------------------------------------------------------ 8.8.4-osm.80: gesamtes Netz im Hintergrund vorladen
    private static bool s_vorladenLaeuft = false;
    private bool m_nachVorladenAnzeigen = false;

    // 8.8.4-osm.81: Routegraph fuer einzelnen Fahrplan ein-/ausschalten
    private void FahrplanRoutegraphMenuItem_Changed(object sender, RoutedEventArgs e)
    {
      ErstelleFahrplanMenuItem.Visibility = FahrplanRoutegraphMenuItem.IsChecked ? Visibility.Visible : Visibility.Collapsed;
      AktualisiereLinienMenueTitel(); // 8.8.4-osm.82
      if (isInCtor)
        return;
      RoutegraphHost.Einstellungen.RG_FahrplanRoutegraph = FahrplanRoutegraphMenuItem.IsChecked; // 8.8.6-osm.110
      RoutegraphHost.Einstellungen.Save(); // 8.8.6-osm.110
    }

    // 8.8.4-osm.81: Hinweis "Routegraph wird erstellt..." auf der Kartenflaeche
    private void ZeigeHinweisErstellen(bool zeigen)
    {
      m_hinweisErstellen.Visibility = zeigen ? Visibility.Visible : Visibility.Collapsed;
    }

    private void VorladenMenuItem_Changed(object sender, RoutedEventArgs e)
    {
      if (isInCtor)
        return;
      RoutegraphHost.Einstellungen.RG_NetzVorladen = VorladenMenuItem.IsChecked; // 8.8.6-osm.110
      RoutegraphHost.Einstellungen.Save(); // 8.8.6-osm.110
    }

    /// <summary>
    /// Laedt (wenn eingeschaltet) das gesamte ZUSI-Streckennetz im Hintergrund - aufgerufen, wenn die Zuege geladen sind.
    /// Ist im Routegraph noch nichts angezeigt, wird die Karte anschliessend im Leerlauf erstellt, sonst nur das Netz
    /// zwischengespeichert ("Erstelle Routegraph für gesamtes ZUSI Streckennetz" zeigt es dann sofort).
    /// </summary>
    public async void LadeZusiNetzImHintergrund()
    {
      if (!RoutegraphHost.Einstellungen.RG_NetzVorladen || s_zusiNetzCache != null || s_vorladenLaeuft) // 8.8.6-osm.110
        return;
      s_vorladenLaeuft = true;
      try
      {
        var verzeichnisse = ZusiDaten.Verzeichnisse().ToList();
        string? routesDir = verzeichnisse.Select(d => System.IO.Path.Combine(d, "Routes")).FirstOrDefault(System.IO.Directory.Exists);
        if (routesDir == null)
        {
          Log.Info("Routegraph vorladen: kein Ordner \"Routes\" gefunden");
          return;
        }
        Log.Info("Routegraph vorladen: gesamtes ZUSI-Streckennetz wird im Hintergrund geladen (" + routesDir + ")");
        if (m_streckeScene == null)
          ZeigeHinweisErstellen(true); // 8.8.4-osm.81
        var sw = Stopwatch.StartNew();
        var netz = new Streckennetz();
        int anzahlMeldungen = 0;
        bool ok = await System.Threading.Tasks.Task.Run(() =>
        {
          // wie LoadingWindow: den Ordner "Routes" in allen Datenverzeichnissen (offizielle und eigene Daten) durchsuchen
          var dateien = new List<string>();
          foreach (var d in verzeichnisse)
          {
            var ordner = System.IO.Path.Combine(d, "Routes");
            if (!System.IO.Directory.Exists(ordner))
              continue;
            try { dateien.AddRange(System.IO.Directory.EnumerateFiles(ordner, "*.st3", System.IO.SearchOption.AllDirectories)); }
            catch (Exception ex) { Log.Debug("Routegraph vorladen: " + ordner + ": " + ex.Message); }
          }
          if (dateien.Count == 0)
            return false;
          var meldungen = new List<string>();
          NetzLader.Lade(dateien, netz, false, true, new NetzLadeFortschritt(), meldungen, out _);
          anzahlMeldungen = meldungen.Count;
          return !netz.IsEmpty;
        });
        if (!ok)
        {
          ZeigeHinweisErstellen(false); // 8.8.4-osm.81
          Log.Info("Routegraph vorladen: keine Strecken geladen");
          return;
        }
        if (s_zusiNetzCache != null)
          return; // inzwischen vom Anwender geladen
        s_zusiNetzCache = netz;
        s_zusiNetzCacheOrdner = routesDir;
        s_zusiNetzCacheZeit = DateTime.Now;
        ReloadZusiMenuItem.Visibility = Visibility.Visible;
        Log.Info($"Routegraph vorladen: {netz.Count} Strecken in {sw.ElapsedMilliseconds} ms geladen" + (anzahlMeldungen > 0 ? $" ({anzahlMeldungen} Meldungen)" : ""));

        // Karte erstellen, wenn der Anwender darauf wartet oder noch nichts angezeigt wird - im Leerlauf, damit die Oberflaeche nicht stockt
        await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
        if (m_nachVorladenAnzeigen || m_streckeScene == null)
        {
          ZeigeHinweisErstellen(true); // 8.8.4-osm.81
          // Hinweis erst zeichnen lassen - AktualisiereDarstellung blockiert die Oberflaeche ca. 1 s
          await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.Background);
          m_streckennetz = netz;
          SetzeTitel(new[] { routesDir });
          AktualisiereDarstellung();
          SetzeAnsichtNachErstellen();
          ActionModulAnfuegen.IsEnabled = !m_streckennetz.IsEmpty;
          ActionOrdnerAnfuegen.IsEnabled = !m_streckennetz.IsEmpty;
          Log.Info($"Routegraph vorladen: Karte erstellt ({sw.ElapsedMilliseconds} ms seit Beginn)");
        }
      }
      catch (Exception ex)
      {
        LogHelper.LogException(ex, "Routegraph vorladen fehlgeschlagen");
      }
      finally
      {
        s_vorladenLaeuft = false;
        ZeigeHinweisErstellen(false); // 8.8.4-osm.81
        if (m_nachVorladenAnzeigen)
        {
          m_nachVorladenAnzeigen = false;
          Mouse.OverrideCursor = null;
        }
      }
    }

    // ------------------------------------------------------------ 8.8.4-osm.84: Vollbild
    // Das Dock-Fenster des Routegraph wird abgedockt und das schwebende Fenster maximiert; "zurueck" dockt es wieder
    // an der vorigen Stelle an (AvalonDock merkt sich den vorigen Platz).
    private bool m_vollbildCanFloat = true;
    private bool m_imVollbild = false;                 // 8.8.4-osm.86
    private LayoutAnchorable? m_vollbildAbonniert;     // 8.8.4-osm.86

    /// <summary>8.8.4-osm.86: Schliessen (X) des Vollbildfensters holt den Routegraph ins Hauptfenster zurueck.</summary>
    private void VollbildFenster_Schliessen(object? sender, System.ComponentModel.CancelEventArgs e)
    {
      if (!m_imVollbild || sender is not LayoutAnchorable a || !a.IsFloating)
        return;
      LoeseFinderFensterVomVollbild(); // 8.8.7-osm.197: bei Alt+F4 wird das Fenster vor VollbildBeenden zerstoert
      e.Cancel = true;
      Dispatcher.BeginInvoke(new Action(VollbildBeenden));
    }

    // 8.8.7-osm.198: Esc beendet das Vollbild (Routegraph, schwebendes Fenster und ausgelagerter Fahrstrassen-Finder)
    private void Vollbild_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
      if (e.Key != Key.Escape || !IstVollbild())
        return;
      e.Handled = true;
      VollbildBeenden();
    }

    private LayoutAnchorable? RouteGraphAnchorable()
    {
      var dock = RoutegraphHost.Current.DockManager; // 8.8.6-osm.110
      return dock?.Layout?.Descendents().OfType<LayoutAnchorable>().FirstOrDefault(a => ReferenceEquals(a.Content, this));
    }

    //private bool IstVollbild() => RouteGraphAnchorable()?.IsFloating == true; // 8.8.6-osm.114
    private bool IstVollbild() => RouteGraphAnchorable()?.IsFloating == true || m_vollbildFenster != null; // 8.8.6-osm.114

    // 8.8.6-osm.114: ohne Dock-Fenster (ZusiMeter: Routegraph direkt im Fenster) wird das umgebende Fenster randlos maximiert
    private Window? m_vollbildFenster = null;                 // 8.8.6-osm.114
    private WindowStyle m_vollbildFensterStil;                // 8.8.6-osm.114
    private WindowState m_vollbildFensterZustand;             // 8.8.6-osm.114

    /// <summary>8.8.4-osm.85: Lage dieses Controls auf dem Bildschirm in WPF-Einheiten (wie Window.Left/Top).</summary>
    private Rect? BildschirmBereich()
    {
      try
      {
        var quelle = PresentationSource.FromVisual(this);
        if (quelle?.CompositionTarget == null || ActualWidth <= 0 || ActualHeight <= 0)
          return null;
        var obenLinks = quelle.CompositionTarget.TransformFromDevice.Transform(PointToScreen(new System.Windows.Point(0, 0)));
        return new Rect(obenLinks.X, obenLinks.Y, ActualWidth, ActualHeight);
      }
      catch (Exception)
      {
        return null;
      }
    }

    private void Vollbild_Click(object sender, RoutedEventArgs e)
    {
      if (IstVollbild())
        VollbildBeenden();
      else
        VollbildStarten();
    }

    private void VollbildStarten()
    {
      try
      {
        var anchorable = RouteGraphAnchorable();
        if (anchorable == null)
        { // 8.8.6-osm.114
          var w = Window.GetWindow(this); // 8.8.6-osm.114
          if (w == null) // 8.8.6-osm.114
            return;
          m_vollbildFenster = w; // 8.8.6-osm.114
          m_vollbildFensterStil = w.WindowStyle; // 8.8.6-osm.114
          m_vollbildFensterZustand = w.WindowState; // 8.8.6-osm.114
          w.WindowStyle = WindowStyle.None; // 8.8.6-osm.114
          w.WindowState = WindowState.Normal; // 8.8.6-osm.114: erst normal, sonst bleibt die Taskleiste sichtbar
          w.WindowState = WindowState.Maximized; // 8.8.6-osm.114
          m_imVollbild = true; // 8.8.6-osm.114
          ZeigeVollbildTaste(); // 8.8.6-osm.114
          Focus(); // 8.8.6-osm.114
          Log.Debug("Routegraph: Vollbild (Fenster)"); // 8.8.6-osm.114
          return;
        } // 8.8.6-osm.114
        m_vollbildCanFloat = anchorable.CanFloat;
        anchorable.CanFloat = true;
        if (!ReferenceEquals(m_vollbildAbonniert, anchorable)) // 8.8.4-osm.86
        {
          anchorable.Hiding += VollbildFenster_Schliessen;
          anchorable.Closing += VollbildFenster_Schliessen;
          m_vollbildAbonniert = anchorable;
        }
        m_imVollbild = true; // 8.8.4-osm.86
        // 8.8.4-osm.85: das schwebende Fenster genau an die jetzige Stelle legen - maximiert wird es dann auf diesem
        // Monitor (sonst nimmt AvalonDock die zuletzt gemerkte Position, evtl. auf einem anderen Monitor)
        var bereich = BildschirmBereich();
        if (bereich != null)
        {
          anchorable.FloatingLeft = bereich.Value.Left;
          anchorable.FloatingTop = bereich.Value.Top;
          anchorable.FloatingWidth = bereich.Value.Width;
          anchorable.FloatingHeight = bereich.Value.Height;
        }
        anchorable.Float();
        // das schwebende Fenster entsteht erst beim naechsten Layoutdurchlauf
        Dispatcher.BeginInvoke(new Action(() =>
        {
          var dock = RoutegraphHost.Current.DockManager; // 8.8.6-osm.110
          var fenster = dock?.FloatingWindows.FirstOrDefault(w =>
            (w.Model as ILayoutContainer)?.Descendents().OfType<LayoutAnchorable>().Contains(anchorable) == true);
          if (fenster != null)
          {
            if (bereich != null && fenster.WindowState == WindowState.Normal) // 8.8.4-osm.85
            {
              fenster.Left = bereich.Value.Left;
              fenster.Top = bereich.Value.Top;
            }
            fenster.WindowState = WindowState.Maximized;
            fenster.PreviewKeyDown -= Vollbild_KeyDown; // 8.8.7-osm.198
            fenster.PreviewKeyDown += Vollbild_KeyDown; // 8.8.7-osm.198: Fokus liegt noch auf dem Fenster selbst
            fenster.Activate();
          }
          ZeigeVollbildTaste();
          Focus();
        }), System.Windows.Threading.DispatcherPriority.Loaded);
        Log.Debug("Routegraph: Vollbild");
      }
      catch (Exception ex)
      {
        LogHelper.LogException(ex, "Routegraph: Vollbild fehlgeschlagen");
      }
    }

    private void VollbildBeenden()
    {
      try
      {
        var anchorable = RouteGraphAnchorable();
        if (anchorable == null)
        { // 8.8.6-osm.114
          var w = m_vollbildFenster; // 8.8.6-osm.114
          if (w == null) // 8.8.6-osm.114
            return;
          m_vollbildFenster = null; // 8.8.6-osm.114
          m_imVollbild = false; // 8.8.6-osm.114
          w.WindowStyle = m_vollbildFensterStil; // 8.8.6-osm.114
          w.WindowState = m_vollbildFensterZustand; // 8.8.6-osm.114
          ZeigeVollbildTaste(); // 8.8.6-osm.114
          Log.Debug("Routegraph: Vollbild (Fenster) beendet"); // 8.8.6-osm.114
          return;
        } // 8.8.6-osm.114
        m_imVollbild = false; // 8.8.4-osm.86
        if (anchorable.IsHidden)  // 8.8.4-osm.86: falls es doch versteckt wurde
          anchorable.Show();
        LoeseFinderFensterVomVollbild(); // 8.8.7-osm.197
        if (anchorable.IsFloating)
          anchorable.Dock();
        anchorable.CanFloat = m_vollbildCanFloat;
        anchorable.IsSelected = true; // 8.8.7-osm.198
        //Dispatcher.BeginInvoke(new Action(ZeigeVollbildTaste), System.Windows.Threading.DispatcherPriority.Loaded); // 8.8.7-osm.198
        Dispatcher.BeginInvoke(new Action(() => // 8.8.7-osm.198
        {
          ZeigeVollbildTaste();
          if (!m_imVollbild && !anchorable.IsHidden) // AvalonDock waehlt beim Schliessen des Fensters manchmal den Nachbarreiter
          {
            anchorable.IsSelected = true;
            anchorable.IsActive = true;
          }
        }), System.Windows.Threading.DispatcherPriority.ContextIdle);
        Log.Debug("Routegraph: Vollbild beendet");
      }
      catch (Exception ex)
      {
        LogHelper.LogException(ex, "Routegraph: Vollbild beenden fehlgeschlagen");
      }
    }

    private void ZeigeVollbildTaste()
    {
      bool vollbild = IstVollbild();
      AktualisiereFinderFensterBesitzer(); // 8.8.7-osm.197
      m_vollbildTaste.Content = vollbild ? "\uE73F" : "\uE740";
      //m_vollbildTaste.ToolTip = vollbild ? "Zurück in das Hauptfenster (Esc)" : "Routegraph als Vollbild (Esc: zurück)"; // 8.8.6-osm.114
      m_vollbildTaste.ToolTip = vollbild ? "Vollbild beenden (Esc)" : "Routegraph als Vollbild (Esc: zurück)"; // 8.8.6-osm.114
    }

    // ------------------------------------------------------------ 8.8.4-osm.79: Zoomregler und Zoomtasten
    private bool m_zoomReglerWirdGesetzt = false;

    /// <summary>Regler und Prozentanzeige an den aktuellen Zoom anpassen (nach Zoomen, Scrollen, Groessenaenderung).</summary>
    private void ZeigeZoom()
    {
      double p = m_streckeView.ZoomProzent();
      m_zoomReglerWirdGesetzt = true;
      try
      {
        m_zoomRegler.IsEnabled = p >= 0;
        if (p >= 0)
          m_zoomRegler.Value = p;
        m_zoomProzent.Text = p >= 0 ? $"{Math.Round(p):0} %" : "– %";
      }
      finally
      {
        m_zoomReglerWirdGesetzt = false;
      }
    }

    private void ZoomRegler_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
      if (m_zoomReglerWirdGesetzt || isInCtor || m_streckeScene == null)
        return;
      m_streckeView.SetzeZoomProzent(e.NewValue);
      m_zoomProzent.Text = $"{Math.Round(e.NewValue):0} %";
    }

    /// <summary>Gespeicherte Zoomwerte der drei Tasten (Einstellung RG_ZoomTasten, Standard "0;50;80").</summary>
    private static int[] LiesZoomTasten()
    {
      int[] werte = { 0, 50, 80 };
      var teile = (RoutegraphHost.Einstellungen.RG_ZoomTasten ?? "").Split(';'); // 8.8.6-osm.110
      for (int i = 0; i < werte.Length && i < teile.Length; i++)
        if (int.TryParse(teile[i].Trim(), out int w))
          werte[i] = Math.Max(0, Math.Min(100, w));
      return werte;
    }

    private void ZeigeZoomTasten()
    {
      var werte = LiesZoomTasten();
      var tasten = new[] { m_zoomTaste1, m_zoomTaste2, m_zoomTaste3 };
      for (int i = 0; i < tasten.Length; i++)
      {
        tasten[i].Content = $"{werte[i]} %";
        tasten[i].ToolTip = $"Zoom {werte[i]} %" + (werte[i] == 0 ? " (ganze Karte)" : "") + " – Rechtsklick: aktuellen Zoomfaktor übernehmen";
      }
    }

    private void ZoomTaste_Click(object sender, RoutedEventArgs e)
    {
      if (m_streckeScene == null || sender is not FrameworkElement fe || !int.TryParse(fe.Tag?.ToString(), out int nr))
        return;
      m_streckeView.SetzeZoomProzent(LiesZoomTasten()[nr]);
      ZeigeZoom();
    }

    private void ZoomTasteUebernehmen_Click(object sender, RoutedEventArgs e)
    {
      if (sender is not FrameworkElement fe || !int.TryParse(fe.Tag?.ToString(), out int nr))
        return;
      double p = m_streckeView.ZoomProzent();
      if (p < 0)
        return;
      var werte = LiesZoomTasten();
      werte[nr] = (int)Math.Round(p);
      RoutegraphHost.Einstellungen.RG_ZoomTasten = string.Join(";", werte); // 8.8.6-osm.110
      RoutegraphHost.Einstellungen.Save(); // 8.8.6-osm.110
      ZeigeZoomTasten();
    }

    // 8.8.4-osm.78: rote Betriebsstellen des ausgewaehlten Zuges. Die Liste wird beim Zugwechsel Eintrag fuer Eintrag
    // gefuellt - deshalb einmal gesammelt danach faerben.
    private bool m_faerbenGeplant = false;
    private void PlaneBetriebsstellenFaerben()
    {
      if (m_faerbenGeplant)
        return;
      m_faerbenGeplant = true;
      Dispatcher.BeginInvoke(new Action(() =>
      {
        m_faerbenGeplant = false;
        FaerbeBetriebsstellen();
      }), System.Windows.Threading.DispatcherPriority.Background);
    }

    private void FaerbeBetriebsstellen()
    {
      try
      {
        if (m_streckeScene == null)
          return;
        var namen = RoutegraphDaten.Instance.Betriebsstellen; // 8.8.6-osm.110
        int rot = m_streckeScene.FaerbeBetriebsstellen(namen);
        Log.Debug($"Routegraph: {rot} Betriebsstellen rot ({namen.Count} Namen im Zug, Kennzeichnung {(RoutegraphDaten.betriebstelle_in_rot ? "an" : "aus")})"); // 8.8.6-osm.110
      }
      catch (Exception ex)
      {
        LogHelper.LogException(ex, "Routegraph: Betriebsstellen faerben fehlgeschlagen");
      }
    }

    private void SetzeAnsichtZurueck()
    {
      m_streckeView.SkaliereAufAnsicht(true);
    }

    // ------------------------------------------------------------ 8.8.4-osm.76: letzte Ansicht (Bildmitte + Zoom)
    // Gespeichert wird die Bildmitte als UTM-Koordinate (Zone; Ost, Nord in km) und der Zoom (Bildpunkte je Meter)
    // in der Einstellung RG_LetzteAnsicht. Nach dem Erstellen einer Karte wird diese Ansicht wiederhergestellt,
    // wenn der Punkt in der neuen Karte liegt - sonst wird wie bisher die ganze Karte gezeigt.
    private System.Windows.Threading.DispatcherTimer? m_ansichtTimer;
    private bool m_ansichtWiederherstellenAusstehend = false;
    private bool m_stelleAnsichtHer = false;

    /// <summary>Karte zeigen nach dem Erstellen: erst ganze Karte, dann die zuletzt benutzte Ansicht, wenn sie passt.</summary>
    private void SetzeAnsichtNachErstellen()
    {
      SetzeAnsichtZurueck();
      if (m_streckeView.ViewportWidth <= 0 || m_streckeView.ViewportHeight <= 0 || !IsVisible)
      {
        m_ansichtWiederherstellenAusstehend = true; // beim naechsten Einblenden
        return;
      }
      StelleLetzteAnsichtHer();
    }

    private void StelleLetzteAnsichtHer()
    {
      m_ansichtWiederherstellenAusstehend = false;
      if (m_streckeScene == null)
        return;
      if (!LiesLetzteAnsicht(out int zone, out double weKm, out double nsKm, out double lod))
        return;
      try
      {
        m_stelleAnsichtHer = true;
        m_streckeView.UpdateLayout();
        var punkt = m_streckeScene.UtmNachSzene(weKm, nsKm, zone);
        if (!m_streckeScene.DisplaArea.Contains(punkt))
        {
          Log.Debug($"Routegraph: letzte Ansicht (UTM {weKm:0.000}/{nsKm:0.000} Zone {zone}) liegt nicht in der Karte - ganze Karte");
          return;
        }
        m_streckeView.SetzeAnsicht(punkt, lod);
        Log.Debug($"Routegraph: letzte Ansicht wiederhergestellt (UTM {weKm:0.000}/{nsKm:0.000} Zone {zone}, {lod:0.####} Pixel/m)");
      }
      catch (Exception ex)
      {
        LogHelper.LogException(ex, "Routegraph: letzte Ansicht wiederherstellen fehlgeschlagen");
      }
      finally
      {
        m_stelleAnsichtHer = false;
      }
    }

    private static bool LiesLetzteAnsicht(out int zone, out double weKm, out double nsKm, out double lod)
    {
      zone = 0; weKm = 0; nsKm = 0; lod = 0;
      var teile = (RoutegraphHost.Einstellungen.RG_LetzteAnsicht ?? "").Split(';'); // 8.8.6-osm.110
      var inv = System.Globalization.CultureInfo.InvariantCulture;
      return teile.Length == 4
          && int.TryParse(teile[0], System.Globalization.NumberStyles.Integer, inv, out zone)
          && double.TryParse(teile[1], System.Globalization.NumberStyles.Float, inv, out weKm)
          && double.TryParse(teile[2], System.Globalization.NumberStyles.Float, inv, out nsKm)
          && double.TryParse(teile[3], System.Globalization.NumberStyles.Float, inv, out lod)
          && lod > 0 && !double.IsInfinity(lod);
    }

    /// <summary>Nach dem Verschieben/Zoomen die Ansicht verzoegert merken (nur im Speicher, gespeichert wird beim Beenden).</summary>
    private void PlaneAnsichtMerken()
    {
      if (m_stelleAnsichtHer || m_ansichtWiederherstellenAusstehend)
        return;
      if (m_ansichtTimer == null)
      {
        m_ansichtTimer = new System.Windows.Threading.DispatcherTimer(System.Windows.Threading.DispatcherPriority.Background)
        { Interval = TimeSpan.FromMilliseconds(500) };
        m_ansichtTimer.Tick += (s, e) =>
        {
          m_ansichtTimer!.Stop();
          MerkeAnsicht();
        };
      }
      m_ansichtTimer.Stop();
      m_ansichtTimer.Start();
    }

    private void MerkeAnsicht()
    {
      try
      {
        if (m_streckeScene == null || m_stelleAnsichtHer || m_ansichtWiederherstellenAusstehend || !IsVisible)
          return;
        var mitte = m_streckeView.SichtbareMitte();
        if (mitte == null)
          return;
        var refPunkt = m_streckeScene.m_utmRefPunkt;
        if (refPunkt.Zone == 0)
          return;
        double lod = m_streckeView.AktuellerLod();
        if (lod <= 0 || double.IsInfinity(lod) || double.IsNaN(lod))
          return;
        double weKm = refPunkt.WE + mitte.Value.X / 1000.0;
        double nsKm = refPunkt.NS + mitte.Value.Y / 1000.0;
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        RoutegraphHost.Einstellungen.RG_LetzteAnsicht = // 8.8.6-osm.110
          refPunkt.Zone.ToString(inv) + ";" + weKm.ToString("R", inv) + ";" + nsKm.ToString("R", inv) + ";" + lod.ToString("R", inv);
      }
      catch (Exception ex)
      {
        Log.Debug("Routegraph: Ansicht merken fehlgeschlagen: " + ex.Message);
      }
    }

    /// <summary>Beim Beenden: aktuelle Ansicht merken und Einstellungen speichern.</summary>
    private void SpeichereAnsicht()
    {
      try
      {
        m_ansichtTimer?.Stop();
        MerkeAnsicht();
        RoutegraphHost.Einstellungen.Save(); // 8.8.6-osm.110
      }
      catch (Exception ex)
      {
        Log.Debug("Routegraph: Ansicht speichern fehlgeschlagen: " + ex.Message);
      }
    }

    // 8.8.4-osm.6: wird bei jeder neuen Zugposition aufgerufen (Szenenkoordinaten)
    public void FolgeZug(System.Windows.Point szenenPos)
    {
      if (!Dispatcher.CheckAccess())
      {
        Dispatcher.BeginInvoke(new Action(() => FolgeZug(szenenPos)));
        return;
      }
      if (!ZugFolgenMenuItem.IsChecked || !IsVisible)
        return;
      if (ZugZentriertMenuItem.IsChecked) // 8.8.4-osm.7
        m_streckeView.ZentriereSofort(szenenPos);
      else
        m_streckeView.HalteSichtbar(szenenPos);
    }

    // 8.8.4-osm.7
    private void ZugZentriertMenuItem_Changed(object sender, RoutedEventArgs e)
    {
      if (isInCtor)
        return;
      RoutegraphHost.Einstellungen.RG_ZugZentriert = ZugZentriertMenuItem.IsChecked; // 8.8.6-osm.110
      RoutegraphHost.Einstellungen.Save(); // 8.8.6-osm.110
      if (RoutegraphDaten.Instance.rg_trackingItem != null) // 8.8.6-osm.110
        FolgeZug(RoutegraphDaten.Instance.rg_trackingItem.Pos); // 8.8.6-osm.110
    }

    // 8.8.4-osm.6
    private void ZugFolgenMenuItem_Changed(object sender, RoutedEventArgs e)
    {
      if (isInCtor)
        return;
      RoutegraphHost.Einstellungen.RG_ZugFolgen = ZugFolgenMenuItem.IsChecked; // 8.8.6-osm.110
      RoutegraphHost.Einstellungen.Save(); // 8.8.6-osm.110
      ZugZentriertMenuItem.IsEnabled = ZugFolgenMenuItem.IsChecked; // 8.8.4-osm.7
      if (ZugFolgenMenuItem.IsChecked && RoutegraphDaten.Instance.rg_trackingItem != null) // 8.8.6-osm.110
        FolgeZug(RoutegraphDaten.Instance.rg_trackingItem.Pos); // 8.8.4-osm.7: war m_streckeView.HalteSichtbar(...) // 8.8.6-osm.110
    }

    // 8.8.4-osm.51: Fahrplanwechsel - Ansicht auf eine UTM-Position (km) zentrieren, Zoom bleibt.
    // Ist der Routegraph gerade nicht sichtbar oder noch leer, wird die Position gemerkt und beim Einblenden angewendet.
    private (double we, double ns, int zone)? m_wartendePosition = null;

    public void ZentriereAufUtm(double weKm, double nsKm, int zone)
    {
      if (!Dispatcher.CheckAccess())
      {
        Dispatcher.BeginInvoke(new Action(() => ZentriereAufUtm(weKm, nsKm, zone)));
        return;
      }
      m_wartendePosition = (weKm, nsKm, zone);
      SetzeZugmarker(weKm, nsKm, zone); // 8.8.4-osm.53 Fadenkreuz sofort versetzen, auch wenn der Routegraph verdeckt ist
      Dispatcher.BeginInvoke(new Action(WendeWartendePositionAn), System.Windows.Threading.DispatcherPriority.Loaded);
    }

    // 8.8.4-osm.53: Fadenkreuz (Zugmarker) auf eine UTM-Position (km) setzen
    private void SetzeZugmarker(double weKm, double nsKm, int zone)
    {
      try
      {
        if (m_streckeScene == null || m_streckeScene.m_utmRefPunkt.Zone == 0)
          return;
        var marker = m_streckeScene.Zugmarker ?? RoutegraphDaten.Instance.rg_trackingItem; // 8.8.6-osm.110
        if (marker == null)
          return;
        marker.Pos = m_streckeScene.UtmNachSzene(weKm, nsKm, zone);
      }
      catch (Exception ex)
      {
        Log.Debug("Routegraph: Fadenkreuz setzen fehlgeschlagen: " + ex.Message);
      }
    }

    private void WendeWartendePositionAn()
    {
      try
      {
        if (m_wartendePosition == null || m_streckeScene == null || m_streckeView == null || !IsVisible)
          return;
        if (m_streckeScene.m_utmRefPunkt.Zone == 0) // noch kein Streckennetz geladen
          return;
        var (we, ns, zone) = m_wartendePosition.Value;
        m_wartendePosition = null;
        System.Windows.Point p = m_streckeScene.UtmNachSzene(we, ns, zone);
        SetzeZugmarker(we, ns, zone); // 8.8.4-osm.53 (Szene kann inzwischen neu erzeugt worden sein)
        Log.Debug($"Routegraph: Fahrplanwechsel - zentriere auf UTM {we}/{ns} Zone {zone} (Szene {p.X:F0}/{p.Y:F0})");
        m_streckeView.ZentriereSofort(p);
      }
      catch (Exception ex)
      {
        Log.Debug("Routegraph: Zentrieren auf Fahrplanposition fehlgeschlagen: " + ex.Message);
      }
    }

    public void ZentriereView(double x, double y)
    {
      m_streckeView.Zentrieren(x, y);
    }

    public void SetzeTransform(System.Windows.Media.Matrix matrix)
    {
      m_streckeView.RenderTransform = new MatrixTransform(matrix);
    }

    /** Oeffnet Streckendateien und fuegt sie zur Liste der offenen Strecken hinzu. */
    // 8.8.4-osm.65: Lesen und Verknuepfen ueber NetzLader (ZusiKlassenlib2)
    private void OeffneStrecken(IEnumerable<string> dateinamen)
    {
      var messages = new List<string>();
      NetzLader.Lade(dateinamen, m_streckennetz, true, false, new NetzLadeFortschritt(), messages, out bool hasErrors);

      if (messages.Count > 0)
      {
        //WPF bekommt es offenbar nicht hin, die MessageBox mit Visuellen Stilen zu zeichnen...
        System.Windows.Forms.MessageBox.Show((hasErrors ? "Fehler beim Laden:" : "Hinweis:") + "\r\n" + string.Join("\r\n", messages.Take(40)) + (messages.Count > 40 ? "\r\n..." : ""), hasErrors ? "Fehler beim Laden:" : "Hinweis:");
        Log.Error((hasErrors ? "Fehler beim Laden:" : "Hinweis:") + "\r\n" + string.Join("\r\n", messages.ToArray()));
      }

      ActionModulAnfuegen.IsEnabled = !m_streckennetz.IsEmpty;
      ActionOrdnerAnfuegen.IsEnabled = !m_streckennetz.IsEmpty;
    }
    // 8.8.4-osm.65: bisherige Fassung mit ZusiBfpl.dll:
//    /** Oeffnet Streckendateien und fuegt sie zur Liste der offenen Strecken hinzu. */
//    private void OeffneStrecken(IEnumerable<string> dateinamen)
//    {
//      var timer = DateTime.Now;
//
//      var messages = new List<string>();
//      bool hasErrors = false;
//
//      var zusiDataDirs = Datei.GetZusiDataDirs();
//      var datList = new List<Datei>();
//      var buf = new Dictionary<string, Zusi>(System.StringComparer.InvariantCultureIgnoreCase);
//      foreach (var kv in m_streckennetz)
//        buf.Add(kv.Key, kv.Value.ParentBuffer);
//      foreach (var dateiname in dateinamen)
//      {
//        var dat = new Datei();
//        dat.Dateiname = dateiname;
//        foreach (var pfad1 in zusiDataDirs)
//        {
//          if (!dat.Dateiname.ToLower().StartsWith(pfad1.ToLower()))
//            continue;
//          dat.Dateiname = dateiname.Substring(pfad1.Length);
//          if (dat.Dateiname.StartsWith("\\"))
//            dat.Dateiname = dat.Dateiname.Substring(1);
//          if (dateiname.ToLower() != Datei.TryFindFirstExistingFile(zusiDataDirs, dat.Dateiname).ToLower())
//            messages.Add("Datei " + dat.Dateiname + " wird aus den Eigenen Daten geladen.");
//          if (buf.ContainsKey(dat.Dateiname))
//            messages.Add("Datei " + dat.Dateiname + " bereits geladen.");
//          break;
//        }
//        datList.Add(dat);
//      }
//      while (datList.Count > 0)
//      {
//        Datei dat = datList[0];
//        datList.RemoveAt(0);
//
//        try
//        {
//          dat.Load(zusiDataDirs, buf);
//
//          foreach (var f1 in dat.Content.Fahrplaene)
//          {
//            foreach (var fs1 in f1.Streckendateien)
//            {
//              datList.Add(fs1.Datei);
//            }
//          }
//        }
//        catch (Exception ex)
//        {
//          string message = ex.Message;
//          string? executableFilenamePath = Process.GetCurrentProcess().MainModule?.FileName;
//          string executablePath = System.IO.Path.GetDirectoryName(executableFilenamePath);
//          if (executablePath != null)
//            message = message.Replace(executablePath, "");
//
//          messages.Add("Fehler beim Laden von " + dat.Dateiname + " (" + message + ")");
//          hasErrors = true;
//        }
//      }
//      var clearBuf = new List<string>();
//      foreach (var b in buf)
//      {
//        try
//        {
//          var sub = b.Value.CollectDateiSubmemberExceptHauptlandschaft();
//          foreach (var dat1 in sub)
//          {
//            dat1.Peek(buf);
//          }
//          b.Value.FillParentBuffer();
//        }
//        catch (Exception ex)
//        {
//          messages.Add("Fehler beim Vorbereiten von " + b.Key + " (" + ex.Message + ")");
//          hasErrors = true;
//          clearBuf.Add(b.Key);
//        }
//      }
//      foreach (string b in clearBuf)
//        buf.Remove(b);
//      clearBuf.Clear();
//      foreach (var b in buf)
//      {
//        try
//        {
//          foreach (Strecke s in b.Value.Strecken)
//          {
//            s.UpdateBufferIfInvalidated();
//            s.LoadReferenzenDestinationBuffer();
//            foreach (Strecke.Referenz.Eintrag e in b.Value.CollectReferenzSubmember())
//            {
//              e.TryLoad(s);
//            }
//          }
//        }
//        catch (Exception ex)
//        {
//          messages.Add("Fehler beim Linken von " + b.Key + " (" + ex.Message + ")");
//          hasErrors = true;
//          clearBuf.Add(b.Key);
//        }
//      }
//      foreach (var b in buf)
//      {
//        try
//        {
//          foreach (Strecke s in b.Value.Strecken)
//          {
//            s.RefreshStreckenelementNachfolgerBuffer(delegate (int src, Datei d1, int target) { });
//          }
//        }
//        catch (Exception ex)
//        {
//          messages.Add("Fehler beim Linken von " + b.Key + " (" + ex.Message + ")");
//          hasErrors = true;
//          clearBuf.Add(b.Key);
//        }
//      }
//      foreach (string b in clearBuf)
//        buf.Remove(b);
//      clearBuf.Clear();
//      var streckenMitUtmPunkt = new Dictionary<string, Zusi>(System.StringComparer.InvariantCultureIgnoreCase);
//      foreach (var b in buf)
//      {
//        foreach (Strecke s in b.Value.Strecken)
//        {
//          if (s.UTMPoint.Zone != 0 && !streckenMitUtmPunkt.ContainsKey(b.Key))
//            streckenMitUtmPunkt.Add(b.Key, b.Value);
//        }
//      }
//
//      var timeDiff = DateTime.Now.Subtract(timer);
//      System.Diagnostics.Debug.WriteLine("Lesen der Strecke in {0}", timeDiff);
//
//      if (messages.Count > 0)
//      {
//        //WPF bekommt es offenbar nicht hin, die MessageBox mit Visuellen Stilen zu zeichnen...
//        System.Windows.Forms.MessageBox.Show((hasErrors ? "Fehler beim Laden:" : "Hinweis:") + "\r\n" + string.Join("\r\n", messages.ToArray()), hasErrors ? "Fehler beim Laden:" : "Hinweis:");
//        Log.Error((hasErrors ? "Fehler beim Laden:" : "Hinweis:") + "\r\n" + string.Join("\r\n", messages.ToArray()));
//      }
//
//      m_streckennetz.AddByBuffer((streckenMitUtmPunkt.Count > 0) ? streckenMitUtmPunkt : buf);
//
//      ActionModulAnfuegen.IsEnabled = !m_streckennetz.IsEmpty;
//      ActionOrdnerAnfuegen.IsEnabled = !m_streckennetz.IsEmpty;
//    }

    /** Zeigt die aktuell geladenen Strecken im Strecken-Widget an. */
    private void AktualisiereDarstellung()
    {
      m_streckeScene?.VerbirgFahrstrasse(); // 8.8.4-osm.69 Hervorhebung gehoert nicht in eine (zwischengespeicherte) Szene
      if (m_hinweisVeraltet != null)
        m_hinweisVeraltet.Visibility = Visibility.Collapsed; // 8.8.4-osm.9
      Visualisierung? visualisierung;
      RoutegraphDaten.Instance.RO_show_optimised_Streckenmodule = false; // 8.8.6-osm.110
      if (KeineMenuItem.IsChecked)
        visualisierung = null;
      else if (KruemmungMenuItem.IsChecked)
        visualisierung = new KruemmungVisualisierung();
      else if (UeberhoehungMenuItem.IsChecked)
        visualisierung = new UeberhoehungVisualisierung();
      else if (NeigungMenuItem.IsChecked)
        visualisierung = new NeigungVisualisierung();
      else if (GeschwindigkeitMenuItem.IsChecked)
        visualisierung = new GeschwindigkeitVisualisierung();
      else if (OberbauMenuItem.IsChecked)
        visualisierung = new OberbauVisualisierung();
      else if (FahrleitungMenuItem.IsChecked)
        visualisierung = new FahrleitungVisualisierung();
      else if (ETCSTrustedAreasMenuItem.IsChecked)
        visualisierung = new EtcsTrustedAreaVisualisierung();
      else if (AlterMenuItem.IsChecked)
        visualisierung = new AlterVisualisierung();
      else if (StreckenModulMenuItem.IsChecked)
      {
        RoutegraphDaten.Instance.RO_show_optimised_Streckenmodule = true; // 8.8.6-osm.110
        if (RoutegraphHost.Current.BenutzteStreckenmodule.Count() == 0) // 8.8.6-osm.110
        {
          visualisierung = null;
        }
        else
        {
          visualisierung = new StreckenmodulVisualisierung();
        }
      }
      else
        visualisierung = null;

      if (GleisfunktionMenuItem.IsChecked)
        visualisierung = new GleisfunktionVisualisierung(visualisierung);

      var timer = DateTime.Now;
      var stopwatch = Stopwatch.StartNew(); // 8.8.4-osm.5

      // 8.8.4-osm.5: im grossen ZUSI-Netz Signale nur auf Wunsch (je Signal Dreieck + Label = viele WPF-Elemente)
      bool istZusiNetz = s_zusiNetzCache != null && ReferenceEquals(m_streckennetz, s_zusiNetzCache);
      bool zeigeSignale = !istZusiNetz || RoutegraphHost.Einstellungen.RG_SignaleImZusiNetz; // 8.8.6-osm.110

      // 8.8.4-osm.8: fertige Szene des ZUSI-Netzes wiederverwenden, solange sich Netz und Darstellungsoptionen nicht geaendert haben.
      // "optimierte Streckenmodule" haengt vom gerade geladenen Fahrplan ab und wird deshalb nicht zwischengespeichert.
      string szenenSchluessel = string.Join(",", VisualisierungMenu.Items.OfType<MenuItem>().Where(m => m.IsChecked).Select(m => m.Name))
                                + "|" + m_zeigeBetriebsstellen + "|" + RoutegraphDaten.betriebstelle_in_rot + "|" + zeigeSignale // 8.8.6-osm.110
                                + "|" + NurBahnhoefeMenuItem.IsChecked // 8.8.4-osm.14
                                + "|" + LiesStrichbreite(istZusiNetz) + "|" + LiesFarbe(istZusiNetz) // 8.8.4-osm.17
                                + "|" + BahnsteigeMenuItem.IsChecked; // 8.8.4-osm.67
      bool szeneCachebar = istZusiNetz && !StreckenModulMenuItem.IsChecked;
      bool ausZwischenspeicher = szeneCachebar && s_zusiSzene != null && s_zusiSzeneSchluessel == szenenSchluessel
                                 && ReferenceEquals(s_zusiSzeneNetz, m_streckennetz);
      if (ausZwischenspeicher)
      {
        m_streckeScene = s_zusiSzene!;
        RoutegraphDaten.Instance.rg_trackingItem = m_streckeScene.Zugmarker!; // 8.8.6-osm.110
      }
      else
      {
        m_streckeScene = new StreckeScene(m_streckennetz, visualisierung, m_zeigeBetriebsstellen, ETCSTrustedAreasMenuItem.IsChecked, zeigeSignale, istZusiNetz, NurBahnhoefeMenuItem.IsChecked,
                                          LiesStrichbreite(istZusiNetz), KeineMenuItem.IsChecked ? LiesFarbe(istZusiNetz) : null,
                                          BahnsteigeMenuItem.IsChecked, // 8.8.4-osm.67 Bahnsteige // 8.8.4-osm.5
                                          !GleisfunktionMenuItem.IsChecked); // 8.8.4-osm.68 ohne Gleisfunktion nicht zeichnen: zeigeSignale, 8.8.4-osm.13: istZusiNetz, 8.8.4-osm.14: nurBahnhoefe, 8.8.4-osm.17: Linien
        if (szeneCachebar)
        {
          s_zusiSzene = m_streckeScene;
          s_zusiSzeneSchluessel = szenenSchluessel;
          s_zusiSzeneNetz = m_streckennetz;
        }
      }

      var timeDiff = DateTime.Now.Subtract(timer);
      System.Diagnostics.Debug.WriteLine("Erstellen der Segmente in {0}", timeDiff);
      long msSzene = stopwatch.ElapsedMilliseconds; // 8.8.4-osm.5
      this.m_streckeView.ResetScene(this.m_streckeScene);
      FaerbeBetriebsstellen(); // 8.8.4-osm.78: auch eine wiederverwendete Szene auf den aktuellen Zug einfaerben
      AktualisiereLinienMenueTitel(); // 8.8.4-osm.82
      long msReset = stopwatch.ElapsedMilliseconds - msSzene; // 8.8.4-osm.5
      NachDarstellungFahrstrassen(); // 8.8.4-osm.69
      int anzahlElemente = m_streckeScene.Children.Count; // 8.8.4-osm.5
      int anzahlStrecken = m_streckennetz.Count; // 8.8.4-osm.5
      int anzahlGleisSegmente = m_streckeScene.AnzahlGleisSegmente; // 8.8.4-osm.74
      int anzahlGleisObjekte = m_streckeScene.AnzahlGleisObjekte;   // 8.8.4-osm.74
      // 8.8.4-osm.5: Zeit bis zur ersten fertigen Darstellung (Layout + Rendern) protokollieren
      Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.ContextIdle, new Action(() =>
      {
        //Log.Info($"Routegraph: {anzahlStrecken} Strecken, {anzahlElemente} Elemente, Signale // 8.8.4-osm.74
        Log.Info($"Routegraph: {anzahlStrecken} Strecken, {anzahlElemente} Elemente ({anzahlGleisSegmente} Gleissegmente in {anzahlGleisObjekte} Objekten), Signale {(zeigeSignale ? "an" : "aus")}, Szene {(ausZwischenspeicher ? "aus Zwischenspeicher" : "neu")}; " + // 8.8.4-osm.8
                 $"Szene {msSzene} ms, ResetScene {msReset} ms, bis sichtbar {stopwatch.ElapsedMilliseconds} ms");
      }));

      //DataManager.Instance.m_streckeScene = new StreckeScene(m_streckennetz, visualisierung, m_zeigeBetriebsstellen, ETCSTrustedAreasMenuItem.IsChecked);

      //DataManager.Instance.utmBounds = new UtmBounds(m_streckeScene.minUtmX, m_streckeScene.minUtmY, m_streckeScene.maxUtmX, m_streckeScene.maxUtmY);
      //DataManager.Instance.canvasBounds = new CanvasBounds(m_streckeScene.minCanvasX, m_streckeScene.minCanvasY, m_streckeScene.maxCanvasX, m_streckeScene.maxCanvasY);

      RoutegraphDaten.Instance.utmBounds = new UtmBounds(m_streckeScene.m_utmRefPunkt.WE * 1000, m_streckeScene.m_utmRefPunkt.NS * 1000, m_streckeScene.m_utmRefPunkt.WE * 1000 + m_streckeScene.maxCanvasX, m_streckeScene.m_utmRefPunkt.NS * 1000 + m_streckeScene.maxCanvasY); // 8.8.6-osm.110
      RoutegraphDaten.Instance.canvasBounds = new CanvasBounds(0, 0, m_streckeScene.maxCanvasX, m_streckeScene.maxCanvasY); // 8.8.6-osm.110

      m_legendeView.Children.Clear();

      var legende = (visualisierung == null) ? null : visualisierung.Legende;
      if (legende != null)
      {
        m_legendeView.Children.Add(legende);
        if (visualisierung?.LegendeWidth != null)
          legende.RenderTransform = new TranslateTransform(-visualisierung.LegendeWidth.Value / 2.0f, 0);
      }

      // 8.8.4-osm.18: mit Legende beginnt die Karte unterhalb des Legendenstreifens, damit nichts verdeckt wird
      double legendeHoehe = (legende != null) ? m_legendeStreifen.Height : 0;
      m_legendeStreifen.Visibility = (legende != null) ? Visibility.Visible : Visibility.Collapsed;
      m_streckeView.Margin = new Thickness(0, 22 + legendeHoehe, 0, 0);
      m_hinweisVeraltet.Margin = new Thickness(0, 28 + legendeHoehe, 20, 0);

    }

    public void set_canvas_min_max()
    {
      RoutegraphDaten.Instance.canvasBounds = new CanvasBounds(0, 0, m_streckeScene.ActualWidth, m_streckeScene.ActualHeight); // 8.8.6-osm.110
    }

    /** Zeigt einen Dialog zum Oeffnen einer Strecke mit passendem Startverzeichnis und liefert den Dateinamen zurueck. */
    //private IEnumerable<string>? ZeigeStreckeOeffnenDialog() // 8.8.7-osm.195
    private IEnumerable<string>? ZeigeStreckeOeffnenDialog(string startOrdner = "") // 8.8.7-osm.195
    {
      var dialog = new ZusiCLIProject.FileLibrary.CommonGUI.OpenFileDialogDualFolder();
      dialog.Filter = "Strecken oder Fahrpläne|*.fpn;*.st3|Strecken|*.st3|Fahrpläne|*.fpn";
      dialog.Multiselect = true;
      dialog.Title = "Strecke oder Fahrplan öffnen...";
      dialog.BasepathsForAutomaticLinkCreation = ZusiDaten.Verzeichnisse(); // 8.8.4-osm.65
      if (startOrdner.Length > 0) // 8.8.7-osm.195
        dialog.InitialFolder = startOrdner; // 8.8.7-osm.195
      else // 8.8.7-osm.195
      if (ZusiDaten.Verzeichnisse().Length > 0) // 8.8.4-osm.65
        dialog.InitialFolder = ZusiDaten.Verzeichnisse().First(); // 8.8.4-osm.65
      dialog.ShowDialog();
      return dialog.FileNames;
    }

    /** Zeigt einen Dialog zum Oeffnen eines Streckenordners und liefert eine Liste von ST3-Dateien in diesem Verzeichnis zurueck. */
    private IEnumerable<string>? ZeigeOrdnerOeffnenDialog()
    {
      var dialog = new ZusiCLIProject.FileLibrary.CommonGUI.OpenDirectoryDialogDualFolder();
      dialog.Multiselect = true;
      dialog.Title = "Streckenordner öffnen...";
      dialog.BasepathsForAutomaticLinkCreation = ZusiDaten.Verzeichnisse(); // 8.8.4-osm.65
      if (ZusiDaten.Verzeichnisse().Length > 0) // 8.8.4-osm.65
        dialog.InitialFolder = ZusiDaten.Verzeichnisse().First(); // 8.8.4-osm.65
      dialog.ShowDialog();
      return dialog.FileNames;
    }

    public async void ModulOeffnen(IEnumerable<string> dateinamen)
    {
      BusyOverlayWindow? overlay = null; // 8.8.7-osm.225
      try
      {
        //var overlay = new BusyOverlayWindow { Owner = RoutegraphHost.Current.HauptFenster }; // 8.8.6-osm.110 // 8.8.7-osm.225
        overlay = new BusyOverlayWindow { Owner = RoutegraphHost.Current.HauptFenster }; // 8.8.6-osm.110 // 8.8.7-osm.225
        string single = dateinamen.Single();
        string dateiname = System.IO.Path.GetFileName(single);
        m_letzterFahrplan = single; // 8.8.4-osm.9: fuer erneutes "Generate RouteGraph" merken
        m_wartendePosition = null;  // 8.8.4-osm.51 neuer Fahrplan-Routegraph zeigt ohnehin den ganzen Fahrplan

        overlay.Message = RoutegraphHost.Current.Uebersetze("Erstelle Streckenplan für Fahrplan ") + dateiname; // 8.8.6-osm.110
        overlay.Show();
        // 8.8.4-osm.10: Fenster erst zeichnen lassen, bevor der Aufbau den UI-Thread blockiert
        await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.Background);
        // Update message dynamically

        SetzeTitel(dateinamen);
        EigenesStreckennetz().Clear();  // 8.8.4-osm.4: war m_streckennetz.Clear(); (haette den ZUSI-Zwischenspeicher geleert)
        OeffneStrecken(dateinamen);
        AktualisiereDarstellung();
        //SetzeAnsichtZurueck(); // 8.8.4-osm.76
        SetzeAnsichtNachErstellen(); // 8.8.4-osm.76
        //overlay.Close(); // 8.8.7-osm.225
      }
      catch (Exception ex)
      {
        LogHelper.LogException(ex, "Routegraph fuer den Fahrplan fehlgeschlagen"); // 8.8.7-osm.225
        overlay?.Close(); // vor der Meldung, sonst liegt das Wartefenster darueber // 8.8.7-osm.225
        overlay = null; // 8.8.7-osm.225
        System.Windows.Forms.MessageBox.Show("Fehler beim Laden der Strecke: " + ex.Message, "Fehler");
      }
      finally // 8.8.7-osm.225
      { // 8.8.7-osm.225
        overlay?.Close(); // 8.8.7-osm.225
      } // 8.8.7-osm.225
    }
    // Laedt Module in ein eigenes Netz; bei Abbruch oder Fehler bleibt der bisherige Routegraph (auch der ZUSI-Zwischenspeicher)
    private bool LadeStrecken(IEnumerable<string> dateinamen, bool anfuegen, bool ordner, Action fertig) // 8.8.7-osm.225
    { // 8.8.7-osm.225
      var vorher = m_streckennetz; // 8.8.7-osm.225
      bool geladen = false; // 8.8.7-osm.225
      try // 8.8.7-osm.225
      { // 8.8.7-osm.225
        var netz = anfuegen ? EigenesStreckennetzFuerAnfuegen() : EigenesStreckennetz(); // 8.8.7-osm.225
        geladen = LoadingWindow.OeffneDateien(ZusiDaten.Verzeichnisse(), dateinamen, netz, anfuegen, ordner, delegate (LoadingWindow? loadingWindow) // 8.8.7-osm.225
        { // 8.8.7-osm.225
          fertig(); // 8.8.7-osm.225
        }); // 8.8.7-osm.225
      } // 8.8.7-osm.225
      finally // 8.8.7-osm.225
      { // 8.8.7-osm.225
        if (!geladen) // 8.8.7-osm.225
          m_streckennetz = vorher; // 8.8.7-osm.225
      } // 8.8.7-osm.225
      if (!geladen) // 8.8.7-osm.225
        Log.Info("Routegraph: Laden abgebrochen oder fehlgeschlagen, bisherige Anzeige bleibt"); // 8.8.7-osm.225
      return geladen; // 8.8.7-osm.225
    } // 8.8.7-osm.225
    private void ModulOeffnen_Click(object sender, RoutedEventArgs e)
    {
      IEnumerable<string>? dateinamen = ZeigeStreckeOeffnenDialog();
      if (dateinamen == null)
        return;
      //LoadingWindow.OeffneDateien(ZusiDaten.Verzeichnisse(), dateinamen, EigenesStreckennetz(), false, false, delegate (LoadingWindow? loadingWindow) // 8.8.4-osm.4 // 8.8.4-osm.65 // 8.8.7-osm.225
      LadeStrecken(dateinamen, false, false, delegate () // 8.8.7-osm.225
      {
        SetzeTitel(dateinamen);
        AktualisiereDarstellung();
        //SetzeAnsichtZurueck(); // 8.8.4-osm.76
        SetzeAnsichtNachErstellen(); // 8.8.4-osm.76
      });
    }
    private void ModulAnfuegen_Click(object sender, RoutedEventArgs e)
    {
      IEnumerable<string>? dateinamen = ZeigeStreckeOeffnenDialog();
      if (dateinamen == null)
        return;
      //LoadingWindow.OeffneDateien(ZusiDaten.Verzeichnisse(), dateinamen, EigenesStreckennetzFuerAnfuegen(), true, false, delegate (LoadingWindow? loadingWindow) // 8.8.4-osm.4 // 8.8.4-osm.65 // 8.8.7-osm.225
      LadeStrecken(dateinamen, true, false, delegate () // 8.8.7-osm.225
      {
        //this.Title = DefaultTitel;
        AktualisiereDarstellung();
      });
    }
    private void OrdnerOeffnen_Click(object sender, RoutedEventArgs e)
    {
      IEnumerable<string>? ordnernamen = ZeigeOrdnerOeffnenDialog();
      if (ordnernamen == null)
        return;
      //LoadingWindow.OeffneDateien(ZusiDaten.Verzeichnisse(), ordnernamen, EigenesStreckennetz(), false, true, delegate (LoadingWindow? loadingWindow) // 8.8.4-osm.4 // 8.8.4-osm.65 // 8.8.7-osm.225
      LadeStrecken(ordnernamen, false, true, delegate () // 8.8.7-osm.225
      {
        SetzeTitel(ordnernamen);
        AktualisiereDarstellung();
        //SetzeAnsichtZurueck(); // 8.8.4-osm.76
        SetzeAnsichtNachErstellen(); // 8.8.4-osm.76
      });
    }
    private void OrdnerAnfuegen_Click(object sender, RoutedEventArgs e)
    {
      IEnumerable<string>? ordnernamen = ZeigeOrdnerOeffnenDialog();
      if (ordnernamen == null)
        return;
      //LoadingWindow.OeffneDateien(ZusiDaten.Verzeichnisse(), ordnernamen, EigenesStreckennetzFuerAnfuegen(), true, true, delegate (LoadingWindow? loadingWindow) // 8.8.4-osm.4 // 8.8.4-osm.65 // 8.8.7-osm.225
      LadeStrecken(ordnernamen, true, true, delegate () // 8.8.7-osm.225
      {
        //this.Title = DefaultTitel;
        AktualisiereDarstellung();
      });
    }


    private void GleisfunktionTriggered(object sender, RoutedEventArgs e)
    {
      if (!isInCtor) // 8.8.4-osm.87: Einstellung merken
      {
        RoutegraphHost.Einstellungen.RG_GleiseOhneGleisfunktion = GleisfunktionMenuItem.IsChecked; // 8.8.6-osm.110
        RoutegraphHost.Einstellungen.Save(); // 8.8.6-osm.110
      }
      if (m_streckeView != null)
      {
        if (isInCtor || !AutomatischNeuZeichnen()) // 8.8.4-osm.9
          return;
        // Transformation und Scroll-Position speichern und wiederherstellen
        //var tranfsorm = m_streckeView.RenderTransform; // 8.8.4-osm.66
        //var centerPointH = m_streckeView.HorizontalOffset; // 8.8.4-osm.66
        //var centerPointV = m_streckeView.VerticalOffset; // 8.8.4-osm.66
        //AktualisiereDarstellung(); // 8.8.4-osm.66
        //m_streckeView.RenderTransform = tranfsorm; // 8.8.4-osm.66
        //m_streckeView.ScrollToHorizontalOffset(centerPointH); // 8.8.4-osm.66
        //m_streckeView.ScrollToVerticalOffset(centerPointV); // 8.8.4-osm.66
        NeuZeichnenAnsichtBehalten(); // 8.8.4-osm.66 Ausschnitt und Zoom bleiben, Module werden nicht neu gelesen
      }
    }
    private bool isInVisualisierung = false;
    private void VisualisierungTriggered(object sender, RoutedEventArgs e)
    {
      if (isInCtor)
        return;
      isInVisualisierung = true;
      KeineMenuItem.IsChecked = KeineMenuItem == sender;
      KruemmungMenuItem.IsChecked = KruemmungMenuItem == sender;
      UeberhoehungMenuItem.IsChecked = UeberhoehungMenuItem == sender;
      NeigungMenuItem.IsChecked = NeigungMenuItem == sender;
      GeschwindigkeitMenuItem.IsChecked = GeschwindigkeitMenuItem == sender;
      OberbauMenuItem.IsChecked = OberbauMenuItem == sender;
      FahrleitungMenuItem.IsChecked = FahrleitungMenuItem == sender;
      ETCSTrustedAreasMenuItem.IsChecked = ETCSTrustedAreasMenuItem == sender;
      AlterMenuItem.IsChecked = AlterMenuItem == sender;
      StreckenModulMenuItem.IsChecked = StreckenModulMenuItem == sender;
      if (sender is MenuItem gewaehlt) // 8.8.4-osm.87: Einstellung merken
      {
        RoutegraphHost.Einstellungen.RG_Visualisierung = gewaehlt.Name; // 8.8.6-osm.110
        RoutegraphHost.Einstellungen.Save(); // 8.8.6-osm.110
      }
      if (!AutomatischNeuZeichnen()) // 8.8.4-osm.9: nur merken
      {
        isInVisualisierung = false;
        return;
      }

      // Transformation und Scroll-Position speichern und wiederherstellen
      //var tranfsorm = m_streckeView.RenderTransform; // 8.8.4-osm.66
      //var centerPointH = m_streckeView.HorizontalOffset; // 8.8.4-osm.66
      //var centerPointV = m_streckeView.VerticalOffset; // 8.8.4-osm.66
      //AktualisiereDarstellung(); // 8.8.4-osm.66
      //m_streckeView.RenderTransform = tranfsorm; // 8.8.4-osm.66
      //m_streckeView.ScrollToHorizontalOffset(centerPointH); // 8.8.4-osm.66
      //m_streckeView.ScrollToVerticalOffset(centerPointV); // 8.8.4-osm.66
      NeuZeichnenAnsichtBehalten(); // 8.8.4-osm.66 Ausschnitt und Zoom bleiben, Module werden nicht neu gelesen
      isInVisualisierung = false;
    }
    private void VisualisierungUnchecked(object sender, RoutedEventArgs e)
    {
      if (isInVisualisierung)
        return;
      ((MenuItem)sender).IsChecked = true; //Unchecking nicht erlauben
    }

    private void VergroessernMenuItem_Click(object sender, RoutedEventArgs e)
    {
      m_streckeView.Vergroessern();
    }

    private void VerkleinernMenuItem_Click(object sender, RoutedEventArgs e)
    {
      m_streckeView.Verkleinern();
    }
    private void SetzeAnsichtZurueckMenuItem_Click(object sender, RoutedEventArgs e)
    {
      SetzeAnsichtZurueck();
    }

    private void BetriebsstellennamenMenuItem_Checked(object sender, RoutedEventArgs e)
    {
      m_zeigeBetriebsstellen = BetriebsstellennamenMenuItem.IsChecked;

      if (isInCtor)
        return;
      RoutegraphHost.Einstellungen.RG_Betriebsstellennamen = BetriebsstellennamenMenuItem.IsChecked; // 8.8.4-osm.14 // 8.8.6-osm.110
      RoutegraphHost.Einstellungen.Save(); // 8.8.4-osm.14 // 8.8.6-osm.110
      if (!AutomatischNeuZeichnen()) // 8.8.4-osm.9
        return;

      // Transformation und Scroll-Position speichern und wiederherstellen
      // Transformation und Scroll-Position speichern und wiederherstellen
      //var tranfsorm = m_streckeView.RenderTransform; // 8.8.4-osm.66
      //var centerPointH = m_streckeView.HorizontalOffset; // 8.8.4-osm.66
      //var centerPointV = m_streckeView.VerticalOffset; // 8.8.4-osm.66
      //AktualisiereDarstellung(); // 8.8.4-osm.66
      //m_streckeView.RenderTransform = tranfsorm; // 8.8.4-osm.66
      //m_streckeView.ScrollToHorizontalOffset(centerPointH); // 8.8.4-osm.66
      //m_streckeView.ScrollToVerticalOffset(centerPointV); // 8.8.4-osm.66
      NeuZeichnenAnsichtBehalten(); // 8.8.4-osm.66 Ausschnitt und Zoom bleiben, Module werden nicht neu gelesen
    }

    private void BetriebsstellennamenRotMenuItem_Checked(object sender, RoutedEventArgs e)
    {
      RoutegraphDaten.betriebstelle_in_rot = BetriebsstellennamenRotMenuItem.IsChecked; // 8.8.6-osm.110
      FaerbeBetriebsstellen(); // 8.8.4-osm.78: sofort umfaerben, auch ohne Neuzeichnen

      if (isInCtor)
        return;
      RoutegraphHost.Einstellungen.RG_BetriebsstellenRot = BetriebsstellennamenRotMenuItem.IsChecked; // 8.8.4-osm.14 // 8.8.6-osm.110
      RoutegraphHost.Einstellungen.Save(); // 8.8.4-osm.14 // 8.8.6-osm.110
      if (!AutomatischNeuZeichnen()) // 8.8.4-osm.9
        return;

      // Transformation und Scroll-Position speichern und wiederherstellen
      //var tranfsorm = m_streckeView.RenderTransform; // 8.8.4-osm.66
      //var centerPointH = m_streckeView.HorizontalOffset; // 8.8.4-osm.66
      //var centerPointV = m_streckeView.VerticalOffset; // 8.8.4-osm.66
      //AktualisiereDarstellung(); // 8.8.4-osm.66
      //m_streckeView.RenderTransform = tranfsorm; // 8.8.4-osm.66
      //m_streckeView.ScrollToHorizontalOffset(centerPointH); // 8.8.4-osm.66
      //m_streckeView.ScrollToVerticalOffset(centerPointV); // 8.8.4-osm.66
      NeuZeichnenAnsichtBehalten(); // 8.8.4-osm.66 Ausschnitt und Zoom bleiben, Module werden nicht neu gelesen
    }
    // ------------------------------------------------------------ 8.8.4-osm.17: Strichbreite und Linienfarbe
    private static readonly double[] s_strichbreiten = { 1.0, 1.5, 2.0, 3.0, 4.0 };
    private static readonly (string Name, string Wert)[] s_linienfarben =
    {
      ("Schwarz", "#FF000000"), ("Dunkelgrau", "#FF404040"), ("Dunkelblau", "#FF00008B"), ("Blau", "#FF1E64C8"),
      ("Rot", "#FFC00000"), ("Dunkelgrün", "#FF006400"), ("Violett", "#FF800080"), ("Orange", "#FFE07000"), ("Braun", "#FF8B4513"),
    };

    private static double LiesStrichbreite(bool zusi)
    {
      double b = zusi ? RoutegraphHost.Einstellungen.RG_StrichbreiteZusi : RoutegraphHost.Einstellungen.RG_StrichbreiteFahrplan; // 8.8.6-osm.110
      return (b > 0 && b <= 20) ? b : 1.0;
    }

    private static System.Windows.Media.Color LiesFarbe(bool zusi)
    {
      string s = zusi ? RoutegraphHost.Einstellungen.RG_FarbeZusi : RoutegraphHost.Einstellungen.RG_FarbeFahrplan; // 8.8.6-osm.110
      try
      {
        return (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(s);
      }
      catch
      {
        return System.Windows.Media.Colors.Black;
      }
    }

    private static void SpeichereLinien(bool zusi, double? breite, System.Windows.Media.Color? farbe)
    {
      var st = RoutegraphHost.Einstellungen; // 8.8.6-osm.110
      if (breite != null)
      {
        if (zusi) st.RG_StrichbreiteZusi = breite.Value; else st.RG_StrichbreiteFahrplan = breite.Value;
      }
      if (farbe != null)
      {
        if (zusi) st.RG_FarbeZusi = farbe.Value.ToString(); else st.RG_FarbeFahrplan = farbe.Value.ToString();
      }
      st.Save();
    }

    /** Baut die Untermenues "Strichbreite" und "Farbe" fuer eine Routegraph-Variante auf. */
    private void BaueLinienMenue(System.Windows.Controls.MenuItem parent, bool zusi)
    {
      parent.Items.Clear();
      var breiteMenu = new System.Windows.Controls.MenuItem { Header = "Strichbreite" };
      foreach (double b in s_strichbreiten)
      {
        var mi = new System.Windows.Controls.MenuItem
        {
          Header = b.ToString("0.#", System.Globalization.CultureInfo.CurrentCulture) + " Pixel",
          IsCheckable = true,
          IsChecked = Math.Abs(LiesStrichbreite(zusi) - b) < 0.01,
          Tag = b,
        };
        mi.Click += (s, e) =>
        {
          SpeichereLinien(zusi, (double)mi.Tag, null);
          Dispatcher.BeginInvoke(new Action(() => BaueLinienMenue(parent, zusi))); // erst nach dem Klick neu aufbauen
          LinienGeaendert(zusi);
        };
        breiteMenu.Items.Add(mi);
      }
      parent.Items.Add(breiteMenu);

      var farbeMenu = new System.Windows.Controls.MenuItem
      {
        Header = "Farbe (nur bei Visualisierung \"Keine\")",
        ToolTip = "Gilt nur, wenn unter Visualisierung \"Keine\" gewählt ist; Gleise ohne Gleisfunktion bleiben hellgrau.",
      };
      var aktuell = LiesFarbe(zusi);
      bool bekannteFarbe = false;
      foreach (var (name, wert) in s_linienfarben)
      {
        var farbe = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(wert);
        bool gewaehlt = farbe == aktuell;
        bekannteFarbe |= gewaehlt;
        var mi = new System.Windows.Controls.MenuItem
        {
          Header = name,
          IsCheckable = true,
          IsChecked = gewaehlt,
          Icon = new System.Windows.Shapes.Rectangle { Width = 14, Height = 10, Fill = new SolidColorBrush(farbe), Stroke = System.Windows.Media.Brushes.Gray },
        };
        mi.Click += (s, e) =>
        {
          SpeichereLinien(zusi, null, farbe);
          Dispatcher.BeginInvoke(new Action(() => BaueLinienMenue(parent, zusi))); // erst nach dem Klick neu aufbauen
          LinienGeaendert(zusi);
        };
        farbeMenu.Items.Add(mi);
      }
      farbeMenu.Items.Add(new System.Windows.Controls.Separator());
      var andere = new System.Windows.Controls.MenuItem
      {
        Header = "Andere Farbe…",
        IsCheckable = true,
        IsChecked = !bekannteFarbe,
        Icon = bekannteFarbe ? null : new System.Windows.Shapes.Rectangle { Width = 14, Height = 10, Fill = new SolidColorBrush(aktuell), Stroke = System.Windows.Media.Brushes.Gray },
      };
      andere.Click += (s, e) =>
      {
        using var dlg = new System.Windows.Forms.ColorDialog
        {
          FullOpen = true,
          AnyColor = true,
          Color = System.Drawing.Color.FromArgb(aktuell.A, aktuell.R, aktuell.G, aktuell.B),
        };
        if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
          SpeichereLinien(zusi, null, System.Windows.Media.Color.FromArgb(255, dlg.Color.R, dlg.Color.G, dlg.Color.B));
          LinienGeaendert(zusi);
        }
        Dispatcher.BeginInvoke(new Action(() => BaueLinienMenue(parent, zusi)));
      };
      farbeMenu.Items.Add(andere);
      parent.Items.Add(farbeMenu);
    }

    /** Neu zeichnen, wenn die geaenderte Variante gerade angezeigt wird (und automatisch gezeichnet werden darf). */
    /// <summary>8.8.4-osm.82: Strichbreite/Farbe gelten getrennt fuer Fahrplan- und ZUSI-Routegraph. Damit man nicht die
    /// Einstellung der gerade nicht angezeigten Karte aendert (dann passiert sichtbar nichts), wird die angezeigte
    /// gekennzeichnet; ohne Fahrplan-Routegraph wird dessen Menue ausgeblendet.</summary>
    private void AktualisiereLinienMenueTitel()
    {
      bool istZusiNetz = s_zusiNetzCache != null && ReferenceEquals(m_streckennetz, s_zusiNetzCache);
      bool angezeigt = m_streckeScene != null;
      LinienZusiMenu.Header = "Linien im ZUSI-Routegraph" + (angezeigt && istZusiNetz ? " (angezeigt)" : "");
      LinienFahrplanMenu.Header = "Linien im Fahrplan-Routegraph" + (angezeigt && !istZusiNetz ? " (angezeigt)" : "");
      LinienFahrplanMenu.Visibility = (RoutegraphHost.Einstellungen.RG_FahrplanRoutegraph || (angezeigt && !istZusiNetz)) // 8.8.6-osm.110
                                      ? Visibility.Visible : Visibility.Collapsed;
    }

    private void LinienGeaendert(bool zusi)
    {
      if (m_streckeScene == null)
        return;
      bool istZusiNetz = s_zusiNetzCache != null && ReferenceEquals(m_streckennetz, s_zusiNetzCache);
      if (istZusiNetz != zusi)
        return;
      if (!AutomatischNeuZeichnen())
        return;
      //var tranfsorm = m_streckeView.RenderTransform; // 8.8.4-osm.66
      //var centerPointH = m_streckeView.HorizontalOffset; // 8.8.4-osm.66
      //var centerPointV = m_streckeView.VerticalOffset; // 8.8.4-osm.66
      //AktualisiereDarstellung(); // 8.8.4-osm.66
      //m_streckeView.RenderTransform = tranfsorm; // 8.8.4-osm.66
      //m_streckeView.ScrollToHorizontalOffset(centerPointH); // 8.8.4-osm.66
      //m_streckeView.ScrollToVerticalOffset(centerPointV); // 8.8.4-osm.66
      NeuZeichnenAnsichtBehalten(); // 8.8.4-osm.66 Ausschnitt und Zoom bleiben, Module werden nicht neu gelesen
    }

    // ------------------------------------------------------------ 8.8.4-osm.69: Stufe 3 - Fahrstrassen (routegraph2 0.1.22)
    private List<AufgeloesteFahrstrasse> m_fahrstrassen = new();
    private int m_aktiveFahrstrasse = -1;
    private Streckennetz? m_fahrstrassenNetz;
    private int m_fahrstrassenVersion = -1;
    private bool m_fahrstrassenLaden = false;
    private FahrstrassenDetailsFenster? m_detailsFenster;

    private void FahrstrassenMenuItem_Changed(object sender, RoutedEventArgs e)
    {
      m_fahrstrassenPanel.Visibility = FahrstrassenMenuItem.IsChecked ? Visibility.Visible : Visibility.Collapsed;
      if (FahrstrassenMenuItem.IsChecked)
        FahrstrassenFinderMenuItem.IsChecked = false; // 8.8.7-osm.195: beide benutzen dieselbe Seitenleiste
      if (FahrstrassenMenuItem.IsChecked && FahrstrassenListeVeraltet())
        AktualisiereFahrstrassenListe();
    }

    private bool FahrstrassenListeVeraltet()
      => !ReferenceEquals(m_fahrstrassenNetz, m_streckennetz) || m_fahrstrassenVersion != m_streckennetz.Version;

    // nach jedem Neuzeichnen: Liste bei geaendertem Netz neu aufbauen, sonst die Hervorhebung wieder anbringen
    private void NachDarstellungFahrstrassen()
    {
      if (FinderAktiv) // 8.8.7-osm.195
      {
        NachDarstellungFinder();
        return;
      }
      if (FahrstrassenListeVeraltet())
      {
        m_aktiveFahrstrasse = -1;
        if (m_fahrstrassenPanel.Visibility == Visibility.Visible)
          AktualisiereFahrstrassenListe();
        else
          m_detailsFenster?.ZeigeFahrstrasse(m_streckennetz, new List<AufgeloesteFahrstrasse>(), -1);
        return;
      }
      WendeFahrstrassenHervorhebungAn();
    }

    private async void AktualisiereFahrstrassenListe()
    {
      if (m_fahrstrassenLaden)
        return;
      m_fahrstrassenLaden = true;
      BusyOverlayWindow? overlay = null;
      bool nochmal = false; // das Netz hat sich waehrend der Berechnung geaendert // 8.8.7-osm.225
      var netz = m_streckennetz; // 8.8.7-osm.225
      int version = netz.Version; // 8.8.7-osm.225
      try
      {
        //var netz = m_streckennetz; // 8.8.7-osm.225
        //int version = netz.Version; // 8.8.7-osm.225
        m_aktiveFahrstrasse = -1;
        m_streckeScene?.VerbirgFahrstrasse();
        int fehlend = netz.Count(kv => kv.Value.Fahrstrassen == null);
        if (fehlend > 0)
        {
          if (fehlend > 300 && System.Windows.MessageBox.Show(
                $"Die Fahrstraßen von {fehlend} Streckenmodulen müssen noch eingelesen werden. Das kann einige Zeit dauern und braucht viel Speicher.\r\n\r\nJetzt einlesen?",
                "Fahrstraßen", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
          {
            m_fahrstrassenStatus.Text = "Fahrstraßen nicht eingelesen.";
            return;
          }
          overlay = new BusyOverlayWindow { Owner = RoutegraphHost.Current.HauptFenster }; // 8.8.6-osm.110
          overlay.Message = RoutegraphHost.Current.Uebersetze("Fahrstraßen werden eingelesen"); // 8.8.6-osm.110
          overlay.Show();
          await System.Threading.Tasks.Task.Run(() => Fahrstrassen.LeseFehlende(netz));
        }
        m_fahrstrassenStatus.Text = "Fahrstraßen werden aufgelöst ...";
        var liste = await System.Threading.Tasks.Task.Run(() => Fahrstrassen.Ermittle(netz));
        if (!ReferenceEquals(netz, m_streckennetz) || version != netz.Version)
          //return; // Netz hat sich inzwischen geaendert - der naechste Aufbau kommt mit dem Neuzeichnen // 8.8.7-osm.225
        { // 8.8.7-osm.225
          nochmal = true; // der Aufbau beim Neuzeichnen wurde uebersprungen, solange diese Berechnung lief // 8.8.7-osm.225
          return; // 8.8.7-osm.225
        } // 8.8.7-osm.225
        m_fahrstrassen = liste;
        m_fahrstrassenNetz = netz;
        m_fahrstrassenVersion = version;
        BaueFahrstrassenBaum();
        int nichtAufgeloest = liste.Count(f => !f.IstOk);
        m_fahrstrassenStatus.Text = $"{liste.Count} Fahrstraßen" + (nichtAufgeloest > 0 ? $", davon {nichtAufgeloest} nicht auflösbar (grau)" : "");
        Log.Info($"Routegraph: {liste.Count} Fahrstrassen ermittelt, {nichtAufgeloest} nicht aufloesbar");
        m_detailsFenster?.ZeigeFahrstrasse(m_streckennetz, m_fahrstrassen, -1);
      }
      catch (Exception ex)
      {
        LogHelper.LogException(ex, "Fahrstrassen ermitteln fehlgeschlagen");
        m_fahrstrassenStatus.Text = "Fehler beim Ermitteln der Fahrstraßen.";
        nochmal = !ReferenceEquals(netz, m_streckennetz) || version != netz.Version; // 8.8.7-osm.225
      }
      finally
      {
        overlay?.Close();
        m_fahrstrassenLaden = false;
        if (nochmal && !FinderAktiv && m_fahrstrassenPanel.Visibility == Visibility.Visible) // 8.8.7-osm.225
        { // 8.8.7-osm.225
          Log.Info("Routegraph: Netz waehrend der Berechnung geaendert, Fahrstrassenliste wird neu aufgebaut"); // 8.8.7-osm.225
          AktualisiereFahrstrassenListe(); // 8.8.7-osm.225
        } // 8.8.7-osm.225
      }
    }

    private void BaueFahrstrassenBaum()
    {
      string filter = m_fahrstrassenFilter.Text?.Trim() ?? "";
      bool gefiltert = filter.Length > 0;
      m_fahrstrassenBaum.Items.Clear();
      VirtualizingPanel.SetIsVirtualizing(m_fahrstrassenBaum, true);
      TreeViewItem? kopf = null;
      string? aktuelleBst = null;
      for (int i = 0; i < m_fahrstrassen.Count; i++)
      {
        var fs = m_fahrstrassen[i];
        string bst = fs.Betriebsstelle.Length == 0 ? "(ohne Betriebsstelle)" : fs.Betriebsstelle;
        if (gefiltert && bst.IndexOf(filter, StringComparison.CurrentCultureIgnoreCase) < 0
                      && fs.Name.IndexOf(filter, StringComparison.CurrentCultureIgnoreCase) < 0)
          continue;
        if (kopf == null || bst != aktuelleBst)
        {
          kopf = new TreeViewItem { Header = bst, FontWeight = FontWeights.Bold, IsExpanded = gefiltert };
          m_fahrstrassenBaum.Items.Add(kopf);
          aktuelleBst = bst;
        }
        var item = new TreeViewItem { Header = fs.Name, Tag = i, FontWeight = FontWeights.Normal };
        if (!fs.IstOk)
        {
          item.IsEnabled = false;
          item.ToolTip = fs.Fehler;
          ToolTipService.SetShowOnDisabled(item, true);
        }
        else if (fs.Typ.Length > 0)
          item.ToolTip = fs.Typ;
        kopf.Items.Add(item);
      }
    }

    private void FahrstrassenFilter_TextChanged(object sender, TextChangedEventArgs e)
    {
      if (m_fahrstrassenNetz != null)
        BaueFahrstrassenBaum();
    }

    private void FahrstrassenBaum_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
      int index = (m_fahrstrassenBaum.SelectedItem as TreeViewItem)?.Tag is int i ? i : -1;
      if (index >= 0 && !m_fahrstrassen[index].IstOk)
        index = -1;
      m_aktiveFahrstrasse = index;
      WendeFahrstrassenHervorhebungAn();
      m_detailsFenster?.ZeigeFahrstrasse(m_streckennetz, m_fahrstrassen, m_aktiveFahrstrasse);
    }

    private void FahrstrassenBaum_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
      if ((m_fahrstrassenBaum.SelectedItem as TreeViewItem)?.Tag is int)
      {
        ZoomeAufFahrstrasse();
        e.Handled = true;
      }
    }

    private void FahrstrassenBaum_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
      if (e.Key == System.Windows.Input.Key.Enter || e.Key == System.Windows.Input.Key.Return)
      {
        ZoomeAufFahrstrasse();
        e.Handled = true;
      }
    }

    private void WendeFahrstrassenHervorhebungAn()
    {
      if (m_streckeScene == null)
        return;
      if (m_aktiveFahrstrasse < 0 || m_aktiveFahrstrasse >= m_fahrstrassen.Count || !m_fahrstrassen[m_aktiveFahrstrasse].IstOk)
      {
        m_streckeScene.VerbirgFahrstrasse();
        return;
      }
      m_streckeScene.ZeigeFahrstrasse(m_fahrstrassen[m_aktiveFahrstrasse].Pfad, m_streckeView.AktuellerLod());
    }

    private void ZoomeAufFahrstrasse()
    {
      if (m_streckeScene == null || m_aktiveFahrstrasse < 0 || m_aktiveFahrstrasse >= m_fahrstrassen.Count)
        return;
      var fs = m_fahrstrassen[m_aktiveFahrstrasse];
      var bereich = m_streckeScene.BegrenzungFuerPfad(fs.Pfad);
      if (bereich.IsEmpty && fs.Start != null)
        bereich = new Rect(m_streckeScene.PunktInSzene(fs.Start), new Size(0, 0));
      if (bereich.IsEmpty)
        return;
      bereich.Inflate(50, 50);
      m_streckeView.ZeigeBereich(bereich);
      WendeFahrstrassenHervorhebungAn(); // Strichbreite zur neuen Vergroesserung
    }

    private void FahrstrassenDetails_Click(object sender, RoutedEventArgs e)
    {
      if (m_detailsFenster == null)
      {
        m_detailsFenster = new FahrstrassenDetailsFenster { Owner = Window.GetWindow(this) };
        m_detailsFenster.Closed += (s, a) =>
        {
          m_detailsFenster = null;
          m_streckeScene?.SetzeDetailMarker(null, 1.0);
        };
        m_detailsFenster.ElementAusgewaehlt += er =>
          m_streckeScene?.SetzeDetailMarker(er == null ? null : m_streckeScene.PunktInSzene(er), m_streckeView.AktuellerLod());
        m_detailsFenster.ElementDoppelklick += er =>
        {
          if (m_streckeScene == null)
            return;
          var p = m_streckeScene.PunktInSzene(er);
          m_streckeView.ZentriereSofort(p);
          m_streckeScene.SetzeDetailMarker(p, m_streckeView.AktuellerLod());
        };
        m_detailsFenster.WechselZuFahrstrasse += WaehleFahrstrasse;
      }
      if (!FahrstrassenMenuItem.IsChecked)
        FahrstrassenMenuItem.IsChecked = true; // Liste wird gebraucht
      m_detailsFenster.ZeigeFahrstrasse(m_streckennetz, m_fahrstrassen, m_aktiveFahrstrasse);
      m_detailsFenster.Show();
      m_detailsFenster.Activate();
    }

    /** Fahrstrasse in der Seitenleiste auswaehlen (z.B. aus dem Detailfenster). */
    private void WaehleFahrstrasse(int index)
    {
      if (index < 0 || index >= m_fahrstrassen.Count || !m_fahrstrassen[index].IstOk)
        return;
      foreach (TreeViewItem kopf in m_fahrstrassenBaum.Items)
      {
        foreach (TreeViewItem item in kopf.Items)
        {
          if (item.Tag is int i && i == index)
          {
            kopf.IsExpanded = true;
            item.IsSelected = true; // loest SelectedItemChanged aus
            item.BringIntoView();
            return;
          }
        }
      }
      // durch den Filter ausgeblendet: trotzdem hervorheben
      m_aktiveFahrstrasse = index;
      WendeFahrstrassenHervorhebungAn();
      m_detailsFenster?.ZeigeFahrstrasse(m_streckennetz, m_fahrstrassen, m_aktiveFahrstrasse);
    }

    // ------------------------------------------------------------ 8.8.4-osm.67: Stufe 2 aus routegraph2 0.1.22
    // 8.8.4-osm.73: Zwischenspeicher ein-/ausschalten
    private void CacheMenuItem_Changed(object sender, RoutedEventArgs e)
    {
      RoutegraphCache.Aktiv = CacheMenuItem.IsChecked;
      if (isInCtor)
        return;
      RoutegraphHost.Einstellungen.RG_Cache = CacheMenuItem.IsChecked; // 8.8.6-osm.110
      RoutegraphHost.Einstellungen.Save(); // 8.8.6-osm.110
    }

    // 8.8.4-osm.73: Cache-Dateien loeschen
    private void CacheLoeschen_Click(object sender, RoutedEventArgs e)
    {
      var (dateien, bytes) = RoutegraphCache.Groesse();
      if (dateien == 0)
      {
        System.Windows.MessageBox.Show("Der Zwischenspeicher ist leer.", "Zwischenspeicher löschen",
                                       MessageBoxButton.OK, MessageBoxImage.Information);
        return;
      }
      var antwort = System.Windows.MessageBox.Show(
        $"Der Zwischenspeicher enthält {dateien} Streckenmodule ({bytes / (1024.0 * 1024.0):0.0} MB) in\r\n{RoutegraphCache.Verzeichnis}\r\n\r\n" +
        "Löschen? Beim nächsten Erstellen werden alle Streckenmodule neu eingelesen.",
        "Zwischenspeicher löschen", MessageBoxButton.YesNo, MessageBoxImage.Question);
      if (antwort != MessageBoxResult.Yes)
        return;
      RoutegraphCache.Loesche();
    }

    private void BahnsteigeMenuItem_Changed(object sender, RoutedEventArgs e)
    {
      if (isInCtor)
        return;
      RoutegraphHost.Einstellungen.RG_Bahnsteige = BahnsteigeMenuItem.IsChecked; // 8.8.6-osm.110
      RoutegraphHost.Einstellungen.Save(); // 8.8.6-osm.110
      if (!AutomatischNeuZeichnen())
        return;
      NeuZeichnenAnsichtBehalten();
    }

    /** Rechtsklick in die Karte: an Modulgrenzen in der Naehe die Nachbarmodule zum Laden anbieten. */
    private void StreckeView_RechtsKlick(System.Windows.Point viewPos)
    {
      if (m_streckeScene == null)
        return;
      // Trefferzone 15 Bildschirmpunkte, unabhaengig vom Zoom
      var p = m_streckeView.ViewNachSzene(viewPos);
      var p2 = m_streckeView.ViewNachSzene(viewPos + new Vector(15, 15));
      if (p == null || p2 == null)
        return;
      double radius = Math.Max(Math.Abs(p2.Value.X - p.Value.X), Math.Abs(p2.Value.Y - p.Value.Y));
      var grenzen = m_streckeScene.ModulgrenzenInUmgebung(p.Value, radius);
      if (grenzen.Count == 0)
        return;

      // je Nachbarmodul nur ein Eintrag, nach Dateiname sortiert
      var module = grenzen.Select(g => g.NachbarModul).Where(m => !string.IsNullOrEmpty(m))
                          .Distinct(StringComparer.OrdinalIgnoreCase)
                          .OrderBy(m => System.IO.Path.GetFileName(m), StringComparer.OrdinalIgnoreCase).ToList();
      if (module.Count == 0)
        return;
      var menu = new System.Windows.Controls.ContextMenu();
      foreach (var modul in module)
      {
        var item = new System.Windows.Controls.MenuItem { Header = System.IO.Path.GetFileName(modul) + " laden", ToolTip = modul };
        if (m_streckennetz.Contains(modul))
        {
          item.IsEnabled = false;
          item.Header = System.IO.Path.GetFileName(modul) + " (bereits geladen)";
        }
        else
        {
          string pfad = modul;
          item.Click += (s, e) => NachbarmodulLaden(pfad);
        }
        menu.Items.Add(item);
      }
      menu.PlacementTarget = m_streckeView;
      menu.Placement = System.Windows.Controls.Primitives.PlacementMode.MousePoint;
      menu.IsOpen = true;
    }

    private void NachbarmodulLaden(string zusiPfad)
    {
      string? voll = ZusiDaten.Aufloesen(zusiPfad);
      if (voll == null)
      {
        System.Windows.Forms.MessageBox.Show("Das Modul wurde nicht gefunden:\r\n" + zusiPfad, "Nachbarmodul laden");
        return;
      }
      Log.Info("Routegraph: Nachbarmodul laden " + zusiPfad);
      //LoadingWindow.OeffneDateien(ZusiDaten.Verzeichnisse(), new[] { voll }, EigenesStreckennetzFuerAnfuegen(), true, false, delegate (LoadingWindow? loadingWindow) // 8.8.7-osm.225
      LadeStrecken(new[] { voll }, true, false, delegate () // 8.8.7-osm.225
      {
        NeuZeichnenAnsichtBehalten();
      });
      ActionModulAnfuegen.IsEnabled = !m_streckennetz.IsEmpty;
      ActionOrdnerAnfuegen.IsEnabled = !m_streckennetz.IsEmpty;
    }

    /** Liest alle angezeigten Module neu von der Festplatte (z.B. nach Aenderungen im Editor); Ausschnitt und Zoom bleiben. */
    private void Aktualisieren_Click(object sender, RoutedEventArgs e)
    {
      if (m_streckennetz.IsEmpty)
      {
        System.Windows.Forms.MessageBox.Show("Es ist noch kein Routegraph geladen.", "Aktualisieren");
        return;
      }
      var dateien = m_streckennetz.Select(kv => kv.Value.Vollpfad).Where(f => !string.IsNullOrEmpty(f) && System.IO.File.Exists(f)).ToList();
      bool warZusiNetz = s_zusiNetzCache != null && ReferenceEquals(m_streckennetz, s_zusiNetzCache);
      var neu = new Streckennetz();
      Log.Info($"Routegraph: Aktualisieren ({dateien.Count} Module)");
      LoadingWindow.OeffneDateien(ZusiDaten.Verzeichnisse(), dateien, neu, false, false, delegate (LoadingWindow? loadingWindow)
      {
        if (neu.IsEmpty)
          return;
        if (warZusiNetz)
        {
          s_zusiNetzCache = neu;
          s_zusiNetzCacheZeit = DateTime.Now;
        }
        m_streckennetz = neu;
        NeuZeichnenAnsichtBehalten();
      });
    }

    // 8.8.4-osm.14: nur Bahnhoefe (keine Abzw, Bk, Sbk, Signale ...) beschriften
    private void NurBahnhoefeMenuItem_Changed(object sender, RoutedEventArgs e)
    {
      if (isInCtor)
        return;
      RoutegraphHost.Einstellungen.RG_NurBahnhoefe = NurBahnhoefeMenuItem.IsChecked; // 8.8.6-osm.110
      RoutegraphHost.Einstellungen.Save(); // 8.8.6-osm.110
      if (!AutomatischNeuZeichnen())
        return;
      //var tranfsorm = m_streckeView.RenderTransform; // 8.8.4-osm.66
      //var centerPointH = m_streckeView.HorizontalOffset; // 8.8.4-osm.66
      //var centerPointV = m_streckeView.VerticalOffset; // 8.8.4-osm.66
      //AktualisiereDarstellung(); // 8.8.4-osm.66
      //m_streckeView.RenderTransform = tranfsorm; // 8.8.4-osm.66
      //m_streckeView.ScrollToHorizontalOffset(centerPointH); // 8.8.4-osm.66
      //m_streckeView.ScrollToVerticalOffset(centerPointV); // 8.8.4-osm.66
      NeuZeichnenAnsichtBehalten(); // 8.8.4-osm.66 Ausschnitt und Zoom bleiben, Module werden nicht neu gelesen
    }

    // ------------------------------------------------------------ 8.8.4-osm.1: OpenStreetMap-Hintergrund
    private void OsmHintergrundMenuItem_Changed(object sender, RoutedEventArgs e)
    {
      WendeOsmEinstellungAn();
      if (isInCtor)
        return;
      RoutegraphHost.Einstellungen.RG_OsmHintergrund = OsmHintergrundMenuItem.IsChecked; // 8.8.6-osm.110
      RoutegraphHost.Einstellungen.Save(); // 8.8.6-osm.110
    }

    private void OsmDeckkraft_Click(object sender, RoutedEventArgs e)
    {
      if (sender is MenuItem mi && double.TryParse(mi.Tag?.ToString(), System.Globalization.NumberStyles.Float,
                                                     System.Globalization.CultureInfo.InvariantCulture, out double deckkraft))
      {
        SetzeOsmDeckkraftHaken(deckkraft);
        RoutegraphHost.Einstellungen.RG_OsmDeckkraft = deckkraft; // 8.8.6-osm.110
        RoutegraphHost.Einstellungen.Save(); // 8.8.6-osm.110
        WendeOsmEinstellungAn();
      }
    }

    private void SetzeOsmDeckkraftHaken(double deckkraft)
    {
      foreach (var item in OsmDeckkraftMenu.Items.OfType<MenuItem>())
      {
        item.IsChecked = double.TryParse(item.Tag?.ToString(), System.Globalization.NumberStyles.Float,
                                         System.Globalization.CultureInfo.InvariantCulture, out double d)
                         && Math.Abs(d - deckkraft) < 0.01;
      }
    }

    private void WendeOsmEinstellungAn()
    {
      bool aktiv = OsmHintergrundMenuItem.IsChecked;
      m_streckeView.SetzeOsmHintergrund(aktiv, RoutegraphHost.Einstellungen.RG_OsmDeckkraft); // 8.8.6-osm.110
      m_osmAttribution.Visibility = aktiv ? Visibility.Visible : Visibility.Collapsed;
      OsmDeckkraftMenu.IsEnabled = aktiv;
    }

    private void OsmAttribution_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
    {
      try
      {
        Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
      }
      catch (Exception ex)
      {
        Log.Warn("OSM-Copyright-Seite konnte nicht geoeffnet werden", ex);
      }
      e.Handled = true;
    }

    // 8.8.4-osm.5: Signale im ZUSI-Routegraph ein/aus
    private void SignaleImZusiNetzMenuItem_Changed(object sender, RoutedEventArgs e)
    {
      if (isInCtor)
        return;
      RoutegraphHost.Einstellungen.RG_SignaleImZusiNetz = SignaleImZusiNetzMenuItem.IsChecked; // 8.8.6-osm.110
      RoutegraphHost.Einstellungen.Save(); // 8.8.6-osm.110
      // nur neu zeichnen, wenn gerade das ZUSI-Netz angezeigt wird
      if (s_zusiNetzCache != null && ReferenceEquals(m_streckennetz, s_zusiNetzCache))
        GleisfunktionTriggered(sender, e);
    }

    private void Beenden_Click(object sender, RoutedEventArgs e)
    {
      //this.Close();
    }
    private void AboutMenuItem_Click(object sender, RoutedEventArgs e)
    {
      //WPF bekommt es offenbar nicht hin, die MessageBox mit Visuellen Stilen zu zeichnen...
      System.Windows.Forms.MessageBox.Show("Routegraph2n " + System.Reflection.Assembly.GetExecutingAssembly().GetName().Version?.ToString() + "\r\n\r\n" +
        "Routegraph2n kann unter der GNU GENERAL PUBLIC LICENSE Version 3 verwendet werden." + "\r\n\r\n" +
        "Folgende Zusi-Datenverzeichnisse wurden erkannt:\r\n" + string.Join("\r\n", ZusiDaten.Verzeichnisse()) + "\r\n\r\n" + // 8.8.4-osm.65
        "Routegrahp2n verwendet die Bibliothek UTM, die unter der GNU LESSER GENERAL PUBLIC LICENSE Version 3 verwendet werden kann.", "Routegraph2n");
    }

  }

}
