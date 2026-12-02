// FahrzeugInfo.cs - Version: 8.8.4-osm.44 (2026-11-27) - FahrzeugInfo ohne Datei: keine FATAL-Meldung mehr; fehlende Datei mit Name der Zug-/Fahrplandatei melden; CreateZugdaten ohne GetTypes()
// FahrzeugInfo.cs - Version: 8.8.4-osm.42 (2026-11-27) - alle PZB-Zugdaten (ZugdatenIndusiAnalog und ZugdatenIndusiRechner) werden gelesen, kopiert und geschrieben
// FahrzeugInfo.cs - Version: 8.8.4-osm.41 (2026-11-27) - Zugart wird gelesen und geschrieben; EigeneZugart, EigeneBremsstellung und BremsstellungFahrzeug bleiben wie im Original, solange die Bremsstellung nicht geaendert wird
/*
 * Copyright 2017 Holger Maaß
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *   http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
*/

using log4net;
using Sovoma;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml;
using System.Xml.Linq;
using ZusiKlassenLib2.Common;
using ZusiKlassenLib2.Vehicle;

namespace ZusiKlassenLib2.Fahrplan
{
  public enum DotraMode
  {
    Default,
    PartOfMultipleHeading,
    NoDrivetrain
  }

  //---------------------------------------------------------------------
  [Serializable]
  public class FahrzeugInfo : ZusiObject, ITrainAssembly
  {
    #region attributes & elements
#pragma warning disable IDE0052
    private static readonly string[] _knownAttribs =
    {
            "IDHaupt",
            "IDNeben",
            "DotraModus",
            "SASchaltung",
            "Gedreht",
            "EigeneBremsstellung",
            "Bremsstellung",
            "Zugart",
            "Tuerignorieren",
            "EigeneZugart",
            "FahrzeugZusatzinfo",
            "BremsstellungFahrzeug",
            "GrunddatenIndex",
            "VariantenIndex",
            "NVRNummer",
            "StartAntriebIndex"
        };

    private static readonly string[] _knownElems =
    {
            "Datei",
            "ZugdatenIndusiAnalog",
            "ZugdatenIndusiRechner",
            "ZugdatenLZB80",
            "ZugdatenETCS"
        };
#pragma warning restore IDE0052
    #endregion

    private static readonly ILog Log = LogManager.GetLogger(typeof(FahrzeugInfo));

    #region xml attributes

    private readonly IntAttribute _idHaupt;
    private readonly IntAttribute _idNeben;
    private readonly IntAttribute _grunddatenIndex;
    private readonly IntAttribute _variantenIndex;
    private DotraMode _dotraModus;
    private readonly IntAttribute _saSchaltung;
    private readonly BoolAttribute _gedreht;
    private readonly BoolAttribute _eigeneBremsstellung;
    private readonly StringAttribute _bremsstellung;
    private readonly EnumAttribute<Bremsstellung> _bremsstellungFahrzeug;
    private BoolAttribute _tuerignorieren;
    private readonly BoolAttribute _eigeneZugart;
    private readonly StringAttribute _zugart;       // 8.8.4-osm.41: stand in _knownAttribs, wurde aber nie gelesen/geschrieben
    private bool _bremsstellungGeaendert;          // 8.8.4-osm.41: BremsstellungFahrzeug per Setter geaendert
    private readonly StringAttribute _fahrzeugZusatzinfo;
    private readonly IntAttribute _startantriebIndex;
    private readonly StringAttribute _nvrNummer;

    #endregion

    #region xml elements

    private readonly Datei _datei;
    private readonly Zugdaten _zugdatenPZB;
    // 8.8.4-osm.42: Zusi erlaubt ZugdatenIndusiAnalog UND ZugdatenIndusiRechner im selben Fahrzeug.
    //   Bisher wurde nur das erste gelesen, das zweite ging beim Speichern verloren. _zugdatenPZB bleibt das erste.
    private readonly List<Zugdaten> _zugdatenPZBAlle = new();
    private readonly ZugdatenLZB80 _zugdatenLZB;
    private readonly ZugdatenETCS _zugdatenETCS;

    #endregion

    #region private fields

    private Fahrzeug _fahrzeug;
    //private readonly Zugart _zugart;

    #endregion

    #region public properties

    public Datei Datei { get { return _datei; } }

