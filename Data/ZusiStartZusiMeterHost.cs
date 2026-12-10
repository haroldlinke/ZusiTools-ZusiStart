// ZusiStartZusiMeterHost.cs - Version: 8.8.6-osm.126 (2026-12-10) - Reiter heisst jetzt "ZusiMeter Layout"
// ZusiStartZusiMeterHost.cs - Version: 8.8.6-osm.125 (2026-12-10) - ZusiMeterLib 8.1.8: "Aktuelles Layout aktivieren" macht das Layout zum Standardlayout (Zugstart und Reiter ZusiMeter)
// ZusiStartZusiMeterHost.cs - Version: 8.8.6-osm.124 (2026-12-10) - ZusiMeterLib 8.1.7: eigenes ZusiMeter-Fenster passt sich an das Layout an, der Reiter nicht
// ZusiStartZusiMeterHost.cs - Version: 8.8.6-osm.108 (2026-12-08) - neu: Anbindung von ZusiMeterControl (NuGet-Paket ZusiMeterLib) an ZusiStart
// Ersetzt die direkten Zugriffe der bisherigen Kopie im Ordner ZusiMeter auf DataManager und Optionen von ZusiStart.
using System.Windows; // 8.8.6-osm.124
using ZusiMeter;

namespace ZusiStart.Data
{
  public class ZusiStartZusiMeterHost : StandardZusiMeterHost
  {
    // Der Reiter entsteht beim Aufbau des Hauptfensters, bevor die Optionen geladen sind: dann baut er sich erst beim ersten Anzeigen auf
    public override bool EinstellungenGeladen => DataManager.Instance.options != null;

    // Option "Zugdaten beim Tracking anzeigen" (Reiter "ZusiMeter")
    public override bool ZusiMeterEingeschaltet => DataManager.Instance.options?.Show_ZusiMeter_Data == true;

    // Option "ZusiMeter-Layout-Datei"; leer = Standardlayout aus <Programmordner>\ZusiMeter\ZusiMeterLayouts
    public override string StandardLayoutDatei => DataManager.Instance.options?.ZusiMeter_Standard_Layoutfile ?? "";

    public override string InfoText => "In ZusiStart " + ZusiStart.Properties.BuildVersion.Text + " integriert.";

    // "Layout zu ZUSI-Autostart hinzufuegen" startet das eigenstaendige ZusiMeter - in ZusiStart nicht anbieten
    public override bool AutostartMoeglich => false;

    // Der Reiter steht im Hauptfenster von ZusiStart - dessen Groesse nicht an ein ZusiMeter-Layout anpassen
    //public override bool FensterAnpassbar => false; // 8.8.6-osm.124
    // 8.8.6-osm.124: Option "Fenstergroesse an Layout anpassen" anbieten (gilt fuer das eigene ZusiMeter-Fenster der Startoption "ZusiMeter starten")
    public override bool FensterAnpassbar => true; // 8.8.6-osm.124

    // 8.8.6-osm.124: nur das eigene ZusiMeter-Fenster anpassen, nie das Hauptfenster mit den Reitern
    public override bool FensterAnpassbarFuer(Window fenster) => ZusiStart.Dialogs.ZusiMeterFenster.IstZusiMeterFenster(fenster); // 8.8.6-osm.124

    // 8.8.6-osm.125: In der Layoutauswahl (Reiter "ZusiMeterApp") heisst "Aktuelles Layout anzeigen" jetzt "Aktuelles Layout aktivieren"
    public override string LayoutAktivierenText => "Aktuelles _Layout aktivieren"; // 8.8.6-osm.125

    // 8.8.6-osm.125: Layout als ZusiMeter-Layout-Datei in den Optionen speichern; das ZusiMeter-Fenster zeigt es beim Zugstart,
    // der Reiter "ZusiMeter" laedt es neu
    public override void LayoutAktivieren(string layoutDatei) // 8.8.6-osm.125
    { // 8.8.6-osm.125
      if (DataManager.Instance.options == null || string.IsNullOrEmpty(layoutDatei)) // 8.8.6-osm.125
        return; // 8.8.6-osm.125
      DataManager.Instance.options.ZusiMeter_Standard_Layoutfile = layoutDatei; // 8.8.6-osm.125
      DataManager.Instance.SaveGeneralOptions(); // 8.8.6-osm.125
      DataManager.Instance.zusiMeterControl?.StandardLayoutNeuLaden(); // 8.8.6-osm.125
      //MessageBox.Show("Das Layout \"" + System.IO.Path.GetFileNameWithoutExtension(layoutDatei) + "\" ist jetzt aktiviert.\nEs wird beim Starten eines Zuges angezeigt (Startoption \"ZusiMeter starten\") und im Reiter \"ZusiMeter\".", // 8.8.6-osm.125 // 8.8.6-osm.126
      MessageBox.Show("Das Layout \"" + System.IO.Path.GetFileNameWithoutExtension(layoutDatei) + "\" ist jetzt aktiviert.\nEs wird beim Starten eines Zuges angezeigt (Startoption \"ZusiMeter starten\") und im Reiter \"ZusiMeter Layout\".", // 8.8.6-osm.126
        "ZusiMeter", MessageBoxButton.OK, MessageBoxImage.Information); // 8.8.6-osm.125
    } // 8.8.6-osm.125

    public override void ControlAktiv(ZusiMeterControl control)
    {
      DataManager.Instance.zusiMeterControl = control;
    }
  }
}
