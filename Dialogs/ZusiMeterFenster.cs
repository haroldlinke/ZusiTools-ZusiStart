// ZusiMeterFenster.cs - Version: 8.8.6-osm.125 (2026-12-10) - aktiviertes Layout (Optionen) hat Vorrang vor dem Startparameter
// ZusiMeterFenster.cs - Version: 8.8.6-osm.124 (2026-12-10) - neu: Startoption "ZusiMeter starten" zeigt das aktuelle Layout mit dem eingebauten ZusiMeter in einem eigenen Fenster (statt ZusiMeter.exe zu starten)
// Das Fenster verhaelt sich wie die eigenstaendige ZusiMeter-App, die mit einer Layoutdatei gestartet wird:
// Layout sofort sichtbar, dazu Menue, Layoutauswahl, Editor und Optionen (ZusiMeterAppControl aus ZusiMeterLib).
// Position, Groesse und "Immer im Vordergrund" stehen in der Einstellung ZM_FensterPosition.
using log4net;
using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Windows;
using ZusiMeter;
using ZusiStart.Data;

namespace ZusiStart.Dialogs
{
  public class ZusiMeterFenster : Window // 8.8.6-osm.124
  {
    private static readonly ILog _log = LogManager.GetLogger(typeof(ZusiMeterFenster));

    private static ZusiMeterFenster _offen; // es gibt hoechstens ein Fenster

    private readonly ZusiMeterAppControl _zusiMeter;

    public static bool IstOffen => _offen != null;

    //---------------------------------------------------------------------
    // Fenster mit dem aktuellen Layout oeffnen; ist es schon offen, nur nach vorne holen
    public static void Oeffnen()
    {
      try
      {
        if (_offen != null)
        {
          if (_offen.WindowState == WindowState.Minimized)
            _offen.WindowState = WindowState.Normal;
          _offen.Activate();
          _log.Info("ZusiMeter-Fenster ist schon offen - nach vorne geholt");
          return;
        }
        string layout = AktuellesLayout();
        _log.Info($"ZusiMeter-Fenster oeffnen mit Layout '{layout}'");
        _offen = new ZusiMeterFenster(layout);
        _offen.Show();
      }
      catch (Exception ex)
      {
        _log.Error("ZusiMeter-Fenster oeffnen: " + ex);
        _offen = null;
      }
    }

    // Beim Beenden von ZusiStart: ungespeicherte Layout-Aenderungen abfragen; false = Beenden abbrechen
    public static bool BeendenErlaubt()
    {
      return _offen == null || _offen._zusiMeter.BeendenErlaubt();
    }

    // Fenster schliessen (Zusi beendet, ZusiStart beendet); fragt bei ungespeicherten Aenderungen nach
    public static void Schliessen()
    {
      try
      {
        _offen?.Close();
      }
      catch (Exception ex)
      {
        _log.Error("ZusiMeter-Fenster schliessen: " + ex.Message);
      }
    }

    //---------------------------------------------------------------------
    // Aktuelles Layout: die ZusiMeter-Layout-Datei aus den Optionen ("Aktuelles Layout aktivieren", Reiter "ZusiMeter"); // 8.8.6-osm.125
    // sonst der Startparameter aus den Optionen, wenn er eine vorhandene .zmlf-Datei ist; sonst das Standardlayout von ZusiMeter // 8.8.6-osm.125
    // 8.8.6-osm.125: Reihenfolge geaendert - zuerst das aktivierte Layout (ZusiMeter-Layout-Datei in den Optionen), dann der Startparameter
    public static string AktuellesLayout()
    {
      //string param = (DataManager.Instance.options?.ZusiMeter_Param ?? "").Trim().Trim('"'); // 8.8.6-osm.125
      //if (param.EndsWith(".zmlf", StringComparison.OrdinalIgnoreCase) && File.Exists(param)) // 8.8.6-osm.125
      //  return param; // 8.8.6-osm.125
      string optionen = DataManager.Instance.options?.ZusiMeter_Standard_Layoutfile ?? "";
      if (!string.IsNullOrEmpty(optionen) && File.Exists(optionen))
        return optionen;
      string param = (DataManager.Instance.options?.ZusiMeter_Param ?? "").Trim().Trim('"'); // 8.8.6-osm.125
      if (param.EndsWith(".zmlf", StringComparison.OrdinalIgnoreCase) && File.Exists(param)) // 8.8.6-osm.125
        return param; // 8.8.6-osm.125
      string standard = ZusiMeterHost.Datei("ZusiMeterLayouts", "Zusimeter_Standard_Layout.zmlf");
      return File.Exists(standard) ? standard : null; // null: Layoutauswahl anzeigen
    }

