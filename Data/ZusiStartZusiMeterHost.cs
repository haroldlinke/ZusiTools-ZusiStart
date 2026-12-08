// ZusiStartZusiMeterHost.cs - Version: 8.8.6-osm.108 (2026-12-08) - neu: Anbindung von ZusiMeterControl (NuGet-Paket ZusiMeterLib) an ZusiStart
// Ersetzt die direkten Zugriffe der bisherigen Kopie im Ordner ZusiMeter auf DataManager und Optionen von ZusiStart.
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
    public override bool FensterAnpassbar => false;

    public override void ControlAktiv(ZusiMeterControl control)
    {
      DataManager.Instance.zusiMeterControl = control;
    }
  }
}
