// SignalGleisEditorWindow.xaml.cs - Version: 8.8.7-osm.228 (2026-12-30) - Signalnamen mit Komma, Fehler beim Speichern melden (Fund 32)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ZusiStart.Controls;
using ZusiStart.Miscellaneous; // 8.8.7-osm.228

namespace ZusiStart.Gleisbelegung
{
  /// <summary>
  /// Interaktionslogik für SignalGleisEditorWindow.xaml
  /// </summary>
  /// 
  public class SignalGleisRow
  {
    public string Signal { get; set; }
    public int Gleis { get; set; }
    public string Richtung { get; set; }
  }

  public partial class SignalGleisEditorWindow : Window
  {
    private string _file;
    private List<SignalGleisRow> _rows = new();

    public SignalGleisEditorWindow(string stationName)
    {
      InitializeComponent();

      _file = GleisbelegungControl.GetMappingFileForStation(stationName);

      LoadCsv();
      Grid.ItemsSource = _rows;
    }

    private void LoadCsv()
    {
      _rows.Clear();

      //if (!File.Exists(_file)) // 8.8.7-osm.228
        //return; // 8.8.7-osm.228

      //foreach (var line in File.ReadAllLines(_file).Skip(1)) // 8.8.7-osm.228
      //{ // 8.8.7-osm.228
        //var parts = line.Split(','); // 8.8.7-osm.228
        //if (parts.Length >= 2 && int.TryParse(parts[1], out int gleis)) // 8.8.7-osm.228
        //{ // 8.8.7-osm.228
          //_rows.Add(new SignalGleisRow // 8.8.7-osm.228
          //{ // 8.8.7-osm.228
            //Signal = parts[0], // 8.8.7-osm.228
            //Gleis = gleis, // 8.8.7-osm.228
            //Richtung = parts.Length >= 3 ? parts[2] : "" // 8.8.7-osm.228
          //}); // 8.8.7-osm.228
        //} // 8.8.7-osm.228
      //} // 8.8.7-osm.228
      foreach (var zeile in GleisZuordnung.LiesDatei(_file)) // 8.8.7-osm.228
        _rows.Add(new SignalGleisRow { Signal = zeile.Signal, Gleis = zeile.Gleis, Richtung = zeile.Richtung }); // 8.8.7-osm.228
    }

    //private void SaveCsv() // 8.8.7-osm.228
    private bool SaveCsv() // 8.8.7-osm.228
    {
      //using (var sw = new StreamWriter(_file, false)) // 8.8.7-osm.228
      try // 8.8.7-osm.228
      {
        //sw.WriteLine("Signal,Gleis,Richtung"); // 8.8.7-osm.228

        //foreach (var row in _rows) // 8.8.7-osm.228
        //{ // 8.8.7-osm.228
          //sw.WriteLine($"{row.Signal},{row.Gleis},{row.Richtung}"); // 8.8.7-osm.228
        //} // 8.8.7-osm.228
        GleisZuordnung.SchreibeDatei(_file, _rows.Select(row => (row.Signal, row.Gleis, row.Richtung))); // 8.8.7-osm.228
        return true; // 8.8.7-osm.228
      } // 8.8.7-osm.228
      catch (Exception ex) // 8.8.7-osm.228
      { // 8.8.7-osm.228
        Meldung.Zeige("Die Zuordnungen konnten nicht gespeichert werden.", ex); // 8.8.7-osm.228
        return false; // 8.8.7-osm.228
      }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
      //SaveCsv(); // 8.8.7-osm.228
      if (!SaveCsv()) // 8.8.7-osm.228
        return; // 8.8.7-osm.228
      MessageBox.Show("Zuordnungen gespeichert.", "OK", MessageBoxButton.OK);
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
      //SaveCsv(); // 8.8.7-osm.228
      if (!SaveCsv()) // 8.8.7-osm.228
        return; // Fenster offen lassen, sonst gehen die Eingaben verloren // 8.8.7-osm.228
      Close();
    }

    private void DeleteRow_Click(object sender, RoutedEventArgs e)
    {
      if (sender is Button btn && btn.DataContext is SignalGleisRow entry)
      {
        if (MessageBox.Show($"Signal '{entry.Signal}' wirklich löschen?",
                            "Löschen",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Warning) == MessageBoxResult.Yes)
        {
          _rows.Remove(entry);
          Grid.Items.Refresh();
        }
      }
    }

    private void AddSignal_Click(object sender, RoutedEventArgs e)
    {
      var newEntry = new SignalGleisRow
      {
        Signal = "",
        Gleis = 0,
        Richtung = ""
      };

      _rows.Add(newEntry);
      Grid.Items.Refresh();
      // Optional: direkt in Edit‑Modus springen
      Grid.SelectedItem = newEntry;
      Grid.ScrollIntoView(newEntry);
    }

  }

}
