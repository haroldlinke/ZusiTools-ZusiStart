// fahrwegsuche.cs - Version: 8.8.7-osm.238 (2027-01-01) - RefWeiche auch fuer weichennummern.cs
// fahrwegsuche.cs - Version: 8.8.7-osm.210 (2026-12-27) - Geschwindigkeitsvorgabe allein stehender Zs 3
// fahrwegsuche.cs - Version: 8.8.7-osm.208 (2026-12-27) - schwach abbiegende Weichen nach den Ereignissen beurteilen
// fahrwegsuche.cs - Version: 8.8.7-osm.207 (2026-12-27) - Fahrstrassen ueber Kennlichtsignale; ohne Signalgeschwindigkeit = am schnellsten
// fahrwegsuche.cs - Version: 8.8.7-osm.204 (2026-12-27) - Bogenweichen, Geschwindigkeit nur bis 30 m neben der Weiche
// fahrwegsuche.cs - Version: 8.8.7-osm.203 (2026-12-27) - abzweigend befahrene Weichen am Gleisverlauf erkennen
// fahrwegsuche.cs - Version: 8.8.7-osm.202 (2026-12-27) - gerade durchfahrene Kreuzungsweichen am Gleisverlauf erkennen
// fahrwegsuche.cs - Version: 8.8.7-osm.201 (2026-12-27) - Ereignisse "Signalgeschwindigkeit" den Weichen des Fahrwegs zuordnen
// fahrwegsuche.cs - Version: 8.8.7-osm.195 (2026-12-26) - neu: Fahrstrassen-Finder - alle moeglichen Fahrwege ab einem Startsignal
//
// Sucht von einem Startsignal aus alle Fahrwege bis zum jeweils naechsten Hauptsignal, unabhaengig davon, welche
// Fahrstrassen in der .st3 stehen. Regeln und Reihenfolge entsprechen fahrstr_gen (github.com/zusitools/fahrstr_gen), damit
// die daraus gebildeten Bedingungen dort dasselbe bewirken:
//   - an jeder Weiche werden alle Straenge verfolgt, der Vorzugsstrang zuerst; der zuerst gefundene Weg zu einem Ziel ist
//     der "Standard", den fahrstr_gen ohne Bedingung nimmt
//   - Ereignis "Keine Zug-/Rangier-/Anzeigefahrstrasse einrichten" beendet den Weg
//   - Weichen und Zielsignale ohne Referenzpunkt ergeben keine Fahrstrasse (Hinweis fuer den Modulbauer)
//   - Weichen an Modulgrenzen werden nicht verknuepft und stehen deshalb nicht fuer Bedingungen zur Verfuegung
// Aufgleispunkte als Start werden nicht unterstuetzt.
using System;
using System.Collections.Generic;
using System.Linq;
using ZusiCLIProject.Routegraph2.Modell;

namespace ZusiCLIProject.Routegraph2
{
  /// <summary>Fahrstrassentypen als Bitfeld wie in der Signalmatrix (HsigBegriff.FahrstrTyp).</summary>
  public static class FahrstrTyp
  {
    public const int Rangier = 2;
    public const int Zug = 4;
    public const int Anzeige = 8;
  }

  //---------------------------------------------------------------------
  /// <summary>Weiche in einem Fahrweg mit der noetigen Lage (1 = Vorzugsstrang).</summary>
  public sealed class FahrwegWeiche
  {
    public FahrwegWeiche(Strecke.ElementInfo ort, Strecke.Referenz referenz, int lage, bool zusaetzlich = false)
    {
      Zusaetzlich = zusaetzlich;
      Ort = ort;
      Referenz = referenz;
      Lage = lage;
    }

    /// <summary>Weichenelement, Richtung zur Verzweigung hin.</summary>
    public Strecke.ElementInfo Ort { get; }
    public Strecke.Referenz Referenz { get; }
    public int Lage { get; }
    /// <summary>Per Ereignis "Weiche in Fahrstrasse verknuepfen" aufgenommen, wird selbst nicht befahren.</summary>
    public bool Zusaetzlich { get; }

    // 8.8.7-osm.203
    private const double MaxKnickGerade = 1.5 * Math.PI / 180; // schlanke Weichen zweigen mit gut 2 Grad ab
    private const double MaxVergleich = 100; // m
    private const double MaxSteil = 20; // m, frueher knickt nur ein eindeutig abzweigender Strang ab // 8.8.7-osm.208
    private bool? m_abzweigend;