    public DotraMode DotraModus
    {
      get => _dotraModus;
      //set => _dotraModus = value; // 8.8.4-osm.41
      set { if (_dotraModus != value) { _dotraModus = value; _geaendert = true; } } // 8.8.4-osm.41
    }

    /// <summary>8.8.4-osm.41: true, wenn Werte im Programm geaendert wurden (dann wird eine Gruppe aus einer
    /// Fahrzeugvarianten-Datei beim Speichern eingebettet statt nur als Verweis geschrieben).</summary>
    public bool Geaendert => _geaendert || _bremsstellungGeaendert;
    private bool _geaendert; // 8.8.4-osm.41
    public bool EigeneBremsstellung => _eigeneBremsstellung;
    public string Bremsstellung => _bremsstellung;
    public string NVRNummer => _nvrNummer;
    //public Zugart Zugart => _zugart;
    //public bool Tuerignorieren => _tuerignorieren;
    public bool Tuerignorieren
    {
      get => _tuerignorieren;
      //set => _tuerignorieren = new BoolAttribute("Tuerignorieren",value); // 8.8.4-osm.41
      set { if (_tuerignorieren.Value != value) { _tuerignorieren = new BoolAttribute("Tuerignorieren", value); _geaendert = true; } } // 8.8.4-osm.41
    }
    public bool EigeneZugart => _eigeneZugart;
    public Bremsstellung BremsstellungFahrzeug
    {
      get => _bremsstellungFahrzeug.Value;
      set
      {
        if (_bremsstellungFahrzeug.Value != value)
        {
          _bremsstellungFahrzeug.Value = value;
          _bremsstellungGeaendert = true; // 8.8.4-osm.41
        }
      }
    }

    public Fahrzeug Fahrzeug
    {
      get
      {
        EnsureFahrzeug();
        return _fahrzeug;
      }
    }

    public bool Gedreht { get => _gedreht; }

    public int IDHaupt { get => _idHaupt; }

    public int IDNeben { get => _idNeben; }

    public int SASchaltung
    {
      get => _saSchaltung;
      set => _saSchaltung.Value = value;
    }


    public int VariantenIndex { get => _variantenIndex; }

    public Zugdaten ZugdatenPZB => _zugdatenPZB;

    public Zugdaten ZugdatenLZB => _zugdatenLZB;

    public Zugdaten ZugdatenETCS => _zugdatenETCS;

    #endregion

    #region ctor/dtor

    public FahrzeugInfo(IZusiObjectParent parent, XElement x)
        : base(parent, x)
    {
      _idHaupt = new IntAttribute(x, "IDHaupt");
      _idNeben = new IntAttribute(x, "IDNeben");
      _grunddatenIndex = new IntAttribute(x, "GrunddatenIndex");
      _variantenIndex = new IntAttribute(x, "VariantenIndex", -1);
      _dotraModus = (DotraMode)new IntAttribute(x, "DotraModus").Value;
      _saSchaltung = new IntAttribute(x, "SASchaltung");
      _gedreht = new BoolAttribute(x, "Gedreht");
      _eigeneBremsstellung = new BoolAttribute(x, "EigeneBremsstellung");
      _bremsstellung = new StringAttribute(x, "Bremsstellung");
      _nvrNummer = new StringAttribute(x, "NVRNummer");
      _startantriebIndex = new IntAttribute(x, "StartAntriebIndex");

      _tuerignorieren = new BoolAttribute(x, "Tuerignorieren");
      _fahrzeugZusatzinfo = new StringAttribute(x, "FahrzeugZusatzinfo");

      _bremsstellungFahrzeug = new EnumAttribute<Bremsstellung>(x, "BremsstellungFahrzeug");
      _zugart = new StringAttribute(x, "Zugart"); // 8.8.4-osm.41
      

      _datei = new Datei(this, x.Element("Datei"));

      foreach (string elem in new string[] { "ZugdatenIndusiAnalog", "ZugdatenIndusiRechner", "ZugdatenPZ80" })
      {
        //_zugdatenPZB = x.GetOptionalElement(this, elem, (p, e) => CreateZugdaten(elem, p, e), null); // 8.8.4-osm.42
        //if (_zugdatenPZB != null)
        //  break;
        Zugdaten zd = x.GetOptionalElement(this, elem, (p, e) => CreateZugdaten(elem, p, e), null); // 8.8.4-osm.42
        if (zd != null)
        {
          _zugdatenPZBAlle.Add(zd);
          _zugdatenPZB ??= zd;
        }
      }

      _zugdatenLZB = x.GetOptionalElement(this, "ZugdatenLZB80", (p, e) => new ZugdatenLZB80(p, e), null);

      _zugdatenETCS = x.GetOptionalElement(this, "ZugdatenETCS", (p, e) => new ZugdatenETCS(p, e), null);
      //_eigeneZugart = new BoolAttribute("EigeneZugart", _zugdatenPZB != null || _zugdatenLZB != null || _zugdatenETCS != null); // 8.8.4-osm.41
      // 8.8.4-osm.41: wie in der Datei. Bisher aus dem Vorhandensein von Zugdaten berechnet: das fuegte EigeneZugart=1 hinzu,
      //   wo Zusi die Zugdaten bewusst nicht verwenden sollte, und liess es weg, wo es ohne Zugdaten-Element gesetzt war.
      _eigeneZugart = new BoolAttribute(x, "EigeneZugart");
    }

