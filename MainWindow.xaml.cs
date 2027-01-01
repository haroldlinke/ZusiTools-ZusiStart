// MainWindow.xaml.cs - Version: 8.8.7-osm.248 (2027-01-01) - Streckenmodule des ausgewaehlten Fahrplans im Hintergrund vorab lesen
// MainWindow.xaml.cs - Version: 8.8.7-osm.246 (2027-01-01) - Abschnitt fahren: Weg im Fahrtenschreiber passend zum Abschnitt
// MainWindow.xaml.cs - Version: 8.8.7-osm.245 (2027-01-01) - Abschnitt fahren: Zug im temporaeren Fahrplan auch hinten kuerzen
// MainWindow.xaml.cs - Version: 8.8.7-osm.241 (2027-01-01) - Zugdateien nur noch fuer den Start ueber die Befehlszeile
// MainWindow.xaml.cs - Version: 8.8.7-osm.236 (2026-12-31) - Fahrt ab Signal: Zug wird schon vor der Fahrplan-Optimierung gekuerzt
// MainWindow.xaml.cs - Version: 8.8.7-osm.233 (2026-12-30) - Fahrt ab Signal: Zug im temporaeren Fahrplan gekuerzt starten
// MainWindow.xaml.cs - Version: 8.8.7-osm.231 (2026-12-30) - Zusi-Datenbank verschluesselt laden, Zugstart nur von deren Seiten (Fund 30)
// MainWindow.xaml.cs - Version: 8.8.7-osm.229 (2026-12-30) - Fehler beim Loeschen der Lieblingszuege melden (Fund 24)
// MainWindow.xaml.cs - Version: 8.8.7-osm.227 (2026-12-30) - Beenden kann angehalten werden, solange Bedingungen nicht gespeichert sind (Fund 25)
// MainWindow.xaml.cs - Version: 8.8.7-osm.223 (2026-12-29) - Lok- und Zugtausch nur bei OK uebernehmen (Issue 84)
// MainWindow.xaml.cs - Version: 8.8.7-osm.221 (2026-12-29) - Neu laden waehrend des Ladens gesperrt; Fensterposition auf mehreren Bildschirmen und bei minimiertem Fenster (Issues 80, 82)
// MainWindow.xaml.cs - Version: 8.8.7-osm.220 (2026-12-29) - Nur eine Schleife fuer Fahrpultdaten, Fehler beim Zugstart melden, Fahrschule beim Schliessen trennen (Issues 78, 79, 91, 92)
// MainWindow.xaml.cs - Version: 8.8.7-osm.218 (2026-12-29) - Fehler abfangen und melden, statt ZusiStart zu beenden (Issue 76)
// MainWindow.xaml.cs - Version: 8.8.7-osm.216 (2026-12-29) - Favoriten gehen nicht mehr verloren (Issue 73)
// MainWindow.xaml.cs - Version: 8.8.7-osm.214 (2026-12-29) - "Abbrechen" bei ausgeschaltetem Zusi-TCP-Server bricht den Zugstart ab (Issue 77)
// MainWindow.xaml.cs - Version: 8.8.7-osm.194 (2026-12-23) - Reiter im Fenster "Information" warten beim Start auf die WebView2-Umgebung
// MainWindow.xaml.cs - Version: 8.8.7-osm.192 (2026-12-23) - "Alle Fenster oeffnen" dockt auch automatisch ausgeblendete Fenster wieder an
// MainWindow.xaml.cs - Version: 8.8.7-osm.190 (2026-12-23) - letztes Layout in AvalonDockLayout.xml; "Alle Fenster oeffnen" ohne doppeltes Suchformular
// MainWindow.xaml.cs - Version: 8.8.7-osm.186 (2026-12-21) - Zugstart waehrend laufender Zusi-Fahrt nur nach Rueckfrage
// MainWindow.xaml.cs - Version: 8.8.6-osm.168 (2026-12-18) - Compiler-Warnungen: doppelte using-Direktiven, unbenutzte Variablen; unbenutzte Felder, ToString-Aufruf im Log
// MainWindow.xaml.cs - Version: 8.8.6-osm.141 (2026-12-16) - Live-Daten an den Fahrtenschreiber (ZusiLiveDaten) weiterreichen
// MainWindow.xaml.cs - Version: 8.8.6-osm.134 (2026-12-15) - nach der Zugfahrt die vorher aktiven Reiter wieder auswaehlen
// MainWindow.xaml.cs - Version: 8.8.6-osm.131 (2026-12-15) - nur noch ein Fenster-Layout: Speichern unter/Laden von, Verhalten bei Zugfahrt, aktuelles Layout automatisch speichern
// MainWindow.xaml.cs - Version: 8.8.6-osm.125 (2026-12-10) - Reiter ZusiMeter/ZusiMeterApp springen beim Anklicken nicht heraus (MainWindow.ReiterSchutz.cs)
// MainWindow.xaml.cs - Version: 8.8.6-osm.124 (2026-12-10) - Startoption "ZusiMeter starten" oeffnet das eingebaute ZusiMeter in einem eigenen Fenster statt ZusiMeter.exe
// MainWindow.xaml.cs - Version: 8.8.6-osm.119 (2026-12-09) - Hintergrundbild beim Start entfaellt
// MainWindow.xaml.cs - Version: 8.8.6-osm.116 (2026-12-09) - AvalonDock 5: Namespace AvalonDock.Serializer.Xml
// MainWindow.xaml.cs - Version: 8.8.6-osm.109 (2026-12-08) - ZusiKlassenLib 8.1.0 (NuGet) statt eigenem Ordner ZusiKlassenlib2
// MainWindow.xaml.cs - Version: 8.8.6-osm.105 (2026-12-06) - Zugauswahl beim Wechsel des Fenster-Layouts nicht zuruecksetzen
// MainWindow.xaml.cs - Version: 8.8.6-osm.104 (2026-12-06) - beim Beenden nach ungespeichertem Layout im Reiter "ZusiMeterApp" fragen
// MainWindow.xaml.cs - Version: 8.8.6-osm.103 (2026-12-06) - "Alle Fenster öffnen" holt auch den Reiter "ZusiMeter" zurueck
// MainWindow.xaml.cs - Version: 8.8.4-osm.86 (2026-12-01) - "Alle Fenster öffnen" holt auch einen geschlossenen/abgedockten Routegraph zurueck
// MainWindow.xaml.cs - Version: 8.8.4-osm.81 (2026-12-01) - kein automatischer Fahrplan-Routegraph, wenn "Routegraph für einzelnen Fahrplan" aus ist
// MainWindow.xaml.cs - Version: 8.8.4-osm.80 (2026-12-01) - nach dem Laden der Zuege den Routegraph des gesamten Netzes vorladen (Option)
// MainWindow.xaml.cs - Version: 8.8.4-osm.71 (2026-11-28) - Favoriten: "Zug direkt übernehmen" setzt den gewaehlten Favoriten als ausgewaehlten Zug
// MainWindow.xaml.cs - Version: 8.8.4-osm.54 (2026-11-27) - Log zeigt die Build-Version
// MainWindow.xaml.cs - Version: 8.8.4-osm.51 (2026-11-27) - Fahrplanwechsel: Routegraph wird auf den Fahrplan-Mittelpunkt positioniert (wie Tracking)
// MainWindow.xaml.cs - Version: 8.8.4-osm.50 (2026-11-27) - Routegraph uebernimmt beim Fahrplanwechsel wieder den Fahrplan (AvalonDock statt InfoTabControl); Startort im Tracking ebenso
// MainWindow.xaml.cs - Version: 8.8.4-osm.38 (2026-11-26) - Suchformular: Ollama erst beim Aufklappen von "Mit KI ausfuellen" pruefen; Formular-Logik in MainWindow.Zugsuche.cs
// MainWindow.xaml.cs - Version: 8.8.4-osm.35 (2026-11-26) - KI-Zugsuche: Statuszeile Ollama, Hilfe-Fenster, Beispiele, Enter startet die Suche
// MainWindow.xaml.cs - Version: 8.8.4-osm.34 (2026-11-26) - Liste nach Jahr: 1-3 Spalten je nach Platz
// MainWindow.xaml.cs - Version: 8.8.4-osm.33 (2026-11-26) - Fahrplan-Buttons einheitlich so breit wie der breiteste
// MainWindow.xaml.cs - Version: 8.8.4-osm.32 (2026-11-26) - Fahrplan-Buttons stapelten sich manchmal: Panel/GroupStyle robust umschalten, nach jedem Neufuellen anwenden
// MainWindow.xaml.cs - Version: 8.8.4-osm.31 (2026-11-26) - Fahrplan-Buttons nach Namen sortiert (Liste weiter nach Jahr)
// MainWindow.xaml.cs - Version: 8.8.4-osm.24 (2026-11-25) - Lokliste wird im Hintergrund erstellt
// MainWindow.xaml.cs - Version: 8.8.4-osm.23 (2026-11-25) - Kompilierfehler CS0104 (File mehrdeutig) behoben
// MainWindow.xaml.cs - Version: 8.8.4-osm.22 (2026-11-25) - Favoriten: Gruppen (Kontextmenue, Dialog, auf-/zuklappbar), Filter
// MainWindow.xaml.cs - Version: 8.8.4-osm.21 (2026-11-25) - Mausrad in der Lokliste weiterreichen; Favoriten-Startbutton eindeutig beschriftet; Lok per Rechtsklick zur Loktauschliste
// MainWindow.xaml.cs - Version: 8.8.4-osm.16 (2026-11-25) - Anwendung beim Schliessen des Hauptfensters sicher beenden; Fahrplan-Buttons nach Jahr sortiert
// MainWindow.xaml.cs - Version: 8.8.4-osm.15 (2026-11-25) - Fahrplaene wahlweise als Liste nach Jahr (Schalter, gespeichert)
// MainWindow.xaml.cs - Version: 8.8.4-osm.9 (2026-11-24) - UpdateRouteGraph2 nur bei Option RG_AutoErzeugen
using AvalonDock;
using AvalonDock.Layout;
//using AvalonDock.Layout.Serialization; // 8.8.6-osm.116
using AvalonDock.Serializer.Xml; // 8.8.6-osm.116
using CommunityToolkit.Mvvm.Input;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsPresentation;
using log4net;
using Microsoft.AspNetCore.Builder;
using Microsoft.VisualBasic.Logging;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Win32;
using Sovoma;
using Sovoma.ControlsKit;
using Sovoma.WPF;
using System;
using System.Collections.Concurrent;
using System.ComponentModel;
//using System.ComponentModel; // 8.8.6-osm.168 doppelt
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
//using System.IO; // 8.8.6-osm.168 doppelt
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
//using System.Windows.Forms;


//using System.Windows.Forms;

//using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Xml;
using System.Xml.Linq;
using Xceed.Wpf.Toolkit.Primitives;
using Z8Routegraph2n;
using ZusiBuchfahrplanlib;
using ZusiCLIProject.Routegraph2;
using ZusiCLIProject.Zusi3Fahrschule2;
using ZusiDisplayLib;
using ZusiFahrpultLib;
using ZusiKlassenLib; // 8.8.6-osm.109
using ZusiKlassenLib.Buchfahrplan; // 8.8.6-osm.109
using ZusiKlassenLib.Cab; // 8.8.6-osm.109
using ZusiKlassenLib.Common; // 8.8.6-osm.109
using ZusiKlassenLib.Fahrplan; // 8.8.6-osm.109
using ZusiKlassenLib.TimeTable; // 8.8.6-osm.109
using ZusiMeterGaugesLib;
using ZusiMeterGaugesLib.Gauges;
using ZusiMeterGaugesLib.Interfaces;
using ZusiStart.About;
using ZusiStart.Connection;
using ZusiStart.Controls;
using ZusiStart.CreatePictures;
using ZusiStart.Data;
using ZusiStart.Dialogs;
using ZusiStart.Miscellaneous;
using ZusiStart.ViewModels;
using static GMap.NET.Entity.OpenStreetMapGraphHopperGeocodeEntity;
using static Microsoft.WindowsAPICodePack.Shell.PropertySystem.SystemProperties.System;
using static System.Net.Mime.MediaTypeNames;

//using System.Windows.Forms;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
//using System.Windows.Forms;
//using System.Windows.Forms;
//using System.Windows.Forms;


namespace ZusiStart
{
  /// <summary>
  /// Interaktionslogik für MainWindow.xaml
  /// </summary>
  /// 

  public class TabContentTemplateSelector : DataTemplateSelector
  {
    private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    public DataTemplate WebViewTemplate { get; set; }
    public DataTemplate TrackingTemplate { get; set; }
    public DataTemplate RouteGraphTemplate { get; set; }
    public DataTemplate BildfahrplanTemplate { get; set; }
    public DataTemplate ImageTemplate { get; set; }
    public DataTemplate ListTemplate { get; set; }

    public override DataTemplate SelectTemplate(object item, DependencyObject container)
    {
      var tab = item as TabViewModel;
      _log.Debug($"Selecting template for tab: {tab?.Title}");
      if (tab == null) return base.SelectTemplate(item, container);
      if (tab.Title == DataManager.Instance.tab_title_favorites) return ListTemplate;
      if (tab.IsIntro) return TrackingTemplate;
      if (tab.IsImageTab) return ImageTemplate;
      if (tab.Title == DataManager.Instance.tab_title_routegraph || tab.Title == DataManager.Instance.tab_title_routegraph) return RouteGraphTemplate;
      if (tab.Title == DataManager.Instance.tab_title_bildfahrplan || tab.Title == DataManager.Instance.tab_title_bildfahrplan) return BildfahrplanTemplate;
      return WebViewTemplate;
    }
  }

  public partial class MainWindow : System.Windows.Window, IDisposable
  {
    #region private fields

    private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    public static string _url_zusi_strecken_karte = "https://www.zusi-sk.eu/#10.5/50.96983/6/";
    //public static string _url_zusi_datenbank = "http://zusidatenbank.de/?zusistart"; // 8.8.7-osm.231
    public static string _url_zusi_datenbank = ZusiDatenbank.Startseite; // 8.8.7-osm.231
    private static string _zusibildfahrplan_mode = "FPL";


    //private readonly HttpMiniServer _miniServer = new();
    private DataLoaderWindow _dataLoaderWindow;
    //private WebView_Window _webViewWindow_ZDB;
    //private WebView_Window _webViewWindow_ZSK;
    //private readonly Simulator _simulator = new Simulator();
    private readonly Fahrpult _fahrpult = new();
    //private int _activetab = 1; // 8.8.6-osm.168
    private GMapMarker marker;
    //private OverlayWindow overlay;
    private readonly ConcurrentQueue<EventArgs> _dataQueue = new ConcurrentQueue<EventArgs>();
    private readonly AutoResetEvent _dataWakeUp = new AutoResetEvent(false);
    //private readonly bool _dataCancellation = false; // 8.8.7-osm.220
    private volatile bool _dataCancellation = false; // 8.8.7-osm.220
    private bool _dataProcessorLaeuft = false; // 8.8.7-osm.220
    private string _dataLetzterFehler = ""; // 8.8.7-osm.220

    //UTM Daten
    int _utmX = 0;
    int _utmY = 0;
    int _zone = 0;
    char _zoneField = ' ';
    string _zone2 = "";
    int _xkoordinate = 0;
    int _ykoordinate = 0;
    double _drehwinkel_z = 0;
    string _zugDatei = "";

    //TabViewModel _oeril_sk_tab; // 8.8.6-osm.168

    public static CoreWebView2Environment SharedEnvironment;
    private System.Threading.Tasks.Task? m_webViewUmgebungBereit; // 8.8.7-osm.194

    public static readonly RoutedUICommand CommandAbout = new RoutedUICommand("Über _ZusiStart", nameof(CommandAbout), typeof(MainWindow));
    public static readonly RoutedUICommand CommandHelp = new RoutedUICommand("_Dokumentation", nameof(CommandHelp), typeof(MainWindow));
    public static readonly RoutedUICommand CommandExtDocu = new RoutedUICommand("Dokumentation mit _externem Programm öffnen", nameof(CommandExtDocu), typeof(MainWindow));
    public static readonly RoutedUICommand CommandOptions = new RoutedUICommand("Programmeinstellungen", nameof(CommandOptions), typeof(MainWindow));
    public static readonly RoutedUICommand CommandQuit = new RoutedUICommand("Beenden", nameof(CommandQuit), typeof(MainWindow));
    public static readonly RoutedUICommand CommandCreatePictures = new RoutedUICommand("Erzeuge alle Fahrzeugbilder neu", nameof(CommandCreatePictures), typeof(MainWindow));
    public static readonly RoutedUICommand UndoReplLocoCommand = new("_Rückgängig Loktausch", "UndoReplLocoCommand", typeof(MainWindow),
        new InputGestureCollection(new InputGesture[] { new KeyGesture(Key.Z, ModifierKeys.Control) }));
    public static readonly RoutedUICommand ReplaceLocoCommand = new("_Lok tauschen", "ReplaceLocoCommand", typeof(MainWindow),
      new InputGestureCollection(new InputGesture[] { new KeyGesture(Key.F5) }));
    public static readonly RoutedUICommand ManageReplLocosCommand = new("_Austauschloks verwalten...", "ManageReplLocosCommand", typeof(MainWindow),
      new InputGestureCollection(new InputGesture[] { new KeyGesture(Key.F6) }));
    public static readonly RoutedUICommand SaveRevisedTrainCommand = new RoutedUICommand("_Zugänderung permanent speichern", "SaveRevisedTrainCommand", typeof(MainWindow));
    public static readonly RoutedUICommand UndoRevisedTrainCommand = new RoutedUICommand("_permanente Zugänderung rückgängig machen (nach Neustart)", "UndoRevisedTrainCommand", typeof(MainWindow));
    public static readonly RoutedUICommand CommandSaveLayout_A = new RoutedUICommand("Layout A speichern", nameof(CommandSaveLayout_A), typeof(MainWindow));
    public static readonly RoutedUICommand CommandLayoutSpeichernUnter = new RoutedUICommand("Layout speichern unter ...", nameof(CommandLayoutSpeichernUnter), typeof(MainWindow)); // 8.8.6-osm.131
    public static readonly RoutedUICommand CommandLayoutLadenVon = new RoutedUICommand("Layout laden von ...", nameof(CommandLayoutLadenVon), typeof(MainWindow)); // 8.8.6-osm.131
    public static readonly RoutedUICommand CommandSaveLayout_B = new RoutedUICommand("Layout B speichern", nameof(CommandSaveLayout_B), typeof(MainWindow));
    public static readonly RoutedUICommand CommandLoadLayout_A = new RoutedUICommand("Layout A laden", nameof(CommandLoadLayout_A), typeof(MainWindow));
    public static readonly RoutedUICommand CommandLoadLayout_B = new RoutedUICommand("Layout B laden", nameof(CommandLoadLayout_B), typeof(MainWindow));
    //public static readonly RoutedUICommand CommandLoadLayout_Standard_A = new RoutedUICommand("Standard Layout A laden", nameof(CommandLoadLayout_Standard_A), typeof(MainWindow)); // 8.8.6-osm.131
    public static readonly RoutedUICommand CommandLoadLayout_Standard_A = new RoutedUICommand("Standardlayout laden", nameof(CommandLoadLayout_Standard_A), typeof(MainWindow)); // 8.8.6-osm.131
    public static readonly RoutedUICommand CommandLoadLayout_Standard_B = new RoutedUICommand("Standard Layout B laden", nameof(CommandLoadLayout_Standard_B), typeof(MainWindow));
    public static readonly RoutedUICommand CommandLayout_Showall = new RoutedUICommand("Alle Fenster öffnen", nameof(CommandLayout_Showall), typeof(MainWindow));

    //public ICommand TTcopyPathCommand { get; }
    #endregion

    #region dependency properties

    //---------------------------------------------------------------------
    public static readonly DependencyProperty FrictionSettingsPopupVisibleProperty = DependencyProperty.Register(
        "FrictionSettingsPopupVisible",
        typeof(bool),
        typeof(MainWindow),
        new PropertyMetadata(false));
    public bool FrictionSettingsPopupVisible
    {
      get => (bool)GetValue(FrictionSettingsPopupVisibleProperty);
      set => SetValue(FrictionSettingsPopupVisibleProperty, value);
    }

    //---------------------------------------------------------------------
    private static readonly DependencyPropertyKey _mainBorderVisibilityKey = DependencyProperty.RegisterReadOnly(
      "MainBorderVisibility",
      typeof(Visibility),
      typeof(MainWindow),
      new PropertyMetadata(Visibility.Collapsed));
    public static readonly DependencyProperty MainBorderVisibilityProperty = _mainBorderVisibilityKey.DependencyProperty;
    public Visibility MainBorderVisibility
    {
      get => (Visibility)GetValue(MainBorderVisibilityProperty);
      private set => SetValue(_mainBorderVisibilityKey, value);
    }

    //---------------------------------------------------------------------
    private static readonly DependencyPropertyKey _mainWebBorderVisibilityKey = DependencyProperty.RegisterReadOnly(
      "MainWebBorderVisibility",
      typeof(Visibility),
      typeof(MainWindow),
      new PropertyMetadata(Visibility.Collapsed));
    public static readonly DependencyProperty MainWebBorderVisibilityProperty = _mainWebBorderVisibilityKey.DependencyProperty;
    public Visibility MainWebBorderVisibility
    {
      get => (Visibility)GetValue(MainWebBorderVisibilityProperty);
      private set => SetValue(_mainWebBorderVisibilityKey, value);
    }

    //---------------------------------------------------------------------
    private static readonly DependencyPropertyKey _recentTrainsBorderVisibilityKey = DependencyProperty.RegisterReadOnly(
      "RecentTrainsBorderVisibility",
      typeof(Visibility),
      typeof(MainWindow),
      new PropertyMetadata(Visibility.Collapsed));
    public static readonly DependencyProperty RecentTrainsBorderVisibilityProperty = _recentTrainsBorderVisibilityKey.DependencyProperty;
    public Visibility RecentTrainsBorderVisibility
    {
      get => (Visibility)GetValue(RecentTrainsBorderVisibilityProperty);
      private set => SetValue(_recentTrainsBorderVisibilityKey, value);
    }

    //---------------------------------------------------------------------
    private static readonly DependencyPropertyKey _searchBorderVisibilityKey = DependencyProperty.RegisterReadOnly(
      "SearchBorderVisibility",
      typeof(Visibility),
      typeof(MainWindow),
      new PropertyMetadata(Visibility.Collapsed));
    public static readonly DependencyProperty SearchBorderVisibilityProperty = _searchBorderVisibilityKey.DependencyProperty;
    public Visibility SearchBorderVisibility
    {
      get => (Visibility)GetValue(SearchBorderVisibilityProperty);
      private set => SetValue(_searchBorderVisibilityKey, value);
    }

    //---------------------------------------------------------------------
    private static readonly DependencyPropertyKey _statusBarVisibilityKey = DependencyProperty.RegisterReadOnly(
      "StatusBarVisibility",
      typeof(Visibility),
      typeof(MainWindow),
      new PropertyMetadata(Visibility.Collapsed));
    public static readonly DependencyProperty StatusBarVisibilityProperty = _statusBarVisibilityKey.DependencyProperty;
    public Visibility StatusBarVisibility
    {
      get => (Visibility)GetValue(StatusBarVisibilityProperty);
      private set => SetValue(_statusBarVisibilityKey, value);
    }

    //---------------------------------------------------------------------
    private static readonly DependencyPropertyKey _versionVisibilityKey = DependencyProperty.RegisterReadOnly(
      "VersionVisibility",
      typeof(Visibility),
      typeof(MainWindow),
      new PropertyMetadata(Visibility.Collapsed));
    public static readonly DependencyProperty VersionVisibilityProperty = _versionVisibilityKey.DependencyProperty;
    public Visibility VersionVisibility
    {
      get => (Visibility)GetValue(VersionVisibilityProperty);
      private set => SetValue(_versionVisibilityKey, value);
    }



    //---------------------------------------------------------------------
    public static readonly DependencyPropertyKey _zskButtonVisibilityKey = DependencyProperty.RegisterReadOnly(
      "ZSKButtonVisibility",
      typeof(Visibility),
      typeof(MainWindow),
      new PropertyMetadata(Visibility.Collapsed));
    public static readonly DependencyProperty ZSKButtonVisibilityProperty = _zskButtonVisibilityKey.DependencyProperty;
    public Visibility ZSKButtonVisibility
    {
      get => (Visibility)GetValue(ZSKButtonVisibilityProperty);
      set => SetValue(_zskButtonVisibilityKey, value);
    }

    //---------------------------------------------------------------------
    public static readonly DependencyPropertyKey _zdbButtonVisibilityKey = DependencyProperty.RegisterReadOnly(
      "ZDBButtonVisibility",
      typeof(Visibility),
      typeof(MainWindow),
      new PropertyMetadata(Visibility.Collapsed));
    public static readonly DependencyProperty ZDBButtonVisibilityProperty = _zdbButtonVisibilityKey.DependencyProperty;
    public Visibility ZDBButtonVisibility
    {
      get => (Visibility)GetValue(ZDBButtonVisibilityProperty);
      set => SetValue(_zdbButtonVisibilityKey, value);
    }