    //---------------------------------------------------------------------
    private ZusiMeterFenster(string layout)
    {
      this.Title = "ZusiMeter" + (string.IsNullOrEmpty(layout) ? "" : " - " + Path.GetFileNameWithoutExtension(layout));
      this.Width = 1200;
      this.Height = 800;
      this.MinWidth = 400;
      this.MinHeight = 300;
      this.ResizeMode = ResizeMode.CanResize;
      this.SnapsToDevicePixels = true;
      this.UseLayoutRounding = true;
      this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
      this.ShowInTaskbar = true;
      this.SetResourceReference(Window.BackgroundProperty, "NewBackgroundBrush");

      this._zusiMeter = string.IsNullOrEmpty(layout) ? new ZusiMeterAppControl() : new ZusiMeterAppControl(layout);
      this.Content = this._zusiMeter;

      this.PositionLaden();
      this.Closing += this.Fenster_Closing;
      this.Closed += this.Fenster_Closed;
    }

    // Dieses Fenster darf ZusiMeter an das Layout anpassen (ZusiStartZusiMeterHost.FensterAnpassbarFuer)
    public static bool IstZusiMeterFenster(Window fenster) => fenster is ZusiMeterFenster;

    private void Fenster_Closing(object sender, CancelEventArgs e)
    {
      if (!this._zusiMeter.BeendenErlaubt()) // ungespeicherte Aenderungen im Layout-Editor
      {
        e.Cancel = true;
        return;
      }
      this._zusiMeter.FenstergroesseZuruecksetzen(); // vom Anwender eingestellte Groesse speichern, nicht die an das Layout angepasste
      this.PositionSpeichern();
    }

    private void Fenster_Closed(object sender, EventArgs e)
    {
      try
      {
        this._zusiMeter.Beenden(); // Verbindung zu Zusi und Datenverarbeitung beenden
      }
      catch (Exception ex)
      {
        _log.Error("ZusiMeter-Fenster beenden: " + ex.Message);
      }
      if (_offen == this)
        _offen = null;
      _log.Info("ZusiMeter-Fenster geschlossen");
    }

    //---------------------------------------------------------------------
    // Einstellung ZM_FensterPosition: "Links;Oben;Breite;Hoehe;Vordergrund" (Zahlen invariant)
    private void PositionLaden()
    {
      try
      {
        string text = Properties.Settings.Default.ZM_FensterPosition;
        if (string.IsNullOrEmpty(text))
          return;
        string[] teile = text.Split(';');
        if (teile.Length < 5)
          return;
        double left = double.Parse(teile[0], CultureInfo.InvariantCulture);
        double top = double.Parse(teile[1], CultureInfo.InvariantCulture);
        double width = double.Parse(teile[2], CultureInfo.InvariantCulture);
        double height = double.Parse(teile[3], CultureInfo.InvariantCulture);
        bool topmost = teile[4] == "1";
        // nur uebernehmen, wenn die Position auf einem der Bildschirme liegt
        if (left < SystemParameters.VirtualScreenLeft || top < SystemParameters.VirtualScreenTop
            || left > SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth - 50
            || top > SystemParameters.VirtualScreenTop + SystemParameters.VirtualScreenHeight - 50)
          return;
        this.WindowStartupLocation = WindowStartupLocation.Manual;
        this.Left = left;
        this.Top = top;
        this.Topmost = topmost;
        if (width >= this.MinWidth && height >= this.MinHeight)
        {
          this.Width = Math.Min(width, SystemParameters.VirtualScreenWidth);
          this.Height = Math.Min(height, SystemParameters.VirtualScreenHeight);
        }
      }
      catch (Exception ex)
      {
        _log.Error("ZusiMeter-Fenster: Position laden: " + ex.Message);
      }
    }

    private void PositionSpeichern()
    {
      try
      {
        // bei maximiertem/minimiertem Fenster die normale Position und Groesse speichern
        Rect r = this.WindowState == WindowState.Normal ? new Rect(this.Left, this.Top, this.ActualWidth, this.ActualHeight) : this.RestoreBounds;
        if (r.IsEmpty || r.Width <= 0 || r.Height <= 0)
          return;
        Properties.Settings.Default.ZM_FensterPosition = string.Join(";",
          r.Left.ToString("0", CultureInfo.InvariantCulture),
          r.Top.ToString("0", CultureInfo.InvariantCulture),
          r.Width.ToString("0", CultureInfo.InvariantCulture),
          r.Height.ToString("0", CultureInfo.InvariantCulture),
          this.Topmost ? "1" : "0");
        Properties.Settings.Default.Save();
      }
      catch (Exception ex)
      {
        _log.Error("ZusiMeter-Fenster: Position speichern: " + ex.Message);
      }
    }
  }
}