    public FahrzeugInfo(IZusiObjectParent parent, FahrzeugInfo source)
        : base(parent, source)
    {
      _idHaupt = new IntAttribute(source._idHaupt);
      _idNeben = new IntAttribute(source._idNeben);
      _grunddatenIndex = new IntAttribute(source._grunddatenIndex);
      _variantenIndex = new IntAttribute(source._variantenIndex);
      _dotraModus = source._dotraModus;
      _saSchaltung = new IntAttribute(source._saSchaltung);
      _gedreht = new BoolAttribute(source._gedreht);
      _eigeneBremsstellung = new BoolAttribute(source._eigeneBremsstellung);
      _bremsstellung = new StringAttribute(source._bremsstellung);
      _nvrNummer = new StringAttribute(source._nvrNummer);
      _tuerignorieren = new BoolAttribute(source._tuerignorieren);
      _fahrzeugZusatzinfo = new StringAttribute(source._fahrzeugZusatzinfo);
      //_bremsstellungFahrzeug = source._bremsstellungFahrzeug; // 8.8.4-osm.41: gemeinsames Objekt, Aenderung an der Kopie aenderte auch das Original
      _bremsstellungFahrzeug = new EnumAttribute<Bremsstellung>(source._bremsstellungFahrzeug); // 8.8.4-osm.41
      _bremsstellungGeaendert = source._bremsstellungGeaendert; // 8.8.4-osm.41
      _geaendert = source._geaendert;                           // 8.8.4-osm.41
      _zugart = new StringAttribute(source._zugart);           // 8.8.4-osm.41
      
      _startantriebIndex = new IntAttribute(source._startantriebIndex);

      _datei = new Datei(this, source._datei);

      //if (source._zugdatenPZB != null)                               // 8.8.4-osm.42
      //{
      //  _zugdatenPZB = ZusiObject.Clone(this, source._zugdatenPZB);
      //}
      foreach (Zugdaten zd in source._zugdatenPZBAlle)                 // 8.8.4-osm.42
      {
        Zugdaten kopie = ZusiObject.Clone(this, zd);
        _zugdatenPZBAlle.Add(kopie);
        if (ReferenceEquals(zd, source._zugdatenPZB))
          _zugdatenPZB = kopie;
      }

      if (source._zugdatenLZB != null)
      {
        _zugdatenLZB = Clone(this, source._zugdatenLZB);
      }

      if (source._zugdatenETCS != null)
      {
        _zugdatenETCS = Clone(this, source._zugdatenETCS);
      }
      //_eigeneZugart = new BoolAttribute("EigeneZugart", _zugdatenPZB != null || _zugdatenLZB != null || _zugdatenETCS != null); // 8.8.4-osm.41
      _eigeneZugart = new BoolAttribute(source._eigeneZugart); // 8.8.4-osm.41
    }

    #endregion

    #region public methods

    public void BuildTrain(LinkedList<FahrzeugInfo> zugReihung)
    {
      zugReihung.AddLast(this);
    }

    public FahrzeugVariante GetVariante()
    {
      return Fahrzeug is Fahrzeug fzg ? fzg.GetVariante(_idHaupt, _idNeben, _variantenIndex) : null;
    }

    #endregion

