// ReplacementLoco.cs - Version: 8.8.7-osm.217 (2026-12-29) - Ersatzloks und Ersatzzuege gehen beim Speichern nicht mehr verloren (Issue 74)
// ReplacementLoco.cs - Version: 8.8.6-osm.109 (2026-12-08) - ZusiKlassenLib 8.1.0 (NuGet) statt eigenem Ordner ZusiKlassenlib2
// ReplacementLoco.cs - Version: 8.8.5-osm.96 (2026-12-05) - Loktausch: Ersatzlok aus im Hintergrund gelesenen Daten im UI-Thread anlegen
using Sovoma;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml;
using System.Xml.Linq;
using ZusiKlassenLib; // 8.8.6-osm.109
using ZusiKlassenLib.Cab; // 8.8.6-osm.109
using ZusiKlassenLib.Common; // 8.8.6-osm.109
using ZusiKlassenLib.Fahrplan; // 8.8.6-osm.109
using ZusiKlassenLib.Vehicle; // 8.8.6-osm.109

namespace ZusiStart.Data
{
  public class ReplacementLocoException : Exception
  {
    public ReplacementLocoException(string name, string filename)
        : base($"Für die Ersatzlok '{name} konnte die Fahrzeugdatei '{filename}' nicht gefunden werden.")
    { }
  }

  public class FahrzeugInfoParameter2
  {
    public IZusiObjectParent? Parent { get; set; }
    public Zugart Zugart { get; set; }
    public Bremsstellung Bremsstellung { get; set; }
    public int Bremshundertstel { get; set; }
    public DotraMode DotraMode { get; set; }
    public bool IgnoreDoors { get; set; }
    public bool Gedreht { get; set; }
    public int SASchaltung { get; set; }
    public bool Zugrichtung { get; set; }
  }

  public class ReplacementLoco : DependencyObject
  {
    private readonly ObservableCollection<VehicleVariant> _variants = new();
    private readonly bool _assignVariant;
    private bool _dirty;
    private readonly bool _ignoreChanges;
    private string? _gespeicherteVariante; // Variante aus der Datei - bleibt erhalten, wenn das Fahrzeug sie gerade nicht kennt // 8.8.7-osm.217

    public static readonly DependencyProperty NameProperty = DependencyProperty.Register(
        "Name",
        typeof(string),
        typeof(ReplacementLoco),
        new PropertyMetadata("<unbenannt>", MakeDirty));
    public string Name
    {
      get => (string)GetValue(NameProperty);
      set => SetValue(NameProperty, value);
    }

    public static readonly DependencyProperty SelectedVariantProperty = DependencyProperty.Register(
        "SelectedVariant",
        typeof(VehicleVariant),
        typeof(ReplacementLoco),
        new PropertyMetadata(null, MakeDirty));
    public VehicleVariant? SelectedVariant
    {
      get => (VehicleVariant)GetValue(SelectedVariantProperty);
      set => SetValue(SelectedVariantProperty, value);
    }

    public static readonly DependencyProperty VehicleFileProperty = DependencyProperty.Register(
        "VehicleFile",
        typeof(string),
        typeof(ReplacementLoco),
        new PropertyMetadata(null, OnVehicleFileChanged));
    public string VehicleFile
    {
      get => (string)GetValue(VehicleFileProperty);
      set => SetValue(VehicleFileProperty, value);
    }

    public bool IsDirty => _dirty;

    public bool IsValid => GetIsValid();

    public ObservableCollection<VehicleVariant> Variants => _variants;

    public ReplacementLoco()
    {
      Name = "<unbenannt>";
      _assignVariant = true;
      _dirty = true;
    }

    public ReplacementLoco(XElement x)
    {
      Name = x.GetAttrValue("name", "<unbenannt>");

      string vehicleFile = Zusi.DataPath[0] + x.GetAttrValue("file", "");
      if (!File.Exists(vehicleFile))
      {
        vehicleFile = Zusi.DataPath[2] + x.GetAttrValue("file", "");
        if (!File.Exists(vehicleFile))
        {
          throw new ReplacementLocoException(Name, vehicleFile);
        }
      }
      VehicleFile = vehicleFile;

      string variant = x.GetAttrValue("variant", "");
      _gespeicherteVariante = variant; // 8.8.7-osm.217
      foreach (VehicleVariant v in _variants)
      {
        string vName = v.Name;
        if (vName != null)
        {
          if (string.Compare(variant, vName) == 0)
          {
            SelectedVariant = v;
            break;
          }
        }
        else
        {
          if (string.Compare(variant, v.Description, true) == 0)
          {
            SelectedVariant = v;
            break;
          }
        }
      }

      _assignVariant = true;
      _dirty = false;
    }

    // 8.8.5-osm.96: im Hintergrund gelesene Daten einer Ersatzlok (kein DependencyObject, darf in jedem Thread entstehen)
    public sealed class Vorab // 8.8.5-osm.96
    { // 8.8.5-osm.96
      public string Name = ""; // 8.8.5-osm.96
      public string VehicleFile = ""; // 8.8.5-osm.96
      public string Variant = ""; // 8.8.5-osm.96
      public XElement? Quelle; // Eintrag der Datei // 8.8.7-osm.217
      public readonly List<(FahrzeugVariante Variante, List<Indusi> Indusis)> Varianten = new(); // 8.8.5-osm.96
    } // 8.8.5-osm.96

