// VehicleContainer.cs - Version: 8.8.6-osm.109 (2026-12-08) - ZusiKlassenLib 8.1.0 (NuGet) statt eigenem Ordner ZusiKlassenlib2
// VehicleContainer.cs - Version: 8.8.4-osm.24 (2026-11-25) - Aufbau "nur aus Cache" fuer den Hintergrund-Thread, fehlende Bilder nachrendern
using log4net;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.IO;
using System.Windows.Controls;
using ZusiKlassenLib.Buchfahrplan; // 8.8.6-osm.109
using ZusiKlassenLib.Common; // 8.8.6-osm.109
using ZusiKlassenLib.Vehicle; // 8.8.6-osm.109
//using ZusiPicLib;
using ZusiStart.Miscellaneous;
using ZusiPicLib;
using System.Windows.Media.Imaging;

namespace ZusiStart.Data
{
  public class VehicleContainer
  {
    private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

    private readonly VehicleGroup _group;
    private string _displayName;
    private readonly Thickness[] _margins = new Thickness[3];
    private readonly ImageSource[] _sources = new ImageSource[3];
    private readonly Fahrzeug _vehicle;

    public string DisplayName { get => _displayName; }
    public VehicleGroup Group { get => _group; }
    public Thickness[] Margins { get => _margins; }
    public ImageSource[] Sources { get => _sources; }
    public Fahrzeug Vehicle { get => _vehicle; }

    /// <summary>8.8.4-osm.24: true, wenn beim Aufbau "nur aus Cache" ein Bild fehlte und noch gerendert werden muss.</summary>
    public bool BrauchtRendern { get; private set; }

    //---------------------------------------------------------------------
    public VehicleContainer(DataManager data, VehicleGroup vgroup)
      : this(data, vgroup, false) // 8.8.4-osm.24
    {
    }

    //---------------------------------------------------------------------
    /// <param name="nurAusCache">8.8.4-osm.24: true = nur vorhandene Cache-Bilder laden (thread-sicher, fuer den
    /// Hintergrund-Thread); fehlende Bilder spaeter im UI-Thread mit <see cref="RendereFehlendeBilder"/> erzeugen.</param>
    public VehicleContainer(DataManager data, VehicleGroup vgroup, bool nurAusCache)
    {
      _group = vgroup;
      _vehicle = vgroup.Vehicle;

      AssembleDisplayName(vgroup.VClass);
      AssemblePictures(data, vgroup, nurAusCache); // 8.8.4-osm.24: nurAusCache
    }

    /// <summary>8.8.4-osm.24: fehlende Bilder mit dem Renderer erzeugen (nur im UI-Thread aufrufen).</summary>
    public void RendereFehlendeBilder(DataManager data)
    {
      if (!BrauchtRendern)
        return;
      BrauchtRendern = false;
      AssemblePictures(data, _group, false);
    }

    /// <summary>8.8.4-osm.24: Bild holen - entweder ueber den Renderer (wie bisher) oder nur aus dem Cache.</summary>
    private BitmapImage? HoleBild(PictureManager pictureManager, Fahrzeug f, FahrzeugVariante fv, bool gedreht, string cachepath, bool nurAusCache)
    {
      if (!nurAusCache)
        return pictureManager.getPicture(f, fv, gedreht, cachepath);
      BitmapImage? bild = PictureManager.LadeCacheBild(PictureManager.CacheDateiname(f, fv, gedreht, cachepath));
      if (bild == null)
        BrauchtRendern = true;
      return bild;
    }

    //---------------------------------------------------------------------
    private void AssembleDisplayName(string baseString)
    {
      try
      {
        if (!string.IsNullOrEmpty(baseString))
        {
          if (char.IsDigit(baseString[0]))
          {
            _displayName = "BR " + baseString;
          }
          else
          {
            _displayName = baseString;
          }
        }
        else
        {
          _displayName = "[" + _vehicle.Name + "]";
        }
      }
      catch (Exception ex)
      {
        Log.Error(ex.ToString());
      }
    }

    //private Thickness Calculate_Margin(BitmapImage imagesource, double fahrzeuglänge, bool rotated)
    //{
    //  double length_factor = 16.55 / 100; //empirisch ermittelt bei erzeugetr Bildhöhe 100
    //  double front_margin = 0.0;
    //  double rear_margin = 0.0;
    //  int height = (int)Math.Round(imagesource.Height) * 3 / 2; //imagesource.PixelHeight;
    //  double width_d = (int)Math.Round(imagesource.Width) * 3 / 2; //imagesource.PixelWidth;
    //  int width = (int)Math.Round(width_d);
    //  int vehiclewidth = (int)Math.Round(fahrzeuglänge * length_factor * height);