    #region overrides

    protected override void SaveAttributes(XmlWriter writer)
    {
      base.SaveAttributes(writer);

      _idHaupt.Write(writer);
      _idNeben.Write(writer);
      _variantenIndex.Write(writer, -1);
      _grunddatenIndex.Write(writer);
      writer.WriteAttributeIf(_dotraModus > DotraMode.Default, "DotraModus", (int)_dotraModus);
      _saSchaltung.Write(writer);
      _gedreht.Write(writer);
      _bremsstellung.Write(writer);
      _nvrNummer.Write(writer);
      _tuerignorieren.Write(writer);
      _fahrzeugZusatzinfo.Write(writer);
      _startantriebIndex.Write(writer);
      

      _zugart.Write(writer); // 8.8.4-osm.41

      if (_bremsstellungGeaendert) // 8.8.4-osm.41: bisherige Logik nur noch, wenn die Bremsstellung im Programm geaendert wurde
      {
        Bremsstellung bs = _bremsstellungFahrzeug.Value;
        if (bs == Vehicle.Bremsstellung.G || bs == Vehicle.Bremsstellung.P || bs == Vehicle.Bremsstellung.R)
        {
          _eigeneBremsstellung.Value = true;
          _eigeneBremsstellung.Write(writer);
          _bremsstellungFahrzeug.Write(writer);
        }
      }
      else
      {
        // 8.8.4-osm.41: wie gelesen (auch Werte ausserhalb G/P/R, z.B. 6, und EigeneBremsstellung ohne Aenderung)
        _eigeneBremsstellung.Write(writer);
        _bremsstellungFahrzeug.Write(writer);
      }

      _eigeneZugart.Write(writer);
    }

    protected override void SaveElements(XmlWriter writer)
    {
      base.SaveElements(writer);

      _datei.Save(writer);
      //_zugdatenPZB?.Save(writer); // 8.8.4-osm.42
      _zugdatenPZBAlle.ForEach(zd => zd.Save(writer)); // 8.8.4-osm.42
      _zugdatenLZB?.Save(writer);
      _zugdatenETCS?.Save(writer);
    }

    #endregion

    #region private method's

    private void EnsureFahrzeug()
    {
      if (_fahrzeug == null)
      {
        try
        {
          if (_datei.Exists)
          {
            _fahrzeug = VehicleCache.GetFahrzeug(_datei);
          }
          else
          {
            //Log.FatalFormat("Vehicle '{0}' doesn't exists", _datei.FullPath); // 8.8.4-osm.44
            // 8.8.4-osm.44: leerer Pfad = FahrzeugInfo ohne Datei-Element (kein Fehler beim Laden), sonst mit Zugdatei melden
            if (string.IsNullOrEmpty(_datei.FullPath))
              Log.DebugFormat("FahrzeugInfo ohne Fahrzeugdatei in {0}", GetDocument()?.Filename ?? "?");
            else
              Log.WarnFormat("Fahrzeugdatei '{0}' nicht gefunden (verwendet in {1})", _datei.FullPath, GetDocument()?.Filename ?? "?");
          }
        }
        catch (Exception ex)
        {
          Log.Error(ex.ToString());
        }
      }
    }

    private static Zugdaten CreateZugdaten(string typeName, IZusiObjectParent parent, XElement x)
    {
      // 8.8.4-osm.44: bisher lief Assembly.GetTypes() bei jedem Aufruf bis zu dreimal (Any, Count, ElementAt)
//      IEnumerable<Type> types = Assembly.GetExecutingAssembly().GetTypes().Where(t => t.Name == typeName);
//      if (types == null || !types.Any())
//      {
//        Log.FatalFormat("Type not found: {0}", typeName);
//      }
//      else if (types.Count() > 1)
//      {
//        Log.FatalFormat("Ambiguous type found: {0}", typeName);
//      }
//      else
//      {
//        return Activator.CreateInstance(types.ElementAt(0), parent, x) as Zugdaten;
//      }

//      return null;
      Type typ = TypNachName.Finde(typeName); // 8.8.4-osm.44: Cache
      if (typ == null)
      {
        Log.ErrorFormat("Type not found or ambiguous: {0}", typeName);
        return null;
      }
      return Activator.CreateInstance(typ, parent, x) as Zugdaten;
    }

    #endregion
  }
}
