// VehicleVariant.cs - Version: 8.8.6-osm.109 (2026-12-08) - ZusiKlassenLib 8.1.0 (NuGet) statt eigenem Ordner ZusiKlassenlib2
// VehicleVariant.cs - Version: 8.8.5-osm.96 (2026-12-05) - Loktausch: Konstruktor mit im Hintergrund gelesenen Indusis
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ZusiKlassenLib.Cab; // 8.8.6-osm.109
using ZusiKlassenLib.Common; // 8.8.6-osm.109
using ZusiKlassenLib.Vehicle; // 8.8.6-osm.109

namespace ZusiStart.Data
{
  public class VehicleVariant : DependencyObject
  {
    private readonly FahrzeugVariante _fahrzeugVariante;
    private readonly ObservableCollection<Indusi> _indusis = new();

    public string Class => GetClass();

    public string Description => _fahrzeugVariante?.Beschreibung;

    public string Drivetrain => _fahrzeugVariante.Drivetrain?.Name;

    public int IDHaupt => _fahrzeugVariante.IDHaupt;

    public int IDNeben => _fahrzeugVariante.IDNeben;

    public string IndusiInfo => GetIndusiInfo();

    public bool IsLocoElectrical => GetLocoElectrical();

    public double Mass => _fahrzeugVariante.Masse;

    public string Name => GetName();

    public string ServiceTime => GetServiceTime();

    public string VariantID => GetVariantID();

    public ObservableCollection<Indusi> Indusis => _indusis;

    public VehicleVariant(FahrzeugVariante fahrzeugVariante)
    {
      _fahrzeugVariante = fahrzeugVariante ?? throw new ArgumentNullException("fahrzeugVariante");

      if (_fahrzeugVariante.DateiFuehrerstand != null)
      {
        try
        {
          DriversCabFile dcf = new(_fahrzeugVariante.DateiFuehrerstandVorn.FullPath);
          dcf.Parse();
          DriversCab? cab = dcf.Root;
          if (cab != null)
          {
            Funktionalitaeten ff = cab.Items;
            ff.Indusis.ForEach(i => _indusis.Add(i));
          }
        }
        catch
        {

        }
      }
    }

    // 8.8.5-osm.96: Variante mit bereits gelesenen Indusis anlegen - die Dateien werden im Hintergrund gelesen,
    // das Objekt (DependencyObject) muss aber im UI-Thread entstehen, sonst Absturz beim Loktausch
    public VehicleVariant(FahrzeugVariante fahrzeugVariante, IEnumerable<Indusi> indusis) // 8.8.5-osm.96
    { // 8.8.5-osm.96
      _fahrzeugVariante = fahrzeugVariante ?? throw new ArgumentNullException("fahrzeugVariante"); // 8.8.5-osm.96
      foreach (Indusi i in indusis) // 8.8.5-osm.96
        _indusis.Add(i); // 8.8.5-osm.96
    } // 8.8.5-osm.96

    // 8.8.5-osm.96: Indusis des Fuehrerstands lesen - ohne DependencyObject, darf in jedem Thread laufen
    public static List<Indusi> LiesIndusis(FahrzeugVariante fahrzeugVariante) // 8.8.5-osm.96
    { // 8.8.5-osm.96
      var liste = new List<Indusi>(); // 8.8.5-osm.96
      if (fahrzeugVariante?.DateiFuehrerstand != null) // 8.8.5-osm.96
      { // 8.8.5-osm.96
        try // 8.8.5-osm.96
        { // 8.8.5-osm.96
          DriversCabFile dcf = new(fahrzeugVariante.DateiFuehrerstandVorn.FullPath); // 8.8.5-osm.96
          dcf.Parse(); // 8.8.5-osm.96
          DriversCab? cab = dcf.Root; // 8.8.5-osm.96
          if (cab != null) // 8.8.5-osm.96
            liste.AddRange(cab.Items.Indusis); // 8.8.5-osm.96
        } // 8.8.5-osm.96
        catch // 8.8.5-osm.96
        { // 8.8.5-osm.96
        } // 8.8.5-osm.96
      } // 8.8.5-osm.96
      return liste; // 8.8.5-osm.96
    } // 8.8.5-osm.96

    public double GetBrakeWeight(Bremsstellung bs) => _fahrzeugVariante.Bremsgewicht(bs);

    private string GetClass()
    {
      string br = _fahrzeugVariante.BR;
      if (br.ToLower().StartsWith("br"))
      {
        br = br.Substring(2).Trim();
      }

      return br;
    }

    private string GetIndusiInfo()
    {
      StringBuilder sb = new();
      foreach (var v in _indusis)
      {
        if (sb.Length > 0)
          sb.Append(", ");
        sb.Append(v.FktName);
      }
      return sb.ToString();
    }

    private bool GetLocoElectrical()
    {
      return _fahrzeugVariante.Drivetrain.DrivetrainType switch
      {
        DrivetrainType.ElectricSeriesMotor or DrivetrainType.ElectricThreePhaseMotor => true,
        _ => false,
      };
    }

    private string GetName()
    {
      return IDHaupt > 0 && IDNeben > 0 ? string.Format("{0}.{1}", IDHaupt, IDNeben) : null;
    }

    private string GetServiceTime()
    {
      DateTime? from = _fahrzeugVariante.EinsatzAb;
      DateTime? to = _fahrzeugVariante.EinsatzBis;

      string res;
      if (from == null)
      {
        if (to == null)
        {
          res = "nicht angegeben";
        }
        else
        {
          res = to.Value.ToString(@"bi\s MMM yyyy");
        }
      }
      else
      {
        if (to == null)
        {
          res = from.Value.ToString(@"\sei\t MMM yyyy");
        }
        else
        {
          res = from.Value.ToString(@"von MMM yyyy") + to.Value.ToString(@" bi\s MMM yyyy");
        }
      }

      return res;
    }

    private string GetVariantID()
    {
      if (_fahrzeugVariante.IDHaupt > 0 && _fahrzeugVariante.IDNeben > 0)
      {
        return string.Format("{0}.{1}", _fahrzeugVariante.IDHaupt, _fahrzeugVariante.IDNeben);
      }
      else
      {
        return _fahrzeugVariante.Beschreibung;
      }
    }
  }
}
