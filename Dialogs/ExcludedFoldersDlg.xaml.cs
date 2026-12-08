// ExcludedFoldersDlg.xaml.cs - Version: 8.8.6-osm.109 (2026-12-08) - ZusiKlassenLib 8.1.0 (NuGet) statt eigenem Ordner ZusiKlassenlib2
using System;
using System.Windows;
using System.Windows.Controls;
using log4net;
using ZusiStart.Data;
using ZusiKlassenLib; // 8.8.6-osm.109
using Microsoft.Win32; // For OpenFileDialog


namespace ZusiStart.Dialogs
{
  /// <summary>
  /// Interaktionslogik für ExcludedFoldersDlg.xaml.
  /// Ermöglicht dem Anwender, beliebige Ordner zu verwalten, die von der Suche nach
  /// Zusi-Daten ausgeschlossen werden sollen. Die Liste wird dauerhaft als JSON-Datei
  /// gespeichert (siehe DataManager.ExcludedFoldersFilePath).
  /// </summary>
  public partial class ExcludedFoldersDlg : Window
  {
    private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    public ExcludedFoldersDlg()
    {
      InitializeComponent();
    }

    private void ExcludedFoldersDialog_Loaded(object sender, RoutedEventArgs e)
    {
      // ObservableCollection direkt binden, damit Änderungen sofort in der ListBox sichtbar sind
      ListBox_ExcludedFolders.ItemsSource = DataManager.Instance.ExcludedFolders;
    }

    private void ListBox_ExcludedFolders_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      Button_Remove.IsEnabled = ListBox_ExcludedFolders.SelectedItem != null;
    }

    private void AddFolder_Click(object sender, RoutedEventArgs e)
    {
      using (var dialog = new System.Windows.Forms.FolderBrowserDialog())
      {
        dialog.Description = LocalizationManager.Translate("Ordner auswählen, der von der Suche ausgeschlossen werden soll");
        dialog.ShowNewFolderButton = false;

        if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
          DataPathType dtp = DataPathType.Unknown;
          string folder = Zusi.GetRelativePathOf(dialog.SelectedPath, ref dtp);
          if (folder.StartsWith("Timetables\\"))
            folder = folder.Substring(11);

          if (!string.IsNullOrWhiteSpace(folder))
          {
            _log.Debug("Füge ausgeschlossenen Ordner hinzu: " + folder);
            DataManager.Instance.AddExcludedFolder(folder);
          }
        }
      }
    }

    private void AddFile_Click(object sender, RoutedEventArgs e)
    {
      try
      {
        // Create and configure the OpenFileDialog
        OpenFileDialog openFileDialog = new OpenFileDialog
        {
          Title = "Fahrplandatei, die ausgeschlossenwerden soll, auswählen",
          Filter = "Fahrplandateien (*.fpn)|*.fpn|All Files (*.*)|*.*",
          InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
          Multiselect = false // Set to true if you want multiple file selection
        };

        // Show dialog and check if user clicked OK
        bool? result = openFileDialog.ShowDialog();

        if (result == true)
        {
          DataPathType dtp = DataPathType.Unknown;
          string folder = Zusi.GetRelativePathOf(openFileDialog.FileName, ref dtp);
          if (folder.StartsWith("Timetables\\"))
            folder = folder.Substring(11);

          if (!string.IsNullOrWhiteSpace(folder))
          {
            _log.Debug("Füge ausgeschlossenen Ordner hinzu: " + folder);
            DataManager.Instance.AddExcludedFolder(folder);
          }
        }
      }
      catch (Exception ex)
      {
        MessageBox.Show($"Error selecting file: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
      }
    }





    private void RemoveFolder_Click(object sender, RoutedEventArgs e)
    {
      if (ListBox_ExcludedFolders.SelectedItem is string folder)
      {
        _log.Debug("Entferne ausgeschlossenen Ordner: " + folder);
        DataManager.Instance.RemoveExcludedFolder(folder);
      }
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
      this.Close();
    }
  }
}