    //  double front_gap = height / 2;
    //  double rear_gap = width - (front_gap + vehiclewidth);
    //  if (rear_gap < 0)
    //  {
    //    rear_gap = 0;
    //  }

    //  double margin_factor = -0.65;

    //  if (rotated)
    //  {
    //    front_margin = margin_factor * front_gap;
    //    rear_margin = margin_factor * rear_gap;
    //  }
    //  else // fahrzeug ist gedreht, vertausche front und rear margin
    //  {
    //    rear_margin = margin_factor * front_gap;
    //    front_margin = margin_factor * rear_gap;
    //  }

    //  return new Thickness(front_margin, 0, rear_margin, 12);
    //}


    //---------------------------------------------------------------------
    private void AssemblePictures(DataManager data, VehicleGroup vgroup, bool nurAusCache = false) // 8.8.4-osm.24: nurAusCache
    {
      try
      {
        PictureManager pictureManager = new PictureManager();
        //OverhangData overhangData;
        bool rotateFirst = false;

        for (int i = 1; i < 3; i++)
        {
          _sources[i] = null;
          _margins[i] = new Thickness();
        }
        //string cachepath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\ZusiStart\\cache";
        string cachepath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), DataManager.localfoldername, "cache");
        DataManager.Instance.cachepath = cachepath;
        if (!System.IO.Directory.Exists(cachepath))
        {
          try
          {
            System.IO.Directory.CreateDirectory(cachepath);
            Log.Debug("Cache Directory created:" + cachepath);
          }
          catch
          {
            Log.Error("ERROR: Cache Directory cannot be created:" + cachepath);
          }
        }
        ClassFamily cf = ClassFamilies.Family(vgroup.VClass);
        BitmapImage image;
        if (cf != null)
        {
          Class vc = cf[vgroup.Variant.BR];
          if (vc != null)
          {
            int i = 1;
            foreach (Car c in vc.Cars)
            {
              var filtered = data.AllVariants.Where(v => v.BR == c.Name && v.IDHaupt == c.IDMajor && v.IDNeben == c.IDMinor)
                  .Where(v =>
                  {
                    Fahrzeug f = v.FindParent<Fahrzeug>();
                    return string.IsNullOrEmpty(c.Wagen) || c.Wagen == f.Wagen;
                  });
              if (filtered.Count() > 0)
              {
                FahrzeugVariante fv = filtered.ElementAt(0);
                Fahrzeug f = fv.FindParent<Fahrzeug>();
                bool rotated = c.Rotation;
                //image = pictureManager.getPicture(f, fv, !rotated, cachepath); // 8.8.4-osm.24
                image = HoleBild(pictureManager, f, fv, !rotated, cachepath, nurAusCache); // 8.8.4-osm.24
                //if (overhangData != null)
                //{
                //  _margins[i] = overhangData.GetThickness(rotated);
                //}
                if (fv.Grunddaten != null && image != null) // 8.8.4-osm.24: image != null
                {
                  _margins[i] = pictureManager.Calculate_Margin(image, fv.Grunddaten.Laenge, !rotated);
                }
                _sources[i] = image;
              }
              i++;
            }

            rotateFirst = vc.Rotation;
          }
        }
        //image = pictureManager.getPicture(_vehicle, vgroup.Variant, !rotateFirst, cachepath); // 8.8.4-osm.24
        image = HoleBild(pictureManager, _vehicle, vgroup.Variant, !rotateFirst, cachepath, nurAusCache); // 8.8.4-osm.24
        _sources[0] = image;
        if (image == null)
          return; // 8.8.4-osm.24: kein Bild -> keine Raender berechnen (vorher Ausnahme im Log)
        //if (overhangData != null)
        //{
        //  _margins[0] = overhangData.GetThickness(rotateFirst);
        //}
        if (_vehicle.Grunddaten != null)
        {
          _margins[0] = pictureManager.Calculate_Margin(image, _vehicle.Grunddaten.Laenge, !rotateFirst);
        }
        else
        {
          _margins[0] = pictureManager.Calculate_Margin(image, vgroup.Variant.Grunddaten.Laenge, !rotateFirst);
        }
      }
      catch (Exception ex)
      {
        Log.Error(ex.ToString());
      }
    }
  }
}
