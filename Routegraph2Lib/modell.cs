// modell.cs - Version: 8.8.7-osm.237 (2027-01-01) - Stromsystem 750 V Gleichstrom (Stromschiene)
// modell.cs - Version: 8.8.7-osm.225 (2026-12-29) - Abbruch beim Laden laesst das Netz unveraendert (Issue 94)
// modell.cs - Version: 8.8.7-osm.210 (2026-12-27) - Signalmatrix: Geschwindigkeitsvorgabe je Zeile (allein stehende Zs 3)
// modell.cs - Version: 8.8.7-osm.201 (2026-12-27) - Element.Laenge
// modell.cs - Version: 8.8.7-osm.195 (2026-12-26) - Signalmatrix, Register und Vorzugsstrang fuer den Fahrstrassen-Finder; eigenes Datenverzeichnis
// modell.cs - Version: 8.8.6-osm.110 (2026-12-08) - Routegraph2Lib: Zugriffe auf ZusiStart ueber RoutegraphHost/RoutegraphDaten
// modell.cs - Version: 8.8.6-osm.109 (2026-12-08) - ZusiKlassenLib 8.1.0 (NuGet) statt eigenem Ordner ZusiKlassenlib2
// modell.cs - Version: 8.8.4-osm.73 (2026-11-30) - Zwischenspeicher pro Streckenmodul (routegraphcache.cs), Abschliessen() ausgelagert
// modell.cs - Version: 8.8.4-osm.69 (2026-11-28) - Fahrstrassen der Module (beim Laden bis 300 Module, sonst bei Bedarf nachgelesen)
// modell.cs - Version: 8.8.4-osm.65 (2026-11-28) - Routegraph-Datenmodell; Streckendaten werden mit der ZusiKlassenlib2 gelesen (ersetzt ZusiBfpl.dll)
//
// Das Modell bildet die bisher von ZusiBfpl.dll (ZusiCLIProject.FileLibrary.Zusi3) verwendeten Namen nach
// (Strecke, Strecke.Element, Strecke.ElementInfo, Strecke.UTM, Location ...), damit Szene, Segmentierer und
// Visualisierungen unveraendert bleiben koennen. Gelesen wird mit ZusiKlassenLib2.Route.StreckenDatei; danach
// werden nur die fuer den Routegraph noetigen Werte behalten (die Objekte der Bibliothek werden verworfen).
//
// Richtungen wie in Zusi bzw. routegraph2:
//   Norm  = BlueDirectionInfo  (InfoNormRichtung,  Endpunkt b),
//   Gegen = GreenDirectionInfo (InfoGegenRichtung, Endpunkt g).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
//using ZusiStart.Data; // 8.8.6-osm.110

namespace ZusiCLIProject.Routegraph2.Modell
{
  //---------------------------------------------------------------------
  public class Location
  {
    public float X { get; set; }
    public float Y { get; set; }
    public float Z { get; set; }

    public Location() { }
    public Location(float x, float y, float z) { X = x; Y = y; Z = z; }

    public Location Subtract(Location other) => new Location(X - other.X, Y - other.Y, Z - other.Z);
  }

  //---------------------------------------------------------------------
  public class SignalInfo
  {
    public string Signalname { get; set; } = "";
    public string NameBetriebsstelle { get; set; } = "";
    public string Stellwerk { get; set; } = "";
    public int SignalTyp { get; set; }

    // 8.8.7-osm.195: Angaben aus der Signalmatrix fuer den Fahrstrassen-Finder (fahrwegsuche.cs)
    /// <summary>Attribut SignalFlags (u.a. 16 = Kennlicht Nachfolgesignal, 32 = Kennlicht Vorgaengersignal).</summary>
    public int Flags { get; set; }
    /// <summary>Zeilen der Signalmatrix (Fahrstrassentypen als Bitfeld, Geschwindigkeit in m/s).</summary>
    public SignalZeile[] Zeilen { get; set; } = Array.Empty<SignalZeile>();
    public bool HatErsatzsignal { get; set; }
    /// <summary>Das Signal reagiert auf das naechste Hauptsignal (Spalte mit Geschwindigkeit ungleich -1).</summary>
    public bool IstVorsignal { get; set; }
    /// <summary>Ereignis "Signalgeschwindigkeit" in der Matrix in m/s (gilt fuer Fahrstrassen, die hier enden); 0 = keines.</summary>
    public float Zielgeschwindigkeit { get; set; }

    public string Beschreibung => NameBetriebsstelle + " " + Signalname; // wie fahrstr_gen (Name der Fahrstrasse)

    /// <summary>Hauptsignal fuer den Fahrstrassentyp (Zeile mit Geschwindigkeit 0)?</summary>
    public bool IstHauptsignal(int typ) => Zeilen.Any(z => (z.Typ & typ) != 0 && z.Geschwindigkeit == 0);

    /// <summary>Allein stehendes Zusatzsignal (Zs 3) fuer den Fahrstrassentyp?</summary>
    public bool IstZusatzsignal(int typ) => !IstVorsignal && !IstHauptsignal(typ) && Zeilen.Any(z => (z.Typ & typ) != 0 && z.Geschwindigkeit > 0);

    /// <summary>Kann hier eine Fahrstrasse des Typs beginnen?</summary>
    public bool IstStartsignal(int typ) => IstHauptsignal(2 | 4 | 8) && Zeilen.Any(z => (z.Typ & typ) != 0 && (HatErsatzsignal || z.Geschwindigkeit != 0));

