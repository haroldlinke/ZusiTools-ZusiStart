// StartAbSignalDialog.xaml.cs - Version: 8.8.7-osm.245 (2027-01-01) - "Abschnitt fahren": Beginn, Fahrtdauer und Ende der Fahrt auswaehlen
// StartAbSignalDialog.xaml.cs - Version: 8.8.7-osm.233 (2026-12-30) - neu: Signal auswaehlen, vor dem die Fahrt beginnt
using System.Collections.Generic;
using System.Linq; // 8.8.7-osm.245
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Xml.Linq; // 8.8.7-osm.245
using ZusiStart.Data;

namespace ZusiStart.Dialogs
{
  public partial class StartAbSignalDialog : Window
  {
    //public Startstelle? Auswahl => Liste.SelectedItem as Startstelle; // 8.8.7-osm.245
    private readonly XElement _zug; // 8.8.7-osm.245
    private Startstelle? Beginn => Liste.SelectedItem as Startstelle; // 8.8.7-osm.245
    private Endstelle? Schluss => EndeListe.SelectedItem as Endstelle; // 8.8.7-osm.245

    /// <summary>null = Start wie im Fahrplan</summary> // 8.8.7-osm.245
    public Startstelle? Anfang => Beginn?.ErsterEintrag > 0 ? Beginn : null; // 8.8.7-osm.245
    /// <summary>null = bis zum Ende des Fahrplans</summary> // 8.8.7-osm.245
    public Endstelle? Ende => Schluss?.Fahrplanende == false ? Schluss : null; // 8.8.7-osm.245

    //public StartAbSignalDialog(string zug, IReadOnlyList<Startstelle> stellen) // 8.8.7-osm.245
    public StartAbSignalDialog(string zugname, XElement zug, IReadOnlyList<Startstelle> stellen) // 8.8.7-osm.245
    {
      _zug = zug; // 8.8.7-osm.245
      InitializeComponent();
      //Kopf.Text = zug; // 8.8.7-osm.245
      Kopf.Text = zugname; // 8.8.7-osm.245
      Liste.ItemsSource = stellen;
      Liste.SelectedIndex = 0; // 8.8.7-osm.245
    }

    //private void Liste_SelectionChanged(object sender, SelectionChangedEventArgs e) => BtnStart.IsEnabled = Auswahl != null; // 8.8.7-osm.245
    private void Liste_SelectionChanged(object sender, SelectionChangedEventArgs e) // 8.8.7-osm.245
    { // 8.8.7-osm.245
      EndeListe.ItemsSource = Beginn == null ? null : StartAbSignal.ErmittleEnden(_zug, Beginn.ErsterEintrag); // 8.8.7-osm.245
      SchlageEndeVor(); // 8.8.7-osm.245
      BtnStart.IsEnabled = Beginn != null; // 8.8.7-osm.245
    } // 8.8.7-osm.245

    private void Dauer_TextChanged(object sender, TextChangedEventArgs e) => SchlageEndeVor(); // 8.8.7-osm.245

    private void SchlageEndeVor() // 8.8.7-osm.245
    { // 8.8.7-osm.245
      if (EndeListe?.ItemsSource is not List<Endstelle> enden) // beim Aufbau des Fensters // 8.8.7-osm.245
        return; // 8.8.7-osm.245
      EndeListe.SelectedItem = int.TryParse(Dauer.Text, out int minuten) && minuten > 0 ? StartAbSignal.SchlageEndeVor(enden, minuten) : enden.LastOrDefault(); // 8.8.7-osm.245
      if (EndeListe.SelectedItem != null) // 8.8.7-osm.245
        EndeListe.ScrollIntoView(EndeListe.SelectedItem); // 8.8.7-osm.245
    } // 8.8.7-osm.245

    private void EndeListe_SelectionChanged(object sender, SelectionChangedEventArgs e) // 8.8.7-osm.245
      => Ergebnis.Text = Beginn == null || Schluss == null ? "" : $"Fahrt von {Beginn.Betriebsstelle} bis {Schluss.Betriebsstelle}, Ankunft {Schluss.ZeitText}, Fahrtdauer {Schluss.DauerText}"; // 8.8.7-osm.245

    private void Liste_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
      //if ((e.OriginalSource as FrameworkElement)?.DataContext is Startstelle) // 8.8.7-osm.245
      if ((e.OriginalSource as FrameworkElement)?.DataContext is Startstelle or Endstelle) // 8.8.7-osm.245
        DialogResult = true;
    }

    private void Start_Click(object sender, RoutedEventArgs e) => DialogResult = true;
  }
}