    // 8.8.5-osm.96: liest Fahrzeug- und Fuehrerstandsdateien einer Ersatzlok - fuer den Hintergrund-Thread
    public static Vorab LiesVorab(XElement x) // 8.8.5-osm.96
    { // 8.8.5-osm.96
      //var vorab = new Vorab { Name = x.GetAttrValue("name", "<unbenannt>") }; // 8.8.5-osm.96 // 8.8.7-osm.217
      var vorab = new Vorab { Name = x.GetAttrValue("name", "<unbenannt>"), Quelle = x }; // 8.8.7-osm.217
      string vehicleFile = Zusi.DataPath[0] + x.GetAttrValue("file", ""); // 8.8.5-osm.96
      if (!File.Exists(vehicleFile)) // 8.8.5-osm.96
      { // 8.8.5-osm.96
        vehicleFile = Zusi.DataPath[2] + x.GetAttrValue("file", ""); // 8.8.5-osm.96
        if (!File.Exists(vehicleFile)) // 8.8.5-osm.96
          throw new ReplacementLocoException(vorab.Name, vehicleFile); // 8.8.5-osm.96
      } // 8.8.5-osm.96
      vorab.VehicleFile = vehicleFile; // 8.8.5-osm.96
      vorab.Variant = x.GetAttrValue("variant", ""); // 8.8.5-osm.96
      try // 8.8.5-osm.96
      { // 8.8.5-osm.96
        FahrzeugDatei fd = new(vehicleFile); // 8.8.5-osm.96
        fd.Parse(); // 8.8.5-osm.96
        foreach (FahrzeugVariante fv in fd.Root.Varianten) // 8.8.5-osm.96
          vorab.Varianten.Add((fv, VehicleVariant.LiesIndusis(fv))); // 8.8.5-osm.96
      } // 8.8.5-osm.96
      catch // 8.8.5-osm.96
      { // 8.8.5-osm.96
      } // 8.8.5-osm.96
      return vorab; // 8.8.5-osm.96
    } // 8.8.5-osm.96

    // 8.8.5-osm.96: Ersatzlok aus vorab gelesenen Daten anlegen - im UI-Thread aufrufen (DependencyObject gehoert dem anlegenden Thread)
    public ReplacementLoco(Vorab vorab) // 8.8.5-osm.96
    { // 8.8.5-osm.96
      _ignoreChanges = true; // 8.8.5-osm.96
      try // 8.8.5-osm.96
      { // 8.8.5-osm.96
        foreach (var (fv, indusis) in vorab.Varianten) // 8.8.5-osm.96
          _variants.Add(new VehicleVariant(fv, indusis)); // 8.8.5-osm.96
        Name = vorab.Name; // 8.8.5-osm.96
        VehicleFile = vorab.VehicleFile; // 8.8.5-osm.96
        _gespeicherteVariante = vorab.Variant; // 8.8.7-osm.217
        foreach (VehicleVariant v in _variants) // 8.8.5-osm.96 - gleiche Auswahl wie im Konstruktor mit XElement
        { // 8.8.5-osm.96
          string vName = v.Name; // 8.8.5-osm.96
          if (vName != null ? string.Compare(vorab.Variant, vName) == 0 : string.Compare(vorab.Variant, v.Description, true) == 0) // 8.8.5-osm.96
          { // 8.8.5-osm.96
            SelectedVariant = v; // 8.8.5-osm.96
            break; // 8.8.5-osm.96
          } // 8.8.5-osm.96
        } // 8.8.5-osm.96
        _assignVariant = true; // 8.8.5-osm.96
        _dirty = false; // 8.8.5-osm.96
      } // 8.8.5-osm.96
      finally // 8.8.5-osm.96
      { // 8.8.5-osm.96
        _ignoreChanges = false; // 8.8.5-osm.96
      } // 8.8.5-osm.96
    } // 8.8.5-osm.96

    public ReplacementLoco(ReplacementLoco source)
    {
      _ignoreChanges = true;

      try
      {
        foreach (VehicleVariant v in source._variants)
        {
          _variants.Add(v);
        }

        Name = source.Name;
        SelectedVariant = source.SelectedVariant;
        VehicleFile = source.VehicleFile;
        _gespeicherteVariante = source._gespeicherteVariante; // 8.8.7-osm.217

        _assignVariant = true;
        _dirty = false;
      }
      finally
      {
        _ignoreChanges = false;
      }
    }