    /// <summary>true: der befahrene Strang zweigt ab. Welche Lage geradeaus fuehrt, ist je Weiche verschieden, deshalb zaehlt der
    /// Gleisverlauf; nur wenn er nicht eindeutig ist (Bogenweichen), gilt Lage 1 als gerade.</summary>
    public bool Abzweigend => m_abzweigend ??= BestimmeAbzweigend();

    private bool BestimmeAbzweigend()
    {
      var straenge = Ort.NachfolgerBuffer;
      if (straenge.Length < 2 || Lage < 1 || Lage > straenge.Length)
        return Lage != 1;
      double eigener = GeradeBis(straenge[Lage - 1]);
      double anderer = straenge.Where((_, i) => i != Lage - 1).Max(GeradeBis);
      //if (eigener < MaxVergleich && anderer < MaxVergleich) // 8.8.7-osm.208
      // 8.8.7-osm.204: Bogenweiche, nur der abzweigende Strang hat ein Ereignis; 8.8.7-osm.208: auch wenn nur ein Strang und der schwach abbiegt
      if (Math.Min(eigener, anderer) < MaxVergleich && (Math.Max(eigener, anderer) < MaxVergleich || Math.Min(eigener, anderer) >= MaxSteil)) // 8.8.7-osm.208
      {
        bool eigenes = HatGeschwindigkeit(straenge[Lage - 1]);
        if (eigenes != straenge.Where((_, i) => i != Lage - 1).Any(HatGeschwindigkeit))
          return eigenes;
      }
      if (eigener >= MaxVergleich || eigener > anderer * 1.5)
        return false;
      return anderer > eigener * 1.5 || Lage != 1;
    }

    // 8.8.7-osm.204: Ereignis "Signalgeschwindigkeit" am Anfang des Strangs, gleich in welcher Richtung
    private static bool HatGeschwindigkeit(Strecke.ElementInfo? er)
    {
      double weg = 0;
      while (er != null && weg <= Fahrweg.MaxAbstandWeiche)
      {
        if (er.HatEreignis(FahrwegSuche.ErSignalgeschwindigkeit) || er.GegenrichtungBuffer.HatEreignis(FahrwegSuche.ErSignalgeschwindigkeit))
          return true;
        if (er.NachfolgerBuffer.Length != 1 || er.GegenrichtungBuffer.NachfolgerBuffer.Length > 1)
          return false;
        weg += Math.Max(er.ParentBuffer.Laenge, 0.1);
        er = er.NachfolgerBuffer[0];
      }
      return false;
    }

    // Weg in m, auf dem der Strang die Richtung der Weiche beibehaelt; endet spaetestens an der naechsten Weiche
    private double GeradeBis(Strecke.ElementInfo? er)
    {
      double richtung = Richtung(Ort), weg = 0;
      while (er != null && weg < MaxVergleich)
      {
        if (Math.Abs(Math.IEEERemainder(Richtung(er) - richtung, 2 * Math.PI)) > MaxKnickGerade)
          return weg;
        weg += Math.Max(er.ParentBuffer.Laenge, 0.1);
        if (er.NachfolgerBuffer.Length != 1 || er.GegenrichtungBuffer.NachfolgerBuffer.Length > 1)
          break;
        er = er.NachfolgerBuffer[0];
      }
      return MaxVergleich;
    }

    private static double Richtung(Strecke.ElementInfo er)
    {
      var e = er.ParentBuffer;
      double winkel = Math.Atan2(e.BlueLocation.Y - e.GreenLocation.Y, e.BlueLocation.X - e.GreenLocation.X);
      return er.IstNorm ? winkel : winkel + Math.PI;
    }

    public string Modul => Ort.ParentBuffer.Strecke?.Pfad ?? "";
    public string Name => NameVon(Referenz);

    /// <summary>Name der Weiche aus dem Referenzpunkt ("Weiche W985" -> "W985"), sonst "Ref n".</summary>
    public static string NameVon(Strecke.Referenz referenz)
    {
      string name = (referenz.Info ?? "").Trim();
      if (name.StartsWith("Weiche", StringComparison.OrdinalIgnoreCase))
        name = name.Substring(6).TrimStart(':', ' ').Trim();
      return name.Length > 0 ? name : "Ref " + referenz.Nr;
    }

    public bool GleicheStellung(FahrwegWeiche andere)
      => Referenz.Nr == andere.Referenz.Nr && Lage == andere.Lage && string.Equals(Modul, andere.Modul, StringComparison.OrdinalIgnoreCase);
  }