    /// <summary>Geschwindigkeit der Zeile, die das Signal fuer die gewuenschte Geschwindigkeit zeigt (negativ = ohne
    /// Einschraenkung); null, wenn es keine passende Zeile gibt. Regeln wie fahrstr_gen (get_hsig_zeile).</summary>
    public float? ZeigtGeschwindigkeit(int typ, float gewuenscht) => ZeileFuer(typ, gewuenscht)?.Geschwindigkeit; // 8.8.7-osm.210

    // 8.8.7-osm.210
    /// <summary>Zeile, die das Signal fuer die gewuenschte Geschwindigkeit zeigt (siehe ZeigtGeschwindigkeit).</summary>
    public SignalZeile? ZeileFuer(int typ, float gewuenscht)
    {
      //float? kleiner = null, groesser = null; // 8.8.7-osm.210
      SignalZeile? kleiner = null, groesser = null; // 8.8.7-osm.210
      foreach (var z in Zeilen)
      {
        if ((z.Typ & typ) == 0 || z.Geschwindigkeit == 0 || z.Geschwindigkeit == -2 || z.Geschwindigkeit == -999)
          continue;
        if (!Kleiner(gewuenscht, z.Geschwindigkeit))
        {
          //if (kleiner == null || Kleiner(kleiner.Value, z.Geschwindigkeit)) // 8.8.7-osm.210
          //  kleiner = z.Geschwindigkeit; // 8.8.7-osm.210
          if (kleiner == null || Kleiner(kleiner.Value.Geschwindigkeit, z.Geschwindigkeit)) // 8.8.7-osm.210
            kleiner = z; // 8.8.7-osm.210
        }
        //else if (groesser == null || Kleiner(z.Geschwindigkeit, groesser.Value)) // 8.8.7-osm.210
        //  groesser = z.Geschwindigkeit; // 8.8.7-osm.210
        else if (groesser == null || Kleiner(z.Geschwindigkeit, groesser.Value.Geschwindigkeit)) // 8.8.7-osm.210
          groesser = z; // 8.8.7-osm.210
      }
      return kleiner ?? groesser;
    }

    // 8.8.7-osm.210
    /// <summary>Traegt die Geschwindigkeiten ein, die allein stehende Zs 3 fuer den Abschnitt davor vorgeben (Ereignis
    /// "Signalgeschwindigkeit" in der angesteuerten Zeile). Vom Ziel zum Start, weil die Zeile vom Abschnitt dahinter
    /// abhaengt; wie fahrstr_gen. zusatzsignale[i] steht zwischen abschnitte[i] und abschnitte[i + 1].</summary>
    public static void WendeZusatzsignaleAn(List<float> abschnitte, IReadOnlyList<SignalInfo> zusatzsignale, int typ)
    {
      for (int i = zusatzsignale.Count - 1; i >= 0; i--)
        if (zusatzsignale[i].ZeileFuer(typ, abschnitte[i + 1]) is { Vorgabe: > 0 } zeile)
          abschnitte[i] = zeile.Vorgabe;
    }

    // negativ = ohne Einschraenkung (unendlich)
    private static bool Kleiner(float a, float b) => a >= 0 && (b < 0 || a < b);
  }

  /// <summary>8.8.7-osm.195: Zeile der Signalmatrix (HsigBegriff).</summary>
  //public readonly record struct SignalZeile(int Typ, float Geschwindigkeit); // 8.8.7-osm.210
  /// <param name="Vorgabe">Kleinstes Ereignis "Signalgeschwindigkeit" der Zeile in m/s; 0 = keines (8.8.7-osm.210).</param>
  public readonly record struct SignalZeile(int Typ, float Geschwindigkeit, float Vorgabe); // 8.8.7-osm.210

  //---------------------------------------------------------------------
  /// <summary>Ereignis eines Streckenelements (Attribut "Er" usw.), z.B. Bahnsteiganfang 1000007.</summary>
  public class EreignisInfo
  {
    public int Er { get; set; }
    public double Wert { get; set; }
    public string Beschr { get; set; } = "";
  }

  //---------------------------------------------------------------------
  public class Strecke
  {
    //-------------------------------------------------------------------
    public class UTM
    {
      public int WE { get; set; }
      public int NS { get; set; }
      public int Zone { get; set; }
    }

    //-------------------------------------------------------------------
    public class Referenz
    {
      public int Nr { get; set; }
      public int ElementNr { get; set; }
      public bool StrNorm { get; set; }
      public int Typ { get; set; }
      public string Info { get; set; } = "";
      /// <summary>Referenziertes Element in der angegebenen Richtung (null, wenn das Element fehlt).</summary>
      public ElementInfo? Destination { get; set; }
    }

    //-------------------------------------------------------------------
    /// <summary>Eine Richtung eines Streckenelements.</summary>
    public class ElementInfo
    {
      public Element ParentBuffer { get; set; } = null!;

      /// <summary>Nachfolger in dieser Richtung, jeweils schon in der Fahrtrichtung des Nachfolgers (null = nicht geladenes Modul).</summary>
      public ElementInfo?[] NachfolgerBuffer { get; set; } = Array.Empty<ElementInfo?>();

      /// <summary>Je Nachfolger: liegt er in einem anderen Modul?</summary>
      public bool[] NachfolgerIsFremdmodulBuffer { get; set; } = Array.Empty<bool>();

      /// <summary>Dieselbe Stelle in Gegenrichtung.</summary>
      public ElementInfo GegenrichtungBuffer =>
        ReferenceEquals(ParentBuffer.GreenDirectionInfo, this) ? ParentBuffer.BlueDirectionInfo : ParentBuffer.GreenDirectionInfo;

      /// <summary>true = Normrichtung (Endpunkt b).</summary>
      public bool IstNorm => ReferenceEquals(ParentBuffer.BlueDirectionInfo, this);

