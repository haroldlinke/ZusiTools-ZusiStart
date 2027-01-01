// DataManager.cs - Version: 8.8.7-osm.246 (2027-01-01) - Abschnitt fahren: Buchfahrplan und EBuLa passen zum Abschnitt
// DataManager.cs - Version: 8.8.7-osm.245 (2027-01-01) - Abschnitt fahren: Der ausgewaehlte Zug kann auch frueher enden
// DataManager.cs - Version: 8.8.7-osm.244 (2027-01-01) - Option: bei Fahrt ab Signal auch die anderen Zuege kuerzen
// DataManager.cs - Version: 8.8.7-osm.243 (2027-01-01) - BuildTempTimeTable2, BuildTempTrain und CheckImportance2 auskommentiert
// DataManager.cs - Version: 8.8.7-osm.242 (2027-01-01) - BuildTempTimeTable waehlt Zuege und Module selbst aus, BuildTempTimeTable2 (ZusiCLIProject) wird nicht mehr aufgerufen
// DataManager.cs - Version: 8.8.7-osm.241 (2027-01-01) - BuildTempTimeTable schreibt die Zuege in den Fahrplan statt in einzelne Dateien
// DataManager.cs - Version: 8.8.7-osm.236 (2026-12-31) - Fahrt ab Signal: Zug vor der Fahrplan-Optimierung kuerzen
// DataManager.cs - Version: 8.8.7-osm.231 (2026-12-30) - Zusi-Datenbank verschluesselt laden (Fund 30)
// DataManager.cs - Version: 8.8.7-osm.229 (2026-12-30) - La-Nummer ist ein Text, kein Fahrplan (Fund 27)
// DataManager.cs - Version: 8.8.7-osm.223 (2026-12-29) - Bereits gespeicherten geaenderten Zug erneut speichern (Issue 84)
// DataManager.cs - Version: 8.8.7-osm.222 (2026-12-29) - Zuege mit gleicher Nummer unterscheiden, geaenderten Zug in jeder Ordnertiefe speichern und melden, nur Temp-Ordner leeren (Issues 83, 87, 88)
// DataManager.cs - Version: 8.8.7-osm.221 (2026-12-29) - Neu laden: Optionen und Layout bleiben, keine zwei Ladevorgaenge gleichzeitig, Zwischenspeicher der Zugsuche leeren; Optionen ohne Dialog speichern (Issues 80, 81)
// DataManager.cs - Version: 8.8.7-osm.217 (2026-12-29) - Ersatzloks und Ersatzzuege gehen beim Speichern nicht mehr verloren (Issue 74)
// DataManager.cs - Version: 8.8.7-osm.216 (2026-12-29) - Favoriten gehen nicht mehr verloren (Issue 73)
// DataManager.cs - Version: 8.8.7-osm.215 (2026-12-29) - Einstellungen, Layout und Farben sicher speichern, beschaedigte Dateien aus der Sicherung lesen (Issue 75)
// DataManager.cs - Version: 8.8.7-osm.194 (2026-12-23) - aktiven Reiter im Fenster "Information" im Layout speichern und wiederherstellen
// DataManager.cs - Version: 8.8.7-osm.192 (2026-12-23) - automatisch ausgeblendete Fenster beim Laden eines Layouts und mit "Alle Fenster oeffnen" wieder andocken
// DataManager.cs - Version: 8.8.7-osm.190 (2026-12-23) - letztes Layout in AvalonDockLayout.xml, AvalonDockLayout_A.xml wird nicht mehr veraendert; eigene Layouts ohne zusaetzliche Fenster laden
// DataManager.cs - Version: 8.8.7-osm.189 (2026-12-22) - Programmstart: im gespeicherten Fenster-Layout geschlossene Fenster bleiben geschlossen
// DataManager.cs - Version: 8.8.6-osm.168 (2026-12-18) - Compiler-Warnungen: unbenutzte Variablen/Felder, abgeschalteter Code
// DataManager.cs - Version: 8.8.6-osm.134 (2026-12-15) - nach der Zugfahrt die vorher aktiven Reiter wieder auswaehlen
// DataManager.cs - Version: 8.8.6-osm.132 (2026-12-15) - Reiter "Suchformular" nur beim Programmstart einhaengen (nicht mehr beim Infofenster-Layout der Zugfahrt); Standard-Layouts enthalten ihn jetzt
// DataManager.cs - Version: 8.8.6-osm.131 (2026-12-15) - nur noch ein Fenster-Layout: Speichern unter/Laden von, Verhalten bei Zugfahrt
// DataManager.cs - Version: 8.8.6-osm.130 (2026-12-13) - nach dem Start alle Fenster sichtbar, Reiter Fahrplangruppen und Information ausgewaehlt; Reiter "Suchformular" fehlt in den Layouts - wird neben "Fahrzeugsuche" eingehaengt
// DataManager.cs - Version: 8.8.6-osm.126 (2026-12-10) - Reiter "ZusiMeter" heisst jetzt "ZusiMeter Layout"
#define NO_CACHE
// DataManager.cs - Version: 8.8.6-osm.116 (2026-12-09) - AvalonDock 5: XmlLayoutSerializer aus AvalonDock.Serializer.Xml, nicht zuordenbare Fenster wie bisher ausblenden statt entfernen
// DataManager.cs - Version: 8.8.6-osm.111 (2026-12-08) - Gleisbelegung aus dem Routegraph: ohne ausgewaehlten Fahrplan den Routegraph-Fahrplan nehmen, sonst Hinweis statt Fehler
// DataManager.cs - Version: 8.8.6-osm.110 (2026-12-08) - Routegraph-Zustand liegt in Routegraph2Lib (RoutegraphDaten), hier nur weitergereicht
// DataManager.cs - Version: 8.8.6-osm.109 (2026-12-08) - ZusiKlassenLib 8.1.0 (NuGet) statt eigenem Ordner ZusiKlassenlib2
// DataManager.cs - Version: 8.8.6-osm.105 (2026-12-06) - Wechsel des Fenster-Layouts: ausgewaehlten Zug und aktive Reiter behalten
// DataManager.cs - Version: 8.8.6-osm.104 (2026-12-06) - Reiter "ZusiMeterApp" auch bei alten gespeicherten Layouts einhaengen
// DataManager.cs - Version: 8.8.6-osm.103 (2026-12-06) - Reiter "ZusiMeter": nach dem Laden eines Fenster-Layouts neben "Bildfahrplan" einhaengen, falls er fehlt
// DataManager.cs - Version: 8.8.6-osm.102 (2026-12-06) - Favoriten: getauschte Zuege nach Neustart wieder gefunden (Fahrplanname mit '_' statt ' ')
// DataManager.cs - Version: 8.8.5-osm.97 (2026-12-05) - Reiter "Favoriten": Titel nach dem Laden eines Fenster-Layouts setzen
// DataManager.cs - Version: 8.8.5-osm.96 (2026-12-05) - Absturz beim Loktausch: Ersatzloks im Hintergrund nur lesen, Objekte im UI-Thread anlegen
// DataManager.cs - Version: 8.8.4-osm.80 (2026-12-01) - Ereignis ZuegeGeladen (Ende von Phase 2, z.B. fuer das Vorladen des Routegraph)
// DataManager.cs - Version: 8.8.4-osm.75 (2026-11-30) - CurrentTrain: Betriebsstellen des Zuges fuer die rote Kennzeichnung im Routegraph uebertragen
// DataManager.cs - Version: 8.8.4-osm.45 (2026-11-27) - Zeitmessung beim Laden der Zuege (Lesen / Deko-Pruefung), Datei-Cache beim Neuladen leeren
// DataManager.cs - Version: 8.8.4-osm.43 (2026-11-27) - schnellerer Start: Zuege parallel laden ohne blockierende Fortschrittsanzeige, Fahrzeugdaten parallel, Ersatzloks im Hintergrund, weniger Log
// DataManager.cs - Version: 8.8.4-osm.38 (2026-11-26) - Suchformular: Ergebnisanzeige, Baureihenliste, KI fuellt nur das Formular aus, Protokoll im Hintergrund stumm
// DataManager.cs - Version: 8.8.4-osm.35 (2026-11-26) - KI-Suche prueft vorher Ollama und bietet die Installationsanleitung an
// DataManager.cs - Version: 8.8.4-osm.29 (2026-11-26) - Zugsuche nach Lok: Fortschritt und Meldungen in der Statuszeile, Zeitmessung Anzeige
// DataManager.cs - Version: 8.8.4-osm.28 (2026-11-26) - Zugsuche nach Lok im Hintergrund (vorher ~30 s UI-Blockade)
// DataManager.cs - Version: 8.8.4-osm.27 (2026-11-26) - Lokliste wartet auf das Laden der Fahrzeugdaten (vorher leere Liste)
// DataManager.cs - Version: 8.8.4-osm.26 (2026-11-26) - Lokliste: Fortschritt beim Laden der Bilder, Status bis zur Anzeige
// DataManager.cs - Version: 8.8.4-osm.25 (2026-11-25) - Kompilierfehler CS0104 (Task mehrdeutig) behoben
// DataManager.cs - Version: 8.8.4-osm.24 (2026-11-25) - Lokliste im Hintergrund erstellen (ErzeugeLoklisteAsync), Status-Anzeige
// DataManager.cs - Version: 8.8.4-osm.21 (2026-11-25) - Deko-Zuege (und damit reine Deko-Fahrplaene) standardmaessig aus, einmalige Migration
// DataManager.cs - Version: 8.8.4-osm.13 (2026-11-25) - ZeigeZuegeUeberBetriebsstelle() fuer das Kontextmenue im ZUSI-Routegraph

//using CefSharp.DevTools.Page;
//using ZusiCLIProject.FileLibrary.Zusi3;
//using AvalonDock.Layout.Serialization; // 8.8.6-osm.116
using AvalonDock.Serializer.Xml; // 8.8.6-osm.116
using CommunityToolkit.Mvvm.Input;
using GMap.NET.MapProviders;
using GMap.NET.WindowsPresentation;
using log4net;
using Makaretu.Dns;
using Microsoft.VisualBasic.Logging;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Newtonsoft.Json.Linq;
using Sovoma;
using Sovoma.WPF;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using System.Xml;
using System.Xml.Linq;
using Xceed.Wpf.Toolkit.Primitives;
using ZusiCLIProject.FileLibrary.Zusi3.ZusiFdl;
using ZusiCLIProject.Routegraph2;
using ZusiDisplayLib;

//using ZusiKlassenLib.TimeTable;
using ZusiKlassenLib; // 8.8.6-osm.109
using ZusiKlassenLib.Cab; // 8.8.6-osm.109
using ZusiKlassenLib.Common; // 8.8.6-osm.109
using ZusiKlassenLib.Fahrplan; // 8.8.6-osm.109
using ZusiKlassenLib.TimeTable; // 8.8.6-osm.109
using ZusiKlassenLib.Vehicle; // 8.8.6-osm.109
using ZusiMeterGaugesLib.Gauges;
using ZusiStart.Classes;
using ZusiStart.Dialogs;
using ZusiStart.Gleisbelegung;
using ZusiStart.KI;
using ZusiStart.KlLib2;
//using ZusiPicLib;
using ZusiStart.Miscellaneous;
using ZusiStart.ViewModels;
using static Microsoft.WindowsAPICodePack.Shell.PropertySystem.SystemProperties.System;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static ZusiStart.Data.DataManager;

namespace ZusiStart.Data
{
  //=========================================================================
  public enum LoaderType
  {
    LoadComplete,
    LoadFromCache,
    LoadVehicleGroups
  }

  //=========================================================================
  public class NotifyDataLoadStartedEventArgs : EventArgs
  {
    public LoaderType LoaderType { get; private set; }

    //---------------------------------------------------------------------
    public NotifyDataLoadStartedEventArgs(LoaderType loaderType)
    {
      LoaderType = loaderType;
    }
  }

  public delegate void NotifyDataLoadStartedEventHandler(object sender, NotifyDataLoadStartedEventArgs e);

#if false
    //=========================================================================
    public class ProgressChangedEventArgs
    {
        public double Step { get; private set; }

        //---------------------------------------------------------------------
        public ProgressChangedEventArgs(double step)
        {
            Step = step;
        }
    }

    public delegate void ProgressChangedEventHandler(object sender, ProgressChangedEventArgs e);
#endif

  //public record UtmBounds(double MinE, double MinN, double MaxE, double MaxN); // 8.8.6-osm.110: jetzt in Routegraph2Lib
  //public record CanvasBounds(double MinX, double MinY, double MaxX, double MaxY); // 8.8.6-osm.110: jetzt in Routegraph2Lib

  //=========================================================================
  public class TimeTableGroup
  {
    public string GroupID { get; set; }
    public List<TimeTable> Members { get; set; }
  }

  public class Options
  {
    public bool Show_ZSK { get; set; }
    public string ZSK_Url { get; set; }
    public bool Show_ZDB { get; set; }
    public string ZDB_Url { get; set; }
    public bool Show_Bfpl { get; set; }
    public string Bfpl_Exe { get; set; }
    public bool Zusi_Exe_indiv { get; set; }
    public string Zusi_Exe { get; set; }
    public bool Start_FIS { get; set; }
    public string ZusiDisplay_Exe { get; set; }
    public string ZusiDisplay_Param { get; set; }
    public bool Start_ZusiMeter { get; set; }
    public string ZusiMeter_Exe { get; set; }
    public string ZusiMeter_Param { get; set; }
    public bool New_RenderEngine { get; set; }
    public string Blickwinkel_value { get; set; }
    public bool RemoteZusi { get; set; }
    public string RemoteZusiIP { get; set; }
    public bool RemoteTrackingSupport { get; set; }
    public bool DecoTrain_Separate { get; set; }
    public bool DonotHideZusiStart { get; set; } // nur noch fuer die Migration nach ZugfahrtVerhalten // 8.8.6-osm.131
    // 8.8.6-osm.131: Verhalten bei Zugfahrt: 0 = verstecken, 1 = Zugauswahl (aktuelles Layout) zeigen, 2 = nur Infofenster, 3 = eigenes Layout
    public int ZugfahrtVerhalten { get; set; } = 0; // 8.8.6-osm.131
    public string ZugfahrtLayoutDatei { get; set; } = ""; // 8.8.6-osm.131
    public const int ZugfahrtVerstecken = 0; // 8.8.6-osm.131
    public const int ZugfahrtZugauswahl = 1; // 8.8.6-osm.131
    public const int ZugfahrtNurInfofenster = 2; // 8.8.6-osm.131
    public const int ZugfahrtEigenesLayout = 3; // 8.8.6-osm.131
    public bool StartOnlySelectedTrain { get; set; }
    public bool Show_ZusiMeter_Data { get; set; }
    public string ZusiMeter_Standard_Layoutfile { get; set; }
    public string CurrentTrainCat { get; set; }
    public bool IsDecoTrainsAllowed { get; set; }
    public bool IsPersonTrainsAllowed { get; set; }
    public bool IsFreightTrainsAllowed { get; set; }
    public bool RO_starttime_no_decotrains { get; set; }
    public bool RO_trainselectioncriteria_Stations { get; set; }
    public bool RO_trainselection_Streckenmodule { get; set; }
    //public bool RO_andere_zuege_kuerzen { get; set; } // nur bei Fahrt ab Signal // 8.8.7-osm.244 // 8.8.7-osm.245
    public bool RO_andere_zuege_kuerzen { get; set; } // nur bei "Abschnitt fahren" // 8.8.7-osm.245
    //public bool RO_use_vorlaufzeit { get; set; } // 8.8.7-osm.229
    public bool RO_use_vorlaufzeit { get; set; } // ohne Wirkung, nur noch wegen alter config.json; 0 Minuten = kein Vorlauf // 8.8.7-osm.229
    public int RO_vorlaufzeit { get; set; } = 0;
    //public bool RO_use_nachlaufzeit { get; set; } // 8.8.7-osm.229
    public bool RO_use_nachlaufzeit { get; set; } // ohne Wirkung, nur noch wegen alter config.json; 0 Minuten = kein Nachlauf // 8.8.7-osm.229
    public int RO_nachlaufzeit { get; set; } = 0;
    public string Buchfahrplanlayout { get; set; }
    // 8.8.4-osm.21: Stand der einmaligen Umstellungen der gespeicherten Optionen (fehlt in alten config.json -> 0)
    public int OptionenMigration { get; set; } = 0;

    public Options()
    {
      Show_ZSK = true;
      ZSK_Url = MainWindow._url_zusi_strecken_karte;
      Show_ZDB = true;
      ZDB_Url = MainWindow._url_zusi_datenbank;
      Show_Bfpl = false;
      Bfpl_Exe = "";
      Zusi_Exe_indiv = false;
      Zusi_Exe = "";
      Start_FIS = false;
      ZusiDisplay_Exe = "";
      ZusiDisplay_Param = "-fis_neu";
      Start_ZusiMeter = false;
      ZusiMeter_Exe = "";
      ZusiMeter_Param = "";
      New_RenderEngine = false;
      Blickwinkel_value = "45";
      RemoteZusi = false;
      RemoteZusiIP = "";
      DecoTrain_Separate = false;
      DonotHideZusiStart = false;
      StartOnlySelectedTrain = false;
      Show_ZusiMeter_Data = false;
      ZusiMeter_Standard_Layoutfile = "";
      CurrentTrainCat = "all";
      //IsDecoTrainsAllowed = true; // 8.8.4-osm.21
      IsDecoTrainsAllowed = false;   // 8.8.4-osm.21: Deko-Zuege standardmaessig ausblenden
      IsFreightTrainsAllowed = true;
      IsPersonTrainsAllowed = true;
      RO_starttime_no_decotrains = false;
      RO_trainselectioncriteria_Stations = false;
      RO_trainselection_Streckenmodule = false;
      RO_andere_zuege_kuerzen = false; // 8.8.7-osm.244
      Buchfahrplanlayout = "Automatisch aus TRN-Datei";
    }
  }

  //=========================================================================
  public class DataManager : DependencyObject, IDisposable, INotifyPropertyChanged
  {
#if false
        //---------------------------------------------------------------------
        private class TrainGroupConverter : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                return ((string)value).Substring(0, 1);
            }

            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            {
                throw new NotImplementedException();
            }
        }
#endif

    //---------------------------------------------------------------------
    private class DataLoaderResult
    {
      public List<TimeTableGroup> TimeTableGroups { get; set; }
      public int CountFreightTrains { get; set; }
      public int CountWindowTrains { get; set; }
      public IEnumerable<VehicleContainer> FilteredVehicles { get; set; }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));


    private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    private static DataManager? __instance = null;
    //private static readonly TrainGroupConverter _trainGroupConverter = new TrainGroupConverter();
    public DataLoaderWindow dataLoaderWindow { get; set; }
    public ZusiMeter.ZusiMeterControl zusiMeterControl;
    private ZusiLocalKiEngine _ki = null;

    //public WebView_Window webViewWindow_ZDB { get; set; }
    //public WebView_Window webViewWindow_ZSK { get; set; }
    //public Microsoft.Web.WebView2.Wpf.WebView2 webview { get; set; }
    //public Microsoft.Web.WebView2.Wpf.WebView2 webview_ZDB { get; set; }
    //public Microsoft.Web.WebView2.Wpf.WebView2 webview_ZSK { get; set; }
    //public Microsoft.Web.WebView2.Wpf.WebView2 webview_Win { get; set; }
    string last_tt_name_processed = "";
    int processed_tt_no = 0;
    int total_tt_no = 0;
    //public CoreWebView2Environment webview_environment
    //{
    //  get;
    //  set;
    //}
    //public CoreWebView2Environment webview_environment_ZSK
    //{
    //  get;
    //  set;
    //}
    //public CoreWebView2Environment webview_environment_ZDB
    //{
    //  get;
    //  set;
    //}

    public Dictionary<string, string> ZSK_locationGroupId_dict = new Dictionary<string, string>();

    private static readonly string[] __foldersToExclude = new string[]
    {
            @"ZusiStart"
    };

    public double ScreenScaleFactor = 1.0;

    public static readonly string localfoldername = "zusistart";
    private static readonly string _locosPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData).EnsureTrailingBackslash() + @"ZusiStart\ReplacementLoco.xml";
    private static readonly string _trainsPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData).EnsureTrailingBackslash() + @"ZusiStart\ReplacementTrain.xml";
    public static string Filter_ZugNr = "";
    private readonly ObservableCollection<ReplacementTrain> _replacementTrains = new();
    private readonly ObservableCollection<ReplacementLoco> _replacementLocos = new();
    private readonly ObservableCollection<string> _replacementVehicles = new();
    private readonly ObservableCollection<object> _replacementTrainMenus = new();
    public static readonly DependencyProperty SelectedTrainRProperty = DependencyProperty.Register(
        "SelectedTrainR",
        typeof(ReplacementTrain),
        typeof(DataManager),
        new PropertyMetadata(null));
    public ReplacementTrain? SelectedTrainR
    {
      get => (ReplacementTrain)GetValue(SelectedTrainRProperty);
      set => SetValue(SelectedTrainRProperty, value);
    }
    public static readonly DependencyProperty SelectedReplacementTrainProperty = DependencyProperty.Register(
        "SelectedReplacementTrain",
        typeof(ReplacementTrain),
        typeof(DataManager),
        new PropertyMetadata(null, OnSelectedReplacementTrainChanged));
    public ReplacementTrain? SelectedReplacementTrain
    {
      get => (ReplacementTrain)GetValue(SelectedReplacementTrainProperty);
      set => SetValue(SelectedReplacementTrainProperty, value);
    }
    //public static readonly DependencyProperty SelectedTrain2ReplaceProperty = DependencyProperty.Register(
    //   "SelectedTrain2Replace",
    //   typeof(TrainItem),
    //   typeof(DataManager),
    //   new PropertyMetadata(null, OnSelectedTrain2ReplaceChanged));
    //public TrainItem SelectedTrain2Replace
    //{
    //  get => (TrainItem)GetValue(SelectedTrain2ReplaceProperty);
    //  set => SetValue(SelectedTrain2ReplaceProperty, value);
    //}
    public ObservableCollection<ReplacementTrain> ReplacementTrains => _replacementTrains;
    public ObservableCollection<ReplacementLoco> ReplacementLocos => _replacementLocos;
    public ObservableCollection<string> ReplacementVehicles => _replacementVehicles;
    public ObservableCollection<object> ReplacementTrainMenus => _replacementTrainMenus;

    public string tmpTimeTableFileName = "";
    public string cachepath = "";
    public string webview_ZDB_source = "";
    public string webview_ZSK_source = "";
    public string BildfahrplanExePath = "";
    public string ZusiDisplayStartCmd = "";
    public string ZusiDisplayStartParam = "";
    public string ZusiMeterStartCmd = "";
    public string ZusiMeterStartParam = "";
    //public bool RO_show_optimised_Streckenmodule = false; // 8.8.6-osm.110
    public bool RO_show_optimised_Streckenmodule { get => RoutegraphDaten.Instance.RO_show_optimised_Streckenmodule; set => RoutegraphDaten.Instance.RO_show_optimised_Streckenmodule = value; } // 8.8.6-osm.110

    // routegraph related
    //public int utm_dx = 0; // 8.8.6-osm.110
    //public int utm_dy = 0; // 8.8.6-osm.110
    //public UtmBounds utmBounds = new UtmBounds(0, 0, 0, 0); // 8.8.6-osm.110
    //public CanvasBounds canvasBounds = new CanvasBounds(0, 0, 0, 0); // 8.8.6-osm.110
    //public string routeGraphOpenFile = ""; // 8.8.6-osm.110
    // 8.8.6-osm.110: Zustand des Routegraphen liegt in Routegraph2Lib (RoutegraphDaten)
    public int utm_dx { get => RoutegraphDaten.Instance.utm_dx; set => RoutegraphDaten.Instance.utm_dx = value; } // 8.8.6-osm.110
    public int utm_dy { get => RoutegraphDaten.Instance.utm_dy; set => RoutegraphDaten.Instance.utm_dy = value; } // 8.8.6-osm.110
    public UtmBounds utmBounds { get => RoutegraphDaten.Instance.utmBounds; set => RoutegraphDaten.Instance.utmBounds = value; } // 8.8.6-osm.110
    public CanvasBounds canvasBounds { get => RoutegraphDaten.Instance.canvasBounds; set => RoutegraphDaten.Instance.canvasBounds = value; } // 8.8.6-osm.110
    public string routeGraphOpenFile { get => RoutegraphDaten.Instance.routeGraphOpenFile; set => RoutegraphDaten.Instance.routeGraphOpenFile = value; } // 8.8.6-osm.110


    public int SkipTimeTableSelectionUpdate = 0;
    public bool ZSK_Fadenkreuz_active = false;
    //public List<string> LaNumberList = new List<string>();
    public double spMax = 0;
    public string FilterZugNummer = "";
    public static string CurrentLanguage { get; set; } = "de";
    public static bool CheckLanguage = false;

    public static VehicleGroup? SearchVehicleGroupValue = null;
    public static string? SearchTrainValue = null;
    public HashSet<ulong> FoundTimeTableIds { get; set; } = null;

    public MainWindow main_window;
    public OptionsDlg optionsDlg_window;

    public RouteGraph2Control routeGraph2Control;
    //public GMapControl gmap { get; set; }
    public Controls.OSMGmapControl osmGmapControl;

    private string[] _foldersToExclude = Array.Empty<string>();

    /// <summary>
    /// Vom Anwender frei konfigurierbare, von der Suche auszuschließende Ordner.
    /// Wird dauerhaft in <see cref="ExcludedFoldersFilePath"/> als JSON gespeichert.
    /// </summary>
    public ObservableCollection<string> ExcludedFolders { get; } = new ObservableCollection<string>();
    public string ExcludedFoldersFilePath = "";

    private string[] _blackListedClasses = Array.Empty<string>();
    public readonly ObservableCollection<TimeTable> _allTimeTables = new();

    public List<string> usedStreckenElemente = new List<string>();
    private readonly ObservableCollection<TimeTableGroup> _groupedTimeTables = new();


#if SEQ
        private readonly ObservableCollection<Zug> _allTrains = new();
#else
    public readonly ConcurrentBag<Zug> _allTrains = new();
#endif
    private readonly ConcurrentBag<Zug> _allTimeTableTrains = new();

    private readonly ObservableCollection<TimeTableRelation> _relations = new();
    private readonly ObservableCollection<string> _laNumberList = new();
    private readonly ObservableCollection<TrainsViewModel> _timeTableTrains = new();
    private readonly ObservableCollection<Notch> _trainKindNotches = new()
        {
            new Notch() { Label = "beliebig" },
            new Notch() { Label = "Lok" },
            new Notch() { Label = "Triebwagen" }
        };
    public readonly ObservableCollection<FoundTimeTableViewModel> _foundTimeTables = new();
    private readonly ObservableCollection<TrainsViewModel> _foundTrains = new();
    private List<VehicleGroup> _allVehicles = new();
    private readonly List<FahrzeugVariante> _allVariants = new();
    private readonly RecentTrainsCollection _recentTrains = new();
    private readonly RecentTrainsCollection _recentTrainsTimeTables = new();
    private AutoResetEvent _queueFinished = new(false);
    private AutoResetEvent _waitTimeTables = new(false);
    private AutoResetEvent _waitVehicleData = new(false);
    private AutoResetEvent _waitVehicleFilter = new(false);

    private int _nQueuedItems;

    public int original_traincount = 0;
    public int optimised_traincount = 0;
    public DateTime? original_starttime = DateTime.MinValue;
    public DateTime? optimized_starttime = DateTime.MinValue;
    public int original_modulecount = 0;
    public int optimized_modulecount = 0;

    //---------------------------------------------------------------------
    public static readonly DependencyProperty FrictionPresetProperty = DependencyProperty.Register(
        "FrictionPreset",
        typeof(FrictionPreset),
        typeof(DataManager),
        new PropertyMetadata(FrictionPreset.Dry, OnFrictionPresetChanged));
    public FrictionPreset FrictionPreset
    {
      get => (FrictionPreset)GetValue(FrictionPresetProperty);
      set => SetValue(FrictionPresetProperty, value);
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty IsDecoTrainsAllowedProperty = DependencyProperty.Register(
        "IsDecoTrainsAllowed", // 8.8.4-osm.21: Standardwert auf false
        typeof(bool),
        typeof(DataManager),
        new PropertyMetadata(false, OnIsDecoTrainsAllowedChanged)); // 8.8.4-osm.21: war true
    public bool IsDecoTrainsAllowed
    {
      get => (bool)GetValue(IsDecoTrainsAllowedProperty);
      set => SetValue(IsDecoTrainsAllowedProperty, value);
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty IsPersonTrainsAllowedProperty = DependencyProperty.Register(
        "IsPersonTrainsAllowed",
        typeof(bool),
        typeof(DataManager),
        new PropertyMetadata(true, OnIsDecoTrainsAllowedChanged));
    public bool IsPersonTrainsAllowed
    {
      get => (bool)GetValue(IsPersonTrainsAllowedProperty);
      set => SetValue(IsPersonTrainsAllowedProperty, value);
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty IsTrainListExpandedProperty = DependencyProperty.Register(
        "IsTrainListExpanded",
        typeof(bool),
        typeof(DataManager),
        new PropertyMetadata(true, OnIsTrainListExpandedChanged));
    public bool IsTrainListExpanded
    {
      get => (bool)GetValue(IsTrainListExpandedProperty);
      set => SetValue(IsTrainListExpandedProperty, value);
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty IsFreightTrainsAllowedProperty = DependencyProperty.Register(
        "IsFreightTrainsAllowed",
        typeof(bool),
        typeof(DataManager),
        new PropertyMetadata(true, OnIsDecoTrainsAllowedChanged));
    public bool IsFreightTrainsAllowed
    {
      get => (bool)GetValue(IsFreightTrainsAllowedProperty);
      set => SetValue(IsFreightTrainsAllowedProperty, value);
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty AllVehicles_loadedProperty = DependencyProperty.Register(
        "AllVehicles_loaded",
        typeof(bool),
        typeof(DataManager),
        new PropertyMetadata(false, OnAllVehicles_loadedChanged));
    public bool AllVehicles_loaded
    {
      get => (bool)GetValue(AllVehicles_loadedProperty);
      set => SetValue(AllVehicles_loadedProperty, value);
    }

    //---------------------------------------------------------------------
    private static readonly DependencyPropertyKey _countTimeTablesKey = DependencyProperty.RegisterReadOnly(
        "CountTimeTables",
        typeof(int),
        typeof(DataManager),
        new PropertyMetadata(0));
    public static readonly DependencyProperty CountTimeTablesProperty = _countTimeTablesKey.DependencyProperty;
    public int CountTimeTables
    {
      get { return (int)GetValue(CountTimeTablesProperty); }
      private set { SetValue(_countTimeTablesKey, value); }
    }

    //---------------------------------------------------------------------
    private static readonly DependencyPropertyKey _countFilteredTrainsKey = DependencyProperty.RegisterReadOnly(
        "CountFilteredTrains",
        typeof(int),
        typeof(DataManager),
        new PropertyMetadata(0));
    public static readonly DependencyProperty CountFilteredTrainsProperty = _countFilteredTrainsKey.DependencyProperty;
    public int CountFilteredTrains
    {
      get { return (int)GetValue(CountFilteredTrainsProperty); }
      private set { SetValue(_countFilteredTrainsKey, value); }
    }

    //---------------------------------------------------------------------
    private static readonly DependencyPropertyKey _countFreightTrainsKey = DependencyProperty.RegisterReadOnly(
        "CountFreightTrains",
        typeof(int),
        typeof(DataManager),
        new PropertyMetadata(0));
    public static readonly DependencyProperty CountFreightTrainsProperty = _countFreightTrainsKey.DependencyProperty;
    public int CountFreightTrains
    {
      get { return (int)GetValue(CountFreightTrainsProperty); }
      private set { SetValue(_countFreightTrainsKey, value); }
    }

    //---------------------------------------------------------------------
    private static readonly DependencyPropertyKey _countFilteredVehiclesKey = DependencyProperty.RegisterReadOnly(
        "CountFilteredVehicles",
        typeof(int),
        typeof(DataManager),
        new PropertyMetadata(0));
    public static readonly DependencyProperty CountFilteredVehiclesProperty = _countFilteredVehiclesKey.DependencyProperty;
    public int CountFilteredVehicles
    {
      get { return (int)GetValue(CountFilteredVehiclesProperty); }
      set { SetValue(_countFilteredVehiclesKey, value); }
    }

    //---------------------------------------------------------------------
    private static readonly DependencyPropertyKey _countWindowTrainsKey = DependencyProperty.RegisterReadOnly(
        "CountWindowTrains",
        typeof(int),
        typeof(DataManager),
        new PropertyMetadata(0));
    public static readonly DependencyProperty CountWindowTrainsProperty = _countWindowTrainsKey.DependencyProperty;
    public int CountWindowTrains
    {
      get { return (int)GetValue(CountWindowTrainsProperty); }
      private set { SetValue(_countWindowTrainsKey, value); }
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty CurrentTrainProperty = DependencyProperty.Register(
        "CurrentTrain",
        typeof(Zug),
        typeof(DataManager),
        //new PropertyMetadata(null)); // 8.8.4-osm.75
        new PropertyMetadata(null, (d, e) => ZusiStart.Controls.BeadsControl.UebertrageBetriebsstellen(e.NewValue as Zug))); // 8.8.4-osm.75: Betriebsstellen fuer den Routegraph
    public Zug? CurrentTrain
    {
      get { return (Zug)GetValue(CurrentTrainProperty); }
      set { SetValue(CurrentTrainProperty, value); }
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty SelectedZugProperty = DependencyProperty.Register(
        "SelectedZug",
        typeof(Zug),
        typeof(DataManager),
        new PropertyMetadata(null));
    public Zug? SelectedZug
    {
      get { return (Zug)GetValue(SelectedZugProperty); }
      set { SetValue(SelectedZugProperty, value); }
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty CurrentTrainItemProperty = DependencyProperty.Register(
        "CurrentTrainItem",
        typeof(TrainItem),
        typeof(DataManager),
        new PropertyMetadata(null, OnCurrentTrainItemChanged));
    public TrainItem? CurrentTrainItem
    {
      get { return (TrainItem)GetValue(CurrentTrainItemProperty); }
      set { SetValue(CurrentTrainItemProperty, value); }
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty CurrentVehicleContainerProperty = DependencyProperty.Register(
        "CurrentVehicleContainer",
        typeof(VehicleContainer),
        typeof(DataManager),
        new PropertyMetadata(null, OnCurrentVehicleContainerChanged));
    public VehicleContainer CurrentVehicleContainer
    {
      get { return (VehicleContainer)GetValue(CurrentVehicleContainerProperty); }
      set { SetValue(CurrentVehicleContainerProperty, value); }
    }

    //---------------------------------------------------------------------
    private static readonly DependencyPropertyKey _filteredVehiclesKey = DependencyProperty.RegisterReadOnly(
        "FilteredVehicles",
        typeof(IEnumerable<VehicleContainer>),
        typeof(DataManager),
        new PropertyMetadata(null));
    public static readonly DependencyProperty FilteredVehiclesProperty = _filteredVehiclesKey.DependencyProperty;
    public IEnumerable<VehicleContainer> FilteredVehicles
    {
      get { return (IEnumerable<VehicleContainer>)GetValue(FilteredVehiclesProperty); }
      set { SetValue(_filteredVehiclesKey, value); }
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty FoundTrainProperty = DependencyProperty.Register(
        "FoundTrain",
        typeof(Zug),
        typeof(DataManager),
        new PropertyMetadata(null));
    public Zug FoundTrain
    {
      get { return (Zug)GetValue(FoundTrainProperty); }
      set { SetValue(FoundTrainProperty, value); }
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty SelectedRecentTrainProperty = DependencyProperty.Register(
        "SelectedRecentTrain",
        typeof(RecentTrain),
        typeof(DataManager),
        new PropertyMetadata(null, OnSelectedRecentTrainChanged));
    public RecentTrain SelectedRecentTrain
    {
      get { return (RecentTrain)GetValue(SelectedRecentTrainProperty); }
      set { SetValue(SelectedRecentTrainProperty, value); }
    }

    //---------------------------------------------------------------------
    public static DependencyProperty SelectedTimeTableRelationProperty = DependencyProperty.Register(
        "SelectedTimeTableRelation",
        typeof(TimeTableRelation),
        typeof(DataManager),
        new PropertyMetadata(TimeTableRelation.DummyRelation, OnSelectedTimeTableChanged));
    public TimeTableRelation? SelectedTimeTableRelation
    {
      get { return (TimeTableRelation)GetValue(SelectedTimeTableRelationProperty); }
      set
      {
        SetValue(SelectedTimeTableRelationProperty, value);
      }
    }

    //---------------------------------------------------------------------
    public static DependencyProperty SelectedLaNumberProperty = DependencyProperty.Register(
        "SelectedLaNumber",
        typeof(string),
        typeof(DataManager),
        new PropertyMetadata("", OnSelectedLaNumberChanged));
    public string? SelectedLaNumber
    {
      get { return (string)GetValue(SelectedLaNumberProperty); }
      set
      {
        SetValue(SelectedLaNumberProperty, value);
      }
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty TractionKindProperty = DependencyProperty.Register(
        "TractionKind",
        typeof(uint),
        typeof(DataManager),
        new PropertyMetadata(0u, OnTractionKindChanged));
    public uint TractionKind
    {
      get { return (uint)GetValue(TractionKindProperty); }
      set { SetValue(TractionKindProperty, value); }
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty TrainKindProperty = DependencyProperty.Register(
        "TrainKind",
        typeof(uint),
        typeof(DataManager),
        new PropertyMetadata(0u, OnFilterChanged));
    public uint TrainKind
    {
      get { return (uint)GetValue(TrainKindProperty); }
      set { SetValue(TrainKindProperty, value); }
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty EpocheProperty = DependencyProperty.Register(
        "Epoche",
        typeof(uint),
        typeof(DataManager),
        new PropertyMetadata(0u, OnFilterChanged));
    public uint Epoche
    {
      get { return (uint)GetValue(EpocheProperty); }
      set { SetValue(EpocheProperty, value); }
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty TrainkindDecoProperty = DependencyProperty.Register(
        "TrainkindDeco",
        typeof(uint),
        typeof(DataManager),
        new PropertyMetadata(0u, OnFilterChanged));
    public uint TrainkindDeco
    {
      get { return (uint)GetValue(TrainkindDecoProperty); }
      set { SetValue(TrainkindDecoProperty, value); }
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty SearchResultTitleProperty = DependencyProperty.Register(
        "SearchResultTitle",
        typeof(string),
        typeof(DataManager),
        new PropertyMetadata(null));
    public string SearchResultTitle
    {
      get { return (string)GetValue(SearchResultTitleProperty); }
      set { SetValue(SearchResultTitleProperty, value); }
    }

    ////---------------------------------------------------------------------
    //public static readonly DependencyProperty LoadingStatusProperty = DependencyProperty.Register(
    //    "LoadingStatus",
    //    typeof(string),
    //    typeof(DataManager),
    //    new PropertyMetadata(null));
    //public string LoadingStatus
    //{
    //  get { return (string)GetValue(LoadingStatusProperty); }
    //  set { SetValue(LoadingStatusProperty, value); }
    //}
    private string _loadingStatus;

    public string LoadingStatus
    {
      get => _loadingStatus;
      set
      {
        if (_loadingStatus != value)
        {
          _loadingStatus = value;
          OnPropertyChanged(nameof(LoadingStatus));
        }
      }
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty FoundTimeTableTitleProperty = DependencyProperty.Register(
        "FoundTimeTableTitle",
        typeof(string),
        typeof(DataManager),
        new PropertyMetadata(null));
    public string FoundTimeTableTitle
    {
      get { return (string)GetValue(FoundTimeTableTitleProperty); }
      set { SetValue(FoundTimeTableTitleProperty, value); }
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty FoundStationTitleProperty = DependencyProperty.Register(
        "FoundStationTitle",
        typeof(string),
        typeof(DataManager),
        new PropertyMetadata(null));
    public string FoundStationTitle
    {
      get { return (string)GetValue(FoundStationTitleProperty); }
      set { SetValue(FoundStationTitleProperty, value); }
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty FoundTimeTableGroupTitleProperty = DependencyProperty.Register(
        "FoundTimeTableGroupTitle",
        typeof(string),
        typeof(DataManager),
        new PropertyMetadata(null));
    public string FoundTimeTableGroupTitle
    {
      get { return (string)GetValue(FoundTimeTableGroupTitleProperty); }
      set { SetValue(FoundTimeTableGroupTitleProperty, value); }
    }

    //---------------------------------------------------------------------
    public static readonly DependencyProperty ZSK_Fadenkreuz_ButtonTitleProperty = DependencyProperty.Register(
        "ZSK_Fadenkreuz_ButtonTitle",
        typeof(string),
        typeof(DataManager),
        new PropertyMetadata(null));
    public string ZSK_Fadenkreuz_ButtonTitle
    {
      get { return (string)GetValue(ZSK_Fadenkreuz_ButtonTitleProperty); }
      set { SetValue(ZSK_Fadenkreuz_ButtonTitleProperty, value); }
    }


    public static readonly DependencyProperty SelectedLocoProperty = DependencyProperty.Register(
            "SelectedLoco",
            typeof(ReplacementLoco),
            typeof(DataManager),
            new PropertyMetadata(null));
    public ReplacementLoco? SelectedLoco
    {
      get => (ReplacementLoco)GetValue(SelectedLocoProperty);
      set => SetValue(SelectedLocoProperty, value);
    }

    public static readonly DependencyProperty SelectedReplacementLocoProperty = DependencyProperty.Register(
        "SelectedReplacementLoco",
        typeof(ReplacementLoco),
        typeof(DataManager),
        new PropertyMetadata(null, OnSelectedReplacementLocoChanged));
    public ReplacementLoco? SelectedReplacementLoco
    {
      get => (ReplacementLoco)GetValue(SelectedReplacementLocoProperty);
      set => SetValue(SelectedReplacementLocoProperty, value);
    }


    //---------------------------------------------------------------------
    public static DataManager Instance
    {
      get
      {
        if (__instance == null)
        {
          __instance = new DataManager();
        }
        return __instance;
      }
    }

    public List<FahrzeugVariante> AllVariants { get => AllVariants1; }
#if SEQ
        public ObservableCollection<Zug> AllTrains { get { return _allTrains; } }
#else
    public ConcurrentBag<Zug> AllTrains { get { return _allTrains; } }
#endif
    public ConcurrentBag<Zug> AllTimeTableTrains { get { return _allTimeTableTrains; } }
    public ObservableCollection<TimeTableGroup> GroupedTimeTables { get { return _groupedTimeTables; } }
    public ObservableCollection<TimeTableRelation> Relations { get { return _relations; } }
    public ObservableCollection<TrainsViewModel> FoundTrains { get { return _foundTrains; } }
    public ObservableCollection<Notch> TrainKindNotches => _trainKindNotches;
    public ObservableCollection<FoundTimeTableViewModel> FoundTimeTables { get => _foundTimeTables; }
    public ObservableCollection<TrainsViewModel> TimeTableTrains { get => _timeTableTrains; }
    public RecentTrainsCollection RecentTrains { get => _recentTrains; }

    public ObservableCollection<string> LaNumberList { get { return _laNumberList; } }
    public bool WindowIsHidden = false;
    public Options options { get; set; }
    // Publicly accessible dictionary
    public Dictionary<string, string> Fpn2zsklinkDictionary { get; private set; }
    public bool FIS_available { get; set; }
    public string OptionsFilePath = "";
    public string AvalonDockLayoutFilePath = "";
    public string AvalonDockLayoutStandardFilePath = "";

    public string VehiclesFilePath = "";
    public string Fpn2zsklinkFilePath = "";

    public List<FahrzeugVariante> AllVariants1 => _allVariants;

    public event EventHandler DecoTrainsAllowed;
    public event EventHandler TrainListExpanded;
    public event EventHandler AllVehicles_loaded_eh;
    public event EventHandler SelectedTimeTableChanged;
    public event NotifyDataLoadStartedEventHandler NotifyDataLoadStarted;
    public event EventHandler NotifyDataLoadCompleted;
    /// <summary>8.8.4-osm.80: alle Zuege sind geladen (Ende von Phase 2; im UI-Thread).</summary>
    public event EventHandler? ZuegeGeladen;
    private List<string> favorite_timetables;
    //public event ProgressChangedEventHandler ProgressChanged;

    public string tab_title_tracking = LocalizationManager.Translate("Tracking-OSM");
    public string tab_title_routegraph = LocalizationManager.Translate("Streckenplan");
    public string tab_title_bildfahrplan = LocalizationManager.Translate("Bildfahrplan");
    public string tab_title_docu = LocalizationManager.Translate("FPL-Docu");
    public string tab_title_Streckenkarte = LocalizationManager.Translate("Streckenkarte");
    public string tab_title_Zusi_DB = LocalizationManager.Translate("Zusi-DB");
    public string tab_title_La_Hdb = LocalizationManager.Translate("LA Handbuch");
    public string tab_title_Ersatzfahrplan = LocalizationManager.Translate("Ersatzfahrplan");
    public string tab_title_StreBu = LocalizationManager.Translate("Streckenbuch");
    public string tab_title_buchfahrplan = LocalizationManager.Translate("Buchfahrplan");
    public string tab_title_OeRilSK = LocalizationManager.Translate("ÖRil-SK");
    public string tab_title_favorites = LocalizationManager.Translate("Favoriten");
    public string tab_title_ZusiStartHdb = LocalizationManager.Translate("ZusiStart-Handbuch");
    public string FilterPlatzhalterText = LocalizationManager.Translate("Zugnummer oder Stationsname");
    //public string [] LODZugList = ["0","1","2","3"];
    public string LODZugList = "0123";

    //public TrackingItem rg_trackingItem = null; // 8.8.6-osm.110
    public TrackingItem rg_trackingItem { get => RoutegraphDaten.Instance.rg_trackingItem; set => RoutegraphDaten.Instance.rg_trackingItem = value; } // 8.8.6-osm.110
    public ICommand TTcopyPathCommand { get; }


    //---------------------------------------------------------------------
    public static void UpdateTimeTableRelations(List<TimeTable> timeTables, int preferredSelection)
    {
      _log.Debug("UpdateTimeTableRelations called with " + timeTables.Count + " timeTables and preferredSelection=" + preferredSelection);
      Instance?.UpdateTimeTableRelations_impl(timeTables, preferredSelection);
    }

    public class BetriebsstellenManager
    {
      public static BetriebsstellenManager Instance { get; } = new();

      //public ObservableCollection<string> Betriebsstellen { get; set; } = new(); // 8.8.6-osm.110
      public ObservableCollection<string> Betriebsstellen => RoutegraphDaten.Instance.Betriebsstellen; // 8.8.6-osm.110: gemeinsam mit Routegraph2Lib

      //public static bool betriebstelle_in_rot = false; // 8.8.6-osm.110
      public static bool betriebstelle_in_rot { get => RoutegraphDaten.betriebstelle_in_rot; set => RoutegraphDaten.betriebstelle_in_rot = value; } // 8.8.6-osm.110
    }

    //-----------------------------------------------------------
    // Tabs List
    public ObservableCollection<TabViewModel> Tabs { get; set; }
    public List<string> used_streckenmodule { get; set; }

    //---------------------------------------------------------------------
    private DataManager()
    {
      _log.Debug("DataManager constructor called");
      double friction = ZusiSettings.Friction;
      if (friction >= 0.4)
      {
        FrictionPreset = FrictionPreset.Dry;
      }
      else if (friction >= 0.2)
      {
        FrictionPreset = FrictionPreset.Wet;
      }
      else if (friction >= 0.1)
      {
        FrictionPreset = FrictionPreset.Misty;
      }
      else
      {
        FrictionPreset = FrictionPreset.Icy;
      }

      LoadExcludedFolders();
      ReadReplacementTrains();
      //ReadReplacementLocos(); // 8.8.4-osm.43: dauerte ~2 s im UI-Thread vor dem Anzeigen des Hauptfensters
      LiesErsatzloksImHintergrund(); // 8.8.4-osm.43

      string zusistartdocu_relativePath = "help/" + LocalizationManager.Translate("ZusiStart_Docu_Deutsch.pdf");
      string zusistartdoc_absolutePath = Path.GetFullPath(zusistartdocu_relativePath);

      string zusistartquickdocu_relativePath = "Assets/" + LocalizationManager.Translate("ZusiStart_QuickDocu_de.html");
      string zusistartquickdoc_absolutePath = Path.GetFullPath(zusistartquickdocu_relativePath);

      //BetriebsstellenManager.Instance.Betriebsstellen.Add("Hagen Hbf");

      Tabs = new ObservableCollection<TabViewModel>
      {
          new TabViewModel(tab_title_docu, zusistartquickdoc_absolutePath,tooltip:LocalizationManager.Translate("Fahrplan Dokumentation")) { Id = "FplDocu" }, // 8.8.7-osm.194
          new TabViewModel(tab_title_Streckenkarte, "https://www.zusi-sk.eu/#10.5/50.96983/6/",tooltip:LocalizationManager.Translate("Die Zusi Streckenkarte - Streckenauswahl durch <Stern>")) { Id = "Streckenkarte" }, // 8.8.7-osm.194
          //new TabViewModel(tab_title_Zusi_DB, "http://zusidatenbank.de/?zusistart",tooltip:LocalizationManager.Translate("Zusi Datenbank für komplexe Zugsuchen")) { Id = "ZusiDB" }, // 8.8.7-osm.194 // 8.8.7-osm.231
          new TabViewModel(tab_title_Zusi_DB, ZusiDatenbank.Startseite,tooltip:LocalizationManager.Translate("Zusi Datenbank für komplexe Zugsuchen")) { Id = "ZusiDB" }, // 8.8.7-osm.194 // 8.8.7-osm.231
          new TabViewModel(tab_title_buchfahrplan, "", isImageTab: true, tooltip:LocalizationManager.Translate("Buchfahrplan des ausgewählten Zuges")) { Id = "Buchfahrplan" }, // 8.8.7-osm.194
          new TabViewModel(tab_title_La_Hdb, @"Timetables\Deutschland\Infrastrukturdaten\Zusi_La.pdf", true, tooltip:LocalizationManager.Translate("Handbuch der Langsamfahrstellen")) { Id = "LaHandbuch" }, // 8.8.7-osm.194
          new TabViewModel(tab_title_Ersatzfahrplan, @"Timetables\Deutschland\Infrastrukturdaten\Zusi_Ersatzfahrplan_999.pdf,Timetables\Deutschland\Infrastrukturdaten\Zusi_Ersatzfahrplan_996.pdf,Timetables\Deutschland\Infrastrukturdaten\Zusi_Ersatzfahrplan_993.pdf", true, tooltip:LocalizationManager.Translate("Ersatzfahrplanhefte dienen beim Vorbild als Rückfallebene für EBuLa ") ) { Id = "Ersatzfahrplan" }, // 8.8.7-osm.194
          new TabViewModel(tab_title_StreBu, @"Timetables\Deutschland\Infrastrukturdaten\Zusi_Oeril.pdf", true, tooltip:LocalizationManager.Translate("Örtliche Richtlinien / Angaben für das Streckenbuch für Zusi 3")) { Id = "Streckenbuch" }, // 8.8.7-osm.194
          //new TabViewModel(tab_title_OeRilSK, @"Timetables\Deutschland\Infrastrukturdaten\Oeril_Sk-Signale.pdf", true),
          new TabViewModel(tab_title_ZusiStartHdb, zusistartdoc_absolutePath, true, tooltip:LocalizationManager.Translate("Das Zusi-Start Handbuch")) { Id = "ZusiStartHandbuch" }, // 8.8.7-osm.194
          //new TabViewModel(tab_title_favorites, "", tooltip:LocalizationManager.Translate("Liste der Favoriten zum direkten Start in Zusi")),
          //new TabViewModel(tab_title_tracking, "", isIntro: true),
          //new TabViewModel(tab_title_tracking, "", isIntro: true, isroutegraph: false, isgmap: true),
          //new TabViewModel(tab_title_routegraph, "", isroutegraph: true),
          //new TabViewModel(tab_title_bildfahrplan, "", isbildfahrplan: true)
      };

      TTcopyPathCommand = new RelayCommand<TimeTableRelation>(TTcopyPath);

      //gmap = new GMapControl();


    }

    private void TTcopyPath(TimeTableRelation rel)
    {
      TimeTableFile timeTableFile = rel.TimeTable.Parent as TimeTableFile;
      string filename = timeTableFile.Filename;
      //Debug.WriteLine("CALLED: " + rel);
      AddToClipBoard(filename);
    }

    public async void set_websource(string tabtitle, string url)
    {
      _log.Debug($"set_websource called with tabtitle='{tabtitle}' and url='{url}'");
      // adapted to new concept
      var zdbTab = DataManager.Instance.Tabs.FirstOrDefault(t => t.Title == tabtitle);
      if (zdbTab?.WebViewInstance?.CoreWebView2 != null)
      {
        //zdbTab.WebViewInstance.CoreWebView2.Navigate(value);
        zdbTab.WebViewInstance.Source = new Uri(url);
      }
      else if (zdbTab != null && tabtitle == tab_title_docu && !string.IsNullOrEmpty(url)) // 8.8.7-osm.194
      { // 8.8.7-osm.194
        // Reiter noch nicht geoeffnet (beim Start ist jetzt evtl. ein anderer Reiter aktiv) - Seite beim ersten Oeffnen anzeigen
        zdbTab.Url = url; // 8.8.7-osm.194
      } // 8.8.7-osm.194
    }

    //---------------------------------------------------------------------
    public void AcceptNewLoco()
    {
      _log.Debug("AcceptNewLoco called with SelectedLoco=" + (SelectedLoco != null ? SelectedLoco.Name : "null"));
      _replacementLocos.Add(SelectedLoco);
      SelectedReplacementLoco = SelectedLoco;
    }

    //---------------------------------------------------------------------
    public void ApplyChangesLoco()
    {
      _log.Debug("ApplyChangesLoco called with SelectedLoco=" + (SelectedLoco != null ? SelectedLoco.Name : "null") + " and SelectedReplacementLoco=" + (SelectedReplacementLoco != null ? SelectedReplacementLoco.Name : "null"));
      int ix = _replacementLocos.IndexOf(SelectedReplacementLoco);
      ReplacementLoco rl = new(SelectedLoco);
      _replacementLocos.RemoveAt(ix);
      _replacementLocos.Insert(ix, rl);
      SelectedReplacementLoco = rl;
    }

    //---------------------------------------------------------------------
    public void AcceptNewTrain()
    {
      _log.Debug("AcceptNewTrain called with SelectedTrainR=" + (SelectedTrainR != null ? SelectedTrainR.Name : "null"));
      _replacementTrains.Add(SelectedTrainR);
      SelectedReplacementTrain = SelectedTrainR;
    }

    //---------------------------------------------------------------------
    public void ApplyChangesTrain()
    {
      _log.Debug("ApplyChangesTrain called with SelectedTrainR=" + (SelectedTrainR != null ? SelectedTrainR.Name : "null") + " and SelectedReplacementTrain=" + (SelectedReplacementTrain != null ? SelectedReplacementTrain.Name : "null"));
      int ix = _replacementTrains.IndexOf(SelectedReplacementTrain);
      ReplacementTrain rt = new(SelectedTrainR);
      _replacementTrains.RemoveAt(ix);
      _replacementTrains.Insert(ix, rt);
      SelectedReplacementTrain = rt;
    }

    //---------------------------------------------------------------------
    public void RemoveSelectedLoco()
    {
      _log.Debug("RemoveSelectedLoco called with SelectedReplacementLoco=" + (SelectedReplacementLoco != null ? SelectedReplacementLoco.Name : "null"));
      if (SelectedReplacementLoco != null)
      {
        _replacementLocos.Remove(SelectedReplacementLoco);
      }
    }

    //---------------------------------------------------------------------
    private void ReadReplacementLocos()
    {
      _log.Debug("ReadReplacementLocos called with _locosPath='" + _locosPath + "'");
      if (System.IO.File.Exists(_locosPath))
      {
        try
        {
          ReplacementLocoFile file = new(_locosPath);
          file.ParseDocument += File_ParseDocument;
          file.Parse();
        }
        catch (Exception ex)
        {
          _log.Error(ex.ToString());
        }
      }
    }

    // 8.8.4-osm.43: Ersatzloks im Hintergrund lesen (die Fahrzeug- und Fuehrerstandsdateien zu lesen dauert ~2 s)
    private bool _ersatzlokGeladen;          // true, sobald die Datei gelesen und die Liste gefuellt ist
    private bool _ersatzlokSpeichernNachLaden; // Speichern wurde angefordert, bevor das Lesen fertig war

    // Eintraege, deren Fahrzeugdatei gerade fehlt (z. B. Addon nicht installiert): nicht angezeigt, aber unveraendert mitgespeichert
    private readonly List<XElement> _fehlendeErsatzloks = new(); // 8.8.7-osm.217
    private readonly List<XElement> _fehlendeErsatzzuege = new(); // 8.8.7-osm.217

    private async void LiesErsatzloksImHintergrund()
    {
      _log.Debug("LiesErsatzloksImHintergrund: start, _locosPath='" + _locosPath + "'");
      //var gelesen = new List<ReplacementLoco>(); // 8.8.5-osm.96
      var fehlend = new List<XElement>(); // 8.8.7-osm.217
      var gelesen = new List<ReplacementLoco.Vorab>(); // 8.8.5-osm.96: nur Daten - ReplacementLoco ist ein DependencyObject und gehoert dem Thread, der es anlegt
      try
      {
        await System.Threading.Tasks.Task.Run(() =>
        {
          if (!System.IO.File.Exists(_locosPath))
            return;
          ReplacementLocoFile file = new(_locosPath);
          file.ParseDocument += (sender, e) =>
          {
            foreach (XElement x in e.Locos.Elements("loco"))
            {
              try
              {
                //gelesen.Add(new ReplacementLoco(x)); // 8.8.5-osm.96: im Hintergrund-Thread angelegt -> Absturz beim Oeffnen von "Lok tauschen"
                gelesen.Add(ReplacementLoco.LiesVorab(x)); // 8.8.5-osm.96
              }
              catch (ReplacementLocoException ex)
              {
                //_log.Warn(ex.Message); // 8.8.7-osm.217
                _log.Info(ex.Message + " Der Eintrag bleibt gespeichert."); // 8.8.7-osm.217
                fehlend.Add(x); // 8.8.7-osm.217
              }
              catch (Exception ex)
              {
                _log.Error(ex.ToString());
                fehlend.Add(x); // 8.8.7-osm.217
              }
            }
          };
          file.Parse();
        });
      }
      catch (Exception ex)
      {
        _log.Error("LiesErsatzloksImHintergrund: " + ex);
      }

      // zurueck im UI-Thread: vor den inzwischen im Programm hinzugefuegten Loks einfuegen (Reihenfolge wie in der Datei)
      //for (int i = 0; i < gelesen.Count; i++) // 8.8.5-osm.96
      //  _replacementLocos.Insert(i, gelesen[i]); // 8.8.5-osm.96
      int pos = 0; // 8.8.5-osm.96
      foreach (ReplacementLoco.Vorab vorab in gelesen) // 8.8.5-osm.96
      { // 8.8.5-osm.96
        try // 8.8.5-osm.96
        { // 8.8.5-osm.96
          //_replacementLocos.Insert(pos++, new ReplacementLoco(vorab)); // 8.8.5-osm.96: Objekt im UI-Thread anlegen // 8.8.7-osm.217
          var lok = new ReplacementLoco(vorab); // 8.8.5-osm.96: Objekt im UI-Thread anlegen // 8.8.7-osm.217
          _replacementLocos.Insert(pos++, lok); // 8.8.7-osm.217: pos nur bei Erfolg weiterzaehlen
        } // 8.8.5-osm.96
        catch (Exception ex) // 8.8.5-osm.96
        { // 8.8.5-osm.96
          _log.Error(ex.ToString()); // 8.8.5-osm.96
          if (vorab.Quelle != null) // 8.8.7-osm.217
            fehlend.Add(vorab.Quelle); // 8.8.7-osm.217
        } // 8.8.5-osm.96
      } // 8.8.5-osm.96
      _fehlendeErsatzloks.Clear(); // 8.8.7-osm.217
      _fehlendeErsatzloks.AddRange(fehlend); // 8.8.7-osm.217
      _ersatzlokGeladen = true;
      _log.Debug($"LiesErsatzloksImHintergrund: {gelesen.Count} Ersatzloks gelesen");

      if (_ersatzlokSpeichernNachLaden)
      {
        _ersatzlokSpeichernNachLaden = false;
        SaveReplacementLocos();
      }
    }

    //---------------------------------------------------------------------
    public void SaveReplacementLocos()
    {
      // 8.8.4-osm.43: nicht speichern, solange die Datei noch gelesen wird - sonst fehlen die Loks aus der Datei
      if (!_ersatzlokGeladen)
      {
        _log.Debug("SaveReplacementLocos: Ersatzloks werden noch gelesen - Speichern danach");
        _ersatzlokSpeichernNachLaden = true;
        return;
      }
      _log.Debug("SaveReplacementLocos called with _locosPath='" + _locosPath + "'");
      ReplacementLocoFile file = new(_locosPath);
      file.SaveDocument += File_SaveDocument;
      //file.Save(); // 8.8.7-osm.217
      try // 8.8.7-osm.217
      { // 8.8.7-osm.217
        file.Save(); // 8.8.7-osm.217
      } // 8.8.7-osm.217
      catch (Exception ex) // 8.8.7-osm.217
      { // 8.8.7-osm.217
        Meldung.Zeige(LocalizationManager.Translate("Die Ersatzloks konnten nicht gespeichert werden."), ex); // 8.8.7-osm.217
      } // 8.8.7-osm.217

      UpdateContextMenu();
    }

    //---------------------------------------------------------------------
    public void RemoveSelectedTrain()
    {
      _log.Debug("RemoveSelectedTrain called with SelectedReplacementTrain=" + (SelectedReplacementTrain != null ? SelectedReplacementTrain.Name : "null"));
      if (SelectedReplacementTrain != null)
      {
        _replacementTrains.Remove(SelectedReplacementTrain);
      }
    }

    //---------------------------------------------------------------------
    public void SaveReplacementTrains()
    {
      _log.Debug("SaveReplacementTrains called with _trainsPath='" + _trainsPath + "'");
      ReplacementTrainFile file = new(_trainsPath);
      file.SaveDocument += File_SaveDocument_Train;
      //file.Save(); // 8.8.7-osm.217
      try // 8.8.7-osm.217
      { // 8.8.7-osm.217
        file.Save(); // 8.8.7-osm.217
      } // 8.8.7-osm.217
      catch (Exception ex) // 8.8.7-osm.217
      { // 8.8.7-osm.217
        Meldung.Zeige(LocalizationManager.Translate("Die Ersatzzüge konnten nicht gespeichert werden."), ex); // 8.8.7-osm.217
      } // 8.8.7-osm.217

      UpdateContextMenu();
    }

    //---------------------------------------------------------------------
    private void ReadReplacementTrains()
    {
      _log.Debug("ReadReplacementTrains called with _trainsPath='" + _trainsPath + "'");
      if (System.IO.File.Exists(_trainsPath))
      {
        try
        {
          ReplacementTrainFile file = new(_trainsPath);
          file.ParseDocument += File_ParseDocument_Train;
          file.Parse();
        }
        catch (Exception ex)
        {
          _log.Error(ex.ToString());
        }
      }
    }

    public void SaveReplacedTrain()
    {
      _log.Debug("SaveReplacedTrain called with _trainsPath='" + _trainsPath + "'");
      try // 8.8.7-osm.222
      { // 8.8.7-osm.222
      Zug zug = DataManager.Instance.CurrentTrain;
      TimeTable timeTable = DataManager.Instance.GetTimeTableOfTrain(zug);
      if (timeTable == null)
      {
        TimeTableFile timetablefile = new TimeTableFile(zug.FahrplanDatei.FullPath);
        timetablefile.Parse();
        timeTable = timetablefile.Root;
      }

      //ZusiDocumentBase? doc = timeTable?.GetDocument(); // 8.8.7-osm.222
      //BuildTempTimeTable3(zug, timeTable); // 8.8.7-osm.222
      string gespeichert = BuildTempTimeTable3(zug, timeTable); // 8.8.7-osm.222
      _log.Info("Geaenderter Zug gespeichert: " + gespeichert); // 8.8.7-osm.222
      MessageBox.Show(LocalizationManager.Translate("Der geänderte Zug wurde gespeichert:") + "\n" + gespeichert, LocalizationManager.Translate("Hinweis"), MessageBoxButton.OK, MessageBoxImage.Information); // 8.8.7-osm.222
      } // 8.8.7-osm.222
      catch (Exception ex) // 8.8.7-osm.222
      { // 8.8.7-osm.222
        Meldung.Zeige(LocalizationManager.Translate("Der geänderte Zug konnte nicht gespeichert werden."), ex); // 8.8.7-osm.222
      } // 8.8.7-osm.222
    }

    public void UndoReplacedTrain()
    {
      _log.Debug("UndoReplacedTrain called with _trainsPath='" + _trainsPath + "'");
      Zug zug = DataManager.Instance.CurrentTrain;
      TimeTable timeTable = DataManager.Instance.GetTimeTableOfTrain(zug);
      if (timeTable != null)
      {
        //TimeTableFile timetablefile = new TimeTableFile(zug.FahrplanDatei.FullPath);
        ZugDatei zd = zug.Parent as ZugDatei;
        string filename = zd.Filename;
        if (filename.StartsWith(Zusi.DataPath[4]))
        {
          if (System.IO.File.Exists(filename))
          {
            System.IO.File.Delete(filename);
          }
        }
      }
    }

    //---------------------------------------------------------------------
    private void UpdateContextMenu()
    {
      _log.Debug("UpdateContextMenu called");
      //_replacementLocoMenus.Clear();

      //List<object> mm = _replacementLocos.Select(rl => new MenuItem
      //{
      //  Command = MainWindow.ReplaceLocoCommand,
      //  CommandParameter = rl,
      //  Header = rl.Name
      //}).ToList<object>();
      //mm.Insert(0, new MenuItem { Header = "Loktausch", FontWeight = FontWeights.Bold });
      //mm.Insert(1, new Separator());
      //if (mm.Count == 2)
      //{
      //  mm.Add(new MenuItem { Header = "<keine Austauschlok definiert>" });
      //}
      //else
      //{
      //  mm.Insert(2, new MenuItem { Command = MainWindow.UndoReplLocoCommand });
      //  mm.Insert(3, new Separator());

      //  Binding b = new("ForceDoubleHeading") { Mode = BindingMode.TwoWay };
      //  MenuItem mi = new() { Header = "Lok in Doppeltraktion einsetzen", IsCheckable = true, StaysOpenOnClick = true };
      //  BindingOperations.SetBinding(mi, MenuItem.IsCheckedProperty, b);
      //  mm.Insert(4, mi);

      //  b = new Binding("ForceSingleHeading") { Mode = BindingMode.TwoWay };
      //  mi = new MenuItem { Header = "Doppeltraktion ersetzen", IsCheckable = true, StaysOpenOnClick = true };
      //  BindingOperations.SetBinding(mi, MenuItem.IsCheckedProperty, b);
      //  mm.Insert(5, mi);

      //  mm.Insert(6, new Separator());
      //}
      //mm.ForEach(m => _replacementLocoMenus.Add(m));

      _replacementTrainMenus.Clear();

      List<object> mm2 = _replacementTrains.Select(rt => new MenuItem
      {
        Command = MainWindow.ReplaceTrainCommand,
        CommandParameter = rt,
        Header = rt.Name
      }).ToList<object>();
      mm2.Insert(0, new MenuItem { Header = "Zugtausch", FontWeight = FontWeights.Bold });
      mm2.Insert(1, new Separator());
      if (mm2.Count == 2)
      {
        mm2.Add(new MenuItem { Header = "<kein Austauschzug definiert>" });
      }
      else
      {
        mm2.Insert(2, new MenuItem { Command = MainWindow.UndoReplTrainCommand });
        mm2.Insert(3, new Separator());


      }
      mm2.ForEach(m => _replacementTrainMenus.Add(m));
    }

    //---------------------------------------------------------------------
    private void File_ParseDocument(object sender, ReadLocoFileEventArgs e)
    {
      _log.Debug("File_ParseDocument called");
      foreach (XElement x in e.Locos.Elements("loco"))
      {
        try
        {
          _replacementLocos.Add(new ReplacementLoco(x));
        }
        catch (ReplacementLocoException ex)
        {
          _log.Warn(ex.Message);
        }
        catch (Exception ex)
        {
          _log.Error(ex.ToString());
        }
      }
    }

    //---------------------------------------------------------------------
    private void File_SaveDocument(object sender, SaveLocoFileEventArgs e)
    {
      _log.Debug("File_SaveDocument called with " + _replacementLocos.Count + " replacement locos to save");
      //_replacementLocos.ForEach(l => l.Save(e.Writer)); // 8.8.7-osm.217
      foreach (ReplacementLoco l in _replacementLocos) // 8.8.7-osm.217
      { // 8.8.7-osm.217
        if (string.IsNullOrEmpty(l.VehicleFile)) // 8.8.7-osm.217
          _log.Error($"Ersatzlok '{l.Name}' hat keine Fahrzeugdatei und wird nicht gespeichert"); // 8.8.7-osm.217
        else // 8.8.7-osm.217
          l.Save(e.Writer); // 8.8.7-osm.217
      } // 8.8.7-osm.217
      _fehlendeErsatzloks.ForEach(x => x.WriteTo(e.Writer)); // 8.8.7-osm.217
    }

    //---------------------------------------------------------------------
    private void File_ParseDocument_Train(object sender, ReadTrainFileEventArgs e)
    {
      _log.Debug("File_ParseDocument_Train called");
      _fehlendeErsatzzuege.Clear(); // 8.8.7-osm.217
      foreach (XElement x in e.Trains.Elements("train"))
      {
        try
        {
          _replacementTrains.Add(new ReplacementTrain(x));
        }
        catch (ReplacementTrainException ex)
        {
          //_log.Warn(ex.Message); // 8.8.7-osm.217
          _log.Info(ex.Message + " Der Eintrag bleibt gespeichert."); // 8.8.7-osm.217
          _fehlendeErsatzzuege.Add(x); // 8.8.7-osm.217
        }
        catch (Exception ex)
        {
          _log.Error(ex.ToString());
          _fehlendeErsatzzuege.Add(x); // 8.8.7-osm.217
        }
      }
    }

    //---------------------------------------------------------------------
    private void File_SaveDocument_Train(object sender, SaveTrainFileEventArgs e)
    {
      _log.Debug("File_SaveDocument_Train called with " + _replacementTrains.Count + " replacement trains to save");
      //_replacementTrains.ForEach(t => t.Save(e.Writer)); // 8.8.7-osm.217
      foreach (ReplacementTrain t in _replacementTrains) // 8.8.7-osm.217
      { // 8.8.7-osm.217
        if (string.IsNullOrEmpty(t.VehicleTFile)) // 8.8.7-osm.217
          _log.Error($"Ersatzzug '{t.Name}' hat keine Zugdatei und wird nicht gespeichert"); // 8.8.7-osm.217
        else // 8.8.7-osm.217
          t.Save(e.Writer); // 8.8.7-osm.217
      } // 8.8.7-osm.217
      _fehlendeErsatzzuege.ForEach(x => x.WriteTo(e.Writer)); // 8.8.7-osm.217
    }



    //---------------------------------------------------------------------
    private static void OnSelectedReplacementTrainChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
      _log.Debug("OnSelectedReplacementTrainChanged called with new value=" + (e.NewValue != null ? ((ReplacementTrain)e.NewValue).Name : "null"));
      (d as DataManager)?.OnSelectedReplacementTrainChanged((ReplacementTrain)e.NewValue);
    }

    //---------------------------------------------------------------------
    private void OnSelectedReplacementTrainChanged(ReplacementTrain value)
    {
      _log.Debug("OnSelectedReplacementTrainChanged instance method called with value=" + (value != null ? value.Name : "null"));
      SelectedTrainR = value != null ? new ReplacementTrain(value) : null;
    }


    //---------------------------------------------------------------------
    private void OnSelectedReplacementTrainChanged(TrainItem value)
    {
      //int saving = 0; // 8.8.6-osm.168

      if (value != null)
      {
        value.IsImportant = true;
        Zug reference = value.Zug;

        //  foreach (TrainItem ti in _trains)
        //  {
        //    if (ti == value) continue;

        //    if (!ti.CheckImportance(reference))
        //    {
        //      saving++;
        //    }
        //  }
      }

      //Saving = _trains.Count == 0 ? 0 : (uint)(saving * 100 / _trains.Count);
    }

    //---------------------------------------------------------------------
    private static void OnSelectedReplacementLocoChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
      _log.Debug("OnSelectedReplacementLocoChanged called with new value=" + (e.NewValue != null ? ((ReplacementLoco)e.NewValue).Name : "null"));
      (d as DataManager)?.OnSelectedReplacementLocoChanged((ReplacementLoco)e.NewValue);
    }

    //---------------------------------------------------------------------
    private void OnSelectedReplacementLocoChanged(ReplacementLoco value)
    {
      _log.Debug("OnSelectedReplacementLocoChanged instance method called with value=" + (value != null ? value.Name : "null"));
      SelectedLoco = value != null ? new ReplacementLoco(value) : null;
    }


    //---------------------------------------------------------------------
    private static void OnCurrentTrainItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
      _log.Debug("OnCurrentTrainItemChanged called with new value=" + (e.NewValue != null ? (((TrainItem)e.NewValue).Zug.Gattung + ((TrainItem)e.NewValue).Zug.Nummer) : "null"));
      (d as DataManager)?.OnCurrentTrainItemChanged((TrainItem)e.NewValue);
    }

    //---------------------------------------------------------------------
    private void OnCurrentTrainItemChanged(TrainItem value)
    {
      _log.Debug("OnCurrentTrainItemChanged instance method called with value=" + (value != null ? (value.Zug.Gattung + value.Zug.Nummer) : "null"));
      //int saving = 0; // 8.8.6-osm.168

      if (value != null)
      {
        value.IsImportant = true;
        Zug reference = value.Zug;

        //  foreach (TrainItem ti in _trains)
        //  {
        //    if (ti == value) continue;

        //    if (!ti.CheckImportance(reference))
        //    {
        //      saving++;
        //    }
        //  }
        //}

        //Saving = _trains.Count == 0 ? 0 : (uint)(saving * 100 / _trains.Count);
      }
    }

    //---------------------------------------------------------------------
    public void Dispose()
    {
      _log.Debug("Dispose called");
      Dispose(true);
      GC.SuppressFinalize(this);
    }

    //---------------------------------------------------------------------
    public void InitializeData()
    {
#if true || !DEBUG
      _log.Debug("InitializeData called - starting data loading sequence");
      m_offeneLadevorgaenge = 2; // Zuege und Fahrzeuge // 8.8.7-osm.221
      AllVehicles_loaded = false; // 8.8.7-osm.221
      _ki = null; // Zwischenergebnisse der Zugsuche gehoeren zum alten Bestand // 8.8.7-osm.221
      ZusiKlassenLib.Zusi.LeereDateiCache(); // 8.8.4-osm.45: nach "Fahrplaene neu laden" Dateien neu suchen // 8.8.6-osm.109
      _allTimeTables.Clear();
      _allTrains.Clear();
      _allTimeTableTrains.Clear();
      _recentTrains.NeuLaden(); // 8.8.7-osm.216
      _allVariants.Clear();
      _allVehicles.Clear();


      LoadTimeTableDataAsync();
      LoadVehicleDataAsync();
      FinishLoadingAsync();
      //LoadGeneralOptions(); // 8.8.7-osm.221
      //LoadAvalonDockOptions(); // 8.8.7-osm.221
      if (!m_startLayoutGeladen) // nur beim Programmstart: "Neu laden" soll Optionen und Fenster dieser Sitzung behalten // 8.8.7-osm.221
      { // 8.8.7-osm.221
        LoadGeneralOptions(); // 8.8.7-osm.221
        LoadAvalonDockOptions(); // 8.8.7-osm.221
      } // 8.8.7-osm.221


#else
            OnNotifyDataLoadCompleted();
#endif
    }

    // Fahrplaene neu laden ist erst wieder moeglich, wenn Zuege und Fahrzeuge fertig geladen sind (nur im UI-Thread benutzen)
    private int m_offeneLadevorgaenge = 0; // 8.8.7-osm.221
    public bool DatenWerdenGeladen => m_offeneLadevorgaenge > 0; // 8.8.7-osm.221

    private void LadevorgangBeendet() // 8.8.7-osm.221
    { // 8.8.7-osm.221
      if (m_offeneLadevorgaenge > 0 && --m_offeneLadevorgaenge == 0) // 8.8.7-osm.221
      { // 8.8.7-osm.221
        _log.Debug("Zuege und Fahrzeuge sind geladen"); // 8.8.7-osm.221
        CommandManager.InvalidateRequerySuggested(); // 8.8.7-osm.221
      } // 8.8.7-osm.221
    } // 8.8.7-osm.221

    public void LoadAvalonDockOptions()
    {
      _log.Debug("LoadAvalonDockOptions called with AvalonDockOptionsFilePath='" + AvalonDockLayoutFilePath + "'");
      if (string.IsNullOrEmpty(AvalonDockLayoutFilePath))
      {
        //OptionsFilePath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\ZusiStart\\config.json";
        AvalonDockLayoutFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), DataManager.localfoldername, "AvalonDockLayout");
      }
      if (string.IsNullOrEmpty(AvalonDockLayoutStandardFilePath))
      {
        string zusistart_language_AvalonDockLayoutStandard_relativePath = "Assets/AvalonDockLayout_Std";
        AvalonDockLayoutStandardFilePath = Path.GetFullPath(zusistart_language_AvalonDockLayoutStandard_relativePath);
      }
      //LoadDockLayout("A"); // 8.8.6-osm.130
      bool programmstart = !m_startLayoutGeladen; // 8.8.6-osm.130
      m_startLayoutGeladen = true; // 8.8.6-osm.130
      //LoadDockLayout("A", programmstart); // 8.8.6-osm.130 // 8.8.7-osm.190
      LoadDockLayout(AktuellesLayout, programmstart); // 8.8.7-osm.190
    }

    // 8.8.6-osm.130: beim Programmstart die Reiter nicht aus dem Fenster-Layout vor dem Laden uebernehmen
    // (im XAML hat jeder Reiter einen eigenen Bereich und ist dort ausgewaehlt - "Fahrzeugsuche" und "Favoriten"
    // setzten sich so gegen "Fahrplangruppen" und "Information" durch), sondern feste Startreiter waehlen.
    private bool m_startLayoutGeladen = false; // 8.8.6-osm.130
    private static readonly string[] StartReiter = { "IdFahrplanGruppen", "IdInformation" }; // 8.8.6-osm.130

    private void StartReiterSetzen() // 8.8.6-osm.130
    { // 8.8.6-osm.130
      try // 8.8.6-osm.130
      { // 8.8.6-osm.130
        var layout = DataManager.Instance.main_window?.DockManager?.Layout; // 8.8.6-osm.130
        if (layout == null) return; // 8.8.6-osm.130
        var alle = AvalonDock.Layout.Extensions.Descendents(layout).OfType<AvalonDock.Layout.LayoutAnchorable>().ToList(); // 8.8.6-osm.130
        // 8.8.7-osm.189: verborgene Fenster NICHT mehr einblenden - sie sind im zuletzt benutzten Layout bewusst geschlossen.
        // Ohne gespeichertes Layout gilt das Standardlayout, das alle Fenster zeigt; sonst hilft Ansicht -> "Alle Fenster oeffnen".
        // 1. alle Fenster sichtbar - nur solche mit Inhalt (nicht zuordenbare Eintraege aus alten Layouts bleiben verborgen) // 8.8.7-osm.189
        //foreach (var a in alle.Where(a => a.IsHidden && a.Content != null && !string.IsNullOrEmpty(a.ContentId))) // 8.8.6-osm.130 // 8.8.7-osm.189
        //{ // 8.8.6-osm.130 // 8.8.7-osm.189
          //_log.Info($"Programmstart: verborgenes Fenster '{a.Title}' ({a.ContentId}) wird angezeigt"); // 8.8.6-osm.130 // 8.8.7-osm.189
          //a.Show(); // 8.8.6-osm.130 // 8.8.7-osm.189
        //} // 8.8.6-osm.130 // 8.8.7-osm.189
        // 2. Startreiter auswaehlen
        foreach (string id in StartReiter) // 8.8.6-osm.130
        { // 8.8.6-osm.130
          var a = alle.FirstOrDefault(x => x.ContentId == id); // 8.8.6-osm.130
          if (a == null) // 8.8.6-osm.130
          { // 8.8.6-osm.130
            _log.Warn($"Programmstart: Reiter {id} nicht im Fenster-Layout"); // 8.8.6-osm.130
            continue; // 8.8.6-osm.130
          } // 8.8.6-osm.130
          if (a.IsHidden) // im gespeicherten Layout geschlossen - nicht auswaehlen // 8.8.7-osm.189
          { // 8.8.7-osm.189
            _log.Info($"Programmstart: Reiter '{a.Title}' ist im gespeicherten Layout geschlossen"); // 8.8.7-osm.189
            continue; // 8.8.7-osm.189
          } // 8.8.7-osm.189
          if (!a.IsSelected) // 8.8.6-osm.130
            a.IsSelected = true; // 8.8.6-osm.130
          _log.Info($"Programmstart: Reiter '{a.Title}' ausgewaehlt"); // 8.8.6-osm.130
        } // 8.8.6-osm.130
      } // 8.8.6-osm.130
      catch (Exception ex) // 8.8.6-osm.130
      { // 8.8.6-osm.130
        _log.Error("StartReiterSetzen: " + ex.Message); // 8.8.6-osm.130
      } // 8.8.6-osm.130
    } // 8.8.6-osm.130

    // 8.8.7-osm.190: das letzte Layout liegt in AvalonDockLayout.xml. AvalonDockLayout_A.xml/_B.xml stammen aus aelteren Versionen;
    // sie gelten als eigene Layouts des Anwenders und werden nur noch ueber "Layout laden von" gelesen, nie geschrieben.
    public const string AktuellesLayout = "Aktuell"; // 8.8.7-osm.190

    private string LayoutDateiPfad(string layouttype) // 8.8.7-osm.190
    { // 8.8.7-osm.190
      return layouttype == AktuellesLayout ? AvalonDockLayoutFilePath + ".xml" : AvalonDockLayoutFilePath + "_" + layouttype + ".xml"; // 8.8.7-osm.190
    } // 8.8.7-osm.190

    public void SaveDockLayout(string layouttype)
    {
      //string filename = AvalonDockLayoutFilePath + "_" + layouttype + ".xml"; // 8.8.7-osm.190
      string filename = LayoutDateiPfad(layouttype); // 8.8.7-osm.190

      var serializer = new XmlLayoutSerializer(DataManager.Instance.main_window.DockManager);
      //serializer.Serialize(filename); // 8.8.7-osm.215
      //InformationReiterSpeichern(filename); // 8.8.7-osm.194 // 8.8.7-osm.215
      SichereDatei.Schreibe(filename, tmp => // 8.8.7-osm.215
      { // 8.8.7-osm.215
        serializer.Serialize(tmp); // 8.8.7-osm.215
        InformationReiterSpeichern(tmp); // 8.8.7-osm.215
      }); // 8.8.7-osm.215
    }

    // Aktiver Reiter im Fenster "Information" (FPL-Docu, Streckenkarte, ...): steht als zusaetzliches Attribut am Wurzelelement
    // der Layoutdatei. AvalonDock ueberliest unbekannte Attribute; Layouts ohne das Attribut lassen den Reiter unveraendert.
    private const string InformationReiterAttribut = "InformationReiter"; // 8.8.7-osm.194
    private string? m_informationReiterOffen; // 8.8.7-osm.194

    private void InformationReiterSpeichern(string filename) // 8.8.7-osm.194
    { // 8.8.7-osm.194
      try // 8.8.7-osm.194
      { // 8.8.7-osm.194
        string? id = m_informationReiterOffen ?? (DataManager.Instance.main_window.InfoTabControl.SelectedItem as TabViewModel)?.Id; // 8.8.7-osm.194
        if (string.IsNullOrEmpty(id)) return; // 8.8.7-osm.194
        XDocument doc = XDocument.Load(filename); // 8.8.7-osm.194
        doc.Root?.SetAttributeValue(InformationReiterAttribut, id); // 8.8.7-osm.194
        doc.Save(filename); // 8.8.7-osm.194
        _log.Debug("Fenster Information: aktiver Reiter " + id + " im Layout gespeichert"); // 8.8.7-osm.194
      } // 8.8.7-osm.194
      catch (Exception ex) // 8.8.7-osm.194
      { // 8.8.7-osm.194
        _log.Error("InformationReiterSpeichern: " + ex.Message); // 8.8.7-osm.194
      } // 8.8.7-osm.194
    } // 8.8.7-osm.194

    private void InformationReiterLaden(string filename) // 8.8.7-osm.194
    { // 8.8.7-osm.194
      try // 8.8.7-osm.194
      { // 8.8.7-osm.194
        if (!System.IO.File.Exists(filename)) return; // 8.8.7-osm.194
        string? id = XDocument.Load(filename).Root?.Attribute(InformationReiterAttribut)?.Value; // 8.8.7-osm.194
        if (string.IsNullOrEmpty(id) || !Tabs.Any(t => t.Id == id)) return; // 8.8.7-osm.194
        var generator = DataManager.Instance.main_window.InfoTabControl.ItemContainerGenerator; // 8.8.7-osm.194
        generator.StatusChanged -= InformationReiterBereit; // 8.8.7-osm.194
        m_informationReiterOffen = id; // 8.8.7-osm.194
        // Das Fenster ist evtl. noch nicht gezeichnet (Programmstart) oder geschlossen: ohne erzeugte Reiter
        // wuerde die Webseite des Reiters nicht geladen - dann erst auswaehlen, wenn die Reiter da sind
        if (generator.Status == System.Windows.Controls.Primitives.GeneratorStatus.ContainersGenerated) // 8.8.7-osm.194
          InformationReiterAuswaehlen(); // 8.8.7-osm.194
        else // 8.8.7-osm.194
          generator.StatusChanged += InformationReiterBereit; // 8.8.7-osm.194
      } // 8.8.7-osm.194
      catch (Exception ex) // 8.8.7-osm.194
      { // 8.8.7-osm.194
        _log.Error("InformationReiterLaden: " + ex.Message); // 8.8.7-osm.194
      } // 8.8.7-osm.194
    } // 8.8.7-osm.194

    private void InformationReiterBereit(object? sender, EventArgs e) // 8.8.7-osm.194
    { // 8.8.7-osm.194
      var generator = DataManager.Instance.main_window.InfoTabControl.ItemContainerGenerator; // 8.8.7-osm.194
      if (generator.Status != System.Windows.Controls.Primitives.GeneratorStatus.ContainersGenerated) return; // 8.8.7-osm.194
      generator.StatusChanged -= InformationReiterBereit; // 8.8.7-osm.194
      InformationReiterAuswaehlen(); // 8.8.7-osm.194
    } // 8.8.7-osm.194

    private void InformationReiterAuswaehlen() // 8.8.7-osm.194
    { // 8.8.7-osm.194
      TabViewModel? tab = Tabs.FirstOrDefault(t => t.Id == m_informationReiterOffen); // 8.8.7-osm.194
      m_informationReiterOffen = null; // 8.8.7-osm.194
      if (tab == null) return; // 8.8.7-osm.194
      DataManager.Instance.main_window.InfoTabControl.SelectedItem = tab; // 8.8.7-osm.194
      _log.Info($"Fenster Information: Reiter '{tab.Title}' aus dem Layout ausgewaehlt"); // 8.8.7-osm.194
    } // 8.8.7-osm.194

    // 8.8.6-osm.131: nur noch ein Fenster-Layout - das aktuelle liegt weiter in AvalonDockLayout_A.xml
    public void AktuellesLayoutSpeichern() // 8.8.6-osm.131
    { // 8.8.6-osm.131
      try // 8.8.6-osm.131
      { // 8.8.6-osm.131
        //SaveDockLayout("A"); // 8.8.6-osm.131 // 8.8.7-osm.190
        SaveDockLayout(AktuellesLayout); // 8.8.7-osm.190
        _log.Debug("Aktuelles Fenster-Layout gespeichert"); // 8.8.6-osm.131
      } // 8.8.6-osm.131
      catch (Exception ex) // 8.8.6-osm.131
      { // 8.8.6-osm.131
        _log.Error("Aktuelles Fenster-Layout konnte nicht gespeichert werden: " + ex.Message); // 8.8.6-osm.131
      } // 8.8.6-osm.131
    } // 8.8.6-osm.131

    // 8.8.6-osm.131: Ansicht -> "Layout speichern unter"
    public void LayoutSpeichernUnter(string filename) // 8.8.6-osm.131
    { // 8.8.6-osm.131
      var serializer = new XmlLayoutSerializer(DataManager.Instance.main_window.DockManager); // 8.8.6-osm.131
      //serializer.Serialize(filename); // 8.8.6-osm.131 // 8.8.7-osm.215
      //InformationReiterSpeichern(filename); // 8.8.7-osm.194 // 8.8.7-osm.215
      SichereDatei.Schreibe(filename, tmp => // 8.8.7-osm.215
      { // 8.8.7-osm.215
        serializer.Serialize(tmp); // 8.8.7-osm.215
        InformationReiterSpeichern(tmp); // 8.8.7-osm.215
      }, sicherung: false); // 8.8.7-osm.215
      _log.Info("Fenster-Layout gespeichert unter " + filename); // 8.8.6-osm.131
      AktuellesLayoutSpeichern(); // 8.8.6-osm.131
    } // 8.8.6-osm.131

    // 8.8.6-osm.131: Ansicht -> "Layout laden von" und Zugfahrt mit eigenem Layout; bei Fehler bleibt/kommt das bisherige Layout
    public bool LayoutLadenVonDatei(string filename, bool alsAktuellesLayout) // 8.8.6-osm.131
    { // 8.8.6-osm.131
      if (!System.IO.File.Exists(filename)) // 8.8.6-osm.131
      { // 8.8.6-osm.131
        _log.Warn("Fenster-Layout nicht gefunden: " + filename); // 8.8.6-osm.131
        return false; // 8.8.6-osm.131
      } // 8.8.6-osm.131
      LayoutZustand zustand = LayoutZustandMerken(); // 8.8.6-osm.131
      LayoutWirdGeladen = true; // 8.8.6-osm.131
      bool ok = false; // 8.8.6-osm.131
      try // 8.8.6-osm.131
      { // 8.8.6-osm.131
        if (alsAktuellesLayout) // 8.8.6-osm.131
          AktuellesLayoutSpeichern(); // Rueckfallebene, falls die Datei nicht passt // 8.8.6-osm.131
        LayoutDateiEinlesen(filename); // 8.8.6-osm.131
        InformationReiterLaden(filename); // 8.8.7-osm.194
        ok = true; // 8.8.6-osm.131
        _log.Info("Fenster-Layout geladen von " + filename); // 8.8.6-osm.131
      } // 8.8.6-osm.131
      catch (Exception ex) // 8.8.6-osm.131
      { // 8.8.6-osm.131
        _log.Error("Fenster-Layout konnte nicht geladen werden (" + filename + "): " + ex.Message); // 8.8.6-osm.131
        try // 8.8.6-osm.131
        { // 8.8.6-osm.131
          //LoadDockLayoutIntern("A"); // 8.8.6-osm.131 // 8.8.7-osm.190
          LoadDockLayoutIntern(AktuellesLayout); // 8.8.7-osm.190
        } // 8.8.6-osm.131
        catch (Exception ex2) // 8.8.6-osm.131
        { // 8.8.6-osm.131
          _log.Error("Fenster-Layout: Rueckfall auf aktuelles Layout fehlgeschlagen: " + ex2.Message); // 8.8.6-osm.131
        } // 8.8.6-osm.131
      } // 8.8.6-osm.131
      finally // 8.8.6-osm.131
      { // 8.8.6-osm.131
        LayoutZustandWiederherstellen(zustand); // 8.8.6-osm.131
      } // 8.8.6-osm.131
      if (ok && alsAktuellesLayout) // 8.8.6-osm.131
        AktuellesLayoutSpeichern(); // 8.8.6-osm.131
      return ok; // 8.8.6-osm.131
    } // 8.8.6-osm.131

    private void LayoutDateiEinlesen(string filename) // 8.8.6-osm.131
    { // 8.8.6-osm.131
      List<AvalonDock.Layout.LayoutAnchorable> vorher = FensterMitInhalt(); // 8.8.7-osm.190
      var serializer = new XmlLayoutSerializer(DataManager.Instance.main_window.DockManager); // 8.8.6-osm.131
      serializer.UnresolvedContentHandling = AvalonDock.Core.UnresolvedContentHandling.Hide; // 8.8.6-osm.131
      DoppelteFensterUeberspringen(serializer); // 8.8.7-osm.190
      serializer.Deserialize(filename); // 8.8.6-osm.131
      HintergrundFensterAndocken(); // 8.8.7-osm.192
      FavoritenTitelSetzen(); // 8.8.6-osm.131
      //ZusiMeterReiterSicherstellen(); // 8.8.6-osm.131 // 8.8.7-osm.190
      FehlendeFensterVerbergen(vorher); // 8.8.7-osm.190
      //SuchformularReiterSicherstellen(); // 8.8.6-osm.131 // 8.8.6-osm.132
    } // 8.8.6-osm.131

    // "Automatisch im Hintergrund" gibt es in der Titelleiste nicht mehr. Fenster, die so in einem gespeicherten Layout stecken,
    // waeren sonst nicht erreichbar - sie kommen an ihren alten Platz zurueck.
    public void HintergrundFensterAndocken() // 8.8.7-osm.192
    { // 8.8.7-osm.192
      try // 8.8.7-osm.192
      { // 8.8.7-osm.192
        var layout = DataManager.Instance.main_window?.DockManager?.Layout; // 8.8.7-osm.192
        if (layout == null) return; // 8.8.7-osm.192
        foreach (var a in AvalonDock.Layout.Extensions.Descendents(layout).OfType<AvalonDock.Layout.LayoutAnchorable>().Where(a => a.IsAutoHidden).ToList()) // 8.8.7-osm.192
        { // 8.8.7-osm.192
          if (!a.IsAutoHidden) // schon mit einem Nachbarn aus derselben Gruppe angedockt // 8.8.7-osm.192
            continue; // 8.8.7-osm.192
          var gruppe = ((AvalonDock.Layout.LayoutAnchorGroup)a.Parent).Children.Select(x => x.Title).ToList(); // 8.8.7-osm.192
          a.ToggleAutoHide(); // 8.8.7-osm.192
          _log.Info("Fenster aus dem Hintergrund wieder angedockt: " + string.Join(", ", gruppe)); // 8.8.7-osm.192
        } // 8.8.7-osm.192
      } // 8.8.7-osm.192
      catch (Exception ex) // 8.8.7-osm.192
      { // 8.8.7-osm.192
        _log.Error("HintergrundFensterAndocken: " + ex.Message); // 8.8.7-osm.192
      } // 8.8.7-osm.192
    } // 8.8.7-osm.192

    // Aeltere Versionen haben mit "Alle Fenster oeffnen" das Suchformular teils zweimal ins Layout eingetragen - je Fenster nur den ersten Eintrag laden
    private static void DoppelteFensterUeberspringen(XmlLayoutSerializer serializer) // 8.8.7-osm.190
    { // 8.8.7-osm.190
      var geladen = new HashSet<string>(); // 8.8.7-osm.190
      serializer.LayoutSerializationCallback += (s, e) => // 8.8.7-osm.190
      { // 8.8.7-osm.190
        if (string.IsNullOrEmpty(e.Model.ContentId) || geladen.Add(e.Model.ContentId)) // 8.8.7-osm.190
          return; // 8.8.7-osm.190
        e.Cancel = true; // 8.8.7-osm.190
        _log.Info("Fenster-Layout: doppelter Eintrag " + e.Model.ContentId + " uebersprungen"); // 8.8.7-osm.190
      }; // 8.8.7-osm.190
    } // 8.8.7-osm.190

    private List<AvalonDock.Layout.LayoutAnchorable> FensterMitInhalt() // 8.8.7-osm.190
    { // 8.8.7-osm.190
      var layout = DataManager.Instance.main_window?.DockManager?.Layout; // 8.8.7-osm.190
      if (layout == null) return new List<AvalonDock.Layout.LayoutAnchorable>(); // 8.8.7-osm.190
      return AvalonDock.Layout.Extensions.Descendents(layout).OfType<AvalonDock.Layout.LayoutAnchorable>() // 8.8.7-osm.190
        .Where(a => a.Content != null && !string.IsNullOrEmpty(a.ContentId)).ToList(); // 8.8.7-osm.190
    } // 8.8.7-osm.190

    // Ein eigenes Layout wird genau so angezeigt, wie es gespeichert wurde. Fenster, die es damals noch nicht gab, kommen
    // geschlossen dazu: "Alle Fenster oeffnen" findet sie, und beim naechsten Programmstart gelten sie nicht als neu.
    private void FehlendeFensterVerbergen(List<AvalonDock.Layout.LayoutAnchorable> vorher) // 8.8.7-osm.190
    { // 8.8.7-osm.190
      try // 8.8.7-osm.190
      { // 8.8.7-osm.190
        var layout = DataManager.Instance.main_window.DockManager.Layout; // 8.8.7-osm.190
        List<AvalonDock.Layout.LayoutAnchorable> Alle() => AvalonDock.Layout.Extensions.Descendents(layout).OfType<AvalonDock.Layout.LayoutAnchorable>().ToList(); // 8.8.7-osm.190
        HashSet<string> vorhanden = Alle().Where(a => !string.IsNullOrEmpty(a.ContentId)).Select(a => a.ContentId).ToHashSet(); // 8.8.7-osm.190
        List<string> gewaehlt = Alle().Where(a => a.IsSelected && !string.IsNullOrEmpty(a.ContentId)).Select(a => a.ContentId).ToList(); // 8.8.7-osm.190
        // erst an der ueblichen Stelle einhaengen, damit das Fenster beim spaeteren Oeffnen dort erscheint
        ZusiMeterReiterSicherstellen(); // 8.8.7-osm.190
        SuchformularReiterSicherstellen(); // 8.8.7-osm.190
        foreach (var a in Alle().Where(a => !string.IsNullOrEmpty(a.ContentId) && !vorhanden.Contains(a.ContentId))) // 8.8.7-osm.190
        { // 8.8.7-osm.190
          a.HideAnchorable(false); // 8.8.7-osm.190
          _log.Info($"Fenster-Layout kennt '{a.Title}' ({a.ContentId}) nicht - Fenster bleibt geschlossen"); // 8.8.7-osm.190
        } // 8.8.7-osm.190
        HashSet<string> jetzt = Alle().Where(a => !string.IsNullOrEmpty(a.ContentId)).Select(a => a.ContentId).ToHashSet(); // 8.8.7-osm.190
        foreach (var a in vorher.Where(a => jetzt.Add(a.ContentId))) // 8.8.7-osm.190
        { // 8.8.7-osm.190
          layout.Hidden.Add(a); // 8.8.7-osm.190
          _log.Info($"Fenster-Layout kennt '{a.Title}' ({a.ContentId}) nicht - Fenster bleibt geschlossen"); // 8.8.7-osm.190
        } // 8.8.7-osm.190
        foreach (var a in Alle().Where(a => !a.IsHidden && !a.IsSelected && gewaehlt.Contains(a.ContentId))) // 8.8.7-osm.190
          a.IsSelected = true; // 8.8.7-osm.190
      } // 8.8.7-osm.190
      catch (Exception ex) // 8.8.7-osm.190
      { // 8.8.7-osm.190
        _log.Error("FehlendeFensterVerbergen: " + ex.Message); // 8.8.7-osm.190
      } // 8.8.7-osm.190
    } // 8.8.7-osm.190

    // 8.8.6-osm.105: beim Wechsel des Fenster-Layouts (z.B. A -> B beim Zugstart) ausgewaehlten Zug und aktive Reiter behalten
    public bool LayoutWirdGeladen { get; private set; } // 8.8.6-osm.105

    private sealed class LayoutZustand // 8.8.6-osm.105
    { // 8.8.6-osm.105
      public List<string> AktiveReiter = new(); // 8.8.6-osm.105
      public Zug? Zug; // 8.8.6-osm.105
      public TimeTableRelation? Fahrplan; // 8.8.6-osm.105
      public TrainItem? ZugItem; // 8.8.6-osm.105
    } // 8.8.6-osm.105

    private LayoutZustand LayoutZustandMerken() // 8.8.6-osm.105
    { // 8.8.6-osm.105
      LayoutZustand z = new LayoutZustand { Zug = CurrentTrain, ZugItem = CurrentTrainItem, Fahrplan = SelectedTimeTableRelation }; // 8.8.6-osm.105
      try // 8.8.6-osm.105
      { // 8.8.6-osm.105
        var layout = DataManager.Instance.main_window?.DockManager?.Layout; // 8.8.6-osm.105
        if (layout != null) // 8.8.6-osm.105
          z.AktiveReiter = AvalonDock.Layout.Extensions.Descendents(layout).OfType<AvalonDock.Layout.LayoutContent>() // 8.8.6-osm.105
            .Where(c => c.IsSelected && !string.IsNullOrEmpty(c.ContentId)).Select(c => c.ContentId).ToList(); // 8.8.6-osm.105
      } // 8.8.6-osm.105
      catch (Exception ex) // 8.8.6-osm.105
      { // 8.8.6-osm.105
        _log.Error("LayoutZustandMerken: " + ex.Message); // 8.8.6-osm.105
      } // 8.8.6-osm.105
      return z; // 8.8.6-osm.105
    } // 8.8.6-osm.105

    private void LayoutZustandWiederherstellen(LayoutZustand z) // 8.8.6-osm.105
    { // 8.8.6-osm.105
      try // 8.8.6-osm.105
      { // 8.8.6-osm.105
        var layout = DataManager.Instance.main_window?.DockManager?.Layout; // 8.8.6-osm.105
        if (layout != null) // 8.8.6-osm.105
        { // 8.8.6-osm.105
          var alle = AvalonDock.Layout.Extensions.Descendents(layout).OfType<AvalonDock.Layout.LayoutContent>().ToList(); // 8.8.6-osm.105
          foreach (string id in z.AktiveReiter) // 8.8.6-osm.105
          { // 8.8.6-osm.105
            AvalonDock.Layout.LayoutContent? c = alle.FirstOrDefault(a => a.ContentId == id); // 8.8.6-osm.105
            if (c != null && !c.IsSelected) // 8.8.6-osm.105
              c.IsSelected = true; // nur wenn es den Reiter im neuen Layout gibt // 8.8.6-osm.105
          } // 8.8.6-osm.105
        } // 8.8.6-osm.105
      } // 8.8.6-osm.105
      catch (Exception ex) // 8.8.6-osm.105
      { // 8.8.6-osm.105
        _log.Error("LayoutZustandWiederherstellen (Reiter): " + ex.Message); // 8.8.6-osm.105
      } // 8.8.6-osm.105
      ZugWiederherstellen(z); // 8.8.6-osm.105
      // Baumansichten melden die verlorene Auswahl teils erst beim Einhaengen/Zeichnen - danach nochmals pruefen
      Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() => // 8.8.6-osm.105
      { // 8.8.6-osm.105
        try // 8.8.6-osm.105
        { // 8.8.6-osm.105
          ZugWiederherstellen(z); // 8.8.6-osm.105
          if (z.Zug != null) // 8.8.6-osm.105
          { // 8.8.6-osm.105
            ZugInBaumMarkieren(TimeTableTrains, z.Zug); // 8.8.6-osm.105
            ZugInBaumMarkieren(FoundTrains, z.Zug); // 8.8.6-osm.105
          } // 8.8.6-osm.105
        } // 8.8.6-osm.105
        catch (Exception ex) // 8.8.6-osm.105
        { // 8.8.6-osm.105
          _log.Error("LayoutZustandWiederherstellen (Zug): " + ex.Message); // 8.8.6-osm.105
        } // 8.8.6-osm.105
        // Auswahl-Ereignisse aus dem Markieren noch abwarten, dann wieder normal reagieren
        Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() => LayoutWirdGeladen = false)); // 8.8.6-osm.105
      })); // 8.8.6-osm.105
    } // 8.8.6-osm.105

    // 8.8.6-osm.134: aktive Reiter vor der Zugfahrt merken und nach der Rueckkehr wieder auswaehlen
    // (beim Laden des aktuellen Layouts nach dem Infofenster wurde sonst z.B. "Suchformular" aktiv)
    public List<string> AktiveReiterMerken() // 8.8.6-osm.134
    { // 8.8.6-osm.134
      List<string> reiter = LayoutZustandMerken().AktiveReiter; // 8.8.6-osm.134
      _log.Debug("Aktive Reiter gemerkt: " + string.Join(", ", reiter)); // 8.8.6-osm.134
      return reiter; // 8.8.6-osm.134
    } // 8.8.6-osm.134

    public void AktiveReiterSetzen(List<string>? reiter) // 8.8.6-osm.134
    { // 8.8.6-osm.134
      if (reiter == null || reiter.Count == 0) return; // 8.8.6-osm.134
      try // 8.8.6-osm.134
      { // 8.8.6-osm.134
        var layout = DataManager.Instance.main_window?.DockManager?.Layout; // 8.8.6-osm.134
        if (layout == null) return; // 8.8.6-osm.134
        var alle = AvalonDock.Layout.Extensions.Descendents(layout).OfType<AvalonDock.Layout.LayoutContent>().ToList(); // 8.8.6-osm.134
        foreach (string id in reiter) // 8.8.6-osm.134
        { // 8.8.6-osm.134
          AvalonDock.Layout.LayoutContent? c = alle.FirstOrDefault(a => a.ContentId == id); // 8.8.6-osm.134
          if (c != null && !c.IsSelected) // 8.8.6-osm.134
            c.IsSelected = true; // 8.8.6-osm.134
        } // 8.8.6-osm.134
        _log.Debug("Aktive Reiter wiederhergestellt: " + string.Join(", ", reiter)); // 8.8.6-osm.134
      } // 8.8.6-osm.134
      catch (Exception ex) // 8.8.6-osm.134
      { // 8.8.6-osm.134
        _log.Error("AktiveReiterSetzen: " + ex.Message); // 8.8.6-osm.134
      } // 8.8.6-osm.134
    } // 8.8.6-osm.134

    private void ZugWiederherstellen(LayoutZustand z) // 8.8.6-osm.105
    { // 8.8.6-osm.105
      // Fahrplanliste: beim Einhaengen wird die Auswahl geleert - gewaehlten Fahrplan zurueckholen (fuellt die Zugliste neu)
      if (z.Fahrplan != null && SelectedTimeTableRelation != z.Fahrplan && Relations.Contains(z.Fahrplan)) // 8.8.6-osm.105
      { // 8.8.6-osm.105
        _log.Info($"Fenster-Layout gewechselt - Fahrplan {z.Fahrplan.TimeTable?.Name} wiederhergestellt"); // 8.8.6-osm.105
        SelectedTimeTableRelation = z.Fahrplan; // 8.8.6-osm.105
      } // 8.8.6-osm.105
      if (z.Zug == null || (CurrentTrain == z.Zug && CurrentTrainItem == z.ZugItem)) // 8.8.6-osm.105
        return; // 8.8.6-osm.105
      _log.Info($"Fenster-Layout gewechselt - ausgewaehlten Zug {z.Zug.Gattung} {z.Zug.Nummer} wiederhergestellt"); // 8.8.6-osm.105
      CurrentTrainItem = null; // 8.8.6-osm.105
      CurrentTrain = z.Zug; // 8.8.6-osm.105
      CurrentTrainItem = z.ZugItem; // 8.8.6-osm.105
    } // 8.8.6-osm.105

    private static bool ZugInBaumMarkieren(IEnumerable<TrainsViewModel> items, Zug zug) // 8.8.6-osm.105
    { // 8.8.6-osm.105
      foreach (TrainsViewModel tvm in items) // 8.8.6-osm.105
      { // 8.8.6-osm.105
        if (tvm.Object == zug) // 8.8.6-osm.105
        { // 8.8.6-osm.105
          if (!tvm.IsSelected) // 8.8.6-osm.105
            tvm.IsSelected = true; // 8.8.6-osm.105
          return true; // 8.8.6-osm.105
        } // 8.8.6-osm.105
        if (ZugInBaumMarkieren(tvm.Children, zug)) // 8.8.6-osm.105
          return true; // 8.8.6-osm.105
      } // 8.8.6-osm.105
      return false; // 8.8.6-osm.105
    } // 8.8.6-osm.105

    //public void LoadDockLayout(string layouttype) // 8.8.6-osm.130
    //public void LoadDockLayout(string layouttype, bool programmstart = false) // 8.8.6-osm.130 // 8.8.6-osm.134
    public void LoadDockLayout(string layouttype, bool programmstart = false, List<string>? aktiveReiter = null) // 8.8.6-osm.134
    {
      LayoutZustand zustand = LayoutZustandMerken(); // 8.8.6-osm.105
      if (aktiveReiter != null) // Reiter von vor der Zugfahrt statt der des Infofensters // 8.8.6-osm.134
        zustand.AktiveReiter = new List<string>(aktiveReiter); // 8.8.6-osm.134
      if (programmstart) // 8.8.6-osm.130
        zustand.AktiveReiter.Clear(); // Reiterauswahl des XAML-Layouts nicht uebernehmen // 8.8.6-osm.130
      LayoutWirdGeladen = true; // 8.8.6-osm.105
      try // 8.8.6-osm.105
      { // 8.8.6-osm.105
        LoadDockLayoutIntern(layouttype); // 8.8.6-osm.105
        // nur beim Programmstart und nach der Zugfahrt - bei "Fahrplaene neu laden" bleibt der gerade aktive Reiter
        if (layouttype == AktuellesLayout && (programmstart || aktiveReiter != null)) // 8.8.7-osm.194
          InformationReiterLaden(LayoutDateiPfad(layouttype)); // 8.8.7-osm.194
      } // 8.8.6-osm.105
      finally // 8.8.6-osm.105
      { // 8.8.6-osm.105
        LayoutZustandWiederherstellen(zustand); // 8.8.6-osm.105
        if (programmstart) // 8.8.6-osm.132
          SuchformularReiterSicherstellen(); // nur beim Programmstart, nicht beim Layout fuer die Zugfahrt // 8.8.6-osm.132
        if (programmstart) // 8.8.6-osm.130
          StartReiterSetzen(); // 8.8.6-osm.130
      } // 8.8.6-osm.105
    } // 8.8.6-osm.105

    private void LoadDockLayoutIntern(string layouttype) // bisher LoadDockLayout // 8.8.6-osm.105
    {
      if (layouttype.StartsWith("Std_"))
      {
        LoadDockStandardLayout(layouttype);

      }
      else
      {
        //string filename = AvalonDockLayoutFilePath + "_" + layouttype + ".xml"; // 8.8.7-osm.190
        string filename = LayoutDateiPfad(layouttype); // 8.8.7-osm.190

        if (System.IO.File.Exists(filename))
        {
          //var serializer = new XmlLayoutSerializer(DataManager.Instance.main_window.DockManager); // 8.8.7-osm.215
          //serializer.UnresolvedContentHandling = AvalonDock.Core.UnresolvedContentHandling.Hide; // wie AvalonDock 4 // 8.8.6-osm.116 // 8.8.7-osm.215
          //DoppelteFensterUeberspringen(serializer); // 8.8.7-osm.190 // 8.8.7-osm.215
          //serializer.Deserialize(filename); // 8.8.7-osm.215
          bool gelesen = SichereDatei.Lies(filename, LocalizationManager.Translate("Fenster-Layout"), pfad => // 8.8.7-osm.215
          { // 8.8.7-osm.215
            var serializer = new XmlLayoutSerializer(DataManager.Instance.main_window.DockManager); // 8.8.7-osm.215
            serializer.UnresolvedContentHandling = AvalonDock.Core.UnresolvedContentHandling.Hide; // wie AvalonDock 4 // 8.8.6-osm.116 // 8.8.7-osm.215
            DoppelteFensterUeberspringen(serializer); // 8.8.7-osm.190 // 8.8.7-osm.215
            serializer.Deserialize(pfad); // 8.8.7-osm.215
            return true; // 8.8.7-osm.215
          }, out _); // 8.8.7-osm.215
          if (!gelesen) // 8.8.7-osm.215
          { // 8.8.7-osm.215
            LoadDockStandardLayout(layouttype == AktuellesLayout ? "Std_A" : "Std_" + layouttype); // 8.8.7-osm.215
            return; // 8.8.7-osm.215
          } // 8.8.7-osm.215
          HintergrundFensterAndocken(); // 8.8.7-osm.192
          FavoritenTitelSetzen(); // 8.8.5-osm.97
          ZusiMeterReiterSicherstellen(); // 8.8.6-osm.103
          //SuchformularReiterSicherstellen(); // 8.8.6-osm.130 // 8.8.6-osm.132
        }
        else
        {
          //LoadDockStandardLayout("Std_" + layouttype); // 8.8.7-osm.190
          if (layouttype == AktuellesLayout) // 8.8.7-osm.190
            _log.Info("Noch kein gespeichertes Fenster-Layout (" + filename + ") - Standardlayout wird geladen"); // 8.8.7-osm.190
          LoadDockStandardLayout(layouttype == AktuellesLayout ? "Std_A" : "Std_" + layouttype); // 8.8.7-osm.190
        }
      }
    }

    public void LoadDockStandardLayout(string layouttype)
    {
      layouttype = layouttype.Substring(4);
      string filename = AvalonDockLayoutStandardFilePath + "_" + layouttype + ".xml";
      if (System.IO.File.Exists(filename))
      {
        var serializer = new XmlLayoutSerializer(DataManager.Instance.main_window.DockManager);
        serializer.UnresolvedContentHandling = AvalonDock.Core.UnresolvedContentHandling.Hide; // wie AvalonDock 4 // 8.8.6-osm.116
        DoppelteFensterUeberspringen(serializer); // 8.8.7-osm.190
        serializer.Deserialize(filename);
        HintergrundFensterAndocken(); // 8.8.7-osm.192
        FavoritenTitelSetzen(); // 8.8.5-osm.97
        ZusiMeterReiterSicherstellen(); // 8.8.6-osm.103
        //SuchformularReiterSicherstellen(); // 8.8.6-osm.130 // 8.8.6-osm.132
      }
    }

    // 8.8.6-osm.130: Reiter "Suchformular" - die Standard-Layouts und daraus gespeicherte Layouts kennen ihn nicht
    // (er fiele beim Laden weg); dann wird er hinter "Fahrzeugsuche" eingehaengt. Das Steuerelement wird nicht neu erzeugt.
    public void SuchformularReiterSicherstellen() // 8.8.6-osm.130
    { // 8.8.6-osm.130
      try // 8.8.6-osm.130
      { // 8.8.6-osm.130
        MainWindow mw = DataManager.Instance.main_window; // 8.8.6-osm.130
        if (mw == null) return; // 8.8.6-osm.130
        var layout = mw.DockManager.Layout; // 8.8.6-osm.130
        var alle = AvalonDock.Layout.Extensions.Descendents(layout).OfType<AvalonDock.Layout.LayoutAnchorable>().ToList(); // 8.8.6-osm.130
        if (alle.Any(a => a.ContentId == "IdKIsuche")) // 8.8.6-osm.130
          return; // 8.8.6-osm.130
        AvalonDock.Layout.LayoutAnchorable sf = mw.KiSucheAnchorable; // 8.8.6-osm.130
        if (sf.Parent is AvalonDock.Layout.ILayoutContainer alterBehaelter) // 8.8.6-osm.130
          alterBehaelter.RemoveChild(sf); // 8.8.6-osm.130
        AvalonDock.Layout.LayoutAnchorable nachbar = alle.FirstOrDefault(a => a.ContentId == "IdFahrzeugsuche" && a.Parent is AvalonDock.Layout.LayoutAnchorablePane) // 8.8.6-osm.130
          ?? alle.FirstOrDefault(a => a.ContentId == "IdZugsuche" && a.Parent is AvalonDock.Layout.LayoutAnchorablePane) // 8.8.6-osm.130
          ?? alle.FirstOrDefault(a => a.ContentId == "IdFahrplanGruppen" && a.Parent is AvalonDock.Layout.LayoutAnchorablePane); // 8.8.6-osm.130
        if (nachbar?.Parent is AvalonDock.Layout.LayoutAnchorablePane nPane) // 8.8.6-osm.130
          nPane.Children.Insert(nPane.Children.IndexOf(nachbar) + 1, sf); // 8.8.6-osm.130
        else // 8.8.6-osm.130
        { // 8.8.6-osm.130
          var pane = AvalonDock.Layout.Extensions.Descendents(layout).OfType<AvalonDock.Layout.LayoutAnchorablePane>().FirstOrDefault(); // 8.8.6-osm.130
          if (pane == null) return; // 8.8.6-osm.130
          pane.Children.Add(sf); // 8.8.6-osm.130
        } // 8.8.6-osm.130
        _log.Info("Fenster-Layout ohne Reiter Suchformular - Reiter neben " + (nachbar?.Title ?? "erstem Bereich") + " eingefuegt"); // 8.8.6-osm.130
      } // 8.8.6-osm.130
      catch (Exception ex) // 8.8.6-osm.130
      { // 8.8.6-osm.130
        _log.Error("SuchformularReiterSicherstellen: " + ex.Message); // 8.8.6-osm.130
      } // 8.8.6-osm.130
    } // 8.8.6-osm.130

    // 8.8.5-osm.97: gespeicherte Layouts enthalten noch den Titel "Favorites" - der Titel kommt beim Laden aus der Layoutdatei
    private void FavoritenTitelSetzen() // 8.8.5-osm.97
    { // 8.8.5-osm.97
      try // 8.8.5-osm.97
      { // 8.8.5-osm.97
        var layout = DataManager.Instance.main_window.DockManager.Layout; // 8.8.5-osm.97
        foreach (var a in AvalonDock.Layout.Extensions.Descendents(layout).OfType<AvalonDock.Layout.LayoutAnchorable>().Where(a => a.ContentId == "IdFavorites")) // 8.8.5-osm.97
          a.Title = LocalizationManager.Translate("Favoriten"); // 8.8.5-osm.97
      } // 8.8.5-osm.97
      catch (Exception ex) // 8.8.5-osm.97
      { // 8.8.5-osm.97
        _log.Error("FavoritenTitelSetzen: " + ex.Message); // 8.8.5-osm.97
      } // 8.8.5-osm.97
    } // 8.8.5-osm.97

    // 8.8.6-osm.103: Reiter "ZusiMeter" - gespeicherte Layouts kennen ihn noch nicht (er fiele beim Laden weg);
    // dann wird er direkt hinter "Bildfahrplan" eingehaengt. Das Steuerelement wird nicht neu erzeugt.
    public void ZusiMeterReiterSicherstellen() // 8.8.6-osm.103
    { // 8.8.6-osm.103
      try // 8.8.6-osm.103
      { // 8.8.6-osm.103
        MainWindow mw = DataManager.Instance.main_window; // 8.8.6-osm.103
        if (mw == null) return; // 8.8.6-osm.103
        var layout = mw.DockManager.Layout; // 8.8.6-osm.103
        var alle = AvalonDock.Layout.Extensions.Descendents(layout).OfType<AvalonDock.Layout.LayoutAnchorable>().ToList(); // 8.8.6-osm.103
        AvalonDock.Layout.LayoutAnchorable zm = alle.FirstOrDefault(a => a.ContentId == "IdZusiMeter"); // 8.8.6-osm.103
        if (zm == null) // 8.8.6-osm.103
        { // 8.8.6-osm.103
          zm = mw.ZusiMeterAnchorable; // 8.8.6-osm.103
          if (zm.Parent is AvalonDock.Layout.ILayoutContainer alterBehaelter) // 8.8.6-osm.103
            alterBehaelter.RemoveChild(zm); // 8.8.6-osm.103
          if (zm.Content == null) // 8.8.6-osm.103
            zm.Content = mw.ZusiMeterControl; // 8.8.6-osm.103
          AvalonDock.Layout.LayoutAnchorable bfp = alle.FirstOrDefault(a => a.ContentId == "IdBildfahrplan"); // 8.8.6-osm.103
          AvalonDock.Layout.LayoutAnchorable info = alle.FirstOrDefault(a => a.ContentId == "IdInformation"); // 8.8.6-osm.103
          if (bfp?.Parent is AvalonDock.Layout.LayoutAnchorablePane bfpPane) // 8.8.6-osm.103
            bfpPane.Children.Insert(bfpPane.Children.IndexOf(bfp) + 1, zm); // 8.8.6-osm.103
          else if (info?.Parent is AvalonDock.Layout.LayoutAnchorablePane infoPane) // 8.8.6-osm.103
            infoPane.Children.Add(zm); // 8.8.6-osm.103
          else // 8.8.6-osm.103
          { // 8.8.6-osm.103
            var pane = AvalonDock.Layout.Extensions.Descendents(layout).OfType<AvalonDock.Layout.LayoutAnchorablePane>().FirstOrDefault(); // 8.8.6-osm.103
            if (pane != null) // 8.8.6-osm.103
              pane.Children.Add(zm); // 8.8.6-osm.103
          } // 8.8.6-osm.103
          _log.Info("Fenster-Layout ohne Reiter ZusiMeter - Reiter neben Bildfahrplan eingefuegt"); // 8.8.6-osm.103
        } // 8.8.6-osm.103
        else if (zm.Content == null) // 8.8.6-osm.103
        { // 8.8.6-osm.103
          // Layout enthaelt den Reiter, das Steuerelement wurde aber nicht zugeordnet // 8.8.6-osm.103
          if (mw.ZusiMeterAnchorable != zm && mw.ZusiMeterAnchorable.Content == mw.ZusiMeterControl) // 8.8.6-osm.103
            mw.ZusiMeterAnchorable.Content = null; // 8.8.6-osm.103
          zm.Content = mw.ZusiMeterControl; // 8.8.6-osm.103
        } // 8.8.6-osm.103
        //zm.Title = LocalizationManager.Translate("ZusiMeter"); // 8.8.6-osm.103 // 8.8.6-osm.126
        zm.Title = LocalizationManager.Translate("ZusiMeter Layout"); // 8.8.6-osm.126
        ZusiMeterAppReiterSicherstellen(mw, AvalonDock.Layout.Extensions.Descendents(layout).OfType<AvalonDock.Layout.LayoutAnchorable>().ToList()); // 8.8.6-osm.104
      } // 8.8.6-osm.103
      catch (Exception ex) // 8.8.6-osm.103
      { // 8.8.6-osm.103
        _log.Error("ZusiMeterReiterSicherstellen: " + ex.Message); // 8.8.6-osm.103
      } // 8.8.6-osm.103
    } // 8.8.6-osm.103

    // 8.8.6-osm.104: Reiter "ZusiMeterApp" - fehlt er im gespeicherten Layout, direkt hinter "ZusiMeter" einhaengen
    private void ZusiMeterAppReiterSicherstellen(MainWindow mw, List<AvalonDock.Layout.LayoutAnchorable> alle) // 8.8.6-osm.104
    { // 8.8.6-osm.104
      try // 8.8.6-osm.104
      { // 8.8.6-osm.104
        AvalonDock.Layout.LayoutAnchorable app = alle.FirstOrDefault(a => a.ContentId == "IdZusiMeterApp"); // 8.8.6-osm.104
        if (app == null) // 8.8.6-osm.104
        { // 8.8.6-osm.104
          app = mw.ZusiMeterAppAnchorable; // 8.8.6-osm.104
          if (app.Parent is AvalonDock.Layout.ILayoutContainer alterBehaelter) // 8.8.6-osm.104
            alterBehaelter.RemoveChild(app); // 8.8.6-osm.104
          if (app.Content == null) // 8.8.6-osm.104
            app.Content = mw.ZusiMeterAppControl; // 8.8.6-osm.104
          AvalonDock.Layout.LayoutAnchorable zm = AvalonDock.Layout.Extensions.Descendents(mw.DockManager.Layout).OfType<AvalonDock.Layout.LayoutAnchorable>().FirstOrDefault(a => a.ContentId == "IdZusiMeter"); // 8.8.6-osm.104
          if (zm?.Parent is AvalonDock.Layout.LayoutAnchorablePane zmPane) // 8.8.6-osm.104
            zmPane.Children.Insert(zmPane.Children.IndexOf(zm) + 1, app); // 8.8.6-osm.104
          else // 8.8.6-osm.104
          { // 8.8.6-osm.104
            var pane = AvalonDock.Layout.Extensions.Descendents(mw.DockManager.Layout).OfType<AvalonDock.Layout.LayoutAnchorablePane>().FirstOrDefault(); // 8.8.6-osm.104
            if (pane != null) // 8.8.6-osm.104
              pane.Children.Add(app); // 8.8.6-osm.104
          } // 8.8.6-osm.104
          _log.Info("Fenster-Layout ohne Reiter ZusiMeterApp - Reiter neben ZusiMeter eingefuegt"); // 8.8.6-osm.104
        } // 8.8.6-osm.104
        else if (app.Content == null) // 8.8.6-osm.104
        { // 8.8.6-osm.104
          if (mw.ZusiMeterAppAnchorable != app && mw.ZusiMeterAppAnchorable.Content == mw.ZusiMeterAppControl) // 8.8.6-osm.104
            mw.ZusiMeterAppAnchorable.Content = null; // 8.8.6-osm.104
          app.Content = mw.ZusiMeterAppControl; // 8.8.6-osm.104
        } // 8.8.6-osm.104
        app.Title = LocalizationManager.Translate("ZusiMeterApp"); // 8.8.6-osm.104
      } // 8.8.6-osm.104
      catch (Exception ex) // 8.8.6-osm.104
      { // 8.8.6-osm.104
        _log.Error("ZusiMeterAppReiterSicherstellen: " + ex.Message); // 8.8.6-osm.104
      } // 8.8.6-osm.104
    } // 8.8.6-osm.104

    public void LoadGeneralOptions()
    {
      _log.Debug("LoadGeneralOptions called with OptionsFilePath='" + OptionsFilePath + "'");
      if (string.IsNullOrEmpty(OptionsFilePath))
      {
        //OptionsFilePath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\ZusiStart\\config.json";
        OptionsFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), DataManager.localfoldername, "config.json");
      }

      if (System.IO.File.Exists(OptionsFilePath))
      {
        //var json = System.IO.File.ReadAllText(OptionsFilePath); // 8.8.7-osm.215
        //options = JsonSerializer.Deserialize<Options>(json); // 8.8.7-osm.215
        SichereDatei.Lies(OptionsFilePath, LocalizationManager.Translate("Optionen"), pfad => JsonSerializer.Deserialize<Options>(System.IO.File.ReadAllText(pfad)), out Options? gelesen); // 8.8.7-osm.215
        options = gelesen; // 8.8.7-osm.215
        if (options == null)
        {
          options = new Options();
        }
      }
      else
      {
        options = new Options();
      }
      main_window.SetCurrentTrainCat(options.CurrentTrainCat);

      // 8.8.4-osm.21: einmalige Migration - Deko-Zuege (und damit reine Deko-Fahrplaene) standardmaessig aus.
      // Wer sie danach wieder einschaltet, behaelt die Einstellung (Migration laeuft nur einmal).
      if (options.OptionenMigration < 1)
      {
        options.IsDecoTrainsAllowed = false;
        options.OptionenMigration = 1;
        _log.Info("Optionen migriert: Dekozuege standardmaessig ausgeblendet");
      }
      // 8.8.6-osm.131: "ZusiStart nicht verstecken" -> Verhalten bei Zugfahrt (bisher Layout B = nur Infofenster)
      if (options.OptionenMigration < 2) // 8.8.6-osm.131
      { // 8.8.6-osm.131
        options.ZugfahrtVerhalten = options.DonotHideZusiStart ? Options.ZugfahrtNurInfofenster : Options.ZugfahrtVerstecken; // 8.8.6-osm.131
        options.OptionenMigration = 2; // 8.8.6-osm.131
        _log.Info("Optionen migriert: Verhalten bei Zugfahrt = " + options.ZugfahrtVerhalten); // 8.8.6-osm.131
      } // 8.8.6-osm.131

      IsDecoTrainsAllowed = options.IsDecoTrainsAllowed;
      IsPersonTrainsAllowed = options.IsPersonTrainsAllowed;
      IsFreightTrainsAllowed = options.IsFreightTrainsAllowed;

      main_window.ZSKButtonVisibility = options.Show_ZSK ? Visibility.Visible : Visibility.Collapsed;
      main_window.ZDBButtonVisibility = options.Show_ZDB ? Visibility.Visible : Visibility.Collapsed;
      main_window.BfpButtonVisibility = options.Show_Bfpl ? Visibility.Visible : Visibility.Collapsed;

      //if (options.ZDB_Url == "https://www.zusidatenbank.de") // 8.8.7-osm.231
        //options.ZDB_Url = "http://zusidatenbank.de/?zusistart"; // 8.8.7-osm.231
      options.ZDB_Url = ZusiDatenbank.Umgestellt(options.ZDB_Url); // 8.8.7-osm.231

      if (options.RemoteZusi)
      {
        ((RoutedUICommand)MainWindow.StartTrainCommand).Text = LocalizationManager.Translate("Remote Zug monitoren");
        DataManager.Instance.main_window.BtnStartTrain.Content = ((RoutedUICommand)MainWindow.StartTrainCommand).Text;
      }
      else
      {
        ((RoutedUICommand)MainWindow.StartTrainCommand).Text = LocalizationManager.Translate("Ausgewählten Zug fahren");
        DataManager.Instance.main_window.BtnStartTrain.Content = ((RoutedUICommand)MainWindow.StartTrainCommand).Text;
      }
    }

    public void SaveGeneralOptions()
    {
      _log.Debug("SaveGeneralOptions called with OptionsFilePath='" + OptionsFilePath + "'");
      //optionsDlg_window.SaveOptions(programoptions: false); // 8.8.7-osm.221
      Properties.Settings.Default.Save(); // 8.8.7-osm.221

      if (options != null)
      {
        options.CurrentTrainCat = main_window.GetCurrentTrainCat();
        options.IsDecoTrainsAllowed = IsDecoTrainsAllowed;
        options.IsFreightTrainsAllowed = IsFreightTrainsAllowed;
        options.IsPersonTrainsAllowed = IsPersonTrainsAllowed;

        //var json = JsonSerializer.Serialize(options); // 8.8.7-osm.215
        //System.IO.File.WriteAllText(OptionsFilePath, json); // 8.8.7-osm.215
        try // 8.8.7-osm.215
        { // 8.8.7-osm.215
          var json = JsonSerializer.Serialize(options); // 8.8.7-osm.215
          SichereDatei.SchreibeText(OptionsFilePath, json); // 8.8.7-osm.215
        } // 8.8.7-osm.215
        catch (Exception ex) // 8.8.7-osm.215
        { // 8.8.7-osm.215
          Meldung.Zeige(LocalizationManager.Translate("Die Optionen konnten nicht gespeichert werden."), ex); // 8.8.7-osm.215
        } // 8.8.7-osm.215
      }
    }

    public void Loadfpn2zsk_link_json()
    {
      _log.Debug("Loadfpn2zsk_link_json called with Fpn2zsklinkFilePath='" + Fpn2zsklinkFilePath + "'");
      if (string.IsNullOrEmpty(Fpn2zsklinkFilePath))
      {
        Fpn2zsklinkFilePath = "ZusiStart_fpn2zsklink.json";
      }

      if (System.IO.File.Exists(Fpn2zsklinkFilePath))
      {
        string jsonString = System.IO.File.ReadAllText(Fpn2zsklinkFilePath);

        // Deserialize JSON string to Dictionary
        Fpn2zsklinkDictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonString);

        //Console.WriteLine($"Value of key1: {dataManager.Dictionary["key1"]}");
        //Console.WriteLine($"Value of key2: {dataManager.Dictionary["key2"]}");
        //Console.WriteLine($"Value of key3: {dataManager.Dictionary["key3"]}");
      }
    }

    public void Savefpn2zsk_link_json()
    {
      _log.Debug("Savefpn2zsk_link_json called with Fpn2zsklinkFilePath='" + Fpn2zsklinkFilePath + "'");
      if (options != null)
      {
        var json = JsonSerializer.Serialize(Fpn2zsklinkDictionary);
        System.IO.File.WriteAllText(Fpn2zsklinkFilePath, json);
      }
    }

    //---------------------------------------------------------------------
    public void ClearRecentTrains()
    {
      _log.Debug("ClearRecentTrains called");
      _recentTrains.Clear();
    }

    //---------------------------------------------------------------------
    public void SetFoundTimeTable(FoundTimeTable? value)
    {
      _log.Debug("SetFoundTimeTable called with value=" + (value != null ? value.TimeTable.Name : "null"));
      _foundTrains.Clear();
      if (value != null)
      {
        if (value.Trains == null)
        {
          if (value.Timetables != null)
          {
            foreach (var t in value.Timetables.FirstOrDefault().Trains)
            {
              if (t.Train != null)
              {
                value.Trains.Add(t.Train);
              }
            }
          }
        }
        if (value.Trains != null)
        {
          foreach (TrainsViewModel tvm in TrainsViewModel.BuildViewModel(value.Trains).Children)
          {
            _foundTrains.Add(tvm);
          }
        }
      }
    }

    //---------------------------------------------------------------------
    public TimeTable GetTimeTableOfTrain(Zug zug)
    {
      return _allTimeTables.FirstOrDefault(tt => tt.ID == zug.BelongsToTimeTable);
    }

    //---------------------------------------------------------------------
    public TimeTable GetTimeTableOfFpnName(string fpnname)
    {
      return _allTimeTables.FirstOrDefault(tt => tt.FindParent<TimeTableFile>().Filename.Contains(fpnname));
    }

    public static bool IsValidName(string name)
    {
      if (!string.IsNullOrEmpty(name))
      {
        //string s = name.ToLower();
        //if (s.StartsWith("- zbf") ||
        //    s.StartsWith("- zf") ||
        //    s.StartsWith("- kein ") ||
        //    s.StartsWith("sbk") ||
        //    s.StartsWith("va") ||
        //    s.StartsWith("ve") ||
        //    s.StartsWith("abzw") ||
        //    s.StartsWith("esig") ||
        //    s.StartsWith("asig") ||
        //    s.StartsWith("avsig") ||
        //    s.StartsWith("bksig") ||
        //    s.StartsWith("zsig") ||
        //    s.StartsWith("zvsig") ||
        //    s.StartsWith("bü") ||
        //    s.StartsWith("üs") ||
        //    s.StartsWith("lzb") ||
        //    s.StartsWith("- eingl") ||
        //    s.StartsWith("betriebs") ||
        //    s.StartsWith("strende") ||
        //    s.StartsWith("streckenende") ||
        //    s.StartsWith("ende") ||
        //    s.StartsWith("ri.") ||
        //    s.StartsWith("von ") ||
        //    s.StartsWith("nach ") ||
        //    s.StartsWith("aufgl"))
        //{
        //  return false;
        //}

        return true;
      }

      return false;
    }

    //---------------------------------------------------------------------
    public bool SearchBetriebsstelleTrain(string number)
    {
      _log.Debug("SearchBetriebsstelleTrain called with number='" + number + "'");
      List<TimeTable> foundTimeTables = new();


      foundTimeTables.Clear();
      CurrentTrain = null;
      CurrentTrainItem = null;



      //FoundTimeTableViewModel vm = null; // 8.8.6-osm.168

      string n = number.Replace(" ", "").Trim().ToLower();
      var trains = _allTrains.Where(z =>
      {
        //return z.FahrplanEintraege.Any(f => f.Bestrst != null && string.Compare(n, f.Bestrst.Replace(" ", "").Trim(), true) == 0);
        return z.FahrplanEintraege.Any(f => f.Bestrst != null && DataManager.IsValidName(f.Bestrst) && f.Bestrst.Replace(" ", "").Trim().Contains(n, StringComparison.OrdinalIgnoreCase));
      })
      .GroupBy(g => g.BelongsToTimeTable)
      .Select(g => new FoundTimeTable()
      {
        TimeTable = _allTimeTables.First(tt => tt.ID == g.Key),
        Trains = g.ToList()
      });


      foreach (var m in trains)
      {
        foundTimeTables.Add(m.TimeTable);
      }

      //vm = FoundTimeTableViewModel.BuildViewModel(trains);
      //vm.Children.ForEach(c => _foundTimeTables.Add(c));

      UpdateTimeTableRelations(foundTimeTables, 0);

      return foundTimeTables.Count > 0;
    }


    //---------------------------------------------------------------------
    public bool SearchTrain(string number)
    {
      _log.Debug("SearchTrain called with number='" + number + "'");
      _foundTimeTables.Clear();
      CurrentTrain = null;
      CurrentTrainItem = null;

      FoundTimeTableViewModel vm = null;



      //bool show_decotrains = true; // IsDecoTrainsAllowed; // 8.8.6-osm.168

      if (number.StartsWith("BR") && number.Length > 3) // Suche nach Baureihe
      {
        number = number.Substring(2);

        string n = number.Replace(" ", "").Trim(); //.ToLower();
        var trains = _allTrains.Where(z =>
        {
          return (z.Fahrzeuge.ContainsVehicle(n));
        })
        .GroupBy(g => g.BelongsToTimeTable)
        .Select(g => new FoundTimeTable()
        {
          TimeTable = _allTimeTables.First(tt => tt.ID == g.Key),
          Trains = g.ToList()
        });


        vm = FoundTimeTableViewModel.BuildViewModel(trains);
        vm.Children.ForEach(c => _foundTimeTables.Add(c));

        if (vm.Children.Count == 1)
        {
          if (vm.Children[0].Children.Count == 1)
          {
            FoundTimeTableViewModel sttvm = vm.Children[0].Children[0];
            FoundTimeTable tt = sttvm.Object;
            if (tt.Trains.Count == 1)
            {
              sttvm.IsSelected = true;
              SetFoundTimeTable(tt);
              CurrentTrain = tt.Trains[0];
            }
          }
        }
      }
      else
      {

        if (vm == null || vm.Children.Count == 0)  // suche Zugnummer
        {
          string n = number.Replace(" ", "").Trim().ToLower();
          var trains = _allTrains.Where(z =>
          {
            //return (string.Compare(n, (z.Nummer).Replace(" ", "").Trim(), true) == 0 ||
            //          string.Compare(n, (z.Gattung + z.Nummer).Replace(" ", "").Trim(), true) == 0 ||
            //          string.Compare(n, (z.Gattung).Replace(" ", "").Trim(), true) == 0
            //          );
            return (string.Equals(n, (z.Nummer).Replace(" ", "").Trim(), StringComparison.OrdinalIgnoreCase) ||
                      string.Equals(n, (z.Gattung + z.Nummer).Replace(" ", "").Trim(), StringComparison.OrdinalIgnoreCase) ||
                      string.Equals(n, (z.Gattung).Replace(" ", "").Trim(), StringComparison.OrdinalIgnoreCase)
                      );
            //return (
            //          (z.Gattung + z.Nummer).Replace(" ", "").Trim().Contains(n, StringComparison.OrdinalIgnoreCase)
            //          );
          })
          .GroupBy(g => g.BelongsToTimeTable)
          .Select(g => new FoundTimeTable()
          {
            TimeTable = _allTimeTables.First(tt => tt.ID == g.Key),
            Trains = g.ToList()
          });


          vm = FoundTimeTableViewModel.BuildViewModel(trains);
          vm.Children.ForEach(c => _foundTimeTables.Add(c));

          if (vm.Children.Count == 1)
          {
            if (vm.Children[0].Children.Count == 1)
            {
              FoundTimeTableViewModel sttvm = vm.Children[0].Children[0];
              FoundTimeTable tt = sttvm.Object;
              if (tt.Trains.Count == 1)
              {
                sttvm.IsSelected = true;
                SetFoundTimeTable(tt);
                CurrentTrain = tt.Trains[0];
              }
            }
          }
        }

        if (vm == null || vm.Children.Count == 0) // Keine Zugnummer gefunden, dann suche Betriebsstelle
        {

          string n = number.Replace(" ", "").Trim().ToLower();
          var trains = _allTrains.Where(z =>
          {
            //return z.FahrplanEintraege.Any(f => f.Bestrst != null && string.Compare(n, f.Bestrst.Replace(" ", "").Trim(), true) == 0);
            return z.FahrplanEintraege.Any(f => f.Bestrst != null && DataManager.IsValidName(f.Bestrst) && f.Bestrst.Replace(" ", "").Trim().Contains(n, StringComparison.OrdinalIgnoreCase));
          })
          .GroupBy(g => g.BelongsToTimeTable)
          .Select(g => new FoundTimeTable()
          {
            TimeTable = _allTimeTables.First(tt => tt.ID == g.Key),
            Trains = g.ToList()
          });

          vm = FoundTimeTableViewModel.BuildViewModel(trains);
          vm.Children.ForEach(c => _foundTimeTables.Add(c));

          if (vm.Children.Count == 1)
          {
            if (vm.Children[0].Children.Count == 1)
            {
              FoundTimeTableViewModel sttvm = vm.Children[0].Children[0];
              FoundTimeTable tt = sttvm.Object;
              if (tt.Trains.Count == 1)
              {
                sttvm.IsSelected = true;
                SetFoundTimeTable(tt);
                CurrentTrain = tt.Trains[0];
              }
            }
          }

        }

        if (vm == null || vm.Children.Count == 0) // Keine Zugnummer/Bestriebsstelle gefunden, dann suche Modulnamen
        {
          string n = number.Replace(" ", "_").Trim().ToLower();
          if (n.EndsWith(".st3")) // search for module
          {
            n = n.Replace(".st3", "");
            var timetables = _allTimeTables.Where(z =>
            {
              return z.StrModules.Any(f => f.Datei != null && f.Datei.Dateiname.Replace(" ", "").Trim().Contains(n, StringComparison.OrdinalIgnoreCase));
            });

            var timetableIds = timetables.Select(t => t.ID).ToList();

            var trains = _allTrains.Where(t => timetableIds.Contains(t.BelongsToTimeTable)).ToList()
              .GroupBy(g => g.BelongsToTimeTable)
              .Select(g => new FoundTimeTable()
              {
                TimeTable = _allTimeTables.First(tt => tt.ID == g.Key),
                Trains = g.ToList()
              });

            vm = FoundTimeTableViewModel.BuildViewModel(trains);
            vm.Children.ForEach(c => _foundTimeTables.Add(c));
          }
        }
      }


      if (_foundTimeTables.Count == 0)
      {
        SetFoundTimeTable(null);
      }

      if (_foundTimeTables.Count > 0)
      {
        SearchResultTitle = number;
      }

      return _foundTimeTables.Count > 0;
    }

    public void UpdateFoundTimetables(IEnumerable<ZusiStart.Data.FoundTimeTable>? trains)
    {
      FoundTimeTableViewModel vm = null;
      
      _foundTimeTables.Clear();
      vm = FoundTimeTableViewModel.BuildViewModel(trains);
      vm.Children.ForEach(c => _foundTimeTables.Add(c));

      if (vm.Children.Count == 1)
      {
        if (vm.Children[0].Children.Count == 1)
        {
          FoundTimeTableViewModel sttvm = vm.Children[0].Children[0];
          FoundTimeTable tt = sttvm.Object;
          if (tt.Trains.Count == 1)
          {
            sttvm.IsSelected = true;
            SetFoundTimeTable(tt);
            CurrentTrain = tt.Trains[0];
          }
        }
      }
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

      object sender = null;
      EventArgs e = null;
      main_window.DataManager_RefreshFilter(sender, e);

      //setgroupboxcolor("ExpFpl", "GrpFpl", System.Windows.Media.Brushes.Red, newtitle: DataManager.SearchTrainValue);
    }

    //---------------------------------------------------------------------
    private void Dispose(bool disposing)
    {
      _log.Debug("Dispose called with disposing=" + disposing);
      if (disposing)
      {
        Disposable.Dispose(ref _queueFinished);
        Disposable.Dispose(ref _waitTimeTables);
        Disposable.Dispose(ref _waitVehicleData);
        Disposable.Dispose(ref _waitVehicleFilter);

        __instance = null;
      }
    }

    /**************************/
    /* Search with KI support */
    /**************************/

    public class DataRoot
    {
      public List<FahrplanData> Fahrplaene { get; set; } = new();
      //public List<StreckenData> Strecken { get; set; } = new();
      //public List<FahrzeugData> Fahrzeuge { get; set; } = new();
    }

    public class FahrplanData
    {
      public string FahrplanName { get; set; }
      public string FahrplanDatei { get; set; }
      public List<ZugData> Zuege { get; set; } = new();
    }

    public class ZugData
    {
      public string Name { get; set; }
      public string Id { get; set; }
      public string FahrzeugDatei { get; set; }
      public List<string> Strecke { get; set; } = new();
    }

    public class StreckenData
    {
      public string StreckenName { get; set; }
      public string StreckenDatei { get; set; }
      public List<BetriebsstelleData> Betriebsstellen { get; set; } = new();
    }

    public class BetriebsstelleData
    {
      public string Name { get; set; }
      public double Km { get; set; }
      public string Stellwerk { get; set; }
    }

    public class FahrzeugData
    {
      public string FahrzeugDatei { get; set; }
      public string Baureihe { get; set; }
      public string Typ { get; set; }
      public int Vmax { get; set; }
      public int LeistungKW { get; set; }
      public string Bremse { get; set; }
    }

    public class KIRequest
    {
      public string Query { get; set; }
    }

    public class StellwerkInfo
    {
      public string Name { get; set; }
      public string Typ { get; set; }
    }


    public class Zusatzinfo
    {
      public List<StellwerkInfo> Stellwerke { get; set; } = new();
    }


    //public class KIResult
    //{
    //  public string Fahrplan_Name { get; set; }
    //  public string Fahrplan_Datei { get; set; }
    //  public string Zug_Name { get; set; }
    //  public string Zug_Id { get; set; }
    //  public string Fahrzeug_Baureihe { get; set; }
    //  public string? Fahrzeug_Datei { get; set; }
    //  public List<string> Strecke { get; set; } = new();
    //  public Zusatzinfo Zusatzinfo { get; set; } = new();
    //}


    public class KIResponse
    {
      public string Query { get; set; }
      public List<KIResult> Results { get; set; } = new();
      public string Summary { get; set; }
    }



    //public static FahrplanData ExtractFahrplan(string dateiPfad)
    //{
    //  var doc = XDocument.Load(dateiPfad);

    //  var fp = new FahrplanData
    //  {
    //    FahrplanName = Path.GetFileNameWithoutExtension(dateiPfad),
    //    FahrplanDatei = dateiPfad
    //  };

    //  foreach (var zugElem in doc.Descendants("Zug"))
    //  {
    //    var zug = new ZugData
    //    {
    //      Name = (string)zugElem.Attribute("Name"),
    //      Id = (string)zugElem.Attribute("ID"),
    //      FahrzeugDatei = (string)zugElem.Element("Fahrzeug")?.Attribute("Datei")
    //    };

    //    foreach (var bst in zugElem.Descendants("Betriebsstelle"))
    //    {
    //      var name = (string)bst.Attribute("Name");
    //      if (!string.IsNullOrEmpty(name))
    //        zug.Strecke.Add(name);
    //    }

    //    fp.Zuege.Add(zug);
    //  }

    //  return fp;
    //}

    public static StreckenData ExtractStrecke(string dateiPfad)
    {
      var doc = XDocument.Load(dateiPfad);

      var strecke = new StreckenData
      {
        StreckenName = Path.GetFileNameWithoutExtension(dateiPfad),
        StreckenDatei = dateiPfad
      };

      foreach (var bst in doc.Descendants("Betriebsstelle"))
      {
        strecke.Betriebsstellen.Add(new BetriebsstelleData
        {
          Name = (string)bst.Attribute("Name"),
          Km = double.TryParse((string)bst.Attribute("Km"), out var km) ? km : 0.0,
          Stellwerk = (string)bst.Attribute("Stellwerk")
        });
      }

      return strecke;
    }

    public static FahrzeugData ExtractFahrzeug(string dateiPfad)
    {
      var doc = XDocument.Load(dateiPfad);

      return new FahrzeugData
      {
        FahrzeugDatei = dateiPfad,
        Baureihe = (string)doc.Root.Attribute("Name"),
        Typ = (string)doc.Root.Attribute("Typ"),
        Vmax = int.TryParse((string)doc.Root.Attribute("Vmax"), out var vmax) ? vmax : 0,
        LeistungKW = int.TryParse((string)doc.Root.Attribute("Leistung"), out var kw) ? kw : 0,
        Bremse = (string)doc.Root.Attribute("Bremse")
      };
    }

    public static void BuildDataJson(string zusiRoot, string outputFile)
    {
      var data = new DataRoot();

      // Fahrpläne
      //foreach (var file in Directory.GetFiles(zusiRoot, "*.fpn", SearchOption.AllDirectories))
      //{
      //  data.Fahrplaene.Add(ExtractFahrplan(file));
      //}

      foreach (var timetable in DataManager.Instance._allTimeTables)
      {
        try
        {
          var fp = new FahrplanData
          {
            FahrplanName = timetable.Name,
            FahrplanDatei = timetable.FindParent<TimeTableFile>().Filename
          };
          foreach (var zug in timetable.Trains)
          {
            Zug train = zug.Train;

            if (train == null)
            {

              _log.Warn($"Train is null in timetable {timetable.Name}");
              continue;
            }

            var zugData = new ZugData
            {
              Name = train.Gattung + train.Nummer,
              Id = train.Nummer,
              //FahrzeugDatei = train.Fahrzeuge.Datei?.Dateiname
            };
            foreach (var bst in train.FahrplanEintraege)
            {
              if (!string.IsNullOrEmpty(bst.Bestrst))
                zugData.Strecke.Add(bst.Bestrst);
            }
            fp.Zuege.Add(zugData);
          }
          data.Fahrplaene.Add(fp);
        }
        catch (Exception ex)
        {
          _log.Error("Error while building FahrplanData: " + ex.ToString());
        }
      }


      //// Strecken
      //foreach (var file in Directory.GetFiles(zusiRoot, "*.ls3", SearchOption.AllDirectories))
      //{
      //  data.Strecken.Add(ExtractStrecke(file));
      //}
      //foreach (var file in Directory.GetFiles(zusiRoot, "*.str", SearchOption.AllDirectories))
      //{
      //  data.Strecken.Add(ExtractStrecke(file));
      //}

      //// Fahrzeuge
      //foreach (var file in Directory.GetFiles(zusiRoot, "*.fzp", SearchOption.AllDirectories))
      //{
      //  data.Fahrzeuge.Add(ExtractFahrzeug(file));
      //}

      // JSON schreiben
      var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
      System.IO.File.WriteAllText(outputFile, json);
    }

    public static void AnalyseZusiData4KI()
    {
      try
      {
        string zusiRoot = @"C:\Zusi3\KI";
        string KIDataFile = @"C:\Zusi3\KI\ZusiData4KI.json";
        BuildDataJson(zusiRoot, KIDataFile);
      }
      catch (Exception ex)
      {
        _log.Error("Error in AnalyseZusiData4KI: " + ex.ToString());
      }
    }

    private string BuildPrompt(string userQuery, string dataJson)
    {
      return $@"
Du bist eine Offline-KI für ZusiStart.
Du bekommst eine JSON-Datenbasis mit Fahrplänen, Strecken und Fahrzeugen.
Analysiere die Daten vollständig.
Beantworte die Nutzerfrage ausschließlich basierend auf diesen Daten.

Nutzerfrage:
{userQuery}

Datenbasis:
{dataJson}

Gib IMMER eine JSON-Antwort im Format:

{{
  ""query"": ""..."",
  ""results"": [...],
  ""summary"": ""...""
}}

Die results enthalten alle relevanten Treffer mit Quellenangaben.
Die summary ist kurz und präzise.
Keine Erklärungen außerhalb des JSON.
";

    }

    public class OllamaResponse
    {
      public string model { get; set; }
      public string created_at { get; set; }
      public string response { get; set; }
      public bool done { get; set; }
    }


    private KIResponse ParseLlmResponse(string llmOutput)
    {
      //int start = llmOutput.IndexOf("{");
      //int end = llmOutput.LastIndexOf("}");
      //string json = llmOutput.Substring(start, end - start + 1);
      //var kiResponse = JsonSerializer.Deserialize<KIResponse>(json);
      // 1. Ollama-Response parsen
      var ollama = JsonSerializer.Deserialize<OllamaResponse>(llmOutput);

      // 2. Der eigentliche KI-JSON-Block steckt HIER:
      string json = ollama.response;

      // 3. Jetzt erst KIResponse parsen
      var kiResponse = JsonSerializer.Deserialize<KIResponse>(json);
      return kiResponse;

    }

    public async System.Threading.Tasks.Task OnRequestReceived()
    {
      await ProcessKiRequest();
    }

    public async System.Threading.Tasks.Task ProcessKiRequest()
    {
      string KIDataFile = @"C:\Zusi3\KI\ZusiData4KI.json";
      string dataJson = System.IO.File.ReadAllText(KIDataFile);

      //string reqJson = System.IO.File.ReadAllText(@"C:\Zusi3\KI/request.json");
      //var req = JsonSerializer.Deserialize<KIRequest>(reqJson);

      KIRequest req = new KIRequest { Query = "Ich suche einen Zug, der nach Recklinghausen Hbf fährt" };

      string prompt = BuildPrompt(req.Query, dataJson);

      string llmOutput = await CallLlmAsync(prompt);

      var response = ParseLlmResponse(llmOutput);

      System.IO.File.WriteAllText(@"C:\Zusi3\KI/response.json",
          JsonSerializer.Serialize(response, new JsonSerializerOptions { WriteIndented = true }));
    }

    private async Task<string> CallLlmAsync(string prompt)
    {
      using var client = new HttpClient();

      var request = new
      {
        model = "llama3:8b",
        prompt = prompt,
        stream = false
      };

      var response = await client.PostAsync(
          "http://localhost:11434/api/generate",
          new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json")
      );

      return await response.Content.ReadAsStringAsync();
    }

    public class OllamaTool
    {
      public string name { get; set; }
      public string description { get; set; }
      public object parameters { get; set; }
    }

    public class ZusiToolResult
    {
      public string Query { get; set; }

      // Liste der Treffer (Züge, Fahrzeuge, etc.)
      public List<KIResult> Results { get; set; } = new();

      // Zusammenfassung für die KI
      public string Summary { get; set; }
    }

    public class KIResult
    {
      public string Fahrplan_Name { get; set; }
      public string Fahrplan_Datei { get; set; }

      public string Zug_Name { get; set; }
      public string Zug_Id { get; set; }

      public string Fahrzeug_Baureihe { get; set; }
      public string Fahrzeug_Datei { get; set; }

      public List<string> Strecke { get; set; } = new();
    }

    /// <summary>8.8.4-osm.38: true im Hintergrund-Thread der Live-Trefferzahl, damit das Protokoll nicht bei jedem Tastendruck waechst.</summary>
    [ThreadStatic] public static bool KiProtokollStumm;

    /// <summary>8.8.4-osm.38: KI-Engine (enthaelt auch die lokale Suche, wird vom Suchformular benutzt).</summary>
    public ZusiLocalKiEngine KiEngine => _ki ??= new ZusiLocalKiEngine();

    public void AddKIResultMessage(string message)
    {
      if (KiProtokollStumm) // 8.8.4-osm.38
        return;
      Application.Current.Dispatcher.InvokeAsync(() =>
      {
        main_window.tbxKIResult.AppendText("\n" + message);
        main_window.tbxKIResult.ScrollToEnd();
        _log.Debug("AddKIResultMessage: " + message);
      });
    }

    /******************************************
     * 8.8.4-osm.38: ZeigeSuchergebnis
     * Zeigt die gefundenen Zuege (IDs) in Fahrplan- und Zugliste an, wie die KI-Suche.
     * Muss im UI-Thread aufgerufen werden.
     * *************************************/
    public void ZeigeSuchergebnis(HashSet<ulong> ids)
    {
      FoundTimeTableIds = ids;
      var trains = _allTrains
          .Where(z => ids.Contains(z.ID))
          .GroupBy(z => z.BelongsToTimeTable)
          .Select(g => new { TimeTable = _allTimeTables.FirstOrDefault(tt => tt.ID == g.Key), Trains = g.ToList() })
          .Where(x => x.TimeTable != null)
          .Select(x => new FoundTimeTable() { TimeTable = x.TimeTable, Trains = x.Trains })
          .ToList();
      UpdateFoundTimetables(trains);
      SearchTrainValue = null;
    }

    /******************************************
     * 8.8.4-osm.38: HoleBaureihen
     * Alle Baureihen (BR) der geladenen Fahrzeugdaten, fuer die Auswahlliste im Suchformular.
     * Leer, solange die Fahrzeugdaten noch nicht geladen sind. Im UI-Thread aufrufen.
     * *************************************/
    public List<string> HoleBaureihen()
    {
      if (!AllVehicles_loaded)
        return new List<string>();
      var gruppen = _allVehicles.ToList();
      return gruppen
          .SelectMany(g => g.AllVariants ?? Enumerable.Empty<FahrzeugVariante>())
          .Select(v => v?.BR)
          .Where(br => !string.IsNullOrWhiteSpace(br))
          .Select(br => br.Trim())
          .Distinct(StringComparer.OrdinalIgnoreCase)
          .OrderBy(br => br, StringComparer.CurrentCultureIgnoreCase)
          .ToList();
    }

    /******************************************
     * 8.8.4-osm.13: ZeigeZuegeUeberBetriebsstelle
     * Zeigt in der Zugliste alle Zuege, deren Fahrplan diese Betriebsstelle enthaelt.
     * Nutzt dieselbe lokale Suche wie die KI-Suche ("ueber"), ohne Ollama.
     * *************************************/
    public void ZeigeZuegeUeberBetriebsstelle(string betriebsstelle)
    {
      if (string.IsNullOrWhiteSpace(betriebsstelle))
        return;
      try
      {
        if (_allTrains.IsEmpty)
        {
          MessageBox.Show("Die Zugdaten sind noch nicht geladen. Bitte später erneut versuchen.", "Züge über " + betriebsstelle);
          return;
        }

        _ki ??= new ZusiLocalKiEngine();
        HashSet<ulong> ids = _ki.FindZuegeUeberStationen2(new[] { betriebsstelle });
        _log.Debug($"ZeigeZuegeUeberBetriebsstelle('{betriebsstelle}'): {ids.Count} Züge");

        if (ids.Count == 0)
        {
          MessageBox.Show($"Es wurden keine Züge gefunden, die \"{betriebsstelle}\" durchfahren.", "Züge über " + betriebsstelle);
          return;
        }

        // Anzeige wie bei der KI-Suche (ProcessQuestionAsync2)
        FoundTimeTableIds = ids;
        var trains = _allTrains
            .Where(z => ids.Contains(z.ID))
            .GroupBy(z => z.BelongsToTimeTable)
            .Select(g => new { TimeTable = _allTimeTables.FirstOrDefault(tt => tt.ID == g.Key), Trains = g.ToList() })
            .Where(x => x.TimeTable != null)
            .Select(x => new FoundTimeTable() { TimeTable = x.TimeTable, Trains = x.Trains })
            .ToList();

        UpdateFoundTimetables(trains);
        SearchTrainValue = null;
      }
      catch (Exception ex)
      {
        _log.Error("ZeigeZuegeUeberBetriebsstelle: " + ex);
        MessageBox.Show("Fehler bei der Suche: " + ex.Message, "Züge über " + betriebsstelle);
      }
    }

    public async void OnSearchKI(object sender, ExecutedRoutedEventArgs e)
    {
      try
      {
        //main_window.tbxKIResult.Text = "...Suche gestartet..."; // 8.8.4-osm.35: erst nach der Pruefung

        string question = main_window.tbxKISearchText.Text;

        if (string.IsNullOrWhiteSpace(question))
        {
          MessageBox.Show("Bitte eine Frage eingeben.");
          return;
        }

        // 8.8.4-osm.35: vor der Suche pruefen, ob Ollama laeuft und das Modell vorhanden ist
        main_window.KiSucheLaeuft = true;
        CommandManager.InvalidateRequerySuggested();
        var ollama = await main_window.PruefeOllamaAsync();
        if (ollama.Zustand != ZusiStart.KI.OllamaZustand.Bereit)
        {
          string grund = ollama.Zustand == ZusiStart.KI.OllamaZustand.ModellFehlt
              ? "Ollama läuft, aber das Sprachmodell " + ZusiStart.KI.OllamaPruefung.Modell + " ist nicht vorhanden."
              : "Ollama wurde nicht gefunden. Es ist nicht installiert oder nicht gestartet.";
          main_window.tbxKIResult.Text = grund;
          var antwort = MessageBox.Show(grund + "\n\nFür die KI-Suche wird Ollama benötigt. Soll die Anleitung zur Installation angezeigt werden?",
              "KI-Zugsuche", MessageBoxButton.YesNo, MessageBoxImage.Information);
          if (antwort == MessageBoxResult.Yes)
            main_window.ZeigeOllamaHilfe();
          return;
        }

        //main_window.tbxKIResult.Text = "...Suche gestartet..."; // 8.8.4-osm.35 / osm.38
        main_window.tbxKIResult.Text = "... KI wertet den Satz aus ..."; // 8.8.4-osm.38
        _ki ??= new ZusiLocalKiEngine(); // 8.8.4-osm.35

        // KI starten
        //var answer = await System.Threading.Tasks.Task.Run(() => _ki.ProcessQuestionAsync(question));

        //var answer = await System.Threading.Tasks.Task.Run(() => _ki.ProcessQuestionAsync2(question)); // 8.8.4-osm.38

        // Antwort anzeigen
        //main_window.tbxKIResult.Text = answer;
        //AddKIResultMessage("\n\n****************\n"+answer); // 8.8.4-osm.38

        // 8.8.4-osm.38: die KI erzeugt nur die Suchbedingungen; sie werden ins Formular uebernommen,
        //   der Anwender prueft sie und startet die Suche selbst mit "Suchen".
        var ki = _ki;
        var analyse = await System.Threading.Tasks.Task.Run(() => ki.AnalyzeQuestionAsync(question));
        main_window.ZsFuelleAusKi(analyse);
      }
      catch (Exception ex)
      {
        MessageBox.Show("Fehler bei der KI-Abfrage: " + ex.Message);
      }
      finally
      {
        // 8.8.4-osm.35: Button wieder freigeben
        main_window.KiSucheLaeuft = false;
        CommandManager.InvalidateRequerySuggested();
      }
    }




    //---------------------------------------------------------------------
    private static void OnFrictionPresetChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
      (d as DataManager)?.OnFrictionPresetChanged((FrictionPreset)e.NewValue);
    }

    //---------------------------------------------------------------------
    private void OnFrictionPresetChanged(FrictionPreset value)
    {
      _log.Debug("OnFrictionPresetChanged called with value=" + value);
      ZusiSettings.SetFrictionPreset(value);
    }

    //---------------------------------------------------------------------
    private static void OnIsDecoTrainsAllowedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
      (d as DataManager)?.OnIsDecoTrainsAllowedChanged(/*(bool)e.NewValue*/);
    }

    //---------------------------------------------------------------------
    private void OnIsDecoTrainsAllowedChanged(/*bool value*/)
    {
      DecoTrainsAllowed?.Invoke(this, EventArgs.Empty);
    }

    //---------------------------------------------------------------------
    private static void OnIsTrainListExpandedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
      (d as DataManager)?.OnIsTrainListExpandedChanged((bool)e.NewValue);
    }

    //---------------------------------------------------------------------
    private void OnIsTrainListExpandedChanged(bool value)
    {
      ToggleExpansion(DataManager.Instance.TimeTableTrains, value);
      TrainListExpanded?.Invoke(this, EventArgs.Empty);
    }

    private void ToggleExpansion(IEnumerable<TrainsViewModel> items, bool expand)
    {
      foreach (var item in items)
      {
        item.IsExpanded = expand;
        ToggleExpansion(item.Children, expand);
      }
    }

    //---------------------------------------------------------------------
    private static void OnAllVehicles_loadedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
      (d as DataManager)?.OnAllVehicles_loadedChanged(/*(bool)e.NewValue*/);
    }

    //---------------------------------------------------------------------
    private void OnAllVehicles_loadedChanged(/*bool value*/)
    {
      AllVehicles_loaded_eh?.Invoke(this, EventArgs.Empty);
    }

    //---------------------------------------------------------------------
    private static void OnSelectedTimeTableChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
      DataManager dm = d as DataManager;
      dm?.OnSelectedTimeTableChanged((TimeTableRelation)e.NewValue);
    }

    //---------------------------------------------------------------------
    public void OnSelectedTimeTableChanged(TimeTableRelation value)
    {
      _log.Debug("OnSelectedTimeTableChanged called with value=" + (value != null ? value.TimeTable.Name : "null"));
      _timeTableTrains.Clear();
      SearchTrainValue = null;

      //_allTimeTableTrains.Clear();
      if (value != null)
      {
        foreach (TrainsViewModel tvm in TrainsViewModel.BuildViewModel(value.TimeTable).Children)
        {
          _timeTableTrains.Add(tvm);
        }

        if (value.TimeTable != null && (value.TimeTable.Name.Contains("Augsburg")))
        {
          DataManager.Instance.main_window.add_oeril_sk_tab();
        }
        else
        {
          DataManager.Instance.main_window.remove_oeril_sk_tab();
        }

        //foreach (var g in AllTrains
        //       .Where(z => z.BelongsToTimeTable == value.TimeTable.ID))
        //{
        //  _allTimeTableTrains.Add(g);
        //}
      }
      // check for isexpandedall
      OnIsTrainListExpandedChanged(IsTrainListExpanded);
      SelectedTimeTableChanged?.Invoke(this, EventArgs.Empty);
    }

    //---------------------------------------------------------------------
    private static void OnSelectedLaNumberChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
      //_log.Debug("OnSelectedLaNumberChanged called with new value=" + (e.NewValue != null ? ((TimeTableRelation)e.NewValue).TimeTable.Name : "null")); // 8.8.7-osm.229
      _log.Debug("OnSelectedLaNumberChanged called with new value=" + (e.NewValue as string ?? "null")); // 8.8.7-osm.229
      DataManager dm = d as DataManager;
      //dm?.OnSelectedLaNumberChanged((TimeTableRelation)e.NewValue); // 8.8.7-osm.229
      dm?.OnSelectedLaNumberChanged(e.NewValue as string); // 8.8.7-osm.229
    }

    //---------------------------------------------------------------------
    //public void OnSelectedLaNumberChanged(TimeTableRelation value) // 8.8.7-osm.229
    public void OnSelectedLaNumberChanged(string? value) // gesucht wird in MainWindow.SelectedLaNumberChanged // 8.8.7-osm.229
    {
      //_timeTableTrains.Clear();
      ////_allTimeTableTrains.Clear();
      //if (value != null)
      //{
      //  foreach (TrainsViewModel tvm in TrainsViewModel.BuildViewModel(value.TimeTable).Children)
      //  {
      //    _timeTableTrains.Add(tvm);
      //  }

      //  //foreach (var g in AllTrains
      //  //       .Where(z => z.BelongsToTimeTable == value.TimeTable.ID))
      //  //{
      //  //  _allTimeTableTrains.Add(g);
      //  //}
      //}
      //SelectedTimeTableChanged?.Invoke(this, EventArgs.Empty);
    }

    //---------------------------------------------------------------------
    private static void OnSelectedRecentTrainChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
      _log.Debug("OnSelectedRecentTrainChanged called with new value=" + (e.NewValue != null ? ((RecentTrain)e.NewValue).TimeTableName : "null"));
      (d as DataManager)?.OnSelectedRecentTrainChanged((RecentTrain)e.NewValue);
    }

    //---------------------------------------------------------------------
    private void OnSelectedRecentTrainChanged(RecentTrain value)
    {
      _log.Debug("OnSelectedRecentTrainChanged instance method called with value=" + (value != null ? value.TimeTableName : "null"));
      if (value != null)
      {
        foreach (RecentTrain rt in RecentTrains)
        {
          rt.CommentEdit = false;
        }
      }
    }

    //---------------------------------------------------------------------
    public void OnNotifyDataLoadStarted(LoaderType loaderType)
    {
      _log.Debug("OnNotifyDataLoadStarted called with loaderType=" + loaderType);
      Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action<LoaderType>((t) =>
      {
        NotifyDataLoadStarted?.Invoke(this, new NotifyDataLoadStartedEventArgs(t));
      }), loaderType);
    }

    //---------------------------------------------------------------------
    public void OnNotifyDataLoadCompleted()
    {
      _log.Debug("OnNotifyDataLoadCompleted called");
      NotifyDataLoadCompleted?.Invoke(this, EventArgs.Empty);
    }

    //---------------------------------------------------------------------
    private async void FinishLoadingAsync()
    {
      _log.Debug("FinishLoadingAsync called - waiting for time tables and vehicle data to be loaded");
      DataLoaderResult result = await System.Threading.Tasks.Task.Run(() =>
      {
        return WaitHandle.WaitAll(new WaitHandle[] { _waitTimeTables, _waitVehicleData }) ? RebuildFilter() : null;
      });

      //DummyWindow dummywindow=new DummyWindow();
      //dummywindow.Show();
      //dataLoaderWindow.SetLoaderType(LoaderType.LoadVehicleGroups);
      //dataLoaderWindow.UpdateLayout();



      _groupedTimeTables.Clear();

      result.TimeTableGroups.ForEach(t => _groupedTimeTables.Add(t));



      CountTimeTables = _allTimeTables.Count;
      CountFreightTrains = result.CountFreightTrains;
      CountWindowTrains = result.CountWindowTrains;

      // FilteredVehicles = result.FilteredVehicles;
      CountFilteredVehicles = 0; // FilteredVehicles.Count();

      //CountFilteredVehicles = result.FilteredVehicles.Count();
      //dummywindow.Close();

      LoadTimeTableDataAsync2();

      //_recentTrains.LoadFromFile(_allTrains, _allTimeTables);

      OnNotifyDataLoadCompleted();

      //_log.Debug("loading data completed");
    }


    struct TimeTableState
    {
      public TimeTable TimeTable { get; set; }
      public TrainReference Reference { get; set; }
    }

    //---------------------------------------------------------------------
    private async void LoadTimeTableDataAsync()
    {
      _log.Debug("LoadTimeTableDataAsync called");
      await System.Threading.Tasks.Task.Run(() =>
      {
        _log.Debug("load time tables asynch 1");

        Application.Current.Dispatcher.Invoke(() =>
        {
          LoadingStatus = "Loading...";
        });

        DateTime dtStart = DateTime.Now;
        _nQueuedItems = 0;

        OnNotifyDataLoadStarted(LoaderType.LoadComplete);

        using CancellationTokenSource cts = new();
        TimeTables.init_timetabledata();
        TimeTables.EnumerateTimeTables(_foldersToExclude, cts.Token).ForEach(t => _allTimeTables.Add(t));

        //_allTimeTables.ForEach(tt =>
        //             {

        //               if (tt != null)
        //               {
        //                 if (!tt.GetDocument().Filename.StartsWith(Zusi.DataPath[0]))
        //                 {
        //                   tt.Name = tt.Name + " (private)";
        //                 }
        //               }
        //             });

        int n = _allTimeTables.Count;
        //        _allTimeTables.ForEach(tt =>
        //              {

        //                if (tt != null)
        //                {
        //                  var q = from t in tt.Trains
        //                          where t.Link != null | t.Train != null
        //                          select t;
        //                  foreach (var train in q)
        //                  {
        //#if SEQ
        //                        try
        //                        {
        //                            ZugDatei zd = new(train.Link, train.Link.Datei.FullPath);
        //                            zd.Parse();
        //                            Zug z = zd.Root;
        //                            z.BelongsToTimeTable = tt.ID;
        //                            z.CheckDecoTrain();
        //                            _allTrains.Add(z);
        //                        }
        //                        catch (Exception ex)
        //                        {
        //                            _log.Error(ex.ToString());
        //                        }
        //#else
        //                    Interlocked.Increment(ref _nQueuedItems);
        //                    ThreadPool.QueueUserWorkItem(new WaitCallback(EvaluateTimetable), new TimeTableState() { TimeTable = tt, Reference = train });
        //#endif
        //                  }

        //                  //ProgressChanged?.Invoke(this, new ProgressChangedEventArgs(72.0 / n));
        //                }
        //              });

        //_queueFinished.WaitOne();

        DateTime dtEnd = DateTime.Now;
        TimeSpan duration = dtEnd - dtStart;
        _log.Debug($"loading time tables asynch 1 completed ({duration.TotalMilliseconds} ms)");
      });

      _waitTimeTables.Set();
    }

    //---------------------------------------------------------------------
    private bool isFavoriteTimetable(string timetablename)
    {
      timetablename = timetablename.Replace(" ", "_");
      foreach (string t in favorite_timetables)
      {
        //if (timetablename == t) // 8.8.6-osm.102
        // 8.8.6-osm.102: getauschte Zuege verweisen auf "<Name mit Leerzeichen>.fpn" -> beide Seiten vereinheitlichen
        if (string.Equals(timetablename, (t ?? "").Replace(" ", "_"), StringComparison.OrdinalIgnoreCase)) // 8.8.6-osm.102
          return true;
      }

      return false;
    }

    //---------------------------------------------------------------------
    // 8.8.4-osm.43: Fortschritt beim Laden der Zuege (von den Arbeits-Threads hochgezaehlt, per Timer angezeigt)
    private int _zuegeGeladen;
    private int _zuegeGesamt;
    // 8.8.4-osm.45: Zeitmessung (Summe ueber alle Threads, in Stopwatch-Ticks)
    private long _ticksLesen;
    private long _ticksDeko;
    private volatile string _zuegeFahrplan = "";

    private async void LoadTimeTableDataAsync2()
    {
      _log.Debug("LoadTimeTableDataAsync2 called");

      // 8.8.4-osm.43: Fahrzeugdaten gleichzeitig laden statt erst nach den Zuegen
      LoadVehicleDataAsync2();

      // 8.8.4-osm.43: Fortschrittsanzeige ueber einen Timer im UI-Thread; die Arbeits-Threads warten nicht mehr auf den UI-Thread
      var fortschritt = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
      fortschritt.Tick += (s, e) =>
      {
        if (_zuegeGesamt > 0)
          LoadingStatus = $"Loading trains {Volatile.Read(ref _zuegeGeladen)} of {_zuegeGesamt} - {_zuegeFahrplan}";
      };
      fortschritt.Start();

      try
      {
      await System.Threading.Tasks.Task.Run(() =>
      {
        DataLoaderResult result;
        _log.Debug("load time tables asynch 2");

        favorite_timetables = _recentTrains.LoadTimeTableListFromFile();

        DateTime dtStart = DateTime.Now;
        _nQueuedItems = 0;

        OnNotifyDataLoadStarted(LoaderType.LoadComplete);

        using CancellationTokenSource cts = new();
        //TimeTables.EnumerateTimeTables(_foldersToExclude, cts.Token).ForEach(t => _allTimeTables.Add(t));
        _log.Debug("load time tables asynch 2: Load timetables");
        processed_tt_no = 0;
        for (int i = 1; i <= 2; i++)
        {
          // loop i=1 load only favorite timetables
          //      i=2 load all other timetables
          if (i == 1 && favorite_timetables.Count == 0)
          {
            _recentTrains.LoadFromFile(_allTrains, _allTimeTables); // 8.8.7-osm.216
            continue;
          }
          // 8.8.4-osm.43: bisher ein ThreadPool-Auftrag pro Zug mit Dispatcher.Invoke fuer den Fortschritt
          //   (Threads warteten auf den UI-Thread, der ThreadPool wuchs nur langsam) und ein Zaehler, der zu frueh 0
          //   werden konnte (_queueFinished zu frueh gesetzt). Jetzt: Liste sammeln, Parallel.ForEach, blockiert bis fertig.
//          int n = _allTimeTables.Count;
//          total_tt_no = n;
//          _allTimeTables.ForEach(tt =>
//                {

//                  if (tt != null)
//                  {
//                    _log.Debug($"load time tables asynch 2: {tt.Name}");
//                    if ((i == 2) ^ (isFavoriteTimetable(tt.Name) == true))
//                    {
//                      var q = from t in tt.Trains
//                              where t.Link != null | t.Train != null
//                              select t;
//                      foreach (var train in q)
//                      {
//#if SEQ
//                                try
//                                {
//                                    ZugDatei zd = new(train.Link, train.Link.Datei.FullPath);
//                                    zd.Parse();
//                                    Zug z = zd.Root;
//                                    z.BelongsToTimeTable = tt.ID;
//                                    z.CheckDecoTrain();
//                                    _allTrains.Add(z);
//                                }
//                                catch (Exception ex)
//                                {
//                                    _log.Error(ex.ToString());
//                                }
//#else
//                        Interlocked.Increment(ref _nQueuedItems);

//                        ThreadPool.QueueUserWorkItem(new WaitCallback(EvaluateTimetable), new TimeTableState() { TimeTable = tt, Reference = train });
//#endif
//                      }

//                      // Process modules
//                      TimeTable? timetable = null; // tt; do not analyse modules!! Takes too much time
//                      if (timetable != null)
//                      {
//                        // Englische Kultur für die korrekte Erkennung von '.'
//                        CultureInfo englishCulture = CultureInfo.InvariantCulture;

//                        foreach (StrModul strmodul in timetable.StrModules)
//                        {
//                          Point point = strmodul.Strecke.Utm.ToLatLon();
//                          double longitude = Math.Round(point.X, 1);
//                          double latitude = Math.Round(point.Y, 1);

//                          // Wieder in einen String umwandeln
//                          string roundedCoordinates = $"{longitude.ToString("F1", englishCulture)}/{latitude.ToString("F1", englishCulture)}";

//                          string modul_filename = strmodul.Datei.FullPath;
//                          string modulename = Path.GetFileName(modul_filename);

//                          DataManager.Instance.ZSK_locationGroupId_dict[roundedCoordinates] = modulename;
//                          //System.Diagnostics.Debug.WriteLine($"***** Filename for {roundedCoordinates}: {modulename} *****");

//                        }

//                      }


//                    }
//                    //DataLoaderResult result = RebuildFilter();

//                    //Application.Current.Dispatcher.Invoke(() =>
//                    //{
//                    //  CountTimeTables = _allTimeTables.Count;
//                    //  CountFreightTrains = result.CountFreightTrains;
//                    //  CountWindowTrains = result.CountWindowTrains;
//                    //  _groupedTimeTables.Clear();
//                    //  result.TimeTableGroups.ForEach(t => _groupedTimeTables.Add(t));
//                    //  // Update your UI elements here
//                    //  //main_window.UpdateLayout();
//                    //  //main_window.NotifyCanExecuteChanged(); // Notify that the CanExecute state has changed
//                    //});
//                    ////ProgressChanged?.Invoke(this, new ProgressChangedEventArgs(72.0 / n));
//                  }
//                });


//          _queueFinished.WaitOne();

          var arbeit = new List<TimeTableState>();
          foreach (var tt in _allTimeTables.ToList())
          {
            if (tt == null)
              continue;
            if ((i == 2) ^ (isFavoriteTimetable(tt.Name) == true))
            {
              foreach (var train in tt.Trains.Where(t => t.Link != null | t.Train != null))
                arbeit.Add(new TimeTableState() { TimeTable = tt, Reference = train });
            }
          }
          total_tt_no = _allTimeTables.Count;
          Volatile.Write(ref _zuegeGeladen, 0);
          _zuegeGesamt = arbeit.Count;
          _log.Debug($"load time tables asynch 2: Phase {i}, {arbeit.Count} Zuege");

          Interlocked.Exchange(ref _ticksLesen, 0); // 8.8.4-osm.45
          Interlocked.Exchange(ref _ticksDeko, 0);
          var phasenUhr = System.Diagnostics.Stopwatch.StartNew();
          var optionen = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount };
          System.Threading.Tasks.Parallel.ForEach(arbeit, optionen, LadeZug);
          // 8.8.4-osm.45: wo bleibt die Zeit? (Summen ueber alle Threads)
          double ms(long t) => t * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
          _log.Info($"Zuege laden Phase {i}: {arbeit.Count} Zuege in {phasenUhr.ElapsedMilliseconds} ms mit {Environment.ProcessorCount} Threads; " +
                    $"Summe Lesen {ms(Interlocked.Read(ref _ticksLesen)):F0} ms, Summe Deko-Pruefung (Fahrzeugdateien) {ms(Interlocked.Read(ref _ticksDeko)):F0} ms");

          ////ProgressChanged?.Invoke(this, new ProgressChangedEventArgs(72.0 / n));
          if (i == 1)
          {
            _recentTrains.LoadFromFile(_allTrains, _allTimeTables);
            // Update the UI on the main thread
            //Application.Current.Dispatcher.Invoke(() =>
            //{
            //  // Update your UI elements here
            //  main_window.UpdateLayout();
            //  main_window.NotifyCanExecuteChanged(); // Notify that the CanExecute state has changed
            //});
          } // 8.8.7-osm.216
          else // 8.8.7-osm.216
          { // 8.8.7-osm.216
            _recentTrains.NichtGefundeneNachtragen(_allTrains, _allTimeTables); // 8.8.7-osm.216
          }

          result = RebuildFilter();

          Application.Current.Dispatcher.Invoke(() =>
          {
            CountTimeTables = _allTimeTables.Count;
            CountFreightTrains = result.CountFreightTrains;
            if (i == 2)
            {
              CountWindowTrains = result.CountWindowTrains;
            }
            _groupedTimeTables.Clear();
            result.TimeTableGroups.ForEach(t => _groupedTimeTables.Add(t));
            // Update your UI elements here
            main_window.UpdateLayout();
            main_window.NotifyCanExecuteChanged(); // Notify that the CanExecute state has changed
          });

        }

        //DataLoaderResult result = RebuildFilter();
        //// Update the UI on the main thread
        //Application.Current.Dispatcher.Invoke(() =>
        //    {
        //      CountTimeTables = _allTimeTables.Count;
        //      CountFreightTrains = result.CountFreightTrains;
        //      CountWindowTrains = result.CountWindowTrains;
        //      _groupedTimeTables.Clear();
        //      result.TimeTableGroups.ForEach(t => _groupedTimeTables.Add(t));
        //      // Update your UI elements here
        //      main_window.UpdateLayout();
        //      main_window.NotifyCanExecuteChanged(); // Notify that the CanExecute state has changed
        //    });

        DateTime dtEnd = DateTime.Now;
        TimeSpan duration = dtEnd - dtStart;

        _log.Debug($"loading time tables  asynch 2 completed ({duration.TotalMilliseconds} ms)");
      });
      }
      finally
      {
        fortschritt.Stop(); // 8.8.4-osm.43
        _zuegeGesamt = 0;
        _recentTrains.LadenAbschliessen(); // nur noetig, wenn das Laden der Zuege abgebrochen ist // 8.8.7-osm.216
        _ki = null; // eine Suche waehrend des Ladens kannte noch nicht alle Zuege // 8.8.7-osm.221
        LadevorgangBeendet(); // 8.8.7-osm.221
      }
      ZuegeGeladen?.Invoke(this, EventArgs.Empty); // 8.8.4-osm.80

      // continue with vehicle data, if not switched off
      //if (true)                  // 8.8.4-osm.43: wird jetzt am Anfang gestartet
      //{
      //  LoadVehicleDataAsync2();
      //}

#pragma warning disable CS0162 // 8.8.6-osm.168: absichtlich abgeschalteter Code (Warnung "Unerreichbarer Code" unterdrueckt)
      if (false) // continue with KI-data, if not switched off
      {
        _ki = new ZusiLocalKiEngine();
      }
#pragma warning restore CS0162 // 8.8.6-osm.168

      //_waitTimeTables.Set();
    }

    // 8.8.4-osm.43: einen Zug laden (aus Parallel.ForEach), ohne auf den UI-Thread zu warten
    private void LadeZug(TimeTableState tts)
    {
      try
      {
        _zuegeFahrplan = tts.TimeTable.Name;
        if (tts.Reference.Link != null)
        {
          if (!string.IsNullOrEmpty(tts.Reference.Link.Datei.FullPath))
          {
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); // 8.8.4-osm.45
            ZugDatei zd = new(tts.Reference.Link, tts.Reference.Link.Datei.FullPath);
            zd.Parse();
            Zug z = zd.Root;
            long t1 = System.Diagnostics.Stopwatch.GetTimestamp();
            Interlocked.Add(ref _ticksLesen, t1 - t0);
            if (z != null)
            {
              z.BelongsToTimeTable = tts.TimeTable.ID;
              z.CheckDecoTrain();
              Interlocked.Add(ref _ticksDeko, System.Diagnostics.Stopwatch.GetTimestamp() - t1); // 8.8.4-osm.45
              _allTrains.Add(z);
            }
          }
          else
          {
            _log.Error("tts.Reference.Link.Datei.FullPath is empty:" + tts.TimeTable.Name);
          }
        }
        else
        {
          Zug z = tts.Reference.Train;
          if (z != null)
          {
            z.BelongsToTimeTable = tts.TimeTable.ID;
            z.CheckDecoTrain();
            _allTrains.Add(z);
          }
        }
      }
      catch (Exception ex)
      {
        _log.Error(ex.ToString());
      }
      finally
      {
        Interlocked.Increment(ref _zuegeGeladen);
      }
    }

    // 8.8.4-osm.43: nicht mehr verwendet (ersetzt durch LadeZug)
    private void EvaluateTimetable(object state)
    {
      if (state is TimeTableState tts)
      {
        try
        {
          string name = tts.TimeTable.Name;

          if (name != last_tt_name_processed)
          {
            last_tt_name_processed = name;
            processed_tt_no++;
            Application.Current.Dispatcher.Invoke(() =>
            {
              LoadingStatus = $"Loading {processed_tt_no} of {total_tt_no} - {name}";
            });

          }


          if (tts.Reference.Link != null)
          {
            if (!string.IsNullOrEmpty(tts.Reference.Link.Datei.FullPath))
            {
              ZugDatei zd = new(tts.Reference.Link, tts.Reference.Link.Datei.FullPath);
              zd.Parse();
              Zug z = zd.Root;
              if (zd.Root != null)
              {
                z.BelongsToTimeTable = tts.TimeTable.ID;
                z.CheckDecoTrain();
                _allTrains.Add(z);
              }
            }
            else
            {
              _log.Error("tts.Reference.Link.Datei.FullPath is empty:" + tts.TimeTable.Name);
            }
          }
          else
          {
            Zug z = tts.Reference.Train;
            if (z != null)
            {
              z.BelongsToTimeTable = tts.TimeTable.ID;
              z.CheckDecoTrain();
              _allTrains.Add(z);
            }
          }
        }
        catch (Exception ex)
        {
          _log.Error(ex.ToString());
        }

        if (Interlocked.Decrement(ref _nQueuedItems) == 0)
        {
          _queueFinished.Set();
        }
      }
    }

    //---------------------------------------------------------------------
    // progress 72%..96%
    private async void LoadVehicleDataAsync()
    {
      _log.Debug("LoadVehicleDataAsync called");
      await System.Threading.Tasks.Task.Run(() =>
      {
        _log.Debug("load vehicle data 1");

        DateTime dtStart = DateTime.Now;

        EnsureBlacklistedClasses();

        //List<Fahrzeug> vehicles = Fahrzeuge.EnumerateVehicles(null, new CancellationTokenSource().Token);
        //List<FahrzeugVariante> variants = new();

        //foreach (Fahrzeug f in vehicles
        //          .Where(v => (v.Kind & VehicleKind.IsPowered) != 0 && !IsBlacklistedClass(v)))
        ////foreach (Fahrzeug f in vehicles
        ////          .Where(v => (v.Kind & VehicleKind.IsPowered) != 0 && v.Name == "611" && !IsBlacklistedClass(v)))
        //{
        //  f.Varianten.ForEach(fv =>
        //        {
        //          if (!fv.Dekozug && !fv.DateiFuehrerstand[0].IsEmpty)
        //          {
        //            variants.Add(fv);
        //          }
        //          AllVariants1.Add(fv);
        //        });
        //}

        ////ProgressChanged?.Invoke(this, new ProgressChangedEventArgs(12));

        ////Log.DebugFormat("{0} vehicle variants loaded", AllVariants1.Count);

        ////Log.Debug("grouping vehicles by class");

        //_allVehicles = variants.GroupBy(v =>
        //      {
        //        ClassFamily cf = ClassFamilies.First(v.BR);
        //        return cf != null ? cf.Name : v.BR;
        //      }).Select(g => new VehicleGroup(g.Key, g.ToList())).ToList();

        //ProgressChanged?.Invoke(this, new ProgressChangedEventArgs(12));

        DateTime dtEnd = DateTime.Now;
        TimeSpan duration = dtEnd - dtStart;
        _log.Debug($"loading vehicle data 1 completed ({duration.TotalMilliseconds} ms)");
      });

      _waitVehicleData.Set();
    }

    private async void LoadVehicleDataAsync2()
    {
      _log.Debug("LoadVehicleDataAsync2 called");
      try // 8.8.7-osm.221
      { // 8.8.7-osm.221
      await System.Threading.Tasks.Task.Run(async () =>
      {
        Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;
        try // 8.8.4-osm.43: Prioritaet am Ende zuruecksetzen (ThreadPool-Thread wird wiederverwendet)
        {
        _log.Debug("load vehicle data 2 asynch");

        DateTime dtStart = DateTime.Now;

        EnsureBlacklistedClasses();

        List<Fahrzeug> vehicles = Fahrzeuge.EnumerateVehicles(null, new CancellationTokenSource().Token);
        List<FahrzeugVariante> variants = new();

        foreach (Fahrzeug f in vehicles
                  .Where(v => (v.Kind & VehicleKind.IsPowered) != 0 && !IsBlacklistedClass(v)))
        //foreach (Fahrzeug f in vehicles
        //          .Where(v => (v.Kind & VehicleKind.IsPowered) != 0 && v.Name == "611" && !IsBlacklistedClass(v)))
        {
          //_log.Debug("load vehicle data 2 asynch - Vehicle:" + f.Name); // 8.8.4-osm.43: zu viel Log beim Start
          f.Varianten.ForEach(fv =>
                {
                  if (/*!fv.Dekozug &&*/ !fv.DateiFuehrerstand[0].IsEmpty)
                  {
                    variants.Add(fv);
                  }
                  AllVariants1.Add(fv);
                });
        }
        // Yield control to UI thread
        //await System.Threading.Tasks.Task.Delay(10); // 8.8.4-osm.43: im Hintergrund-Thread unnoetig; ohne await bleibt alles auf einem Thread (Prioritaet wird sicher zurueckgesetzt)

        //ProgressChanged?.Invoke(this, new ProgressChangedEventArgs(12));

        _log.DebugFormat("{0} vehicle variants loaded", AllVariants1.Count);

        _log.Debug("grouping vehicles by class");

        _allVehicles = variants.GroupBy(v =>
              {
                ClassFamily cf = ClassFamilies.First(v.BR);
                return cf != null ? cf.Name : v.BR;
              }).Select(g => new VehicleGroup(g.Key, g.ToList())).ToList();

        //ProgressChanged?.Invoke(this, new ProgressChangedEventArgs(12));

        DateTime dtEnd = DateTime.Now;
        TimeSpan duration = dtEnd - dtStart;
        _log.Debug($"loading vehicle data 2 asynch completed ({duration.TotalMilliseconds} ms)");
        }
        finally
        {
          Thread.CurrentThread.Priority = ThreadPriority.Normal; // 8.8.4-osm.43
        }
      });


      await System.Threading.Tasks.Task.Delay(10);
      AllVehicles_loaded = true;
      } // 8.8.7-osm.221
      finally // 8.8.7-osm.221
      { // 8.8.7-osm.221
        LadevorgangBeendet(); // 8.8.7-osm.221
      } // 8.8.7-osm.221

      //_waitVehicleData.Set();
      // FilteredVehicles = FilterVehicles();
      // CountFilteredVehicles = FilteredVehicles.Count();


      //Save_allvehicles();

      //CountFilteredVehicles = result.FilteredVehicles.Count();
    }

    //---------------------------------------------------------------------
    private void EnsureBlacklistedClasses()
    {
      if (_blackListedClasses == null || _blackListedClasses.Length == 0)
      {
        string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), @"ZusiStart\classes.black");
        if (System.IO.File.Exists(path))
        {
          List<string> temp = new();
          using (FileStream fs = new(path, FileMode.Open, FileAccess.Read, FileShare.Read))
          {
            using StreamReader sr = new(fs);
            string line;
            while (!string.IsNullOrEmpty((line = sr.ReadLine())))
            {
              temp.Add(line);
            }
          }
          _blackListedClasses = temp.ToArray();
        }
      }
    }

    //---------------------------------------------------------------------
    /// <summary>
    /// Lädt die vom Anwender ausgeschlossenen Ordner aus der JSON-Konfigurationsdatei
    /// und baut anschließend die effektive Ausschlussliste (<see cref="_foldersToExclude"/>) neu auf.
    /// </summary>
    public void LoadExcludedFolders()
    {
      if (string.IsNullOrEmpty(ExcludedFoldersFilePath))
      {
        ExcludedFoldersFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), DataManager.localfoldername, "excludedFolders.json");
      }

      _log.Debug("LoadExcludedFolders called with ExcludedFoldersFilePath='" + ExcludedFoldersFilePath + "'");

      ExcludedFolders.Clear();

      try
      {
        if (System.IO.File.Exists(ExcludedFoldersFilePath))
        {
          //string json = System.IO.File.ReadAllText(ExcludedFoldersFilePath); // 8.8.7-osm.215
          //List<string> loaded = JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>(); // 8.8.7-osm.215
          SichereDatei.Lies(ExcludedFoldersFilePath, LocalizationManager.Translate("Ausgeschlossene Ordner"), pfad => JsonSerializer.Deserialize<List<string>>(System.IO.File.ReadAllText(pfad)), out List<string>? gelesen); // 8.8.7-osm.215
          List<string> loaded = gelesen ?? new List<string>(); // 8.8.7-osm.215
          foreach (string folder in loaded)
          {
            if (!ExcludedFolders.Contains(folder))
            {
              ExcludedFolders.Add(folder);
            }
          }
        }
      }
      catch (Exception ex)
      {
        _log.Error("Fehler beim Laden der ausgeschlossenen Ordner: " + ex.Message);
      }

      RebuildFoldersToExclude();
    }

    //---------------------------------------------------------------------
    /// <summary>
    /// Speichert die aktuell in <see cref="ExcludedFolders"/> enthaltenen Ordner dauerhaft als JSON
    /// und aktualisiert die effektive Ausschlussliste.
    /// </summary>
    public void SaveExcludedFolders()
    {
      if (string.IsNullOrEmpty(ExcludedFoldersFilePath))
      {
        ExcludedFoldersFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), DataManager.localfoldername, "excludedFolders.json");
      }

      _log.Debug("SaveExcludedFolders called with ExcludedFoldersFilePath='" + ExcludedFoldersFilePath + "'");

      try
      {
        string directory = Path.GetDirectoryName(ExcludedFoldersFilePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
          Directory.CreateDirectory(directory);
        }

        string json = JsonSerializer.Serialize(ExcludedFolders.ToList(), new JsonSerializerOptions { WriteIndented = true });
        //System.IO.File.WriteAllText(ExcludedFoldersFilePath, json); // 8.8.7-osm.215
        SichereDatei.SchreibeText(ExcludedFoldersFilePath, json); // 8.8.7-osm.215
      }
      catch (Exception ex)
      {
        _log.Error("Fehler beim Speichern der ausgeschlossenen Ordner: " + ex.Message);
      }

      RebuildFoldersToExclude();
    }

    //---------------------------------------------------------------------
    /// <summary>
    /// Fügt einen Ordner zur Ausschlussliste hinzu (sofern noch nicht vorhanden) und speichert die Liste.
    /// </summary>
    public void AddExcludedFolder(string folder)
    {
      if (string.IsNullOrWhiteSpace(folder))
      {
        return;
      }

      if (!ExcludedFolders.Any(f => string.Equals(f, folder, StringComparison.OrdinalIgnoreCase)))
      {
        ExcludedFolders.Add(folder);
        SaveExcludedFolders();
      }
    }

    //---------------------------------------------------------------------
    /// <summary>
    /// Entfernt einen Ordner aus der Ausschlussliste und speichert die Liste.
    /// </summary>
    public void RemoveExcludedFolder(string folder)
    {
      if (ExcludedFolders.Remove(folder))
      {
        SaveExcludedFolders();
      }
    }

    //---------------------------------------------------------------------
    /// <summary>
    /// Baut die intern für die Suche verwendete Ausschlussliste aus den fest einprogrammierten
    /// Ordnern (<see cref="__foldersToExclude"/>) und den vom Anwender konfigurierten
    /// Ordnern (<see cref="ExcludedFolders"/>) neu auf.
    /// </summary>
    private void RebuildFoldersToExclude()
    {
      _foldersToExclude = ArrayEx.SafeConcat(__foldersToExclude, ExcludedFolders.ToArray());
    }

    //---------------------------------------------------------------------
    private bool IsBlacklistedClass(Fahrzeug fahrzeug)
    {
      FahrzeugVariante fv = fahrzeug.GetVariante(0, 0, 0);
      return _blackListedClasses.Contains(fv.BR);
    }

    //---------------------------------------------------------------------
    private DataLoaderResult RebuildFilter()
    {
      _log.Debug("RebuildFilter called");
      DataLoaderResult result = new();
      string path1 = Zusi.DataPath[DataPathType.Official] + @"Timetables\";
      string path2 = Zusi.DataPath[DataPathType.DataDir] + @"Timetables\";

      List<TimeTableGroup> temp = _allTimeTables.GroupBy(tt =>
      {
        ZusiDocumentBase doc = tt.GetDocument();
        string s = doc.Path.StripPrefix(path1);
        if (s.Length == doc.Path.Length)
        {
          s = doc.Path.StripPrefix(path2);
        }
        return s;
      }).Select(grp => new TimeTableGroup() { GroupID = grp.Key, Members = grp.ToList() }).ToList();

      //ProgressChanged?.Invoke(this, new ProgressChangedEventArgs(1));

      int nFreightTrains = 0;
      int nWindowtrains = 0;
#if SEQ
            _allTrains.ForEach(t =>
            {
                switch (t.Type)
                {
                    case TrainType.Freight:
                        nFreightTrains++;
                        break;
                    case TrainType.Passenger:
                        nWindowtrains++;
                        break;
                }
            });
#else
      foreach (Zug z in _allTrains)
      {
        switch (z.Type)
        {
          case TrainType.Freight:
            nFreightTrains++;
            break;
          case TrainType.Passenger:
            nWindowtrains++;
            break;
        }
      }
#endif

      //ProgressChanged?.Invoke(this, new ProgressChangedEventArgs(1));

      result.TimeTableGroups = temp;
      result.CountFreightTrains = nFreightTrains;
      result.CountWindowTrains = nWindowtrains;
      result.FilteredVehicles = FilterVehicles();

      //ProgressChanged?.Invoke(this, new ProgressChangedEventArgs(1));

      return result;
    }

    //---------------------------------------------------------------------
    public void UpdateTimeTableRelations_impl(List<TimeTable> timeTables, int preferredSelection)
    {
      _log.Debug("UpdateTimeTableRelations_impl called with " + (timeTables != null ? timeTables.Count.ToString() : "null") + " time tables and preferred selection=" + preferredSelection);
      SelectedTimeTableRelation = null;

      DataManager.Instance.main_window.setgroupboxcolor("ExpFpl", "GrpFpl", System.Windows.Media.Brushes.White);
      SearchVehicleGroupValue = null;
      SearchTrainValue = null;

      int n = timeTables.Count;

      _relations.Clear();
      for (int i = 0; i < n; i++)
      {
        TimeTableRelation ttr = new(i + 1, timeTables[i]);
        _relations.Add(ttr);
      }

      if (_relations.Count >= 1)
      {
        int ix = Math.Min(Math.Max(preferredSelection, 0), _relations.Count - 1);
        _log.DebugFormat("set time table relation: {0}", _relations[ix].ToString());
        SelectedTimeTableRelation = _relations[ix];

        if (!string.IsNullOrEmpty(SelectedTimeTableRelation.Begruessungsdatei))
        {
          DataManager.Instance.set_websource(DataManager.Instance.tab_title_docu, SelectedTimeTableRelation.Begruessungsdatei);
        }
        if (!string.IsNullOrEmpty(SelectedTimeTableRelation.TimeTable.GetDocument().Filename))
        {

          DataPathType dtp = DataPathType.Unknown;
          string orgRelativeTimetableName = Zusi.GetRelativePathOf(SelectedTimeTableRelation.TimeTable.GetDocument().Filename, ref dtp);
          orgRelativeTimetableName = orgRelativeTimetableName.Replace("\\", "%5C");
          //string url = "http://zusidatenbank.de/fahrplan/" + orgRelativeTimetableName; // 8.8.7-osm.231
          string url = ZusiDatenbank.Basis + "fahrplan/" + orgRelativeTimetableName; // 8.8.7-osm.231
          DataManager.Instance.set_websource("Zusi-DB", url);
        }
      }
      else
      {
        if (timeTables == null)
        {
          _log.Debug("could not set time table relation, due to timeTables is null");
        }
        else
        {
          _log.Debug("could not set time table relation, due to timeTables is empty");
        }
      }
    }

    //---------------------------------------------------------------------
    private static void OnTractionKindChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
      DataManager dm = d as DataManager;
      dm?.OnTractionKindChanged((uint)e.NewValue);
    }

    //---------------------------------------------------------------------
    /*
     * 0 beliebig
     * 1 Dampf
     * 2 Diesel
     * 3 Elektrisch
     * 4 Akku
     * 
     * 0 beliebig
     * 1 Lok
     * 2 Triebwagen
     */
    private void OnTractionKindChanged(uint value)
    {
      _trainKindNotches.ForEach((n) => n.IsLocked = false);

      switch (value)
      {
        case 1: // Dampf
                // keine Triebwagen
          if (TrainKind == 2) TrainKind = 0;
          _trainKindNotches[2].IsLocked = true;
          break;
        case 4: // Akku
                // keine Loks
          if (TrainKind == 1) TrainKind = 0;
          _trainKindNotches[1].IsLocked = true;
          break;
      }

      OnFilterChanged();
    }

    //---------------------------------------------------------------------
    private static void OnFilterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
      DataManager dm = d as DataManager;
      dm?.OnFilterChanged();
    }

    //---------------------------------------------------------------------
    private void OnFilterChanged()
    {
      //FilteredVehicles = FilterVehicles();           // 8.8.4-osm.24: blockierte den UI-Thread und baute alles doppelt
      //CountFilteredVehicles = FilteredVehicles.Count(); // 8.8.4-osm.24
      ErzeugeLoklisteAsync(); // 8.8.4-osm.24
    }

    // ------------------------------------------------------------ 8.8.4-osm.24: Lokliste im Hintergrund
    public static readonly DependencyProperty LoklisteStatusProperty = DependencyProperty.Register(
        "LoklisteStatus", typeof(string), typeof(DataManager), new PropertyMetadata(""));
    /// <summary>Fortschrittstext neben "Erzeuge Lokliste" (leer, wenn nichts laeuft).</summary>
    public string LoklisteStatus
    {
      get => (string)GetValue(LoklisteStatusProperty);
      set => SetValue(LoklisteStatusProperty, value);
    }

    public bool LoklisteWirdErstellt { get; private set; } = false;
    private int m_loklisteGeneration = 0;
    private bool m_loklisteWartetAufFahrzeuge = false; // 8.8.4-osm.27

    /// <summary>
    /// Baut die Lokliste auf, ohne den UI-Thread zu blockieren:
    /// 1. Filtern und Bilder aus dem Cache laden im Hintergrund-Thread (die Liste wird nur einmal erzeugt),
    /// 2. fehlende Bilder (Renderer-DLL) im UI-Thread einzeln mit Pausen dazwischen, damit die Oberflaeche bedienbar bleibt.
    /// Aendert sich der Filter waehrenddessen, wird der laufende Aufbau verworfen.
    /// </summary>
    public async void ErzeugeLoklisteAsync()
    {
      // 8.8.4-osm.27: Fahrzeugdaten werden nach dem Start im Hintergrund geladen. Ist das noch nicht fertig,
      // auf AllVehicles_loaded warten und dann automatisch weitermachen (vorher entstand eine leere Lokliste).
      if (!AllVehicles_loaded)
      {
        LoklisteWirdErstellt = true;
        CommandManager.InvalidateRequerySuggested();
        LoklisteStatus = "Warte auf Fahrzeugdaten …";
        if (!m_loklisteWartetAufFahrzeuge)
        {
          m_loklisteWartetAufFahrzeuge = true;
          EventHandler? geladen = null;
          geladen = (s, e) =>
          {
            AllVehicles_loaded_eh -= geladen;
            Dispatcher.BeginInvoke(new Action(() =>
            {
              m_loklisteWartetAufFahrzeuge = false;
              ErzeugeLoklisteAsync();
            }));
          };
          AllVehicles_loaded_eh += geladen;
          _log.Debug("ErzeugeLoklisteAsync: Fahrzeugdaten noch nicht geladen - warte");
        }
        return;
      }

      int generation = ++m_loklisteGeneration;
      LoklisteWirdErstellt = true;
      CommandManager.InvalidateRequerySuggested();
      LoklisteStatus = "Lokliste wird erstellt …";
      var stopwatch = Stopwatch.StartNew();
      try
      {
        // Filterwerte sind DependencyProperties -> hier im UI-Thread lesen
        uint traktion = TractionKind, zugart = TrainKind, epoche = Epoche, deko = TrainkindDeco;
        var gruppen = _allVehicles.Where(vg => PasstZumLokFilter(vg, traktion, zugart, epoche, deko)).ToList(); // 8.8.4-osm.26: Filtern ist billig, vorab
        int gesamt = gruppen.Count;
        int geladen = 0;

        // 8.8.4-osm.26: Fortschritt aus dem Hintergrund-Thread alle 200 ms anzeigen
        var fortschrittTimer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(200) };
        fortschrittTimer.Tick += (s, e) =>
        {
          if (generation == m_loklisteGeneration)
            LoklisteStatus = $"Lade Lokbilder {System.Threading.Volatile.Read(ref geladen)} von {gesamt} …";
        };
        fortschrittTimer.Start();
        List<VehicleContainer> liste;
        try
        {
          liste = await System.Threading.Tasks.Task.Run(() => // 8.8.4-osm.25: voll qualifiziert (using static SystemProperties.System)
              gruppen.Select(vg =>
                     {
                       var vc = new VehicleContainer(this, vg, true);
                       System.Threading.Interlocked.Increment(ref geladen);
                       return vc;
                     })
                     .OrderBy(vc => vc.DisplayName)
                     .ToList());
        }
        finally
        {
          fortschrittTimer.Stop();
        }
        if (generation != m_loklisteGeneration)
          return;

        var fehlend = liste.Where(vc => vc.BrauchtRendern).ToList();
        for (int i = 0; i < fehlend.Count; i++)
        {
          LoklisteStatus = $"Erzeuge Lokbilder {i + 1} von {fehlend.Count} …";
          await System.Windows.Threading.Dispatcher.Yield(DispatcherPriority.Background); // Oberflaeche zwischendurch bedienen
          if (generation != m_loklisteGeneration)
            return;
          fehlend[i].RendereFehlendeBilder(this);
        }

        LoklisteStatus = "Lokliste wird angezeigt …"; // 8.8.4-osm.26
        long msAufbau = stopwatch.ElapsedMilliseconds;
        FilteredVehicles = liste;
        CountFilteredVehicles = liste.Count;
        // 8.8.4-osm.26: Status erst loeschen, wenn die Liste wirklich gezeichnet ist
        await System.Windows.Threading.Dispatcher.Yield(DispatcherPriority.ContextIdle);
        if (generation == m_loklisteGeneration)
          LoklisteStatus = "";
        _log.Info($"Lokliste erstellt: {liste.Count} Einträge, {fehlend.Count} Bilder neu gerendert, Aufbau {msAufbau} ms, bis sichtbar {stopwatch.ElapsedMilliseconds} ms");
      }
      catch (Exception ex)
      {
        _log.Error("ErzeugeLoklisteAsync: " + ex);
        if (generation == m_loklisteGeneration)
          LoklisteStatus = "Fehler beim Erstellen der Lokliste (siehe Log)";
      }
      finally
      {
        if (generation == m_loklisteGeneration)
        {
          LoklisteWirdErstellt = false;
          CommandManager.InvalidateRequerySuggested();
        }
      }
    }

    //---------------------------------------------------------------------
    public IEnumerable<VehicleContainer> FilterVehicles()
    {
      _log.Debug("FilterVehicles called");
      //int Fahrzeug_num = 0; // 8.8.6-osm.168
      // 8.8.4-osm.24: Filter in PasstZumLokFilter ausgelagert (auch fuer ErzeugeLoklisteAsync)
      // Filterwerte wie bisher erst beim Durchlaufen lesen (Aufruf kann ausserhalb des UI-Threads erfolgen)
      return _allVehicles.Where(vg => PasstZumLokFilter(vg, TractionKind, TrainKind, Epoche, TrainkindDeco))
          .Select(vg => new VehicleContainer(this, vg))
          .OrderBy(vc => vc.DisplayName);
    }

    // 8.8.4-osm.24: thread-sicher (keine DependencyProperties), Filterwerte werden uebergeben
    private static bool PasstZumLokFilter(VehicleGroup vg, uint TractionKind, uint TrainKind, uint Epoche, uint TrainkindDeco)
    {
            bool res = true;
            Fahrzeug v = vg.Vehicle;
            //DataManager.Instance.dataLoaderWindow.pbLoaded.Value = Fahrzeug_num*100/_allVehicles.Count;
            //DataManager.Instance.dataLoaderWindow.percentageText.Text = (Fahrzeug_num * 100 / _allVehicles.Count).ToString();
            //DataManager.Instance.dataLoaderWindow.UpdateLayout();

            if (v == null)
            {
              _log.Warn("VehicleGroup has no vehicle :(");
              return false;
            }

            switch (TractionKind)
            {
              case 1: // steam
                res &= v.Kind.HasFlag(VehicleKind.Steam);
                break;
              case 2: // diesel
                res &= v.Kind.HasFlag(VehicleKind.Diesel);
                break;
              case 3: // electric
                res &= v.Kind.HasFlag(VehicleKind.Electric);
                break;
              case 4: // accu
                res &= v.Kind.HasFlag(VehicleKind.Battery);
                break;
              default:
                //_log.Warn("Vehicle has no traction kind:" + v.ToString());
                break;
            }

            switch (TrainKind)
            {
              case 1:
                res &= v.Kind.HasFlag(VehicleKind.Locomotive);
                break;
              case 2:
                res &= v.Kind.HasFlag(VehicleKind.RailCar);
                break;
              default:
                //_log.Warn("Vehicle has no train kind:" + v.ToString());
                break;
            }

            if (Epoche > 0)
            {
              res &= v.Epoche == Epoche;
            }

            switch (TrainkindDeco)
            {
              case 1:
                res &= !vg.Variant.Dekozug;
                break;
              case 2:
                res &= vg.Variant.Dekozug;
                break;
              default:
                //_log.Warn("Vehicle has no train kind:" + v.ToString());
                break;
            }

            return res;
    }

    private bool Save_allvehicles()
    {
      _log.Debug("Save_allvehicles called");
      var json = JsonSerializer.Serialize(_allVehicles);
      System.IO.File.WriteAllText(VehiclesFilePath, json);
      return true;
    }

    public void Load_allVehicles()
    {
      _log.Debug("Load_allVehicles called");
      if (string.IsNullOrEmpty(VehiclesFilePath))
      {
        //VehiclesFilePath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\ZusiStart\\vehiclesdata.json";
        VehiclesFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), DataManager.localfoldername, "vehiclesdata.json");
      }

      if (System.IO.File.Exists(VehiclesFilePath))
      {
        var json = System.IO.File.ReadAllText(VehiclesFilePath);
        _allVehicles = JsonSerializer.Deserialize<List<VehicleGroup>>(json);
      }

    }



    //---------------------------------------------------------------------
    private static void OnCurrentVehicleContainerChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
      (d as DataManager).OnCurrentVehicleContainerChanged((VehicleContainer)e.NewValue);
    }

    //---------------------------------------------------------------------
    private int m_lokSucheGeneration = 0; // 8.8.4-osm.28

    private async void OnCurrentVehicleContainerChanged(VehicleContainer value) // 8.8.4-osm.28: async
    {
      _log.Debug("OnCurrentVehicleContainerChanged called with value=" + (value != null ? value.DisplayName : "null"));
      int generation = ++m_lokSucheGeneration; // 8.8.4-osm.28: spaetere Auswahl gewinnt
      _foundTimeTables.Clear();

      if (value != null)
      {
        SearchVehicleGroupValue = value.Group;
        SearchTrainValue = null;
        main_window.setgroupboxcolor("ExpFpl", "GrpFpl", System.Windows.Media.Brushes.Red, newtitle: value.DisplayName);

        //var trains = _allTrains.Where(z => z.Fahrzeuge.ContainsVehicle(SearchVehicleGroupValue.AllVariants)) // 8.8.4-osm.28: lief im UI-Thread
        //    .GroupBy(g => g.BelongsToTimeTable)
        //    .Select(g => new FoundTimeTable()
        //    {
        //      TimeTable = _allTimeTables.First(tt => tt.ID == g.Key),
        //      Trains = g.ToList()
        //    });
        // 8.8.4-osm.28: Durchsuchen aller Zuege im Hintergrund-Thread (auf Momentaufnahmen der Listen)
        var varianten = value.Group.AllVariants;
        var zuege = _allTrains.ToList();
        var fahrplaene = _allTimeTables.ToList();
        var stopwatch = Stopwatch.StartNew();
        string lokName = value.DisplayName; // 8.8.4-osm.29
        int gesamt = zuege.Count;          // 8.8.4-osm.29
        int geprueft = 0;                  // 8.8.4-osm.29
        LoklisteStatus = $"Suche Züge mit {lokName} …"; // 8.8.4-osm.29
        // 8.8.4-osm.29: Fortschritt aus dem Hintergrund-Thread alle 200 ms anzeigen
        var fortschrittTimer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(200) };
        fortschrittTimer.Tick += (s, e) =>
        {
          if (generation == m_lokSucheGeneration)
            LoklisteStatus = $"Suche Züge mit {lokName}: {System.Threading.Volatile.Read(ref geprueft)} von {gesamt} geprüft …";
        };
        fortschrittTimer.Start();
        List<FoundTimeTable> trains;
        try
        {
          trains = await System.Threading.Tasks.Task.Run(() =>
              zuege.Where(z =>
                   {
                     bool treffer = z.Fahrzeuge.ContainsVehicle(varianten);
                     System.Threading.Interlocked.Increment(ref geprueft); // 8.8.4-osm.29
                     return treffer;
                   })
                   .GroupBy(g => g.BelongsToTimeTable)
                   .Select(g => new FoundTimeTable()
                   {
                     TimeTable = fahrplaene.First(tt => tt.ID == g.Key),
                     Trains = g.ToList()
                   })
                   .ToList());
        }
        catch (Exception ex)
        {
          _log.Error("Zugsuche nach Lok fehlgeschlagen: " + ex);
          if (generation == m_lokSucheGeneration)
            ZeigeLokSucheMeldung(generation, $"Fehler bei der Suche nach Zügen mit {lokName} (siehe Log).");
          return;
        }
        finally
        {
          fortschrittTimer.Stop(); // 8.8.4-osm.29
        }
        if (generation != m_lokSucheGeneration)
          return; // inzwischen andere Lok gewaehlt
        long msSuche = stopwatch.ElapsedMilliseconds; // 8.8.4-osm.29
        if (trains.Count == 0) // 8.8.4-osm.29
        {
          ZeigeLokSucheMeldung(generation, $"Keine Züge mit {lokName} gefunden.");
          _log.Info($"Zugsuche nach Lok '{lokName}': keine Treffer, {gesamt} Züge in {msSuche} ms geprüft");
        }
        else
        {
          LoklisteStatus = $"Zeige {trains.Count} Fahrpläne an …"; // 8.8.4-osm.29
          await System.Windows.Threading.Dispatcher.Yield(DispatcherPriority.Background); // Text zeichnen lassen
          if (generation != m_lokSucheGeneration)
            return;
        }

        FoundTimeTableViewModel vm = FoundTimeTableViewModel.BuildViewModel(trains);
        vm.Children.ForEach(c => _foundTimeTables.Add(c));

        SearchResultTitle = value.DisplayName;

        // FoundTimeTables nach Relations kopieren
        DataManager.Instance.Relations.Clear();
        int i = 1;
        foreach (var fts in _foundTimeTables)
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

        // 8.8.4-osm.29: Status erst loeschen, wenn die Fahrplanliste gezeichnet ist; Dauer protokollieren
        if (trains.Count > 0)
        {
          long msListe = stopwatch.ElapsedMilliseconds;
          await System.Windows.Threading.Dispatcher.Yield(DispatcherPriority.ContextIdle);
          _log.Info($"Zugsuche nach Lok '{lokName}': {trains.Count} Fahrpläne, {gesamt} Züge geprüft; Suche {msSuche} ms, Liste füllen {msListe - msSuche} ms, bis sichtbar {stopwatch.ElapsedMilliseconds} ms");
          if (generation == m_lokSucheGeneration)
            LoklisteStatus = "";
        }
      }
    }

    /// <summary>8.8.4-osm.29: Meldung in der Statuszeile der Lokliste, verschwindet nach 5 s (sofern nichts Neues kam).</summary>
    private void ZeigeLokSucheMeldung(int generation, string text)
    {
      LoklisteStatus = text;
      var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
      timer.Tick += (s, e) =>
      {
        timer.Stop();
        if (generation == m_lokSucheGeneration && LoklisteStatus == text)
          LoklisteStatus = "";
      };
      timer.Start();
    }

    //---------------------------------------------------------------------
    public void SearchBR(string value)
    {
      _log.Debug("OnSearchBR called with value=" + value);
      _foundTimeTables.Clear();

      DataManager.SearchTrainValue = "br" + value;
      main_window.setgroupboxcolor("ExpFpl", "GrpFpl", System.Windows.Media.Brushes.Red, newtitle: DataManager.SearchTrainValue);

      if (value != "")
      {
        var trains = _allTrains.Where(z => z.Fahrzeuge.ContainsVehicle(value))
            .GroupBy(g => g.BelongsToTimeTable)
            .Select(g => new FoundTimeTable()
            {
              TimeTable = _allTimeTables.First(tt => tt.ID == g.Key),
              Trains = g.ToList()
            });

        FoundTimeTableViewModel vm = FoundTimeTableViewModel.BuildViewModel(trains);
        vm.Children.ForEach(c => _foundTimeTables.Add(c));

        SearchResultTitle = value;

        // FoundTimeTables nach Relations kopieren
        DataManager.Instance.Relations.Clear();
        int i = 1;
        foreach (var fts in _foundTimeTables)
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

      }
    }

    //public bool CheckImportance(Zug Selected_Train, Zug zug) // 8.8.7-osm.236
    //public bool CheckImportance(Zug Selected_Train, Zug zug, DateTime? neueAufgleiszeit = null) // neueAufgleiszeit: ausgewaehlter Zug beginnt spaeter // 8.8.7-osm.236 // 8.8.7-osm.245
    public bool CheckImportance(Zug Selected_Train, Zug zug, DateTime? neueAufgleiszeit = null, DateTime? neueAbgleiszeit = null) // ausgewaehlter Zug beginnt spaeter oder endet frueher // 8.8.7-osm.245
    {
      _log.Debug("CheckImportance called for Selected_Train=" + (Selected_Train != null ? Selected_Train.Nummer : "null") + " and zug=" + (zug != null ? zug.Nummer : "null"));
      string LODZug;
      if (string.IsNullOrEmpty(zug.LODZug))
      {
        LODZug = "0";
      }
      else
      {
        LODZug = zug.LODZug;
      }
      if (!DataManager.Instance.LODZugList.Contains(LODZug))
      {
        return false;
      }

      DateTime? zug_Aufgleiszeit = zug.Aufgleiszeit;
      DateTime? zug_Abgleiszeit = zug.Abgleiszeit;
      //DateTime? Selected_Aufgleiszeit = Selected_Train.Aufgleiszeit.Value; // 8.8.7-osm.222
      //DateTime? Selected_Abgleiszeit = Selected_Train.Abgleiszeit.Value; // 8.8.7-osm.222
      //DateTime? Selected_Aufgleiszeit = Selected_Train.Aufgleiszeit; // kann fehlen // 8.8.7-osm.222 // 8.8.7-osm.236
      DateTime? Selected_Aufgleiszeit = neueAufgleiszeit ?? Selected_Train.Aufgleiszeit; // kann fehlen // 8.8.7-osm.236
      //DateTime? Selected_Abgleiszeit = Selected_Train.Abgleiszeit; // 8.8.7-osm.222 // 8.8.7-osm.245
      DateTime? Selected_Abgleiszeit = neueAbgleiszeit ?? Selected_Train.Abgleiszeit; // 8.8.7-osm.245

      bool IsImportant;
      if (Selected_Aufgleiszeit == null || Selected_Abgleiszeit == null || zug_Aufgleiszeit == null || zug_Abgleiszeit == null)
      {
        IsImportant = true;
      }
      else
      {
        //if (Selected_Aufgleiszeit < Selected_Abgleiszeit)
        //// Zug fährt über Mitternacht, daher Zeiten vor der Aufgleiszeit um einen Tag erhöhen
        //{
        //  if (zug_Aufgleiszeit < Selected_Aufgleiszeit)
        //  {
        //    zug_Aufgleiszeit = zug_Aufgleiszeit.Value.AddDays(1);
        //  }
        //  if (zug_Abgleiszeit < Selected_Aufgleiszeit)
        //  {
        //    zug_Abgleiszeit = zug_Abgleiszeit.Value.AddDays(1);
        //  }
        //  Selected_Abgleiszeit = Selected_Abgleiszeit.Value.AddDays(1);
        //}

        //IsImportant = !(Selected_Aufgleiszeit > zug_Abgleiszeit || Selected_Train.Abgleiszeit.Value < zug_Aufgleiszeit); // 8.8.7-osm.222
        IsImportant = !(Selected_Aufgleiszeit > zug_Abgleiszeit || Selected_Abgleiszeit < zug_Aufgleiszeit); // 8.8.7-osm.222
      }

      //if (IsImportant && DataManager.Instance.options.RO_trainselectioncriteria_Stations)
      //{
      //  List<string> found_bs = zug.checkBetriebstellen(BetriebsstellenManager.Instance.Betriebsstellen.ToList());
      //  if (found_bs.Count == 0)
      //  {
      //    IsImportant = false;
      //  }
      //}
      return IsImportant;
    }

    // 8.8.7-osm.243: nicht mehr benutzt, die Auswahl macht BuildTempTimeTable mit FahrplanauswahlLader
    //public void add_used_streckenmodule(List<string> usedmodules)
    //{
    //  foreach (string m in usedmodules)
    //  {
    //    if (!DataManager.Instance.used_streckenmodule.Contains(m))
    //    {
    //      DataManager.Instance.used_streckenmodule.Add(m);
    //    }
    //  }
    //}
    // Ende 8.8.7-osm.243

    // 8.8.7-osm.243: nicht mehr benutzt, die Auswahl macht BuildTempTimeTable mit FahrplanauswahlLader
    //public bool CheckImportance2(ZusiCLIProject.FileLibrary.Zusi3.Zug Selected_Train, ZusiCLIProject.FileLibrary.Zusi3.Zug zug, ZusiFdl2 fdl2, List<string> seltrain_usedmodules)
    //{
    //  _log.Debug("CheckImportance2 called for Selected_Train=" + (Selected_Train != null ? Selected_Train.Nummer : "null") + " and zug=" + (zug != null ? zug.Nummer : "null"));
    //  string LODZug = "0";
    //  try
    //  {
    //    LODZug = zug.LODzug.ToString();
    //  }
    //  catch (Exception ex)
    //  {
    //    _log.Error("Error accessing LODZug of Zug " + zug.Nummer.ToString() + ": " + ex.ToString());
    //    LODZug = "0";
    //  }

    //  if (!DataManager.Instance.LODZugList.Contains(LODZug))
    //  {
    //    return false;
    //  }

    //  DateTime? zug_Aufgleiszeit = zug.GetAufgleiszeit();
    //  DateTime? zug_Abgleiszeit = zug.GetAbgleiszeit();
    //  DateTime? Selected_Aufgleiszeit = Selected_Train.GetAufgleiszeit();
    //  DateTime? Selected_Abgleiszeit = Selected_Train.GetAbgleiszeit();
    //  if (Selected_Aufgleiszeit != null)
    //    Selected_Aufgleiszeit = Selected_Aufgleiszeit.Value.AddMinutes(-DataManager.Instance.options.RO_vorlaufzeit);
    //  if (Selected_Abgleiszeit != null)
    //    Selected_Abgleiszeit = Selected_Abgleiszeit.Value.AddMinutes(DataManager.Instance.options.RO_nachlaufzeit);

    //  bool IsImportant = false;
    //  if (Selected_Aufgleiszeit == null || Selected_Abgleiszeit == null || zug_Aufgleiszeit == null || zug_Abgleiszeit == null)
    //  {
    //    IsImportant = true;
    //  }
    //  else
    //  {

    //    IsImportant = !(Selected_Aufgleiszeit > zug_Abgleiszeit || Selected_Abgleiszeit < zug_Aufgleiszeit);
    //  }

    //  if (IsImportant && DataManager.Instance.options.RO_trainselectioncriteria_Stations)
    //  {
    //    //List<string> found_bs = zug.checkBetriebstellen(BetriebsstellenManager.Instance.Betriebsstellen.ToList());
    //    //if (found_bs.Count == 0)
    //    //{
    //    //  IsImportant = false;
    //    //}
    //    if (seltrain_usedmodules.Count() > 0 && fdl2 != null)
    //    {
    //      List<string> all_used_modules;
    //      List<string> usedmodules = zug.getusedmodules(fdl2, Selected_Aufgleiszeit, Selected_Abgleiszeit, out all_used_modules);
    //      if (usedmodules.Intersect(seltrain_usedmodules).Count() == 0)
    //      {
    //        IsImportant = false;
    //      }
    //      else
    //      {
    //        add_used_streckenmodule(all_used_modules);
    //        IsImportant = true;
    //      }
    //    }
    //    else
    //    {
    //      IsImportant = true;
    //    }
    //  }

    //  return IsImportant;
    //}
    // Ende 8.8.7-osm.243

    public bool check_for_FIS(ZusiKlassenLib.Fahrplan.Zug zug) // 8.8.6-osm.109
    {
      _log.Debug("check_for_FIS called for zug=" + (zug != null ? zug.Nummer : "null"));
      FIS_available = false;
      try
      {
        ZusiKlassenLib.Fahrplan.ZugDatei? CurrentZugFile = zug.Parent as ZusiKlassenLib.Fahrplan.ZugDatei; // 8.8.6-osm.109

        if (CurrentZugFile != null)
        {
          string zusiDisplayFolder = Path.Combine(CurrentZugFile.Path, "..\\ZusiDisplay");
          if (Directory.Exists(zusiDisplayFolder))
          {
            foreach (string zda in Directory.EnumerateFiles(zusiDisplayFolder, "*.zda", SearchOption.AllDirectories))
            {
              ZusiDisplayFile zdaFile = new(zda);
              zdaFile.Parse(true);
              ZDLine line = zdaFile.Root;
              foreach (ZDTrack track in line.Tracks)
              {
                foreach (ZDTrains trains in track.Trains)
                {
                  foreach (ZDTrain train in trains.Trains)
                  {
                    string train_type = train.Type.Replace(" ", "_");
                    if (zug.Gattung.StartsWith(train_type) && zug.Nummer.Contains(train.Number))
                      FIS_available = true;
                  }
                }
              }
            }
          }
        }
      }
      catch (Exception ex)
      {
        _log.Error(ex.ToString());
      }

      return FIS_available;
    }

    //---------------------------------------------------------------------
    //public string BuildTempTimeTable(ZusiKlassenLib.Fahrplan.Zug Selected_Train, TimeTable timeTable, out string tempTimeTableFilename) // 8.8.6-osm.109 // 8.8.7-osm.236
    // startstelle: Zug beginnt erst dort; er wird vor der Optimierung gekuerzt, damit sie nur den Rest des Zuglaufs beruecksichtigt // 8.8.7-osm.236
    //public string BuildTempTimeTable(ZusiKlassenLib.Fahrplan.Zug Selected_Train, TimeTable timeTable, out string tempTimeTableFilename, Startstelle? startstelle = null) // 8.8.7-osm.236 // 8.8.7-osm.241
    // einzeldateien: fuer den Start ueber die Befehlszeile, er braucht die Zugdatei; sonst stehen alle Zuege im Fahrplan selbst // 8.8.7-osm.241
    //public string BuildTempTimeTable(ZusiKlassenLib.Fahrplan.Zug Selected_Train, TimeTable timeTable, out string tempTimeTableFilename, Startstelle? startstelle = null, bool einzeldateien = false) // 8.8.7-osm.241 // 8.8.7-osm.245
    // ende: Zug endet schon dort // 8.8.7-osm.245
    public string BuildTempTimeTable(ZusiKlassenLib.Fahrplan.Zug Selected_Train, TimeTable timeTable, out string tempTimeTableFilename, Startstelle? startstelle = null, bool einzeldateien = false, Endstelle? ende = null) // 8.8.7-osm.245
    {
      _log.Debug("BuildTempTimeTable called for Selected_Train=" + (Selected_Train != null ? Selected_Train.Nummer : "null") + " and timeTable=" + (timeTable != null ? timeTable.Name : "null"));
      tempTimeTableFilename = "";
      //if ((Properties.Settings.Default.TrainStartMode == 0) && (CurrentTrainItem == null || (!CurrentTrainItem.IsLocoReplaced && !CurrentTrainItem.IsTrainReplaced)) && (DataManager.Instance.options.RO_trainselectioncriteria_Stations)) // 8.8.7-osm.242
      //{ // 8.8.7-osm.242

        //try // 8.8.7-osm.242
        //{ // 8.8.7-osm.242
          //string tmpzugfilename = BuildTempTimeTable2(Selected_Train, timeTable, out tempTimeTableFilename); // 8.8.7-osm.236
          //string tmpzugfilename = BuildTempTimeTable2(Selected_Train, timeTable, out tempTimeTableFilename, startstelle); // 8.8.7-osm.236 // 8.8.7-osm.242
          //if (!string.IsNullOrEmpty(tempTimeTableFilename)) // 8.8.7-osm.242
          //{ // 8.8.7-osm.242
            //return tmpzugfilename; // 8.8.7-osm.242
          //} // 8.8.7-osm.242
        //} // 8.8.7-osm.242
        //catch (Exception ex) // 8.8.7-osm.242
        //{ // 8.8.7-osm.242
          //_log.Error("Error in BuildTempTimeTable2: " + ex.ToString()); // 8.8.7-osm.242
          //_log.Error("Continue with BuildTempTimeTable"); // 8.8.7-osm.242
        //} // 8.8.7-osm.242
      //} // 8.8.7-osm.242

      string result = null;
      DateTime? newStartTime = null;
      _log.Debug(string.Format("BuildTempTimeTable for Train: {0} getstartet", Selected_Train.ToString()));
      // create temporary timetable folder


      string tmpBaseFolder = ZusiKlassenLib.Zusi.DataPath[2] + @"Temp\ZusiStart\TempTimetable\"; // 8.8.6-osm.109

      TimeTableFile? CurrentTimeTableFile = timeTable.Parent as TimeTableFile;

      string selectedTrainFilename = Selected_Train.GetDocument().Filename;
      string selectedTimeTableFilename = timeTable.GetDocument().Filename;
      string tmpTimeTableName = "ZusiStartTempTimeTable";
      if (DataManager.Instance.options.RemoteTrackingSupport)
      {
        string timetable_pathfilename = CurrentTimeTableFile.Filename;
        string timetable_filename = Path.GetFileNameWithoutExtension(timetable_pathfilename);
        DataPathType dtp1 = DataPathType.Unknown;
        string zusi_timetablepathfilename = ZusiKlassenLib.Zusi.GetRelativePathOf(timetable_pathfilename, ref dtp1); // 8.8.6-osm.109
        string zusi_timetablepath = Path.GetDirectoryName(zusi_timetablepathfilename);
        //string zusi_temp_timetablepath = zusi_timetablepath.Replace("Timetables", "Temp"); // 8.8.7-osm.222
        //tmpBaseFolder = ZusiKlassenLib.Zusi.DataPath[2] + zusi_temp_timetablepath + "\\"; // 8.8.6-osm.109 // 8.8.7-osm.222
        //tmpTimeTableName = timetable_filename; // 8.8.7-osm.222
        string? zusi_temp_timetablepath = TempFahrplanDateien.TempOrdnerZu(zusi_timetablepath); // 8.8.7-osm.222
        if (zusi_temp_timetablepath != null) // 8.8.7-osm.222
        { // 8.8.7-osm.222
          tmpBaseFolder = ZusiKlassenLib.Zusi.DataPath[2] + zusi_temp_timetablepath + "\\"; // 8.8.7-osm.222
          tmpTimeTableName = timetable_filename; // 8.8.7-osm.222
        } // 8.8.7-osm.222
        else // 8.8.7-osm.222
        { // 8.8.7-osm.222
          _log.Info($"Fahrplan liegt nicht unter Timetables ({zusi_timetablepath}) - Startfahrplan kommt in den Standardordner {tmpBaseFolder}"); // 8.8.7-osm.222
        } // 8.8.7-osm.222
      }

      if (!TempFahrplanDateien.DarfGeleertWerden(tmpBaseFolder, ZusiKlassenLib.Zusi.DataPath[2])) // 8.8.7-osm.222
      { // 8.8.7-osm.222
        throw new InvalidOperationException($"Der Ordner für den Startfahrplan liegt nicht im Temp-Ordner von Zusi: {tmpBaseFolder}"); // 8.8.7-osm.222
      } // 8.8.7-osm.222

      if (Directory.Exists(tmpBaseFolder))
      {
        try
        {
          DirectoryInfo di = new(tmpBaseFolder);
          di.Clear();
        }
        catch (Exception ex)
        {
          _log.Error(ex.ToString());
        }
      }

      string tmpTrainsFolder = string.Format(@"{0}{1}\", tmpBaseFolder, tmpTimeTableName);
      try
      {
        Directory.CreateDirectory(tmpTrainsFolder);
      }
      catch (Exception ex)
      {
        _log.Error(ex.ToString());
        throw;
      }

      // temporary timetable name
      DataPathType dtp = DataPathType.Unknown;
      tmpTimeTableName = string.Format("{0}{1}.fpn", tmpBaseFolder, tmpTimeTableName);
      string tmpStrippedTimeTableName = ZusiKlassenLib.Zusi.GetRelativePathOf(tmpTimeTableName, ref dtp); // 8.8.6-osm.109

      // clone temporary timetable from source
      //TimeTable testTimeTable = new(null, CurrentTimeTableFile.Root, false);
      TimeTable tmpTimeTable = new(null, timeTable, false);

      // Fahrplandatei im Buchfahrplan
      dtp = DataPathType.Unknown;
      string orgRelativeTimetableName = ZusiKlassenLib.Zusi.GetRelativePathOf(selectedTimeTableFilename, ref dtp); // 8.8.6-osm.109

      _allTimeTableTrains.Clear();
      //foreach (var g in AllTrains
      //        .Where(z => z.BelongsToTimeTable == Selected_Train.BelongsToTimeTable))
      //{
      //  _allTimeTableTrains.Add(g);
      //}
      var q = from t in timeTable.Trains
              where t.Link != null | t.Train != null
              select t;

      foreach (var train in q)
      {
        TimeTableState tts = new TimeTableState() { TimeTable = timeTable, Reference = train };

        if (tts.Reference.Link != null)
        {
          ZugDatei zd = new(tts.Reference.Link, tts.Reference.Link.Datei.FullPath);
          zd.Parse();
          Zug z = zd.Root;
          if (zd.Root != null)
          {
            z.BelongsToTimeTable = tts.TimeTable.ID;
            _allTimeTableTrains.Add(z);
          }
        }
        else
        {
          Zug z = tts.Reference.Train;
          if (z != null)
          {
            z.BelongsToTimeTable = tts.TimeTable.ID;
            _allTimeTableTrains.Add(z);
          }
        }
      }

      Zug ausgewaehlterZug = FindeAusgewaehltenZug(Selected_Train, _allTimeTableTrains); // 8.8.7-osm.222
      Dictionary<Zug, Zugkuerzung>? kuerzungen = null; // andere Zuege, die nur einen Teil ihres Laufwegs fahren // 8.8.7-osm.244
      var kuerzenInDatei = new List<(string Datei, string? Gattung, string? Nummer, Zugkuerzung Kuerzung)>(); // 8.8.7-osm.244
      HashSet<Zug>? bleiben = null; // null: Auswahl nur nach der Zeit (CheckImportance) // 8.8.7-osm.242
      string buchfahrplanKopie = ""; // Buchfahrplan des ausgewaehlten Zuges // 8.8.7-osm.246
      original_modulecount = tmpTimeTable.StrModules.Count; // 8.8.7-osm.242
      if (options.RO_trainselectioncriteria_Stations && !options.StartOnlySelectedTrain && ausgewaehlterZug != null) // 8.8.7-osm.242
      { // 8.8.7-osm.242
        try // 8.8.7-osm.242
        { // 8.8.7-osm.242
          //var auswahl = FahrplanauswahlLader.Waehle(ausgewaehlterZug, _allTimeTableTrains.ToList(), timeTable.StrModules.Select(m => m.Datei?.Dateiname), LODZugList, options.RO_vorlaufzeit, options.RO_nachlaufzeit, startstelle); // 8.8.7-osm.242 // 8.8.7-osm.244
          //var auswahl = FahrplanauswahlLader.Waehle(ausgewaehlterZug, _allTimeTableTrains.ToList(), timeTable.StrModules.Select(m => m.Datei?.Dateiname), LODZugList, options.RO_vorlaufzeit, options.RO_nachlaufzeit, startstelle, options.RO_andere_zuege_kuerzen); // 8.8.7-osm.242 // 8.8.7-osm.244 // 8.8.7-osm.245
          var auswahl = FahrplanauswahlLader.Waehle(ausgewaehlterZug, _allTimeTableTrains.ToList(), timeTable.StrModules.Select(m => m.Datei?.Dateiname), LODZugList, options.RO_vorlaufzeit, options.RO_nachlaufzeit, startstelle, options.RO_andere_zuege_kuerzen, ende); // 8.8.7-osm.245
          kuerzungen = auswahl.Kuerzungen; // 8.8.7-osm.244
          bleiben = auswahl.Zuege; // 8.8.7-osm.242
          bool noetig(StrModul m) => auswahl.AlleModule || auswahl.Module.Contains(FahrplanauswahlLader.Modulpfad(m.Datei?.Dateiname)); // 8.8.7-osm.242
          used_streckenmodule = tmpTimeTable.StrModules.Where(noetig).Select(m => Path.GetFileName(m.Datei.Dateiname)).ToList(); // zeigt der Routegraph an // 8.8.7-osm.242
          if (options.RO_trainselection_Streckenmodule) // 8.8.7-osm.242
            tmpTimeTable.StrModules.RemoveAll(m => !noetig(m)); // 8.8.7-osm.242
        } // 8.8.7-osm.242
        catch (Exception ex) // 8.8.7-osm.242
        { // 8.8.7-osm.242
          _log.Error("Fahrplanauswahl gescheitert, Züge werden nur nach der Zeit ausgewählt: " + ex); // 8.8.7-osm.242
        } // 8.8.7-osm.242
      } // 8.8.7-osm.242
      optimized_modulecount = tmpTimeTable.StrModules.Count; // 8.8.7-osm.242
      var dateien = new TempFahrplanDateien(); // 8.8.7-osm.222
      //foreach (Zug zug in _timeTableTrains)
      //foreach (Zug zug in _allTimeTableTrains) // 8.8.7-osm.222
      foreach (Zug zug in _allTimeTableTrains.OrderByDescending(z => ReferenceEquals(z, ausgewaehlterZug)).ToList()) // Zusi sucht den Zug nach der Nummer: ausgewaehlten zuerst // 8.8.7-osm.222
      {
        try
        {
          bool isImportant;
          bool istAusgewaehlt = ReferenceEquals(zug, ausgewaehlterZug); // 8.8.7-osm.222

          //if (Selected_Train.Nummer == zug.Nummer) // 8.8.7-osm.222
          if (istAusgewaehlt) // 8.8.7-osm.222
          {
            isImportant = true;
          }
          else
          {
            if (DataManager.Instance.options.StartOnlySelectedTrain)
            {
              isImportant = false;
            }
            else
            {
              //isImportant = CheckImportance(Selected_Train, zug); // 8.8.7-osm.236
              //isImportant = CheckImportance(Selected_Train, zug, startstelle?.Aufgleiszeit); // 8.8.7-osm.236 // 8.8.7-osm.242
              //isImportant = bleiben?.Contains(zug) ?? CheckImportance(Selected_Train, zug, startstelle?.Aufgleiszeit); // 8.8.7-osm.242 // 8.8.7-osm.245
              isImportant = bleiben?.Contains(zug) ?? CheckImportance(Selected_Train, zug, startstelle?.Aufgleiszeit, ende?.Zeit); // 8.8.7-osm.245
              //isImportant = true;
            }
          }

          //isImportant = Selected_Train.Nummer == zug.Nummer; // always true for selected train

          if (isImportant)
          {
            ZugDatei zd;
            string p;

            Zug tmpZug = new(null, zug);

            Datei d = tmpZug.FahrplanDatei;
            d.Dateiname = tmpStrippedTimeTableName;
            string zugFilename = zug.GetDocument().Filename;

            if (tmpZug.BuchfahrplanBMPDatei != null && zug.BuchfahrplanBMPDatei.Exists)
            {
              //string s = System.IO.Path.GetFileName(tmpZug.BuchfahrplanBMPDatei.Dateiname); // 8.8.7-osm.222
              string s = dateien.Kopie(zug.BuchfahrplanBMPDatei.FullPath); // 8.8.7-osm.222
              p = tmpTrainsFolder + s;
              dtp = DataPathType.Unknown;
              tmpZug.BuchfahrplanBMPDatei.Dateiname = Zusi.GetRelativePathOf(p, ref dtp);
              if (!System.IO.File.Exists(p))
              {
                System.IO.File.Copy(zug.BuchfahrplanBMPDatei.FullPath, p);
              }
            }

            string tmpTrainfileName;
            ZugDatei zugDatei = timeTable.GetDocument() as ZugDatei;
            if (zugDatei == null)
            {
              //string s = tmpZug.Gattung ?? ""; // 8.8.7-osm.222
              //s += tmpZug.Nummer ?? ""; // 8.8.7-osm.222
              //if (string.IsNullOrEmpty(s)) // 8.8.7-osm.222
              //{ // 8.8.7-osm.222
                //s = Guid.NewGuid().ToString("N"); // 8.8.7-osm.222
              //} // 8.8.7-osm.222
              //tmpTrainfileName = tmpTrainsFolder + s + ".trn"; // 8.8.7-osm.222
              tmpTrainfileName = tmpTrainsFolder + dateien.Zugdatei(tmpZug.Gattung, tmpZug.Nummer); // 8.8.7-osm.222
              zd = new ZugDatei(tmpTrainfileName, tmpZug);
              tmpZug.NodeName = "Zug";
            }
            else
            {
              zd = new ZugDatei(zugDatei, tmpZug);
              string s = System.IO.Path.GetFileName(zugDatei.Filename);
              tmpTrainfileName = tmpTrainsFolder + s;
            }
            dtp = DataPathType.Unknown;
            string tmpRelativeTrainfileName = Zusi.GetRelativePathOf(tmpTrainfileName, ref dtp);

            if (tmpZug.BuchfahrplanRohDatei != null && zug.BuchfahrplanRohDatei.Exists)
            {
              //string s = System.IO.Path.GetFileName(tmpZug.BuchfahrplanRohDatei.Dateiname); // 8.8.7-osm.222
              string s = dateien.Kopie(zug.BuchfahrplanRohDatei.FullPath); // 8.8.7-osm.222
              p = tmpTrainsFolder + s;
              dtp = DataPathType.Unknown;
              tmpZug.BuchfahrplanRohDatei.Dateiname = Zusi.GetRelativePathOf(p, ref dtp);

#pragma warning disable CS0162 // 8.8.6-osm.168: absichtlich abgeschalteter Code (Warnung "Unerreichbarer Code" unterdrueckt)
              if (true) //(zd == null)
              {
                System.IO.File.Copy(zug.BuchfahrplanRohDatei.FullPath, p, true);
                if (istAusgewaehlt) // 8.8.7-osm.246
                  buchfahrplanKopie = p; // 8.8.7-osm.246
              }
              else
              {
                dtp = DataPathType.Unknown;
                string orgRelativeTrainfileName = Zusi.GetRelativePathOf(zugFilename, ref dtp);

                using FileStream fs = new(zug.BuchfahrplanRohDatei.FullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                using StreamReader sr = new(fs);
                string content = sr.ReadToEnd();
                content = content.Replace(orgRelativeTimetableName, tmpStrippedTimeTableName).Replace(orgRelativeTrainfileName, tmpRelativeTrainfileName);
                // Define the BOM for UTF-8
                byte[] utf8Bom = new byte[] { 0xEF, 0xBB, 0xBF };

                using FileStream wfs = new(p, FileMode.Create, FileAccess.Write, FileShare.Read);
                // Write the BOM to the file
                wfs.Write(utf8Bom, 0, utf8Bom.Length);

                // Write the XML content
                using StreamWriter sw = new(wfs, Encoding.UTF8);
                sw.Write(content);
                sw.Flush();
              }
#pragma warning restore CS0162 // 8.8.6-osm.168
            }




            //if (Selected_Train.Nummer == zd.Root.Nummer) // check if zd is selectedtrain // 8.8.7-osm.222
            if (istAusgewaehlt) // check if zd is selectedtrain // 8.8.7-osm.222
            {
              TrainItem ti = CurrentTrainItem;
              if (ti != null && ti.IsLocoReplaced)
              {
                // search for FZGVerbandAktion in all Fahrplaneintrag and replace 2 with 1
                foreach (FahrplanEintrag fpe in zd.Root.FahrplanEintraege)
                {
                  if (fpe != null)
                  {
                    TrainSetActionType FZGVA = fpe.FzgVerbandAktion;
                    if (FZGVA == TrainSetActionType.CabChange && ti.IsLocoInFront)
                    {
                      fpe.FzgVerbandAktion = TrainSetActionType.TurnTrain;
                      FZGVA = TrainSetActionType.TurnTrain;
                    }
                  }
                }
                zd.Root.ReplaceTrain(ti.Reihung);
              }

              if (ti != null && ti.IsTrainReplaced)
              {
                if (ti.IsTrainTurned)
                {
                  //search for FZGVerbandAktion in all Fahrplaneintrag and replace 2 with 1
                  foreach (FahrplanEintrag fpe in zd.Root.FahrplanEintraege)
                  {
                    if (fpe != null)
                    {
                      TrainSetActionType FZGVA = fpe.FzgVerbandAktion;
                      if (FZGVA == TrainSetActionType.CabChange && ti.IsTrainTurned)
                      {
                        fpe.FzgVerbandAktion = TrainSetActionType.TurnTrain;
                        FZGVA = TrainSetActionType.TurnTrain;
                      }
                    }
                  }
                }
                if (ti.ReplaceReihung != null) // Stored changed train composition, no need to change composition in the train file
                {
                  zd.Root.ReplaceTrain(ti.ReplaceReihung);
                }
              }

              if (Properties.Settings.Default.StartimStillstand == 0)
              {
                zd.Root.StartSpeed = 0;
              }
            }
            //_log.Debug(string.Format("BuildTempTimeTable: {0} wird gespeichert unter {1}", zug.Gattung + zug.Nummer, tmpTrainfileName)); // 8.8.7-osm.241
            //zd.SaveAs(tmpTrainfileName); // 8.8.7-osm.241
            if (einzeldateien) // 8.8.7-osm.241
            { // 8.8.7-osm.241
              _log.Debug(string.Format("BuildTempTimeTable: {0} wird gespeichert unter {1}", zug.Gattung + zug.Nummer, tmpTrainfileName)); // 8.8.7-osm.241
              zd.SaveAs(tmpTrainfileName); // 8.8.7-osm.241
            } // 8.8.7-osm.241

            //if (zug.BuchfahrplanRohDatei?.Dateiname == Selected_Train.BuchfahrplanRohDatei?.Dateiname)
            //if (zug.Nummer == Selected_Train.Nummer) // 8.8.7-osm.222
            if (istAusgewaehlt) // 8.8.7-osm.222
            {
              result = tmpTrainfileName;
            }

            //TrainLink tl = ZusiObject.CreateNew<TrainLink>(tmpTimeTable, "Zug"); // 8.8.7-osm.241
            //tl.Datei = Datei.CreateNew(tl, tmpRelativeTrainfileName, false); // 8.8.7-osm.241
            //tmpTimeTable.Trains.Add(new TrainReference(tl)); // 8.8.7-osm.241
            if (einzeldateien) // 8.8.7-osm.241
            { // 8.8.7-osm.241
              TrainLink tl = ZusiObject.CreateNew<TrainLink>(tmpTimeTable, "Zug"); // 8.8.7-osm.241
              tl.Datei = Datei.CreateNew(tl, tmpRelativeTrainfileName, false); // 8.8.7-osm.241
              tmpTimeTable.Trains.Add(new TrainReference(tl)); // 8.8.7-osm.241
            } // 8.8.7-osm.241
            else // 8.8.7-osm.241
            { // 8.8.7-osm.241
              tmpZug.NodeName = "trn"; // so heissen Zuege, die im Fahrplan selbst stehen // 8.8.7-osm.241
              tmpTimeTable.Trains.Add(new TrainReference(tmpZug)); // 8.8.7-osm.241
            } // 8.8.7-osm.241

            //if (tmpZug.StartTime is DateTime startTime) // 8.8.7-osm.236
            //if ((istAusgewaehlt && startstelle != null ? startstelle.Aufgleiszeit : tmpZug.StartTime) is DateTime startTime) // 8.8.7-osm.236 // 8.8.7-osm.242
            bool zaehltFuerStartzeit = true; // 8.8.7-osm.242
            if (options.RO_starttime_no_decotrains) // wie bisher in BuildTempTimeTable2 // 8.8.7-osm.242
            { // 8.8.7-osm.242
              zug.CheckDecoTrain(); // 8.8.7-osm.242
              zaehltFuerStartzeit = !zug.IsDecoTrain; // 8.8.7-osm.242
            } // 8.8.7-osm.242
            Zugkuerzung? kuerzung = null; // 8.8.7-osm.244
            if (kuerzungen?.TryGetValue(zug, out kuerzung) == true) // 8.8.7-osm.244
              kuerzenInDatei.Add((einzeldateien ? tmpTrainfileName : tmpTimeTableName, zug.Gattung, zug.Nummer, kuerzung!)); // 8.8.7-osm.244
            //if (zaehltFuerStartzeit && (istAusgewaehlt && startstelle != null ? startstelle.Aufgleiszeit : tmpZug.StartTime) is DateTime startTime) // 8.8.7-osm.242 // 8.8.7-osm.244
            if (zaehltFuerStartzeit && (istAusgewaehlt && startstelle != null ? startstelle.Aufgleiszeit : kuerzung?.Aufgleiszeit ?? tmpZug.StartTime) is DateTime startTime) // 8.8.7-osm.242 // 8.8.7-osm.244
            {
              //startTime -= TimeSpan.FromMinutes(10);

              if (newStartTime == null)
              {
                newStartTime = startTime;
              }
              else if (startTime < newStartTime)
              {
                newStartTime = startTime;
              }
            }

            original_traincount = _allTimeTableTrains.Count;
            optimised_traincount = tmpTimeTable.Trains.Count;
            original_starttime = timeTable.StartTime;
            optimized_starttime = newStartTime;
            _log.Debug(string.Format("BuildTempTimeTable: {0} erstellt ", zug.Gattung + zug.Nummer));

          }
        }
        catch (Exception ex)
        {
          _log.Error(string.Format("BuildTempTimeTable: {0} \nERROR {1} ", zug.Gattung + zug.Nummer, ex.ToString()));

        }

      }
      //ZusiDisplay anpassen
      _log.Debug("BuildTempTimeTable: Anpassung ZusiDisplay wird gestartet");
      string zusiDisplayFolder = Path.Combine(CurrentTimeTableFile.Path, "ZusiDisplay");
      if (Directory.Exists(zusiDisplayFolder))
      {
        string newZusiDisplayFolder = Path.Combine(tmpBaseFolder, "ZusiDisplay");

        dtp = DataPathType.Unknown;
        string currentRelativeTimetableName = Zusi.GetRelativePathOf(CurrentTimeTableFile.Filename, ref dtp).EnsureLeadingBackslash();
        dtp = DataPathType.Unknown;
        string tmpRelativeTimetableName = Zusi.GetRelativePathOf(tmpTimeTableName, ref dtp).EnsureLeadingBackslash();

        bool needsOtherFiles = false;
        foreach (string zda in Directory.EnumerateFiles(zusiDisplayFolder, "*.zda", SearchOption.AllDirectories))
        {
          try
          {
            ZusiDisplayFile zdaFile = new(zda);
            zdaFile.Parse(true);
            ZDLine line = zdaFile.Root;
            string infrastructurdaten_str = @"..\..\Infrastrukturdaten";
            string replace_str = @"\Timetables\Deutschland\Infrastrukturdaten";

            bool dirty = false;

            line.AnnounceBasicData = line.AnnounceBasicData?.Replace(infrastructurdaten_str, replace_str);
            line.AnnounceGenericGreetingsFile = line.AnnounceGenericGreetingsFile?.Replace(infrastructurdaten_str, replace_str);
            foreach (ZDTrack track in line.Tracks)
            {
              foreach (ZDTrains trains in track.Trains)
              {
                foreach (ZDTrain train in trains.Trains)
                {
                  train.IsNeeded = true; //_trains.Find(ti => ti.IsImportant && ti.Zug.Gattung == train.Type && ti.Zug.Nummer == train.Number) != null;
                  string train_type = train.Type.Replace(" ", "_");
                  if (Selected_Train.Gattung.Contains(train_type) && Selected_Train.Nummer.Contains(train.Number))
                    FIS_available = true;
                }

                if (trains.Timetable == currentRelativeTimetableName)
                {
                  trains.Timetable = tmpRelativeTimetableName;

                  dirty = true;
                }
                trains.AnnounceGreetings = trains.AnnounceGreetings?.Replace(infrastructurdaten_str, replace_str);
                trains.AnnounceNextStopFile = trains.AnnounceNextStopFile?.Replace(infrastructurdaten_str, replace_str);
                trains.AnnounceTrainType = trains.AnnounceTrainType?.Replace(infrastructurdaten_str, replace_str);
              }

              if (dirty)
              {
                if (!Directory.Exists(newZusiDisplayFolder))
                {
                  Directory.CreateDirectory(newZusiDisplayFolder);
                }

                string newZdaName = $"{newZusiDisplayFolder.EnsureTrailingBackslash()}{Path.GetFileNameWithoutExtension(tmpTimeTableName)}.zda";
                zdaFile.SaveAs(newZdaName);

                needsOtherFiles = true;
              }
            }
          }
          catch (Exception ex)
          {
            _log.Error(ex.ToString());
          }
        }

        if (needsOtherFiles)
        {
          DirectoryInfo dir = new(zusiDisplayFolder);
          FileInfo[] files = dir.GetFiles();
          foreach (FileInfo file in files)
          {
            if (file.Extension.ToLower() == ".zda")
            {
              continue;
            }

            string target = Path.Combine(newZusiDisplayFolder, file.Name);
            file.CopyTo(target, false);
          }
        }
      }
      _log.Debug("BuildTempTimeTable: Anpassung ZusiDisplay wurde abgeschlossen");
      //set new start time
      _log.Debug(string.Format("BuildTempTimeTable: Set new start time {0} ", newStartTime.HasValue ? newStartTime.Value.ToString("yyyy-MM-dd HH:mm") : "null"));
      tmpTimeTable.StartTime = newStartTime;

      // save temporary timetable file
      //TimeTableFile CurrentTimeTableFile = timeTable.Parent as TimeTableFile;
      TimeTableFile tmpTimeTableFile = new(CurrentTimeTableFile, tmpTimeTable);
      //tmpTimeTableFile.Encoding = Encoding.UTF8;
      tmpTimeTableFile.Encoding = new UTF8Encoding(true);
      try
      {
        tmpTimeTableFile.SaveAs(tmpTimeTableName);
      }
      catch (Exception ex)
      {
        _log.Error(ex.ToString());
        result = "";
        MessageBox.Show(ex.Message, LocalizationManager.Translate("Die Timetable kann nicht gespeichert werden"), MessageBoxButton.OK, MessageBoxImage.Error);
      }

      if (result != "") // 8.8.7-osm.244
        foreach (var gruppe in kuerzenInDatei.GroupBy(k => k.Datei)) // 8.8.7-osm.244
        { // 8.8.7-osm.244
          var fehlend = StartAbSignal.KuerzeAndere(gruppe.Key, gruppe.Select(k => (k.Gattung, k.Nummer, k.Kuerzung))); // 8.8.7-osm.244
          if (fehlend.Count > 0) // 8.8.7-osm.244
            _log.Error($"BuildTempTimeTable: Züge konnten nicht gekürzt werden: {string.Join(", ", fehlend)}"); // 8.8.7-osm.244
        } // 8.8.7-osm.244

      // hier liegen die Zuege nur als Dateien vor: Auswahl und Anfangszeit richten sich schon nach der Startstelle, gekuerzt wird die Datei // 8.8.7-osm.236
      //if (startstelle != null && result != "") // 8.8.7-osm.236 // 8.8.7-osm.245
      if ((startstelle != null || ende != null) && result != "") // 8.8.7-osm.245
        //StartAbSignal.KuerzeDateien(new[] { tmpTimeTableName, result }, Selected_Train.Gattung, Selected_Train.Nummer, startstelle); // 8.8.7-osm.236 // 8.8.7-osm.245
        StartAbSignal.KuerzeDateien(new[] { tmpTimeTableName, result }, Selected_Train.Gattung, Selected_Train.Nummer, startstelle, ende); // 8.8.7-osm.245
      ZusiLiveDaten.LaufwegAmStart = 0; // 8.8.7-osm.246
      if ((startstelle != null || ende != null) && result != "" && ausgewaehlterZug != null) // 8.8.7-osm.246
      { // 8.8.7-osm.246
        try // 8.8.7-osm.246
        { // 8.8.7-osm.246
          ZusiLiveDaten.LaufwegAmStart = FahrplanauswahlLader.KuerzeBuchfahrplan(buchfahrplanKopie, ausgewaehlterZug, timeTable.StrModules.Select(m => m.Datei?.Dateiname), startstelle, ende) ?? 0; // 8.8.7-osm.246
        } // 8.8.7-osm.246
        catch (Exception ex) // die Fahrt klappt auch mit dem ganzen Buchfahrplan // 8.8.7-osm.246
        { // 8.8.7-osm.246
          _log.Error("Buchfahrplan konnte nicht an den Abschnitt angepasst werden: " + ex); // 8.8.7-osm.246
        } // 8.8.7-osm.246
      } // 8.8.7-osm.246

      // mit Fahrplan im Ganzen starten, wenn es sich um einen integrierten Fahrplan handelt
      if (result == null)
      {
        result = tmpTimeTableName;
      }

      //TransferServer.Instance.TransferDirectory(tmpBaseFolder, ZDStartParameter);
      tempTimeTableFilename = tmpTimeTableName;
      return result;
    }


    //public string BuildTempTrain(ZusiCLIProject.FileLibrary.Zusi3.Zug Selected_Train, ZusiCLIProject.FileLibrary.Zusi3.Zug zug, string tmpStrippedTimeTableName, string tmpTrainsFolder, ZusiFdl2 fdl2, List<string> seltrain_usedmodules) // 8.8.7-osm.222
    // 8.8.7-osm.243: nicht mehr benutzt, die Auswahl macht BuildTempTimeTable mit FahrplanauswahlLader
    //public string BuildTempTrain(ZusiCLIProject.FileLibrary.Zusi3.Zug Selected_Train, ZusiCLIProject.FileLibrary.Zusi3.Zug zug, bool istAusgewaehlt, TempFahrplanDateien dateien, string tmpStrippedTimeTableName, string tmpTrainsFolder, ZusiFdl2 fdl2, List<string> seltrain_usedmodules) // 8.8.7-osm.222
    //{
    //  _log.Debug("BuildTempTrain called for Selected_Train=" + (Selected_Train != null ? Selected_Train.Nummer : "null") + " and zug=" + (zug != null ? zug.Nummer : "null"));
    //  try
    //  {
    //    DataPathType dtp;
    //    bool isImportant;
    //    string tmpTrainfileName = "";

    //    //if (Selected_Train.Nummer == zug.Nummer) // 8.8.7-osm.222
    //    if (istAusgewaehlt) // 8.8.7-osm.222
    //    {
    //      isImportant = true;
    //    }
    //    else
    //    {
    //      if (DataManager.Instance.options.StartOnlySelectedTrain)
    //      {
    //        isImportant = false;
    //      }
    //      else
    //      {
    //        isImportant = CheckImportance2(Selected_Train, zug, fdl2, seltrain_usedmodules);
    //      }
    //    }

    //    if (isImportant)
    //    {
    //      string destinationfilename;

    //      zug.Datei.Dateiname = tmpStrippedTimeTableName; // Filename of fpn file the train file belongs to


    //      /*********************************************************
    //       * kopiere Buchfahrplandatei, wenn vorhanden
    //       *********************************************************/

    //      if (zug.BuchfahrplanRohDatei != null && zug.BuchfahrplanRohDatei.Exists())
    //      {
    //        dtp = ZusiKlassenLib.DataPathType.Unknown; // 8.8.6-osm.109
    //        string sourcefilename = ZusiKlassenLib.Zusi.GetAbsolutePathOf(zug.BuchfahrplanRohDatei.Dateiname, ref dtp); // 8.8.6-osm.109
    //        //destinationfilename = tmpTrainsFolder + zug.BuchfahrplanRohDatei.NameOnly; // 8.8.7-osm.222
    //        destinationfilename = tmpTrainsFolder + dateien.Kopie(sourcefilename); // 8.8.7-osm.222

    //        try
    //        {
    //          System.IO.File.Copy(sourcefilename, destinationfilename, true);
    //        }
    //        catch (Exception ex)
    //        {
    //          _log.Error(string.Format("Error copying BuchfahrplanRohDatei from {0} to {1}: {2}", sourcefilename, destinationfilename, ex.ToString()));
    //        }

    //        dtp = DataPathType.Unknown;
    //        zug.BuchfahrplanRohDatei.Dateiname = Zusi.GetRelativePathOf(destinationfilename, ref dtp);
    //      }

    //      //string s = zug.Gattung ?? ""; // 8.8.7-osm.222
    //      //s += zug.Nummer ?? ""; // 8.8.7-osm.222
    //      //if (string.IsNullOrEmpty(s)) // 8.8.7-osm.222
    //      //{ // 8.8.7-osm.222
    //        //s = Guid.NewGuid().ToString("N"); // 8.8.7-osm.222
    //      //} // 8.8.7-osm.222
    //      //tmpTrainfileName = tmpTrainsFolder + s + ".trn"; // 8.8.7-osm.222
    //      tmpTrainfileName = tmpTrainsFolder + dateien.Zugdatei(zug.Gattung, zug.Nummer); // 8.8.7-osm.222

    //      /****************************************************************
    //       *  Anpassungen am Zug, wenn es sich um den ausgewählten Zug handelt
    //       *  (z.B. Ersatzlok, Ersatzzug, Start im Stillstand)
    //       ****************************************************************/


    //      //if (Selected_Train.Nummer == zug.Nummer) // check if zd is selectedtrain // 8.8.7-osm.222
    //      if (istAusgewaehlt) // check if zd is selectedtrain // 8.8.7-osm.222
    //      {
    //        TrainItem ti = CurrentTrainItem;
    //        if (ti != null && ti.IsLocoReplaced)
    //        {
    //          // search for FZGVerbandAktion in all Fahrplaneintrag and replace 2 with 1
    //          foreach (ZusiCLIProject.FileLibrary.Zusi3.Zug.FahrplanEintrag fpe in zug.Eintraege)
    //          {
    //            if (fpe != null)
    //            {
    //              int FZGVA = fpe.FzgVerbandAktion;
    //              if (FZGVA == 2 /*TrainSetActionType.CabChange*/ && ti.IsLocoInFront)
    //              {
    //                fpe.FzgVerbandAktion = 1; // TrainSetActionType.TurnTrain;
    //                FZGVA = 1; // TrainSetActionType.TurnTrain;
    //              }
    //            }
    //          }
    //          _log.Debug(string.Format("BuildTempTrain: Train {0} is loco replaced. Replacing loco in train file.", zug.Gattung + zug.Nummer));
    //          zug.ReplaceTrain(ti.Reihung);
    //        }

    //        if (ti != null && ti.IsTrainReplaced)
    //        {
    //          if (ti.IsTrainTurned)
    //          {
    //            //search for FZGVerbandAktion in all Fahrplaneintrag and replace 2 with 1
    //            foreach (ZusiCLIProject.FileLibrary.Zusi3.Zug.FahrplanEintrag fpe in zug.Eintraege)
    //            {
    //              if (fpe != null)
    //              {
    //                int FZGVA = fpe.FzgVerbandAktion;
    //                if (FZGVA == 2 /*TrainSetActionType.CabChange*/ && ti.IsTrainTurned)
    //                {
    //                  fpe.FzgVerbandAktion = 1; // TrainSetActionType.TurnTrain;
    //                  FZGVA = 1; // TrainSetActionType.TurnTrain;
    //                }
    //              }
    //            }
    //          }
    //          _log.Debug(string.Format("BuildTempTrain: Train {0} is train replaced. Replacing train in train file.", zug.Gattung + zug.Nummer));
    //          zug.ReplaceTrain(ti.ReplaceReihung);
    //        }
    //        if (Properties.Settings.Default.StartimStillstand == 0)
    //        {
    //          //zug.spAnfang = 0; //zd.Root.StartSpeed = 0;
    //          //foreach (XmlAttribute xmlAttribute in zug.Attributes)
    //          //{
    //          //  if (xmlAttribute is XmlAttribute attr && attr.Name == "spAnfang")
    //          //  {
    //          //    xmlAttribute.Value = "0";
    //          //  }
    //          //}

    //          var spAttr = zug.Attributes.OfType<XmlAttribute>().FirstOrDefault(a => a.Name == "spAnfang");
    //          if (spAttr is not null)
    //          {
    //            spAttr.Value = "0";
    //          }
    //        }
    //      }
    //    }
    //    return tmpTrainfileName;
    //  }
    //  catch (Exception ex)
    //  {
    //    _log.Error(string.Format("BuildTempTrain: {0} \nERROR {1} ", zug.Gattung + zug.Nummer, ex.ToString()));
    //    return "";
    //  }
    //}
    // Ende 8.8.7-osm.243

    public class LoadingFrameworkSystemWpfImpl : ILoadingFrameworkHelperMethods<int>
    {
      public int LinesTotal { get; set; }

      public int ItemAdder(string s)
      {
        ++this.LinesTotal;
        Console.WriteLine(s);
        return this.LinesTotal - 1;
      }

      public int ItemUpdater(string nw, string ol, int oi)
      {
        //Console.CursorTop -= this.LinesTotal - oi;
        //Console.CursorLeft = 0;
        //while (nw.Length < ol.Length)
        //  nw += " ";
        //Console.Write(nw);
        //Console.CursorLeft = 0;
        //Console.CursorTop += this.LinesTotal - oi;
        return oi;
      }

      public void ItemFinished(string nw, int oi)
      {
        //Console.CursorTop -= this.LinesTotal - oi;
        //Console.CursorLeft = nw.Length;
        //Console.Write(" OK");
        //Console.CursorLeft = 0;
        //Console.CursorTop += this.LinesTotal - oi;
      }
    }

    //---------------------------------------------------------------------
    // Version using the F.Schn. xml-parser
    //public string BuildTempTimeTable2(ZusiKlassenLib.Fahrplan.Zug Selected_Train, TimeTable timeTable, out string tempTimeTableFilename) // 8.8.6-osm.109 // 8.8.7-osm.236
    // 8.8.7-osm.243: nicht mehr benutzt, die Auswahl macht BuildTempTimeTable mit FahrplanauswahlLader
    //public string BuildTempTimeTable2(ZusiKlassenLib.Fahrplan.Zug Selected_Train, TimeTable timeTable, out string tempTimeTableFilename, Startstelle? startstelle = null) // 8.8.7-osm.236
    //{
    //  _log.Debug("BuildTempTimeTable2 called for Selected_Train=" + (Selected_Train != null ? Selected_Train.Nummer : "null") + " and timeTable=" + (timeTable != null ? timeTable.Name : "null"));
    //  string result = null;
    //  DateTime? newStartTime = null;
    //  _log.Debug(string.Format("BuildTempTimeTable for Train: {0} started", Selected_Train.ToString()));
    //  // create temporary timetable folder

    //  string tmpBaseFolder = Zusi.DataPath[2] + @"Temp\ZusiStart\TempTimetable\";

    //  TimeTableFile? CurrentTimeTableFile = timeTable.Parent as TimeTableFile;
    //  string timetable_pathfilename = CurrentTimeTableFile.Filename;
    //  DataPathType dtp1 = DataPathType.Unknown;
    //  string zusi_timetablepathfilename = Zusi.GetRelativePathOf(timetable_pathfilename, ref dtp1);

    //  string selectedTrainFilename = Selected_Train.GetDocument().Filename;
    //  string selectedTimeTableFilename = timeTable.GetDocument().Filename;
    //  string tmpTimeTableName = "ZusiStartTempTimeTable";
    //  if (DataManager.Instance.options.RemoteTrackingSupport)
    //  {
    //    string timetable_filename = Path.GetFileNameWithoutExtension(timetable_pathfilename);
    //    string zusi_timetablepath = Path.GetDirectoryName(zusi_timetablepathfilename);
    //    //string zusi_temp_timetablepath = zusi_timetablepath.Replace("Timetables", "Temp"); // 8.8.7-osm.222
    //    //tmpBaseFolder = Zusi.DataPath[2] + zusi_temp_timetablepath + "\\"; // 8.8.7-osm.222
    //    //tmpTimeTableName = timetable_filename; // 8.8.7-osm.222
    //    string? zusi_temp_timetablepath = TempFahrplanDateien.TempOrdnerZu(zusi_timetablepath); // 8.8.7-osm.222
    //    if (zusi_temp_timetablepath != null) // 8.8.7-osm.222
    //    { // 8.8.7-osm.222
    //      tmpBaseFolder = Zusi.DataPath[2] + zusi_temp_timetablepath + "\\"; // 8.8.7-osm.222
    //      tmpTimeTableName = timetable_filename; // 8.8.7-osm.222
    //    } // 8.8.7-osm.222
    //    else // 8.8.7-osm.222
    //    { // 8.8.7-osm.222
    //      _log.Info($"Fahrplan liegt nicht unter Timetables ({zusi_timetablepath}) - Startfahrplan kommt in den Standardordner {tmpBaseFolder}"); // 8.8.7-osm.222
    //    } // 8.8.7-osm.222
    //  }

    //  if (!TempFahrplanDateien.DarfGeleertWerden(tmpBaseFolder, ZusiKlassenLib.Zusi.DataPath[2])) // 8.8.7-osm.222
    //  { // 8.8.7-osm.222
    //    throw new InvalidOperationException($"Der Ordner für den Startfahrplan liegt nicht im Temp-Ordner von Zusi: {tmpBaseFolder}"); // 8.8.7-osm.222
    //  } // 8.8.7-osm.222

    //  if (Directory.Exists(tmpBaseFolder))
    //  {
    //    try
    //    {
    //      DirectoryInfo di = new(tmpBaseFolder);
    //      di.Clear();
    //    }
    //    catch (Exception ex)
    //    {
    //      _log.Error(ex.ToString());
    //    }
    //  }

    //  string tmpTrainsFolder = string.Format(@"{0}{1}\", tmpBaseFolder, tmpTimeTableName);
    //  try
    //  {
    //    Directory.CreateDirectory(tmpTrainsFolder);
    //  }
    //  catch (Exception ex)
    //  {
    //    _log.Error(ex.ToString());
    //    throw;
    //  }

    //  // temporary timetable name
    //  DataPathType dtp = DataPathType.Unknown;
    //  tmpTimeTableName = string.Format("{0}{1}.fpn", tmpBaseFolder, tmpTimeTableName);
    //  string tmpStrippedTimeTableName = Zusi.GetRelativePathOf(tmpTimeTableName, ref dtp);

    //  /***************************************************
    //   * Test Loading Framework
    //   * ************************************************/
    //  _log.Debug("BuildTempTimeTable2: Test Loading Framework");
    //  string relPfad = zusi_timetablepathfilename;
    //  var lFr = new ZusiCLIProject.FileLibrary.Zusi3.ZusiFdl.LoadingFramework<int>();
    //  lFr.DataDirs = ZusiCLIProject.FileLibrary.Zusi3.Datei.GetZusiDataDirs();
    //  //lFr.FahrplanPfade = new string[] { relPfad };
    //  lFr.FahrplanPfade = [relPfad];
    //  var intHelper = new LoadingFrameworkSystemWpfImpl();
    //  ZusiCLIProject.FileLibrary.Zusi3.ZusiFdl.ZusiFdl2 fdl2 = null;
    //  try
    //  {
    //    lFr.InitItems(intHelper.ItemAdder);
    //    lFr.StartLoading(intHelper.ItemUpdater, intHelper.ItemFinished);
    //    fdl2 = lFr.Fdl2;
    //    _log.Debug(string.Format("BuildTempTimeTable2: Test Loading Framework finished. Loaded {0} lines.", intHelper.LinesTotal));
    //  }
    //  catch (Exception ex)
    //  {
    //    fdl2 = null;
    //    _log.Error("BuildTempTimeTable2: Test Loading Framework failed." + ex.ToString());
    //    if (ex.InnerException != null)
    //    {
    //      _log.Fatal("Inner Exception:");
    //      //_log.Fatal(ex.InnerException.ToString); // 8.8.6-osm.168
    //      _log.Fatal(ex.InnerException.ToString()); // 8.8.6-osm.168
    //      _log.Fatal(ex.InnerException.StackTrace);
    //    }
    //  }


    //  // clone temporary timetable from source
    //  //TimeTable testTimeTable = new(null, CurrentTimeTableFile.Root, false);
    //  //TimeTable tmpTimeTable = new(null, timeTable, false);
    //  var buffer = new Dictionary<string, ZusiCLIProject.FileLibrary.Zusi3.Zusi>(System.StringComparer.InvariantCulture);
    //  var fpnDatei = ZusiCLIProject.FileLibrary.Zusi3.Datei.CreateAndLoad(selectedTimeTableFilename, ZusiCLIProject.FileLibrary.Zusi3.Datei.GetZusiDataDirs(), buffer);
    //  var fpnDateiContent = fpnDatei.Content;

    //  // Fahrplandatei im Buchfahrplan
    //  dtp = DataPathType.Unknown;
    //  string orgRelativeTimetableName = Zusi.GetRelativePathOf(selectedTimeTableFilename, ref dtp);


    //  //****************************************
    //  // get all trains that are included in the timetable: selectedTimeTableFilename
    //  //****************************************

    //  ZusiCLIProject.FileLibrary.Zusi3.Fahrplan selectedtimetable = fpnDatei.Content.Fahrplaene.FirstOrDefault();
    //  ZusiCLIProject.FileLibrary.Zusi3.Fahrplan.Zugdateieintrag[] train_list = selectedtimetable.Zugdateien;
    //  ZusiCLIProject.FileLibrary.Zusi3.Zug[] zug_list = fpnDateiContent.Fahrplaene.FirstOrDefault()?.ZugdateienDirekt;

    //  var new_traineintrag_list = new List<ZusiCLIProject.FileLibrary.Zusi3.Fahrplan.Zugdateieintrag>();
    //  var new_zug_list = new List<ZusiCLIProject.FileLibrary.Zusi3.Zug>();

    //  /****************************************
    //   * loop through all trains of the timetable and check importance
    //   * if important: create temp train file and add to temp timetable
    //   * if not important: remove from timetable
    //   *****************************************/
    //  _log.Debug("BuildTempTimeTable2: Loop through all trains of the timetable and check importance");
    //  string selectedTrainfile = Selected_Train.GetDocument().Filename;
    //  ZusiCLIProject.FileLibrary.Zusi3.Datei selectedzugDatei = ZusiCLIProject.FileLibrary.Zusi3.Datei.CreateAndLoad(selectedTrainfile, ZusiCLIProject.FileLibrary.Zusi3.Datei.GetZusiDataDirs(), buffer);
    //  ZusiCLIProject.FileLibrary.Zusi3.Zug selectedzug = selectedzugDatei.Content.Zuege.FirstOrDefault();

    //  if (selectedzug == null)
    //  {
    //    // Selected train not found - integrated timetable
    //    // search train in zug_list
    //    //foreach (ZusiCLIProject.FileLibrary.Zusi3.Zug zug in zug_list) // 8.8.7-osm.222
    //    //{ // 8.8.7-osm.222
    //      //if (zug.Nummer == Selected_Train.Nummer) // 8.8.7-osm.222
    //      //{ // 8.8.7-osm.222
    //        //selectedzug = zug; // 8.8.7-osm.222
    //        //break; // 8.8.7-osm.222
    //      //} // 8.8.7-osm.222
    //    //} // 8.8.7-osm.222
    //    // bei gleicher Nummer entscheiden Gattung und Startzeit
    //    selectedzug = zug_list.Where(z => z.Nummer == Selected_Train.Nummer) // 8.8.7-osm.222
    //                          .OrderByDescending(z => (z.Gattung ?? "") == (Selected_Train.Gattung ?? "")) // 8.8.7-osm.222
    //                          .ThenByDescending(z => z.GetStartTime() == Selected_Train.StartTime) // 8.8.7-osm.222
    //                          .FirstOrDefault(); // 8.8.7-osm.222
    //  }
    //  //DateTime? selectedzug_starttime = selectedzug.GetStartTime();
    //  //DateTime? selectedzug_endtime = selectedzug.GetEndTime();

    //  // Fahrt ab Signal: zuerst kuerzen, damit Zuege, Module und Anfangszeit zum gekuerzten Zuglauf passen // 8.8.7-osm.236
    //  if (startstelle != null && !selectedzug.Kuerze(startstelle)) // 8.8.7-osm.236
    //    throw new InvalidOperationException($"Zug {Selected_Train.Gattung} {Selected_Train.Nummer} passt nicht zur Startstelle {startstelle.Betriebsstelle} {startstelle.Signal}."); // 8.8.7-osm.236
    //  DateTime? Selected_Aufgleiszeit = selectedzug.GetAufgleiszeit();
    //  DateTime? Selected_Abgleiszeit = selectedzug.GetAbgleiszeit();
    //  if (Selected_Aufgleiszeit != null)
    //    Selected_Aufgleiszeit = Selected_Aufgleiszeit.Value.AddMinutes(-DataManager.Instance.options.RO_vorlaufzeit);
    //  if (Selected_Abgleiszeit != null)
    //    Selected_Abgleiszeit = Selected_Abgleiszeit.Value.AddMinutes(DataManager.Instance.options.RO_nachlaufzeit);


    //  DateTime? Selected_StartTime = selectedzug.GetStartTime();
    //  List<string> all_used_modules;
    //  List<string> seltrain_usedmodules = selectedzug.getusedmodules(fdl2, Selected_Aufgleiszeit, Selected_Abgleiszeit, out all_used_modules, includeneigboringmodules: true);

    //  used_streckenmodule = seltrain_usedmodules; // all_used_modules;

    //  var dateien = new TempFahrplanDateien(); // 8.8.7-osm.222
    //  // ausgewaehlten Zug am Dateipfad erkennen, die Nummer kann mehrfach vorkommen; ohne Treffer wie bisher an der Nummer
    //  bool zugdateiGefunden = train_list.Any(t => GleicheDatei(t.Datei.Dateiname, selectedTrainfile)); // 8.8.7-osm.222

    //  foreach (ZusiCLIProject.FileLibrary.Zusi3.Fahrplan.Zugdateieintrag train in train_list)
    //  {
    //    string trainfile = train.Datei.Dateiname;

    //    ZusiCLIProject.FileLibrary.Zusi3.Datei zugDatei = ZusiCLIProject.FileLibrary.Zusi3.Datei.CreateAndLoad(trainfile, ZusiCLIProject.FileLibrary.Zusi3.Datei.GetZusiDataDirs(), buffer);
    //    //var z = zugDatei.Content;
    //    ZusiCLIProject.FileLibrary.Zusi3.Zug zug = zugDatei.Content.Zuege.FirstOrDefault();

    //    try
    //    {
    //      //string tmpTrainfileName = BuildTempTrain(selectedzug, zug, tmpStrippedTimeTableName, tmpTrainsFolder, fdl2, seltrain_usedmodules); // 8.8.7-osm.222
    //      bool istAusgewaehlt = zugdateiGefunden ? GleicheDatei(trainfile, selectedTrainfile) : !zug_list.Contains(selectedzug) && zug.Nummer == Selected_Train.Nummer; // 8.8.7-osm.222
    //      if (startstelle != null && istAusgewaehlt && !ReferenceEquals(zug, selectedzug)) // dieselbe Datei, aber ein eigenes Objekt // 8.8.7-osm.236
    //        zug.Kuerze(startstelle); // 8.8.7-osm.236
    //      string tmpTrainfileName = BuildTempTrain(selectedzug, zug, istAusgewaehlt, dateien, tmpStrippedTimeTableName, tmpTrainsFolder, fdl2, seltrain_usedmodules); // 8.8.7-osm.222
    //      if (!string.IsNullOrEmpty(tmpTrainfileName))
    //      {
    //        train.Datei.Dateiname = tmpTrainfileName;

    //        //if (zug.Nummer == Selected_Train.Nummer) // 8.8.7-osm.222
    //        if (istAusgewaehlt) // 8.8.7-osm.222
    //        {
    //          result = tmpTrainfileName;
    //        }

    //        if (!zug.IsDecoTrain() || !DataManager.Instance.options.RO_starttime_no_decotrains)
    //        {
    //          //if (zug.GetStartTime() is DateTime startTime) // 8.8.7-osm.236
    //          if ((istAusgewaehlt && startstelle != null ? startstelle.Aufgleiszeit : zug.GetStartTime()) is DateTime startTime) // 8.8.7-osm.236
    //          {
    //            //startTime -= TimeSpan.FromMinutes(10);

    //            if (newStartTime == null)
    //            {
    //              newStartTime = startTime;
    //            }
    //            else if (startTime < newStartTime)
    //            {
    //              newStartTime = startTime;
    //            }
    //          }
    //        }
    //        //new_zug_list.Add(zug); // 8.8.7-osm.222
    //        new_zug_list.Insert(istAusgewaehlt ? 0 : new_zug_list.Count, zug); // Zusi sucht den Zug nach der Nummer: ausgewaehlten zuerst // 8.8.7-osm.222

    //        _log.Debug(string.Format("BuildTempTimeTable: {0} erstellt ", zug.Gattung + zug.Nummer));

    //      }
    //    }
    //    catch (Exception ex)
    //    {
    //      _log.Error(string.Format("BuildTempTimeTable: {0} \nERROR {1} ", zug.Gattung + zug.Nummer, ex.ToString()));
    //    }
    //  }

    //  /****************************************
    // * loop through all integrated trains of the timetable and check importance
    // * if important: update train data and add to temp timetable
    // * if not important: remove from timetable
    // *****************************************/
    //  _log.Debug("BuildTempTimeTable2: Loop through all integrated trains of the timetable and check importance");


    //  foreach (ZusiCLIProject.FileLibrary.Zusi3.Zug zug in zug_list)
    //  {
    //    try
    //    {
    //      //string tmpTrainfileName = BuildTempTrain(selectedzug, zug, tmpStrippedTimeTableName, tmpTrainsFolder, lFr.Fdl2, seltrain_usedmodules); // 8.8.7-osm.222
    //      bool istAusgewaehlt = ReferenceEquals(zug, selectedzug); // 8.8.7-osm.222
    //      string tmpTrainfileName = BuildTempTrain(selectedzug, zug, istAusgewaehlt, dateien, tmpStrippedTimeTableName, tmpTrainsFolder, lFr.Fdl2, seltrain_usedmodules); // 8.8.7-osm.222
    //      if (!string.IsNullOrEmpty(tmpTrainfileName))
    //      {
    //        //if (zug.Nummer == Selected_Train.Nummer) // 8.8.7-osm.222
    //        if (istAusgewaehlt) // 8.8.7-osm.222
    //        {
    //          result = tmpTrainfileName;
    //        }
    //        if (!zug.IsDecoTrain() || !DataManager.Instance.options.RO_starttime_no_decotrains)
    //        {
    //          //if (zug.GetStartTime() is DateTime startTime) // 8.8.7-osm.236
    //          if ((istAusgewaehlt && startstelle != null ? startstelle.Aufgleiszeit : zug.GetStartTime()) is DateTime startTime) // 8.8.7-osm.236
    //          {
    //            //startTime -= TimeSpan.FromMinutes(10);

    //            if (newStartTime == null)
    //            {
    //              newStartTime = startTime;
    //            }
    //            else if (startTime < newStartTime)
    //            {
    //              newStartTime = startTime;
    //            }
    //          }
    //        }
    //        _log.Debug(string.Format("BuildTempTimeTable: {0} erstellt ", zug.Gattung + zug.Nummer));
    //        //new_zug_list.Add(zug); // 8.8.7-osm.222
    //        new_zug_list.Insert(istAusgewaehlt ? 0 : new_zug_list.Count, zug); // 8.8.7-osm.222
    //      }
    //    }
    //    catch (Exception ex)
    //    {
    //      _log.Error(string.Format("BuildTempTimeTable: {0} \nERROR {1} ", zug.Gattung + zug.Nummer, ex.ToString()));
    //    }
    //  }

    //  // der ausgewaehlte Zug steht vorn; fehlt er oder ist er nicht gekuerzt, uebernimmt BuildTempTimeTable // 8.8.7-osm.236
    //  if (startstelle != null && new_zug_list.FirstOrDefault()?.FahrstrName != startstelle.Fahrstrasse) // 8.8.7-osm.236
    //    throw new InvalidOperationException($"Zug {Selected_Train.Gattung} {Selected_Train.Nummer} wurde nicht ab {startstelle.Betriebsstelle} {startstelle.Signal} gekürzt."); // 8.8.7-osm.236

    //  original_traincount = train_list.Length + zug_list.Length;
    //  optimised_traincount = new_zug_list.Count;
    //  original_starttime = timeTable.StartTime;
    //  optimized_starttime = newStartTime;

    //  // Delete all zugdatei entries. The temp train files will be added as new ZugdateiDirekt entries, because the Zugdatei entries would point to the original train files which is not wanted.
    //  _log.Debug("BuildTempTimeTable2: Update timetable with new train files");
    //  selectedtimetable.Zugdateien = Array.Empty<ZusiCLIProject.FileLibrary.Zusi3.Fahrplan.Zugdateieintrag>();
    //  selectedtimetable.ZugdateienDirekt = new_zug_list.ToArray();

    //  /****************************************
    //   * loop through all streckendateien of the timetable and check if they are used by the important trains
    //   * if used: keep in timetable
    //   * if not used: remove from timetable
    //   *****************************************/
    //  _log.Debug("BuildTempTimeTable2: Loop through all streckendateien of the timetable and check if they are used by the important trains");
    //  original_modulecount = selectedtimetable.Streckendateien.Count();

    //  if (DataManager.Instance.options.RO_trainselectioncriteria_Stations && DataManager.Instance.options.RO_trainselection_Streckenmodule)
    //  {
    //    if (used_streckenmodule.Count() > 0)
    //    {
    //      List<ZusiCLIProject.FileLibrary.Zusi3.Fahrplan.Streckendateieintrag> new_streckendatei_list = [];
    //      foreach (ZusiCLIProject.FileLibrary.Zusi3.Fahrplan.Streckendateieintrag sde in selectedtimetable.Streckendateien)
    //      {
    //        if (used_streckenmodule.Contains(sde.Datei.NameOnly))
    //        {
    //          new_streckendatei_list.Add(sde);
    //        }
    //      }
    //      selectedtimetable.Streckendateien = new_streckendatei_list.ToArray();
    //    }
    //  }
    //  optimized_modulecount = selectedtimetable.Streckendateien.Count();

    //  //ZusiDisplay anpassen
    //  _log.Debug("BuildTempTimeTable2: Anpassung ZusiDisplay wird gestartet");
    //  string zusiDisplayFolder = Path.Combine(CurrentTimeTableFile.Path, "ZusiDisplay");
    //  if (Directory.Exists(zusiDisplayFolder))
    //  {
    //    string newZusiDisplayFolder = Path.Combine(tmpBaseFolder, "ZusiDisplay");

    //    dtp = DataPathType.Unknown;
    //    string currentRelativeTimetableName = Zusi.GetRelativePathOf(CurrentTimeTableFile.Filename, ref dtp).EnsureLeadingBackslash();
    //    dtp = DataPathType.Unknown;
    //    string tmpRelativeTimetableName = Zusi.GetRelativePathOf(tmpTimeTableName, ref dtp).EnsureLeadingBackslash();

    //    bool needsOtherFiles = false;
    //    foreach (string zda in Directory.EnumerateFiles(zusiDisplayFolder, "*.zda", SearchOption.AllDirectories))
    //    {
    //      try
    //      {
    //        ZusiDisplayFile zdaFile = new(zda);
    //        zdaFile.Parse(true);
    //        ZDLine line = zdaFile.Root;
    //        string infrastructurdaten_str = @"..\..\Infrastrukturdaten";
    //        string replace_str = @"\Timetables\Deutschland\Infrastrukturdaten";

    //        bool dirty = false;

    //        line.AnnounceBasicData = line.AnnounceBasicData?.Replace(infrastructurdaten_str, replace_str);
    //        line.AnnounceGenericGreetingsFile = line.AnnounceGenericGreetingsFile?.Replace(infrastructurdaten_str, replace_str);
    //        foreach (ZDTrack track in line.Tracks)
    //        {
    //          foreach (ZDTrains trains in track.Trains)
    //          {
    //            foreach (ZDTrain train1 in trains.Trains)
    //            {
    //              train1.IsNeeded = true; //_trains.Find(ti => ti.IsImportant && ti.Zug.Gattung == train.Type && ti.Zug.Nummer == train.Number) != null;
    //              string train_type = train1.Type.Replace(" ", "_");
    //              if (Selected_Train.Gattung.Contains(train_type) && Selected_Train.Nummer.Contains(train1.Number))
    //                FIS_available = true;
    //            }

    //            if (trains.Timetable == currentRelativeTimetableName)
    //            {
    //              trains.Timetable = tmpRelativeTimetableName;

    //              dirty = true;
    //            }
    //            trains.AnnounceGreetings = trains.AnnounceGreetings?.Replace(infrastructurdaten_str, replace_str);
    //            trains.AnnounceNextStopFile = trains.AnnounceNextStopFile?.Replace(infrastructurdaten_str, replace_str);
    //            trains.AnnounceTrainType = trains.AnnounceTrainType?.Replace(infrastructurdaten_str, replace_str);
    //          }

    //          if (dirty)
    //          {
    //            if (!Directory.Exists(newZusiDisplayFolder))
    //            {
    //              Directory.CreateDirectory(newZusiDisplayFolder);
    //            }

    //            string newZdaName = $"{newZusiDisplayFolder.EnsureTrailingBackslash()}{Path.GetFileNameWithoutExtension(tmpTimeTableName)}.zda";
    //            zdaFile.SaveAs(newZdaName);

    //            needsOtherFiles = true;
    //          }
    //        }
    //      }
    //      catch (Exception ex)
    //      {
    //        _log.Error(ex.ToString());
    //      }
    //    }

    //    if (needsOtherFiles)
    //    {
    //      DirectoryInfo dir = new(zusiDisplayFolder);
    //      FileInfo[] files = dir.GetFiles();
    //      foreach (FileInfo file in files)
    //      {
    //        if (file.Extension.ToLower() == ".zda")
    //        {
    //          continue;
    //        }

    //        string target = Path.Combine(newZusiDisplayFolder, file.Name);
    //        file.CopyTo(target, false);
    //      }
    //    }
    //  }

    //  //set new start time
    //  //var attributes = selectedtimetable.Attributes;
    //  _log.Debug(string.Format("BuildTempTimeTable2: Set new start time {0} ", newStartTime.HasValue ? newStartTime.Value.ToString("yyyy-MM-dd HH:mm") : "null"));
    //  var Attr_AnfangsZeit = selectedtimetable.Attributes.OfType<XmlAttribute>().FirstOrDefault(a => a.Name == "AnfangsZeit");
    //  if (Attr_AnfangsZeit is not null)
    //  {
    //    Attr_AnfangsZeit.Value = newStartTime?.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
    //  }

    //  fpnDatei.SaveAs(tmpTimeTableName);

    //  // mit Fahrplan im Ganzen starten, wenn es sich um einen integrierten Fahrplan handelt
    //  if (result == null)
    //  {
    //    result = tmpTimeTableName;
    //  }

    //  //TransferServer.Instance.TransferDirectory(tmpBaseFolder, ZDStartParameter);
    //  tempTimeTableFilename = tmpTimeTableName;
    //  return result;
    //}
    // Ende 8.8.7-osm.243

    //---------------------------------------------------------------------
    // used to create and save optimised timetable (e.g. if train or loco is replaced)

    //public void BuildTempTimeTable3(ZusiKlassenLib.Fahrplan.Zug Selected_Train, TimeTable timeTable) // 8.8.6-osm.109 // 8.8.7-osm.222
    // Rueckgabe: Pfad der gespeicherten Zugdatei; Fehler als Ausnahme
    public string BuildTempTimeTable3(ZusiKlassenLib.Fahrplan.Zug Selected_Train, TimeTable timeTable) // 8.8.7-osm.222
    {
      _log.Debug("BuildTempTimeTable3 called for Selected_Train=" + (Selected_Train != null ? Selected_Train.Nummer : "null") + " and timeTable=" + (timeTable != null ? timeTable.Name : "null"));

      string result = null;
      //DateTime? newStartTime = null; // 8.8.6-osm.168
      _log.Debug(string.Format("BuildTempTimeTable3 for Train: {0} gestartet", Selected_Train.ToString()));
      // create temporary timetable folder
      string tmpBaseFolder = "";
      string tmpTrainsFolder = "";

      //string[] array2 = Selected_Train.FahrplanDatei.Dateiname.Split('\\'); // 8.8.7-osm.222
      //if (array2.Length >= 2) // 8.8.7-osm.222
      // gleicher Ordner wie der Fahrplan, aber in den eigenen Daten - der Fahrplan kann beliebig tief liegen
      string fahrplanPfad = (Selected_Train.FahrplanDatei?.Dateiname ?? "").Replace('/', '\\').TrimStart('\\'); // 8.8.7-osm.222
      string? fahrplanOrdner = Path.GetDirectoryName(fahrplanPfad); // 8.8.7-osm.222
      if (string.IsNullOrEmpty(fahrplanOrdner) || Path.IsPathRooted(fahrplanPfad)) // 8.8.7-osm.222
      {
        //tmpBaseFolder = ZusiKlassenLib.Zusi.DataPath[4] + array2[0] + @"\" + array2[1] + @"\" + array2[2] + @"\"; // 8.8.6-osm.109 // 8.8.7-osm.222
        ////tmpBaseFolder = Zusi.DataPath[2] + @"Temp\ZusiStart\Replacementrains\"; // 8.8.7-osm.222
        //tmpTrainsFolder = tmpBaseFolder + array2[3].Remove(array2[3].Length - 4) + @"\"; // 8.8.7-osm.222
        throw new InvalidOperationException($"Der Fahrplan des Zuges liegt nicht in einem Unterordner des Zusi-Datenordners: '{fahrplanPfad}'"); // 8.8.7-osm.222
      }
      tmpBaseFolder = ZusiKlassenLib.Zusi.DataPath[4] + fahrplanOrdner + @"\"; // 8.8.7-osm.222
      tmpTrainsFolder = tmpBaseFolder + Path.GetFileNameWithoutExtension(fahrplanPfad) + @"\"; // 8.8.7-osm.222



      //string tmpBaseFolder = ZusiKlassenLib2.Zusi.DataPath[2] + Selected_Train.FahrplanDatei.Dateiname.Remove(Selected_Train.FahrplanDatei.Dateiname.Length - 4) + @"\"; // @"Timetables\myTimeTables\"+ timeTable.Name + @"\";

      TimeTableFile? CurrentTimeTableFile = timeTable.Parent as TimeTableFile;

      string selectedTrainFilename = Selected_Train.GetDocument().Filename;
      string selectedTimeTableFilename = timeTable.GetDocument().Filename;
      //string tmpTimeTableName = timeTable.Name; // 8.8.6-osm.102
      // 8.8.6-osm.102: timeTable.Name hat '_' durch ' ' ersetzt -> der getauschte Zug verwies auf eine nicht vorhandene .fpn
      //   und wurde beim Neustart nicht mehr als Favorit erkannt. Echten Dateinamen des Fahrplans verwenden.
      string tmpTimeTableName = Path.GetFileNameWithoutExtension(selectedTimeTableFilename); // 8.8.6-osm.102


      //if (Directory.Exists(tmpBaseFolder))
      //{
      //  try
      //  {
      //    DirectoryInfo di = new(tmpBaseFolder);
      //    di.Clear();
      //  }
      //  catch (Exception ex)
      //  {
      //    _log.Error(ex.ToString());
      //  }
      //}

      //string tmpTrainsFolder = string.Format(@"{0}{1}\", tmpBaseFolder, tmpTimeTableName);
      try
      {
        Directory.CreateDirectory(tmpTrainsFolder);
      }
      catch (Exception ex)
      {
        _log.Error(ex.ToString());
        throw;
      }

      // temporary timetable name
      DataPathType dtp = DataPathType.Unknown;
      tmpTimeTableName = string.Format("{0}{1}.fpn", tmpBaseFolder, tmpTimeTableName);
      string tmpStrippedTimeTableName = ZusiKlassenLib.Zusi.GetRelativePathOf(tmpTimeTableName, ref dtp); // 8.8.6-osm.109

      // clone temporary timetable from source
      //TimeTable testTimeTable = new(null, CurrentTimeTableFile.Root, false);
      TimeTable tmpTimeTable = new(null, timeTable, false);

      // Fahrplandatei im Buchfahrplan
      dtp = DataPathType.Unknown;
      string orgRelativeTimetableName = ZusiKlassenLib.Zusi.GetRelativePathOf(selectedTimeTableFilename, ref dtp); // 8.8.6-osm.109

      _allTimeTableTrains.Clear();
      //foreach (var g in AllTrains
      //        .Where(z => z.BelongsToTimeTable == Selected_Train.BelongsToTimeTable))
      //{
      //  _allTimeTableTrains.Add(g);
      //}
      var q = from t in timeTable.Trains
              where t.Link != null | t.Train != null
              select t;

      foreach (var train in q)
      {
        TimeTableState tts = new TimeTableState() { TimeTable = timeTable, Reference = train };

        if (tts.Reference.Link != null)
        {
          ZugDatei zd = new(tts.Reference.Link, tts.Reference.Link.Datei.FullPath);
          zd.Parse();
          Zug z = zd.Root;
          if (zd.Root != null)
          {
            z.BelongsToTimeTable = tts.TimeTable.ID;
            _allTimeTableTrains.Add(z);
          }
        }
        else
        {
          Zug z = tts.Reference.Train;
          if (z != null)
          {
            z.BelongsToTimeTable = tts.TimeTable.ID;
            _allTimeTableTrains.Add(z);
          }
        }
      }

      Zug ausgewaehlterZug = FindeAusgewaehltenZug(Selected_Train, _allTimeTableTrains); // 8.8.7-osm.222
      Exception? fehler = null; // 8.8.7-osm.222
      //foreach (Zug zug in _timeTableTrains)
      foreach (Zug zug in _allTimeTableTrains)
      {
        try
        {
          bool isImportant;

          //if (Selected_Train.Nummer == zug.Nummer) // 8.8.7-osm.222
          if (ReferenceEquals(zug, ausgewaehlterZug)) // 8.8.7-osm.222
          {
            isImportant = true;
          }
          else
          {
            isImportant = false;
          }

          if (isImportant)
          {
            ZugDatei zd;
            string p;

            Zug tmpZug = new(null, zug);

            Datei d = tmpZug.FahrplanDatei;
            d.Dateiname = tmpStrippedTimeTableName;
            string zugFilename = zug.GetDocument().Filename;

            if (tmpZug.BuchfahrplanBMPDatei != null && zug.BuchfahrplanBMPDatei.Exists)
            {
              string s = System.IO.Path.GetFileName(tmpZug.BuchfahrplanBMPDatei.Dateiname);
              p = tmpTrainsFolder + s;
              dtp = DataPathType.Unknown;
              tmpZug.BuchfahrplanBMPDatei.Dateiname = Zusi.GetRelativePathOf(p, ref dtp);
              if (!System.IO.File.Exists(p))
              {
                System.IO.File.Copy(zug.BuchfahrplanBMPDatei.FullPath, p);
              }
            }

            string tmpTrainfileName;
            ZugDatei zugDatei = timeTable.GetDocument() as ZugDatei;
            if (zugDatei == null)
            {
              string s = tmpZug.Gattung ?? "";
              s += tmpZug.Nummer ?? "";
              if (string.IsNullOrEmpty(s))
              {
                s = Guid.NewGuid().ToString("N");
              }
              tmpTrainfileName = tmpTrainsFolder + s + ".trn";
              zd = new ZugDatei(tmpTrainfileName, tmpZug);
              tmpZug.NodeName = "Zug";
            }
            else
            {
              zd = new ZugDatei(zugDatei, tmpZug);
              string s = System.IO.Path.GetFileName(zugDatei.Filename);
              tmpTrainfileName = tmpTrainsFolder + s;
            }
            dtp = DataPathType.Unknown;
            string tmpRelativeTrainfileName = Zusi.GetRelativePathOf(tmpTrainfileName, ref dtp);

            if (tmpZug.BuchfahrplanRohDatei != null && zug.BuchfahrplanRohDatei.Exists)
            {
              string s = System.IO.Path.GetFileName(tmpZug.BuchfahrplanRohDatei.Dateiname);
              p = tmpTrainsFolder + s;
              dtp = DataPathType.Unknown;
              tmpZug.BuchfahrplanRohDatei.Dateiname = Zusi.GetRelativePathOf(p, ref dtp);


              //System.IO.File.Copy(zug.BuchfahrplanRohDatei.FullPath, p, true);
            }

            if (Selected_Train.Nummer == zd.Root.Nummer) // check if zd is selectedtrain
            {
              TrainItem ti = CurrentTrainItem;
              if (ti != null && ti.IsLocoReplaced)
              {
                // search for FZGVerbandAktion in all Fahrplaneintrag and replace 2 with 1
                foreach (FahrplanEintrag fpe in zd.Root.FahrplanEintraege)
                {
                  if (fpe != null)
                  {
                    TrainSetActionType FZGVA = fpe.FzgVerbandAktion;
                    if (FZGVA == TrainSetActionType.CabChange && ti.IsLocoInFront)
                    {
                      fpe.FzgVerbandAktion = TrainSetActionType.TurnTrain;
                      FZGVA = TrainSetActionType.TurnTrain;
                    }
                  }
                }
                zd.Root.ReplaceTrain(ti.Reihung);
              }

              if (ti != null && ti.IsTrainReplaced)
              {
                if (ti.IsTrainTurned)
                {
                  //search for FZGVerbandAktion in all Fahrplaneintrag and replace 2 with 1
                  foreach (FahrplanEintrag fpe in zd.Root.FahrplanEintraege)
                  {
                    if (fpe != null)
                    {
                      TrainSetActionType FZGVA = fpe.FzgVerbandAktion;
                      if (FZGVA == TrainSetActionType.CabChange && ti.IsTrainTurned)
                      {
                        fpe.FzgVerbandAktion = TrainSetActionType.TurnTrain;
                        FZGVA = TrainSetActionType.TurnTrain;
                      }
                    }
                  }
                }

                //zd.Root.ReplaceTrain(ti.ReplaceReihung); // 8.8.7-osm.223
                if (ti.ReplaceReihung != null) // schon frueher gespeicherter Zug: Reihung steht in der Zugdatei // 8.8.7-osm.223
                { // 8.8.7-osm.223
                  zd.Root.ReplaceTrain(ti.ReplaceReihung); // 8.8.7-osm.223
                } // 8.8.7-osm.223
              }

              if (Properties.Settings.Default.StartimStillstand == 0)
              {
                zd.Root.StartSpeed = 0;
              }
            }
            _log.Debug(string.Format("BuildTempTimeTable: {0} wird gespeichert unter {1}", zug.Gattung + zug.Nummer, tmpTrainfileName));
            zd.SaveAs(tmpTrainfileName);

            //if (zug.BuchfahrplanRohDatei?.Dateiname == Selected_Train.BuchfahrplanRohDatei?.Dateiname)
            //if (zug.Nummer == Selected_Train.Nummer) // 8.8.7-osm.222
            if (ReferenceEquals(zug, ausgewaehlterZug)) // 8.8.7-osm.222
            {
              result = tmpTrainfileName;
            }

          }
        }
        catch (Exception ex)
        {
          _log.Error(string.Format("BuildTempTimeTable: {0} \nERROR {1} ", zug.Gattung + zug.Nummer, ex.ToString()));
          fehler = ex; // 8.8.7-osm.222

        }

      }

      if (result == null) // 8.8.7-osm.222
      { // 8.8.7-osm.222
        throw fehler ?? new InvalidOperationException($"Zug {Selected_Train.Gattung} {Selected_Train.Nummer} wurde im Fahrplan nicht gefunden."); // 8.8.7-osm.222
      } // 8.8.7-osm.222
      return result; // 8.8.7-osm.222
    }

    //---------------------------------------------------------------------
    // Zug im frisch eingelesenen Fahrplan wiederfinden: Nummer, dann Dateipfad, dann Gattung, Startzeit und Zuglauf
    // (eine Nummer kann im Fahrplan mehrfach vorkommen; in einem Fahrplan ohne .trn haben alle Zuege denselben Pfad)
    private static Zug? FindeAusgewaehltenZug(Zug gesucht, IEnumerable<Zug> zuege) // 8.8.7-osm.222
    { // 8.8.7-osm.222
      string datei = gesucht.GetDocument()?.Filename ?? ""; // 8.8.7-osm.222
      var treffer = zuege.Where(z => z.Nummer == gesucht.Nummer) // 8.8.7-osm.222
                         .OrderByDescending(z => GleicheDatei(z.GetDocument()?.Filename, datei)) // 8.8.7-osm.222
                         .ThenByDescending(z => (z.Gattung ?? "") == (gesucht.Gattung ?? "")) // 8.8.7-osm.222
                         .ThenByDescending(z => z.StartTime == gesucht.StartTime) // 8.8.7-osm.222
                         .ThenByDescending(z => z.Zuglauf == gesucht.Zuglauf) // 8.8.7-osm.222
                         .ToList(); // 8.8.7-osm.222
      if (treffer.Count > 1) // 8.8.7-osm.222
      { // 8.8.7-osm.222
        _log.Info($"Zugnummer {gesucht.Nummer} kommt im Fahrplan {treffer.Count}-mal vor - gewaehlt: {treffer[0].GetDocument()?.Filename}"); // 8.8.7-osm.222
      } // 8.8.7-osm.222
      return treffer.FirstOrDefault(); // 8.8.7-osm.222
    } // 8.8.7-osm.222

    //---------------------------------------------------------------------
    // Pfade absolut oder relativ zum Zusi-Datenordner
    private static bool GleicheDatei(string? a, string? b) // 8.8.7-osm.222
    { // 8.8.7-osm.222
      if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) // 8.8.7-osm.222
      { // 8.8.7-osm.222
        return false; // 8.8.7-osm.222
      } // 8.8.7-osm.222
      return string.Equals(VollerPfad(a), VollerPfad(b), StringComparison.OrdinalIgnoreCase); // 8.8.7-osm.222

      static string VollerPfad(string datei) // 8.8.7-osm.222
      { // 8.8.7-osm.222
        DataPathType dtp = DataPathType.Unknown; // 8.8.7-osm.222
        return Path.GetFullPath(Path.IsPathRooted(datei) && datei.Contains(':') ? datei : Zusi.GetAbsolutePathOf(datei, ref dtp) ?? datei); // 8.8.7-osm.222
      } // 8.8.7-osm.222
    } // 8.8.7-osm.222


    public void AddToClipBoard(string text)
    {
      try
      {
        System.Windows.Forms.Clipboard.SetText(text);
      }
      catch (Exception ex)
      {
        _log.Error("Error copying to clipboard: " + ex.ToString());
        //Clipboard.SetText(text, System.Windows.TextDataFormat.Text);
      }

    }

    public void show_gleisbelegung(string station)
    {
      try
      {
#pragma warning disable CS0162 // 8.8.6-osm.168: absichtlich abgeschalteter Code (Warnung "Unerreichbarer Code" unterdrueckt)
        if (true)
        {
          show_gleisbelegung2(station);
          return;
        }

        //int num = (int)System.Windows.MessageBox.Show("Gleisbelegung: " + station, "Not implemented yet", MessageBoxButton.OK);

        /***************************************************
        * Test Loading Framework
        * ************************************************/
        //Zug zug = DataManager.Instance.CurrentTrain;
        TimeTableRelation timetablerelation = DataManager.Instance.SelectedTimeTableRelation;
        // 8.8.6-osm.111: ohne ausgewaehlten Fahrplan (z. B. Routegraph aus der letzten Sitzung) den Fahrplan des Routegraphen nehmen
        if (timetablerelation?.TimeTable == null && !string.IsNullOrEmpty(RouteGraph2Control.LetzterFahrplan)) // 8.8.6-osm.111
          timetablerelation = Relations.FirstOrDefault(r => string.Equals(r.TimeTable?.GetDocument()?.Filename, RouteGraph2Control.LetzterFahrplan, StringComparison.OrdinalIgnoreCase)); // 8.8.6-osm.111
        TimeTable timeTable = timetablerelation?.TimeTable;
        if (timeTable == null) // 8.8.6-osm.111
        { // 8.8.6-osm.111
          _log.Info("Gleisbelegung '" + station + "': kein Fahrplan ausgewaehlt"); // 8.8.6-osm.111
          System.Windows.MessageBox.Show(LocalizationManager.Translate("Für die Gleisbelegung bitte zuerst einen Fahrplan auswählen."), LocalizationManager.Translate("Gleisbelegung"), System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information); // 8.8.6-osm.111
          return; // 8.8.6-osm.111
        } // 8.8.6-osm.111
        TimeTableFile? CurrentTimeTableFile = timeTable.Parent as TimeTableFile;
        string timetable_pathfilename = CurrentTimeTableFile.Filename;
        DataPathType dtp1 = DataPathType.Unknown;
        string zusi_timetablepathfilename = Zusi.GetRelativePathOf(timetable_pathfilename, ref dtp1);
        string selectedTimeTableFilename = timeTable.GetDocument().Filename;

        _log.Debug("BuildTempTimeTable2: Test Loading Framework");
        string relPfad = zusi_timetablepathfilename;
        var lFr = new ZusiCLIProject.FileLibrary.Zusi3.ZusiFdl.LoadingFramework<int>();
        lFr.DataDirs = ZusiCLIProject.FileLibrary.Zusi3.Datei.GetZusiDataDirs();
        //lFr.FahrplanPfade = new string[] { relPfad };
        lFr.FahrplanPfade = [relPfad];
        var intHelper = new LoadingFrameworkSystemWpfImpl();
        ZusiCLIProject.FileLibrary.Zusi3.ZusiFdl.ZusiFdl2 fdl2 = null;
        try
        {
          lFr.InitItems(intHelper.ItemAdder);
          lFr.StartLoading(intHelper.ItemUpdater, intHelper.ItemFinished);
          fdl2 = lFr.Fdl2;
          _log.Debug(string.Format("BuildTempTimeTable2: Test Loading Framework finished. Loaded {0} lines.", intHelper.LinesTotal));
        }
        catch (Exception ex)
        {
          fdl2 = null;
          _log.Error("BuildTempTimeTable2: Test Loading Framework failed." + ex.ToString());
          if (ex.InnerException != null)
          {
            _log.Fatal("Inner Exception:");
            //_log.Fatal(ex.InnerException.ToString); // 8.8.6-osm.168
            _log.Fatal(ex.InnerException.ToString()); // 8.8.6-osm.168
            _log.Fatal(ex.InnerException.StackTrace);
          }
        }


        // clone temporary timetable from source
        //TimeTable testTimeTable = new(null, CurrentTimeTableFile.Root, false);
        //TimeTable tmpTimeTable = new(null, timeTable, false);
        var buffer = new Dictionary<string, ZusiCLIProject.FileLibrary.Zusi3.Zusi>(System.StringComparer.InvariantCulture);
        var fpnDatei = ZusiCLIProject.FileLibrary.Zusi3.Datei.CreateAndLoad(selectedTimeTableFilename, ZusiCLIProject.FileLibrary.Zusi3.Datei.GetZusiDataDirs(), buffer);
        var fpnDateiContent = fpnDatei.Content;

        // Fahrplandatei im Buchfahrplan
        DataPathType dtp;
        dtp = DataPathType.Unknown;
        string orgRelativeTimetableName = Zusi.GetRelativePathOf(selectedTimeTableFilename, ref dtp);


        //****************************************
        // get all trains that are included in the timetable: selectedTimeTableFilename
        //****************************************

        ZusiCLIProject.FileLibrary.Zusi3.Fahrplan Fahrplan = fpnDatei.Content.Fahrplaene.FirstOrDefault();
        ZusiCLIProject.FileLibrary.Zusi3.Fahrplan.Zugdateieintrag[] train_list = Fahrplan.Zugdateien;
        ZusiCLIProject.FileLibrary.Zusi3.Zug[] zug_list = fpnDateiContent.Fahrplaene.FirstOrDefault()?.ZugdateienDirekt;

        var new_traineintrag_list = new List<ZusiCLIProject.FileLibrary.Zusi3.Fahrplan.Zugdateieintrag>();
        var new_zug_list = new List<ZusiCLIProject.FileLibrary.Zusi3.Zug>();

        foreach (ZusiCLIProject.FileLibrary.Zusi3.Fahrplan.Zugdateieintrag train in train_list)
        {
          string trainfile = train.Datei.Dateiname;

          ZusiCLIProject.FileLibrary.Zusi3.Datei zugDatei = ZusiCLIProject.FileLibrary.Zusi3.Datei.CreateAndLoad(trainfile, ZusiCLIProject.FileLibrary.Zusi3.Datei.GetZusiDataDirs(), buffer);
          //var z = zugDatei.Content;
          ZusiCLIProject.FileLibrary.Zusi3.Zug zug1 = zugDatei.Content.Zuege.FirstOrDefault();

          try
          {
            new_zug_list.Add(zug1);
          }
          catch (Exception ex)
          {
            _log.Error(string.Format("BuildTempTimeTable: \nERROR {0} ", ex.ToString()));
          }
        }
        foreach (ZusiCLIProject.FileLibrary.Zusi3.Zug zug1 in zug_list)
        {
          try
          {
            new_zug_list.Add(zug1);
          }
          catch (Exception ex)
          {
            _log.Error(string.Format("BuildTempTimeTable: \nERROR {0} ", ex.ToString()));
          }
        }

        /****************************************
       * loop through all integrated trains of the timetable and check importance
       * if important: update train data and add to temp timetable
       * if not important: remove from timetable
       *****************************************/
        _log.Debug("BuildTempTimeTable2: Loop through all integrated trains of the timetable and check importance");
        new GleisbelegungWindow(new_zug_list.ToArray(), station).Show();




      }
      catch (Exception ex)
      {
        _log.Error(string.Format("BuildTempTimeTable: \nERROR {0} ", ex.ToString()));
      }
#pragma warning restore CS0162 // 8.8.6-osm.168
    }

    public void show_gleisbelegung2(string station)
    {
      try
      {
        //int num = (int)System.Windows.MessageBox.Show("Gleisbelegung: " + station, "Not implemented yet", MessageBoxButton.OK);

        /***************************************************
        * Test Loading Framework
        * ************************************************/

        TimeTableRelation timetablerelation = DataManager.Instance.SelectedTimeTableRelation;
        TimeTable timeTable = timetablerelation?.TimeTable;
        TimeTableFile? CurrentTimeTableFile = timeTable.Parent as TimeTableFile;
        string timetable_pathfilename = CurrentTimeTableFile.Filename;
        DataPathType dtp1 = DataPathType.Unknown;
        string zusi_timetablepathfilename = Zusi.GetRelativePathOf(timetable_pathfilename, ref dtp1);
        string selectedTimeTableFilename = timeTable.GetDocument().Filename;

        var new_zug_list = new List<Zug>();

        foreach (var train in timeTable.Trains)
        {


          try
          {
            if (train.Train != null)
            {
              new_zug_list.Add(train.Train);
            }


            if (train.Link != null)
            {
              ZugDatei zd = train.Link.ZugDatei;
              zd.Parse();
              Zug zug = zd.Root;
              if (zd.Root != null)
              {
                new_zug_list.Add(zug);
              }
            }

          }

          catch (Exception ex)
          {
            _log.Error(string.Format("show_gleisbelegung2: \nERROR {0} ", ex.ToString()));
          }
        }

        new GleisbelegungWindow(new_zug_list.ToArray(), station).Show();

      }
      catch (Exception ex)
      {
        _log.Error(string.Format("BuildTempTimeTable: \nERROR {0} ", ex.ToString()));
      }
    }

  }

}