  // 8.8.7-osm.201
  /// <summary>Ereignis "Signalgeschwindigkeit" auf einem Fahrweg.</summary>
  /// <param name="Weiche">Weiche, zu deren befahrenem Strang es gehoert; null = liegt nicht bei einer Weiche.</param>
  /// <param name="Zaehlt">false: steht hinter "Ende Weichenbereich" und bleibt fuer die Fahrstrasse ohne Wirkung.</param>
  public sealed record GeschwindigkeitsEreignis(Strecke.ElementInfo Ort, float V, FahrwegWeiche? Weiche, bool Zaehlt);

  //---------------------------------------------------------------------
  public sealed class Fahrweg
  {
    // 8.8.7-osm.201
    /// <summary>Groesster Abstand eines Geschwindigkeitsereignisses von der Verzweigung in m; ueblich ist das naechste Element.</summary>
    //private const double MaxAbstandWeiche = 50; // 8.8.7-osm.204
    internal const double MaxAbstandWeiche = 30; // 8.8.7-osm.204
    /// <summary>Laengster Strang zwischen zwei Weichen in m, fuer den ein Ereignis an einem Ende reicht.</summary>
    private const double MaxVerbindung = 300;
    private List<(FahrwegWeiche Weiche, int Index, bool Spitz)>? m_weichenfolge; // Index in Pfad, -1 = Startelement
    private double[]? m_wegBis; // Weg bis zum Beginn des Elements in Pfad
    private IReadOnlyList<GeschwindigkeitsEreignis>? m_geschwindigkeitsEreignisse;

    /// <summary>Alle Ereignisse "Signalgeschwindigkeit" des Fahrwegs in Fahrtrichtung, moeglichst einer Weiche zugeordnet.</summary>
    public IReadOnlyList<GeschwindigkeitsEreignis> GeschwindigkeitsEreignisse => m_geschwindigkeitsEreignisse ??= SucheGeschwindigkeitsEreignisse();

    /// <summary>Signalgeschwindigkeit des befahrenen Strangs einer Weiche, null = kein Ereignis. Steht das Ereignis nur am anderen Ende
    /// des Strangs, ist Weiche im Ergebnis die Weiche dort.</summary>
    public GeschwindigkeitsEreignis? VmaxWeiche(FahrwegWeiche weiche)
    {
      var ereignisse = GeschwindigkeitsEreignisse;
      var eigenes = Kleinstes(weiche);
      if (eigenes != null || Gegenstueck(weiche) is not { } anderes || (!weiche.Abzweigend && anderes.Name != weiche.Name)) // 8.8.7-osm.203
        return eigenes;
      return Kleinstes(anderes);

      GeschwindigkeitsEreignis? Kleinstes(FahrwegWeiche w)
        => ereignisse.Where(e => ReferenceEquals(e.Weiche, w)).OrderBy(e => e.V).ThenByDescending(e => e.Zaehlt).FirstOrDefault();
    }

    // Weiche am anderen Ende des befahrenen Strangs: hinter einer spitz befahrenen die naechste, wenn sie stumpf befahren wird, und umgekehrt
    private FahrwegWeiche? Gegenstueck(FahrwegWeiche weiche)
    {
      _ = GeschwindigkeitsEreignisse; // legt die Weichenfolge an
      var folge = m_weichenfolge!;
      int i = folge.FindIndex(w => ReferenceEquals(w.Weiche, weiche));
      if (i < 0)
        return null;
      int spitz = folge[i].Spitz ? i : i - 1;
      if (spitz < 0 || spitz + 1 >= folge.Count || !folge[spitz].Spitz || folge[spitz + 1].Spitz
          || m_wegBis![folge[spitz + 1].Index] - m_wegBis[folge[spitz].Index + 1] > MaxVerbindung)
        return null;
      return folge[folge[i].Spitz ? i + 1 : i - 1].Weiche;
    }