      /// <summary>Endpunkt dieser Richtung (Norm: b, Gegen: g).</summary>
      public Location Endpunkt => IstNorm ? ParentBuffer.BlueLocation : ParentBuffer.GreenLocation;

      /// <summary>Hoechstgeschwindigkeit in m/s (0 = nicht angegeben).</summary>
      public float vMax { get; set; }

      public double Km { get; set; }

      /// <summary>Registernummer (0 = kein Register). // 8.8.7-osm.195</summary>
      public int Register { get; set; } // 8.8.7-osm.195

      public List<SignalInfo> Signale { get; } = new();

      /// <summary>Ereignisse dieser Richtung, null wenn keine vorhanden.</summary>
      public List<EreignisInfo>? Ereignisse { get; set; }

      public bool HatEreignis(int er) => Ereignisse != null && Ereignisse.Any(e => e.Er == er);
    }

    //-------------------------------------------------------------------
    public class Element
    {
      // Funktions-Flags (Attribut Fkt), wie routegraph2 StreckenelementFlag
      [Flags]
      public enum Elementfunktion : long
      {
        Tunnel = 1 << 0,
        KeineGleisfunktion = 1 << 1,
        Weichenbausatz = 1 << 2,
        KeineSchulterRechts = 1 << 3,
        KeineSchulterLinks = 1 << 4,
        EtcsTrustedArea = 1 << 5,
      }

      // Attribut Volt, wie routegraph2 FahrleitungTyp
      public enum Stromsysteme
      {
        Ohne = 0,
        Unbestimmt = 1,
        AC_15000V_16_7_Hz = 2,
        AC_25000V_50_Hz = 3,
        DC_1500V = 4,
        DC_1200V_Stromschiene = 5,
        DC_3000V = 6,
        DC_750V_Stromschiene = 7, // 8.8.7-osm.237 (F750VDCBerlin)
      }

      public Element()
      {
        GreenDirectionInfo = new ElementInfo { ParentBuffer = this };
        BlueDirectionInfo = new ElementInfo { ParentBuffer = this };
      }

      public Strecke? Strecke { get; set; }
      public int Nummer { get; set; }

      public Location GreenLocation { get; set; } = new();
      public Location BlueLocation { get; set; } = new();

      /// <summary>Gegenrichtung (InfoGegenRichtung, Endpunkt g).</summary>
      public ElementInfo GreenDirectionInfo { get; private set; }
      /// <summary>Normrichtung (InfoNormRichtung, Endpunkt b).</summary>
      public ElementInfo BlueDirectionInfo { get; private set; }

      /// <summary>Fuer Legenden-Pseudoelemente: setzt die Gegenrichtung auf ein vorhandenes ElementInfo.</summary>
      public ElementInfo GreenDirectionInfoIfSetOnZusi
      {
        get => GreenDirectionInfo;
        set
        {
          GreenDirectionInfo = value;
          value.ParentBuffer = this;
        }
      }

      public long Funktionen { get; set; }
      public bool HasFunktion(Elementfunktion funktion) => (Funktionen & (long)funktion) != 0;

      public float Kruemmung { get; set; }
      /// <summary>Ueberhoehung im Bogenmass.</summary>
      public float Ueberhoehung { get; set; }
      public string OberbauTyp { get; set; } = "";
      public Stromsysteme Stromsystem { get; set; }
      public float Drahthoehe { get; set; }

      /// <summary>Bit i (Norm) bzw. 8+i (Gegen) = 1: Nachfolger i wird in Gegenrichtung befahren.</summary>
      public int Anschluss { get; set; }

      /// <summary>Vorzugsstrang der Weiche getauscht (Attribut PriotauschNorm). // 8.8.7-osm.195</summary>
      public bool Priotausch { get; set; } // 8.8.7-osm.195

      /// <summary>Laenge in m. // 8.8.7-osm.201: aus fahrwegsuche.cs</summary>
      public double Laenge
      {
        get
        {
          double dx = BlueLocation.X - GreenLocation.X;
          double dy = BlueLocation.Y - GreenLocation.Y;
          double dz = BlueLocation.Z - GreenLocation.Z;
          return Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }
      }

      /// <summary>Neigung = Hoehenunterschied / Elementlaenge (wie routegraph2).</summary>
      public float Neigung
      {
        get
        {
          float dx = BlueLocation.X - GreenLocation.X;
          float dy = BlueLocation.Y - GreenLocation.Y;
          float dz = BlueLocation.Z - GreenLocation.Z;
          double laenge = Math.Sqrt(dx * dx + dy * dy + dz * dz);
          return laenge > 0 ? (float)(dz / laenge) : 0.0f;
        }
      }

      // Nachfolger-Rohdaten (werden beim Verknuepfen im Streckennetz gefuellt)
      internal readonly List<Element?> NachfolgerNorm = new();
      internal readonly List<Element?> NachfolgerGegen = new();
      internal bool NachfolgerNormSindInAnderemModul;
      internal bool NachfolgerGegenSindInAnderemModul;
      internal List<int>? NachNormNr;     // Nachfolger im selben Modul (Element-Nummern), nur waehrend des Lesens
      internal List<int>? NachGegenNr;
      internal List<(long Nr, string Datei)>? NachNormModul;
      internal List<(long Nr, string Datei)>? NachGegenModul;

      //--- Alter der Landschaftsdatei (Visualisierung "Alter") -----------
      private int? _alter;
      public int GetAlter()
      {
        if (_alter == null)
          _alter = Strecke?.Alter ?? 0;
        return _alter.Value;
      }
      public void SetAlter(int value) { _alter = value; }

