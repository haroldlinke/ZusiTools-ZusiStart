// App.xaml.cs - Version: 8.8.7-osm.225 (2026-12-29) - ausfuehrliches Log per Option, alte Logdateien loeschen (Issue 93)
// App.xaml.cs - Version: 8.8.7-osm.218 (2026-12-29) - Fehler abfangen und melden, statt ZusiStart zu beenden (Issue 76)
// App.xaml.cs - Version: 8.8.7-osm.192 (2026-12-23) - schwebende Fenster: Schaltflaeche "Fensterposition" ohne Funktion ausblenden
// App.xaml.cs - Version: 8.8.6-osm.168 (2026-12-18) - Compiler-Warnungen: doppelte using-Direktiven; unbenutzte Felder, ToString-Aufruf im Log
// App.xaml.cs - Version: 8.8.6-osm.110 (2026-12-08) - Routegraph2Lib: ZusiStart als Anwendung fuer den Routegraphen anmelden
// App.xaml.cs - Version: 8.8.6-osm.109 (2026-12-08) - ZusiKlassenLib 8.1.0 (NuGet) statt eigenem Ordner ZusiKlassenlib2
// App.xaml.cs - Version: 8.8.6-osm.108 (2026-12-08) - ZusiMeterLib: ZusiStart als Anwendung fuer ZusiMeterControl anmelden
// App.xaml.cs - Version: 8.8.5-osm.93 (2026-12-02) - Fehler 'menuSite': Fokus abweisen, wenn ein Menue ohne Fenster im Weg liegt; Rueckfallebene in DispatcherUnhandledException mit Log des Fokus-Wegs
// App.xaml.cs - Version: 8.8.5-osm.92 (2026-12-02) - Fokus fuer Menues ohne Fenster abweisen (Fehler 'menuSite' beim Klick auf den Reiter RouteGraph)
// App.xaml.cs - Version: 8.8.4-osm.54 (2026-11-27) - Log zeigt die Build-Version
using log4net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Hosting; // 8.8.6-osm.168 doppelt
using Microsoft.VisualBasic.Logging;
using Sovoma;
using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Input; // 8.8.5-osm.92
using System.Windows.Media; // 8.8.5-osm.93
using System.Text; // 8.8.5-osm.93
using ZusiKlassenLib; // 8.8.6-osm.109
using ZusiStart.Data;

namespace ZusiStart
{
  /// <summary>
  /// Interaktionslogik für "App.xaml"
  /// </summary>
  public partial class App : Application
  {
    private static readonly ILog _log = LogManager.GetLogger(typeof(App));

    //private IHost _host; // 8.8.6-osm.168

    public App()
    {
      AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
      //EventManager.RegisterClassHandler(typeof(System.Windows.Controls.Primitives.MenuBase), UIElement.PreviewGotKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(MenuBase_PreviewGotKeyboardFocus), true); // 8.8.5-osm.92 // 8.8.5-osm.93
      EventManager.RegisterClassHandler(typeof(UIElement), Keyboard.PreviewGotKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(Fokus_PreviewGotKeyboardFocus), true); // 8.8.5-osm.93
      DispatcherUnhandledException += App_DispatcherUnhandledException; // 8.8.5-osm.93
      ZusiMeter.ZusiMeterHost.Current = new ZusiStart.Data.ZusiStartZusiMeterHost(); // ZusiMeterControl (Bibliothek ZusiMeterLib) an die ZusiStart-Optionen anbinden // 8.8.6-osm.108
      ZusiCLIProject.Routegraph2.RoutegraphHost.Current = new ZusiStart.Data.ZusiStartRoutegraphHost(); // Routegraph (Bibliothek Routegraph2Lib) an ZusiStart anbinden // 8.8.6-osm.110
      // setup log4net
      //GlobalContext.Properties["LogPath"] = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
      //log4net.Config.XmlConfigurator.Configure();
      DataManager.CurrentLanguage = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
      DataManager.CurrentLanguage = DataManager.CurrentLanguage switch
      {
        "de" => "de",
        "en" => "en",
        "fr" => "fr",
        _ => "en",
      };
    }