    // Das Ereignis steht nicht im Weichenelement, sondern in einem der naechsten Elemente des Strangs: bei spitz befahrenen
    // Weichen dahinter, bei stumpf befahrenen davor. Es gehoert zur naeheren der beiden Weichen.
    private List<GeschwindigkeitsEreignis> SucheGeschwindigkeitsEreignisse()
    {
      var weichen = new Dictionary<Strecke.ElementInfo, FahrwegWeiche>();
      foreach (var w in Weichen)
        if (!w.Zusaetzlich)
          weichen.TryAdd(w.Ort, w); // stumpf befahrene stehen mit der Gegenrichtung des Fahrwegs darin
      var folge = new List<(FahrwegWeiche Weiche, int Index, bool Spitz)>();
      if (weichen.TryGetValue(Start, out var erste))
        folge.Add((erste, -1, true));
      double[] bis = new double[Pfad.Count + 1];
      for (int i = 0; i < Pfad.Count; i++)
      {
        bis[i + 1] = bis[i] + Pfad[i].ParentBuffer.Laenge;
        if (weichen.TryGetValue(Pfad[i].GegenrichtungBuffer, out var stumpf))
          folge.Add((stumpf, i, false));
        if (weichen.TryGetValue(Pfad[i], out var spitz))
          folge.Add((spitz, i, true));
      }
      m_weichenfolge = folge;
      m_wegBis = bis;

      var result = new List<GeschwindigkeitsEreignis>();
      bool zaehlt = !Start.HatEreignis(FahrwegSuche.ErEndeWeichenbereich);
      for (int i = 0; i < Pfad.Count; i++)
      {
        foreach (var e in Pfad[i].Ereignisse ?? Enumerable.Empty<EreignisInfo>())
          if (e.Er == FahrwegSuche.ErSignalgeschwindigkeit && e.Wert > 0)
            result.Add(new GeschwindigkeitsEreignis(Pfad[i], (float)e.Wert, WeicheBei(i), zaehlt));
        zaehlt &= !Pfad[i].HatEreignis(FahrwegSuche.ErEndeWeichenbereich); // wirkt erst ab dem naechsten Element
        if (Zwischensignale.Contains(Pfad[i])) // 8.8.7-osm.207: naechster Abschnitt
          zaehlt = !Pfad[i].HatEreignis(FahrwegSuche.ErEndeWeichenbereich);
      }
      return result;

      FahrwegWeiche? WeicheBei(int stelle)
      {
        int naechste = folge.FindIndex(w => w.Index > stelle || (w.Index == stelle && w.Spitz));
        int vorige = (naechste < 0 ? folge.Count : naechste) - 1;
        double abstandVorige = vorige >= 0 && folge[vorige].Spitz ? bis[stelle] - bis[folge[vorige].Index + 1] : double.MaxValue;
        double abstandNaechste = naechste >= 0 && !folge[naechste].Spitz ? bis[folge[naechste].Index] - bis[stelle + 1] : double.MaxValue;
        if (Math.Min(abstandVorige, abstandNaechste) > MaxAbstandWeiche)
          return null;
        return folge[abstandNaechste < abstandVorige ? naechste : vorige].Weiche;
      }
    }

    public Strecke.ElementInfo Start { get; init; } = null!;
    public Strecke.ElementInfo Ziel { get; init; } = null!;
    public int Typ { get; init; }
    // 8.8.7-osm.207
    /// <summary>Abschnitte von Signal zu Signal, wenn der Fahrweg ueber Kennlichtsignale fuehrt, sonst leer.</summary>
    public IReadOnlyList<Fahrweg> Teile { get; init; } = Array.Empty<Fahrweg>();
    /// <summary>Kennlichtsignale im Verlauf.</summary>
    public IEnumerable<Strecke.ElementInfo> Zwischensignale => Teile.Take(Teile.Count - 1).Select(t => t.Ziel);
    /// <summary>Die Abschnitte, fuer die Bedingungen gelten; ohne Kennlichtsignale der Fahrweg selbst.</summary>
    public IReadOnlyList<Fahrweg> Einzelwege => Teile.Count > 0 ? Teile : new[] { this };
    /// <summary>Wie Abschnitte, aber ohne die Vorgabe des Zielsignals.</summary>
    internal IReadOnlyList<float> AbschnitteOhneSignale { get; init; } = Array.Empty<float>();
    /// <summary>Allein stehende Zs 3, jeweils am Ende eines Abschnitts.</summary>
    internal IReadOnlyList<SignalInfo> Zusatzsignale { get; init; } = Array.Empty<SignalInfo>(); // 8.8.7-osm.210
    /// <summary>Elemente zwischen Start und Ziel (ohne Start, mit Ziel).</summary>
    public IReadOnlyList<Strecke.ElementInfo> Pfad { get; init; } = Array.Empty<Strecke.ElementInfo>();
    public IReadOnlyList<FahrwegWeiche> Weichen { get; init; } = Array.Empty<FahrwegWeiche>();
    /// <summary>Laenge in m (ohne Startelement, mit Zielelement).</summary>
    public double Laenge { get; init; }
    /// <summary>Signalgeschwindigkeit in m/s je Abschnitt (Trennung an allein stehenden Zs 3); negativ = nicht eingeschraenkt.</summary>
    public IReadOnlyList<float> Abschnitte { get; init; } = Array.Empty<float>();
    /// <summary>Kleinste Hoechstgeschwindigkeit der befahrenen Elemente in m/s (0 = nirgends angegeben) und deren Stelle.</summary>
    public float VmaxGleis { get; init; }
    public Strecke.ElementInfo? VmaxGleisOrt { get; init; }