      //--- Optimierungsstatus (Visualisierung "Streckenmodule") ----------
      private int? _optStatus;
      public int GetOptimisationStatus()
      {
        if (_optStatus != null)
          return _optStatus.Value;
        string modulname = Strecke?.LandschaftsDateiName ?? "";
        modulname = modulname.Replace(".ls3", ".st3");
        var benutzt = RoutegraphHost.Current.BenutzteStreckenmodule; // 8.8.6-osm.110
        return (benutzt != null && benutzt.Contains(modulname)) ? 0 : 1;
      }
      public void SetOptimisationStatus(int value) { _optStatus = value; }

      /// <summary>Baut die Nachfolger-Arrays beider Richtungen aus den Rohdaten und dem Anschluss-Attribut.</summary>
      internal void AktualisiereNachfolgerBuffer()
      {
        BlueDirectionInfo.NachfolgerBuffer = BaueNachfolger(NachfolgerNorm, 0);
        BlueDirectionInfo.NachfolgerIsFremdmodulBuffer = Enumerable.Repeat(NachfolgerNormSindInAnderemModul, NachfolgerNorm.Count).ToArray();
        GreenDirectionInfo.NachfolgerBuffer = BaueNachfolger(NachfolgerGegen, 8);
        GreenDirectionInfo.NachfolgerIsFremdmodulBuffer = Enumerable.Repeat(NachfolgerGegenSindInAnderemModul, NachfolgerGegen.Count).ToArray();
      }

      private ElementInfo?[] BaueNachfolger(List<Element?> nachfolger, int bitOffset)
      {
        var result = new ElementInfo?[nachfolger.Count];
        for (int i = 0; i < nachfolger.Count; i++)
        {
          var n = nachfolger[i];
          if (n == null)
            continue;
          bool gegen = ((Anschluss >> (i + bitOffset)) & 1) != 0;
          result[i] = gegen ? n.GreenDirectionInfo : n.BlueDirectionInfo;
        }
        return result;
      }
    }

    //-------------------------------------------------------------------
    /// <summary>Schluessel im Streckennetz: Zusi-Pfad relativ zum Datenverzeichnis (bzw. voller Pfad ausserhalb).</summary>
    public string Pfad { get; set; } = "";
    /// <summary>Tatsaechlich gelesene Datei.</summary>
    public string Vollpfad { get; set; } = "";
    /// <summary>Voller Pfad der Landschaftsdatei (.ls3), sofern angegeben.</summary>
    public string? LandschaftsDatei { get; set; }
    public string LandschaftsDateiName => string.IsNullOrEmpty(LandschaftsDatei) ? "" : System.IO.Path.GetFileName(LandschaftsDatei);

    public UTM UTMPoint { get; set; } = new();
    public List<Element> Streckenelemente { get; } = new();

    /// <summary>8.8.4-osm.69: Fahrstrassen dieses Moduls; null = noch nicht gelesen (siehe Fahrstrassen.LeseFehlende).</summary>
    public List<ZusiCLIProject.Routegraph2.FahrstrasseDaten>? Fahrstrassen { get; set; }
    public List<Referenz> Referenzen { get; } = new();

    private readonly Dictionary<int, Element> _elementNachNr = new();
    private readonly Dictionary<int, Referenz> _referenzNachNr = new();

    public Element? ElementNr(int nr) => _elementNachNr.TryGetValue(nr, out var e) ? e : null;
    public Referenz? ReferenzNr(int nr) => _referenzNachNr.TryGetValue(nr, out var r) ? r : null;

    // 8.8.7-osm.195: Referenzpunkte nach Element, Richtung und Typ (erst bei Bedarf aufgebaut, siehe fahrwegsuche.cs)
    private Dictionary<(int Element, bool Norm, int Typ), Referenz>? _referenzNachOrt;
    public Referenz? ReferenzAn(ElementInfo er, int typ)
    {
      var ort = _referenzNachOrt;
      if (ort == null)
      {
        ort = new Dictionary<(int, bool, int), Referenz>();
        foreach (var r in Referenzen)
          ort.TryAdd((r.ElementNr, r.StrNorm, r.Typ), r); // der erste zaehlt
        _referenzNachOrt = ort;
      }
      return ort.TryGetValue((er.ParentBuffer.Nummer, er.IstNorm, typ), out var result) ? result : null;
    }

    internal void Indexiere()
    {
      _elementNachNr.Clear();
      foreach (var e in Streckenelemente)
        _elementNachNr[e.Nummer] = e;
      _referenzNachNr.Clear();
      foreach (var r in Referenzen)
        _referenzNachNr[r.Nr] = r;
    }

    //--- Alter in Quartalen (0..6) nach dem Aenderungsdatum der Landschaftsdatei, wie bisher in Strecke_ext.GetAlter
    private int? _alter;
    public int Alter
    {
      get
      {
        if (_alter == null)
        {
          int alter = 0;
          try
          {
            string datei = !string.IsNullOrEmpty(LandschaftsDatei) && File.Exists(LandschaftsDatei) ? LandschaftsDatei : Vollpfad;
            if (!string.IsNullOrEmpty(datei) && File.Exists(datei))
            {
              DateTime geaendert = File.GetLastWriteTime(datei);
              alter = VolleMonate(geaendert, DateTime.Now) / 3;
            }
          }
          catch (Exception) { alter = 0; }
          _alter = Math.Max(0, Math.Min(6, alter));
        }
        return _alter.Value;
      }
    }

    private static int VolleMonate(DateTime from, DateTime to)
    {
      if (to < from)
        (from, to) = (to, from);
      int months = (to.Year - from.Year) * 12 + (to.Month - from.Month);
      if (to.Day < from.Day)
        months--;
      return months;
    }
  }

