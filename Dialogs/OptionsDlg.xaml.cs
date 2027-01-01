// OptionsDlg.xaml.cs - Version: 8.8.7-osm.244 (2027-01-01) - Option: bei Fahrt ab Signal auch die anderen Zuege kuerzen
// OptionsDlg.xaml.cs - Version: 8.8.7-osm.231 (2026-12-30) - Zusi-Datenbank verschluesselt laden (Fund 30)
// OptionsDlg.xaml.cs - Version: 8.8.7-osm.229 (2026-12-30) - ausgeblendete Haekchen fuer Vorlauf-/Nachlaufzeit entfernt, es gelten die Minuten (Fund 24)
// OptionsDlg.xaml.cs - Version: 8.8.7-osm.225 (2026-12-29) - Option "Ausfuehrliches Log für die Fehlersuche" (Issue 93)
// OptionsDlg.xaml.cs - Version: 8.8.7-osm.221 (2026-12-29) - Optionen sofort speichern und nicht angezeigte Werte behalten (Issue 81)
// OptionsDlg.xaml.cs - Version: 8.8.6-osm.168 (2026-12-18) - Compiler-Warnungen: unbenutzte Variablen/Felder, abgeschalteter Code
// OptionsDlg.xaml.cs - Version: 8.8.6-osm.131 (2026-12-15) - Auswahl "Verhalten bei Zugfahrt" statt Checkbox "ZusiStart nicht verstecken"
// OptionsDlg.xaml.cs - Version: 8.8.6-osm.109 (2026-12-08) - ZusiKlassenLib 8.1.0 (NuGet) statt eigenem Ordner ZusiKlassenlib2
using System;
using System.IO;
using ZusiStart.Miscellaneous; // 8.8.7-osm.231
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ZusiStart.Data;
using System.Globalization;
using log4net;

namespace ZusiStart.Dialogs
{
  /// <summary>
  /// Interaktionslogik für OptionsDlg.xaml
  /// </summary>
  public partial class OptionsDlg : Window
  {

    private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);


    public OptionsDlg()
    {
      InitializeComponent();
      // Sprache beim Öffnen setzen
    }

    private void OptionsDialog_Loaded(object sender, RoutedEventArgs e)
    {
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
      GetOptions();
    }

    private void SaveOptions_Click(object sender, RoutedEventArgs e)
    {
      SaveOptions();
    }

    // 8.8.6-osm.131: Dateiauswahl nur bei "Eigenes Layout anzeigen"
    private void ZugfahrtLayoutDateiAnzeigen() // 8.8.6-osm.131
    { // 8.8.6-osm.131
      if (Panel_ZugfahrtLayoutDatei != null && ComboBox_ZugfahrtVerhalten != null) // 8.8.6-osm.131
        Panel_ZugfahrtLayoutDatei.Visibility = ComboBox_ZugfahrtVerhalten.SelectedIndex == ZusiStart.Data.Options.ZugfahrtEigenesLayout ? Visibility.Visible : Visibility.Collapsed; // 8.8.6-osm.131
    } // 8.8.6-osm.131

    private void ComboBox_ZugfahrtVerhalten_SelectionChanged(object sender, SelectionChangedEventArgs e) // 8.8.6-osm.131
    { // 8.8.6-osm.131
      ZugfahrtLayoutDateiAnzeigen(); // 8.8.6-osm.131
    } // 8.8.6-osm.131