    /// <summary>Nummer unter den Wegen zum selben Ziel in Suchreihenfolge (1 = Standard).</summary>
    public int Nummer { get; internal set; }
    /// <summary>Anzahl der Wege zum selben Ziel.</summary>
    public int AnzahlZumZiel { get; internal set; }
    public bool IstStandard => Nummer == 1;
    /// <summary>Schnellster Weg zu diesem Ziel (nur wenn es auch langsamere gibt).</summary>
    public bool IstSchnellster { get; internal set; }

    public string StartName => Start.Signale[0].Beschreibung;
    public string ZielName => Ziel.Signale[0].Beschreibung;
    /// <summary>Name wie in fahrstr_gen, zugleich Schluessel der Bedingungsdatei (EinzelFahrstrName).</summary>
    //public string Name => StartName + " -> " + ZielName; // 8.8.7-osm.207
    public string Name => string.Join(" -> ", Zwischensignale.Append(Ziel).Prepend(Start).Select(er => er.Signale[0].Beschreibung)); // 8.8.7-osm.207

    /// <summary>Kleinste Signalgeschwindigkeit aller Abschnitte in m/s; negativ = nicht angegeben.</summary>
    public float VmaxSignal
    {
      get
      {
        var angegeben = Abschnitte.Where(v => v >= 0).ToList();
        return angegeben.Count == 0 ? -1 : angegeben.Min();
      }
    }

    /// <summary>Wert fuer die Rangfolge: Signalgeschwindigkeit; ohne Einschraenkung schneller als jede angegebene.</summary>
    public float Rang => VmaxSignal >= 0 ? VmaxSignal : float.MaxValue; // 8.8.7-osm.207

    /// <summary>Eine abzweigend befahrene Weiche hat kein Ereignis "Signalgeschwindigkeit", der Weg wirkt dadurch schneller als er ist.</summary>
    public bool GeschwindigkeitFehlt => Weichen.Any(w => !w.Zusaetzlich && w.Abzweigend && VmaxWeiche(w) == null); // 8.8.7-osm.207

    //public float Rang => VmaxSignal >= 0 ? VmaxSignal : (VmaxGleis > 0 ? VmaxGleis : float.MaxValue);

    /// <summary>Weichen, die abzweigend befahren werden.</summary>
    //public int Abzweigend => Weichen.Count(w => w.Lage != 1 && !w.Zusaetzlich); // 8.8.7-osm.203
    public int Abzweigend => Weichen.Count(w => w.Abzweigend && !w.Zusaetzlich); // 8.8.7-osm.203

    public static int KmH(float ms) => (int)Math.Round(ms * 3.6);
  }

  //---------------------------------------------------------------------
  public sealed class FahrwegErgebnis
  {
    public Strecke.ElementInfo Start { get; init; } = null!;
    public int Typ { get; init; }
    public List<Fahrweg> Fahrwege { get; } = new();
    /// <summary>Auffaelligkeiten im Modul (z.B. Weiche ohne Referenzpunkt).</summary>
    public List<string> Hinweise { get; } = new();
    /// <summary>true: Obergrenze erreicht, die Liste ist unvollstaendig.</summary>
    public bool Unvollstaendig { get; internal set; }
  }

  //---------------------------------------------------------------------
  public static class FahrwegSuche
  {
    //private const int RefWeiche = 3; // 8.8.7-osm.238
    internal const int RefWeiche = 3; // 8.8.7-osm.238
    private const int RefSignal = 4;

    internal const int ErSignalgeschwindigkeit = 1; // 8.8.7-osm.201: internal
    private const int ErKeineZugfahrstrasse = 21;
    private const int ErKeineRangierfahrstrasse = 22;
    private const int ErWeicheVerknuepfen = 36;
    private const int ErKeineAnzeigefahrstrasse = 45;
    private const int ErLzbEnde = 3002;
    internal const int ErEndeWeichenbereich = 1000002; // 8.8.7-osm.201: internal