  //---------------------------------------------------------------------
  /// <summary>Zusi-Datenverzeichnisse und Pfadauflösung (aus ZusiKlassenLib2.Zusi).</summary>
  public static class ZusiDaten
  {
    /// <summary>Vorhandene Datenverzeichnisse: offizielle Daten zuerst, dann eigene Daten (wie bisher Datei.GetZusiDataDirs).</summary>
    public static string[] Verzeichnisse()
    {
      var result = new List<string>();
      foreach (var typ in new[] { ZusiKlassenLib.DataPathType.Official, ZusiKlassenLib.DataPathType.OfficialProf, ZusiKlassenLib.DataPathType.DataDir }) // 8.8.6-osm.109
      {
        string? p = null;
        try { p = ZusiKlassenLib.Zusi.DataPath[typ]; } catch (Exception) { } // 8.8.6-osm.109
        if (string.IsNullOrEmpty(p))
          continue;
        p = p.TrimEnd('\\', '/');
        if (Directory.Exists(p) && !result.Any(r => string.Equals(r, p, StringComparison.OrdinalIgnoreCase)))
          result.Add(p);
      }
      return result.ToArray();
    }

    /// <summary>Eigenes (privates) Datenverzeichnis; "" wenn nicht vorhanden. // 8.8.7-osm.195</summary>
    public static string EigenesVerzeichnis() // 8.8.7-osm.195
    {
      string? p = null;
      try { p = ZusiKlassenLib.Zusi.DataPath[ZusiKlassenLib.DataPathType.DataDir]; } catch (Exception) { }
      return !string.IsNullOrEmpty(p) && Directory.Exists(p) ? p.TrimEnd('\\', '/') : "";
    }

    /// <summary>Erste vorhandene Datei zu einem relativen Pfad in den angegebenen Verzeichnissen (sonst Pfad im ersten Verzeichnis).</summary>
    public static string FindeDatei(IEnumerable<string> verzeichnisse, string pfad)
    {
      if (string.IsNullOrEmpty(pfad) || Path.IsPathFullyQualified(pfad))
        return pfad;
      string rel = pfad.TrimStart('\\', '/');
      foreach (var v in verzeichnisse)
      {
        string voll = Path.Combine(v, rel);
        if (File.Exists(voll))
          return voll;
      }
      var erstes = verzeichnisse.FirstOrDefault();
      return erstes == null ? pfad : Path.Combine(erstes, rel);
    }

    /// <summary>Datei so aufloesen, wie Zusi sie laedt (eigene Daten vor offiziellen Daten).</summary>
    public static string? Aufloesen(string zusiPfad)
    {
      if (string.IsNullOrEmpty(zusiPfad))
        return null;
      if (Path.IsPathFullyQualified(zusiPfad))
        return File.Exists(zusiPfad) ? zusiPfad : null;
      var art = ZusiKlassenLib.DataPathType.Unknown; // 8.8.6-osm.109
      string? voll = null;
      try { voll = ZusiKlassenLib.Zusi.GetAbsolutePathOf(zusiPfad.TrimStart('\\', '/'), ref art); } catch (Exception) { } // 8.8.6-osm.109
      if (!string.IsNullOrEmpty(voll) && File.Exists(voll))
        return voll;
      return FindeDatei(Verzeichnisse(), zusiPfad) is string f && File.Exists(f) ? f : null;
    }

    /// <summary>Voller Pfad -> Zusi-Pfad relativ zum Datenverzeichnis (ausserhalb der Datenverzeichnisse: unveraendert).</summary>
    public static string Relativ(string vollpfad, IEnumerable<string> verzeichnisse)
    {
      foreach (var v in verzeichnisse)
      {
        string basis = v.TrimEnd('\\', '/') + "\\";
        if (vollpfad.StartsWith(basis, StringComparison.OrdinalIgnoreCase))
          return vollpfad.Substring(basis.Length);
      }
      return vollpfad;
    }

    /// <summary>Verweis aus einer Zusi-Datei aufloesen: ohne Verzeichnisangabe relativ zur verweisenden Datei, sonst relativ zum Datenverzeichnis.</summary>
    public static string VerweisAlsZusiPfad(string dateiname, string bezugsPfad)
    {
      string n = (dateiname ?? "").Replace('/', '\\').Trim();
      if (n.Length == 0)
        return "";
      if (Path.IsPathFullyQualified(n))
        return n;
      if (!n.Contains('\\'))
      {
        string? dir = Path.GetDirectoryName(bezugsPfad);
        return string.IsNullOrEmpty(dir) ? n : Path.Combine(dir, n);
      }
      return n.TrimStart('\\');
    }
  }

  //---------------------------------------------------------------------
  /// <summary>Liest Strecken- und Fahrplandateien mit der ZusiKlassenlib2.</summary>
  public static class StreckenLader
  {
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    private static float ParseFloat(string? s)
    {
      if (string.IsNullOrWhiteSpace(s))
        return 0.0f;
      return float.TryParse(s.Replace(',', '.'), NumberStyles.Float, Inv, out float f) ? f : 0.0f;
    }

    private static int ParseInt(string? s)
    {
      if (string.IsNullOrWhiteSpace(s))
        return 0;
      return int.TryParse(s, NumberStyles.Integer, Inv, out int i) ? i : 0;
    }