    //---------------------------------------------------------------------
    public static readonly DependencyPropertyKey _bfpButtonVisibilityKey = DependencyProperty.RegisterReadOnly(
      "BfpButtonVisibility",
      typeof(Visibility),
      typeof(MainWindow),
      new PropertyMetadata(Visibility.Collapsed));
    public static readonly DependencyProperty BfpButtonVisibilityProperty = _bfpButtonVisibilityKey.DependencyProperty;
    public Visibility BfpButtonVisibility
    {
      get => (Visibility)GetValue(BfpButtonVisibilityProperty);
      set => SetValue(_bfpButtonVisibilityKey, value);
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty EditCommentButtonTextProperty =
    DependencyProperty.Register(
      nameof(EditCommentButtonText),
      typeof(string),
      typeof(MainWindow),
      new PropertyMetadata("Kommentar bearbeiten"));

    public string EditCommentButtonText
    {
      get => (string)GetValue(EditCommentButtonTextProperty);
      set => SetValue(EditCommentButtonTextProperty, value);
    }

    #endregion

    #region commands

    public static readonly RoutedUICommand MinimizeCommand = new("", "MinimizeCommand", typeof(MainWindow));
    public static readonly RoutedUICommand ExitGameCommand = new("ZusiStart beenden", "ExitGameCommand", typeof(MainWindow));
    public static readonly RoutedUICommand StartTrainCommand = new("Ausgewählten Zug fahren", "StartTrainCommand", typeof(MainWindow), new InputGestureCollection(new InputGesture[] { new KeyGesture(Key.F5, ModifierKeys.Alt) }));
    //public static readonly RoutedUICommand StartFavTrainCommand = new("Ausgewählten Zug fahren", "StartFavTrainCommand", typeof(MainWindow)); // 8.8.4-osm.21
    public static readonly RoutedUICommand StartFavTrainCommand = new("Markierten Favoriten fahren", "StartFavTrainCommand", typeof(MainWindow)); // 8.8.4-osm.21: eindeutig vom Start unten unterscheidbar
    public static readonly RoutedUICommand TimeTablesPageCommand = new("Fahrplanauswahl", "TimeTablesPageCommand", typeof(MainWindow));
    public static readonly RoutedUICommand SearchPageCommand = new("Zug suchen", "SearchPageCommand", typeof(MainWindow));
    public static readonly RoutedUICommand FavoriteTrainsPageCommand = new("Zug Favoriten", "FavoriteTrainsPageCommand", typeof(MainWindow));
    public static readonly RoutedUICommand AddFavoriteTrainCommand = new("Zug hinzufügen", "AddFavoriteTrainCommand", typeof(MainWindow));
    public static readonly RoutedUICommand EditFavoriteCommentCommand = new("Kommentar bearbeiten", "EditFavoriteCommentCommand", typeof(MainWindow));
    public static readonly RoutedUICommand DelFavoriteTrainCommand = new("Zug löschen", "DelFavoriteTrainCommand", typeof(MainWindow));
    public static readonly RoutedUICommand SearchTrainCommand = new("Zug suchen", "SearchTrainCommand", typeof(MainWindow));
    public static readonly RoutedUICommand AnalyseKICommand = new("KI analysieren", "AnalyseKICommand", typeof(MainWindow));
    public static readonly RoutedUICommand SearchKICommand = new("Mit KI suchen", "SearchKICommand", typeof(MainWindow));
    public static readonly RoutedUICommand SearchBRCommand = new("Baureihe suchen", "SearchBRCommand", typeof(MainWindow));
    public static readonly RoutedUICommand SearchTrainZusiDBCommand = new("ZUSI Datenbank", "SearchTrainZusiDBCommand", typeof(MainWindow));
    public static readonly RoutedUICommand SearchTrainZusiSKCommand = new("ZUSI Streckenkarte", "SearchTrainZusiSKCommand", typeof(MainWindow));
    public static readonly RoutedUICommand ZSK_PositionOverlayCommand = new("Fadenkreuz Positionieren", "ZSK_PositionOverlayCommand", typeof(MainWindow));
    public static readonly RoutedUICommand ZSK_FadenkreuzActiveCommand = new("Fadenkreuz anzeigen", "ZSK_FadenkreuzActiveCommand", typeof(MainWindow));
    public static readonly RoutedUICommand ZSK_FindStationCommand = new("Fadenkreuz Positionieren", "ZSK_FindStationCommand", typeof(MainWindow));
    public static readonly RoutedUICommand TrackTrainCommand = new("Zug tracken", "TrackTrainCommand", typeof(MainWindow));
    public static readonly RoutedUICommand ZusiBildFahrplanCommand = new("ZUSI Bildfahrplan", "ZusiBildFahrplanCommand", typeof(MainWindow));
    public static readonly RoutedUICommand SearchBuchfahrplanCommand = new("Buchfahrplan", "SearchBuchfahrplanCommand", typeof(MainWindow));
    public static readonly RoutedUICommand CreateVehicleListCommand = new("Zug suchen", "CreateVehicleListCommand", typeof(MainWindow));
    public static readonly RoutedUICommand FilterRefreshCommand = new("Züge filtern", "FilterRefreshCommand", typeof(MainWindow));
    public static readonly RoutedUICommand FilterFplRefreshCommand = new("Fahrpläne suchen", "FilterRefreshCommand", typeof(MainWindow));
    public static readonly RoutedUICommand FilterResetCommand = new("Zurücksetzen", "FilterResetCommand", typeof(MainWindow));
    public static readonly RoutedUICommand TrainStartSettingsCommand = new("Start-Optionen", "TrainStartSettingsCommand", typeof(MainWindow));
    public static readonly RoutedUICommand ResetViewCommand = new("Ansicht zurücksetzen", "ResetViewCommand", typeof(MainWindow));
    public static readonly RoutedUICommand ReloadCommand = new("Fahrpläne neu laden", "ReloadCommand", typeof(MainWindow));

    public static readonly RoutedUICommand FrictionSettingsCommand = new("Gleisbedingungen", "FrictionSettingsCommand", typeof(MainWindow));
    public static readonly RoutedUICommand StartFahrschuleCommand = new("Fahrschule", "StartFahrschuleCommand", typeof(MainWindow));
    //--
    public static readonly RoutedUICommand ResetDataCommand = new("ResetData", "ResetDataCommand", typeof(MainWindow), new InputGestureCollection(new KeyGesture[] { new KeyGesture(Key.F12) }));
    public static readonly RoutedUICommand UndoReplTrainCommand = new("_Rückgängig Zugtausch", "UndoReplTrainCommand", typeof(MainWindow),
         new InputGestureCollection(new InputGesture[] { new KeyGesture(Key.F8, ModifierKeys.Alt) }));
    public static readonly RoutedUICommand ReplaceTrainCommand = new("_Zug tauschen", "ReplaceTrainCommand", typeof(MainWindow),
      new InputGestureCollection(new InputGesture[] { new KeyGesture(Key.F7, ModifierKeys.Alt) }));
    public static readonly RoutedUICommand ManageReplTrainsCommand = new("_Austauschzüge auswählen/verwalten", "ManageReplTrainsCommand", typeof(MainWindow),
      new InputGestureCollection(new InputGesture[] { new KeyGesture(Key.F6, ModifierKeys.Alt) }));

    #endregion

    private void UpdateCommandTexts()
    {
      _log.Debug("Updating command texts for localization");
      AddFavoriteTrainCommand.Text = LocalizationManager.Translate("Zug hinzufügen");

      DelFavoriteTrainCommand.Text = LocalizationManager.Translate("Zug löschen");
      EditFavoriteCommentCommand.Text = LocalizationManager.Translate("Kommentar bearbeiten");
      ExitGameCommand.Text = LocalizationManager.Translate("ZusiStart beenden");
      if (DataManager.Instance.options != null)
      {

        if (DataManager.Instance.options.RemoteZusi)
        {
          StartTrainCommand.Text = LocalizationManager.Translate("Remote Zug monitoren");
          BtnStartTrain.Content = StartTrainCommand.Text;
        }
        else
        {
          StartTrainCommand.Text = LocalizationManager.Translate("Ausgewählten Zug fahren");
          BtnStartTrain.Content = StartTrainCommand.Text;
        }
      }
      StartFavTrainCommand.Text = LocalizationManager.Translate("Markierten Favoriten fahren"); // 8.8.4-osm.21: war "Ausgewählten Zug fahren"
      FilterRefreshCommand.Text = LocalizationManager.Translate("Züge filtern");
      //BtnFilterRefresh.Content = FilterRefreshCommand.Text; 
      //FilterFplRefreshCommand.Text = LocalizationManager.Translate("Fahrpläne suchen");
      //BtnFilterFplRefresh.Content = FilterFplRefreshCommand.Text;
      FilterResetCommand.Text = LocalizationManager.Translate("Zurücksetzen");
      //BtnFilterReset.Content = FilterResetCommand.Text;
      TrainStartSettingsCommand.Text = LocalizationManager.Translate("Start-Optionen");
      ResetViewCommand.Text = LocalizationManager.Translate("Ansicht zurücksetzen");
      ReloadCommand.Text = LocalizationManager.Translate("Fahrpläne neu laden");
      BtnTrainStartSettings.Content = TrainStartSettingsCommand.Text;
      FrictionSettingsCommand.Text = LocalizationManager.Translate("Gleisbedingungen");
      frictionSettingsButton.Content = FrictionSettingsCommand.Text;
      StartFahrschuleCommand.Text = LocalizationManager.Translate("Fahrschule");
      BtnStartFahrschule.Content = StartFahrschuleCommand.Text;

      UndoReplTrainCommand.Text = LocalizationManager.Translate("_Rückgängig Zugtausch");
      ReplaceTrainCommand.Text = LocalizationManager.Translate("_Zug tauschen");
      ManageReplTrainsCommand.Text = LocalizationManager.Translate("_Austauschzüge auswählen/verwalten");
      CommandOptions.Text = LocalizationManager.Translate("Programmeinstellungen");
      CommandQuit.Text = LocalizationManager.Translate("Beenden");
      CommandCreatePictures.Text = LocalizationManager.Translate("Erzeuge alle Fahrzeugbilder neu");
      MenuItemOptions.Header = CommandOptions.Text;
      MenuItemQuit.Header = CommandQuit.Text;
      //MenuItemCreatePictures.Header = CommandCreatePictures.Text;
      TrainStartSettings.Header = TrainStartSettingsCommand.Text;
      CommandSaveLayout_A.Text = LocalizationManager.Translate("Layout A speichern");
      CommandSaveLayout_B.Text = LocalizationManager.Translate("Layout B speichern");
      CommandLoadLayout_A.Text = LocalizationManager.Translate("Layout A laden");
      CommandLoadLayout_B.Text = LocalizationManager.Translate("Layout B laden");
      //CommandLoadLayout_Standard_A.Text = LocalizationManager.Translate("Standard Layout A laden"); // 8.8.6-osm.131
      CommandLoadLayout_Standard_A.Text = LocalizationManager.Translate("Standardlayout laden"); // 8.8.6-osm.131
      CommandLayoutSpeichernUnter.Text = LocalizationManager.Translate("Layout speichern unter ..."); // 8.8.6-osm.131
      CommandLayoutLadenVon.Text = LocalizationManager.Translate("Layout laden von ..."); // 8.8.6-osm.131
      CommandLoadLayout_Standard_B.Text = LocalizationManager.Translate("Standard Layout B laden");

      EditCommentButtonText = LocalizationManager.Translate("Kommentar bearbeiten");


      //ZSK_PositionOverlayCommand = new("Fadenkreuz Positionieren", "ZSK_PositionOverlayCommand", typeof(MainWindow));
      //ZSK_FadenkreuzActiveCommand = new("Fadenkreuz anzeigen", "ZSK_FadenkreuzActiveCommand", typeof(MainWindow));
      //ZSK_FindStationCommand = new("Fadenkreuz Positionieren", "ZSK_FindStationCommand", typeof(MainWindow));
      //TrackTrainCommand = new("Zug tracken", "TrackTrainCommand", typeof(MainWindow));
      //ZusiBildFahrplanCommand = new("ZUSI Bildfahrplan", "ZusiBildFahrplanCommand", typeof(MainWindow));
      //SearchBuchfahrplanCommand = new("Buchfahrplan", "SearchBuchfahrplanCommand", typeof(MainWindow));
      //CreateVehicleListCommand = new("Zug suchen", "CreateVehicleListCommand", typeof(MainWindow));
    }


    //private async void InitializeWebViewEnvironment() // 8.8.7-osm.194
    private async System.Threading.Tasks.Task InitializeWebViewEnvironment() // 8.8.7-osm.194
    {
      _log.Debug("Initializing WebView2 environment");
      try
      {
        string userDataFolder = System.IO.Path.Combine(
          Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
          "ZusiStart", "WebView2");

        SharedEnvironment = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
      }
      catch (Exception ex)
      {
        _log.Error("Fehler bei der Initialisierung der WebView2-Umgebung: " + ex.Message);
        MessageBox.Show(LocalizationManager.Translate("WebView2 konnte nicht initialisiert werden."), LocalizationManager.Translate("Fehler"), MessageBoxButton.OK, MessageBoxImage.Error);
      }
    }

    private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
    {
      _log.Debug($"Hyperlink clicked: {e.Uri.AbsoluteUri}");
      try
      {
        Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
      }
      catch (Exception ex)
      {
        MessageBox.Show($"Unable to open link: {ex.Message}");
      }
      e.Handled = true;
    }

    private async void TabControl_SelectionChanged2(object sender, SelectionChangedEventArgs e)
    {
      _log.Debug("Tab selection changed");
      try // async void: ein Fehler hier wuerde sonst ZusiStart beenden // 8.8.7-osm.218
      { // 8.8.7-osm.218
      foreach (var item in e.AddedItems)
      {
        var tabItem = (sender as TabControl)?.ItemContainerGenerator.ContainerFromItem(item) as TabItem;

        if (tabItem != null)
        {

          TabViewModel tvm = tabItem.Header as TabViewModel;
          _log.Debug($"Selected tab: {tvm?.Title}");
          // Programmstart: auf die gemeinsame WebView2-Umgebung warten; wurde inzwischen ein anderer Reiter gewaehlt
          // (aus dem gespeicherten Layout), laedt dieser hier erst, wenn er geoeffnet wird
          if (SharedEnvironment == null && m_webViewUmgebungBereit != null) // 8.8.7-osm.194
          { // 8.8.7-osm.194
            await m_webViewUmgebungBereit; // 8.8.7-osm.194
            if (!ReferenceEquals(InfoTabControl.SelectedItem, tvm)) continue; // 8.8.7-osm.194
          } // 8.8.7-osm.194
          if (!tvm.IsInitialised)
          {

            await tvm.InitializeWebViewAsync(SharedEnvironment);

            if (tvm.Title == DataManager.Instance.tab_title_Streckenkarte)
            {
              await System.Threading.Tasks.Task.Delay(1500); // for Streckenkarte wait until loaded before going to fullscreen
            }
          }

          if (tvm.Title == DataManager.Instance.tab_title_Streckenkarte) // set Streckenkarte always to fullscreen
          {
            _log.Debug("Setting Streckenkarte to fullscreen mode");
            tvm.WebViewInstance?.CoreWebView2?.ExecuteScriptAsync("if (!document.fullscreenElement){[...document.querySelectorAll('button, div')].find(el => el.title?.includes('Vollbild'))?.click();}");

            //            string script = @"
            //  const map = window.c4gMaps[498];
            //  const center = map.getCenter();

            //  const style = document.createElement('style');
            //  style.innerHTML = `
            //    .custom-cross-icon .cross {
            //      font-size: 20px;
            //      color: red;
            //      font-weight: bold;
            //      line-height: 20px;
            //      text-align: center;
            //    }
            //  `;
            //  document.head.appendChild(style);

            //  const crossIcon = L.divIcon({
            //    className: 'custom-cross-icon',
            //    html: '<div class=""cross"">+</div>',
            //    iconSize: [20, 20],
            //    iconAnchor: [10, 10]
            //  });
            //  const marker = L.marker(center, { icon: crossIcon }).addTo(map);
            //";

            string script = @"
  const map = window.c4gMaps[498];
  const center = map.getCenter();

  const crossIcon = L.divIcon({
    className: 'icon',
    html: '<div style=""color:red;font-size:30px;font-weight:bold;text-align:center;"">+</div>',
    iconSize: [30, 30],
    iconAnchor: [10, 10]
  });

          const marker = L.marker(center, { icon: crossIcon }).addTo(map);
          ";

            await System.Threading.Tasks.Task.Delay(1500);
            //tvm.WebViewInstance?.CoreWebView2.ExecuteScriptAsync(script); // 8.8.7-osm.218
            tvm.WebViewInstance?.CoreWebView2?.ExecuteScriptAsync(script); // 8.8.7-osm.218

          }
        }

      }
      } // 8.8.7-osm.218
      catch (Exception ex) // 8.8.7-osm.218
      { // 8.8.7-osm.218
        Meldung.Zeige(LocalizationManager.Translate("Der Reiter konnte nicht geladen werden."), ex); // 8.8.7-osm.218
      } // 8.8.7-osm.218
    }

    //private void LanguageSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
    //{
    //  if (LanguageSelector.SelectedItem is ComboBoxItem item && item.Tag is string lang)
    //  {
    //    DataManager.CurrentLanguage = lang;
    //    // UI neu laden/aktualisieren:
    //    // 1. DataContext neu setzen (triggert Bindings)
    //    DataContext = null;
    //    DataContext = Data.DataManager.Instance;
    //    // 2. Optional: Einzelne Controls manuell aktualisieren, falls nötig
    //    UpdateCommandTexts();
    //  }
    //}

    //---------------------------------------------------------------------
    public MainWindow()
    {
      //FeatureManager.initFeatures([FeatureManager.Features.Tracking, FeatureManager.Features.StartLocation]);
      _log.Debug("Initializing MainWindow");
      LocalizationManager.Load();
      string lang = Properties.Settings.Default.Language;
      if (!string.IsNullOrEmpty(lang) && !lang.Contains("auto"))
      {
        DataManager.CurrentLanguage = lang;
      }
      else
      {
        // Automatische Erkennung, z. B. anhand CultureInfo
        DataManager.CurrentLanguage = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        DataManager.CurrentLanguage = DataManager.CurrentLanguage switch
        {
          "de" => "de",
          "en" => "en",
          "fr" => "fr",
          _ => "en",
        };
      }
      InitializeComponent();
      ZusiMeterReiterSchutzAnmelden(); // 8.8.6-osm.125
      chkFavZugDirekt.IsChecked = Properties.Settings.Default.FAV_ZugDirektUebernehmen; // 8.8.4-osm.71
      // 8.8.4-osm.15: Button-Darstellung der Fahrplanliste merken und gespeicherte Ansicht herstellen
      m_fplButtonPanel = ListTimeTables.ItemsPanel;
      m_fplButtonTemplate = ListTimeTables.ItemTemplate;
      // 8.8.4-osm.32: GroupStyle aus dem XAML merken - er wird nur in der Listenansicht eingesetzt
      m_fplGroupStyle = ListTimeTables.GroupStyle.FirstOrDefault();
      // 8.8.4-osm.32: nach jedem Neufuellen der Fahrplanliste (Suche, Lokauswahl ...) die gewaehlte Ansicht erneut anwenden
      DataManager.Instance.Relations.CollectionChanged += (s, e) => PlaneFahrplanAnsicht();
      ListTimeTables.SizeChanged += (s, e) => PasseFahrplanButtonBreiteAn(); // 8.8.4-osm.33: Begrenzung auf die Listenbreite nachfuehren
      chkFahrplanListe.IsChecked = ZusiStart.Properties.Settings.Default.FP_ListeNachJahr;
      WendeFahrplanAnsichtAn(chkFahrplanListe.IsChecked == true);
      //InitializeWebViewEnvironment(); // 8.8.7-osm.194
      m_webViewUmgebungBereit = InitializeWebViewEnvironment(); // 8.8.7-osm.194
      UpdateCommandTexts();
      // Bildschirmgröße ermitteln


      //InitializeMap();

      _log.Debug("ZusiStart started - Version:" + ZusiStart.Properties.AsmInfo.VersionText); // 8.8.4-osm.54

      EngageScaling();

      LoadWindowSettings();

      //Background = System.Windows.Application.Current.TryFindResource(string.Format("bkgnd{0}", DateTime.Now.Second & 3)) as System.Windows.Media.Brush; // 8.8.6-osm.119

      Loaded += MainWindow_Loaded;
      SortModeChanged += MainWindow_SortModeChanged;

      ZusiSim.Terminated += ZusiSim_Terminated;

      this.Closing += MainWindow_Closing;

      CommandBindings.Add(new CommandBinding(MinimizeCommand, OnMinimize, OnCanMinimize));
      CommandBindings.Add(new CommandBinding(ExitGameCommand, OnExitGame));
      CommandBindings.Add(new CommandBinding(StartTrainCommand, OnStartTrain, OnCanStartTrain));
      CommandBindings.Add(new CommandBinding(StartAbSignalCommand, OnStartAbSignal, OnCanStartAbSignal)); // 8.8.7-osm.233
      CommandBindings.Add(new CommandBinding(StartFavTrainCommand, OnStartFavTrain, OnCanStartFavTrain));
      CommandBindings.Add(new CommandBinding(TimeTablesPageCommand, OnTimeTablePage));
      CommandBindings.Add(new CommandBinding(SearchPageCommand, OnSearchPage, OnCanSearchPage));
      CommandBindings.Add(new CommandBinding(FavoriteTrainsPageCommand, OnFavoriteTrainsPage, OnCanFavoriteTrainsPage));
      CommandBindings.Add(new CommandBinding(AddFavoriteTrainCommand, OnAddFavoriteTrain, OnCanAddFavoriteTrain));
      CommandBindings.Add(new CommandBinding(EditFavoriteCommentCommand, OnEditFavoriteComment, OnCanDelFavoriteTrain));

      CommandBindings.Add(new CommandBinding(DelFavoriteTrainCommand, OnDelFavoriteTrain, OnCanDelFavoriteTrain));
      CommandBindings.Add(new CommandBinding(SearchTrainCommand, OnSearchTrain, OnCanSearchTrain));
      CommandBindings.Add(new CommandBinding(SearchKICommand, OnSearchKI, OnCanSearchKI));
      CommandBindings.Add(new CommandBinding(AnalyseKICommand, OnAnalyseKI, OnCanAnalyseKI));
      CommandBindings.Add(new CommandBinding(SearchBRCommand, OnSearchBR, OnCanSearchBR));
      CommandBindings.Add(new CommandBinding(CreateVehicleListCommand, OnCreateVehicleList, OnCanCreateVehicleList));
      //CommandBindings.Add(new CommandBinding(SearchTrainZusiDBCommand, OnSearchTrainwithZusiDB));
      //CommandBindings.Add(new CommandBinding(SearchBuchfahrplanCommand, OnSearchBuchfahrplan));

      //CommandBindings.Add(new CommandBinding(SearchTrainZusiSKCommand, OnSearchTrainwithZusiSK, OnCanSearchTrainwithZusiSK));
      //CommandBindings.Add(new CommandBinding(ZSK_PositionOverlayCommand, OnZSK_PositionOverlayCommand, OnCanZSK_PositionOverlayCommand));
      //CommandBindings.Add(new CommandBinding(ZSK_FadenkreuzActiveCommand, OnZSK_FadenkreuzActiveCommand));
      //CommandBindings.Add(new CommandBinding(ZSK_FindStationCommand, OnZSK_FindStationCommand, OnCanZSK_PositionOverlayCommand));
      CommandBindings.Add(new CommandBinding(TrackTrainCommand, OnTrackTrain));

      CommandBindings.Add(new CommandBinding(ZusiBildFahrplanCommand, OnZusiBildFahrplan, OnCanZusiBildFahrplan));
      CommandBindings.Add(new CommandBinding(TrainStartSettingsCommand, OnTrainStartSettings));
      CommandBindings.Add(new CommandBinding(ResetViewCommand, OnResetView));
      //CommandBindings.Add(new CommandBinding(ReloadCommand, OnReload)); // 8.8.7-osm.221
      CommandBindings.Add(new CommandBinding(ReloadCommand, OnReload, (s, e) => e.CanExecute = !DataManager.Instance.DatenWerdenGeladen)); // 8.8.7-osm.221
      CommandBindings.Add(new CommandBinding(FrictionSettingsCommand, OnFrictionSettings, OnCanFrictionSettings));
      CommandBindings.Add(new CommandBinding(StartFahrschuleCommand, OnStartFahrschule, OnCanStartFahrschule));

      CommandBindings.Add(new CommandBinding(CommandAbout, OnAbout));
      CommandBindings.Add(new CommandBinding(CommandHelp, OnHelp));
      CommandBindings.Add(new CommandBinding(CommandExtDocu, OnExtDocu));
      CommandBindings.Add(new CommandBinding(CommandOptions, OnOptions));
      CommandBindings.Add(new CommandBinding(CommandQuit, OnQuit));

      CommandBindings.Add(new CommandBinding(CommandCreatePictures, OnCreatePictures));

      CommandBindings.Add(new CommandBinding(FilterRefreshCommand, OnFilterRefresh, OnCanFilterRefresh));
      CommandBindings.Add(new CommandBinding(FilterFplRefreshCommand, OnFplFilterRefresh, OnCanFplFilterRefresh));

      CommandBindings.Add(new CommandBinding(FilterResetCommand, OnFilterReset, OnCanFilterReset));


      CommandBindings.Add(new CommandBinding(ManageReplLocosCommand, OnManageReplLocos, OnCanManageReplLocos));
      CommandBindings.Add(new CommandBinding(ReplaceLocoCommand, OnReplaceLoco, OnCanReplaceLoco));
      CommandBindings.Add(new CommandBinding(UndoReplLocoCommand, OnUndoReplLoco, OnCanUndoReplLoco));
      //--
      CommandBindings.Add(new CommandBinding(ResetDataCommand, OnResetData, (s, e) => e.CanExecute = IsLoaded));
      CommandBindings.Add(new CommandBinding(ManageReplTrainsCommand, OnManageReplTrains, OnCanManageReplTrains));
      CommandBindings.Add(new CommandBinding(ManageReplTrainsCommand, OnManageReplTrains, OnCanManageReplTrains));
      CommandBindings.Add(new CommandBinding(SaveRevisedTrainCommand, OnSaveRevisedTrain, OnCanSaveRevisedTrain));
      CommandBindings.Add(new CommandBinding(UndoRevisedTrainCommand, OnUndoRevisedTrain, OnCanUndoRevisedTrain));

      CommandBindings.Add(new CommandBinding(ReplaceTrainCommand, OnReplaceTrain, OnCanReplaceTrain));
      CommandBindings.Add(new CommandBinding(UndoReplTrainCommand, OnUndoReplTrain, OnCanUndoRepTrain));

      //CommandBindings.Add(new CommandBinding(CommandSaveLayout_A, OnSaveLayout_A)); // 8.8.7-osm.190
      //CommandBindings.Add(new CommandBinding(CommandSaveLayout_B, OnSaveLayout_B)); // 8.8.7-osm.190
      //CommandBindings.Add(new CommandBinding(CommandLoadLayout_A, OnLoadLayout_A)); // 8.8.7-osm.190
      //CommandBindings.Add(new CommandBinding(CommandLoadLayout_B, OnLoadLayout_B)); // 8.8.7-osm.190
      CommandBindings.Add(new CommandBinding(CommandLoadLayout_Standard_A, OnLoadLayout_Standard_A));
      CommandBindings.Add(new CommandBinding(CommandLayoutSpeichernUnter, OnLayoutSpeichernUnter)); // 8.8.6-osm.131
      CommandBindings.Add(new CommandBinding(CommandLayoutLadenVon, OnLayoutLadenVon)); // 8.8.6-osm.131
      CommandBindings.Add(new CommandBinding(CommandLoadLayout_Standard_B, OnLoadLayout_Standard_B));
      CommandBindings.Add(new CommandBinding(CommandLayout_Showall, OnLayout_Showall));



      // *** add keyboard bindings

      //var focusListTimeTableGrps = new RoutedCommand();
      //CommandBindings.Add(new CommandBinding(focusListTimeTableGrps, (s, e) => ListTimeTableGrp.Focus()));
      //InputBindings.Add(new KeyBinding(focusListTimeTableGrps, Key.F1, ModifierKeys.Shift));

      //var focusListTimeTables = new RoutedCommand();
      //CommandBindings.Add(new CommandBinding(focusListTimeTables, (s, e) => ListTimeTables.Focus()));
      //InputBindings.Add(new KeyBinding(focusListTimeTables, Key.F2, ModifierKeys.Shift));

      //// *** add keyboard bindings

      //var FocusListtvPassengerTrains = new RoutedCommand();
      //CommandBindings.Add(new CommandBinding(FocusListtvPassengerTrains, (s, e) => tvPassengerTrains.Focus()));
      //InputBindings.Add(new KeyBinding(FocusListtvPassengerTrains, Key.F3, ModifierKeys.Shift));

      //var focusListFilter = new RoutedCommand();
      //CommandBindings.Add(new CommandBinding(focusListFilter, (s, e) => BrdFilter.Focus()));
      //InputBindings.Add(new KeyBinding(focusListFilter, Key.F4, ModifierKeys.Shift));


      //_miniServer.Run();
      UpdateCommandTexts();
      //DataContext = null;
      DataContext = DataManager.Instance;

      DataManager? dataManager = DataContext as DataManager;
      dataManager.DecoTrainsAllowed += DataManager_DecoTrainsAllowed;
      dataManager.RecentTrains.CollectionChanged += (s, e) => PlaneFavoritenAnsicht(); // 8.8.4-osm.22
      dataManager.SelectedTimeTableChanged += DataManager_SelectedTimeTableChanged;
      dataManager.NotifyDataLoadStarted += DataManager_NotifyDataLoadStarted;
      dataManager.NotifyDataLoadCompleted += DataManager_NotifyDataLoadCompleted;
      dataManager.ZuegeGeladen += (s, e) => RouteGraphControl?.LadeZusiNetzImHintergrund(); // 8.8.4-osm.80

      dataManager.main_window = this;

      //DataManager.Instance.predetectDpi = VisualTreeHelper.GetDpi(this);
      //DataManager.Instance.rg_trackingItem = new TrackingItem("Zug", DataManager.Instance.predetectDpi);

      //dataManager.ProgressChanged += DataManager_ProgressChanged;
      //LoadLocalHtml();
      //TTcopyPathCommand = new RelayCommand<TimeTableRelation>(TTcopyPath);
    }

    //private void TTcopyPath(TimeTableRelation rel)
    //{
    //  string filename = rel.ToString();
    //}

    private void InitializeMap()
    {
      _log.Debug("Initializing GMap control");
      TabViewModel? zdbTab = DataManager.Instance.Tabs.FirstOrDefault(t => t.Title == DataManager.Instance.tab_title_tracking);
      if (zdbTab != null)
      {
        // Identify your app to OSM
        GMapProvider.UserAgent = "ZusiStart (contact: support@zusi-tools.hlinke.de)";
        zdbTab.gmap.MapProvider = GMap.NET.MapProviders.GMapProviders.OpenStreetMap;
        zdbTab.gmap.Position = new PointLatLng(50.0, 8.0); // Startposition
                                                           //GMap.NET.GMaps.Instance.Mode = GMap.NET.AccessMode.ServerOnly;
                                                           //zdbTab.gmap.Position = new PointLatLng(49.75, 6.64);
        zdbTab.gmap.Zoom = 12;
        zdbTab.gmap.MinZoom = 5;
        zdbTab.gmap.MaxZoom = 18;
        zdbTab.gmap.Zoom = 12;
        zdbTab.gmap.ShowCenter = false;
        zdbTab.gmap.MouseWheelZoomEnabled = true;
        zdbTab.gmap.MouseWheelZoomType = MouseWheelZoomType.MousePositionAndCenter;
        zdbTab.gmap.IgnoreMarkerOnMouseWheel = true;

        GMaps.Instance.Mode = AccessMode.ServerAndCache;


        // Marker direkt zur Markers-Sammlung hinzufügen
        //marker = new GMapMarker(new PointLatLng(50.0, 8.0))
        //{
        //  Shape = new Ellipse
        //  {
        //    Width = 24,
        //    Height = 24,
        //    Stroke = System.Windows.Media.Brushes.Red,
        //    StrokeThickness = 10
        //  }
        //};
        marker = new GMapMarker(new PointLatLng(50.0, 8.0))
        {
          Shape = new System.Windows.Shapes.Path
          {
            Stroke = System.Windows.Media.Brushes.Red,
            StrokeThickness = 3,
            Opacity = 0.75,
            Data = new GeometryGroup
            {
              Children = new GeometryCollection
        {
            // Horizontale Linie
            new LineGeometry(new System.Windows.Point(-20, 0), new System.Windows.Point(20, 0)),
            // Vertikale Linie
            new LineGeometry(new System.Windows.Point(0, -20), new System.Windows.Point(0, 20)),
            // Kreis um das Zentrum (Radius = 12)
            new EllipseGeometry(new System.Windows.Point(0, 0), 12, 12)
        }
            }
          }
        };




        zdbTab.gmap.Markers.Add(marker);

        // Assuming vm is your TrackingViewModel and RouteVisual already set **Test** 
        //zdbTab.gmap.OnMapZoomChanged += () => zdbTab.UpdateRouteTransform(zdbTab.gmap, DataManager.Instance.utmBounds, zone: 32, northHemisphere: true);
        //zdbTab.gmap.OnMapDrag += () => zdbTab.UpdateRouteTransform(zdbTab.gmap, DataManager.Instance.utmBounds, zone: 32, northHemisphere: true);
      }
    }

    //private void InitializeMap2()
    //{
    //  _log.Debug("Initializing GMap control");

    //  // Identify your app to OSM
    //  GMapProvider.UserAgent = "ZusiStart (contact: support@zusi-tools.hlinke.de)";
    //  DataManager.Instance.gmap.MapProvider = GMap.NET.MapProviders.GMapProviders.OpenStreetMap;
    //  DataManager.Instance.gmap.Position = new PointLatLng(50.0, 8.0); // Startposition
    //                                                                   //GMap.NET.GMaps.Instance.Mode = GMap.NET.AccessMode.ServerOnly;
    //                                                                   //zdbTab.gmap.Position = new PointLatLng(49.75, 6.64);
    //  DataManager.Instance.gmap.Zoom = 12;
    //  DataManager.Instance.gmap.MinZoom = 5;
    //  DataManager.Instance.gmap.MaxZoom = 18;
    //  DataManager.Instance.gmap.Zoom = 12;
    //  DataManager.Instance.gmap.ShowCenter = false;
    //  DataManager.Instance.gmap.MouseWheelZoomEnabled = true;
    //  DataManager.Instance.gmap.MouseWheelZoomType = MouseWheelZoomType.MousePositionAndCenter;
    //  DataManager.Instance.gmap.IgnoreMarkerOnMouseWheel = true;

    //  GMaps.Instance.Mode = AccessMode.ServerAndCache;


    //  // Marker direkt zur Markers-Sammlung hinzufügen
    //  //marker = new GMapMarker(new PointLatLng(50.0, 8.0))
    //  //{
    //  //  Shape = new Ellipse
    //  //  {
    //  //    Width = 24,
    //  //    Height = 24,
    //  //    Stroke = System.Windows.Media.Brushes.Red,
    //  //    StrokeThickness = 10
    //  //  }
    //  //};
    //  marker = new GMapMarker(new PointLatLng(50.0, 8.0))
    //  {
    //    Shape = new System.Windows.Shapes.Path
    //    {
    //      Stroke = System.Windows.Media.Brushes.Red,
    //      StrokeThickness = 3,
    //      Opacity = 0.75,
    //      Data = new GeometryGroup
    //      {
    //        Children = new GeometryCollection
    //    {
    //        // Horizontale Linie
    //        new LineGeometry(new System.Windows.Point(-20, 0), new System.Windows.Point(20, 0)),
    //        // Vertikale Linie
    //        new LineGeometry(new System.Windows.Point(0, -20), new System.Windows.Point(0, 20)),
    //        // Kreis um das Zentrum (Radius = 12)
    //        new EllipseGeometry(new System.Windows.Point(0, 0), 12, 12)
    //    }
    //      }
    //    }
    //  };

    //  DataManager.Instance.gmap.Markers.Add(marker);

    //  // Assuming vm is your TrackingViewModel and RouteVisual already set **Test** 
    //  //zdbTab.gmap.OnMapZoomChanged += () => zdbTab.UpdateRouteTransform(zdbTab.gmap, DataManager.Instance.utmBounds, zone: 32, northHemisphere: true);
    //  //zdbTab.gmap.OnMapDrag += () => zdbTab.UpdateRouteTransform(zdbTab.gmap, DataManager.Instance.utmBounds, zone: 32, northHemisphere: true);
    
    //}

    //private void loadgmapoverlay()
    //{
    //  return; ; // temporär deaktiviert
    //            //TabViewModel? zdbTab = DataManager.Instance.Tabs.FirstOrDefault(t => t.Title == DataManager.Instance.tab_title_tracking);
    //            //var loader = new RailwayPolylineOverlayWpf(zdbTab.gmap);
    //            //_ = loader.LoadRailwayOverlayAsync(49.73, 6.61, 49.77, 6.67); // Trier region
    //}

    //private void Gmap_Loaded(object sender, RoutedEventArgs e)
    //{
    //  _log.Debug("GMap control loaded");
    //  InitializeMap2();
    //}

    //---------------------------------------------------------------------
    public void Dispose()
    {
      _log.Debug("Disposing MainWindow");
      Dispose(true);
      GC.SuppressFinalize(this);
    }

    //---------------------------------------------------------------------
    private void Dispose(bool disposing)
    {
      _log.Debug("Disposing MainWindow (disposing=" + disposing + ")");
      if (disposing)
      {
        //_miniServer?.Dispose();
        //ZusiPictureManager.Destroy();
        _dataCancellation = true; // 8.8.7-osm.220
        _dataWakeUp.Set(); // 8.8.7-osm.220
        DataManager.Instance.Dispose();
        _fahrpult?.Dispose();
      }
    }

    private void MainWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
      _log.Debug("MainWindow closing");

      //if (_webViewWindow_ZDB != null)
      //{
      //  _webViewWindow_ZDB.Close();
      //}
      //if (_webViewWindow_ZSK != null)
      //{
      //  _webViewWindow_ZSK.Close();
      //}
      //DataManager.Instance.SaveDockLayout("A");
    }


    //private void LoadDockLayout()
    //{
    //  var file = DataManager.Instance.AvalonDockLayoutFilePath;

    //  if (System.IO.File.Exists(file))
    //  {
    //    var serializer = new XmlLayoutSerializer(DockManager);
    //    serializer.Deserialize(file);
    //  }
    //}

    //private void SaveDockLayout()
    //{
    //  var serializer = new XmlLayoutSerializer(DockManager);
    //  serializer.Serialize(DataManager.Instance.AvalonDockLayoutFilePath);
    //}

    //---------------------------------------------------------------------
    // 8.8.4-osm.16: Hauptfenster zu = Anwendung beenden, auch wenn irgendwo noch ein (unsichtbares) Fenster offen ist
    protected override void OnClosed(EventArgs e)
    {
      _log.Debug("MainWindow OnClosed - Anwendung wird beendet");
      base.OnClosed(e);
      System.Windows.Application.Current?.Shutdown();
    }