    // 8.8.5-osm.92: Ein Menue ohne PresentationSource darf keinen Tastaturfokus bekommen, sonst wirft WPF in
    // MenuBase.IsMenuMode -> InputManager.PushMenuMode "Value cannot be null (Parameter 'menuSite')".
    private static void MenuBase_PreviewGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e) // 8.8.5-osm.92
    { // 8.8.5-osm.92
      if (sender is System.Windows.Controls.Primitives.MenuBase menu && !menu.IsKeyboardFocusWithin && PresentationSource.FromVisual(menu) == null) // 8.8.5-osm.92
      { // 8.8.5-osm.92
        e.Handled = true; // 8.8.5-osm.92
        _log.Info($"Fokus fuer Menue ohne Fenster abgewiesen (Menue '{menu.Name}', Ziel {e.NewFocus?.GetType().Name}) - Fehler 'menuSite' vermieden"); // 8.8.5-osm.92
      } // 8.8.5-osm.92
    } // 8.8.5-osm.92

    // 8.8.5-osm.93: Der osm.92-Schutz greift nicht, weil das Menue ohne Fenster nur ueber den logischen Elternteil
    // erreicht wird (WPF zieht IsKeyboardFocusWithin auch ueber logische Eltern nach). Deshalb am Ende der Tunnel-Route
    // den ganzen Weg vom Fokusziel nach oben pruefen.
    private static void Fokus_PreviewGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e) // 8.8.5-osm.93
    { // 8.8.5-osm.93
      try // 8.8.5-osm.93
      { // 8.8.5-osm.93
        if (!ReferenceEquals(sender, e.NewFocus) || e.NewFocus is not DependencyObject ziel) // 8.8.5-osm.93
          return; // 8.8.5-osm.93
        string weg = BeschreibeWeg(ziel, out bool menueOhneFenster); // 8.8.5-osm.93
        if (menueOhneFenster) // 8.8.5-osm.93
        { // 8.8.5-osm.93
          e.Handled = true; // 8.8.5-osm.93
          _log.Warn($"Fokus abgewiesen, Menue ohne Fenster im Weg (Fehler 'menuSite' vermieden): {weg}"); // 8.8.5-osm.93
        } // 8.8.5-osm.93
      } // 8.8.5-osm.93
      catch (Exception ex) // 8.8.5-osm.93
      { // 8.8.5-osm.93
        _log.Error("Fokus_PreviewGotKeyboardFocus: " + ex); // 8.8.5-osm.93
      } // 8.8.5-osm.93
    } // 8.8.5-osm.93

    // 8.8.5-osm.93: Weg vom Element nach oben wie bei IsKeyboardFocusWithin (visueller Elternteil, sonst logischer).
    // menueOhneFenster = ein MenuBase ohne Fokus und ohne PresentationSource liegt im Weg.
    private static string BeschreibeWeg(DependencyObject start, out bool menueOhneFenster) // 8.8.5-osm.93
    { // 8.8.5-osm.93
      menueOhneFenster = false; // 8.8.5-osm.93
      var sb = new StringBuilder(); // 8.8.5-osm.93
      DependencyObject d = start; // 8.8.5-osm.93
      bool logisch = false; // 8.8.5-osm.93
      for (int i = 0; d != null && i < 300; i++) // 8.8.5-osm.93
      { // 8.8.5-osm.93
        if (sb.Length > 0) // 8.8.5-osm.93
          sb.Append(logisch ? " <-(logisch)- " : " <- "); // 8.8.5-osm.93
        sb.Append(d.GetType().Name); // 8.8.5-osm.93
        string name = (d as FrameworkElement)?.Name ?? (d as FrameworkContentElement)?.Name; // 8.8.5-osm.93
        if (!string.IsNullOrEmpty(name)) // 8.8.5-osm.93
          sb.Append($" '{name}'"); // 8.8.5-osm.93
        if (d is System.Windows.Controls.Primitives.MenuBase m) // 8.8.5-osm.93
        { // 8.8.5-osm.93
          bool quelle = PresentationSource.FromVisual(m) != null; // 8.8.5-osm.93
          sb.Append(quelle ? " [Quelle=ja]" : " [Quelle=nein]"); // 8.8.5-osm.93
          if (!quelle && !m.IsKeyboardFocusWithin) // 8.8.5-osm.93
            menueOhneFenster = true; // 8.8.5-osm.93
        } // 8.8.5-osm.93
        DependencyObject parent = (d is Visual || d is System.Windows.Media.Media3D.Visual3D) ? VisualTreeHelper.GetParent(d) : null; // 8.8.5-osm.93
        logisch = parent == null; // 8.8.5-osm.93
        if (parent == null) // 8.8.5-osm.93
          parent = LogicalTreeHelper.GetParent(d); // 8.8.5-osm.93
        d = parent; // 8.8.5-osm.93
      } // 8.8.5-osm.93
      return sb.ToString(); // 8.8.5-osm.93
    } // 8.8.5-osm.93

    // 8.8.5-osm.93: Rueckfallebene - Fehler 'menuSite' abfangen, statt ZusiStart zu beenden; alle anderen Ausnahmen unveraendert.
    private void App_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e) // 8.8.5-osm.93
    { // 8.8.5-osm.93
      if (e.Exception is ArgumentNullException ane && ane.ParamName == "menuSite") // 8.8.5-osm.93
      { // 8.8.5-osm.93
        _log.Warn("Fehler 'menuSite' abgefangen: " + e.Exception); // 8.8.5-osm.93
        try // 8.8.5-osm.93
        { // 8.8.5-osm.93
          if (Keyboard.FocusedElement is DependencyObject fokus) // 8.8.5-osm.93
            _log.Warn("Fokus-Weg: " + BeschreibeWeg(fokus, out _)); // 8.8.5-osm.93
          else // 8.8.5-osm.93
            _log.Warn("Fokus-Weg: kein fokussiertes Element"); // 8.8.5-osm.93
        } // 8.8.5-osm.93
        catch (Exception ex) // 8.8.5-osm.93
        { // 8.8.5-osm.93
          _log.Error("Fokus-Weg beschreiben fehlgeschlagen: " + ex); // 8.8.5-osm.93
        } // 8.8.5-osm.93
        e.Handled = true; // 8.8.5-osm.93
        return; // 8.8.7-osm.218
      } // 8.8.5-osm.93
      UnerwarteterFehler(e); // 8.8.7-osm.218
    } // 8.8.5-osm.93

    // true, sobald das Hauptfenster geladen ist; Fehler beim Programmstart beenden ZusiStart weiterhin
    public static bool StartAbgeschlossen { get; set; } // 8.8.7-osm.218
    private bool _fehlerfensterOffen; // 8.8.7-osm.218
    private bool _beendenNachFehler; // 8.8.7-osm.218

    // Fehler, die keine Funktion selbst abfaengt: Anwender fragen, statt ZusiStart ohne Speichern zu beenden
    private void UnerwarteterFehler(System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e) // 8.8.7-osm.218
    { // 8.8.7-osm.218
      if (!StartAbgeschlossen || _beendenNachFehler) // 8.8.7-osm.218
        return; // wie bisher: CurrentDomain_UnhandledException // 8.8.7-osm.218
      _log.Error("Unerwarteter Fehler: " + e.Exception); // 8.8.7-osm.218
      e.Handled = true; // 8.8.7-osm.218
      if (_fehlerfensterOffen) // 8.8.7-osm.218
        return; // Folgefehler, waehrend die Frage offen ist: nur ins Log // 8.8.7-osm.218

      _fehlerfensterOffen = true; // 8.8.7-osm.218
      try // 8.8.7-osm.218
      { // 8.8.7-osm.218
        string text = LocalizationManager.Translate("In ZusiStart ist ein unerwarteter Fehler aufgetreten.") + "\n\n" + e.Exception.Message + "\n\n" // 8.8.7-osm.218
          + LocalizationManager.Translate("Möchten Sie weiterarbeiten? Bei \"Nein\" speichert ZusiStart die Einstellungen und beendet sich."); // 8.8.7-osm.218
        if (MessageBox.Show(text, "ZusiStart", MessageBoxButton.YesNo, MessageBoxImage.Error, MessageBoxResult.Yes) == MessageBoxResult.Yes) // 8.8.7-osm.218
          return; // 8.8.7-osm.218
        _log.Info("ZusiStart wird nach einem unerwarteten Fehler beendet"); // 8.8.7-osm.218
        _beendenNachFehler = true; // 8.8.7-osm.218
        MainWindow?.Close(); // speichert Optionen, Layout und Favoriten // 8.8.7-osm.218
        Shutdown(); // 8.8.7-osm.218
      } // 8.8.7-osm.218
      finally // 8.8.7-osm.218
      { // 8.8.7-osm.218
        _fehlerfensterOffen = false; // 8.8.7-osm.218
      } // 8.8.7-osm.218
    } // 8.8.7-osm.218

    protected override void OnStartup(StartupEventArgs e)
    {
      if (!Zusi.IsInstalled)
      {
        throw new InvalidOperationException("Dieses Programm kann nicht ausgeführt werden, da die Vollversion des Zusi nicht installiert ist.\nFür Steam-Anwender: Zusi Dateiverwaltung als Administrator öffnen -> Verwaltung -> Generelle Zusi-Einstellungen öffnen und mit OK Abspeichern.");
      }
      string tmpBaseFolder = Zusi.DataPath[2] + @"Temp\";
      GlobalContext.Properties["LogPath"] = tmpBaseFolder;
#if DEBUG
      log4net.Config.XmlConfigurator.Configure(new FileInfo("log4net.config"));
#else
      log4net.Config.XmlConfigurator.Configure(new FileInfo("log4net.release.config"));
#endif
      LogVerwaltung.SetzeAusfuehrlich(ZusiStart.Properties.Settings.Default.LOG_Ausfuehrlich); // 8.8.7-osm.225
      int alteLogs = LogVerwaltung.LoescheAlte(Path.Combine(tmpBaseFolder, "ZusiStart")); // 8.8.7-osm.225
      _log.Info(" ");
      _log.Info(" ");
      _log.Info(" ");
      _log.Info("**************************************************************************");
      _log.Info("*");
      //_log.Info("* ZusiStart started - Version:" + AsmInfo.Version.ToString()); // 8.8.4-osm.54
      _log.Info("* ZusiStart started - Version:" + ZusiStart.Properties.AsmInfo.VersionText);          // 8.8.4-osm.54
      _log.Info("*");
      _log.Info("**************************************************************************");
      _log.Info("Get Dirs: ZusiExecutable: " + Zusi.Executable);
      _log.Info("Get Dirs: ZusiVerzeichnis:" + Zusi.ZusiPath);
      _log.Info("Get Dirs: ZusiDatenVerzeichnisOffiziell: " + Zusi.DataPath[0]);
      _log.Info("Get Dirs: ZusiDatenVerzeichnis:" + Zusi.DataPath[2]);
      if (alteLogs > 0) // 8.8.7-osm.225
        _log.Info($"{alteLogs} Logdateien geloescht, die aelter als {LogVerwaltung.AufbewahrungTage} Tage sind"); // 8.8.7-osm.225
      _log.Debug("Debug level enabled");
      _log.Warn("Warning level enabled");
      _log.Info("Info level enabled");
      _log.Error("Error level enabled");
      _log.Fatal("Fatal level enabled");

      try
      {
        base.OnStartup(e);
      }
      catch (Exception ex)
      {
        _log.Error(ex.ToString());
        if (ex.InnerException != null)
        {
          _log.Fatal("Inner Exception:");
          //_log.Fatal(ex.InnerException.ToString); // 8.8.6-osm.168
          _log.Fatal(ex.InnerException.ToString()); // 8.8.6-osm.168
          _log.Fatal(ex.InnerException.StackTrace);
        }
        MessageBox.Show(ex.Message, LocalizationManager.Translate("Dieser Fehler lässt sich nicht gerade biegen"), MessageBoxButton.OK, MessageBoxImage.Error);
      }
    }

    protected override void OnExit(ExitEventArgs e)
    {
      //_host?.Dispose(); // 8.8.6-osm.168
      base.OnExit(e);
    }

    private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
      _log.Fatal(e.ExceptionObject.ToString());

      if (e.ExceptionObject is Exception ex)
      {
        if (ex.InnerException != null)
        {
          _log.Fatal("Inner Exception:");
          //_log.Fatal(ex.InnerException.ToString); // 8.8.6-osm.168
          _log.Fatal(ex.InnerException.ToString()); // 8.8.6-osm.168
          _log.Fatal(ex.InnerException.StackTrace);
        }

        MessageBox.Show(ex.Message, LocalizationManager.Translate("Dieser Fehler lässt sich nicht gerade biegen"), MessageBoxButton.OK, MessageBoxImage.Error);
      }
      else
      {
        MessageBox.Show(e.ExceptionObject.ToString(), LocalizationManager.Translate("Dieser Fehler lässt sich nicht gerade biegen"), MessageBoxButton.OK, MessageBoxImage.Error);
      }
    }

    // Das Menue hinter der Schaltflaeche fehlt (siehe App.xaml) - im Rahmen schwebender Fenster ausblenden // 8.8.7-osm.192
    private void SchwebendesFenster_Loaded(object sender, RoutedEventArgs e) // 8.8.7-osm.192
    { // 8.8.7-osm.192
      if (sender is System.Windows.Controls.Control fenster // 8.8.7-osm.192
        && fenster.Template?.FindName("SinglePaneContextMenu", fenster) is UIElement knopf) // 8.8.7-osm.192
        knopf.Visibility = Visibility.Collapsed; // 8.8.7-osm.192
    } // 8.8.7-osm.192
  }
}