    /// <summary>Streckenmodule (Zusi-Pfade) eines Fahrplans.</summary>
    public static List<string> LeseFahrplanModule(string vollpfad, string zusiPfad)
    {
      bool alt = ZusiKlassenLib.ZusiObject.OhneUnbekannte; // 8.8.6-osm.109
      ZusiKlassenLib.ZusiObject.OhneUnbekannte = true; // 8.8.6-osm.109
      try
      {
        var tf = new ZusiKlassenLib.TimeTable.TimeTableFile(vollpfad); // 8.8.6-osm.109
        tf.Parse(true);
        var result = new List<string>();
        foreach (var sm in tf.Root.StrModules)
        {
          string name = sm.Datei?.Dateiname ?? "";
          string pfad = ZusiDaten.VerweisAlsZusiPfad(name, zusiPfad);
          if (pfad.Length > 0)
            result.Add(pfad);
        }
        return result;
      }
      finally
      {
        ZusiKlassenLib.ZusiObject.OhneUnbekannte = alt; // 8.8.6-osm.109
      }
    }

    /// <summary>Liest eine .st3-Datei und baut daraus das Routegraph-Modell (ohne Verknuepfung zu anderen Modulen).</summary>
    public static Strecke LeseStrecke(string vollpfad, string zusiPfad, bool mitFahrstrassen = false) // 8.8.4-osm.69 mitFahrstrassen
    {
      bool alt = ZusiKlassenLib.ZusiObject.OhneUnbekannte; // 8.8.6-osm.109
      ZusiKlassenLib.ZusiObject.OhneUnbekannte = true; // 8.8.6-osm.109
      try
      {
        var sd = new ZusiKlassenLib.Route.StreckenDatei(vollpfad); // 8.8.6-osm.109
        sd.Parse(true);
        var strecke = Baue(sd.Strecke, vollpfad, zusiPfad);
        if (mitFahrstrassen) // 8.8.4-osm.69
          strecke.Fahrstrassen = ZusiCLIProject.Routegraph2.Fahrstrassen.Uebernimm(sd.Strecke, zusiPfad);
        return strecke;
      }
      finally
      {
        ZusiKlassenLib.ZusiObject.OhneUnbekannte = alt; // 8.8.6-osm.109
      }
    }

    /// <summary>8.8.4-osm.69: nur die Fahrstrassen einer .st3 lesen (fuer Module, die ohne Fahrstrassen geladen wurden).</summary>
    public static List<ZusiCLIProject.Routegraph2.FahrstrasseDaten> LeseFahrstrassen(string vollpfad, string zusiPfad)
    {
      bool alt = ZusiKlassenLib.ZusiObject.OhneUnbekannte; // 8.8.6-osm.109
      ZusiKlassenLib.ZusiObject.OhneUnbekannte = true; // 8.8.6-osm.109
      try
      {
        var sd = new ZusiKlassenLib.Route.StreckenDatei(vollpfad); // 8.8.6-osm.109
        sd.Parse(true);
        return ZusiCLIProject.Routegraph2.Fahrstrassen.Uebernimm(sd.Strecke, zusiPfad);
      }
      finally
      {
        ZusiKlassenLib.ZusiObject.OhneUnbekannte = alt; // 8.8.6-osm.109
      }
    }

    private static Strecke Baue(ZusiKlassenLib.Route.Strecke quelle, string vollpfad, string zusiPfad) // 8.8.6-osm.109
    {
      var strecke = new Strecke { Pfad = zusiPfad, Vollpfad = vollpfad };

      try { strecke.LandschaftsDatei = quelle.Datei?.FullPath; } catch (Exception) { }

      if (quelle.Utm != null)
        strecke.UTMPoint = new Strecke.UTM { WE = quelle.Utm.WE, NS = quelle.Utm.NS, Zone = quelle.Utm.Zone };

      foreach (var se in quelle.StrElements)
      {
        var e = new Strecke.Element
        {
          Strecke = strecke,
          Nummer = se.Nr,
          GreenLocation = new Location((float)se.Green.X, (float)se.Green.Y, (float)se.Green.Z),
          BlueLocation = new Location((float)se.Blue.X, (float)se.Blue.Y, (float)se.Blue.Z),
          Funktionen = (long)se.Fkt,
          Kruemmung = (float)se.Curvature,
          Ueberhoehung = ParseFloat(se.Ueberh),
          OberbauTyp = se.Oberbau ?? "",
          Stromsystem = (Strecke.Element.Stromsysteme)Math.Max(0, se.Volt),
          Drahthoehe = ParseFloat(se.Drahthoehe),
          Anschluss = ParseInt(se.Anschluss),
          Priotausch = ParseInt(se.PriotauschNorm) != 0, // 8.8.7-osm.195
        };
        UebernimmRichtung(se.InfoNormRichtung, e.BlueDirectionInfo);
        UebernimmRichtung(se.InfoGegenRichtung, e.GreenDirectionInfo);

        // Nachfolger im selben Modul: zunaechst nur die Nummern merken (Element-Objekte erst nach dem Indexieren)
        if (se.NachNorm.Count > 0)
          e.NachNormNr = se.NachNorm.Select(n => n.Nr).ToList();
        if (se.NachGegen.Count > 0)
          e.NachGegenNr = se.NachGegen.Select(n => n.Nr).ToList();
        if (se.NachNormModul.Count > 0)
          e.NachNormModul = se.NachNormModul.Select(n => ((long)n.Nr, ZusiDaten.VerweisAlsZusiPfad(n.Datei?.Dateiname ?? "", zusiPfad))).ToList();
        if (se.NachGegenModul.Count > 0)
          e.NachGegenModul = se.NachGegenModul.Select(n => ((long)n.Nr, ZusiDaten.VerweisAlsZusiPfad(n.Datei?.Dateiname ?? "", zusiPfad))).ToList();

        strecke.Streckenelemente.Add(e);
      }

      foreach (var re in quelle.RefElements)
      {
        strecke.Referenzen.Add(new Strecke.Referenz
        {
          Nr = re.ReferenzNr,
          ElementNr = re.StrElement,
          StrNorm = re.SstrNorm != 0,
          Typ = re.RefTyp,
          Info = re.Info ?? "",
        });
      }

      Abschliessen(strecke); // 8.8.4-osm.73: ausgelagert, wird auch beim Lesen aus dem Cache verwendet
      return strecke;
    }