    protected override void OnClosing(CancelEventArgs e)
    {
      _log.Debug("MainWindow OnClosing");
      // 8.8.6-osm.104: ungespeichertes ZusiMeter-Layout im Reiter "ZusiMeterApp" - Abbrechen laesst ZusiStart offen
      if (ZusiMeterAppControl != null && !ZusiMeterAppControl.BeendenErlaubt()) // 8.8.6-osm.104
      { // 8.8.6-osm.104
        _log.Info("Beenden abgebrochen (ZusiMeter-Layout nicht gespeichert)"); // 8.8.6-osm.104
        e.Cancel = true; // 8.8.6-osm.104
        return; // 8.8.6-osm.104
      } // 8.8.6-osm.104
      if (!ZusiStart.Dialogs.ZusiMeterFenster.BeendenErlaubt()) // 8.8.6-osm.124: ungespeichertes Layout im ZusiMeter-Fenster
      { // 8.8.6-osm.124
        _log.Info("Beenden abgebrochen (ZusiMeter-Layout im ZusiMeter-Fenster nicht gespeichert)"); // 8.8.6-osm.124
        e.Cancel = true; // 8.8.6-osm.124
        return; // 8.8.6-osm.124
      } // 8.8.6-osm.124
      if (!m_zugfahrtLayoutAktiv) // waehrend der Zugfahrt ist das aktuelle Layout schon gespeichert // 8.8.6-osm.131
        DataManager.Instance.AktuellesLayoutSpeichern(); // 8.8.6-osm.131
      DataManager.Instance.RecentTrains.LadenAbschliessen(); // Beenden waehrend des Ladens // 8.8.7-osm.216
      SaveWindowSettings();
      DataManager.Instance.SaveGeneralOptions();
      base.OnClosing(e);
      if (e.Cancel) // z. B. ungespeicherte Bedingungen im Fahrstrassen-Finder: ZusiStart laeuft weiter // 8.8.7-osm.227
      { // 8.8.7-osm.227
        _log.Info("Beenden abgebrochen (nicht gespeicherte Daten)"); // 8.8.7-osm.227
        return; // 8.8.7-osm.227
      } // 8.8.7-osm.227
      Dispose(true);
    }

    private void LoadWindowSettings()
    {
      _log.Debug("Loading window settings");
      //this.Top = Properties.Settings.Default.WindowTop; // 8.8.7-osm.221
      //this.Left = Properties.Settings.Default.WindowLeft; // 8.8.7-osm.221
      //this.Height = Properties.Settings.Default.WindowHeight; // 8.8.7-osm.221
      //this.Width = Properties.Settings.Default.WindowWidth; // 8.8.7-osm.221
      //this.WindowState = Properties.Settings.Default.WindowState; // 8.8.7-osm.221
      Rect r = InSichtbarenBereich(Properties.Settings.Default.WindowLeft, Properties.Settings.Default.WindowTop, Properties.Settings.Default.WindowWidth, Properties.Settings.Default.WindowHeight); // 8.8.7-osm.221
      this.Top = r.Top; // 8.8.7-osm.221
      this.Left = r.Left; // 8.8.7-osm.221
      this.Height = r.Height; // 8.8.7-osm.221
      this.Width = r.Width; // 8.8.7-osm.221
      this.WindowState = Properties.Settings.Default.WindowState == WindowState.Maximized ? WindowState.Maximized : WindowState.Normal; // nie minimiert starten // 8.8.7-osm.221
      if (Properties.Settings.Default.WidthColumnRight.Value > 0)
        RightColumn.Width = Properties.Settings.Default.WidthColumnRight;
      if (Properties.Settings.Default.WidthColumnLeft.Value > 0)
        LeftColumn.Width = Properties.Settings.Default.WidthColumnLeft;
      if (Properties.Settings.Default.HeightRowBottom.Value > 0)
        BottomRow.Height = Properties.Settings.Default.HeightRowBottom;
      //if (Properties.Settings.Default.HeightRowTop.Value > 0)
      //  TopRow.Height = Properties.Settings.Default.HeightRowTop;
      //AdjustWindowPosition(); // 8.8.7-osm.221
    }

    private void SaveWindowSettings()
    {
      _log.Debug("Saving window settings");
      //Properties.Settings.Default.WindowTop = this.Top; // 8.8.7-osm.221
      //Properties.Settings.Default.WindowLeft = this.Left; // 8.8.7-osm.221
      //Properties.Settings.Default.WindowHeight = this.Height; // 8.8.7-osm.221
      //Properties.Settings.Default.WindowWidth = this.Width; // 8.8.7-osm.221
      //Properties.Settings.Default.WindowState = this.WindowState; // 8.8.7-osm.221
      // bei maximiertem oder minimiertem Fenster die normale Position und Groesse speichern
      Rect r = this.WindowState == WindowState.Normal ? new Rect(this.Left, this.Top, this.ActualWidth, this.ActualHeight) : this.RestoreBounds; // 8.8.7-osm.221
      if (!r.IsEmpty && r.Width > 0 && r.Height > 0) // 8.8.7-osm.221
      { // 8.8.7-osm.221
        Properties.Settings.Default.WindowTop = r.Top; // 8.8.7-osm.221
        Properties.Settings.Default.WindowLeft = r.Left; // 8.8.7-osm.221
        Properties.Settings.Default.WindowHeight = r.Height; // 8.8.7-osm.221
        Properties.Settings.Default.WindowWidth = r.Width; // 8.8.7-osm.221
      } // 8.8.7-osm.221
      Properties.Settings.Default.WindowState = this.WindowState == WindowState.Maximized ? WindowState.Maximized : WindowState.Normal; // 8.8.7-osm.221
      Properties.Settings.Default.WidthColumnRight = RightColumn.Width;
      Properties.Settings.Default.WidthColumnLeft = LeftColumn.Width;
      Properties.Settings.Default.HeightRowBottom = BottomRow.Height;
      //Properties.Settings.Default.HeightRowTop = TopRow.Height;
      Properties.Settings.Default.Save();
    }

    //private void AdjustWindowPosition() // 8.8.7-osm.221
    //{ // 8.8.7-osm.221
      //_log.Debug("Adjusting window position to ensure it's within screen bounds"); // 8.8.7-osm.221
      //if (this.Top < 0) this.Top = 0; // 8.8.7-osm.221
      ////if (this.Left < 0) this.Left = 0; // 8.8.7-osm.221
      //if (this.Top + this.Height > SystemParameters.VirtualScreenHeight) // 8.8.7-osm.221
        //this.Top = SystemParameters.VirtualScreenHeight - this.Height; // 8.8.7-osm.221
      //if (this.Left + this.Width > SystemParameters.VirtualScreenWidth) // 8.8.7-osm.221
        //this.Left = SystemParameters.VirtualScreenWidth - this.Width; // 8.8.7-osm.221
    //} // 8.8.7-osm.221
    // Fenster in den Bereich aller angeschlossenen Bildschirme schieben (links/oben vom Hauptbildschirm sind die Koordinaten negativ)
    private static Rect InSichtbarenBereich(double left, double top, double width, double height) // 8.8.7-osm.221
    { // 8.8.7-osm.221
      const double Toleranz = 20; // Windows legt angedockte Fenster einige Pixel ueber den Rand // 8.8.7-osm.221
      double vLeft = SystemParameters.VirtualScreenLeft, vTop = SystemParameters.VirtualScreenTop; // 8.8.7-osm.221
      double vWidth = SystemParameters.VirtualScreenWidth, vHeight = SystemParameters.VirtualScreenHeight; // 8.8.7-osm.221
      if (!double.IsFinite(width) || width < 200) width = 1920; // 8.8.7-osm.221
      if (!double.IsFinite(height) || height < 200) height = 1080; // 8.8.7-osm.221
      if (!double.IsFinite(left)) left = 0; // 8.8.7-osm.221
      if (!double.IsFinite(top)) top = 0; // 8.8.7-osm.221
      width = Math.Min(width, vWidth + Toleranz); // 8.8.7-osm.221
      height = Math.Min(height, vHeight + Toleranz); // 8.8.7-osm.221
      double neuLeft = left, neuTop = top; // 8.8.7-osm.221
      if (neuLeft + width > vLeft + vWidth + Toleranz) neuLeft = vLeft + vWidth - width; // 8.8.7-osm.221
      if (neuTop + height > vTop + vHeight + Toleranz) neuTop = vTop + vHeight - height; // 8.8.7-osm.221
      if (neuLeft < vLeft - Toleranz) neuLeft = vLeft; // 8.8.7-osm.221
      if (neuTop < vTop - Toleranz) neuTop = vTop; // 8.8.7-osm.221
      if (neuLeft != left || neuTop != top) // 8.8.7-osm.221
        _log.Info($"Fensterposition korrigiert: {left:F0}/{top:F0} -> {neuLeft:F0}/{neuTop:F0} (Bildschirme {vLeft:F0}/{vTop:F0}, {vWidth:F0}x{vHeight:F0})"); // 8.8.7-osm.221
      return new Rect(neuLeft, neuTop, width, height); // 8.8.7-osm.221
    } // 8.8.7-osm.221

    public double GetScreenScaleFactor(System.Windows.Window window)
    {
      _log.Debug("Getting screen scale factor for DPI scaling");
      PresentationSource source = PresentationSource.FromVisual(window);
      if (source != null)
      {
        Matrix transformToDevice = source.CompositionTarget.TransformToDevice;
        return transformToDevice.M11; // This gives you the scale factor for the X dimension
      }
      return 1.0; // Default scale factor if source is null
    }

    private void OnAbout(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Opening About dialog");
      AboutDlg aboutDlg = new AboutDlg();
      aboutDlg.Owner = (System.Windows.Window)this;
      aboutDlg.ShowDialog();
    }

    private void OnQuit(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Quit command executed - closing MainWindow");
      window.Close();
    }

    //---------------------------------------------------------------------
    private void OnCanManageReplLocos(object sender, CanExecuteRoutedEventArgs e)
    {
      _log.Debug("Checking if Manage Replacement Locos command can execute");
      TrainItem ti = DataManager.Instance.CurrentTrainItem;
      e.CanExecute = ti == null || !ti.IsLocoReplaced;
    }

    //---------------------------------------------------------------------
    private void OnManageReplLocos(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Manage Replacement Locos command");
      DataManager dm = DataManager.Instance;
      dm.SelectedLoco = null;
      dm.SelectedReplacementLoco = null;
      ManageReplLocosDialog dlg = new()
      {
        Owner = this
      };
      if (dlg.ShowDialog() == true)
      {
        dm.SaveReplacementLocos();
      }
    }

    //---------------------------------------------------------------------
    private void OnCanReplaceLoco(object sender, CanExecuteRoutedEventArgs e)
    {
      _log.Debug("Checking if Replace Loco command can execute");
      TrainItem ti = DataManager.Instance.CurrentTrainItem;
      //e.CanExecute = ti != null && !ti.IsLocoReplaced;
      DataManager dm = DataManager.Instance;
      e.CanExecute = DataManager.Instance.CurrentTrain != null && (dm.SelectedTrainR == null || !dm.SelectedTrainR.IsDirty) && !(ti != null && (ti.IsTrainReplaced || ti.IsTrainReplaced));
    }

    //---------------------------------------------------------------------
    private void OnReplaceLoco(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Replace Loco command");
      //DataManager.Instance.CurrentTrainItem.ReplaceLoco(this);
      //if (DataManager.Instance.CurrentTrainItem != null) // 8.8.7-osm.223
      TrainItem ti = TrainItem.FuerAuswahl(); // 8.8.7-osm.223
      if (ti.ReplaceLoco(this)) // nur bei OK // 8.8.7-osm.223
      {
        //DataManager.Instance.CurrentTrainItem.ReplaceLoco(this); // 8.8.7-osm.223
        ti.TauschUebernehmen(ti.Reihung); // 8.8.7-osm.223
      }
      //else // 8.8.7-osm.223
      //{ // 8.8.7-osm.223
        //DataManager.Instance.CurrentTrainItem = new TrainItem(DataManager.Instance.CurrentTrain); // 8.8.7-osm.223
        //DataManager.Instance.CurrentTrainItem.ReplaceLoco(this); // 8.8.7-osm.223
      //} // 8.8.7-osm.223
      //DataManager.Instance.CurrentTrainItem.OrigZug = DataManager.Instance.CurrentTrain; // 8.8.7-osm.223
      //Zug replacetrain = new(DataManager.Instance.CurrentTrain.Parent, DataManager.Instance.CurrentTrain); // 8.8.7-osm.223
      //replacetrain.ReplaceTrain(DataManager.Instance.CurrentTrainItem.Reihung); // 8.8.7-osm.223
      //DataManager.Instance.CurrentTrain = replacetrain; // 8.8.7-osm.223
    }

    //---------------------------------------------------------------------
    private void OnCanUndoReplLoco(object sender, CanExecuteRoutedEventArgs e)
    {
      _log.Debug("Checking if Undo Replace Loco command can execute");
      TrainItem ti = DataManager.Instance.CurrentTrainItem;
      e.CanExecute = ti != null && ti.IsLocoReplaced;
    }

    //---------------------------------------------------------------------
    private void OnUndoReplLoco(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Undo Replace Loco command");
      DataManager.Instance.CurrentTrainItem.UndoReplaceLoco();
    }

    private void OnCreatePictures(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Create Pictures command");
      CreatePicturesDlg CreatePicturesDlg = new CreatePicturesDlg();
      CreatePicturesDlg.Owner = (System.Windows.Window)this;
      CreatePicturesDlg.ShowDialog();
    }

    private void OnHelp(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Help command - opening Help dialog");
      HelpDlg helpDlg = new HelpDlg();
      helpDlg.ShowDialog();
    }

    private void OnExtDocu(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing External Documentation command - opening PDF");
      try
      {
        string relativePath = "help/ZusiStart_Docu_Deutsch.pdf";
        string absolutePath = System.IO.Path.GetFullPath(relativePath);
        Process.Start("cmd.exe", $"/c start \"\" \"{absolutePath}\"");
        //Process.Start(absolutePath);
      }
      catch (Exception ex)
      {
        int num = (int)System.Windows.MessageBox.Show(ex.ToString(), LocalizationManager.Translate("Fehler beim Öffnen der Dokumentation"), MessageBoxButton.OK);

      }
    }

    private void OnOptions(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Options command - opening Options dialog");
      try
      {
        //OptionsDlg optionsDlg = new OptionsDlg();
        DataManager.Instance.optionsDlg_window.Owner = (System.Windows.Window)this;
        DataManager.Instance.optionsDlg_window.ShowDialog();
      }
      //catch (Exception ex) // 8.8.6-osm.168
      catch (Exception) // 8.8.6-osm.168
      {
        DataManager.Instance.optionsDlg_window = new OptionsDlg();
        DataManager.Instance.optionsDlg_window.Owner = (System.Windows.Window)this;
        DataManager.Instance.optionsDlg_window.ShowDialog();
      }

    }

    private void OnSaveLayout_A(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Save Layout A command");
      DataManager.Instance.SaveDockLayout("A");
    }

    private void OnSaveLayout_B(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Save Layout B command");
      DataManager.Instance.SaveDockLayout("B");
    }

    private void OnLoadLayout_A(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Load Layout A command");
      DataManager.Instance.LoadDockLayout("A");
    }

    private void OnLoadLayout_B(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Load Layout B command");
      DataManager.Instance.LoadDockLayout("B");
    }

    private void OnLoadLayout_Standard_A(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Load Layout A command");
      //DataManager.Instance.LoadDockStandardLayout("Std_A"); // 8.8.6-osm.131
      DataManager.Instance.LoadDockLayout("Std_A"); // ausgewaehlten Zug behalten // 8.8.6-osm.131
      DataManager.Instance.AktuellesLayoutSpeichern(); // 8.8.6-osm.131
    }