    /// <summary>Obergrenzen je Startsignal (Bahnhoefe mit sehr vielen Kombinationen oder Fehler im Modul).</summary>
    public const int MaxFahrwege = 2000;
    private const int MaxSchritte = 5_000_000;

    /// <summary>Kann an diesem Element (in dieser Richtung) eine Fahrstrasse des Typs beginnen?</summary>
    public static bool IstStart(Strecke.ElementInfo er, int typ)
      => er.Signale.Count > 0 && er.Signale[0].IstStartsignal(typ) && er.ParentBuffer.Strecke?.ReferenzAn(er, RefSignal) != null;

    /// <summary>Alle Startsignale eines Moduls.</summary>
    public static IEnumerable<Strecke.ElementInfo> Startsignale(Strecke strecke, int typ)
    {
      foreach (var e in strecke.Streckenelemente)
      {
        if (IstStart(e.BlueDirectionInfo, typ))
          yield return e.BlueDirectionInfo;
        if (IstStart(e.GreenDirectionInfo, typ))
          yield return e.GreenDirectionInfo;
      }
    }

    /// <summary>Referenzpunkt der Weiche an diesem Element (Richtung zur Verzweigung), sonst null.</summary>
    public static Strecke.Referenz? WeichenReferenz(Strecke.ElementInfo er)
      => er.NachfolgerBuffer.Length > 1 ? er.ParentBuffer.Strecke?.ReferenzAn(er, RefWeiche) : null;

    public static FahrwegErgebnis Suche(Strecke.ElementInfo start, int typ, Func<bool>? abbrechen = null)
    {
      var ergebnis = new FahrwegErgebnis { Start = start, Typ = typ };
      if (start.Signale.Count == 0)
        return ergebnis;
      var lauf = new Lauf(ergebnis, abbrechen);
      lauf.Los();
      Bewerte(ergebnis);
      return ergebnis;
    }

    // 8.8.7-osm.207
    internal static bool HatSignalReferenz(Strecke.ElementInfo er) => er.ParentBuffer.Strecke?.ReferenzAn(er, RefSignal) != null;

    //private static void Bewerte(FahrwegErgebnis ergebnis) // 8.8.7-osm.207
    internal static void Bewerte(FahrwegErgebnis ergebnis)
    {
      //foreach (var gruppe in ergebnis.Fahrwege.GroupBy(f => f.Ziel)) // 8.8.7-osm.207
      foreach (var gruppe in ergebnis.Fahrwege.GroupBy(f => f, VerbindungsVergleich.Standard)) // 8.8.7-osm.207
      {
        var wege = gruppe.ToList(); // Suchreihenfolge bleibt erhalten
        for (int i = 0; i < wege.Count; i++)
        {
          wege[i].Nummer = i + 1;
          wege[i].AnzahlZumZiel = wege.Count;
        }
        var beste = wege.Max(f => (f.Rang, f.VmaxGleis));
        bool unterschiede = wege.Any(f => (f.Rang, f.VmaxGleis) != beste);
        foreach (var f in wege)
          f.IstSchnellster = unterschiede && (f.Rang, f.VmaxGleis) == beste;
      }
    }

    //-------------------------------------------------------------------
    // Zustand, der an jeder Verzweigung kopiert wird
    private struct Stand
    {
      public double Laenge;
      public float V;               // Signalgeschwindigkeit des laufenden Abschnitts
      public bool EndeWeichen;      // Ereignis "Ende Weichenbereich" schon durchfahren
      public float VGleis;
      public Strecke.ElementInfo? VGleisOrt;
    }

    private sealed class Lauf
    {
      private readonly FahrwegErgebnis m_ergebnis;
      private readonly Func<bool>? m_abbrechen;
      private readonly int m_typ;
      private readonly List<Strecke.ElementInfo> m_pfad = new();
      private readonly HashSet<Strecke.ElementInfo> m_besucht = new();  // Schutz vor Gleisschleifen ohne Signal
      private readonly List<FahrwegWeiche> m_weichen = new();
      private readonly List<float> m_abschnitte = new();                // abgeschlossene Abschnitte
      private readonly List<SignalInfo> m_zusatzsignale = new();        // Zs 3 am Ende der abgeschlossenen Abschnitte // 8.8.7-osm.210
      private readonly HashSet<string> m_gemeldet = new();
      private int m_schritte;
      private bool m_ende;

      public Lauf(FahrwegErgebnis ergebnis, Func<bool>? abbrechen)
      {
        m_ergebnis = ergebnis;
        m_abbrechen = abbrechen;
        m_typ = ergebnis.Typ;
      }