    /// <summary>8.8.4-osm.73: Indexieren, Nachfolger im selben Modul und Referenzziele aufloesen
    /// (nach dem Lesen der .st3 und nach dem Lesen aus dem Routegraph-Cache).</summary>
    internal static void Abschliessen(Strecke strecke)
    {
      strecke.Indexiere();

      // Nachfolger im selben Modul aufloesen (Nummer -> Element, fehlende bleiben null)
      foreach (var e in strecke.Streckenelemente)
      {
        if (e.NachNormNr != null)
          foreach (int nr in e.NachNormNr)
            e.NachfolgerNorm.Add(strecke.ElementNr(nr));
        if (e.NachGegenNr != null)
          foreach (int nr in e.NachGegenNr)
            e.NachfolgerGegen.Add(strecke.ElementNr(nr));
        e.NachNormNr = null;
        e.NachGegenNr = null;
      }

      // Referenzpunkte: Ziel-Element mit Richtung
      foreach (var r in strecke.Referenzen)
      {
        var e = strecke.ElementNr(r.ElementNr);
        r.Destination = e == null ? null : (r.StrNorm ? e.BlueDirectionInfo : e.GreenDirectionInfo);
      }
    }

    private static void UebernimmRichtung(ZusiKlassenLib.Route.InfoRichtung? info, Strecke.ElementInfo ziel) // 8.8.6-osm.109
    {
      if (info == null)
        return;
      ziel.vMax = (float)info.VMax;
      ziel.Km = info.Km;
      ziel.Register = ParseInt(info.Reg); // 8.8.7-osm.195
      var sig = info.Signal;
      if (sig != null)
      {
        // 8.8.7-osm.210: Die Matrix steht zeilenweise in der Datei, je Zeile ein Eintrag pro Vorsignalspalte
        int spalten = sig.VsigBegriffe.Count;
        float Vorgabe(int zeile) => (float)sig.MatrixEintraege.Skip(zeile * spalten).Take(spalten).SelectMany(m => m.Ereignisse)
                                              .Where(er => er.Er == 1 && er.Beschr != "vsig" && er.Wert > 0)
                                              .Select(er => er.Wert).DefaultIfEmpty(0).Min();
        ziel.Signale.Add(new SignalInfo
        {
          Signalname = sig.Signalname ?? "",
          NameBetriebsstelle = sig.NameBetriebsstelle ?? "",
          Stellwerk = sig.Stellwerk ?? "",
          SignalTyp = (int)sig.SignalType,
          // 8.8.7-osm.195: Signalmatrix fuer den Fahrstrassen-Finder
          Flags = (int)sig.Flags,
          Zeilen = sig.HsigBegriffe.Count == 0 ? Array.Empty<SignalZeile>()
                   //: sig.HsigBegriffe.Select(h => new SignalZeile(h.FahrstrTyp, (float)h.HsigGeschw)).ToArray(), // 8.8.7-osm.210
                   : sig.HsigBegriffe.Select((h, zeile) => new SignalZeile(h.FahrstrTyp, (float)h.HsigGeschw, Vorgabe(zeile))).ToArray(), // 8.8.7-osm.210
          HatErsatzsignal = sig.Ersatzsignale.Count > 0,
          IstVorsignal = sig.HsigBegriffe.Count > 0 && sig.VsigBegriffe.Any(v => v.VsigGeschw != -1),
          Zielgeschwindigkeit = (float)(sig.MatrixEintraege.SelectMany(m => m.Ereignisse)
                                           .FirstOrDefault(er => er.Er == 1 && er.Beschr != "vsig" && er.Wert != 0)?.Wert ?? 0.0),
        });
      }
      if (info.Ereignisse.Count > 0)
      {
        ziel.Ereignisse = info.Ereignisse.Select(er => new EreignisInfo { Er = er.Er, Wert = er.Wert, Beschr = er.Beschr ?? "" }).ToList();
      }
    }
  }

  //---------------------------------------------------------------------
  /// <summary>Fortschritt beim Laden (wird vom Ladefenster angezeigt).</summary>
  public class NetzLadeFortschritt
  {
    public int Gefunden;
    public int FahrplaeneGeladen;
    public int StreckenGeladen;
    public int Verknuepft;
    public Func<bool> Abbrechen { get; set; } = () => false;
  }

  //---------------------------------------------------------------------
  /// <summary>Laedt Strecken- und Fahrplandateien in ein Streckennetz (ersetzt das Laden ueber ZusiBfpl.dll).</summary>
  public static class NetzLader
  {
    private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(NetzLader));