    // 8.8.6-osm.131: Ordner fuer eigene Fenster-Layouts
    private static string LayoutOrdner() // 8.8.6-osm.131
    { // 8.8.6-osm.131
      string ordner = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), DataManager.localfoldername, "Layouts"); // 8.8.6-osm.131
      try { Directory.CreateDirectory(ordner); } catch (Exception ex) { _log.Warn("Layout-Ordner nicht angelegt: " + ex.Message); } // 8.8.6-osm.131
      return ordner; // 8.8.6-osm.131
    } // 8.8.6-osm.131

    // 8.8.6-osm.131: Ansicht -> "Layout speichern unter"
    private void OnLayoutSpeichernUnter(object sender, ExecutedRoutedEventArgs e) // 8.8.6-osm.131
    { // 8.8.6-osm.131
      var dlg = new Microsoft.Win32.SaveFileDialog // 8.8.6-osm.131
      { // 8.8.6-osm.131
        Title = LocalizationManager.Translate("Layout speichern unter ..."), // 8.8.6-osm.131
        Filter = LocalizationManager.Translate("Layout-Dateien") + " (*.xml)|*.xml", // 8.8.6-osm.131
        DefaultExt = ".xml", // 8.8.6-osm.131
        InitialDirectory = LayoutOrdner(), // 8.8.6-osm.131
        FileName = "MeinLayout.xml", // 8.8.6-osm.131
      }; // 8.8.6-osm.131
      if (dlg.ShowDialog(this) != true) // 8.8.6-osm.131
        return; // 8.8.6-osm.131
      try // 8.8.6-osm.131
      { // 8.8.6-osm.131
        DataManager.Instance.LayoutSpeichernUnter(dlg.FileName); // 8.8.6-osm.131
      } // 8.8.6-osm.131
      catch (Exception ex) // 8.8.6-osm.131
      { // 8.8.6-osm.131
        _log.Error("Layout speichern unter: " + ex.Message); // 8.8.6-osm.131
        System.Windows.MessageBox.Show(this, LocalizationManager.Translate("Das Layout konnte nicht gespeichert werden:") + "\n" + ex.Message, "ZusiStart", MessageBoxButton.OK, MessageBoxImage.Error); // 8.8.6-osm.131
      } // 8.8.6-osm.131
    } // 8.8.6-osm.131

    // 8.8.6-osm.131: Ansicht -> "Layout laden von" - die Datei wird zum aktuellen Layout
    private void OnLayoutLadenVon(object sender, ExecutedRoutedEventArgs e) // 8.8.6-osm.131
    { // 8.8.6-osm.131
      string ordner = LayoutOrdner(); // 8.8.7-osm.190
      // solange es keine eigenen Layoutdateien gibt, den Ordner mit dem Layout aelterer Versionen (AvalonDockLayout_A.xml) zeigen
      string alterOrdner = System.IO.Path.GetDirectoryName(ordner) ?? ordner; // 8.8.7-osm.190
      if ((!Directory.Exists(ordner) || !Directory.EnumerateFiles(ordner, "*.xml").Any()) && System.IO.File.Exists(System.IO.Path.Combine(alterOrdner, "AvalonDockLayout_A.xml"))) // 8.8.7-osm.190
        ordner = alterOrdner; // 8.8.7-osm.190
      var dlg = new Microsoft.Win32.OpenFileDialog // 8.8.6-osm.131
      { // 8.8.6-osm.131
        Title = LocalizationManager.Translate("Layout laden von ..."), // 8.8.6-osm.131
        Filter = LocalizationManager.Translate("Layout-Dateien") + " (*.xml)|*.xml", // 8.8.6-osm.131
        //InitialDirectory = LayoutOrdner(), // 8.8.6-osm.131 // 8.8.7-osm.190
        InitialDirectory = ordner, // 8.8.7-osm.190
        CheckFileExists = true, // 8.8.6-osm.131
      }; // 8.8.6-osm.131
      if (dlg.ShowDialog(this) != true) // 8.8.6-osm.131
        return; // 8.8.6-osm.131
      if (!DataManager.Instance.LayoutLadenVonDatei(dlg.FileName, alsAktuellesLayout: true)) // 8.8.6-osm.131
        System.Windows.MessageBox.Show(this, LocalizationManager.Translate("Die Datei enthält kein gültiges ZusiStart-Layout. Das bisherige Layout bleibt erhalten."), "ZusiStart", MessageBoxButton.OK, MessageBoxImage.Warning); // 8.8.6-osm.131
    } // 8.8.6-osm.131

    private void OnLoadLayout_Standard_B(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Load Layout B command");
      DataManager.Instance.LoadDockStandardLayout("Std_B");
    }

    private void OnLayout_Showall(object sender, ExecutedRoutedEventArgs e)
    {
      try
      {
        _log.Debug("Executing Show All Layout command");
        DataManager.Instance.HintergrundFensterAndocken(); // 8.8.7-osm.192
        DataManager.Instance.ZusiMeterReiterSicherstellen(); // 8.8.6-osm.103
        DataManager.Instance.SuchformularReiterSicherstellen(); // 8.8.7-osm.190
        var layout = DockManager.Layout;

        // 1. Geschlossene Fenster wieder anzeigen
        //foreach (var anchor in layout.Descendents().OfType<LayoutAnchorable>()) // 8.8.7-osm.190
        foreach (var anchor in layout.Descendents().OfType<LayoutAnchorable>().ToList()) // Show() aendert die Liste // 8.8.7-osm.190
        {
          try
          {

            if (!anchor.IsVisible)
              anchor.Show();
          }
          catch (Exception ex)
          {
            _log.Error("Error in Show All Layout command: " + ex.ToString());
          }
        }

        // irgendein existierendes Pane suchen
        var pane = layout.Descendents().OfType<LayoutAnchorablePane>().FirstOrDefault();

        // 8.8.4-osm.86: Routegraph sicher zurueckholen - auch wenn sein (Vollbild-)Fenster geschlossen wurde
        try
        {
          var rg = layout.Descendents().OfType<LayoutAnchorable>().FirstOrDefault(a => a.ContentId == "IdRouteGraph") ?? RouteGraphAnchorable;
          if (rg.Root == null && pane != null && !pane.Children.Contains(rg))
            pane.Children.Add(rg);
          if (rg.IsHidden || !rg.IsVisible)
            rg.Show();
          if (rg.IsFloating)
            rg.Dock();
        }
        catch (Exception ex)
        {
          _log.Error("Show All Layout: Routegraph konnte nicht zurückgeholt werden: " + ex.Message);
        }

        // 8.8.7-osm.190: das Suchformular wird oben sichergestellt - KiSucheAnchorable gehoert nach dem Laden eines Layouts nicht mehr dazu, es entstand ein zweiter Reiter
        //if (pane != null) // 8.8.7-osm.190
        //{ // 8.8.7-osm.190
          //// 2. Fenster ins Pane einfügen, falls noch nicht vorhanden // 8.8.7-osm.190
          //if (!pane.Children.Contains(KiSucheAnchorable)) // 8.8.7-osm.190
            //pane.Children.Add(KiSucheAnchorable); // 8.8.7-osm.190
          //KiSucheAnchorable.Show(); // 8.8.7-osm.190
        //} // 8.8.7-osm.190
        //S1Z1T1.Children.Add(KiSucheAnchorable);
        //KiSucheAnchorable.Show();

      }
      catch (Exception ex)
      {
        _log.Error("Error in Show All Layout command: " + ex.ToString());
      }

    }

    //---------------------------------------------------------------------
    private void OnCanManageReplTrains(object sender, CanExecuteRoutedEventArgs e)
    {
      TrainItem ti = DataManager.Instance.CurrentTrainItem;
      e.CanExecute = ti == null || !ti.IsTrainReplaced;
    }

    //---------------------------------------------------------------------
    private void OnManageReplTrains(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Manage Replacement Trains command");
      DataManager dm = DataManager.Instance;
      dm.SelectedTrainR = null;
      dm.SelectedReplacementTrain = null;
      ManageReplTrainsDialog dlg = new()
      {
        Owner = this
      };
      if (dlg.ShowDialog() == true)
      {
        dm.SaveReplacementTrains();
      }
    }

    //---------------------------------------------------------------------
    private void OnCanSaveRevisedTrain(object sender, CanExecuteRoutedEventArgs e)
    {
      TrainItem ti = DataManager.Instance.CurrentTrainItem;
      e.CanExecute = ti != null && (ti.IsLocoReplaced || ti.IsTrainReplaced);
    }

    //---------------------------------------------------------------------
    private void OnSaveRevisedTrain(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Save Replacement Trains command");
      DataManager dm = DataManager.Instance;
      dm.SaveReplacedTrain();
    }

    //---------------------------------------------------------------------
    private void OnCanUndoRevisedTrain(object sender, CanExecuteRoutedEventArgs e)
    {
      TrainItem ti = DataManager.Instance.CurrentTrainItem;
      e.CanExecute = ti != null && (ti.IsLocoReplaced || ti.IsTrainReplaced);
    }

    //---------------------------------------------------------------------
    private void OnUndoRevisedTrain(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Save Replacement Trains command");
      DataManager dm = DataManager.Instance;
      dm.UndoReplacedTrain();
    }


    //---------------------------------------------------------------------
    private void OnCanReplaceTrain(object sender, CanExecuteRoutedEventArgs e)
    {
      Zug zg = DataManager.Instance.CurrentTrain;
      TrainItem ti = DataManager.Instance.CurrentTrainItem;
      e.CanExecute = zg != null && !(ti != null && (ti.IsTrainReplaced || ti.IsLocoReplaced));
    }

    //---------------------------------------------------------------------
    private void OnReplaceTrain(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Replace Train command");
      //if (DataManager.Instance.CurrentTrainItem != null) // 8.8.7-osm.223
      TrainItem ti = TrainItem.FuerAuswahl(); // 8.8.7-osm.223
      if (ti.ReplaceTrain(this)) // nur bei OK // 8.8.7-osm.223
      {
        //DataManager.Instance.CurrentTrainItem.ReplaceTrain(this); // 8.8.7-osm.223
        ti.TauschUebernehmen(ti.ReplaceReihung); // 8.8.7-osm.223
      }
      //else // 8.8.7-osm.223
      //{ // 8.8.7-osm.223
        //DataManager.Instance.CurrentTrainItem = new TrainItem(DataManager.Instance.CurrentTrain); // 8.8.7-osm.223
        //DataManager.Instance.CurrentTrainItem.ReplaceTrain(this); // 8.8.7-osm.223
      //} // 8.8.7-osm.223
    }

    //---------------------------------------------------------------------
    private void OnCanUndoRepTrain(object sender, CanExecuteRoutedEventArgs e)
    {
      TrainItem ti = DataManager.Instance.CurrentTrainItem;
      e.CanExecute = ti != null && ti.IsTrainReplaced;
    }

    //---------------------------------------------------------------------
    private void OnFilterRefresh(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Filter Refresh command");
      DataManager.Instance.FilterZugNummer = getFilterSearchtext(tblFilterZugNummer).Trim();
      GrpTrains.BorderBrush = System.Windows.Media.Brushes.Red;
      DataManager_RefreshFilter(sender, e);
    }

    //---------------------------------------------------------------------
    private void OnCanFilterRefresh(object sender, CanExecuteRoutedEventArgs e)
    {
      //TrainItem ti = DataManager.Instance.CurrentTrainItem;
      //e.CanExecute = ti != null && ti.IsTrainReplaced;
      e.CanExecute = true;
    }

    public void setgroupboxcolor(string expandername, string groupboxname, System.Windows.Media.Brush color, string newtitle = null)
    {
      // Schritt-für-Schritt-Plan (Pseudocode):
      // 1. Da GrpFpl im XAML als Teil eines ControlTemplates einer Expander-GroupBox deklariert ist, 
      //    ist sie nicht direkt als Feld im CodeBehind verfügbar.
      // 2. Stattdessen muss das Element zur Laufzeit über die VisualTreeHelper-Methoden gesucht werden.
      // 3. In der Methode OnFplFilterRefresh wird der VisualTree ab dem Expander durchsucht, 
      //    um die GroupBox mit dem Namen "GrpFpl" zu finden und deren BorderBrush zu setzen.

      // Expander-Instanz finden (ersetzen Sie ggf. "IhrExpanderName" durch den tatsächlichen Namen)
      _log.Debug($"Setting GroupBox color: Expander='{expandername}', GroupBox='{groupboxname}', Color='{color}'");
      var expander = FindExpanderInVisualTree(this, expandername);
      if (expander != null)
      {
        var groupBox = FindChildByName<GroupBox>(expander, groupboxname);
        if (groupBox != null)
        {
          groupBox.BorderBrush = color;
          if (!string.IsNullOrEmpty(newtitle))
          {
            groupBox.Header = newtitle;
          }
        }
      }

      //var groupBox = FindChildByName<GroupBox>(this, groupboxname);
      //if (groupBox != null)
      //{
      //  groupBox.BorderBrush = color;
      //}
    }

    //---------------------------------------------------------------------
    private void OnFplFilterRefresh(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing FPL Filter Refresh command");
      if (tblFilterZugNummer.Text.Trim().Length < 3)
      {
        MessageBox.Show(LocalizationManager.Translate("Bitte mindestens 3 Zeichen für die FPL-Suche eingeben."), LocalizationManager.Translate("Hinweis"), MessageBoxButton.OK, MessageBoxImage.Information);
        return;
      }
      else
      {
        DataManager.Instance.FilterZugNummer = tblFilterZugNummer.Text.Trim();
        bool result = DataManager.Instance.SearchTrain(tblFilterZugNummer.Text.Trim());
        if (!result)
        {
          MessageBox.Show(LocalizationManager.Translate("Kein Fahrplan gefunden."), LocalizationManager.Translate("Hinweis"), MessageBoxButton.OK, MessageBoxImage.Information);
        }
        else
        {
          // FoundTimeTables nach Relations kopieren
          DataManager.Instance.Relations.Clear();
          int i = 1;
          foreach (var fts in DataManager.Instance.FoundTimeTables)
          {
            if (fts.Children.Count > 0)
            {
              foreach (FoundTimeTableViewModel ftm in fts.Children)
              {
                FoundTimeTable ft = ftm.Object;
                if (ft != null)
                {
                  DataManager.Instance.Relations.Add(new TimeTableRelation(i++, ft.TimeTable));
                }
              }
            }
          }
          DataManager_RefreshFilter(sender, e);

          // Schritt-für-Schritt-Plan (Pseudocode):
          // 1. Da GrpFpl im XAML als Teil eines ControlTemplates einer Expander-GroupBox deklariert ist, 
          //    ist sie nicht direkt als Feld im CodeBehind verfügbar.
          // 2. Stattdessen muss das Element zur Laufzeit über die VisualTreeHelper-Methoden gesucht werden.
          // 3. In der Methode OnFplFilterRefresh wird der VisualTree ab dem Expander durchsucht, 
          //    um die GroupBox mit dem Namen "GrpFpl" zu finden und deren BorderBrush zu setzen.

          // Expander-Instanz finden (ersetzen Sie ggf. "IhrExpanderName" durch den tatsächlichen Namen)
          //var expander = FindExpanderInVisualTree(this, "ExpFpl");
          //if (expander != null)
          //{
          //  var groupBox = FindChildByName<GroupBox>(expander, "GrpFpl");
          //  if (groupBox != null)
          //  {
          //    groupBox.BorderBrush = System.Windows.Media.Brushes.Red;
          //  }
          //}
          setgroupboxcolor("ExpFpl", "GrpFpl", System.Windows.Media.Brushes.Red);
        }
      }
    }

    // Hilfsmethode, um ein Kind mit bestimmtem Namen und Typ im VisualTree zu finden
    private T FindChildByName<T>(DependencyObject parent, string name) where T : FrameworkElement
    {
      if (parent == null) return null;
      int count = VisualTreeHelper.GetChildrenCount(parent);
      for (int i = 0; i < count; i++)
      {
        var child = VisualTreeHelper.GetChild(parent, i);
        if (child is T fe && fe.Name == name)
          return fe;
        var result = FindChildByName<T>(child, name);
        if (result != null)
          return result;
      }
      return null;
    }

    // Beispiel: Expander im VisualTree suchen (falls benötigt)
    private Expander FindExpanderInVisualTree(DependencyObject parent, string expanderName)
    {
      if (parent == null) return null;
      int count = VisualTreeHelper.GetChildrenCount(parent);
      for (int i = 0; i < count; i++)
      {
        var child = VisualTreeHelper.GetChild(parent, i);
        if (child is Expander exp && exp.Name == expanderName)
          return exp;
        var result = FindExpanderInVisualTree(child, expanderName);
        if (result != null)
          return result;
      }
      return null;
    }

    //---------------------------------------------------------------------
    private void OnCanFplFilterRefresh(object sender, CanExecuteRoutedEventArgs e)
    {
      //TrainItem ti = DataManager.Instance.CurrentTrainItem;
      //e.CanExecute = ti != null && ti.IsTrainReplaced;
      e.CanExecute = true;
    }

    //---------------------------------------------------------------------
    private void OnFilterReset(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Filter Reset command");
      //tblFilterZugNummer.Text = "";
      //Checkbox_Dekozüge.IsChecked = false;
      //Checkbox_Personenzüge.IsChecked = true;
      //Checkbox_Güterzüge.IsChecked = true;
      //DataManager_RefreshFilter(sender, e);
      GrpTrains.BorderBrush = System.Windows.Media.Brushes.White;
    }

    //---------------------------------------------------------------------
    private void OnCanFilterReset(object sender, CanExecuteRoutedEventArgs e)
    {
      //TrainItem ti = DataManager.Instance.CurrentTrainItem;
      //e.CanExecute = ti != null && ti.IsTrainReplaced;
      e.CanExecute = true;
    }

    //---------------------------------------------------------------------
    private void OnUndoReplTrain(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Undo Replace Train command");
      DataManager.Instance.CurrentTrainItem.UndoReplaceTrain();
    }

    // **Overlay **
    //public void PositionOverlay()
    //{
    //  // Sicherstellen, dass WebView2 korrekt gerendert wurde
    //  if (PresentationSource.FromVisual(webView_ZSK) != null)
    //  {
    //    // Hole die Position des WebView2 im Hauptfenster
    //    System.Windows.Point position = webView_ZSK.PointToScreen(new System.Windows.Point(0, 0));

    //    // Setze die Position des Overlay-Fensters passend
    //    overlay.Left = position.X;
    //    overlay.Top = position.Y;
    //    overlay.Width = webView_ZSK.ActualWidth;
    //    overlay.Height = webView_ZSK.ActualHeight;
    //  }
    //}
    // **Overlay **
    //private void UpdateOverlay()
    //{
    //  if (PresentationSource.FromVisual(this) != null && overlay != null)
    //  {
    //    // Get updated screen position
    //    System.Windows.Point position = webView_ZSK.PointToScreen(new System.Windows.Point(0, 0));

    //    // Adjust overlay window position and size dynamically
    //    overlay.Left = position.X;
    //    overlay.Top = position.Y;
    //    overlay.Width = webView_ZSK.ActualWidth;
    //    overlay.Height = webView_ZSK.ActualHeight;
    //  }
    //}

    static void CopyDirectory(string sourceDir, string destinationDir)
    {
      _log.Debug($"Copying directory from '{sourceDir}' to '{destinationDir}'");
      // Create destination directory if it doesn't exist
      Directory.CreateDirectory(destinationDir);

      // Copy all files
      foreach (string filePath in Directory.GetFiles(sourceDir))
      {
        string fileName = System.IO.Path.GetFileName(filePath);
        string destFile = System.IO.Path.Combine(destinationDir, fileName);
        System.IO.File.Copy(filePath, destFile, true); // true = overwrite if exists
      }

      // Copy all subdirectories recursively
      foreach (string subDir in Directory.GetDirectories(sourceDir))
      {
        string subDirName = System.IO.Path.GetFileName(subDir);
        string destSubDir = System.IO.Path.Combine(destinationDir, subDirName);
        CopyDirectory(subDir, destSubDir);
      }
    }

    public void SetCurrentTrainCat(string current_traincat)
    {
      _log.Debug($"Setting current train category to '{current_traincat}'");
      foreach (ComboBoxItem item in ComboBox_TrainCategories.Items)
      {
        if ((string)item.Tag == current_traincat)
        {
          ComboBox_TrainCategories.SelectedItem = item;
          break;
        }
      }
    }

    public string GetCurrentTrainCat()
    {
      _log.Debug("Getting current train category from ComboBox");
      if (ComboBox_TrainCategories.SelectedItem is ComboBoxItem item && item.Tag is string traincat)
      {
        return traincat;
      }
      return "all";
    }

    //---------------------------------------------------------------------
    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
      _log.Debug("MainWindow loaded - initializing data and UI components");
      Activate();

      _dataLoaderWindow = new DataLoaderWindow
      {
        Owner = this
      };

      //overlay = new OverlayWindow();
      //overlay.Owner = this; // Verknüpft die Fenster miteinander
      //overlay.Show();
      // Listen for Window size and position changes
      // **Overlay **
      //this.SizeChanged += (s, e) => UpdateOverlay();
      //this.LocationChanged += (s, e) => UpdateOverlay();

      // Detect when the MainWindow gets or loses focus
      //this.Activated += (s, e) => overlay.Show();
      //this.Deactivated += (s, e) => overlay.Hide();
      //PositionOverlay();

      // Check if demo timetables for driver shool are present
      string demoFplPath = System.IO.Path.Combine(Zusi.DataPath[DataPathType.DataDir], "Timetables");
      string demoFplFile = System.IO.Path.Combine(demoFplPath, "Deutschland", "Demo", "Demofahrplan_1986.fpn");
      if (!System.IO.File.Exists(demoFplFile))
      {

        string? executablePath = Process.GetCurrentProcess().MainModule?.FileName;

        string demosourcedir = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(executablePath), "Fahrschule", "Timetables");
        //CopyDirectory(demosourcedir, demoFplPath); // 8.8.7-osm.218
        try // 8.8.7-osm.218
        { // 8.8.7-osm.218
          CopyDirectory(demosourcedir, demoFplPath); // 8.8.7-osm.218
        } // 8.8.7-osm.218
        catch (Exception ex) // 8.8.7-osm.218
        { // 8.8.7-osm.218
          _log.Error("Demofahrplaene fuer die Fahrschule nicht kopiert: " + ex); // ZusiStart laeuft auch ohne sie // 8.8.7-osm.218
        } // 8.8.7-osm.218
      }
      _log.Debug("Initializing DataManager and loading data");
      DataManager.Instance.InitializeData();

      DataManager.Instance.dataLoaderWindow = _dataLoaderWindow;
      _log.Debug("Setting screen scale factor for DPI scaling");
      DataManager.Instance.ScreenScaleFactor = GetScreenScaleFactor(this);
      _log.Debug("Initializing Options dialog");
      DataManager.Instance.optionsDlg_window = new OptionsDlg();
      //_dataLoaderWindow.ShowDialog();
      get_bildfahrplanpath();
      get_zusidisplaypath();
      get_zusimeterpath();
      _log.Debug("Creating ZSK location group ID dictionary");
      createZSK_locationGroupId_dict();
      VersionVisibility = Visibility.Visible;
      _log.Debug("Checking command line arguments for auto-starting a train");
      if ((Startup.commandlineargs.Length == 3 && Startup.commandlineargs[1] == "--start"))
      {
        _log.Debug("Commandline option --start");

        string train = Startup.commandlineargs[2];
        _log.Debug($"Attempting to start train '{train}' from command line argument");

        try
        {
          train = Zusi.DataPath[0] + "Timetables\\" + train;
          ZugDatei zd = new ZugDatei(null, train);
          if (zd.Root == null)
          {
            zd.Parse();
          }
          DataManager.Instance.CurrentTrain = zd.Root;
          if (zd.Root == null)
            _log.Error($"Message: {train} not found");
          else
          {
            //starte aktuellen Zug:
            object _sender = null;
            ExecutedRoutedEventArgs _e = null;
            _log.Debug($"Starting train '{train}' from command line argument");
            OnStartTrain(_sender, _e);
          }

        }
        catch (Exception ex)
        {
          _log.Error(ex.Message);
        }
      }
      _log.Debug("Updating command texts for localization");
      UpdateCommandTexts();
      App.StartAbgeschlossen = true; // 8.8.7-osm.218

    }

    private void get_bildfahrplanpath()
    {
      _log.Debug("Getting Bildfahrplan executable path from registry");
      string registryPath = @"SOFTWARE\Zusi3\Fahrsim\Einstellungen\MenuBildfahrplanFPL";
      string registryPathSteam = @"SOFTWARE\Zusi3\Fahrsimsteam\Einstellungen\MenuBildfahrplanFPL";
      string attributeName = "Datei";
      bool isRegistered = false;
      try
      {

        using (RegistryKey key = Registry.CurrentUser.OpenSubKey(registryPath))
        {
          if (key != null)
          {
            object value = key.GetValue(attributeName);
            if (value != null)
            {
              DataManager.Instance.BildfahrplanExePath = value as string;
              isRegistered = true;
            }
          }
        }
        if (!isRegistered)
        {
          using (RegistryKey key = Registry.CurrentUser.OpenSubKey(registryPathSteam))
          {
            if (key != null)
            {
              object value = key.GetValue(attributeName);
              if (value != null)
              {
                DataManager.Instance.BildfahrplanExePath = value as string;
                isRegistered = true;
              }
            }
          }
        }
        _log.Debug($"Bildfahrplan executable path: '{DataManager.Instance.BildfahrplanExePath}'");
      }
      catch (Exception ex)
      {
        Console.WriteLine($"Error accessing registry: {ex.Message}");
      }
    }

    private void get_zusimeterpath()
    {
      _log.Debug("Getting ZusiMeter executable path from registry");
      string registryPath = @"SOFTWARE\Zusi3\Fahrsim\Einstellungen\MenuZusiMeter";
      string registryPathSteam = @"SOFTWARE\Zusi3\Fahrsimsteam\Einstellungen\MenuZusiMeter";
      string attributeName = "Datei";
      bool isRegistered = false;
      try
      {

        using (RegistryKey key = Registry.CurrentUser.OpenSubKey(registryPath))
        {
          if (key != null)
          {
            object value = key.GetValue(attributeName);
            if (value != null)
            {
              DataManager.Instance.ZusiMeterStartCmd = value as string;
              isRegistered = true;
            }
          }
        }
        if (!isRegistered)
        {
          using (RegistryKey key = Registry.CurrentUser.OpenSubKey(registryPathSteam))
          {
            if (key != null)
            {
              object value = key.GetValue(attributeName);
              if (value != null)
              {
                DataManager.Instance.ZusiMeterStartCmd = value as string;
                isRegistered = true;
              }
            }
          }
        }
        _log.Debug($"ZusiMeter executable path: '{DataManager.Instance.ZusiMeterStartCmd}'");
      }
      catch (Exception ex)
      {
        _log.Error($"Error accessing registry: {ex.Message}");
      }
    }

    public string get_zusidisplaypath()
    {
      _log.Debug("Getting ZusiDisplay executable path based on Zusi installation directory");
      try
      {
        string zusiexe_path = System.IO.Path.GetDirectoryName(Zusi.Executable);
        string zusidisplay_path = System.IO.Path.Combine(zusiexe_path, @"_Tools\ZusiDisplay\");
        string zusidisplay_startcmd = zusidisplay_path + @"ZusiDisplay.64.exe";
        DataManager.Instance.ZusiDisplayStartCmd = zusidisplay_startcmd;
        _log.Debug($"ZusiDisplay executable path: '{DataManager.Instance.ZusiDisplayStartCmd}'");
        return zusidisplay_startcmd;
      }
      catch (Exception ex)
      {
        _log.Error($"Error accessing registry: {ex.Message}");
        return "";
      }
    }

    //---------------------------------------------------------------------
    private void DataManager_DecoTrainsAllowed(object? sender, EventArgs e)
    {
      CollectionViewSource.GetDefaultView(tvPassengerTrains.ItemsSource).Refresh();
      //CollectionViewSource.GetDefaultView(tvFreightTrains.ItemsSource).Refresh();
      //CollectionViewSource.GetDefaultView(tvFoundPassengerTrains.ItemsSource).Refresh();
      //CollectionViewSource.GetDefaultView(tvFoundFreightTrains.ItemsSource).Refresh();
    }


    //---------------------------------------------------------------------
    public void DataManager_RefreshFilter(object? sender, EventArgs e)
    {
      if (tvPassengerTrains != null)
        CollectionViewSource.GetDefaultView(tvPassengerTrains.ItemsSource).Refresh();
    }

    //---------------------------------------------------------------------
    private void DataManager_NotifyDataLoadStarted(object sender, NotifyDataLoadStartedEventArgs e)
    {
      _dataLoaderWindow.SetLoaderType(e.LoaderType);
    }

    //---------------------------------------------------------------------
    private void DataManager_NotifyDataLoadCompleted(object sender, EventArgs e)
    {
      _dataLoaderWindow.Close();
      //FadeOut(rctMask, 600, null);
      //FadeIn(brdMain, 600);
      MainBorderVisibility = Visibility.Visible;
      StatusBarVisibility = Visibility.Visible;
    }

#if false
        //---------------------------------------------------------------------
        private void DataManager_ProgressChanged(object sender, ZusiStart.Data.ProgressChangedEventArgs e)
        {
            Dispatcher.Invoke(() => _dataLoaderWindow.Progress += e.Step);
        }
#endif

    //---------------------------------------------------------------------
    private void DataManager_SelectedTimeTableChanged(object sender, EventArgs e)
    {
      _log.Debug("DataManager selected timetable changed - refreshing train lists");
      CollectionViewSource.GetDefaultView(tvPassengerTrains.ItemsSource).Refresh();
      //CollectionViewSource.GetDefaultView(tvFreightTrains.ItemsSource).Refresh();
    }

    //---------------------------------------------------------------------
    private void OnExitGame(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Exit Game command - closing MainWindow");
      Close();
    }

    //---------------------------------------------------------------------
    private void OnCanMinimize(object sender, CanExecuteRoutedEventArgs e)
    {
      e.CanExecute = WindowState != WindowState.Minimized;
    }

    //---------------------------------------------------------------------
    private void OnMinimize(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Minimize command - minimizing MainWindow");
      WindowState = WindowState.Minimized;
    }

    public void NotifyCanExecuteChanged()
    {
      CommandManager.InvalidateRequerySuggested();
    }

    //---------------------------------------------------------------------
    private void OnCanFavoriteTrainsPage(object sender, CanExecuteRoutedEventArgs e)
    {
      int n = (DataManager.Instance.RecentTrains?.Count ?? 0);
      e.CanExecute = n > 0;
    }

    //---------------------------------------------------------------------
    private void OnFavoriteTrainsPage(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Favorite Trains Page command - showing recent trains");
      DataManager.Instance.CurrentTrain = null;
      DataManager.Instance.SelectedRecentTrain = null;
      MainBorderVisibility = Visibility.Collapsed;
      SearchBorderVisibility = Visibility.Collapsed;
      RecentTrainsBorderVisibility = Visibility.Visible;
      MainWebBorderVisibility = Visibility.Collapsed;
    }

    //---------------------------------------------------------------------
    private void OnCanAddFavoriteTrain(object sender, CanExecuteRoutedEventArgs e)
    {
      e.CanExecute = DataManager.Instance.CurrentTrain != null;
    }

    //---------------------------------------------------------------------
    private void OnAddFavoriteTrain(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Add Favorite Train command - adding current train to recent trains");
      Zug zug = DataManager.Instance.CurrentTrain;
      string timeTablefilename = zug.FahrplanDatei.FullPath;

      string timeTableName = System.IO.Path.GetFileNameWithoutExtension(timeTablefilename);
      DataManager.Instance.RecentTrains.Add(new RecentTrain(zug, timeTableName));
      DataManager.Instance.RecentTrains.Save();
    }

    //---------------------------------------------------------------------
    private void OnEditFavoriteComment(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Edit Favorite Comment command - toggling comment edit mode for selected recent train");
      RecentTrain rt = DataManager.Instance.SelectedRecentTrain;

      rt.CommentEdit = !rt.CommentEdit;
      if (rt.CommentEdit)
      {
        EditFavoriteCommentCommand.Text = LocalizationManager.Translate("Kommentar speichern");
        EditCommentButtonText = EditFavoriteCommentCommand.Text;



        string comment = rt.Comment;
        if (string.IsNullOrEmpty(comment))
        {
          rt.Comment = rt.Train.Gattung + rt.Train.Nummer;
        }
      }
      else
      {
        EditFavoriteCommentCommand.Text = LocalizationManager.Translate("Kommentar bearbeiten");
        EditCommentButtonText = EditFavoriteCommentCommand.Text;
      }
      DataManager.Instance.RecentTrains.Save();

      // UI-Update erzwingen
      var view = CollectionViewSource.GetDefaultView(DataManager.Instance.RecentTrains);
      view.Refresh();
    }

    //---------------------------------------------------------------------
    private void OnCanDelFavoriteTrain(object sender, CanExecuteRoutedEventArgs e)
    {
      if (DataManager.Instance.SelectedRecentTrain != null)
      {
        e.CanExecute = DataManager.Instance.SelectedRecentTrain.Train != null;
      }
      else
      {
        e.CanExecute = false;
      }
    }

    //---------------------------------------------------------------------
    private void OnDelFavoriteTrain(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Delete Favorite Train command - removing selected recent train from recent trains");
      //Zug zug = DataManager.Instance.SelectedRecentTrain.Train; // 8.8.7-osm.216

      //int index = 0; // 8.8.7-osm.216
      //bool found = false; // 8.8.7-osm.216
      //foreach (RecentTrain train in DataManager.Instance.RecentTrains) // 8.8.7-osm.216
      //{ // 8.8.7-osm.216
      //  if (train.Train.Nummer == zug.Nummer) // 8.8.7-osm.216
      //  { // 8.8.7-osm.216
      //    found = true; // 8.8.7-osm.216
      //    break; // 8.8.7-osm.216
      //  } // 8.8.7-osm.216
      //  index++; // 8.8.7-osm.216
      //} // 8.8.7-osm.216
      //if (found) // 8.8.7-osm.216
      //{ // 8.8.7-osm.216
      //  DataManager.Instance.RecentTrains.RemoveAt(index); // 8.8.7-osm.216
      //  DataManager.Instance.RecentTrains.Save(); // 8.8.7-osm.216
      //} // 8.8.7-osm.216
      // den gewaehlten Favoriten selbst entfernen, nicht den ersten mit gleicher Zugnummer
      RecentTrain rt = DataManager.Instance.SelectedRecentTrain; // 8.8.7-osm.216
      if (rt != null && DataManager.Instance.RecentTrains.Contains(rt)) // 8.8.7-osm.216
      { // 8.8.7-osm.216
        DataManager.Instance.RecentTrains.Remove(rt); // 8.8.7-osm.216
        DataManager.Instance.RecentTrains.Save(); // 8.8.7-osm.216
      } // 8.8.7-osm.216
    }
    //---------------------------------------------------------------------
    private void OnSearchPage(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Search Page command - showing search page");
      DataManager.Instance.CurrentTrain = null;
      DataManager.Instance.SelectedRecentTrain = null;
      DataManager.Instance.CurrentTrainItem = null;
      MainBorderVisibility = Visibility.Collapsed;
      MainWebBorderVisibility = Visibility.Collapsed;
      SearchBorderVisibility = Visibility.Visible;
      RecentTrainsBorderVisibility = Visibility.Collapsed;

      //if (DataManager.Instance.FilteredVehicles == null)
      //{
      //  //DataManager.Instance.OnNotifyDataLoadStarted(LoaderType.LoadComplete);
      //  DataManager.Instance.FilteredVehicles = DataManager.Instance.FilterVehicles();

      //  DataManager.Instance.CountFilteredVehicles = DataManager.Instance.FilteredVehicles.Count();
      //  //DataManager.Instance.OnNotifyDataLoadCompleted();
      //}

    }

    //---------------------------------------------------------------------
    private void OnTimeTablePage(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Time Table Page command - showing main page");
      DataManager.Instance.CurrentTrain = null;
      DataManager.Instance.SelectedRecentTrain = null;
      DataManager.Instance.CurrentTrainItem = null;
      MainBorderVisibility = Visibility.Visible;
      MainWebBorderVisibility = Visibility.Collapsed;
      SearchBorderVisibility = Visibility.Collapsed;
      RecentTrainsBorderVisibility = Visibility.Collapsed;
    }

    //---------------------------------------------------------------------
    private void OnCanStartFavTrain(object sender, CanExecuteRoutedEventArgs e)
    {
      bool canExecute = Properties.Settings.Default.TrainStartMode != 1 || ZusiSim.CanStart;
      e.CanExecute = canExecute && DataManager.Instance.SelectedRecentTrain != null;
    }

    //---------------------------------------------------------------------
    private void OnCanStartTrain(object sender, CanExecuteRoutedEventArgs e)
    {
      bool canExecute = Properties.Settings.Default.TrainStartMode != 1 || ZusiSim.CanStart;
      e.CanExecute = (canExecute && DataManager.Instance.CurrentTrain != null) || (DataManager.Instance.options != null && DataManager.Instance.options.RemoteZusi);
    }

    //---------------------------------------------------------------------
    private void OnCanSearchPage(object sender, CanExecuteRoutedEventArgs e)
    {
      e.CanExecute = DataManager.Instance.AllVehicles_loaded;
    }

    private bool? ZusiTCPServerenabled()
    {
      _log.Debug("Checking if Zusi TCP Server is enabled in registry");
      //bool flag_error = false; // 8.8.6-osm.168 unbenutzt
      //bool flag_zusiSteamkey_found = false; // 8.8.6-osm.168 unbenutzt
      //bool flag_Zusikey_found = false; // 8.8.6-osm.168 unbenutzt
      string zusikeyval = "Software\\Zusi3\\Fahrsim\\Einstellungen";
      string zusiSteamkeyval = "Software\\Zusi3\\FahrsimSteam\\Einstellungen";
      RegistryKey registryKey = null;
      RegistryKey registryKey_Steam = null;
      int NetzwerkServerAutom_value = 0;
      try
      {
        using (Registry.CurrentUser.OpenSubKey(zusikeyval, writable: true))
        {
          _log.Info("ZusiTCPServerenabled key " + zusikeyval + " found");
          //flag_Zusikey_found = true; // 8.8.6-osm.168 unbenutzt
          registryKey = Registry.CurrentUser.OpenSubKey(zusikeyval, writable: true);
          if (registryKey != null)
          {
            _log.Info("ZusiTCPServerenabled key " + zusikeyval + " found");
            NetzwerkServerAutom_value = (int)registryKey.GetValue("NetzwerkServerAutom");
            _log.Info("ZusiTCPServerenabled keydata " + NetzwerkServerAutom_value);
          }
        }
      }
      catch
      {
        //flag_Zusikey_found = false; // 8.8.6-osm.168 unbenutzt
        _log.Info("ZusiTCPServerenabled key " + zusikeyval + " Not found");
      }

      if (NetzwerkServerAutom_value != 1) // check for Steam version
      {
        try
        {
          using (Registry.CurrentUser.OpenSubKey(zusiSteamkeyval, writable: true))
          {
            _log.Info("ZusiTCPServerenabled key " + zusikeyval + " found");
            //flag_zusiSteamkey_found = true; // 8.8.6-osm.168 unbenutzt
            registryKey_Steam = Registry.CurrentUser.OpenSubKey(zusiSteamkeyval, writable: true);
            if (registryKey_Steam != null)
            {
              _log.Info("ZusiTCPServerenabled key " + zusiSteamkeyval + " found");
              NetzwerkServerAutom_value = (int)registryKey_Steam.GetValue("NetzwerkServerAutom");
              _log.Info("ZusiTCPServerenabled keydata " + NetzwerkServerAutom_value);
            }
          }
        }
        catch
        {
          //flag_zusiSteamkey_found = false; // 8.8.6-osm.168 unbenutzt
          _log.Info("ZusiTCPServerenabled key " + zusiSteamkeyval + " Not found");
        }
      }
      if (NetzwerkServerAutom_value != 1)
      {
        MessageBoxResult result = System.Windows.MessageBox.Show(LocalizationManager.Translate("Der ZUSI TCP Netzwerkserver ist NICHT eingeschaltet. Soll der ZUSI TCP Netwerkserver eingeschaltet werden?\n\nJa: TCP Server wird eingeschaltet \nNein: ZUSI wird mit Kommandozeile gestartet \nAbbrechen: Start wird abgebrochen"), LocalizationManager.Translate("Fehler beim Starten von Zug mit TCP Fahrpultschnittstelle"), MessageBoxButton.YesNoCancel);
        switch (result)
        {
          case MessageBoxResult.Yes:
            if (registryKey != null)
            {
              registryKey.SetValue("NetzwerkServerAutom", 1, RegistryValueKind.DWord);
              _log.Info("ZusiTCPServerenabled NetzwerkServerAutom set to 1");
              return true;
            }
            if (registryKey_Steam != null)
            {
              registryKey_Steam.SetValue("NetzwerkServerAutom", 1, RegistryValueKind.DWord);
              _log.Info("ZusiTCPServerenabled NetzwerkServerAutom set to 1");
              return true;
            }
            //break; // 8.8.7-osm.214
            _log.Error("Der Zusi-TCP-Server konnte nicht eingeschaltet werden (Registry-Eintrag fehlt)"); // 8.8.7-osm.214
            MessageBox.Show(LocalizationManager.Translate("Der ZUSI TCP Netzwerkserver konnte nicht eingeschaltet werden. Der Zug wird über die Kommandozeile gestartet."), "ZusiStart", MessageBoxButton.OK, MessageBoxImage.Warning); // 8.8.7-osm.214
            return false; // 8.8.7-osm.214
          case MessageBoxResult.No:
            return false;
            //break; // 8.8.6-osm.168
          case MessageBoxResult.Cancel:
            return null;
            //break; // 8.8.6-osm.168
        }
        return null;
      }
      else
      {
        return true;
      }


    }

    //---------------------------------------------------------------------
    public void OnStartFavTrain(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Start Favorite Train command - starting selected recent train");
      //Zug zug = DataManager.Instance.SelectedRecentTrain.Train; // 8.8.7-osm.218
      Zug zug = DataManager.Instance.SelectedRecentTrain?.Train; // 8.8.7-osm.218
      OnStartTrain(zug);
    }

    //---------------------------------------------------------------------
    public void OnStartTrain(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Start Train command - starting current train");
      Zug zug = DataManager.Instance.CurrentTrain;
      OnStartTrain(zug);
    }

    public static void DoEvents()
    {
      var frame = new DispatcherFrame();
      Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background,
          new DispatcherOperationCallback(delegate (object f)
          {
            ((DispatcherFrame)f).Continue = false;
            return null;
          }), frame);
      Dispatcher.PushFrame(frame);
    }

    //---------------------------------------------------------------------
    //public void OnStartTrain(Zug zug) // 8.8.7-osm.233
    // startstelle: Fahrt erst ab diesem Signal beginnen, null = ganzer Zuglauf
    //public void OnStartTrain(Zug zug, Startstelle? startstelle = null) // 8.8.7-osm.233 // 8.8.7-osm.245
    // ende: Fahrt schon dort beenden, null = bis zum Ende des Fahrplans // 8.8.7-osm.245
    public void OnStartTrain(Zug zug, Startstelle? startstelle = null, Endstelle? ende = null) // 8.8.7-osm.245
    {
      //_log.Debug($"Starting train: {zug.Gattung} {zug.Nummer} - checking timetable and starting options"); // 8.8.7-osm.218
      if (zug == null && !DataManager.Instance.options.RemoteZusi) // entfernter Zusi: Start ohne Zugauswahl moeglich // 8.8.7-osm.218
      { // 8.8.7-osm.218
        _log.Info("Zugstart ohne ausgewaehlten Zug"); // 8.8.7-osm.218
        MessageBox.Show(this, LocalizationManager.Translate("Bitte zuerst einen Zug auswählen."), "ZusiStart", MessageBoxButton.OK, MessageBoxImage.Information); // 8.8.7-osm.218
        return; // 8.8.7-osm.218
      } // 8.8.7-osm.218
      _log.Debug($"Starting train: {zug?.Gattung} {zug?.Nummer} - checking timetable and starting options"); // 8.8.7-osm.218
      if (_fahrpult.FahrtLaeuft) // 8.8.7-osm.186: laufende Fahrt wird beim Zugwechsel beendet
      {
        var antwort = MessageBox.Show(this, // 8.8.7-osm.186
          //string.Format(LocalizationManager.Translate("In Zusi läuft noch eine Fahrt. Diese Fahrt beenden und Zug {0} {1} starten?"), zug.Gattung, zug.Nummer), // 8.8.7-osm.186 // 8.8.7-osm.218
          string.Format(LocalizationManager.Translate("In Zusi läuft noch eine Fahrt. Diese Fahrt beenden und Zug {0} {1} starten?"), zug?.Gattung, zug?.Nummer), // 8.8.7-osm.218
          "ZusiStart", MessageBoxButton.YesNo, MessageBoxImage.Question); // 8.8.7-osm.186
        _log.Info($"Zugstart waehrend laufender Fahrt: Rueckfrage beantwortet mit {antwort}"); // 8.8.7-osm.186
        if (antwort != MessageBoxResult.Yes) // 8.8.7-osm.186
        {
          return; // 8.8.7-osm.186
        }
      }
      try
      {
        //TimeTable timeTable = DataManager.Instance.GetTimeTableOfTrain(zug);
        //if (timeTable == null)
        //{
        //  TimeTableFile timetablefile = new TimeTableFile(zug.FahrplanDatei.FullPath);
        //  timetablefile.Parse();
        //  timeTable = timetablefile.Root;
        //}

        //ZusiDocumentBase? doc = timeTable?.GetDocument();

        string CurrentTrainCat = (ComboBox_TrainCategories.SelectedItem as ComboBoxItem)?.Tag as string ?? "all";

        switch (CurrentTrainCat)
        {
          case "all":
            DataManager.Instance.LODZugList = "0123";
            break;
          case "many":
            DataManager.Instance.LODZugList = "123";
            break;
          case "important":
            DataManager.Instance.LODZugList = "23";
            break;
          case "minimal":
            DataManager.Instance.LODZugList = "3";
            break;
          case "none":
            DataManager.Instance.LODZugList = "";
            break;
        }


        if (DataManager.Instance.options.RemoteZusi)
        {
          // start train remote

          //HideWindow(nohide: true);

          // ... via TCP interface
          bool? TCPserver = ZusiTCPServerenabled();
          if (TCPserver == null)
            return;
          if (TCPserver == true)
          {
            //TimeTable tt = DataManager.Instance.GetTimeTableOfTrain(zug);
            //string timetablefilename = "";
            //if (tt != null)
            //{
            //  timetablefilename = tt.GetDocument().Filename;
            //}
            //else
            //{
            //  timetablefilename = zug.FahrplanDatei.FullPath;
            //}

            bool onlymonitor = true; // onlymonitor is always true

            if (Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift))
            {
              onlymonitor = true;
            }

            TrainStartInfo tsi = new() { TimetableFile = "", TrainNumber = "" };
            _fahrpult.TryStartTrain(tsi, zusiremote: true, onlymonitor: onlymonitor);

          }

          if (FeatureManager.feature_enabled(FeatureManager.Features.Tracking))
          {
            // *HLI* DataManager.Instance.zusiMeterControl.assign_fahrpult(_fahrpult);
            Fahrpult_DataProcessor(); //**HLI**
          }
          if (Properties.Settings.Default.StartBildfahrplan == 0)
          {
            StartZusiBildFahrplan();
          }
          if (Properties.Settings.Default.StartFIS == 0 && DataManager.Instance.FIS_available)
          {
            StartZusiDisplay();
          }
          if (Properties.Settings.Default.StartZusiMeter == 0)
          {
            StartZusiMeter();
          }
        }
        else
        {
          // vor dem Optimieren und vor dem Verstecken des Fensters fragen, damit "Abbrechen" den Start wirklich abbricht
          bool? TCPserver = false; // 8.8.7-osm.214
          if (Properties.Settings.Default.TrainStartMode == 0) // 8.8.7-osm.214
          { // 8.8.7-osm.214
            TCPserver = ZusiTCPServerenabled(); // 8.8.7-osm.214
            if (TCPserver == null) // 8.8.7-osm.214
            { // 8.8.7-osm.214
              _log.Info("Zugstart abgebrochen (Zusi-TCP-Server nicht eingeschaltet)"); // 8.8.7-osm.214
              return; // 8.8.7-osm.214
            } // 8.8.7-osm.214
          } // 8.8.7-osm.214

          TimeTable timeTable = DataManager.Instance.GetTimeTableOfTrain(zug);
          if (timeTable == null)
          {
            TimeTableFile timetablefile = new TimeTableFile(zug.FahrplanDatei.FullPath);
            timetablefile.Parse();
            timeTable = timetablefile.Root;
          }

          ZusiDocumentBase? doc = timeTable?.GetDocument();

          //if (Properties.Settings.Default.OptimiseSchedule == 0) // 8.8.7-osm.233
          //if (Properties.Settings.Default.OptimiseSchedule == 0 || startstelle != null) // gekuerzt wird nur der temporaere Fahrplan // 8.8.7-osm.233 // 8.8.7-osm.245
          ZusiLiveDaten.LaufwegAmStart = 0; // ganzer Zuglauf; BuildTempTimeTable setzt ihn beim Abschnitt // 8.8.7-osm.246
          if (Properties.Settings.Default.OptimiseSchedule == 0 || startstelle != null || ende != null) // gekuerzt wird nur der temporaere Fahrplan // 8.8.7-osm.245
          {

            //System.Windows.Application.Current.Dispatcher.Invoke(() =>
            //{
            //  DataManager.Instance.LoadingStatus = LocalizationManager.Translate("Fahrplan wird optimiert... Dies kann je nach Fahrplangröße einige Zeit dauern.");
            //});
            Statuszeile_Fahrplaene.Visibility = Visibility.Collapsed;
            DataManager.Instance.LoadingStatus = LocalizationManager.Translate("Fahrplan wird optimiert... ") + LocalizationManager.Translate($"Dies kann je nach Fahrplangröße einige Zeit dauern. Anzahl Züge: {timeTable.Trains.Count}");
            // UI bekommt Zeit zum Rendern
            DoEvents();

            string tmpTimeTableFileName = "";
            string tempzugfilename = "";

            //tempzugfilename = DataManager.Instance.BuildTempTimeTable(zug, timeTable, out tmpTimeTableFileName); // 8.8.7-osm.236
            //if (startstelle != null && !string.IsNullOrEmpty(tempzugfilename)) // 8.8.7-osm.233 // 8.8.7-osm.236
            //{ // 8.8.7-osm.233 // 8.8.7-osm.236
            //  StartAbSignal.KuerzeDateien(new[] { tmpTimeTableFileName, tempzugfilename }, zug.Gattung, zug.Nummer, startstelle); // 8.8.7-osm.233 // 8.8.7-osm.236
            //} // 8.8.7-osm.233 // 8.8.7-osm.236
            //tempzugfilename = DataManager.Instance.BuildTempTimeTable(zug, timeTable, out tmpTimeTableFileName, startstelle); // kuerzt den Zug vor der Optimierung // 8.8.7-osm.236 // 8.8.7-osm.241
            //tempzugfilename = DataManager.Instance.BuildTempTimeTable(zug, timeTable, out tmpTimeTableFileName, startstelle, einzeldateien: TCPserver != true); // kuerzt den Zug vor der Optimierung // 8.8.7-osm.241 // 8.8.7-osm.245
            tempzugfilename = DataManager.Instance.BuildTempTimeTable(zug, timeTable, out tmpTimeTableFileName, startstelle, einzeldateien: TCPserver != true, ende: ende); // kuerzt den Zug vor der Optimierung // 8.8.7-osm.245

            if (!string.IsNullOrEmpty(tempzugfilename))
            {
              // start train
              FrictionSettingsPopupVisible = false;
              //System.Windows.Application.Current.Dispatcher.Invoke(() =>
              //{
              //  DataManager.Instance.LoadingStatus =
              //    LocalizationManager.Translate($"Ausgewählter Zug wird gestartet - Optimierung: {DataManager.Instance.original_traincount} -> {DataManager.Instance.optimised_traincount} - Startzeit: {DataManager.Instance.original_starttime.ToString()} -> {DataManager.Instance.optimized_starttime.ToString()}");
              //});

              if (DataManager.Instance.original_modulecount > 0)

                DataManager.Instance.LoadingStatus = LocalizationManager.Translate($"Ausgewählter Zug {zug.Gattung} {zug.Nummer} gestartet - Optimierung: Züge {DataManager.Instance.original_traincount} -> {DataManager.Instance.optimised_traincount} - Startzeit {DataManager.Instance.original_starttime.ToString()} -> {DataManager.Instance.optimized_starttime.ToString()} - Module {DataManager.Instance.original_modulecount.ToString()} -> {DataManager.Instance.optimized_modulecount.ToString()}");

              else
                DataManager.Instance.LoadingStatus = LocalizationManager.Translate($"Ausgewählter Zug {zug.Gattung} {zug.Nummer} gestartet - Optimierung: Züge {DataManager.Instance.original_traincount} -> {DataManager.Instance.optimised_traincount} - Startzeit {DataManager.Instance.original_starttime.ToString()} -> {DataManager.Instance.optimized_starttime.ToString()}");

              HideWindow();

              if (Properties.Settings.Default.TrainStartMode == 0)
              {
                // ... via TCP interface
                //bool? TCPserver = ZusiTCPServerenabled(); // 8.8.7-osm.214

                //if (TCPserver != null && TCPserver == true) // 8.8.7-osm.214
                if (TCPserver == true) // 8.8.7-osm.214
                {
                  TrainStartInfo tsi = new() { TimetableFile = tmpTimeTableFileName, TrainNumber = zug.Nummer };

                  _fahrpult.TryStartTrain(tsi);
                }
                else
                {
                  // ... commandline
                  ZusiSim.Start(tempzugfilename);
                }
              }
              else
              {
                // ... commandline
                ZusiSim.Start(tempzugfilename);
              }
              if (DataManager.Instance.RO_show_optimised_Streckenmodule)
              {
                UpdateRouteGraph2(doc.Filename);
              }

              if (FeatureManager.feature_enabled(FeatureManager.Features.Tracking))
              {
                // *HLI* DataManager.Instance.zusiMeterControl.assign_fahrpult(_fahrpult);
                Fahrpult_DataProcessor(); //**HLI**
              }
              if (Properties.Settings.Default.StartBildfahrplan == 0)
              {
                StartZusiBildFahrplan(tempzugfilename, tmpTimeTableFileName);
              }
              if (Properties.Settings.Default.StartFIS == 0 && DataManager.Instance.FIS_available)
              {
                StartZusiDisplay();
              }
              if (Properties.Settings.Default.StartZusiMeter == 0)
              {
                StartZusiMeter();
              }
            }
          }
          else
          {
            // start train

            HideWindow();

            //HideWindow();
            if (Properties.Settings.Default.TrainStartMode == 0)
            {
              // ... via TCP interface
              //bool? TCPserver = ZusiTCPServerenabled(); // 8.8.7-osm.214
              //if (TCPserver == null) // 8.8.7-osm.214
                //return; // 8.8.7-osm.214
              if (TCPserver == true)
              {
                TimeTable tt = DataManager.Instance.GetTimeTableOfTrain(zug);
                string timetablefilename = "";
                if (tt != null)
                {
                  timetablefilename = tt.GetDocument().Filename;
                }
                else
                {
                  timetablefilename = zug.FahrplanDatei.FullPath;
                }
                TrainStartInfo tsi = new() { TimetableFile = timetablefilename, TrainNumber = zug.Nummer };
                _fahrpult.TryStartTrain(tsi);
              }
              else
              {
                // ... commandline
                ZusiSim.Start(zug.GetDocument().Filename);
              }
            }
            else
            {
              // ... commandline
              ZusiSim.Start(zug.GetDocument().Filename);
            }
            if (FeatureManager.feature_enabled(FeatureManager.Features.Tracking))
            {
              // *HLI* DataManager.Instance.zusiMeterControl.assign_fahrpult(_fahrpult);
              Fahrpult_DataProcessor(); //**HLI**
            }
            if (Properties.Settings.Default.StartBildfahrplan == 0)
            {
              StartZusiBildFahrplan();
            }
            if (Properties.Settings.Default.StartFIS == 0 && DataManager.Instance.FIS_available)
            {
              StartZusiDisplay();
            }
            if (Properties.Settings.Default.StartZusiMeter == 0)
            {
              StartZusiMeter();
            }
          }
        }
      }
      catch (Exception ex)
      {
        //_log.Error(ex.ToString()); // 8.8.7-osm.220
        ShowWindow();
        Meldung.Zeige(LocalizationManager.Translate("Der Zug konnte nicht gestartet werden. Einzelheiten stehen in der Logdatei (Info > Logdatei öffnen)."), ex); // 8.8.7-osm.220
      }
    }

    //---------------------------------------------------------------------
    // Aufruf aus Fahrpult, auch aus Hintergrund-Threads: Hauptfenster wieder zeigen
    public void ZugstartGescheitert() // 8.8.7-osm.220
    { // 8.8.7-osm.220
      Dispatcher.BeginInvoke(new Action(() => ShowWindow())); // 8.8.7-osm.220
    } // 8.8.7-osm.220

    //---------------------------------------------------------------------
    private void Fahrpult_ClientConnected(object sender, ClientConnectedEventArgs e)
    {
      _log.Debug("Fahrpult client connected - processing connection status");
      //_log.Debug($"throttle connected ({e.ClientAccepted}, {e.NeededDataAccepted})");

      //if (e.ClientAccepted)
      //{
      //  Status |= 1;
      //}
      //if (e.NeededDataAccepted)
      //{
      //  Status |= 2;
      //}

      //lock (_lock)
      //{
      //  _pendingStart = false;
      //  if (_pendingTrain != null)
      //  {
      //    StartTrain(_pendingTrain.Value);
      //    _pendingTrain = null;
      //  }
      //}
    }

    public void Fahrpult_FtdDataReceived(object sender, FtdDataReceivedEventArgs e)
    {
      if (!FeatureManager.feature_enabled(FeatureManager.Features.Tracking)) // ohne Tracking laeuft Fahrpult_DataProcessor nicht: nur der Fahrtenschreiber braucht die Daten // 8.8.6-osm.141
      { // 8.8.6-osm.141
        System.Windows.Application.Current?.Dispatcher.BeginInvoke(() => ZusiLiveDaten.Verarbeite(e)); // 8.8.6-osm.141
        return; // 8.8.6-osm.141
      } // 8.8.6-osm.141
      _dataQueue.Enqueue((EventArgs)e);
      _dataWakeUp.Set();
    }

    public void Fahrpult_ProgDataReceived(object sender, ProgDataReceivedEventArgs e)
    {
      _dataQueue.Enqueue((EventArgs)e);
      _dataWakeUp.Set();
    }

    public void Fahrpult_Disconnected(object sender, EventArgs e)
    {
      _log.Debug("Fahrpult disconnected - showing MainWindow");
      System.Windows.Application.Current.Dispatcher.Invoke(() => ZusiLiveDaten.Verbindung(false)); // 8.8.6-osm.141
      System.Windows.Application.Current.Dispatcher.Invoke(() => ShowWindow());
    }

    public void Fahrpult_Connected(object sender, EventArgs e)
    {
      _log.Debug("Fahrpult connected - hiding MainWindow");
      System.Windows.Application.Current.Dispatcher.Invoke(() => ZusiLiveDaten.Verbindung(true)); // 8.8.6-osm.141
      System.Windows.Application.Current.Dispatcher.Invoke(() => HideWindow(nohide: true));
    }

    public System.Windows.Point UTM2LatLon()
    {
      double utmX = _utmX + _xkoordinate / 1000.0;
      double utmY = _utmY + _ykoordinate / 1000.0;

      int southhemi = 0;
      //if (_zoneField < 'N')
      //  southhemi = 1;

      double lat = 0;
      double lon = 0;
      ZusiStart.Miscellaneous.UTM.UtmToLatLon(utmX * 1000, utmY * 1000, _zone, southhemi, out lat, out lon);

      return new System.Windows.Point(lon, lat);
    }

    public System.Windows.Point UTM2LatLon2()
    {
      double utmX = _utmX + _xkoordinate / 1000.0;
      double utmY = _utmY + _ykoordinate / 1000.0;
      //_utmX = x.GetAttrValue("UTM_WE", 0);
      //_utmY = x.GetAttrValue("UTM_NS", 0);
      //_zone = x.GetAttrValue("UTM_Zone", 0);
      //_zone2 = x.GetAttrValue("UTM_Zone2", "");
      _zoneField = ((!string.IsNullOrEmpty(_zone2)) ? _zone2[0] : '\0');
      bool IsNorth = (_zoneField >= 'N');

      double num = -0.00066286966871111107;
      double num2 = -0.0003868060578;
      double sm_a = 6378137.0;
      double sm_b = 6356752.314245;
      double x = Math.Pow(Math.Pow(sm_a, 2.0) - Math.Pow(sm_b, 2.0), 0.5) / sm_b;
      double num5 = Math.Pow(x, 2.0);
      double num6 = Math.Pow(sm_a, 2.0) / sm_b;
      double num7 = utmX * 1000 - 500000;
      double num8 = (IsNorth ? (utmY * 1000) : (utmY * 1000 - 10000000));
      double num9 = (double)_zone * 6.0 - 183.0;
      double num10 = num8 / (sm_a * 0.9996);
      double num11 = num6 / Math.Pow(1.0 + num5 * Math.Pow(Math.Cos(num10), 2.0), 0.5) * 0.9996;
      double num12 = num7 / num11;
      double num13 = Math.Sin(2.0 * num10);
      double num14 = num13 * Math.Pow(Math.Cos(num10), 2.0);
      double num15 = num10 + num13 / 2.0;
      double num16 = (3.0 * num15 + num14) * 0.25;
      double num17 = (5.0 * num16 + Math.Pow(num14 * Math.Cos(num10), 2.0)) / 3.0;
      double num18 = 0.75 * num5;
      double num19 = 1.6666666666666667 * Math.Pow(num18, 2.0);
      double num20 = 1.2962962962962963 * Math.Pow(num18, 3.0);
      double num21 = 0.9996 * num6 * (num10 - num18 * num15 + num19 * num16 - num20 * num17);
      double num22 = (num8 - num21) / num11;
      double num23 = num5 * Math.Pow(num12, 2.0) * 0.5 * Math.Pow(Math.Cos(num10), 2.0);
      double num24 = num12 * (1.0 - num23 / 3.0);
      double num25 = num22 * (1.0 - num23) + num10;
      double num26 = (Math.Exp(num24) - Math.Exp(0.0 - num24)) * 0.5;
      double num27 = Math.Atan(num26 / Math.Cos(num25));
      double num28 = Math.Atan(Math.Cos(num27) * Math.Tan(num25));
      return new System.Windows.Point(Sovoma.WPF.MathEx.Math2D.Degrees(num27) + num9 + num2, Sovoma.WPF.MathEx.Math2D.Degrees(num10 + (1.0 + num5 * Math.Pow(Math.Cos(num10), 2.0) - 1.5 * num5 * Math.Sin(num10) * Math.Cos(num10) * (num28 - num10)) * (num28 - num10)) + num);
    }

    private async void Fahrpult_DataProcessor()
    {
      if (_dataProcessorLaeuft) // eine Schleife fuer den ganzen Programmlauf genuegt // 8.8.7-osm.220
        return; // 8.8.7-osm.220
      _dataProcessorLaeuft = true; // 8.8.7-osm.220
      _log.Debug("Fahrpult_DataProcessor gestartet"); // 8.8.7-osm.220
      await System.Threading.Tasks.Task.Run((Action)(() =>
      {
        while (!_dataCancellation)
        {
          this._dataWakeUp.WaitOne();
          if (_dataCancellation)
            break;
          try // 8.8.7-osm.220
          { // 8.8.7-osm.220
          this.Dispatcher.Invoke((Action)(() =>
        {
          EventArgs result;
          while (this._dataQueue.TryDequeue(out result))
          {
            try // 8.8.7-osm.220
            { // 8.8.7-osm.220
            bool koordinates_changed = false;
            //DataManager.Instance.zusiMeterControl.ZusiMeter_DataProcessor(result);
            FtdDataReceivedEventArgs f = result as FtdDataReceivedEventArgs;
            if (f != null)
            {
              ZusiLiveDaten.Verarbeite(f); // Fahrtenschreiber im Bildfahrplan // 8.8.6-osm.141
              //this._gauges.ForEach((Action<IGauge>)(g => g.SetFtdData(f)));
              foreach (FtdIdValuePair p in f.Values)
              {
                switch (p.ID)
                {
                  case ZFtdID.UTM_RefX:
                    _utmX = p.GetValue<int>();
                    break;
                  case ZFtdID.UTM_RefY:
                    _utmY = p.GetValue<int>();
                    break;
                  case ZFtdID.UTM_Zone:
                    _zone = p.GetValue<int>();
                    break;
                  case ZFtdID.UTM_Zone2:
                    _zone2 = "U"; // p.GetValue<string>();
                    break;
                  case ZFtdID.xKoordinate:
                    _xkoordinate = p.GetValue<int>();
                    koordinates_changed = true;
                    break;
                  case ZFtdID.yKoordinate:
                    _ykoordinate = p.GetValue<int>();
                    break;
                  case ZFtdID.Drehwinkel_z_Achse:
                    _drehwinkel_z = p.GetValue<double>();
                    break;
                }
              }

              if (koordinates_changed)
              {
                //Log.Debug("Fahrpult_DataProcessor - UTM" + _utmX.ToString() + "," + _utmY.ToString() + "," + _zone.ToString() + "," + _zone2 + "," + _xkoordinate.ToString() + "," + _ykoordinate.ToString());
                System.Windows.Point point = UTM2LatLon();
                UpdateMarkerPosition(point.Y, point.X);
                double utmX = _utmX + _xkoordinate / 1000.0;
                double utmY = _utmY + _ykoordinate / 1000.0;
                UpdateRGMarkerPosition(utmX, utmY, _drehwinkel_z);
                FahrschuleConnect();
              }
            }

            else
            {
              if (DataManager.Instance.options.RemoteZusi == false)
              {
                //break; // 8.8.7-osm.220
                continue; // 8.8.7-osm.220
              }
              ProgDataReceivedEventArgs pa = result as ProgDataReceivedEventArgs;
              if (pa != null)
              {
                //this._gauges.ForEach((Action<IGauge>)(g => g.SetFtdData(f)));
                foreach (ProgIdValuePair fp in pa.Values)
                {
                  switch (fp.ID)
                  {
                    case ZProgID.Zugdatei:
                      _zugDatei = fp.GetValue<string>();
                      _log.Debug("Fahrpult_DataProcessor zugDatei" + _zugDatei);

                      if (_zugDatei == @"Temp\ZusiStart\TempTimetable\ZusiStartTempTimeTable.fpn")
                      {
                        break;
                      }
                      if (_zugDatei.StartsWith("Temp"))
                      {
                        _zugDatei = _zugDatei.Replace("Temp\\", "Timetables\\");
                      }
                      //string filePath = Zusi.DataPath[DataPathType.DataDir] + _zugDatei;
                      //Log.Debug("Fahrpult_DataProcessor PrivatePath" + filePath);
                      //if (!System.IO.File.Exists(filePath))
                      //{
                      //  filePath = Zusi.DataPath[DataPathType.Official] + _zugDatei;
                      //  Log.Debug("Fahrpult_DataProcessor OfficialPath" + filePath);
                      //}
                      DataPathType dtp = DataPathType.Unknown;
                      string filePath = Zusi.GetAbsolutePathOf(_zugDatei, ref dtp);

                      // Verzeichnis, in dem die Datei liegt
                      string currentDir = System.IO.Path.GetDirectoryName(filePath);
                      var dirInfo = new DirectoryInfo(currentDir);

                      // Name des aktuellen Verzeichnisses = Name des Fahrplans
                      string dirName = dirInfo.Name;

                      // Name des übergeordneten Verzeichnisses
                      string parentDirName = dirInfo.Name;

                      // Vollständiger Pfad zum übergeordneten Verzeichnis
                      string parentDirFullPath = dirInfo.Parent.FullName;
                      DataManager.Instance.routeGraphOpenFile = parentDirFullPath + "\\" + parentDirName + ".fpn";

                      UpdateRouteGraph2(parentDirFullPath + "\\" + parentDirName + ".fpn");

                      break;
                  }
                }
              }
            }
            } // 8.8.7-osm.220
            catch (Exception ex) // 8.8.7-osm.220
            { // 8.8.7-osm.220
              if (ex.Message != _dataLetzterFehler) // kommt sonst mehrmals je Sekunde // 8.8.7-osm.220
              { // 8.8.7-osm.220
                _dataLetzterFehler = ex.Message; // 8.8.7-osm.220
                _log.Error("Fahrpultdaten konnten nicht verarbeitet werden", ex); // 8.8.7-osm.220
              } // 8.8.7-osm.220
            } // 8.8.7-osm.220
          }
        }));
          } // 8.8.7-osm.220
          catch (Exception ex) // z. B. Oberflaeche wird gerade beendet // 8.8.7-osm.220
          { // 8.8.7-osm.220
            if (_dataCancellation || Dispatcher.HasShutdownStarted) // 8.8.7-osm.220
              break; // 8.8.7-osm.220
            _log.Error("Fahrpult_DataProcessor", ex); // 8.8.7-osm.220
          } // 8.8.7-osm.220
        }
        _log.Debug("Fahrpult_DataProcessor beendet"); // 8.8.7-osm.220
      }));
    }

    //---------------------------------------------------------------------
    private void OnResetData(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Reset Data command - showing reset data confirmation dialog");
      ResetDataDialog dlg = new()
      {
        Owner = this
      };
      if (dlg.ShowDialog() == true)
      {
        if (ResetData(dlg.DeleteRecentTrains))
        {
          Close();
        }
      }
    }

    //---------------------------------------------------------------------
    private void OnCanFrictionSettings(object sender, CanExecuteRoutedEventArgs e)
    {
      e.CanExecute = true;
    }

    //---------------------------------------------------------------------
    private void OnFrictionSettings(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Friction Settings command - toggling friction settings popup visibility");
      FrictionSettingsPopupVisible = !FrictionSettingsPopupVisible;
    }

    //---------------------------------------------------------------------
    private void OnCanStartFahrschule(object sender, CanExecuteRoutedEventArgs e)
    {
      e.CanExecute = true;
    }

    FahrschulWindow fahrschulWindow;

    //---------------------------------------------------------------------
    private void OnStartFahrschule(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Start Fahrschule command - showing Fahrschule window");
      fahrschulWindow?.Close(); // nur ein Fahrschul-Fenster // 8.8.7-osm.220
      Fahrschule_connected = false; // 8.8.7-osm.220
      fahrschulWindow = new FahrschulWindow { Owner = DataManager.Instance.main_window };
      fahrschulWindow.Closed += (s, a) => // 8.8.7-osm.220
      { // 8.8.7-osm.220
        if (ReferenceEquals(s, fahrschulWindow)) // 8.8.7-osm.220
        { // 8.8.7-osm.220
          fahrschulWindow = null; // 8.8.7-osm.220
          Fahrschule_connected = false; // 8.8.7-osm.220
        } // 8.8.7-osm.220
      }; // 8.8.7-osm.220

      fahrschulWindow.Show();

      try
      {
        string train = Zusi.DataPath[2] + "Timetables\\Deutschland\\Demo\\Demofahrplan_1986\\D2640.trn";
        ZugDatei zd = new ZugDatei(null, train);
        if (zd.Root == null)
        {
          zd.Parse();
        }
        DataManager.Instance.CurrentTrain = zd.Root;
        if (zd.Root == null)
          _log.Debug($"Message: {train} not found");
        else
        {
          //starte aktuellen Zug:
          object _sender = null;
          ExecutedRoutedEventArgs _e = null;
          OnStartTrain(_sender, _e);
          //InfoTabControl.SelectedIndex = 10; // 8.8.4-osm.50 Routegraph ist kein Reiter im InfoTabControl mehr
          ZeigeDockFenster("IdRouteGraph");    // 8.8.4-osm.50
          DataManager.Instance.routeGraphOpenFile = Zusi.DataPath[2] + "Timetables\\Deutschland\\Demo\\Demofahrplan_1986.fpn";
          UpdateRouteGraph2(DataManager.Instance.routeGraphOpenFile);

        }

      }
      catch (Exception ex)
      {
        _log.Debug(ex.Message);
      }


    }

    bool Fahrschule_connected = false;

    public void FahrschuleConnect()
    {
      _log.Debug("Attempting to connect to Fahrschule - checking connection status and connecting if not already connected");
      if (fahrschulWindow == null)
        return;
      if (Fahrschule_connected == false)
      {
        object senderBtn = null;
        RoutedEventArgs eBtn = null;

        fahrschulWindow.BtnConnect_Click(senderBtn, eBtn);
        Fahrschule_connected = true;
      }
    }

    //---------------------------------------------------------------------
    private void ZusiSim_Terminated(object sender, EventArgs e)
    {
      _log.Debug("ZusiSim process terminated - showing MainWindow and quitting Zusi connections");
      Dispatcher.BeginInvoke(new Action(() => ShowWindow()));
      //ZusiStart.Connection.ZusiMeter.Quit(); // 8.8.6-osm.124
      Dispatcher.BeginInvoke(new Action(() => ZusiStart.Dialogs.ZusiMeterFenster.Schliessen())); // 8.8.6-osm.124: ZusiMeter-Fenster mit Zusi schliessen (wie bisher ZusiMeter.exe)
      ZusiStart.Connection.ZusiDisplay.Quit();
      ZusiStart.Connection.ZusiBildFahrplan.Quit();
      Fahrschule_connected = false;
    }

    //---------------------------------------------------------------------
    private void OnCanCreateVehicleList(object sender, CanExecuteRoutedEventArgs e)
    {
      e.CanExecute = DataManager.Instance.FilteredVehicles == null && !DataManager.Instance.LoklisteWirdErstellt; // 8.8.4-osm.24
    }

    //---------------------------------------------------------------------
    private void OnCreateVehicleList(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Create Vehicle List command - creating filtered vehicle list if not already created");
      if (DataManager.Instance.FilteredVehicles == null)
      {
        //DataManager.Instance.OnNotifyDataLoadStarted(LoaderType.LoadComplete);
        //DataManager.Instance.FilteredVehicles = DataManager.Instance.FilterVehicles();                 // 8.8.4-osm.24
        //DataManager.Instance.CountFilteredVehicles = DataManager.Instance.FilteredVehicles.Count();     // 8.8.4-osm.24
        DataManager.Instance.ErzeugeLoklisteAsync(); // 8.8.4-osm.24: im Hintergrund, Liste nur einmal aufbauen
        //DataManager.Instance.OnNotifyDataLoadCompleted();
      }
    }

    //---------------------------------------------------------------------
    private void OnCanSearchTrain(object sender, CanExecuteRoutedEventArgs e)
    {
      e.CanExecute = true; // !string.IsNullOrEmpty(tbxTrainNumber.Text);
    }

    //---------------------------------------------------------------------
    private void OnSearchTrain(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Search Train command - searching for train based on input train number and updating UI accordingly");
      //if (((DataManager)DataContext).SearchTrain(tbxTrainNumber.Text))
      //{
      //  tblkMessage.Visibility = Visibility.Hidden;
      //}
      //else
      //{
      //  tblkMessage.Visibility = Visibility.Visible;
      //}
      DataManager.SearchVehicleGroupValue = null;
      if (tbxTrainNumber.Text == null || tbxTrainNumber.Text.Trim().Length < 3)
      {
        MessageBox.Show(LocalizationManager.Translate("Bitte mindestens 3 Zeichen für die FPL-Suche eingeben."), LocalizationManager.Translate("Hinweis"), MessageBoxButton.OK, MessageBoxImage.Information);
        return;
      }
      else
      {
        DataManager.SearchTrainValue = getFilterSearchtext(tbxTrainNumber).Trim();

        bool result = DataManager.Instance.SearchTrain(DataManager.SearchTrainValue);
        if (!result)
        {
          MessageBox.Show(LocalizationManager.Translate("Kein Fahrplan gefunden."), LocalizationManager.Translate("Hinweis"), MessageBoxButton.OK, MessageBoxImage.Information);
          //setgroupboxcolor("ExpFpl", "GrpFpl", System.Windows.Media.Brushes.Red, newtitle: DataManager.SearchTrainValue);
        }
        else
        {
          // FoundTimeTables nach Relations kopieren
          DataManager.Instance.Relations.Clear();
          int i = 1;
          foreach (var fts in DataManager.Instance.FoundTimeTables)
          {
            if (fts.Children.Count > 0)
            {
              foreach (FoundTimeTableViewModel ftm in fts.Children)
              {
                FoundTimeTable ft = ftm.Object;
                if (ft != null)
                {
                  DataManager.Instance.Relations.Add(new TimeTableRelation(i++, ft.TimeTable));
                }
              }
            }
          }
          DataManager_RefreshFilter(sender, e);

          setgroupboxcolor("ExpFpl", "GrpFpl", System.Windows.Media.Brushes.Red, newtitle: DataManager.SearchTrainValue);
        }
      }
    }

    private void OnSearchKI(object sender, ExecutedRoutedEventArgs e)
    {
      DataManager.Instance.OnSearchKI(sender, e);
    }

    private void OnCanSearchKI(object sender, CanExecuteRoutedEventArgs e)
    {
      //e.CanExecute = true;  // 8.8.4-osm.35
      e.CanExecute = !KiSucheLaeuft; // 8.8.4-osm.35: waehrend einer laufenden Suche gesperrt
    }

    // ------------------------------------------------------------ 8.8.4-osm.35: KI-Zugsuche, Pruefung Ollama
    /// <summary>true, solange eine KI-Suche laeuft (Button "Mit KI suchen" gesperrt).</summary>
    public bool KiSucheLaeuft { get; set; }

    private bool m_kiGeprueft;

    private void KiSuche_Loaded(object sender, RoutedEventArgs e)
    {
      // 8.8.4-osm.38: Ollama wird erst geprueft, wenn "Mit KI ausfuellen" aufgeklappt wird (KiExpander_Expanded).
      //   Ohne Ollama bekommt der Anwender so keine Meldung, solange er nur das Formular benutzt.
      //if (m_kiGeprueft)
      //  return;
      //m_kiGeprueft = true;
      //await PruefeOllamaAsync();
      ZsFormular_Init(); // 8.8.4-osm.38
    }

    // 8.8.4-osm.38: beim ersten Aufklappen von "Mit KI ausfuellen" Ollama pruefen
    private async void KiExpander_Expanded(object sender, RoutedEventArgs e)
    {
      if (m_kiGeprueft)
        return;
      m_kiGeprueft = true;
      await PruefeOllamaAsync();
    }

    /// <summary>Prueft Ollama und aktualisiert die Statuszeile der KI-Zugsuche.</summary>
    public async System.Threading.Tasks.Task<ZusiStart.KI.OllamaErgebnis> PruefeOllamaAsync()
    {
      ZeigeOllamaStatus(new ZusiStart.KI.OllamaErgebnis());
      var erg = await ZusiStart.KI.OllamaPruefung.PruefeAsync();
      ZeigeOllamaStatus(erg);
      return erg;
    }

    public void ZeigeOllamaStatus(ZusiStart.KI.OllamaErgebnis erg)
    {
      if (!Dispatcher.CheckAccess())
      {
        Dispatcher.Invoke(() => ZeigeOllamaStatus(erg));
        return;
      }
      OllamaHilfeDlg.ZeigeStatusFarbe(ellKiStatus, erg.Zustand);
      tbKiStatus.Text = ZusiStart.KI.OllamaPruefung.StatusText(erg);
      bool fehlt = erg.Zustand == ZusiStart.KI.OllamaZustand.NichtGefunden || erg.Zustand == ZusiStart.KI.OllamaZustand.ModellFehlt;
      btnOllamaHilfe.Visibility = fehlt ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>Zeigt das Fenster mit der Anleitung zur Installation von Ollama.</summary>
    public void ZeigeOllamaHilfe()
    {
      var dlg = new OllamaHilfeDlg
      {
        Owner = this,
        NachPruefung = ZeigeOllamaStatus
      };
      dlg.ShowDialog();
    }

    private void OllamaHilfe_Click(object sender, RoutedEventArgs e) => ZeigeOllamaHilfe();

    private async void OllamaPruefen_Click(object sender, RoutedEventArgs e) => await PruefeOllamaAsync();

    private void KiBeispiel_Click(object sender, RoutedEventArgs e)
    {
      if (sender is System.Windows.Documents.Hyperlink h)
      {
        var text = new System.Windows.Documents.TextRange(h.ContentStart, h.ContentEnd).Text;
        tbxKISearchText.Text = text;
        tbxKISearchText.Focus();
        tbxKISearchText.CaretIndex = text.Length;
      }
    }

    private void KiLeeren_Click(object sender, RoutedEventArgs e)
    {
      tbxKISearchText.Text = "";
      tbxKIResult.Text = "";
      tbxKISearchText.Focus();
    }

    private void KiFrage_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
      if (e.Key == System.Windows.Input.Key.Enter && System.Windows.Input.Keyboard.Modifiers == System.Windows.Input.ModifierKeys.None)
      {
        e.Handled = true;
        if (SearchKICommand.CanExecute(null, this))
          SearchKICommand.Execute(null, this);
      }
    }



    private void OnAnalyseKI(object sender, ExecutedRoutedEventArgs e)
    {
      //DataManager.AnalyseZusiData4KI();
    }

    private void OnCanAnalyseKI(object sender, CanExecuteRoutedEventArgs e)
    {
      e.CanExecute = true;
    }



    //---------------------------------------------------------------------
    private void TbxBRNumber_GotFocus(object sender, RoutedEventArgs e)
    {
      //tblkMessage.Visibility = Visibility.Hidden;
    }

    //---------------------------------------------------------------------
    private void TbxBRNumber_TextChanged(object sender, EventArgs e)
    {
      //tblkMessage.Visibility = Visibility.Hidden;
    }

    //---------------------------------------------------------------------
    private void OnCanSearchBR(object sender, CanExecuteRoutedEventArgs e)
    {
      e.CanExecute = true; // !string.IsNullOrEmpty(tbxTrainNumber.Text);
    }

    //---------------------------------------------------------------------
    private void OnSearchBR(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing Search BR command - searching for BR based on input BR number and updating UI accordingly");

      DataManager.SearchVehicleGroupValue = null;
      if (tbxBRNumber.Text == null || tbxBRNumber.Text.Trim().Length < 2)
      {
        MessageBox.Show(LocalizationManager.Translate("Bitte mindestens 2 Zeichen für die BR-Suche eingeben."), LocalizationManager.Translate("Hinweis"), MessageBoxButton.OK, MessageBoxImage.Information);
        return;
      }
      else
      {

        DataManager.Instance.SearchBR(tbxBRNumber.Text);
      }
    }

    private void createZSK_locationGroupId_dict()
    {
      _log.Debug("Creating ZSK_locationGroupId dictionary - reading from CSV file and populating dictionary with location group ID mappings");
      string dateipfad = "Resources/ZSK_locationGroupId.csv"; // Pfad zur CSV-Datei

      string absolutePath = System.IO.Path.GetFullPath(dateipfad);
      Dictionary<string, string> ZSK_locationGroupId_dict = new Dictionary<string, string>();

      foreach (var line in System.IO.File.ReadLines(absolutePath))
      {
        var teile = line.Split(','); // Annahme: CSV ist komma-separiert
        if (teile.Length == 2) // Sicherstellen, dass genau zwei Werte vorhanden sind
        {
          DataManager.Instance.ZSK_locationGroupId_dict[teile[0].Trim()] = teile[1].Trim();
        }
      }
    }

    public void CoreWebView2SourceChanged_ZDB(object? sender, CoreWebView2SourceChangedEventArgs e)
    {
      TabViewModel tabvm = InfoTabControl.SelectedValue as TabViewModel;
      string currenttabtitle = tabvm.Title;
      _log.Debug("ZDB-Webview_SourceChanged - current tab: " + currenttabtitle);
      if (currenttabtitle == DataManager.Instance.tab_title_Zusi_DB) // only execute when ZDB tab is active
      {

        string newSource = ((CoreWebView2)sender).Source.ToString();
        DataManager.Instance.webview_ZDB_source = newSource;
        //urlTextBlock_ZDB.Text = newSource;
        //string[] source_parts = newSource.Split('?'); // ZUSIDatabase Start-Button
        //newSource = source_parts[0];

        if (newSource.EndsWith(".trn/"))
        {
          string train_number = "";
          string[] pathitems = newSource.Split("%5C");
          if (pathitems != null && pathitems.Count() == 5)
          {
            train_number = Zusi.DataPath[0] + "Timetables\\" + pathitems[1] + "\\" + pathitems[2] + "\\" + pathitems[3] + "\\" + pathitems[4];
            train_number = train_number.Replace(".trn/", "");
            train_number = train_number + ".trn";
            //bool train_found = ((DataManager)DataContext).SearchTrain(train_number);
            ZugDatei zd = new ZugDatei(null, train_number);
            if (zd.Root == null)
            {
              zd.Parse();

            }
            DataManager.Instance.CurrentTrain = zd.Root;

            //if (source_parts.Count() > 1)
            //{
            //  object dummy_sender = null;
            //  ExecutedRoutedEventArgs dummy_e = null;
            //  OnStartTrain(dummy_sender, dummy_e);
            //}
          }
        }
        else if (newSource.EndsWith(".st3"))
        {
          string train_number = "";
          string[] pathitems = newSource.Split("%5C");
          if (pathitems != null && pathitems.Count() == 5)
          {
            train_number = pathitems[4];

            bool train_found = ((DataManager)DataContext).SearchTrain(train_number);

            if (train_found)
            {
              DataManager.Instance.CurrentTrain = null;
              DataManager.Instance.SelectedRecentTrain = null;
              DataManager.Instance.CurrentTrainItem = null;
              MainBorderVisibility = Visibility.Collapsed;
              MainWebBorderVisibility = Visibility.Collapsed;
              SearchBorderVisibility = Visibility.Visible;
              RecentTrainsBorderVisibility = Visibility.Collapsed;
            }

            //if (source_parts.Count() > 1)
            //{
            //  object dummy_sender = null;
            //  ExecutedRoutedEventArgs dummy_e = null;
            //  OnStartTrain(dummy_sender, dummy_e);
            //}
          }
        }
        //else if (newSource.Contains("?zugstart=")) // 8.8.7-osm.231
        else if (newSource.Contains("?zugstart=") && ZusiDatenbank.IstSeite(newSource)) // Zugstart nur von der Zusi-Datenbank // 8.8.7-osm.231
        {
          //starte aktuellen Zug:
          object _sender = null;
          ExecutedRoutedEventArgs _e = null;
          DataManager.Instance.main_window.OnStartTrain(_sender, _e);
        }
      }

    }

    private Dictionary<string, string> locationFiles = new Dictionary<string, string>
    {
      { "11.892356985347789/52.047453270489115", "Deutschland\\Magdeburg_Dessau\\" },
      { "10.377657338289906/52.863821938369256","Deutschland\\Hamburg_Kassel\\"},
      { "Tokyo", "Tokyo_report.pdf" }
    };

    public void CoreWebView2SourceChanged_ZSK(object? sender, CoreWebView2SourceChangedEventArgs e)
    {
      TabViewModel tabvm = InfoTabControl.SelectedValue as TabViewModel;
      string currenttabtitle = tabvm.Title;
      _log.Debug("ZSK-Webview_SourceChanged - current tab: " + currenttabtitle);

      if (currenttabtitle == DataManager.Instance.tab_title_Streckenkarte)
      {

        string newSource = ((CoreWebView2)sender).Source.ToString();
        _log.Debug("ZSK-Webview_Source:" + newSource);
        System.Diagnostics.Debug.WriteLine($"***** CoreWebView2SourceChanged_ZSK: Source {newSource} *****");
        DataManager.Instance.webview_ZSK_source = newSource;

        //if (newSource.EndsWith(".trn/"))
        //{
        //  string train_number = "";
        //  string[] pathitems = newSource.Split("%5C");
        //  if (pathitems != null && pathitems.Count() == 5)
        //  {
        //    train_number = Zusi.DataPath[0] + "Timetables\\" + pathitems[1] + "\\" + pathitems[2] + "\\" + pathitems[3] + "\\" + pathitems[4];
        //    train_number = train_number.Replace(".trn/", "");
        //    train_number = train_number + ".trn";
        //    //bool train_found = ((DataManager)DataContext).SearchTrain(train_number);
        //    ZugDatei zd = new ZugDatei(null, train_number);
        //    if (zd.Root == null)
        //    {
        //      zd.Parse();

        //    }
        //    DataManager.Instance.CurrentTrain = zd.Root;

        //    //if (source_parts.Count() > 1)
        //    //{
        //    //  object dummy_sender = null;
        //    //  ExecutedRoutedEventArgs dummy_e = null;
        //    //  OnStartTrain(dummy_sender, dummy_e);
        //    //}
        //  }
        //}
        //else if (newSource.EndsWith(".st3"))
        //{
        //  string train_number = "";
        //  string[] pathitems = newSource.Split("%5C");
        //  if (pathitems != null && pathitems.Count() == 5)
        //  {
        //    train_number = pathitems[4];

        //    bool train_found = ((DataManager)DataContext).SearchTrain(train_number);

        //    if (train_found)
        //    {
        //      DataManager.Instance.CurrentTrain = null;
        //      DataManager.Instance.SelectedRecentTrain = null;
        //      DataManager.Instance.CurrentTrainItem = null;
        //      MainBorderVisibility = Visibility.Collapsed;
        //      MainWebBorderVisibility = Visibility.Collapsed;
        //      SearchBorderVisibility = Visibility.Visible;
        //      RecentTrainsBorderVisibility = Visibility.Collapsed;
        //    }

        //    //if (source_parts.Count() > 1)
        //    //{
        //    //  object dummy_sender = null;
        //    //  ExecutedRoutedEventArgs dummy_e = null;
        //    //  OnStartTrain(dummy_sender, dummy_e);
        //    //}
        //  }
        //}
        //else 
        if (newSource.Contains("zusi-sk.eu/#"))
        {
          _log.Debug("ZSK-Webview_Source: Startswith Zusi_Sk" + newSource);
          string[] newSource_parts = newSource.Split("#");
          string location_str = newSource_parts[1];
          string[] location_parts = location_str.Split("/");
          string location = location_parts[0] + "/" + location_parts[1];
          if (DataManager.Instance.ZSK_locationGroupId_dict.TryGetValue(location, out string filenames))
          {

            System.Diagnostics.Debug.WriteLine($"***** Filename for {location}: {filenames} *****");

            string tt_group_id = filenames;
            DataManager.Instance.FoundTimeTableGroupTitle = tt_group_id;

            TimeTableGroup? found_tt_group = null;

            foreach (TimeTableGroup tt_group in DataManager.Instance.GroupedTimeTables)
            {
              if (tt_group.GroupID == tt_group_id)
              {
                found_tt_group = tt_group;
                break;
              }
            }
            if (found_tt_group != null)
            {
              List<TimeTable> timetable_list = found_tt_group.Members;

              if (timetable_list.Count != 0)
              {
                DataManager.Instance.FoundTimeTableGroupTitle = tt_group_id;
                DataManager.UpdateTimeTableRelations(timetable_list, 0);
              }
            }
          }
          else
          {
            DataManager.Instance.FoundTimeTableGroupTitle = "";
            // Englische Kultur für die korrekte Erkennung von '.'
            CultureInfo englishCulture = CultureInfo.InvariantCulture;

            if (location_parts.Length >= 2 && double.TryParse(location_parts[0], NumberStyles.Float, englishCulture, out double longitude) &&
                        double.TryParse(location_parts[1], NumberStyles.Float, englishCulture, out double latitude))
            {

              longitude = Math.Round(longitude, 2);
              latitude = Math.Round(latitude, 2);

              // Wieder in einen String umwandeln
              string roundedCoordinates = $"{longitude.ToString("F2", englishCulture)}/{latitude.ToString("F2", englishCulture)}";
              System.Diagnostics.Debug.WriteLine($"***** Search Module for {roundedCoordinates}:  *****");
              if (DataManager.Instance.ZSK_locationGroupId_dict.TryGetValue(roundedCoordinates, out string modules))
              {
                System.Diagnostics.Debug.WriteLine($"***** Filename for {roundedCoordinates}: {modules} *****");
                DataManager.Instance.FoundStationTitle = modules;
              }
              else
              {
                DataManager.Instance.FoundStationTitle = "";
              }
            }
          }
        }
      }
    }

    public void CoreWebView2_NavigationStarting(object sender, CoreWebView2NavigationStartingEventArgs e)
    {
      _log.Debug("WebView2 NavigationStarting - URL: " + e.Uri);
      // Check if the URL is the one you want to intercept
      if (e.Uri.Contains("?zugstart="))
      {
        //starte aktuellen Zug:
        object _sender = null;
        ExecutedRoutedEventArgs _e = null;
        e.Cancel = true;
        // geprueft wird die Seite, auf der der Link steht; der Link selbst nennt keinen Rechner
        string seite = (sender as CoreWebView2)?.Source; // 8.8.7-osm.231
        if (!ZusiDatenbank.IstSeite(seite)) // 8.8.7-osm.231
        { // 8.8.7-osm.231
          _log.Warn($"Zugstart abgelehnt, Seite gehoert nicht zur Zusi-Datenbank: {seite}"); // 8.8.7-osm.231
          return; // 8.8.7-osm.231
        } // 8.8.7-osm.231
        DataManager.Instance.main_window.OnStartTrain(_sender, _e);
        // Navigate to the new URL
        //webView2.CoreWebView2.Navigate("https://newurl.com");
      }
      if (e.Uri.Contains("fpndatei="))
      {
        string uri = e.Uri;

        string[] pathitems = uri.Split("=");
        if (pathitems != null && pathitems.Count() == 2)
        {
          e.Cancel = true;
          string fpnname = pathitems[1];
          fpnname = fpnname.Replace("?", "\\");
          TimeTable timeTable = DataManager.Instance.GetTimeTableOfFpnName(fpnname);

          if (timeTable != null)
          {
            TimeTableRelation value = new(0, timeTable);

            DataManager.Instance.OnSelectedTimeTableChanged(value);
          }
        }
      }
    }

    private async void SearchPDFjs(Microsoft.Web.WebView2.Wpf.WebView2 EfpTab, string searchstring)
    {
      _log.Debug("Executing SearchPDFjs - searching for string: " + searchstring);

      await EfpTab.CoreWebView2.ExecuteScriptAsync(@"
PDFViewerApplication.page = 1; // Gehe zur ersten Seite  
PDFViewerApplication.findController.executeCommand('find', {
    query: '" + searchstring + @"',
    phraseSearch: true,
    caseSensitive: false,
    highlightAll: true
  });
setTimeout(() => {
    const matches = PDFViewerApplication.findController._pageMatches;
    const totalMatches = matches.reduce((sum, pageMatches) => sum + pageMatches.length, 0);

    if (totalMatches === 0) {
      alert('Kein Eintrag für " + searchstring + @" gefunden.');
    }
  }, 1000); // Warte kurz, bis die Suche abgeschlossen ist
");

    }


    private async void SearchPDFjs_TOC(Microsoft.Web.WebView2.Wpf.WebView2 EfpTab, string searchstring)
    {
      _log.Debug("Executing SearchPDFjs_TOC - searching for string in table of contents: " + searchstring);

      await EfpTab.CoreWebView2.ExecuteScriptAsync(@"
PDFViewerApplication.page = 1; // Gehe zur ersten Seite  
PDFViewerApplication.findController.executeCommand('find', {
    query: '" + searchstring + @"',
    phraseSearch: true,
    caseSensitive: false,
    highlightAll: true
  });
setTimeout(() => {
    const matches = PDFViewerApplication.findController._pageMatches;
    const totalMatches = matches.reduce((sum, pageMatches) => sum + pageMatches.length, 0);

    if (totalMatches === 0) {
      console.log('Kein Eintrag für " + searchstring + @" gefunden.');
    }
  }, 1000); // Warte kurz, bis die Suche abgeschlossen ist
");

    }

    public class Chapter
  {
    public string title { get; set; }
    public object dest { get; set; } // dest ist ein komplexes Objekt
    }


    private async void SearchPDFjs_TOC_test(Microsoft.Web.WebView2.Wpf.WebView2 EfpTab, string searchstring)
    {
      string js = @"
(() => {
  return new Promise(resolve => {
    const waitForPDF = () => {
      if (typeof PDFViewerApplication !== 'undefined' && PDFViewerApplication.pdfDocument) {
        PDFViewerApplication.pdfDocument.getOutline().then(outline => {
          if (!outline) {
            resolve('[]');
            return;
          }

          function flattenOutline(items) {
            const result = [];
            for (const item of items) {
              if (item.title && item.dest) {
                result.push({ title: item.title, dest: item.dest });
              }
              if (item.items && item.items.length > 0) {
                result.push(...flattenOutline(item.items));
              }
            }
            return result;
          }

          const flat = flattenOutline(outline);
          resolve(JSON.stringify(flat));
        });
      } else {
        setTimeout(waitForPDF, 100);
      }
    };
    waitForPDF();
  });
})();
";




      string jsonResult = await EfpTab.CoreWebView2.ExecuteScriptAsync(js);

      string cleanedJson = System.Text.RegularExpressions.Regex.Unescape(jsonResult.Trim('"'));
      try
      {


        var chapters = System.Text.Json.JsonSerializer.Deserialize<List<Chapter>>(cleanedJson);

        var match = chapters.FirstOrDefault(c => c.title.Contains(searchstring));
        if (match != null)
        {
          string destJson = System.Text.Json.JsonSerializer.Serialize(match.dest);
          await EfpTab.CoreWebView2.ExecuteScriptAsync($@"
        PDFViewerApplication.pdfLinkService.navigateTo({destJson});
    ");
        }
      }
      catch
      {

      }



    }

    public void remove_oeril_sk_tab()
    {
      _log.Debug("Removing OeRilSK tab - checking if tab exists and removing it from the tab collection");
      //if (DataManager.Instance.Tabs.Contains(_oeril_sk_tab))
      //{
      //  _oeril_sk_tab = DataManager.Instance.Tabs.FirstOrDefault(t => t.Title == DataManager.Instance.tab_title_OeRilSK);
      //  DataManager.Instance.Tabs.Remove(_oeril_sk_tab);
      //}
    }

    public void add_oeril_sk_tab()
    {
      //if (!DataManager.Instance.Tabs.Contains(_oeril_sk_tab))
      //{
      //  DataManager.Instance.Tabs.Add(_oeril_sk_tab);
      //}
    }


    public async void SetLaNummer(string lanr)
    {
      _log.Debug("Setting La-Nummer - searching for La-Nummer: " + lanr);
      if (lanr != null)
      {
        // handle La-PDF
        var LaTab = DataManager.Instance.Tabs.FirstOrDefault(t => t.Title == DataManager.Instance.tab_title_La_Hdb);
        if (LaTab != null)
        {
          if (LaTab.PDFViewerUrl != null)
          {
            //string page1string = LaTab.PDFViewerUrl + "#page=" + 1;
            //LaTab.WebViewInstance.Source = new Uri(page1string);
            string searchstring = lanr + " ";
            SearchPDFjs(LaTab.WebViewInstance, searchstring);
          }
        }
        //handle Ersatzfahrpläne
        var EfpTab = DataManager.Instance.Tabs.FirstOrDefault(t => t.Title == DataManager.Instance.tab_title_Ersatzfahrplan);
        string Efpnr = "999.pdf";
        if (EfpTab != null)
        {
          if (EfpTab.PDFViewerUrl != null)
          {
            if (DataManager.Instance.spMax >= 30 && DataManager.Instance.spMax <= 60)
            {
              Efpnr = "993.pdf";
            }
            if (DataManager.Instance.spMax >= 70 && DataManager.Instance.spMax <= 100)
            {
              Efpnr = "996.pdf";
            }
            string PDFViewerURL = EfpTab.PDFViewerUrl;
            if (PDFViewerURL.Length >= 7)
            {
              PDFViewerURL = PDFViewerURL.Substring(0, PDFViewerURL.Length - 7) + Efpnr;
            }

            //string searchstring = EfpTab.PDFViewerUrl + "#search=Strecke " + lanr;
            string searchstring = "Strecke " + lanr;
            try
            {
              if (PDFViewerURL != EfpTab.PDFViewerUrl)
              {
                EfpTab.WebViewInstance.Source = new Uri(PDFViewerURL);
                EfpTab.PDFViewerUrl = PDFViewerURL;
              }
              SearchPDFjs(EfpTab.WebViewInstance, searchstring);

            }
            catch
            {

            }
          }
        }
        var StreBuTab = DataManager.Instance.Tabs.FirstOrDefault(t => t.Title == DataManager.Instance.tab_title_StreBu);
        if (StreBuTab != null)
        {
          if (StreBuTab.PDFViewerUrl != null)
          {
            string searchstring = lanr + " ";
            searchstring = new string(searchstring.Where(char.IsDigit).ToArray()) + " "; // remove all chars

            SearchPDFjs_TOC(StreBuTab.WebViewInstance, searchstring);
          }
        }
      }
    }

    /// <summary>
    /// Merges a list of bitmaps into one horizontal bitmap.
    /// </summary>
    static Bitmap MergeBitmapsHorizontally(List<Bitmap> bitmaps)
    {
      if (bitmaps == null || bitmaps.Count == 0)
        throw new ArgumentException("Bitmap list is empty.");

      // Calculate total width and max height
      int totalWidth = 0;
      int maxHeight = 0;
      foreach (var bmp in bitmaps)
      {
        if (bmp == null) throw new ArgumentException("One of the bitmaps is null.");
        totalWidth += bmp.Width + 10;
        if (bmp.Height > maxHeight) maxHeight = bmp.Height;
      }

      // Create result bitmap
      Bitmap result = new Bitmap(totalWidth, maxHeight);
      using (Graphics g = Graphics.FromImage(result))
      {
        g.Clear(System.Drawing.Color.Transparent); // Optional background
        int offsetX = 0;
        foreach (var bmp in bitmaps)
        {
          g.DrawImage(bmp, offsetX, 0);
          offsetX += bmp.Width + 10;
        }
      }

      return result;
    }


    public void SearchBuchfahrplan()
    {
      _log.Debug("Searching Buchfahrplan - attempting to load and display Buchfahrplan for current train");
      ZT_Buchfahrplan bfpl = new ZT_Buchfahrplan();

      string filename; // = @"C:\Program Files\Zusi3\_ZusiData\Timetables\Deutschland\Hamburg_Kassel\Guntershausen-Edesheim_2020_06Uhr-10Uhr\RB14202_14009.timetable.xml";
      DataPathType dtp = DataPathType.Unknown;

      Zug zug = DataManager.Instance.CurrentTrain ?? DataManager.Instance.SelectedRecentTrain?.Train;
      if (zug != null)
      {
        try
        {
          ZugDatei trn_file = zug.Parent as ZugDatei;
          if (trn_file != null)
          {
            if (FeatureManager.feature_enabled(FeatureManager.Features.StartLocation))
            {
              //TabViewModel tabvm = InfoTabControl.SelectedValue as TabViewModel;  // 8.8.4-osm.50
              //string currenttabtitle = tabvm.Title;                               // 8.8.4-osm.50
              //if (currenttabtitle == DataManager.Instance.tab_title_tracking) // only execute when tracking tab is active
              if (OSMGmapControl != null && OSMGmapControl.IsVisible) // 8.8.4-osm.50 Tracking-Fenster (AvalonDock) sichtbar
              {
                string bfpl_fahrplanDatei = zug.FahrplanDatei.Dateiname;
                bfpl.TestLoadingFramework(bfpl_fahrplanDatei, zug.Nummer, out _utmX, out _utmY, out _zone, out _zone2);
                if (_utmX != 0)
                {
                  System.Windows.Point point = UTM2LatLon();
                  UpdateMarkerPosition(point.Y, point.X);
                }
              }
            }

            filename = Zusi.GetRelativePathOf(trn_file.Filename, ref dtp);
            if (zug.BuchfahrplanRohDatei != null)
            {

              string bfpl_filename = zug.BuchfahrplanRohDatei.FullPath;
              filename = System.IO.Path.Combine(bfpl_filename, "");
              List<Bitmap> bitmaps = bfpl.show_Buchfahrplan2(filename, zug.BuchfahrplanDll);
              if (bitmaps != null && bitmaps.Count > 0)
              {
                //buchfahrplanImage.Source = BitmapToImageSource(bitmap);
                Bitmap merged = MergeBitmapsHorizontally(bitmaps);
                var imageTab = DataManager.Instance.Tabs.FirstOrDefault(t => t.Title == DataManager.Instance.tab_title_buchfahrplan);
                if (imageTab != null)
                {

                  imageTab.ImageSource = BitmapToImageSource(merged);
                }
              }
              DataManager.Instance.LaNumberList.Clear();

              DataManager.Instance.LaNumberList.AddRange(bfpl.LaNumberList);

              string lanr = bfpl.LaNumberList?.FirstOrDefault();
              SetLaNummer(lanr);

              //if (lanr != null)
              //{
              //  var LaTab = DataManager.Instance.Tabs.FirstOrDefault(t => t.Title == DataManager.Instance.tab_title_La_Hdb);
              //  if (LaTab != null)
              //  {
              //    if (LaTab.PDFViewerUrl != null)
              //    {
              //      string searchstring = LaTab.PDFViewerUrl+"#search=" + lanr +" ";
              //      LaTab.WebViewInstance.Source = new Uri(searchstring);
              //    }
              //  }
              //}
            }
            else
            {
              //buchfahrplanImage.Visibility = Visibility.Collapsed;
            }
          }
        }
        catch
        {
          //buchfahrplanImage.Visibility = Visibility.Collapsed;
        }
      }

    }
    // Convert Bitmap to BitmapImage
    private BitmapImage BitmapToImageSource(Bitmap bitmap)
    {
      using (MemoryStream memory = new MemoryStream())
      {
        bitmap.Save(memory, System.Drawing.Imaging.ImageFormat.Png);
        memory.Position = 0;
        BitmapImage bitmapImage = new BitmapImage();
        bitmapImage.BeginInit();
        bitmapImage.StreamSource = memory;
        bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
        bitmapImage.EndInit();
        return bitmapImage;
      }
    }


    //public async System.Threading.Tasks.Task NavigateToUrlAsync(string url)
    //{
    //  var tcs = new TaskCompletionSource<bool>();

    //  EventHandler<CoreWebView2NavigationCompletedEventArgs> handler = null;
    //  handler = (sender, e) =>
    //  {
    //    webView_ZSK.NavigationCompleted -= handler;
    //    tcs.SetResult(true);
    //  };

    //  webView_ZSK.NavigationCompleted += handler;
    //  try
    //  {

    //    webView_ZSK.CoreWebView2.Navigate(url);
    //  }
    //  catch (Exception ex)
    //  {
    //    Xceed.Wpf.Toolkit.MessageBox.Show("URL: < " + url + " > \n" + ex.Message + "\nBitte in den Optionen korrigieren", "Fehler beim Öffnen der URL", MessageBoxButton.OK, MessageBoxImage.Error);


    //  }
    //  // webViewWin.CoreWebView2.Reload();

    //  await tcs.Task;
    //  //webViewWin.CoreWebView2.Reload();
    //}

    //public async void set_websource(string value)
    //{
    //  //_websource = value;
    //  await webView_ZSK.EnsureCoreWebView2Async(null);
    //  if (webView_ZSK.CoreWebView2 != null)
    //  {
    //    //_navigation_completed = false;
    //    NavigateToUrlAsync(value);
    //    //webViewWin.CoreWebView2.Navigate(value);
    //  }
    //  //webViewWin.CoreWebView2.NewWindowRequested += CoreWebView2_NewWindowRequested;
    //}

    //---------------------------------------------------------------------
    //private void OnCanSearchTrainwithZusiSK(object sender, CanExecuteRoutedEventArgs e)
    //{
    //  bool canExecute = DataManager.Instance.options.Show_ZSK;
    //  e.CanExecute = canExecute;
    //}

    //private void OnZSK_PositionOverlayCommand(object sender, ExecutedRoutedEventArgs e)
    //{
    //  // **Overlay **
    //  //PositionOverlay();
    //  //overlay.Show();
    //}

    //private void OnCanZSK_PositionOverlayCommand(object sender, CanExecuteRoutedEventArgs e)
    //{
    //  bool canExecute = DataManager.Instance.ZSK_Fadenkreuz_active;
    //  e.CanExecute = canExecute;
    //}

    //private void OnZSK_FadenkreuzActiveCommand(object sender, ExecutedRoutedEventArgs e)
    //{
    //  PositionOverlay();
    //  if (DataManager.Instance.ZSK_Fadenkreuz_active)
    //  {
    //    overlay.Hide();
    //    DataManager.Instance.ZSK_Fadenkreuz_active = false;
    //    ZSK_FadenkreuzActiveButton.Content = "Fadenkreuz Anzeigen";
    //  }
    //  else
    //  {
    //    overlay.Show();
    //    DataManager.Instance.ZSK_Fadenkreuz_active = true;
    //    ZSK_FadenkreuzActiveButton.Content = "Fadenkreuz Löschen";
    //  }

    //}

    //private void OnZSK_FindStationCommand(object sender, ExecutedRoutedEventArgs e)
    //{
    //  if (DataManager.Instance.ZSK_Fadenkreuz_active)
    //  {
    //    if (DataManager.Instance.FoundStationTitle != "")
    //    {
    //      bool found = DataManager.Instance.SearchBetriebsstelleTrain(DataManager.Instance.FoundStationTitle);
    //    }

    //  }
    //}

    //private void ZSK_Border_SizeChanged(object sender, SizeChangedEventArgs e)
    //{
    //  PositionOverlay();
    //}


    //private void OnSearchTrainwithZusiSK(object sender, ExecutedRoutedEventArgs e)
    //{

    //  string zsk_url = "";
    //  if (DataManager.Instance.SelectedTimeTableRelation.TimeTable != null)
    //  {
    //    System.Windows.Point point = DataManager.Instance.SelectedTimeTableRelation.TimeTable.Utm.ToLatLon();

    //    zsk_url = DataManager.Instance.options.ZSK_Url + "#" + point.ToString(System.Globalization.CultureInfo.InvariantCulture) + "/10";
    //    zsk_url = zsk_url.Replace(",", "/");
    //  }
    //  if (!string.IsNullOrEmpty(zsk_url))
    //    StartZusiWebBrowser(url: zsk_url);
    //  else
    //  {
    //    if (string.IsNullOrEmpty(DataManager.Instance.options.ZSK_Url))
    //      StartZusiWebBrowser(url: _url_zusi_strecken_karte);
    //    else
    //      StartZusiWebBrowser(url: DataManager.Instance.options.ZSK_Url + "#10.5/50.96983/6");
    //  }
    //}

    private void OnTrackTrain(object sender, ExecutedRoutedEventArgs e)
    {
    }

    //private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
    //{
    //  if (e.Source is TabControl) // Ensures the event is from TabControl
    //  {
    //    var tabControl = sender as TabControl;
    //    var selectedTab = tabControl.SelectedItem as TabItem;


    //    if (selectedTab != null)
    //    {
    //      switch (selectedTab.Header)
    //      {
    //        case "Doku":
    //          overlay.Hide();
    //          FunctionForTab1();
    //          break;
    //        case "Zusi-Streckenkarte":
    //          FunctionForTab2();
    //          break;
    //        case "Zusi-Datenbank":
    //          overlay.Hide();
    //          FunctionForTab3();
    //          break;
    //        case "Buchfahrplan":
    //          overlay.Hide();
    //          FunctionForTab4();
    //          break;
    //        case "Tracking":
    //          overlay.Hide();
    //          FunctionForTab5();
    //          break;
    //      }
    //    }
    //  }
    //}

    //private void FunctionForTab1()
    //{
    //  _activetab = 1;
    //}

    //private void FunctionForTab2()
    //{
    //  _activetab = 2;
    //  try
    //  {
    //    if (string.IsNullOrEmpty(DataManager.Instance.options.ZSK_Url))
    //      ReloadPageWithDummyNavigation(_url_zusi_strecken_karte);
    //    else
    //      ReloadPageWithDummyNavigation(DataManager.Instance.options.ZSK_Url + "#10.5/50.96983/6");

    //    //overlay.Show();
    //    PositionOverlay();
    //  }
    //  catch
    //  {

    //  }
    //}

    //private void FunctionForTab3()
    //{
    //  _activetab = 3;
    //}

    //private void FunctionForTab4()
    //{
    //  _activetab = 4;
    //  SearchBuchfahrplan();
    //}

    //private void FunctionForTab5()
    //{
    //  _activetab = 5;
    //}

    //---------------------------------------------------------------------
    private void OnCanZusiBildFahrplan(object sender, CanExecuteRoutedEventArgs e)
    {
      e.CanExecute = DataManager.Instance.BildfahrplanExePath != "";
    }

    private void OnZusiBildFahrplan(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Executing OnZusiBildFahrplan - attempting to start ZusiBildfahrplan with current train data");
      StartZusiBildFahrplan();
    }

    private void StartZusiBildFahrplan(string trn_filename = "", string timetablefilename = "")
    {
      _log.Debug("Starting ZusiBildfahrplan - preparing parameters for ZusiBildfahrplan based on current train data");
      DataPathType dtp = DataPathType.Unknown;
      //string Bildfahrplanfilename = @"C:\Program Files\Zusi3\_Tools\ZUSIBildfahrplan\TimetableGraphProject.exe";
      string Bildfahrplanfilename = "";
      //string BildfahrplanParameter = "-fpn _Timetables\\Deutschland\\Ruhrtalbahn\\Hagen-Kassel_Fahrplan1981_04Uhr-12Uhr.fpn -trn _Timetables\\Deutschland\\Ruhrtalbahn\\Hagen-Kassel_Fahrplan1981_04Uhr-12Uhr\\D17441.trn -zn _17441 -mode FPL";
      string BildfahrplanParameter = "";

      if (DataManager.Instance.BildfahrplanExePath != "")
      {
        Bildfahrplanfilename = DataManager.Instance.BildfahrplanExePath;
      }
      if (Bildfahrplanfilename != "")
      {

        Zug zug = DataManager.Instance.CurrentTrain ?? DataManager.Instance.SelectedRecentTrain?.Train;
        if (zug != null)
        {
          try
          {
            ZugDatei trn_file = zug.Parent as ZugDatei;
            if (string.IsNullOrEmpty(trn_filename))
            {
              trn_filename = Zusi.GetRelativePathOf(trn_file.Filename, ref dtp);
              timetablefilename = Zusi.GetRelativePathOf(zug.FahrplanDatei.FullPath, ref dtp);
            }

            string zugnummer = zug.Nummer;

            BildfahrplanParameter = "-fpn _" + timetablefilename + " -trn _" + trn_filename + " -zn _" + zugnummer + " -mode " + _zusibildfahrplan_mode;
          }
          catch { }
        }

        else
        {
          BildfahrplanParameter = "";
        }

        ZusiBildFahrplan.Start(Bildfahrplanfilename, BildfahrplanParameter);
      }
    }

    private void StartZusiDisplay()
    {
      _log.Debug("Starting ZusiDisplay - preparing parameters for ZusiDisplay based on current train data");
      string startcmd = "";

      if (DataManager.Instance.options.ZusiDisplay_Exe != "")
      {
        startcmd = DataManager.Instance.options.ZusiDisplay_Exe;
      }
      if (startcmd != "")
      {
        ZusiStart.Connection.ZusiDisplay.Start(startcmd, (DataManager.Instance.options.ZusiDisplay_Param));
      }
    }

    // 8.8.6-osm.124: statt ZusiMeter.exe zu starten, zeigt das eingebaute ZusiMeter das aktuelle Layout in einem eigenen Fenster
    private void StartZusiMeter()
    {
      _log.Debug("Starting ZusiMeter - eingebautes ZusiMeter im eigenen Fenster"); // 8.8.6-osm.124
      Dispatcher.BeginInvoke(new Action(() => ZusiStart.Dialogs.ZusiMeterFenster.Oeffnen())); // 8.8.6-osm.124
      //_log.Debug("Starting ZusiMeter - preparing parameters for ZusiMeter based on current train data"); // 8.8.6-osm.124
      //string startcmd = ""; // 8.8.6-osm.124
      // // 8.8.6-osm.124
      //if (DataManager.Instance.options.ZusiMeter_Exe != "") // 8.8.6-osm.124
      //{ // 8.8.6-osm.124
      //  startcmd = DataManager.Instance.options.ZusiMeter_Exe; // 8.8.6-osm.124
      //} // 8.8.6-osm.124
      //if (startcmd != "") // 8.8.6-osm.124
      //{ // 8.8.6-osm.124
      //  ZusiStart.Connection.ZusiMeter.Start(startcmd, (DataManager.Instance.options.ZusiMeter_Param)); // 8.8.6-osm.124
      //} // 8.8.6-osm.124
    }

    public void UpdateMarkerPosition(double latitude, double longitude)
    {
      //if (marker == null)
      //{
      //  InitializeMap();
      //}
      //_log.Debug("UpdateMarkerPosition - Pos" + latitude.ToString() + "," + longitude.ToString());

      //marker.Position = new PointLatLng(latitude, longitude);
      //TabViewModel? zdbTab = DataManager.Instance.Tabs.FirstOrDefault(t => t.Title == DataManager.Instance.tab_title_tracking);
      //if (zdbTab != null)
      //  //zdbTab.gmap.Position = marker.Position; // Karte auf neue Position zentrieren
      //  DataManager.Instance.osmGmapControl.gmap.Position = marker.Position;
      OSMGmapControl.UpdateMarkerPosition(latitude, longitude);
    }

    public void UpdateRGMarkerPosition(double utmX, double utmY, double phi)
    {
      if (DataManager.Instance.rg_trackingItem != null)
      {
        DataManager.Instance.rg_trackingItem.UpdateMarkerPosition(utmX, utmY, phi);
      }



    }
    private void OnResetView(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Resetting view - resetting all tabs and views to their default state");
      ShowWindow();
    }

    private void OnReload(object sender, ExecutedRoutedEventArgs e)
    {
      if (DataManager.Instance.DatenWerdenGeladen) // 8.8.7-osm.221
      { // 8.8.7-osm.221
        _log.Info("Neu laden nicht moeglich: Daten werden noch geladen"); // 8.8.7-osm.221
        return; // 8.8.7-osm.221
      } // 8.8.7-osm.221
      _log.Debug("Reloading - reloading timetable and vehicles");
      DataManager.Instance.InitializeData();
    }

    //---------------------------------------------------------------------
    private void OnTrainStartSettings(object sender, ExecutedRoutedEventArgs e)
    {
      _log.Debug("Opening Train Start Settings Dialog - allowing user to configure train start options");
      TrainStartSettingsDialog dlg = new()
      {
        Owner = this
      };
      if (dlg.ShowDialog() == true)
      {
        //if (dlg.ForbidAlternativePicLibSources)
        //{
        //  ZusiPictureManager.AllowAlternativeSources();
        //}
        //else
        //{
        //  ZusiPictureManager.ForbidAlternativeSources();
        //}

        Properties.Settings.Default.ForbidAlternativePicLibSources = dlg.ForbidAlternativePicLibSources;
        Properties.Settings.Default.TrainStartMode = dlg.StartViaThrottle ? 0 : 1;
        Properties.Settings.Default.OptimiseSchedule = dlg.OptimiseSchedule ? 0 : 1;
        Properties.Settings.Default.Use_LS3_Renderer_DLL = dlg.Use_LS3_Renderer_DLL ? 0 : 1;
        Properties.Settings.Default.StartBildfahrplan = dlg.StartBildfahrplan ? 0 : 1;
        Properties.Settings.Default.StartFIS = dlg.StartFIS ? 0 : 1;
        Properties.Settings.Default.StartZusiMeter = dlg.StartZusiMeter ? 0 : 1;
        Properties.Settings.Default.StartimStillstand = dlg.StartimStillstand ? 0 : 1;

        Properties.Settings.Default.Save();
      }
    }

    //---------------------------------------------------------------------
    public event RoutedEventHandler SortModeChanged
    {
      add { AddHandler(SortButton.SortModeChangedEvent, value); }
      remove { RemoveHandler(SortButton.SortModeChangedEvent, value); }
    }

    //---------------------------------------------------------------------
    private void MainWindow_SortModeChanged(object sender, RoutedEventArgs e)
    {
      _log.Debug("Sort mode changed - updating sorting of train list based on new sort mode");
      if (e.OriginalSource is SortButton sb)
      {
        if (sb.GetVisualAncestor<TreeViewItem>() is TreeViewItem tvi)
        {
          tvi.Items.SortDescriptions.Clear();
          switch (sb.SortMode)
          {
            case SortMode.None:
              tvi.Items.SortDescriptions.Add(new SortDescription("StartTime", ListSortDirection.Ascending));
              break;
            case SortMode.Ascending:
              tvi.Items.SortDescriptions.Add(new SortDescription("JourneyTime", ListSortDirection.Ascending));
              tvi.Items.SortDescriptions.Add(new SortDescription("StartTime", ListSortDirection.Ascending));
              break;
            case SortMode.Descending:
              tvi.Items.SortDescriptions.Add(new SortDescription("JourneyTime", ListSortDirection.Descending));
              tvi.Items.SortDescriptions.Add(new SortDescription("StartTime", ListSortDirection.Descending));
              break;
          }
          e.Handled = true;
        }
      }
    }

    //---------------------------------------------------------------------
    private void EngageScaling()
    {
      WpfScreen wpfScreen = WpfScreen.GetScreenFrom(this);
      System.Windows.Rect bounds = wpfScreen.DeviceBounds;
      uint dpi = wpfScreen.Dpi;
      if (dpi != 96 || bounds.Width < 1920 || bounds.Height < 1080)
      {
        double scale = Math.Min(bounds.Width / 1920, bounds.Height / 1080) * 96.0 / dpi;
        if (scale != 1)
        {
          //mainGrid.LayoutTransform = new ScaleTransform(scale, scale, 0, 0);
          //Log.DebugFormat("added scaling matrix with factor {0}", scale);
        }
      }
    }

    //---------------------------------------------------------------------
    private static void FadeIn(UIElement what, double duration)
    {
      System.Windows.Duration d = new(TimeSpan.FromMilliseconds(duration));
      DoubleAnimation da = new(1.0, d);
      what.BeginAnimation(OpacityProperty, da);
    }

    //---------------------------------------------------------------------
    private static void FadeOut(UIElement what, double duration, Action? completed)
    {
      System.Windows.Duration d = new(TimeSpan.FromMilliseconds(duration));
      DoubleAnimation da = new(0.0, d);
      da.Completed += (s, e) => completed?.Invoke();
      what.BeginAnimation(OpacityProperty, da);
    }

    //GridLength gridLengthLeftColumn; // 8.8.6-osm.168
    //GridLength gridLengthRightColumn; // 8.8.6-osm.168
    //GridLength gridLengthTopRow; // 8.8.6-osm.168
    //GridLength gridLengthBottomRow; // 8.8.6-osm.168

    private List<string>? m_reiterVorZugfahrt = null; // 8.8.6-osm.134: aktive Reiter vor dem Wechsel ins Zugfahrt-Layout
    private bool m_zugfahrtLayoutAktiv = false; // 8.8.6-osm.131: waehrend der Zugfahrt ist Infofenster/eigenes Layout geladen

    //---------------------------------------------------------------------
    private void HideWindow(bool nohide = false)
    {
      _log.Debug("Hiding window - hiding main window and adjusting visibility of UI elements based on hide settings");
      if (!DataManager.Instance.WindowIsHidden)
      {
        DataManager.Instance.WindowIsHidden = true;
        int verhalten = DataManager.Instance.options.ZugfahrtVerhalten; // 8.8.6-osm.131
        _log.Info($"Zugfahrt: Verhalten {verhalten}, nohide={nohide}"); // 8.8.6-osm.131
        //if (!DataManager.Instance.options.DonotHideZusiStart && !nohide) // 8.8.6-osm.131
        if (verhalten == ZusiStart.Data.Options.ZugfahrtVerstecken && !nohide) // 8.8.6-osm.131
        {
          FadeOut(this, 1000, () => Hide());
        }
        else if (verhalten == ZusiStart.Data.Options.ZugfahrtZugauswahl) // aktuelles Layout bleibt stehen // 8.8.6-osm.131
        { // 8.8.6-osm.131
        } // 8.8.6-osm.131
        else
        {
          //DataManager.Instance.LoadDockLayout("B"); // 8.8.6-osm.131
          DataManager.Instance.AktuellesLayoutSpeichern(); // fuer die Rueckkehr nach der Zugfahrt // 8.8.6-osm.131
          m_zugfahrtLayoutAktiv = true; // 8.8.6-osm.131
          m_reiterVorZugfahrt = DataManager.Instance.AktiveReiterMerken(); // 8.8.6-osm.134
          string datei = DataManager.Instance.options.ZugfahrtLayoutDatei; // 8.8.6-osm.131
          if (verhalten != ZusiStart.Data.Options.ZugfahrtEigenesLayout || string.IsNullOrWhiteSpace(datei) || !DataManager.Instance.LayoutLadenVonDatei(datei, alsAktuellesLayout: false)) // 8.8.6-osm.131
            DataManager.Instance.LoadDockLayout("Std_B"); // nur Infofenster // 8.8.6-osm.131
          ////brdCol1.Visibility = Visibility.Collapsed;
          //brdCol1.Hide();
          ////brdTrains.Visibility = Visibility.Collapsed;
          //BrdSelTrain.Visibility = Visibility.Collapsed;
          ////TabControlCol1.Visibility = Visibility.Collapsed;
          ////brdFahrplaene.Visibility = Visibility.Collapsed;
          ////GridSplitterFahrplaene.Visibility = Visibility.Collapsed;
          ////StatusLine.Visibility = Visibility.Collapsed;
          //Statuszeile_Buttons.Visibility = Visibility.Collapsed;
          //gridLengthLeftColumn = LeftColumn.Width;
          //gridLengthRightColumn = RightColumn.Width;
          ////gridLengthTopRow = TopRow.Height;
          //gridLengthBottomRow = BottomRow.Height;

          //LeftColumn.Width = new GridLength(0, GridUnitType.Star);
          //RightColumn.Width = new GridLength(0, GridUnitType.Star);
          ////TopRow.Height = new GridLength(0, GridUnitType.Star);
          //BottomRow.Height = new GridLength(0, GridUnitType.Star);
        }
      }
    }

    //---------------------------------------------------------------------
    private void ShowWindow()
    {
      _log.Debug("Showing window - showing main window and adjusting visibility of UI elements based on show settings");
      if (DataManager.Instance.WindowIsHidden)
      {
        DataManager.Instance.WindowIsHidden = false;
        Show();
        FadeIn(this, 600);

        //DataManager.Instance.LoadDockLayout("A"); // 8.8.6-osm.131
        if (m_zugfahrtLayoutAktiv) // nur wenn fuer die Zugfahrt ein anderes Layout geladen wurde // 8.8.6-osm.131
        { // 8.8.6-osm.131
          m_zugfahrtLayoutAktiv = false; // 8.8.6-osm.131
          //DataManager.Instance.LoadDockLayout("A"); // 8.8.6-osm.131 // 8.8.6-osm.134
          List<string>? reiter = m_reiterVorZugfahrt; // 8.8.6-osm.134
          m_reiterVorZugfahrt = null; // 8.8.6-osm.134
          //DataManager.Instance.LoadDockLayout("A", aktiveReiter: reiter); // 8.8.6-osm.134 // 8.8.7-osm.190
          DataManager.Instance.LoadDockLayout(DataManager.AktuellesLayout, aktiveReiter: reiter); // 8.8.7-osm.190
          // AvalonDock waehlt beim Einhaengen teils noch nachtraeglich Reiter aus - danach nochmals setzen
          Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() => DataManager.Instance.AktiveReiterSetzen(reiter))); // 8.8.6-osm.134
        } // 8.8.6-osm.131

        //brdCol1.Show(); // = Visibility.Visible;
        ////brdTrains.Visibility = Visibility.Visible;
        //BrdSelTrain.Visibility = Visibility.Visible;
        ////TabControlCol1.Visibility = Visibility.Visible;
        ////brdFahrplaene.Visibility = Visibility.Visible;
        ////GridSplitterFahrplaene.Visibility = Visibility.Visible;
        //DataManager.Instance.LoadingStatus = " ";
        //StatusLine.Visibility = Visibility.Visible;
        //Statuszeile_Buttons.Visibility = Visibility.Visible;


        //LeftColumn.Width = gridLengthLeftColumn;
        //RightColumn.Width = gridLengthRightColumn;
        ////TopRow.Height = gridLengthTopRow;
        //BottomRow.Height = gridLengthBottomRow;


        // make sure that ZusiStart is not covered by another app
        //this.WindowState = WindowState.Normal; // falls minimiert

        // Trick: kurz TopMost setzen
        this.Topmost = true;
        this.Topmost = false;

        // Fokus setzen
        this.Activate();
        this.Focus();
      }
    }

    //---------------------------------------------------------------------
    private void FreightTrains_Filter(object sender, FilterEventArgs e)
    {
      TrainsFilter("Güterzüge", e);
    }

    //---------------------------------------------------------------------
    private void PassengerTrains_Filter(object sender, FilterEventArgs e)
    {
      TrainsFilter("Personenzüge", e);
    }

    //---------------------------------------------------------------------
    private void GeneralTrains_Filter(object sender, FilterEventArgs e)
    {
      _log.Debug("Applying general train filter - filtering train list based on train number and other criteria");
      if (e.Item is TrainsViewModel tvm)
      {
        e.Accepted = true;
        //if (true) //((bool)Checkbox_Personenzüge.IsChecked)
        //{
        //  e.Accepted = tvm.DisplayName == "Personenzüge";
        //}
        //if (true) //((bool)Checkbox_Güterzüge.IsChecked)
        //{
        //  e.Accepted = tvm.DisplayName == "Güterzüge" || e.Accepted;
        //}
        //if (!DataManager.Instance.IsDecoTrainsAllowed) //(!(Checkbox_Personenzüge.IsChecked ?? false) && !(Checkbox_Güterzüge.IsChecked ?? false) && (Checkbox_Dekozüge.IsChecked ?? false))
        //{
        //  e.Accepted = true;
        //}

        DataManager.Instance.FilterZugNummer = getFilterSearchtext(tblFilterZugNummer).Trim();

        //string number = tblFilterZugNummer.Text;

        //string n = number.Replace(" ", "").Trim().ToLower();
        //bool train_found = (string.Compare(n, (z.Nummer).Replace(" ", "").Trim(), true) == 0 ||
        //            string.Compare(n, (z.Gattung + z.Nummer).Replace(" ", "").Trim(), true) == 0);
      }
    }

    //---------------------------------------------------------------------
    private void TrainsFilter(string criteria, FilterEventArgs e)
    {
      if (e.Item is TrainsViewModel tvm)
      {
        e.Accepted = tvm.DisplayName == criteria;
      }
    }

    //---------------------------------------------------------------------
    private void ListBox_PreviewGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
      if (e.NewFocus is DependencyObject d)
      {
        ListBoxItem lbi = d.GetVisualAncestor<ListBoxItem>();
        if (lbi != null && !lbi.IsSelected)
        {
          lbi.IsSelected = true;

          TimeTableOverviewControl ttoc = d.GetVisualAncestor<TimeTableOverviewControl>();
          if (ttoc != null)
          {
            ttoc.RaiseSelectedTimeTableChanged();
          }
        }
      }
    }

    private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
      ScrollViewer scrollViewer = sender as ScrollViewer;
      if (scrollViewer != null)
      {
        if (e.Delta > 0)
        {
          scrollViewer.LineUp();
        }
        else
        {
          scrollViewer.LineDown();
        }

        e.Handled = true;
      }
    }

    //---------------------------------------------------------------------
    private void TimeTableOverviewControl_SelectedTimeTableChanged(object sender, SelectedTimeTableChangedEventArgs e)
    {
      _log.Debug("Selected timetable changed - updating timetable relations and views based on new selection");
      DataManager.UpdateTimeTableRelations(e.TimeTables, e.PreferredSelection);
    }

    //---------------------------------------------------------------------
    private void TreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
      _log.Debug("Selected train changed - updating current train and related views based on new selection");
      if (DataManager.Instance.LayoutWirdGeladen) // 8.8.6-osm.105
      { // 8.8.6-osm.105
        _log.Debug("Auswahl in der Zugliste beim Wechsel des Fenster-Layouts ignoriert"); // 8.8.6-osm.105
        return; // 8.8.6-osm.105
      } // 8.8.6-osm.105
      TrainsViewModel? tvm = e.NewValue as TrainsViewModel;
      DataManager.Instance.CurrentTrainItem = null;
      DataManager.Instance.CurrentTrain = tvm?.Object;

      if (DataManager.Instance.CurrentTrain?.Parent is ZugDatei zd)
      {
        if (zd.Filename.StartsWith(Zusi.DataPath[4]))
        {
          DataManager.Instance.CurrentTrainItem = new TrainItem(DataManager.Instance.CurrentTrain);
          DataManager.Instance.CurrentTrainItem.IsTrainReplaced = true;
        }
      }

    }

    //private async void ReloadPageWithDummyNavigation(string originalUrl)
    //{
    //  try
    //  {
    //    // Navigate to a dummy page
    //    //DataManager.Instance.webview_ZSK.Source = new Uri("about:blank");

    //    // Wait for the dummy page to load completely
    //    //await System.Threading.Tasks.Task.Delay(500); // Adjust delay as needed

    //    // Navigate back to the original page
    //    DataManager.Instance.webview_ZSK.Source = new Uri(originalUrl);

    //    DataManager.Instance.webview_ZSK.Reload();
    //    PositionOverlay();
    //  }

    //  catch
    //  {

    //  }
    //}

    //---------------------------------------------------------------------
    public static bool TrainFiltered_ok(Zug m)
    {
      _log.Debug("Checking if train is accepted by filter - evaluating train number and related criteria against filter settings");
      bool train_accepted = true;

      if (DataManager.Instance.FilterZugNummer != "")
      {
        string n = DataManager.Instance.FilterZugNummer.Replace(" ", "").Trim().ToLower();
        train_accepted = string.IsNullOrEmpty(n) || (m.Gattung + m.Nummer).Replace(" ", "").Trim().ToLower().Contains(n) == true;
        //check for Betriebsstelle
        if (train_accepted == false)
        {
          train_accepted = m.FahrplanEintraege.Any(f => f.Bestrst != null && DataManager.IsValidName(f.Bestrst) && f.Bestrst.Replace(" ", "").Trim().ToLower().Contains(n, StringComparison.OrdinalIgnoreCase));
        }
      }
      return train_accepted;
    }

    //---------------------------------------------------------------------
    public bool TimeTableFiltered_ok(TimeTable m)
    {
      _log.Debug("Checking if timetable is accepted by filter - evaluating timetable name and related criteria against filter settings");
      bool timetable_accepted = true;
      try
      {
        if (m != null && DataManager.Instance.FilterZugNummer != "")
        {
          // Überprüfe, ob ein FoundTimeTable mit TimeTable == m existiert
          timetable_accepted = DataManager.Instance.FoundTimeTables.Any(ft => ft.Object?.TimeTable.Name == m.Name);
        }
        return timetable_accepted;
      }
      catch
      {
        return false;
      }
    }

    private void SelectedTimeTableChanged(object sender, SelectionChangedEventArgs e)
    {
      _log.Debug("Selected timetable relation changed - updating views and related data based on new selection");
      if (DataManager.Instance.LayoutWirdGeladen) // 8.8.6-osm.105
      { // 8.8.6-osm.105
        _log.Debug("Fahrplanauswahl beim Wechsel des Fenster-Layouts ignoriert"); // 8.8.6-osm.105
        return; // 8.8.6-osm.105
      } // 8.8.6-osm.105
      //Ensure the sender is a ListBox
      if (sender is ListBox listBox)
      {

        DataManager.Instance.FoundTimeTableIds = null;

        TimeTableGroup? selectedItem2 = listBox.SelectedItem as TimeTableGroup;
        TimeTableRelation? selectedItem = listBox.SelectedItem as TimeTableRelation;
        //TimeTable selectedTT; // 8.8.6-osm.168 unbenutzt
        _log.Debug("Selected item: " + (selectedItem != null ? selectedItem.TimeTable.Name : "null") + ", Selected group: " + (selectedItem2 != null ? selectedItem2.GroupID : "null"));

        DataManager.SearchVehicleGroupValue = null;
        DataManager.SearchTrainValue = null;
        if (selectedItem2 != null) // Timetablegroup
        {
          _log.Debug("Selected item is a TimeTableGroup" + selectedItem2.GroupID);
          setgroupboxcolor("ExpFpl", "GrpFpl", System.Windows.Media.Brushes.White, newtitle: selectedItem2.GroupID);
          if (DataManager.Instance.SkipTimeTableSelectionUpdate > 0)
          {
            selectedItem = null;
            DataManager.Instance.SkipTimeTableSelectionUpdate -= 1;
          }
          else
          {
            //DataManager.Instance.SkipTimeTableSelectionUpdate = true;
            List<TimeTable> timeTables = selectedItem2.Members;
            //DataManager.Instance.UpdateTimeTableRelations_impl(selectedItem2.Members, 0);
            DataManager.Instance.SelectedTimeTableRelation = null;

            int n = timeTables.Count;

            DataManager.Instance.Relations.Clear();
            for (int i = 0; i < n; i++)
            {
              TimeTableRelation ttr = new(i + 1, timeTables[i]);

              DataManager.Instance.Relations.Add(ttr);

            }

            if (DataManager.Instance.Relations.Count >= 1)
            {

              DataManager.Instance.SelectedTimeTableRelation = DataManager.Instance.Relations[0];

              //if (!string.IsNullOrEmpty(SelectedTimeTableRelation.Begruessungsdatei))
              //{
              //  DataManager.Instance.webview.Source = new Uri(SelectedTimeTableRelation.Begruessungsdatei);
              //}
              //if (!string.IsNullOrEmpty(SelectedTimeTableRelation.TimeTable.GetDocument().Filename))
              //{

              //  DataPathType dtp = DataPathType.Unknown;
              //  string orgRelativeTimetableName = Zusi.GetRelativePathOf(SelectedTimeTableRelation.TimeTable.GetDocument().Filename, ref dtp);
              //  orgRelativeTimetableName = orgRelativeTimetableName.Replace("\\", "%5C");
              //  string url = "https://www.zusidatenbank.de/fahrplan/" + orgRelativeTimetableName;


              //  DataManager.Instance.webview_ZDB.Source = new Uri(url);
              //}
            }
            // **Overlay **
            //PositionOverlay();
          }
        }

        // Call your desired function or logic
        if (selectedItem != null)
        {
          if (!string.IsNullOrEmpty(selectedItem.Begruessungsdatei))
          {
            //DataManager.Instance.webview.Source = new Uri(selectedItem.Begruessungsdatei);
            DataManager.Instance.set_websource(DataManager.Instance.tab_title_docu, selectedItem.Begruessungsdatei);
          }
          //if (false) //_activetab == 2)
          //{
          //  System.Windows.Point point = selectedItem.TimeTable.Utm.ToLatLon();
          //  string zsk_url = DataManager.Instance.options.ZSK_Url + "#" + point.ToString(System.Globalization.CultureInfo.InvariantCulture) + "/10";
          //  zsk_url = zsk_url.Replace(",", "/");
          //  ReloadPageWithDummyNavigation(zsk_url);
          //}
          //  //listBox.UnselectAll();
          //  //listBox.UpdateLayout();
        }

      }
    }


    private void SelectedTimeTableRelationChanged(object sender, SelectionChangedEventArgs e)
    {
      _log.Debug("Selected timetable relation changed - updating views and related data based on new selection");
      // Ensure the sender is a ListBox
      if (sender is ListBox listBox)
      {
        // Get the selected item
        TimeTableRelation? selectedItem = listBox.SelectedItem as TimeTableRelation;
        _log.Debug("Selected item: " + (selectedItem != null ? selectedItem.TimeTable.Name : "null"));

        // Call your desired function or logic
        if (selectedItem != null)
        {
          if (!string.IsNullOrEmpty(selectedItem.Begruessungsdatei))
          {
            //DataManager.Instance.webview.Source = new Uri(selectedItem.Begruessungsdatei);
            _log.Debug("Selected timetable relation has a greeting file - setting web source to " + selectedItem.Begruessungsdatei);
            DataManager.Instance.set_websource(DataManager.Instance.tab_title_docu, selectedItem.Begruessungsdatei);
          }
          //if (false) // _activetab == 2)
          //{
          //  System.Windows.Point point = selectedItem.TimeTable.Utm.ToLatLon();
          //  string zsk_url = DataManager.Instance.options.ZSK_Url + "#" + point.ToString(System.Globalization.CultureInfo.InvariantCulture) + "/10";
          //  zsk_url = zsk_url.Replace(",", "/");
          //  ReloadPageWithDummyNavigation(zsk_url);
          //}
          //if (_activetab == 5)
          //{
          //  System.Windows.Point point = selectedItem.TimeTable.Utm.ToLatLon();
          //  UpdateMarkerPosition(point.Y, point.X);
          //}
        }
        //listBox.UnselectAll();
        //listBox.UpdateLayout();
      }
    }

    // ------------------------------------------------------------ 8.8.4-osm.21: Mausrad weiterreichen
    /// <summary>
    /// Eine ListBox in einem aeusseren ScrollViewer hat einen eigenen ScrollViewer, der bei unbegrenzter Hoehe nichts
    /// scrollen kann, das Mausrad aber trotzdem verbraucht. Kann die Liste selbst nicht (mehr) scrollen, wird das
    /// Ereignis an das umgebende Element weitergegeben, damit der aeussere Bereich scrollt.
    /// </summary>
    private void MausradWeiterreichen_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
      if (e.Handled || sender is not DependencyObject quelle)
        return;
      var innen = FindeScrollViewer(quelle);
      if (innen != null)
      {
        bool kannHoch = e.Delta > 0 && innen.VerticalOffset > 0;
        bool kannRunter = e.Delta < 0 && innen.VerticalOffset < innen.ScrollableHeight;
        if (kannHoch || kannRunter)
          return; // die Liste scrollt selbst
      }
      e.Handled = true;
      var weiter = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
      {
        RoutedEvent = UIElement.MouseWheelEvent,
        Source = sender,
      };
      (VisualTreeHelper.GetParent(quelle) as UIElement)?.RaiseEvent(weiter);
    }

    // ------------------------------------------------------------ 8.8.4-osm.22: Favoriten-Gruppen und Filter
    private bool m_favoritenAnsichtGeplant = false;
    private bool m_favoritenGruppeWirdGesetzt = false;

    /// <summary>Aktualisierung gebuendelt nach dem Laden/Aendern der Favoritenliste ausfuehren.</summary>
    private void PlaneFavoritenAnsicht()
    {
      if (m_favoritenAnsichtGeplant)
        return;
      m_favoritenAnsichtGeplant = true;
      Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
      {
        m_favoritenAnsichtGeplant = false;
        AktualisiereFavoritenAnsicht();
      }));
    }

    /// <summary>
    /// Gruppiert die Favoriten, sobald mindestens einer eine Gruppe hat (sonst bleibt die Liste wie bisher),
    /// und wendet den Filter an.
    /// </summary>
    private void AktualisiereFavoritenAnsicht()
    {
      var lb = lbFavoriten;
      if (lb == null)
        return;
      bool gruppieren = DataManager.Instance.RecentTrains.Any(r => !string.IsNullOrWhiteSpace(r.Gruppe));
      bool filtern = !string.IsNullOrWhiteSpace(tbFavoritenFilter?.Text);
      using (lb.Items.DeferRefresh())
      {
        lb.Items.GroupDescriptions.Clear();
        lb.Items.SortDescriptions.Clear();
        if (gruppieren)
        {
          lb.Items.SortDescriptions.Add(new System.ComponentModel.SortDescription(nameof(RecentTrain.GruppeSortierung), System.ComponentModel.ListSortDirection.Ascending));
          lb.Items.SortDescriptions.Add(new System.ComponentModel.SortDescription(nameof(RecentTrain.Used), System.ComponentModel.ListSortDirection.Descending));
          lb.Items.GroupDescriptions.Add(new PropertyGroupDescription(nameof(RecentTrain.GruppeAnzeige)));
        }
        lb.Items.Filter = filtern ? FavoritPasstZumFilter : null;
      }
    }

    private bool FavoritPasstZumFilter(object o)
    {
      if (o is not RecentTrain rt)
        return true;
      string f = tbFavoritenFilter.Text.Trim();
      if (f.Length == 0)
        return true;
      string text = $"{rt.Train?.Gattung} {rt.Train?.Nummer} {rt.Train?.Gattung}{rt.Train?.Nummer} {rt.TimeTableName} {rt.Comment} {rt.Gruppe}";
      return text.Contains(f, StringComparison.OrdinalIgnoreCase);
    }

    // 8.8.4-osm.71: Favorit direkt als ausgewaehlten Zug uebernehmen (wie eine Auswahl in der Zugliste)
    private void FavZugDirekt_Changed(object sender, RoutedEventArgs e)
    {
      bool ein = chkFavZugDirekt.IsChecked == true;
      if (Properties.Settings.Default.FAV_ZugDirektUebernehmen != ein)
      {
        Properties.Settings.Default.FAV_ZugDirektUebernehmen = ein;
        Properties.Settings.Default.Save();
      }
      if (ein)
        UebernimmFavoritAlsZug(DataManager.Instance.SelectedRecentTrain);
    }

    private void LbFavoriten_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      if (chkFavZugDirekt.IsChecked == true)
        UebernimmFavoritAlsZug(DataManager.Instance.SelectedRecentTrain);
    }

    private void UebernimmFavoritAlsZug(RecentTrain? rt)
    {
      Zug? zug = rt?.Train;
      if (zug == null)
        return;
      _log.Debug($"Favorit direkt uebernommen: {zug.Gattung} {zug.Nummer}");
      DataManager.Instance.CurrentTrainItem = null;
      DataManager.Instance.CurrentTrain = zug;
      // wie TreeView_SelectedItemChanged: Zug aus dem Loktausch-Ordner als ersetzten Zug kennzeichnen
      if (zug.Parent is ZugDatei zd && zd.Filename.StartsWith(Zusi.DataPath[4]))
      {
        DataManager.Instance.CurrentTrainItem = new TrainItem(zug);
        DataManager.Instance.CurrentTrainItem.IsTrainReplaced = true;
      }
    }

    private void FavoritenFilter_TextChanged(object sender, TextChangedEventArgs e)
    {
      AktualisiereFavoritenAnsicht();
    }

    private void FavoritenFilterLeeren_Click(object sender, RoutedEventArgs e)
    {
      tbFavoritenFilter.Text = "";
    }

    private void FavoritGruppeFestlegen_Click(object sender, RoutedEventArgs e)
    {
      RecentTrain rt = DataManager.Instance.SelectedRecentTrain;
      if (rt == null)
      {
        System.Windows.MessageBox.Show("Bitte zuerst einen Favoriten auswählen.", "Gruppe festlegen");
        return;
      }
      var vorhandene = DataManager.Instance.RecentTrains
          .Select(r => r.Gruppe)
          .Where(g => !string.IsNullOrWhiteSpace(g))
          .Distinct(StringComparer.OrdinalIgnoreCase)
          .OrderBy(g => g, StringComparer.CurrentCultureIgnoreCase)
          .ToList();
      string? neu = FrageFavoritenGruppe(rt, vorhandene);
      if (neu == null)
        return;
      // gleiche Schreibweise wie eine vorhandene Gruppe verwenden
      neu = vorhandene.FirstOrDefault(g => string.Equals(g, neu, StringComparison.OrdinalIgnoreCase)) ?? neu;
      SetzeFavoritenGruppe(rt, neu);
    }

    private void FavoritGruppeEntfernen_Click(object sender, RoutedEventArgs e)
    {
      RecentTrain rt = DataManager.Instance.SelectedRecentTrain;
      if (rt != null && !string.IsNullOrWhiteSpace(rt.Gruppe))
        SetzeFavoritenGruppe(rt, "");
    }

    private void SetzeFavoritenGruppe(RecentTrain rt, string gruppe)
    {
      rt.Gruppe = gruppe;
      DataManager.Instance.RecentTrains.Save();
      AktualisiereFavoritenAnsicht();
      lbFavoriten.SelectedItem = rt;
      lbFavoriten.ScrollIntoView(rt);
    }

    /// <summary>Kleiner Dialog: vorhandene Gruppe waehlen oder neue eingeben. null = abgebrochen.</summary>
    private string? FrageFavoritenGruppe(RecentTrain rt, List<string> vorhandene)
    {
      var auswahl = new System.Windows.Controls.ComboBox
      {
        IsEditable = true,
        ItemsSource = vorhandene,
        Text = rt.Gruppe,
        MinWidth = 280,
        Margin = new Thickness(0, 6, 0, 12),
      };
      var ok = new System.Windows.Controls.Button { Content = "OK", IsDefault = true, MinWidth = 80, Margin = new Thickness(0, 0, 8, 0) };
      var abbrechen = new System.Windows.Controls.Button { Content = "Abbrechen", IsCancel = true, MinWidth = 80 };
      var knoepfe = new System.Windows.Controls.StackPanel { Orientation = System.Windows.Controls.Orientation.Horizontal, HorizontalAlignment = System.Windows.HorizontalAlignment.Right };
      knoepfe.Children.Add(ok);
      knoepfe.Children.Add(abbrechen);
      var inhalt = new System.Windows.Controls.StackPanel { Margin = new Thickness(12) };
      inhalt.Children.Add(new System.Windows.Controls.TextBlock
      {
        Text = $"Gruppe für {rt.Train?.Gattung} {rt.Train?.Nummer} (leer = ohne Gruppe):",
      });
      inhalt.Children.Add(auswahl);
      inhalt.Children.Add(knoepfe);
      var dlg = new System.Windows.Window
      {
        Title = "Gruppe festlegen",
        Content = inhalt,
        SizeToContent = SizeToContent.WidthAndHeight,
        ResizeMode = ResizeMode.NoResize,
        WindowStartupLocation = WindowStartupLocation.CenterOwner,
        ShowInTaskbar = false,
        Owner = this,
      };
      ok.Click += (s, e) => dlg.DialogResult = true;
      dlg.Loaded += (s, e) => auswahl.Focus();
      if (dlg.ShowDialog() != true)
        return null;
      return (auswahl.Text ?? "").Trim().Replace("|", "/"); // '|' trennt die gespeicherten zugeklappten Gruppen
    }

    // Auf-/zugeklappte Gruppen merken (Einstellung FAV_ZugeklappteGruppen, Trenner '|')
    private static HashSet<string> LiesZugeklappteGruppen() =>
        new((ZusiStart.Properties.Settings.Default.FAV_ZugeklappteGruppen ?? "").Split('|', StringSplitOptions.RemoveEmptyEntries));

    private void FavoritenGruppe_Loaded(object sender, RoutedEventArgs e)
    {
      if (sender is System.Windows.Controls.Expander ex && ex.DataContext is CollectionViewGroup g)
      {
        m_favoritenGruppeWirdGesetzt = true;
        ex.IsExpanded = !LiesZugeklappteGruppen().Contains(g.Name?.ToString() ?? "");
        m_favoritenGruppeWirdGesetzt = false;
      }
    }

    private void FavoritenGruppe_Umgeschaltet(object sender, RoutedEventArgs e)
    {
      if (m_favoritenGruppeWirdGesetzt || sender is not System.Windows.Controls.Expander ex || ex.DataContext is not CollectionViewGroup g)
        return;
      var zu = LiesZugeklappteGruppen();
      string name = g.Name?.ToString() ?? "";
      if (ex.IsExpanded)
        zu.Remove(name);
      else
        zu.Add(name);
      ZusiStart.Properties.Settings.Default.FAV_ZugeklappteGruppen = string.Join("|", zu);
      ZusiStart.Properties.Settings.Default.Save();
      e.Handled = true; // nicht an aeussere Expander weiterreichen
    }

    // ------------------------------------------------------------ 8.8.4-osm.21: Loktausch aus der Lokliste
    /// <summary>Rechtsklick waehlt den Eintrag unter dem Mauszeiger aus, damit sich das Kontextmenue auf ihn bezieht
    /// (Lokliste; 8.8.4-osm.22: auch Favoritenliste).</summary>
    private void Lokliste_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
    {
      DependencyObject? d = e.OriginalSource as DependencyObject;
      while (d != null && d is not System.Windows.Controls.ListBoxItem)
        d = (d is Visual || d is System.Windows.Media.Media3D.Visual3D) ? VisualTreeHelper.GetParent(d) : LogicalTreeHelper.GetParent(d);
      if (d is System.Windows.Controls.ListBoxItem item)
        item.IsSelected = true;
    }

    /// <summary>Legt fuer die markierte Lok eine Austauschlok an (Name, Fahrzeugdatei, Variante) und speichert die Liste.</summary>
    private void LokZurTauschliste_Click(object sender, RoutedEventArgs e)
    {
      const string titel = "Loktauschliste";
      if (lbLokliste.SelectedItem is not VehicleContainer vc || vc.Group?.Variant == null || vc.Vehicle == null)
      {
        System.Windows.MessageBox.Show("Bitte zuerst eine Lok in der Lokliste auswählen.", titel);
        return;
      }
      try
      {
        string? datei = vc.Vehicle.GetDocument()?.Filename;
        if (string.IsNullOrEmpty(datei) || !System.IO.File.Exists(datei)) // 8.8.4-osm.23: voll qualifiziert (using static WebRequestMethods)
        {
          System.Windows.MessageBox.Show("Die Fahrzeugdatei dieser Lok wurde nicht gefunden.", titel);
          return;
        }
        var fv = vc.Group.Variant;
        DataManager dm = DataManager.Instance;

        // schon vorhanden? (gleiche Datei und Variante)
        var vorhanden = dm.ReplacementLocos.FirstOrDefault(rl =>
            string.Equals(rl.VehicleFile, datei, StringComparison.OrdinalIgnoreCase) &&
            rl.SelectedVariant != null && rl.SelectedVariant.IDHaupt == fv.IDHaupt && rl.SelectedVariant.IDNeben == fv.IDNeben);
        if (vorhanden != null)
        {
          System.Windows.MessageBox.Show($"Diese Lok ist bereits als \"{vorhanden.Name}\" in der Loktauschliste.", titel);
          return;
        }

        var lok = new ReplacementLoco();
        lok.VehicleFile = datei;  // liest die Varianten der Fahrzeugdatei ein
        var variante = lok.Variants.FirstOrDefault(v => v.IDHaupt == fv.IDHaupt && v.IDNeben == fv.IDNeben);
        if (variante != null)
          lok.SelectedVariant = variante;
        string beschreibung = fv.Beschreibung;
        lok.Name = string.IsNullOrWhiteSpace(beschreibung) ? vc.DisplayName : $"{vc.DisplayName} – {beschreibung}";

        if (!lok.IsValid)
        {
          System.Windows.MessageBox.Show("Für diese Lok konnte keine gültige Austauschlok angelegt werden.", titel);
          return;
        }

        dm.ReplacementLocos.Add(lok);
        dm.SaveReplacementLocos();
        _log.Info($"Austauschlok aus Lokliste angelegt: {lok.Name} ({datei})");
        System.Windows.MessageBox.Show(
          $"\"{lok.Name}\" wurde zur Loktauschliste hinzugefügt.\n\n" +
          "Zum Tauschen einen Zug auswählen und Zugtausch → Loktausch → Lok tauschen wählen.", titel);
      }
      catch (Exception ex)
      {
        _log.Error("LokZurTauschliste: " + ex);
        System.Windows.MessageBox.Show("Fehler beim Hinzufügen zur Loktauschliste: " + ex.Message, titel);
      }
    }

    private static ScrollViewer? FindeScrollViewer(DependencyObject element)
    {
      if (element is ScrollViewer sv)
        return sv;
      for (int i = 0; i < VisualTreeHelper.GetChildrenCount(element); i++)
      {
        var gefunden = FindeScrollViewer(VisualTreeHelper.GetChild(element, i));
        if (gefunden != null)
          return gefunden;
      }
      return null;
    }

    // ------------------------------------------------------------ 8.8.4-osm.15: Fahrplaene als Liste nach Jahr
    private ItemsPanelTemplate? m_fplButtonPanel;
    private DataTemplate? m_fplButtonTemplate;
    private GroupStyle? m_fplGroupStyle;            // 8.8.4-osm.32
    private bool m_fplAnsichtGeplant = false;       // 8.8.4-osm.32

    /// <summary>8.8.4-osm.32: Ansicht gebuendelt neu anwenden, nachdem die Fahrplanliste neu gefuellt wurde.</summary>
    private void PlaneFahrplanAnsicht()
    {
      if (m_fplAnsichtGeplant || m_fplButtonPanel == null)
        return;
      m_fplAnsichtGeplant = true;
      Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
      {
        m_fplAnsichtGeplant = false;
        WendeFahrplanAnsichtAn(chkFahrplanListe.IsChecked == true);
      }));
    }

    private void ChkFahrplanListe_Changed(object sender, RoutedEventArgs e)
    {
      if (m_fplButtonPanel == null)
        return; // noch in InitializeComponent
      bool liste = chkFahrplanListe.IsChecked == true;
      ZusiStart.Properties.Settings.Default.FP_ListeNachJahr = liste;
      ZusiStart.Properties.Settings.Default.Save();
      WendeFahrplanAnsichtAn(liste);
    }

    /// <summary>Schaltet die Fahrplanliste zwischen Buttons und Liste (gruppiert) um; beide nach Jahr absteigend sortiert (8.8.4-osm.16).</summary>
    private void WendeFahrplanAnsichtAn(bool liste)
    {
      var lb = ListTimeTables;
      // Sortierung/Gruppierung haengen an der ItemCollection und bleiben erhalten, wenn Relations neu befuellt wird
      using (lb.Items.DeferRefresh())
      {
        lb.Items.SortDescriptions.Clear();
        lb.Items.GroupDescriptions.Clear();
        // 8.8.4-osm.16: Sortierung nach Jahr gilt jetzt fuer Buttons und Liste; Gruppierung nur in der Liste
        // 8.8.4-osm.31: Buttons nach Namen, Liste weiter nach Jahr (absteigend) mit Gruppen
        if (liste)
        {
          lb.Items.SortDescriptions.Add(new System.ComponentModel.SortDescription(nameof(TimeTableRelation.Jahr), System.ComponentModel.ListSortDirection.Descending));
          lb.Items.SortDescriptions.Add(new System.ComponentModel.SortDescription(nameof(TimeTableRelation.StartzeitSortierung), System.ComponentModel.ListSortDirection.Descending));
          lb.Items.SortDescriptions.Add(new System.ComponentModel.SortDescription(nameof(TimeTableRelation.TimeTableName), System.ComponentModel.ListSortDirection.Ascending));
          lb.Items.GroupDescriptions.Add(new PropertyGroupDescription(nameof(TimeTableRelation.JahrText)));
        }
        else
        {
          lb.Items.SortDescriptions.Add(new System.ComponentModel.SortDescription(nameof(TimeTableRelation.TimeTableName), System.ComponentModel.ListSortDirection.Ascending));
        }
      }
      // 8.8.4-osm.32: GroupStyle nur in der Listenansicht - sonst stapelt eine (auch versehentliche) Gruppierung
      // die Buttons senkrecht, weil jede Gruppe ihre Eintraege in einem StackPanel anordnet
      lb.GroupStyle.Clear();
      if (liste && m_fplGroupStyle != null)
        lb.GroupStyle.Add(m_fplGroupStyle);
      if (liste)
      {
        lb.ItemsPanel = (ItemsPanelTemplate)lb.FindResource("FplPanelListe");
        lb.ItemTemplate = (DataTemplate)lb.FindResource("FplListeTemplate");
        lb.ItemContainerStyle = (Style)lb.FindResource("FplListeItemStyle");
      }
      else
      {
        //lb.ItemsPanel = m_fplButtonPanel; // 8.8.4-osm.32
        lb.ItemsPanel = (ItemsPanelTemplate)lb.FindResource("FplPanelButtons"); // 8.8.4-osm.32
        lb.ItemTemplate = m_fplButtonTemplate;
        lb.ItemContainerStyle = null; // implizites Button-Style aus ListBox.Resources gilt wieder
      }
      _log.Debug($"Fahrplanansicht: {(liste ? "Liste" : "Buttons")}, Gruppen={lb.Items.GroupDescriptions.Count}, GroupStyle={lb.GroupStyle.Count}, Eintraege={lb.Items.Count}"); // 8.8.4-osm.32
      // 8.8.4-osm.33: einheitliche Button-Breite erst setzen, wenn die Eintraege erzeugt sind
      Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(PasseFahrplanButtonBreiteAn));
    }

    /// <summary>
    /// 8.8.4-osm.33: Alle Fahrplan-Buttons so breit wie der breiteste (WrapPanel.ItemWidth), hoechstens so breit wie die Liste.
    /// In der Listenansicht wird nichts gesetzt.
    /// </summary>
    private void PasseFahrplanButtonBreiteAn()
    {
      var lb = ListTimeTables;
      // 8.8.4-osm.34: Listenansicht - Spalten in den Jahresgruppen
      if (chkFahrplanListe.IsChecked == true)
      {
        PasseFahrplanListeSpaltenAn();
        return;
      }
      var panel = FindeVisualChild<WrapPanel>(lb);
      if (panel == null)
        return;
      //if (chkFahrplanListe.IsChecked == true) { panel.ItemWidth = double.NaN; return; } // 8.8.4-osm.34: oben behandelt
      double max = 0;
      foreach (var item in lb.Items)
      {
        if (lb.ItemContainerGenerator.ContainerFromItem(item) is FrameworkElement container)
        {
          // natuerliche Breite ermitteln, unabhaengig von einer bereits gesetzten ItemWidth
          container.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
          max = Math.Max(max, container.DesiredSize.Width);
        }
      }
      if (max <= 0)
        return;
      double verfuegbar = lb.ActualWidth - SystemParameters.VerticalScrollBarWidth - 4;
      panel.ItemWidth = (verfuegbar > 50) ? Math.Min(Math.Ceiling(max), verfuegbar) : Math.Ceiling(max);
    }

    /// <summary>
    /// 8.8.4-osm.34: "Liste nach Jahr" in 1-3 Spalten: so viele, wie der breiteste Eintrag nebeneinander zulaesst.
    /// Gesetzt wird ItemWidth der WrapPanels in den Jahresgruppen.
    /// </summary>
    private void PasseFahrplanListeSpaltenAn()
    {
      var lb = ListTimeTables;
      double max = 0;
      foreach (var item in lb.Items)
      {
        if (lb.ItemContainerGenerator.ContainerFromItem(item) is FrameworkElement container)
        {
          container.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
          max = Math.Max(max, container.DesiredSize.Width);
        }
      }
      double verfuegbar = lb.ActualWidth - SystemParameters.VerticalScrollBarWidth - 8;
      double itemWidth = double.NaN; // einspaltig: natuerliche Breite
      if (max > 0 && verfuegbar > 0)
      {
        int spalten = Math.Clamp((int)Math.Floor(verfuegbar / max), 1, 3);
        itemWidth = (spalten > 1) ? Math.Floor(verfuegbar / spalten) : Math.Max(max, verfuegbar);
      }
      foreach (var panel in FindeAlleVisualChildren<WrapPanel>(lb))
        panel.ItemWidth = itemWidth;
    }

    private static IEnumerable<T> FindeAlleVisualChildren<T>(DependencyObject element) where T : DependencyObject
    {
      for (int i = 0; i < VisualTreeHelper.GetChildrenCount(element); i++)
      {
        var kind = VisualTreeHelper.GetChild(element, i);
        if (kind is T gefunden)
          yield return gefunden;
        foreach (var tiefer in FindeAlleVisualChildren<T>(kind))
          yield return tiefer;
      }
    }

    private static T? FindeVisualChild<T>(DependencyObject element) where T : DependencyObject
    {
      for (int i = 0; i < VisualTreeHelper.GetChildrenCount(element); i++)
      {
        var kind = VisualTreeHelper.GetChild(element, i);
        if (kind is T gefunden)
          return gefunden;
        var tiefer = FindeVisualChild<T>(kind);
        if (tiefer != null)
          return tiefer;
      }
      return null;
    }

    private void SelectedTimeTableRelationChanged2(object sender, SelectionChangedEventArgs e)
    {
      _log.Debug("Selected timetable relation changed (version 2) - updating views and related data based on new selection");
      // Ensure the sender is a ListBox
      if (sender is ListBox listBox)
      {
        // Get the selected item
        TimeTableRelation? selectedItem = listBox.SelectedItem as TimeTableRelation;
        _log.Debug("Selected item: " + (selectedItem != null ? selectedItem.TimeTable.Name : "null"));

        // Call your desired function or logic
        if (selectedItem != null)
        {
          Options optionen = DataManager.Instance.options; // 8.8.7-osm.248
          if (optionen.RO_trainselectioncriteria_Stations && !optionen.StartOnlySelectedTrain && selectedItem.TimeTable.StrModules != null) // 8.8.7-osm.248
            _ = FahrplanauswahlLader.LiesVorab(selectedItem.TimeTable.StrModules.Select(m => m.Datei?.Dateiname)); // 8.8.7-osm.248
          if (!string.IsNullOrEmpty(selectedItem.Begruessungsdatei))
          {
            //DataManager.Instance.webview.Source = new Uri(selectedItem.Begruessungsdatei);
            string begruessungsdatei_filename = selectedItem.Begruessungsdatei;
            _log.Debug("Selected timetable relation has a greeting file - original filename: " + begruessungsdatei_filename);
            if (begruessungsdatei_filename.StartsWith("file:///"))
            {
              DataPathType dpt = DataPathType.Unknown;
              string bdf_relativefilename = Zusi.GetRelativePathOf(begruessungsdatei_filename.Substring("file:///".Length).Replace("/", "\\"), ref dpt);
              dpt = DataPathType.DataDir;
              string bdf_absolute_filename = Zusi.GetAbsolutePathOf(bdf_relativefilename, ref dpt);
              if (System.IO.File.Exists(bdf_absolute_filename))
                begruessungsdatei_filename = "file:///" + bdf_absolute_filename.Replace("\\", "/");
              else
              {
                dpt = DataPathType.Official;
                bdf_absolute_filename = Zusi.GetAbsolutePathOf(bdf_relativefilename, ref dpt);
                if (System.IO.File.Exists(bdf_absolute_filename))
                  begruessungsdatei_filename = "file:///" + bdf_absolute_filename.Replace("\\", "/"); ;
              }
            }

            DataManager.Instance.set_websource(DataManager.Instance.tab_title_docu, begruessungsdatei_filename);
          }
          DataManager.Instance.LaNumberList.Clear();
          //if (false) //_activetab == 2)
          //{
          //  System.Windows.Point point = selectedItem.TimeTable.Utm.ToLatLon();
          //  string zsk_url = DataManager.Instance.options.ZSK_Url + "#" + point.ToString(System.Globalization.CultureInfo.InvariantCulture) + "/10";
          //  zsk_url = zsk_url.Replace(",", "/");
          //  ReloadPageWithDummyNavigation(zsk_url);
          //}

          if (FeatureManager.feature_enabled(FeatureManager.Features.Tracking))
          {
            //Log.Debug("Fahrpult_DataProcessor - UTM" + selectedItem.TimeTable.Utm.ToString());
            _log.Debug("Selected timetable relation has tracking feature enabled - updating marker position based on timetable UTM coordinates");
            System.Windows.Point point = selectedItem.TimeTable.Utm.ToLatLon();
            UpdateMarkerPosition(point.Y, point.X);
            _log.Debug("Updated marker position to " + point.Y.ToString() + "," + point.X.ToString());
            ZusiKlassenLib.Common.UTM fplUtm = selectedItem.TimeTable.Utm;                // 8.8.4-osm.51 // 8.8.6-osm.109
            if (fplUtm != null && fplUtm.Zone != 0)                                        // 8.8.4-osm.51
              RouteGraphControl?.ZentriereAufUtm(fplUtm.WE, fplUtm.NS, fplUtm.Zone);       // 8.8.4-osm.51 auch im ZUSI-Routegraph
            //UpdateRailwayOverlay(point.Y, point.X);
            DataManager.Instance.used_streckenmodule = [];
            DataManager.Instance.routeGraphOpenFile = selectedItem.TimeTable.GetDocument().Filename;
            UpdateRouteGraph2(selectedItem.TimeTable.GetDocument().Filename);

          }
        }
        //listBox.UnselectAll();
        //listBox.UpdateLayout();
      }
    }

    // 8.8.4-osm.50: Dock-Fenster ueber die ContentId suchen und in den Vordergrund holen
    // (nach dem Laden eines Layouts koennen die x:Name-Felder der LayoutAnchorables veraltet sein)
    private void ZeigeDockFenster(string contentId)
    {
      try
      {
        LayoutAnchorable? anchorable = DockManager.Layout.Descendents().OfType<LayoutAnchorable>().FirstOrDefault(a => a.ContentId == contentId);
        if (anchorable != null)
        {
          if (anchorable.IsHidden)
            anchorable.Show();
          anchorable.IsSelected = true;
          anchorable.IsActive = true;
        }
      }
      catch (Exception ex)
      {
        _log.Debug("Dock-Fenster " + contentId + " konnte nicht angezeigt werden: " + ex.Message);
      }
    }

    public async void UpdateRouteGraph2(string filename)
    {
      _log.Debug("Updating route graph - attempting to update route graph view based on selected timetable's document filename: " + filename);
      // 8.8.4-osm.9: nur automatisch erzeugen, wenn im Routegraph eingeschaltet; routeGraphOpenFile bleibt fuer "Generate RouteGraph" gemerkt
      if (!ZusiStart.Properties.Settings.Default.RG_AutoErzeugen)
      {
        _log.Debug("Routegraph wird nicht automatisch erzeugt (Option aus)");
        return;
      }
      if (!ZusiStart.Properties.Settings.Default.RG_FahrplanRoutegraph) // 8.8.4-osm.81
      {
        _log.Debug("Routegraph wird nicht automatisch erzeugt (Routegraph für einzelnen Fahrplan aus)");
        return;
      }
      try
      {
        // 8.8.4-osm.50: Seit AvalonDock liegt der Routegraph im Dock-Fenster RouteGraphAnchorable (RouteGraphControl),
        // nicht mehr in DataManager.Instance.Tabs / InfoTabControl - die alte Abfrage traf nie zu (oder lief ins catch).
        // Ist der Routegraph sichtbar, sofort erzeugen; sonst bleibt routeGraphOpenFile gesetzt und
        // RouteGraph2Control_Loaded erzeugt ihn, sobald das Fenster eingeblendet wird.
        RouteGraph2Control routeGraph2Control = RouteGraphControl;                                  // 8.8.4-osm.50
        if (routeGraph2Control != null && routeGraph2Control.IsLoaded && routeGraph2Control.IsVisible) // 8.8.4-osm.50
        {
          routeGraph2Control.ModulOeffnen([filename]);  // 8.8.4-osm.50
          DataManager.Instance.routeGraphOpenFile = ""; // 8.8.4-osm.50
        }
        else
        {
          _log.Debug("Routegraph nicht sichtbar - wird beim Einblenden erzeugt"); // 8.8.4-osm.50
        }
        //TabViewModel? zdbTab = DataManager.Instance.Tabs.FirstOrDefault(t => t.Title == DataManager.Instance.tab_title_routegraph); // 8.8.4-osm.50
        //if (zdbTab.RouteGraphContent != null)
        //{
        //  TabViewModel tabvm = InfoTabControl.SelectedValue as TabViewModel;
        //  string currenttabtitle = tabvm.Title;
        //  if (currenttabtitle == DataManager.Instance.tab_title_routegraph) // only execute when routegraph tab is active
        //  {
        //    RouteGraph2Control routeGraph2Control = zdbTab.RouteGraphContent as RouteGraph2Control;
        //    routeGraph2Control.ModulOeffnen([filename]);
        //    DataManager.Instance.routeGraphOpenFile = "";
        //  }
        //}
      }
      catch (Exception ex)
      {
        LogHelper.LogException(ex, "Something went wrong updating routegraph");
      }

    }

    public async void UpdateRailwayOverlay(double latitude, double longitude)
    {
      return; ; // temporär deaktiviert
                //TabViewModel? zdbTab = DataManager.Instance.Tabs.FirstOrDefault(t => t.Title == DataManager.Instance.tab_title_tracking);
                //var loader = new RailwayPolylineOverlayWpf(zdbTab.gmap);
                //double minLat = latitude - 0.01;
                //double minLong = longitude - 0.01;
                //double maxLat = latitude + 0.01;
                //double maxLong = longitude + 0.01;
                //await loader.LoadRailwayOverlayAsync(minLat, minLong, maxLat, maxLong);
    }

    //---------------------------------------------------------------------
    private void FoundTimeTableTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
      _log.Debug("Selected found timetable changed - updating current found timetable and related views based on new selection");
      FoundTimeTableViewModel? stt = e.NewValue as FoundTimeTableViewModel;
      DataManager.Instance.SetFoundTimeTable(stt?.Object);
      if (stt != null)
      {
        DataManager.Instance.FoundTimeTableTitle = stt.DisplayName;
      }
    }

    //---------------------------------------------------------------------
    private void FoundTrainTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
      _log.Debug("Selected found train changed - updating current found train and related views based on new selection");
      if (DataManager.Instance.LayoutWirdGeladen) // 8.8.6-osm.105
        return; // 8.8.6-osm.105
      TrainsViewModel? tvm = e.NewValue as TrainsViewModel;
      DataManager.Instance.CurrentTrain = tvm?.Object;
    }

    //---------------------------------------------------------------------
    private void TbxTrainNumber_GotFocus(object sender, RoutedEventArgs e)
    {
      //tblkMessage.Visibility = Visibility.Hidden;
    }

    //---------------------------------------------------------------------
    private void TbxTrainNumber_TextChanged(object sender, EventArgs e)
    {
      //tblkMessage.Visibility = Visibility.Hidden;
    }

    //---------------------------------------------------------------------
    private void TbxFilterTrainNumber_TextChanged(object sender, EventArgs e)
    {
      _log.Debug("Train number filter text changed - updating train filter based on new text");
      //tblkMessage.Visibility = Visibility.Hidden;
      ZusiStart.Controls.SearchTextBox searchtextbox = sender as ZusiStart.Controls.SearchTextBox;

      string searchtext = searchtextbox.Text;
      _log.Debug("Train number filter text: " + searchtext);

      if (searchtext != DataManager.Instance.FilterPlatzhalterText && searchtext != "")
      {
        DataManager.Instance.FilterZugNummer = searchtext.Trim();
        if (GrpTrains != null)
          GrpTrains.BorderBrush = System.Windows.Media.Brushes.Red;
        DataManager_RefreshFilter(sender, e);
      }
      else
      {
        DataManager.Instance.FilterZugNummer = "";
        DataManager.Instance.FoundTimeTables.Clear();
        DataManager.Instance.FoundTimeTableIds = null;
        if (GrpTrains != null)
          GrpTrains.BorderBrush = System.Windows.Media.Brushes.White;
        DataManager_RefreshFilter(sender, e);
      }


    }
    //---------------------------------------------------------------------
    private void VersionPanel_MouseEnter(object sender, MouseEventArgs e)
    {
      _log.Debug("Mouse entered version panel - showing about dialog if main border is visible");
      if (MainBorderVisibility == Visibility.Visible)
      {
        AboutDlg dlg = new()
        {
          Owner = this
        };
        dlg.ShowDialog();
      }
    }

    #region prerequisites

    //---------------------------------------------------------------------
    private bool ResetData(bool deleteRecentTrains)
    {
      bool res = false;

      if (deleteRecentTrains)
      {
        try
        {
          OnTimeTablePage(this, null);
          DataManager.Instance.ClearRecentTrains();
          System.IO.File.Delete(RecentTrainsCollection.FileName);
        }
        //catch { } // 8.8.7-osm.229
        catch (Exception ex) // 8.8.7-osm.229
        { // 8.8.7-osm.229
          Meldung.Zeige(LocalizationManager.Translate("Die Lieblingszüge konnten nicht gelöscht werden."), ex); // 8.8.7-osm.229
        } // 8.8.7-osm.229
      }

      return res;
    }

    #endregion

    private void ToggleButton_Checked(object sender, RoutedEventArgs e)
    {

    }

    private void SelectedLaNumberChanged(object sender, SelectionChangedEventArgs e)
    {
      _log.Debug("Selected LA number changed - updating related views and data based on new selection");
      string lanr = e.ToString();
      if (sender is ListBox listBox)
      {

        string? selectedItem = listBox.SelectedItem as string;

        SetLaNummer(selectedItem);
      }
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
      _log.Debug("Window loaded - performing initial setup and loading of data");
      ZusiStart.Controls.SearchTextBox searchtextbox = sender as ZusiStart.Controls.SearchTextBox;
      searchtextbox.Text = DataManager.Instance.FilterPlatzhalterText;
      searchtextbox.Foreground = System.Windows.Media.Brushes.Gray;
    }

    private void TbxFilterSearchtxt_GotFocus(object sender, RoutedEventArgs e)
    {
      ZusiStart.Controls.SearchTextBox searchtextbox = sender as ZusiStart.Controls.SearchTextBox;
      if (searchtextbox.Text == DataManager.Instance.FilterPlatzhalterText)
      {
        searchtextbox.Text = "";
        searchtextbox.Foreground = System.Windows.Media.Brushes.Black;
      }
    }

    private void TbxFilterSearchtxt_LostFocus(object sender, RoutedEventArgs e)
    {
      ZusiStart.Controls.SearchTextBox searchtextbox = sender as ZusiStart.Controls.SearchTextBox;
      if (string.IsNullOrWhiteSpace(searchtextbox.Text))
      {
        searchtextbox.Text = DataManager.Instance.FilterPlatzhalterText;
        searchtextbox.Foreground = System.Windows.Media.Brushes.Gray;
      }
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string name) =>
      PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    public string getFilterSearchtext(ZusiStart.Controls.SearchTextBox searchtextbox)
    {
      if (searchtextbox.Text == DataManager.Instance.FilterPlatzhalterText)
      {
        return "";
      }
      return searchtextbox.Text;
    }

    private void GoBackButton_Click(object sender, RoutedEventArgs e)
    {

      _log.Debug("Go back button clicked - navigating back in web view history if possible");
      var Tab = DataManager.Instance.Tabs.FirstOrDefault(t => t.Title == DataManager.Instance.tab_title_Zusi_DB);
      if (Tab != null)
        if (Tab.WebViewInstance.CanGoBack)
        {
          Tab.WebViewInstance.GoBack();
        }
    }

    private void GoForwardButton_Click(object sender, RoutedEventArgs e)
    {
      _log.Debug("Go forward button clicked - navigating forward in web view history if possible");
      var Tab = DataManager.Instance.Tabs.FirstOrDefault(t => t.Title == DataManager.Instance.tab_title_Zusi_DB);
      if (Tab != null)
        if (Tab.WebViewInstance.CanGoForward)
        {
          Tab.WebViewInstance.GoForward();
        }
    }

  }
}