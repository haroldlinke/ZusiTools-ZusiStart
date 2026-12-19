// BusyOverlayWindow.xaml.cs - Version: 8.8.6-osm.168 (2026-12-18) - Compiler-Warnungen: PropertyChanged nullable
// BusyOverlayWindow.xaml.cs - Version: 8.8.6-osm.110 (2026-12-08) - Routegraph2Lib: Zugriffe auf ZusiStart ueber RoutegraphHost/RoutegraphDaten
// BusyOverlayWindow.xaml.cs - Version: 8.8.4-osm.65 (2026-11-28) - Datenmodell Routegraph2.Modell (ZusiKlassenlib2) statt ZusiBfpl.dll
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
//using ZusiCLIProject.FileLibrary.Zusi3; // 8.8.4-osm.65
using ZusiCLIProject.Routegraph2.Modell; // 8.8.4-osm.65
//using ZusiCLIProject.FileLibrary.Zusi3;
using ZusiCLIProject.Routegraph2;
//using ZusiStart.Data; // 8.8.6-osm.110


namespace Z8Routegraph2n
{
  public partial class BusyOverlayWindow : Window, INotifyPropertyChanged
  {
    private string _message = RoutegraphHost.Current.Uebersetze("Der Streckenplan wird erstellt..."); // 8.8.6-osm.110

    public string Message
    {
      get => _message;
      set
      {
        if (_message != value)
        {
          _message = value;
          OnPropertyChanged(nameof(Message));
        }
      }
    }

    public BusyOverlayWindow()
    {
      InitializeComponent();
      DataContext = this; // Bind to self
    }

    //public event PropertyChangedEventHandler PropertyChanged; // 8.8.6-osm.168
    public event PropertyChangedEventHandler? PropertyChanged; // 8.8.6-osm.168
    protected void OnPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
  }

}
