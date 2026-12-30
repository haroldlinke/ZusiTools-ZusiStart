// StartAbSignalDialog.xaml.cs - Version: 8.8.7-osm.233 (2026-12-30) - neu: Signal auswaehlen, vor dem die Fahrt beginnt
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ZusiStart.Data;

namespace ZusiStart.Dialogs
{
  public partial class StartAbSignalDialog : Window
  {
    public Startstelle? Auswahl => Liste.SelectedItem as Startstelle;

    public StartAbSignalDialog(string zug, IReadOnlyList<Startstelle> stellen)
    {
      InitializeComponent();
      Kopf.Text = zug;
      Liste.ItemsSource = stellen;
    }

    private void Liste_SelectionChanged(object sender, SelectionChangedEventArgs e) => BtnStart.IsEnabled = Auswahl != null;

    private void Liste_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
      if ((e.OriginalSource as FrameworkElement)?.DataContext is Startstelle)
        DialogResult = true;
    }

    private void Start_Click(object sender, RoutedEventArgs e) => DialogResult = true;
  }
}