    /// <param name="dateinamen">volle Pfade von .st3- und .fpn-Dateien</param>
    /// <param name="ausDatenverzeichnis">true: Dateien wurden in den Datenverzeichnissen gesucht (z.B. ZUSI-Routegraph) -
    ///   bei mehrfach vorhandenen Modulen wird die Datei geladen, die auch Zusi laedt (eigene Daten vor offiziellen)</param>
    /// <returns>Meldungen fuer den Anwender und ob Fehler auftraten; false bei Abbruch</returns>
    public static bool Lade(IEnumerable<string> dateinamen, Streckennetz netz, bool anfuegen, bool ausDatenverzeichnis,
                            NetzLadeFortschritt fortschritt, List<string> meldungen, out bool hatFehler)
    {
      hatFehler = false;
      var sw = System.Diagnostics.Stopwatch.StartNew();
      var verzeichnisse = ZusiDaten.Verzeichnisse();

      // 1. Liste der Streckenmodule (Zusi-Pfad -> voller Pfad), Fahrplaene aufloesen
      var module = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
      foreach (var dateiname in dateinamen)
      {
        if (fortschritt.Abbrechen())
          return false;
        string zusiPfad = ZusiDaten.Relativ(dateiname, verzeichnisse);
        if (dateiname.EndsWith(".fpn", StringComparison.OrdinalIgnoreCase))
        {
          try
          {
            foreach (var modulPfad in StreckenLader.LeseFahrplanModule(dateiname, zusiPfad))
            {
              string? voll = ZusiDaten.Aufloesen(modulPfad);
              if (voll == null)
              {
                meldungen.Add("Streckenmodul " + modulPfad + " nicht gefunden (Fahrplan " + zusiPfad + ")");
                continue;
              }
              if (module.TryAdd(modulPfad, voll))
                System.Threading.Interlocked.Increment(ref fortschritt.Gefunden);
            }
            System.Threading.Interlocked.Increment(ref fortschritt.FahrplaeneGeladen);
          }
          catch (Exception ex)
          {
            meldungen.Add("Fehler beim Laden von " + zusiPfad + " (" + ex.Message + ")");
            hatFehler = true;
          }
        }
        else
        {
          string voll = dateiname;
          if (ausDatenverzeichnis && !ReferenceEquals(zusiPfad, dateiname) && zusiPfad != dateiname)
            voll = ZusiDaten.Aufloesen(zusiPfad) ?? dateiname;
          if (anfuegen && netz.Contains(zusiPfad))
          {
            if (!ausDatenverzeichnis)
              meldungen.Add("Datei " + zusiPfad + " bereits geladen.");
            continue;
          }
          module.TryAdd(zusiPfad, voll);
        }
      }
      fortschritt.Gefunden = Math.Max(fortschritt.Gefunden, module.Count + fortschritt.FahrplaeneGeladen);

      // 2. Module parallel lesen (ZusiKlassenlib2, Lesemodus ohne Aufbewahren unbekannter XML-Teile)
      var gelesen = new System.Collections.Concurrent.ConcurrentBag<Strecke>();
      // 8.8.4-osm.69: Fahrstrassen gleich mitlesen, ausser beim grossen Netz (Speicher) - dort bei Bedarf nachlesen
      bool mitFahrstrassen = module.Count <= 300;
      var fehler = new System.Collections.Concurrent.ConcurrentBag<string>();
      string cacheKontext = RoutegraphCache.Kontext(verzeichnisse); // 8.8.4-osm.73
      int ausCache = 0;                                             // 8.8.4-osm.73
      var optionen = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount) };
      try
      {
        System.Threading.Tasks.Parallel.ForEach(module, optionen, (kv, state) =>
        {
          if (fortschritt.Abbrechen())
          {
            state.Stop();
            return;
          }
          try
          {
            //gelesen.Add(StreckenLader.LeseStrecke(kv.Value, kv.Key, mitFahrstrassen)); // 8.8.4-osm.69 // 8.8.4-osm.73
            // 8.8.4-osm.73: zuerst im Cache suchen (Fahrstrassen werden dann bei Bedarf nachgelesen)
            var strecke = RoutegraphCache.Lies(kv.Value, kv.Key, cacheKontext);
            if (strecke != null)
            {
              System.Threading.Interlocked.Increment(ref ausCache);
            }
            else
            {
              strecke = StreckenLader.LeseStrecke(kv.Value, kv.Key, mitFahrstrassen);
              RoutegraphCache.Schreibe(strecke, cacheKontext); // vor dem Verknuepfen speichern
            }
            gelesen.Add(strecke);
          }
          catch (Exception ex)
          {
            fehler.Add("Fehler beim Laden von " + kv.Key + " (" + ex.Message + ")");
          }
          System.Threading.Interlocked.Increment(ref fortschritt.StreckenGeladen);
        });
      }
      catch (AggregateException ex)
      {
        fehler.Add("Fehler beim Laden: " + ex.InnerException?.Message);
      }
      if (fortschritt.Abbrechen())
        return false;
      if (!fehler.IsEmpty)
      {
        meldungen.AddRange(fehler.OrderBy(f => f));
        hatFehler = true;
      }
      long msLesen = sw.ElapsedMilliseconds;

      // 3. Wie bisher: haben Module einen UTM-Punkt, werden nur diese angezeigt
      var liste = gelesen.OrderBy(st => st.Pfad, StringComparer.OrdinalIgnoreCase).ToList();
      if (liste.Any(st => st.UTMPoint.Zone != 0))
        liste = liste.Where(st => st.UTMPoint.Zone != 0).ToList();

      // 4. Verknuepfen
      if (!anfuegen)
        netz.Clear();
      // ab hier kein Abbruch mehr: das Netz wird ganz oder gar nicht geaendert
      foreach (var strecke in liste)
      {
        //if (fortschritt.Abbrechen()) // 8.8.7-osm.225
          //return false; // 8.8.7-osm.225
        netz.Add(strecke);
        System.Threading.Interlocked.Increment(ref fortschritt.Verknuepft);
      }
      netz.AktualisiereNachfolger();

      Log.Info($"Routegraph laden: {module.Count} Module, {liste.Count} im Netz ({netz.Count} gesamt), {liste.Sum(st => st.Streckenelemente.Count)} Elemente; " +
               $"Lesen {msLesen} ms, gesamt {sw.ElapsedMilliseconds} ms (ZusiKlassenlib2)" +
               (RoutegraphCache.Aktiv ? $"; aus Cache {ausCache}, neu gelesen {module.Count - ausCache}" : "; Cache aus")); // 8.8.4-osm.73
      return true;
    }
  }
}
