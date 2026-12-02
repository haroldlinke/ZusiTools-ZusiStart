// OllamaHilfeDlg.xaml.cs - Version: 8.8.4-osm.35 (2026-11-26) - neu: Anleitung zur Installation von Ollama fuer die KI-Zugsuche
// Name:        OllamaHilfeDlg.xaml.cs
// Path:        Dialogs/OllamaHilfeDlg.xaml.cs
// Author:      Harold Linke
// History of Change:
//   8.8.4-osm.35  2026-11-26  neu

using log4net;
using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using ZusiStart.KI;

namespace ZusiStart.Dialogs
{
  /// <summary>
  /// Erklaert, wie Ollama und das Sprachmodell installiert werden, mit Haftungshinweis.
  /// "Erneut pruefen" aktualisiert den Zustand hier und im KI-Zugsuche-Fenster.
  /// </summary>
  public partial class OllamaHilfeDlg : System.Windows.Window
  {
    private static readonly ILog _log = LogManager.GetLogger(typeof(OllamaHilfeDlg));

    /// <summary>Wird nach jeder Pruefung aufgerufen (z.B. um die Statuszeile im Hauptfenster zu aktualisieren).</summary>
    public Action<OllamaErgebnis>? NachPruefung { get; set; }

    public OllamaHilfeDlg()
    {
      InitializeComponent();
      tbxBefehl.Text = OllamaPruefung.ModellBefehl;
      ZeigeZustand(OllamaPruefung.LetztesErgebnis);
      Loaded += async (s, e) => await PruefeAsync();
    }

    public static void ZeigeStatusFarbe(System.Windows.Shapes.Ellipse ell, OllamaZustand z)
    {
      ell.Fill = z switch
      {
        OllamaZustand.Bereit => Brushes.LimeGreen,
        OllamaZustand.ModellFehlt => Brushes.Orange,
        OllamaZustand.NichtGefunden => Brushes.Red,
        _ => Brushes.Gray
      };
    }

    private void ZeigeZustand(OllamaErgebnis erg)
    {
      ZeigeStatusFarbe(ellStatus, erg.Zustand);
      tbStatus.Text = erg.Zustand switch
      {
        OllamaZustand.Bereit => "Alles bereit: Ollama läuft und das Modell " + OllamaPruefung.Modell + " ist vorhanden.",
        OllamaZustand.ModellFehlt => "Ollama läuft, aber das Modell " + OllamaPruefung.Modell + " fehlt – bitte Schritt 2 ausführen.",
        OllamaZustand.NichtGefunden => "Ollama wurde nicht gefunden (nicht installiert oder nicht gestartet).",
        _ => "Prüfe Ollama …"
      };
    }

    private async System.Threading.Tasks.Task PruefeAsync()
    {
      btnPruefen.IsEnabled = false;
      ZeigeZustand(new OllamaErgebnis());
      var erg = await OllamaPruefung.PruefeAsync();
      ZeigeZustand(erg);
      NachPruefung?.Invoke(erg);
      btnPruefen.IsEnabled = true;
    }

    private async void Pruefen_Click(object sender, RoutedEventArgs e) => await PruefeAsync();

    private void BefehlKopieren_Click(object sender, RoutedEventArgs e)
    {
      try { System.Windows.Clipboard.SetText(tbxBefehl.Text); }
      catch (Exception ex) { _log.Warn("Befehl kopieren: " + ex.Message); }
    }

    private static void OeffneLink(string url)
    {
      try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
      catch (Exception ex) { _log.Warn("Link öffnen: " + ex.Message); }
    }

    private void Link_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
    {
      OeffneLink(e.Uri.AbsoluteUri);
      e.Handled = true;
    }

    private void DownloadSeite_Click(object sender, RoutedEventArgs e) => OeffneLink(OllamaPruefung.DownloadSeite);

    private void Schliessen_Click(object sender, RoutedEventArgs e) => Close();

    // Fenster hat keinen Rahmen: mit der Maus verschiebbar machen
    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
      if (e.ButtonState == MouseButtonState.Pressed)
      {
        try { DragMove(); } catch { }
      }
    }
  }
}