      public void Los()
      {
        var start = m_ergebnis.Start;
        m_besucht.Add(start);
        // "Ende Weichenbereich" wirkt schon im Startelement
        Verzweige(start, new Stand { V = -1, EndeWeichen = start.HatEreignis(ErEndeWeichenbereich) });
      }

      private void Hinweis(string text)
      {
        if (m_gemeldet.Add(text))
          m_ergebnis.Hinweise.Add(text);
      }

      private static string Ort(Strecke.ElementInfo er)
        => $"Element {er.ParentBuffer.Nummer} ({System.IO.Path.GetFileName((er.ParentBuffer.Strecke?.Pfad ?? "").Replace('\\', '/'))})";

      // alle Nachfolger von er verfolgen
      private void Verzweige(Strecke.ElementInfo er, Stand stand)
      {
        var nachfolger = er.NachfolgerBuffer;
        if (nachfolger.Length == 0)
          return;
        Strecke.Referenz? weiche = null;
        if (nachfolger.Length > 1)
        {
          weiche = WeichenReferenz(er);
          if (weiche == null)
          {
            Hinweis("Weiche ohne Referenzpunkt: " + Ort(er) + " – darüber sind keine Fahrstraßen möglich.");
            return;
          }
        }
        for (int i = 0; i < nachfolger.Length && !m_ende; i++)
        {
          int index = er.ParentBuffer.Priotausch ? nachfolger.Length - 1 - i : i;
          var naechster = nachfolger[index];
          if (naechster == null)
          {
            if (er.ParentBuffer.NachNormModul != null || er.ParentBuffer.NachGegenModul != null)
              Hinweis("Nachbarmodul nicht geladen: Der Fahrweg endet an " + Ort(er) + ".");
            continue;
          }
          int pfad = m_pfad.Count, weichen = m_weichen.Count, abschnitte = m_abschnitte.Count;
          if (weiche != null && ReferenceEquals(naechster.ParentBuffer.Strecke, er.ParentBuffer.Strecke))
            m_weichen.Add(new FahrwegWeiche(er, weiche, index + 1));
          Verfolge(er, naechster, stand);
          for (int p = pfad; p < m_pfad.Count; p++)
            m_besucht.Remove(m_pfad[p]);
          m_pfad.RemoveRange(pfad, m_pfad.Count - pfad);
          m_weichen.RemoveRange(weichen, m_weichen.Count - weichen);
          m_abschnitte.RemoveRange(abschnitte, m_abschnitte.Count - abschnitte);
          m_zusatzsignale.RemoveRange(abschnitte, m_zusatzsignale.Count - abschnitte); // 8.8.7-osm.210
        }
      }