    private void ZugfahrtLayoutDatei_Click(object sender, RoutedEventArgs e) // 8.8.6-osm.131
    { // 8.8.6-osm.131
      string ordner = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), DataManager.localfoldername, "Layouts"); // 8.8.6-osm.131
      var dlg = new Microsoft.Win32.OpenFileDialog // 8.8.6-osm.131
      { // 8.8.6-osm.131
        Title = LocalizationManager.Translate("Layout-Datei auswählen"), // 8.8.6-osm.131
        Filter = LocalizationManager.Translate("Layout-Dateien") + " (*.xml)|*.xml", // 8.8.6-osm.131
        CheckFileExists = true, // 8.8.6-osm.131
      }; // 8.8.6-osm.131
      string aktuell = TextBox_ZugfahrtLayoutDatei.Text.Trim(); // 8.8.6-osm.131
      if (!string.IsNullOrEmpty(aktuell) && File.Exists(aktuell)) // 8.8.6-osm.131
      { // 8.8.6-osm.131
        dlg.InitialDirectory = System.IO.Path.GetDirectoryName(aktuell); // 8.8.6-osm.131
        dlg.FileName = System.IO.Path.GetFileName(aktuell); // 8.8.6-osm.131
      } // 8.8.6-osm.131
      else if (Directory.Exists(ordner)) // 8.8.6-osm.131
        dlg.InitialDirectory = ordner; // 8.8.6-osm.131
      if (dlg.ShowDialog(this) == true) // 8.8.6-osm.131
        TextBox_ZugfahrtLayoutDatei.Text = dlg.FileName; // 8.8.6-osm.131
    } // 8.8.6-osm.131

    private void ManageExcludedFolders_Click(object sender, RoutedEventArgs e)
    {
      var excludedFoldersDlg = new ExcludedFoldersDlg
      {
        Owner = this
      };
      excludedFoldersDlg.ShowDialog();
    }

    public void SaveOptions(bool programoptions = true)
    {
      // Sprache speichern
      if (ComboBox_Language.SelectedItem is ComboBoxItem item)
      {
        Properties.Settings.Default.Language = (string)item.Tag;
      }
      Properties.Settings.Default.LOG_Ausfuehrlich = CheckBox_LogAusfuehrlich.IsChecked ?? false; // 8.8.7-osm.225
      LogVerwaltung.SetzeAusfuehrlich(Properties.Settings.Default.LOG_Ausfuehrlich); // 8.8.7-osm.225
      Properties.Settings.Default.Save();

      string buchfahrplanlayout_selection = "Automatisch aus TRN-Datei";

      if (ComboBox_BuchfahrplanLayout.SelectedItem != null)
      {
        buchfahrplanlayout_selection = ComboBox_BuchfahrplanLayout.SelectedItem.ToString();
      }
      if (programoptions)
      {

        //var local_options = new Options // 8.8.7-osm.221
        //{ // 8.8.7-osm.221
          //Show_ZSK = true,// CheckBox_ZSK.IsChecked ?? false, // 8.8.7-osm.221
          //Show_ZDB = true, //CheckBox_ZDB.IsChecked ?? false, // 8.8.7-osm.221
                           ////Show_Bfpl = CheckBox_Bfpl.IsChecked ?? false, // 8.8.7-osm.221
          //ZSK_Url = TextBox_ZSK_URL.Text, // 8.8.7-osm.221
          //ZDB_Url = TextBox_ZDB_URL.Text, // 8.8.7-osm.221
          //Bfpl_Exe = TextBox_Bfpl_Exe.Text, // 8.8.7-osm.221
          //Start_FIS = true,//CheckBox_Start_FIS.IsChecked ?? false, // 8.8.7-osm.221
          //ZusiDisplay_Exe = TextBox_ZusiDisplay_Exe.Text, // 8.8.7-osm.221
          //ZusiDisplay_Param = TextBox_ZusiDisplay_Param.Text, // 8.8.7-osm.221
          //Start_ZusiMeter = true, //CheckBox_Start_ZusiMeter.IsChecked ?? false, // 8.8.7-osm.221
          //ZusiMeter_Exe = TextBox_ZusiMeter_Exe.Text, // 8.8.7-osm.221
          //ZusiMeter_Param = TextBox_ZusiMeter_Param.Text, // 8.8.7-osm.221
          //New_RenderEngine = CheckBox_New_RenderEngine.IsChecked ?? false, // 8.8.7-osm.221
          //Blickwinkel_value = TextBox_Blickwinkel.Text, // 8.8.7-osm.221
          //RemoteZusi = CheckBox_RemoteZusi.IsChecked ?? false, // 8.8.7-osm.221
          //RemoteZusiIP = TextBox_RemoteZusiIP.Text, // 8.8.7-osm.221
          //RemoteTrackingSupport = CheckBox_RemoteTrackingSupport.IsChecked ?? false, // 8.8.7-osm.221
          //DecoTrain_Separate = CheckBox_DecoTrain_Separate.IsChecked ?? false, // 8.8.7-osm.221
          ////DonotHideZusiStart = CheckBox_DonotHideZusiStart.IsChecked ?? false, // 8.8.6-osm.131 // 8.8.7-osm.221
          //DonotHideZusiStart = ComboBox_ZugfahrtVerhalten.SelectedIndex == ZusiStart.Data.Options.ZugfahrtNurInfofenster, // 8.8.6-osm.131 // 8.8.7-osm.221
          //ZugfahrtVerhalten = Math.Max(0, ComboBox_ZugfahrtVerhalten.SelectedIndex), // 8.8.6-osm.131 // 8.8.7-osm.221
          //ZugfahrtLayoutDatei = TextBox_ZugfahrtLayoutDatei.Text.Trim(), // 8.8.6-osm.131 // 8.8.7-osm.221
          //OptionenMigration = DataManager.Instance.options.OptionenMigration, // 8.8.6-osm.131 // 8.8.7-osm.221
          ////StartOnlySelectedTrain = CheckBox_StartOnlySelectedTrain.IsChecked ?? false, // 8.8.7-osm.221
          //Show_ZusiMeter_Data = CheckBox_Show_ZusiMeter_Data.IsChecked ?? false, // 8.8.7-osm.221
          //ZusiMeter_Standard_Layoutfile = TextBox_ZusiMeter_Standard_Layoutfile.Text, // 8.8.7-osm.221
          //RO_starttime_no_decotrains = CheckBox_RO_starttime_no_decotrains.IsChecked ?? false, // 8.8.7-osm.221
          //RO_trainselectioncriteria_Stations = CheckBox_RO_trainselectioncriteria_Stations.IsChecked ?? false, // 8.8.7-osm.221
          //RO_trainselection_Streckenmodule = CheckBox_RO_trainselection_Streckenmodule.IsChecked ?? false, // 8.8.7-osm.221
          //RO_use_vorlaufzeit = CheckBox_RO_Vorlauf.IsChecked ?? false, // 8.8.7-osm.221
          //RO_vorlaufzeit = TextBox_RO_Vorlauf.Value, // 8.8.7-osm.221
          //RO_use_nachlaufzeit = CheckBox_RO_Nachlauf.IsChecked ?? false, // 8.8.7-osm.221
          //RO_nachlaufzeit = TextBox_RO_Nachlauf.Value, // 8.8.7-osm.221
          //Buchfahrplanlayout = buchfahrplanlayout_selection, // 8.8.7-osm.221
        //}; // 8.8.7-osm.221
        //DataManager.Instance.options = local_options; // 8.8.7-osm.221
        // vorhandenes Objekt aendern: Werte, die der Dialog nicht zeigt, bleiben so erhalten
        var opt = DataManager.Instance.options; // 8.8.7-osm.221
        opt.Show_ZSK = true; // 8.8.7-osm.221
        opt.Show_ZDB = true; // 8.8.7-osm.221
        opt.ZSK_Url = TextBox_ZSK_URL.Text; // 8.8.7-osm.221
        opt.ZDB_Url = TextBox_ZDB_URL.Text; // 8.8.7-osm.221
        opt.Bfpl_Exe = TextBox_Bfpl_Exe.Text; // 8.8.7-osm.221
        opt.Start_FIS = true; // 8.8.7-osm.221
        opt.ZusiDisplay_Exe = TextBox_ZusiDisplay_Exe.Text; // 8.8.7-osm.221
        opt.ZusiDisplay_Param = TextBox_ZusiDisplay_Param.Text; // 8.8.7-osm.221
        opt.Start_ZusiMeter = true; // 8.8.7-osm.221
        opt.ZusiMeter_Exe = TextBox_ZusiMeter_Exe.Text; // 8.8.7-osm.221
        opt.ZusiMeter_Param = TextBox_ZusiMeter_Param.Text; // 8.8.7-osm.221
        opt.New_RenderEngine = CheckBox_New_RenderEngine.IsChecked ?? false; // 8.8.7-osm.221
        opt.Blickwinkel_value = TextBox_Blickwinkel.Text; // 8.8.7-osm.221
        opt.RemoteZusi = CheckBox_RemoteZusi.IsChecked ?? false; // 8.8.7-osm.221
        opt.RemoteZusiIP = TextBox_RemoteZusiIP.Text; // 8.8.7-osm.221
        opt.RemoteTrackingSupport = CheckBox_RemoteTrackingSupport.IsChecked ?? false; // 8.8.7-osm.221
        opt.DecoTrain_Separate = CheckBox_DecoTrain_Separate.IsChecked ?? false; // 8.8.7-osm.221
        opt.DonotHideZusiStart = ComboBox_ZugfahrtVerhalten.SelectedIndex == ZusiStart.Data.Options.ZugfahrtNurInfofenster; // 8.8.7-osm.221
        opt.ZugfahrtVerhalten = Math.Max(0, ComboBox_ZugfahrtVerhalten.SelectedIndex); // 8.8.7-osm.221
        opt.ZugfahrtLayoutDatei = TextBox_ZugfahrtLayoutDatei.Text.Trim(); // 8.8.7-osm.221
        opt.Show_ZusiMeter_Data = CheckBox_Show_ZusiMeter_Data.IsChecked ?? false; // 8.8.7-osm.221
        opt.ZusiMeter_Standard_Layoutfile = TextBox_ZusiMeter_Standard_Layoutfile.Text; // 8.8.7-osm.221
        opt.RO_starttime_no_decotrains = CheckBox_RO_starttime_no_decotrains.IsChecked ?? false; // 8.8.7-osm.221
        opt.RO_trainselectioncriteria_Stations = CheckBox_RO_trainselectioncriteria_Stations.IsChecked ?? false; // 8.8.7-osm.221
        opt.RO_trainselection_Streckenmodule = CheckBox_RO_trainselection_Streckenmodule.IsChecked ?? false; // 8.8.7-osm.221
        opt.RO_andere_zuege_kuerzen = CheckBox_RO_andere_zuege_kuerzen.IsChecked ?? false; // 8.8.7-osm.244
        //opt.RO_use_vorlaufzeit = CheckBox_RO_Vorlauf.IsChecked ?? false; // 8.8.7-osm.221 // 8.8.7-osm.229

        opt.RO_vorlaufzeit = TextBox_RO_Vorlauf.Value; // 8.8.7-osm.221
        //opt.RO_use_nachlaufzeit = CheckBox_RO_Nachlauf.IsChecked ?? false; // 8.8.7-osm.221 // 8.8.7-osm.229

        opt.RO_nachlaufzeit = TextBox_RO_Nachlauf.Value; // 8.8.7-osm.221
        opt.Buchfahrplanlayout = buchfahrplanlayout_selection; // 8.8.7-osm.221
        DataManager.Instance.SaveGeneralOptions(); // sofort in die Datei, nicht erst beim Beenden // 8.8.7-osm.221
      }
      DataManager.Instance.main_window.ZSKButtonVisibility = DataManager.Instance.options.Show_ZSK ? Visibility.Visible : Visibility.Collapsed;
      DataManager.Instance.main_window.ZDBButtonVisibility = DataManager.Instance.options.Show_ZDB ? Visibility.Visible : Visibility.Collapsed;
      DataManager.Instance.main_window.BfpButtonVisibility = DataManager.Instance.options.Show_Bfpl ? Visibility.Visible : Visibility.Collapsed;
      this.Close();
      if (DataManager.Instance.options.RemoteZusi)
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

    private void UpdateLanguageComboBoxTexts()
    {
      ComboBoxItem_Auto.Content = LocalizationManager.Translate("Automatisch");
      ComboBoxItem_De.Content = LocalizationManager.Translate("Deutsch");
      ComboBoxItem_En.Content = LocalizationManager.Translate("Englisch");
      ComboBoxItem_Fr.Content = LocalizationManager.Translate("Französisch");
    }

    //Native Directorys for BuchfahrplanDLL 
    private static string[] NativeDirectorys;

    public static void ManualInitNativeStandardsFileName(string nativeStandardsFilePath)
    {
      NativeDirectorys = [];
      NativeDirectorys.Append("Automatic");
      string[] array = File.ReadAllText(nativeStandardsFilePath, Encoding.UTF8).Split(new string[1] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
      foreach (string text in array)
      {
        if (!text.StartsWith(";"))
        {
          string[] array2 = text.Split('\t');
          if (array2.Length >= 2)
          {
            NativeDirectorys.Append(array2[0]);
          }
        }
      }
    }

    private void GetOptions()
    {
      var local_options = DataManager.Instance.options;

      //CheckBox_ZSK.IsChecked = local_options.Show_ZSK;
      if (!string.IsNullOrEmpty(local_options.ZSK_Url))
        TextBox_ZSK_URL.Text = local_options.ZSK_Url;
      else
      {
        TextBox_ZSK_URL.Text = "https://www.zusi-sk.eu/";
      }

      //CheckBox_ZDB.IsChecked = local_options.Show_ZDB;
      if (!string.IsNullOrEmpty(local_options.ZDB_Url))
        TextBox_ZDB_URL.Text = local_options.ZDB_Url;
      else
      {
        //TextBox_ZDB_URL.Text = "http://zusidatenbank.de/?zusistart"; // 8.8.7-osm.231
        TextBox_ZDB_URL.Text = ZusiDatenbank.Startseite; // 8.8.7-osm.231
      }

      //CheckBox_Bfpl.IsChecked = local_options.Show_Bfpl;
      if (!string.IsNullOrEmpty(local_options.Bfpl_Exe))
        TextBox_Bfpl_Exe.Text = local_options.Bfpl_Exe;
      else
      {
        TextBox_Bfpl_Exe.Text = DataManager.Instance.BildfahrplanExePath;
      }

      //CheckBox_Zusi_Exe.IsChecked = local_options.Zusi_Exe_indiv;
      //if (!string.IsNullOrEmpty(local_options.Zusi_Exe))
      //  TextBox_Zusi_Exe.Text = local_options.Zusi_Exe;
      //else
      //{
      //  TextBox_Zusi_Exe.Text = "";
      //}
      //CheckBox_Start_FIS.IsChecked = local_options.Start_FIS;
      if (!string.IsNullOrEmpty(local_options.ZusiDisplay_Exe))
        TextBox_ZusiDisplay_Exe.Text = local_options.ZusiDisplay_Exe;
      else
      {
        TextBox_ZusiDisplay_Exe.Text = DataManager.Instance.ZusiDisplayStartCmd;
      }
      if (!string.IsNullOrEmpty(local_options.ZusiDisplay_Param))
        TextBox_ZusiDisplay_Param.Text = local_options.ZusiDisplay_Param;
      else
      {
        TextBox_ZusiDisplay_Param.Text = DataManager.Instance.ZusiDisplayStartParam;
      }
      //CheckBox_Start_ZusiMeter.IsChecked = local_options.Start_ZusiMeter;
      if (!string.IsNullOrEmpty(local_options.ZusiMeter_Exe))
        TextBox_ZusiMeter_Exe.Text = local_options.ZusiMeter_Exe;
      else
      {
        TextBox_ZusiMeter_Exe.Text = DataManager.Instance.ZusiMeterStartCmd;
      }
      if (!string.IsNullOrEmpty(local_options.ZusiMeter_Param))
        TextBox_ZusiMeter_Param.Text = local_options.ZusiMeter_Param;
      else
      {
        TextBox_ZusiMeter_Param.Text = DataManager.Instance.ZusiMeterStartParam;
      }

      CheckBox_Show_ZusiMeter_Data.IsChecked = local_options.Show_ZusiMeter_Data;
      if (!string.IsNullOrEmpty(local_options.ZusiMeter_Standard_Layoutfile))
        TextBox_ZusiMeter_Standard_Layoutfile.Text = local_options.ZusiMeter_Standard_Layoutfile;
      else
      {
        TextBox_ZusiMeter_Standard_Layoutfile.Text = DataManager.Instance.options.ZusiMeter_Standard_Layoutfile;
      }
      if (!string.IsNullOrEmpty(local_options.ZusiMeter_Param))
        TextBox_ZusiMeter_Param.Text = local_options.ZusiMeter_Param;
      else
      {
        TextBox_ZusiMeter_Param.Text = DataManager.Instance.ZusiMeterStartParam;
      }

      CheckBox_New_RenderEngine.IsChecked = local_options.New_RenderEngine;
      TextBox_Blickwinkel.Text = local_options.Blickwinkel_value;

      CheckBox_RemoteZusi.IsChecked = local_options.RemoteZusi;
      TextBox_RemoteZusiIP.Text = local_options.RemoteZusiIP;
      CheckBox_RemoteTrackingSupport.IsChecked = local_options.RemoteTrackingSupport;

      if (DataManager.Instance.options.RemoteZusi)
      {
        ((RoutedUICommand)MainWindow.StartTrainCommand).Text = LocalizationManager.Translate("Remote Zug monitoren");
        DataManager.Instance.main_window.BtnStartTrain.Content = ((RoutedUICommand)MainWindow.StartTrainCommand).Text;
      }
      else
      {
        ((RoutedUICommand)MainWindow.StartTrainCommand).Text = LocalizationManager.Translate("Ausgewählten Zug fahren");
        DataManager.Instance.main_window.BtnStartTrain.Content = ((RoutedUICommand)MainWindow.StartTrainCommand).Text;
      }
      // Sprache im Dialog auf aktuelle Auswahl setzen

      CheckBox_DecoTrain_Separate.IsChecked = local_options.DecoTrain_Separate;
      CheckBox_LogAusfuehrlich.IsChecked = Properties.Settings.Default.LOG_Ausfuehrlich; // 8.8.7-osm.225
      //CheckBox_DonotHideZusiStart.IsChecked = local_options.DonotHideZusiStart; // 8.8.6-osm.131
      ComboBox_ZugfahrtVerhalten.SelectedIndex = Math.Clamp(local_options.ZugfahrtVerhalten, 0, 3); // 8.8.6-osm.131
      TextBox_ZugfahrtLayoutDatei.Text = local_options.ZugfahrtLayoutDatei ?? ""; // 8.8.6-osm.131
      ZugfahrtLayoutDateiAnzeigen(); // 8.8.6-osm.131
      //CheckBox_StartOnlySelectedTrain.IsChecked = local_options.StartOnlySelectedTrain;

      CheckBox_RO_starttime_no_decotrains.IsChecked= local_options.RO_starttime_no_decotrains;
      CheckBox_RO_trainselectioncriteria_Stations.IsChecked= local_options.RO_trainselectioncriteria_Stations;
      CheckBox_RO_trainselection_Streckenmodule.IsChecked = local_options.RO_trainselection_Streckenmodule;
      CheckBox_RO_andere_zuege_kuerzen.IsChecked = local_options.RO_andere_zuege_kuerzen; // 8.8.7-osm.244
      //CheckBox_RO_Vorlauf.IsChecked = local_options.RO_use_vorlaufzeit; // 8.8.7-osm.229

      TextBox_RO_Vorlauf.Value= local_options.RO_vorlaufzeit;
      //CheckBox_RO_Nachlauf.IsChecked = local_options.RO_use_nachlaufzeit; // 8.8.7-osm.229

      TextBox_RO_Nachlauf.Value = local_options.RO_nachlaufzeit;

      string currentLang = DataManager.CurrentLanguage ?? "auto";
      foreach (ComboBoxItem item in ComboBox_Language.Items)
      {
        if ((string)item.Tag == currentLang)
        {
          ComboBox_Language.SelectedItem = item;
          break;
        }
      }
      UpdateLanguageComboBoxTexts();

      try
      {
        _log.Debug("Intializiere Buchfahrplanlayouts...");
        ComboBox_BuchfahrplanLayout.Items.Clear();
        ComboBox_BuchfahrplanLayout.Items.Add("Automatisch aus TRN-Datei");

        //ZusiKlassenLib.DataPathType _dataPath = ZusiKlassenLib.DataPathType.Unknown; // 8.8.6-osm.109 // 8.8.6-osm.168
        _log.Debug("Lade Buchfahrplanlayouts aus NativeStandards.csv");
        string nativestandards_csv_file = ZusiKlassenLib.Zusi.ZusiPath + @"_InstSetup\lib\timetable\lib\NativeStandards.csv"; // 8.8.6-osm.109

        if (nativestandards_csv_file == null || !File.Exists(nativestandards_csv_file))
        {
          _log.Error("NativeStandards.csv nicht gefunden. Buchfahrplanlayouts können nicht geladen werden.");
          return;
        }
        string[] layout_array = File.ReadAllText(nativestandards_csv_file, Encoding.UTF8).Split(new string[1] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);

        _log.Debug($"Gefundene Buchfahrplanlayouts: {layout_array.Length}");

        foreach (string data in layout_array)
        {
          if (!data.StartsWith(";"))
          {
            string[] array2 = data.Split('\t');

            if (array2.Length >= 2)
            {
              ComboBox_BuchfahrplanLayout.Items.Add(array2[0]);
            }
          }
        }
        if (ComboBox_BuchfahrplanLayout.Items.Contains(local_options.Buchfahrplanlayout))
        {
          ComboBox_BuchfahrplanLayout.SelectedItem = local_options.Buchfahrplanlayout;
        }
        _log.Debug($"Aktuelles Buchfahrplanlayout: {local_options.Buchfahrplanlayout}");
      }
      catch (Exception ex)
      {
        _log.Error("Fehler beim Laden der Buchfahrplanlayouts: " + ex.Message);
      }


        //string currenttraincat = local_options.CurrentTrainCat ?? "all";
        //foreach (ComboBoxItem item in ComboBox_TrainCategories.Items)
        //{
        //  if ((string)item.Tag == currenttraincat)
        //  {
        //    ComboBox_TrainCategories.SelectedItem = item;
        //    break;
        //  }
        //}
      }
  }
}