    public FahrzeugInfo? GetFahrzeugInfo(FahrzeugInfoParameter parameter)
    {
      if (SelectedVariant != null)
      {
        DataPathType dtp = DataPathType.Unknown;
        XElement x = new("FahrzeugInfo",
            new XElement("Datei", new XAttribute("Dateiname", Zusi.GetRelativePathOf(VehicleFile, ref dtp))));
        if (SelectedVariant.IDHaupt > 0 && SelectedVariant.IDNeben > 0)
        {
          x.Add(new XAttribute("IDHaupt", SelectedVariant.IDHaupt));
          x.Add(new XAttribute("IDNeben", SelectedVariant.IDNeben));
        }
        else
        {
          x.Add(new XAttribute("VariantenIndex", _variants.IndexOf(SelectedVariant)));
        }

        if (parameter.Zugart > Zugart.None)
        {
          string nodeName = null;
          for (int j = 0; j < SelectedVariant.Indusis.Count; j++)
          {
            Indusi i = SelectedVariant.Indusis[j];
            switch (i.ZugdatenType)
            {
              case ZugdatenType.IndusiAnalog:
                nodeName = "ZugdatenIndusiAnalog";
                break;
              case ZugdatenType.IndusiRechner:
                nodeName = "ZugdatenIndusiRechner";
                break;
              case ZugdatenType.PZ80:
                nodeName = "ZugdatenPZ80";
                break;
              case ZugdatenType.LZB80:
                nodeName = "ZugdatenLZB80";
                break;
            }
            if (nodeName != null)
              break;
          }
          if (nodeName != null)
          {
            XElement xZugdaten = new(nodeName);
            if (nodeName != "ZugdatenPZ80")
            {
              xZugdaten.Add(new XAttribute("ZugsicherungHS", 2),
                  new XAttribute("Lufthahn", 2),
                  new XAttribute("PZBStoerschalter", 2));
            }
            if (nodeName != "ZugdatenIndusiRechner")
            {
              xZugdaten.Add(new XAttribute("IndusiZugart", (int)parameter.Zugart));
            }
            if (nodeName == "ZugdatenIndusiRechner" || nodeName == "ZugdatenLZB80")
            {
              xZugdaten.Add(new XAttribute("BRA", (int)parameter.Zugart));
              if (parameter.Bremshundertstel > 0)
              {
                xZugdaten.Add(new XAttribute("BRH", parameter.Bremshundertstel));
              }
            }
            x.Add(xZugdaten);
            x.Add(new XAttribute("EigeneZugart", 1));
          }
        }

        if (parameter.DotraMode != DotraMode.Default)
        {
          x.Add(new XAttribute("DotraModus", (int)parameter.DotraMode));
        }

        if (parameter.IgnoreDoors)
        {
          x.Add(new XAttribute("Tuerignorieren", 1));
        }

        if (parameter.Gedreht)
        {
          x.Add(new XAttribute("Gedreht", 1));
        }

        if (parameter.Bremsstellung > Bremsstellung.Unknown)
        {
          x.Add(new XAttribute("EigeneBremsstellung", 1));
          x.Add(new XAttribute("BremsstellungFahrzeug", (int)parameter.Bremsstellung));
        }

        if (parameter.SASchaltung > 0)
        {
          x.Add(new XAttribute("SASchaltung", (int)parameter.SASchaltung));
        }

        return new FahrzeugInfo(parameter.Parent, x);
      }

      return null;
    }

    public void Save(XmlWriter writer)
    {
      writer.WriteStartElement("loco");
      writer.WriteAttribute("name", Name);
      DataPathType dtp = DataPathType.Unknown;
      writer.WriteAttribute("file", Zusi.GetRelativePathOf(VehicleFile, ref dtp));
      //string variant = SelectedVariant.Name; // 8.8.7-osm.217
      string? variant = SelectedVariant != null ? SelectedVariant.Name ?? SelectedVariant.Description : _gespeicherteVariante; // 8.8.7-osm.217
      if (variant == null)
      {
        //variant = SelectedVariant.Description; // 8.8.7-osm.217
        variant = ""; // 8.8.7-osm.217
      }
      writer.WriteAttribute("variant", variant);
      writer.WriteEndElement();
    }

    private static void OnVehicleFileChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
      (d as ReplacementLoco)?.OnVehicleFileChanged((string)e.NewValue);
    }

    private void OnVehicleFileChanged(string value)
    {
      if (_ignoreChanges)
        return;

      _gespeicherteVariante = null; // anderes Fahrzeug // 8.8.7-osm.217
      SelectedVariant = null;

      if (!string.IsNullOrEmpty(value) && File.Exists(value))
      {
        try
        {
          FahrzeugDatei fd = new(value);
          fd.Parse();
          Fahrzeug f = fd.Root;

          foreach (VehicleVariant vv in f.Varianten.Select(fv => new VehicleVariant(fv)))
          {
            _variants.Add(vv);
          }

          if (_assignVariant && _variants.Count > 0)
          {
            SelectedVariant = _variants[0];
          }
        }
        catch
        {

        }
      }

      SetDirty(true);
    }

    private static void MakeDirty(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
      (d as ReplacementLoco)?.SetDirty(true);
    }

    private void SetDirty(bool value)
    {
      if (!_ignoreChanges)
      {
        _dirty |= value;
      }
    }

    private bool GetIsValid()
    {
      return !string.IsNullOrEmpty(Name) && !string.IsNullOrEmpty(VehicleFile) && File.Exists(VehicleFile) && SelectedVariant != null;
    }
  }
}