      // vom Element er (Vorgaenger vorher) weiter bis zum Zielsignal, zur naechsten Weiche oder zum Gleisende
      private void Verfolge(Strecke.ElementInfo vorher, Strecke.ElementInfo er, Stand stand)
      {
        while (true)
        {
          if (++m_schritte > MaxSchritte || ((m_schritte & 1023) == 0 && m_abbrechen != null && m_abbrechen()))
          {
            m_ergebnis.Unvollstaendig = true;
            m_ende = true;
            return;
          }
          if (Gesperrt(er))
            return;
          if (!m_besucht.Add(er))
          {
            Hinweis("Gleisschleife ohne Hauptsignal an " + Ort(er) + ".");
            return;
          }
          m_pfad.Add(er);
          stand.Laenge += er.ParentBuffer.Laenge; // 8.8.7-osm.201
          if (er.vMax > 0 && (stand.VGleis <= 0 || er.vMax < stand.VGleis))
          {
            stand.VGleis = er.vMax;
            stand.VGleisOrt = er;
          }

          if (er.Ereignisse != null)
          {
            foreach (var e in er.Ereignisse)
            {
              if (e.Er == ErSignalgeschwindigkeit && !stand.EndeWeichen && e.Wert > 0 && (stand.V < 0 || e.Wert < stand.V))
                stand.V = (float)e.Wert;
              else if (e.Er == ErWeicheVerknuepfen && int.TryParse(e.Beschr, out int lage) && lage > 0
                       && er.ParentBuffer.Strecke?.ReferenzNr((int)Math.Round(e.Wert)) is { Destination: { } ort } referenz)
                m_weichen.Add(new FahrwegWeiche(ort, referenz, lage, zusaetzlich: true));
            }
            stand.EndeWeichen |= er.HatEreignis(ErEndeWeichenbereich); // wirkt erst ab dem naechsten Element
          }

          // stumpf befahrene Weiche
          var zurueck = er.GegenrichtungBuffer;
          if (zurueck.NachfolgerBuffer.Length > 1)
          {
            var weiche = WeichenReferenz(zurueck);
            if (weiche == null)
            {
              Hinweis("Weiche ohne Referenzpunkt: " + Ort(er) + " – darüber sind keine Fahrstraßen möglich.");
              return;
            }
            int index = Array.IndexOf(zurueck.NachfolgerBuffer, vorher.GegenrichtungBuffer);
            if (index < 0)
            {
              Hinweis($"Weiche an {Ort(er)} ist mit Element {vorher.ParentBuffer.Nummer} nur in einer Richtung verknüpft – darüber sind keine Fahrstraßen möglich.");
              return;
            }
            if (ReferenceEquals(vorher.ParentBuffer.Strecke, er.ParentBuffer.Strecke))
              m_weichen.Add(new FahrwegWeiche(zurueck, weiche, index + 1));
          }

          var signal = er.Signale.Count > 0 ? er.Signale[0] : null;
          if (signal != null && signal.IstHauptsignal(m_typ))
          {
            if (er.ParentBuffer.Strecke?.ReferenzAn(er, RefSignal) == null)
              Hinweis("Zielsignal ohne Referenzpunkt: " + signal.Beschreibung + ", " + Ort(er) + " – dorthin sind keine Fahrstraßen möglich.");
            else
              Fertig(er, signal, stand);
            return;
          }
          if (signal != null && signal.IstZusatzsignal(m_typ))
          {
            m_abschnitte.Add(stand.V);
            m_zusatzsignale.Add(signal); // 8.8.7-osm.210
            stand.V = -1;
          }

          var nachfolger = er.NachfolgerBuffer;
          if (nachfolger.Length != 1 || nachfolger[0] == null)
          {
            Verzweige(er, stand);
            return;
          }
          vorher = er;
          er = nachfolger[0]!;
        }
      }

      private bool Gesperrt(Strecke.ElementInfo er)
      {
        if (er.Ereignisse == null)
          return false;
        return m_typ switch
        {
          FahrstrTyp.Rangier => er.HatEreignis(ErKeineRangierfahrstrasse),
          FahrstrTyp.Anzeige => er.HatEreignis(ErKeineZugfahrstrasse) || er.HatEreignis(ErKeineAnzeigefahrstrasse) || er.HatEreignis(ErLzbEnde),
          _ => er.HatEreignis(ErKeineZugfahrstrasse),
        };
      }

      private void Fertig(Strecke.ElementInfo ziel, SignalInfo signal, Stand stand)
      {
        // eine Einschraenkung gilt auch fuer die folgenden Abschnitte weiter
        var abschnitte = new List<float>(m_abschnitte) { stand.V };
        for (int i = 1; i < abschnitte.Count; i++)
          if (abschnitte[i] < 0 || (abschnitte[i - 1] >= 0 && abschnitte[i - 1] < abschnitte[i]))
            abschnitte[i] = abschnitte[i - 1];
        var ohneSignale = abschnitte.ToArray(); // 8.8.7-osm.207
        if (signal.Zielgeschwindigkeit != 0)
          abschnitte[^1] = signal.Zielgeschwindigkeit; // Vorgabe des Zielsignals geht vor
        SignalInfo.WendeZusatzsignaleAn(abschnitte, m_zusatzsignale, m_typ); // 8.8.7-osm.210
        m_ergebnis.Fahrwege.Add(new Fahrweg
        {
          Start = m_ergebnis.Start,
          Ziel = ziel,
          Typ = m_typ,
          Pfad = m_pfad.ToArray(),
          Weichen = m_weichen.ToArray(),
          Laenge = stand.Laenge,
          Abschnitte = abschnitte,
          AbschnitteOhneSignale = ohneSignale, // 8.8.7-osm.207
          Zusatzsignale = m_zusatzsignale.ToArray(), // 8.8.7-osm.210
          VmaxGleis = stand.VGleis,
          VmaxGleisOrt = stand.VGleisOrt,
        });
        if (m_ergebnis.Fahrwege.Count >= MaxFahrwege)
        {
          m_ergebnis.Unvollstaendig = true;
          m_ende = true;
        }
      }

      // Laenge(Strecke.Element): jetzt Strecke.Element.Laenge in modell.cs // 8.8.7-osm.201
    }
  }
}
