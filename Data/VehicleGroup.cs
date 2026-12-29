// VehicleGroup.cs - Version: 8.8.7-osm.223 (2026-12-29) - Triebwagenfamilien: nur unter vorhandenen Fahrzeugen auswaehlen (Issue 86)
// VehicleGroup.cs - Version: 8.8.6-osm.168 (2026-12-18) - Compiler-Warnungen: unbenutzte Variablen/Felder, abgeschalteter Code
// VehicleGroup.cs - Version: 8.8.6-osm.109 (2026-12-08) - ZusiKlassenLib 8.1.0 (NuGet) statt eigenem Ordner ZusiKlassenlib2
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZusiKlassenLib.Vehicle; // 8.8.6-osm.109

namespace ZusiStart.Data
{
  public class VehicleGroup
  {
    [NonSerialized]
    private static readonly Random _random = new Random();

    private readonly IEnumerable<FahrzeugVariante> _allVariants;
    private readonly string _vclass;
    private readonly Fahrzeug _vehicle;
    [NonSerialized]
    private readonly FahrzeugVariante _variant;

    public IEnumerable<FahrzeugVariante> AllVariants { get => _allVariants; }
    public string VClass { get => _vclass; }
    public Fahrzeug Vehicle { get => _vehicle; }
    public FahrzeugVariante Variant { get => _variant; }
    //private readonly bool _isDeco = false; // 8.8.6-osm.168

    public VehicleGroup(string vclass, IEnumerable<FahrzeugVariante> variants)
    {
      _allVariants = variants;
      _vclass = vclass;
      ClassFamily cf = ClassFamilies.Family(vclass);
      bool isRailCar = cf != null && cf.IsRailCar;
      if (isRailCar)
      {
        //Class c = cf[_random.Next(cf.Count)]; // 8.8.7-osm.223
        //if (string.IsNullOrEmpty(c.Wagen)) // 8.8.7-osm.223
        //{ // 8.8.7-osm.223
          //_variant = variants.First(v => // 8.8.7-osm.223
          //{ // 8.8.7-osm.223
            //Fahrzeug f = v.FindParent<Fahrzeug>(); // 8.8.7-osm.223
            //return c.Compare(v.BR) == 0; // 8.8.7-osm.223
          //}); // 8.8.7-osm.223
        //} // 8.8.7-osm.223
        //else // 8.8.7-osm.223
        //{ // 8.8.7-osm.223
          //_variant = variants.First(v => // 8.8.7-osm.223
          //{ // 8.8.7-osm.223
            //Fahrzeug f = v.FindParent<Fahrzeug>(); // 8.8.7-osm.223
            //return c.Compare(v.BR) == 0 && f.Wagen == c.Wagen; // 8.8.7-osm.223
          //}); // 8.8.7-osm.223
        //} // 8.8.7-osm.223
        // nur Baureihen der Familie auswaehlen, die im Fahrzeugbestand vorkommen
        var vorhanden = Enumerable.Range(0, cf.Count) // 8.8.7-osm.223
                                  .Select(i => variants.FirstOrDefault(v => Passt(cf[i], v))) // 8.8.7-osm.223
                                  .Where(v => v != null) // 8.8.7-osm.223
                                  .ToList(); // 8.8.7-osm.223
        _variant = vorhanden.Count > 0 ? vorhanden[_random.Next(vorhanden.Count)] : variants.First(); // 8.8.7-osm.223
      }
      else
      {
        _variant = variants.ElementAt(_random.Next(variants.Count()));
      }
      _vehicle = _variant.FindParent<Fahrzeug>();
      if(_variant.Dekozug)
      {
        _vclass += " (Deco)";
        //_isDeco = true; // 8.8.6-osm.168
      }
    }

    private static bool Passt(Class c, FahrzeugVariante v) // 8.8.7-osm.223
    { // 8.8.7-osm.223
      return c.Compare(v.BR) == 0 && (string.IsNullOrEmpty(c.Wagen) || v.FindParent<Fahrzeug>()?.Wagen == c.Wagen); // 8.8.7-osm.223
    } // 8.8.7-osm.223
  }
}
