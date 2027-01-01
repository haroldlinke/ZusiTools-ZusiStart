// Zugweg.cs - Version: 8.8.7-osm.246 (2027-01-01) - Fahrstrasse nach ihrem Namen finden
// Zugweg.cs - Version: 8.8.7-osm.244 (2027-01-01) - Bei Fahrt ab Signal koennen auch die anderen Zuege vorn und hinten gekuerzt werden
// Zugweg.cs - Version: 8.8.7-osm.241 (2027-01-01) - neu: Weg eines Zuges ueber die Fahrstrassen und Auswahl der Zuege und Module, ohne ZusiCLIProject
using System;
using System.Collections.Generic;
using System.Linq;

namespace ZusiStart.Data
{
  /// <summary>Referenzpunkt in einem Streckenmodul. Modul = Zusi-Pfad in Kleinbuchstaben.</summary>
  public readonly record struct Streckenpunkt(string Modul, int Nr);

  /// <summary>Eine Zugfahrstrasse. Weichenmodule sind die Module, in denen sie Weichen stellt (sie kann weitere Module durchfahren).</summary>
  public record Zugfahrstrasse(string Name, Streckenpunkt Start, Streckenpunkt Ziel, double Laenge, string[] Weichenmodule)
  {
    public IEnumerable<string> Module => Weichenmodule.Prepend(Ziel.Modul).Prepend(Start.Modul);
  }

  /// <summary>Was die Wegsuche aus einer .st3 braucht.</summary>
  /// <param name="Signale">Referenzpunkt -> Betriebsstelle und Name des Signals dort</param>
  public record Fahrstrassenmodul(string Pfad, List<Zugfahrstrasse> Fahrstrassen, Dictionary<int, (string Betriebsstelle, string Signal)> Signale, List<string> Nachbarn);

  /// <param name="Verbandsaktion">Der Zug wendet hier oder wechselt den Fuehrerstand.</param>
  public record Zughalt(DateTime? Ank, DateTime? Abf, string Betriebsstelle, IReadOnlyList<string> Signale, bool Verbandsaktion);

  /// <param name="LodErlaubt">Der LOD des Zuges ist in den Optionen eingeschaltet.</param>
  //public record Zugdaten(string Name, string Startfahrstrasse, IReadOnlyList<Zughalt> Halte, bool LodErlaubt = true) // 8.8.7-osm.244
  /// <param name="Laenge">in m, 0 = unbekannt</param> // 8.8.7-osm.244
  public record Zugdaten(string Name, string Startfahrstrasse, IReadOnlyList<Zughalt> Halte, bool LodErlaubt = true, double Laenge = 0) // 8.8.7-osm.244
  {
    public DateTime? Aufgleiszeit => Halte.Select(h => h.Ank).FirstOrDefault(z => z != null) ?? Halte.Select(h => h.Abf).FirstOrDefault(z => z != null);
    /// <summary>Letzte Abfahrt wie in BuildTempTimeTable2, sonst letzte Ankunft.</summary>
    public DateTime? Abgleiszeit => Halte.Select(h => h.Abf).LastOrDefault(z => z != null) ?? Halte.Select(h => h.Ank).LastOrDefault(z => z != null);
  }

  /// <summary>Eine Fahrstrasse im Weg; Halt ist gesetzt, wenn ihr Zielsignal in diesem Fahrplaneintrag steht.</summary>
  public record Wegabschnitt(Zugfahrstrasse Fahrstrasse, Zughalt? Halt);

  /// <summary>Teil des Laufwegs, den ein anderer Zug im temporaeren Fahrplan behaelt.</summary> // 8.8.7-osm.244
  /// <param name="Anfang">null: Der Zug beginnt wie im Fahrplan.</param> // 8.8.7-osm.244
  /// <param name="Aufgleiszeit">gilt nur mit Anfang</param> // 8.8.7-osm.244
  /// <param name="LetzterEintrag">Index im ungekuerzten Fahrplan; null: Der Zug faehrt bis zum Ende.</param> // 8.8.7-osm.244
  public record Zugkuerzung(Startstelle? Anfang, DateTime? Aufgleiszeit, int? LetzterEintrag); // 8.8.7-osm.244

  /// <param name="Fehler">leer, wenn der Weg vollstaendig ist</param>
  public record Zugweg(List<Wegabschnitt> Abschnitte, string Fehler);

  /// <summary>Alle Zugfahrstrassen eines Fahrplans, verknuepft ueber ihre Start- und Zielpunkte.</summary>
  public class Fahrstrassennetz
  {
    // Ein im Fahrplan weiter hinten genanntes Signal nur nehmen, wenn es ueber die vorderen nicht weitergeht
    private const double KostenSignalrang = 1e6;
    private const double KostenOhneAufgleispunkt = 1000;

    private readonly Dictionary<string, Fahrstrassenmodul> _module = new();
    private readonly Dictionary<string, Zugfahrstrasse> _nachName = new();
    private readonly ILookup<Streckenpunkt, Zugfahrstrasse> _abStart;
    private readonly ILookup<(string, string), Zugfahrstrasse> _nachZielsignal;
    private readonly ILookup<Streckenpunkt, Zugfahrstrasse> _nachZiel; // 8.8.7-osm.244

    private record Knoten(Zugfahrstrasse Fahrstrasse, Zughalt? Halt, Knoten? Vorher);

    public Fahrstrassennetz(IEnumerable<Fahrstrassenmodul> module)
    {
      foreach (var m in module)
        _module[m.Pfad] = m;
      var alle = _module.Values.SelectMany(m => m.Fahrstrassen).ToList();
      foreach (var f in alle)
        _nachName.TryAdd(f.Name, f);
      _abStart = alle.ToLookup(f => f.Start);
      _nachZiel = alle.ToLookup(f => f.Ziel); // 8.8.7-osm.244
      _nachZielsignal = alle.Where(f => Zielsignal(f) != null).ToLookup(f => Zielsignal(f)!.Value);
    }

    public IReadOnlyList<string> Nachbarn(string modul) => _module.TryGetValue(modul, out var m) ? m.Nachbarn : Array.Empty<string>();

    public Zugfahrstrasse? NachName(string name) => _nachName.GetValueOrDefault(name); // 8.8.7-osm.246

    /// <summary> // 8.8.7-osm.244
    /// Fahrstrasse, ueber die ein Zug vor dem Ziel von f aufgleisen kann: moeglichst ab Aufgleispunkt, sonst f selbst. // 8.8.7-osm.244
    /// null, wenn er dort zu lang ist oder Zusi unter dem Namen eine andere Fahrstrasse faende. // 8.8.7-osm.244
    /// </summary> // 8.8.7-osm.244
    public Zugfahrstrasse? Startfahrstrasse(Zugfahrstrasse f, double zuglaenge) // 8.8.7-osm.244
      => _nachZiel[f.Ziel].Where(x => x.Name.StartsWith("Aufgleispunkt", StringComparison.Ordinal)).OrderByDescending(x => x.Laenge).Append(f) // 8.8.7-osm.244
           .FirstOrDefault(x => x.Laenge >= zuglaenge && ReferenceEquals(_nachName[x.Name], x)); // 8.8.7-osm.244

    public (string Betriebsstelle, string Signal)? Zielsignal(Zugfahrstrasse f) // 8.8.7-osm.244
      => _module.TryGetValue(f.Ziel.Modul, out var m) && m.Signale.TryGetValue(f.Ziel.Nr, out var s) ? s : null;

    /// <summary>
    /// Sucht ab der Startfahrstrasse von Fahrplaneintrag zu Fahrplaneintrag den kuerzesten Weg zu einem der dort genannten Signale.
    /// Alle erreichbaren Signale werden weiterverfolgt, damit ein Stumpfgleis den Weg nicht beendet.
    /// </summary>
    public Zugweg SucheWeg(Zugdaten zug)
    {
      if (!_nachName.TryGetValue(zug.Startfahrstrasse, out var start))
        return new Zugweg(new(), $"Startfahrstraße \"{zug.Startfahrstrasse}\" nicht gefunden");

      var staende = new Dictionary<Streckenpunkt, (double Kosten, Knoten Knoten)> { [start.Ziel] = (0, new Knoten(start, null, null)) };
      bool amStart = true, gewendet = false;
      string fehler = "";
      foreach (var halt in zug.Halte)
      {
        if (halt.Signale.Count > 0)
        {
          var rang = new Dictionary<(string, string), int>();
          for (int i = 0; i < halt.Signale.Count; i++)
            rang.TryAdd((halt.Betriebsstelle, halt.Signale[i]), i);

          var neu = new Dictionary<Streckenpunkt, (double Kosten, Knoten Knoten)>();
          void Merke(Zugfahrstrasse f, double kosten, Knoten? vorher)
          {
            kosten += KostenSignalrang * rang[Zielsignal(f)!.Value];
            if (!neu.TryGetValue(f.Ziel, out var alt) || kosten < alt.Kosten)
              neu[f.Ziel] = (kosten, new Knoten(f, halt, vorher));
          }

          if (amStart && Zielsignal(start) is { } s && rang.ContainsKey(s))
            Merke(start, 0, null);
          else if (gewendet)
          {
            var bisher = staende.Values.MinBy(x => x.Kosten);
            foreach (var signal in rang.Keys)
              foreach (var f in _nachZielsignal[signal])
                Merke(f, bisher.Kosten + f.Laenge + (f.Name.StartsWith("Aufgleispunkt", StringComparison.Ordinal) ? 0 : KostenOhneAufgleispunkt), bisher.Knoten);
          }
          else
          {
            foreach (var (kosten, knoten) in staende.Values)
              SucheAb(knoten, rang, (f, laenge, vorher) => Merke(f, kosten + laenge, vorher));
          }

          if (neu.Count == 0)
          {
            fehler = $"kein Weg zu {halt.Betriebsstelle} {string.Join("/", halt.Signale)} ab \"{staende.Values.MinBy(x => x.Kosten).Knoten.Fahrstrasse.Name}\"";
            break;
          }
          staende = neu;
          amStart = gewendet = false;
        }
        gewendet |= halt.Verbandsaktion;
      }

      var weg = new List<Wegabschnitt>();
      for (Knoten? k = staende.Values.MinBy(x => x.Kosten).Knoten; k != null; k = k.Vorher)
        weg.Add(new Wegabschnitt(k.Fahrstrasse, k.Halt));
      weg.Reverse();
      return new Zugweg(weg, fehler);
    }

    // kuerzeste Wege (Dijkstra) zu allen Fahrstrassen, die an einem gesuchten Signal enden; dahinter wird nicht weitergesucht
    private void SucheAb(Knoten von, Dictionary<(string, string), int> gesucht, Action<Zugfahrstrasse, double, Knoten?> gefunden)
    {
      var besucht = new HashSet<Streckenpunkt>();
      var offen = new PriorityQueue<(Knoten Knoten, double Laenge), (double, int)>(); // gleich lange Wege: der zuerst gefundene
      int nr = 0;
      void Weiter(Knoten k, double laenge)
      {
        foreach (var f in _abStart[k.Fahrstrasse.Ziel])
          offen.Enqueue((new Knoten(f, null, k), laenge + f.Laenge), (laenge + f.Laenge, nr++));
      }
      Weiter(von, 0);
      while (offen.TryDequeue(out var e, out _))
      {
        if (!besucht.Add(e.Knoten.Fahrstrasse.Ziel))
          continue;
        if (Zielsignal(e.Knoten.Fahrstrasse) is { } s && gesucht.ContainsKey(s))
          gefunden(e.Knoten.Fahrstrasse, e.Laenge, e.Knoten.Vorher);
        else
          Weiter(e.Knoten, e.Laenge);
      }
    }
  }

  /// <summary>Ergebnis der Auswahl. AlleModule: Der Weg eines Zuges ist unbekannt, deshalb darf kein Modul entfallen.</summary>
  public record Fahrplanauswahl(HashSet<Zugdaten> Zuege, HashSet<string> Module, bool AlleModule, List<string> Hinweise)
  {
    // So lange faehrt ein gekuerzter Zug mindestens noch nach dem Ende der eigenen Fahrt, auch wenn diese Verspaetung hat // 8.8.7-osm.244
    private const int ReserveMinuten = 10; // 8.8.7-osm.244

    /// <summary>Gekuerzte andere Zuege (nur mit andereKuerzen).</summary> // 8.8.7-osm.244
    public Dictionary<Zugdaten, Zugkuerzung> Kuerzungen { get; init; } = new(ReferenceEqualityComparer.Instance); // 8.8.7-osm.244

    /// <summary>
    /// Waehlt die Zuege aus, die im Zeitfenster des ausgewaehlten Zuges mindestens eines seiner Module befahren, und die Module,
    /// die dafuer noetig sind (ausgewaehlter Zug mit Nachbarmodulen, andere Zuege mit ihrem ganzen Laufweg,
    /// mit andereKuerzen nur mit dem Teil im Zeitfenster). // 8.8.7-osm.244
    /// </summary>
    //public static Fahrplanauswahl Berechne(Fahrstrassennetz netz, Zugdaten ausgewaehlt, IEnumerable<Zugdaten> zuege, int vorlaufMinuten, int nachlaufMinuten) // 8.8.7-osm.244
    public static Fahrplanauswahl Berechne(Fahrstrassennetz netz, Zugdaten ausgewaehlt, IEnumerable<Zugdaten> zuege, int vorlaufMinuten, int nachlaufMinuten, bool andereKuerzen = false) // 8.8.7-osm.244
    {
      DateTime? von = ausgewaehlt.Aufgleiszeit?.AddMinutes(-vorlaufMinuten);
      DateTime? bis = ausgewaehlt.Abgleiszeit?.AddMinutes(nachlaufMinuten);
      var hinweise = new List<string>();
      var bleiben = new HashSet<Zugdaten>(ReferenceEqualityComparer.Instance) { ausgewaehlt };
      var kuerzungen = new Dictionary<Zugdaten, Zugkuerzung>(ReferenceEqualityComparer.Instance); // 8.8.7-osm.244

      var weg = netz.SucheWeg(ausgewaehlt);
      bool alleModule = weg.Fehler.Length > 0;
      if (alleModule)
        hinweise.Add($"{ausgewaehlt.Name}: {weg.Fehler}");
      var eigene = alleModule ? new HashSet<string>() : ImZeitfenster(netz, weg, von, bis, mitNachbarn: true);
      alleModule |= eigene.Count == 0;
      var module = new HashSet<string>(eigene);
      module.UnionWith(weg.Abschnitte.SelectMany(a => a.Fahrstrasse.Module));

      foreach (var zug in zuege)
      {
        if (ReferenceEquals(zug, ausgewaehlt) || !zug.LodErlaubt || von > zug.Abgleiszeit || bis < zug.Aufgleiszeit) // fehlt eine Zeit, bleibt der Zug
          continue;
        if (eigene.Count > 0)
        {
          weg = netz.SucheWeg(zug);
          if (weg.Fehler.Length > 0)
          {
            hinweise.Add($"{zug.Name}: {weg.Fehler}");
            alleModule = true;
          }
          else if (!ImZeitfenster(netz, weg, von, bis, mitNachbarn: false).Overlaps(eigene))
            continue;
          else if (andereKuerzen && von != null && bis != null && Kuerze(netz, zug, weg, von.Value, bis.Value.AddMinutes(ReserveMinuten)) is { } gekuerzt) // 8.8.7-osm.244
          { // 8.8.7-osm.244
            kuerzungen[zug] = gekuerzt.Kuerzung; // 8.8.7-osm.244
            module.UnionWith(gekuerzt.Abschnitte.SelectMany(a => a.Fahrstrasse.Module)); // 8.8.7-osm.244
            bleiben.Add(zug); // 8.8.7-osm.244
            continue; // 8.8.7-osm.244
          } // 8.8.7-osm.244
          module.UnionWith(weg.Abschnitte.SelectMany(a => a.Fahrstrasse.Module));
        }
        bleiben.Add(zug);
      }
      //return new Fahrplanauswahl(bleiben, module, alleModule, hinweise); // 8.8.7-osm.244
      return new Fahrplanauswahl(bleiben, module, alleModule, hinweise) { Kuerzungen = kuerzungen }; // 8.8.7-osm.244
    }

    /// <summary> // 8.8.7-osm.244
    /// Der Zug beginnt am letzten Signal, an dem er vor dem Zeitfenster steht oder vorbeikommt, und endet am ersten danach. // 8.8.7-osm.244
    /// Nach dem Wenden passt der Zugverband vom Start nicht mehr, dann bleibt der Anfang wie im Fahrplan. null: nichts zu kuerzen. // 8.8.7-osm.244
    /// </summary> // 8.8.7-osm.244
    private static (Zugkuerzung Kuerzung, IEnumerable<Wegabschnitt> Abschnitte)? Kuerze(Fahrstrassennetz netz, Zugdaten zug, Zugweg weg, DateTime von, DateTime bis) // 8.8.7-osm.244
    { // 8.8.7-osm.244
      int Abschnitt(Zughalt halt) => weg.Abschnitte.FindIndex(a => ReferenceEquals(a.Halt, halt)); // 8.8.7-osm.244
      var halte = zug.Halte; // 8.8.7-osm.244
      Startstelle? anfang = null; // 8.8.7-osm.244
      DateTime? aufgleiszeit = null; // 8.8.7-osm.244
      int erster = 0, ersterAbschnitt = 0; // 8.8.7-osm.244
      Zugfahrstrasse? start = null; // 8.8.7-osm.244
      for (int i = 1; i < halte.Count && !halte[i - 1].Verbandsaktion; i++) // 8.8.7-osm.244
      { // 8.8.7-osm.244
        if (halte[i].Signale.Count == 0) // 8.8.7-osm.244
          continue; // 8.8.7-osm.244
        // Der Halt am Bahnsteig steht oft als eigener Eintrag ohne Signal davor und gehoert dann dazu // 8.8.7-osm.244
        int e = i; // 8.8.7-osm.244
        while (e > 0 && halte[e - 1].Betriebsstelle == halte[i].Betriebsstelle && halte[e - 1].Signale.Count == 0) // 8.8.7-osm.244
          e--; // 8.8.7-osm.244
        var (ank, abf) = (halte[e].Ank, halte[e].Abf); // 8.8.7-osm.244
        if (e == 0 || (ank ?? abf) is not { } zeit) // 8.8.7-osm.244
          continue; // 8.8.7-osm.244
        DateTime auf = ank ?? zeit.AddMinutes(-1); // wie Startstelle.Aufgleiszeit // 8.8.7-osm.244
        if (auf > von) // 8.8.7-osm.244
          break; // 8.8.7-osm.244
        int a = Abschnitt(halte[i]); // 8.8.7-osm.244
        if (a < 0 || netz.Startfahrstrasse(weg.Abschnitte[a].Fahrstrasse, zug.Laenge) is not { } f || netz.Zielsignal(f) is not { } signal) // 8.8.7-osm.244
          continue; // 8.8.7-osm.244
        anfang = new Startstelle(e, halte[e].Betriebsstelle, signal.Signal, zeit, f.Name, false, ank != null); // 8.8.7-osm.244
        aufgleiszeit = ank != null && abf >= von ? von : auf; // steht er zu Beginn des Zeitfensters noch, genuegt es, wenn er dann aufgleist // 8.8.7-osm.244
        (erster, ersterAbschnitt, start) = (e, a, f); // 8.8.7-osm.244
      } // 8.8.7-osm.244

      int? letzter = null; // 8.8.7-osm.244
      int letzterAbschnitt = weg.Abschnitte.Count - 1; // 8.8.7-osm.244
      for (int i = erster + 1; i < halte.Count - 1; i++) // 8.8.7-osm.244
      { // 8.8.7-osm.244
        if (halte[i].Signale.Count == 0 || halte[i].Verbandsaktion || !((halte[i].Ank ?? halte[i].Abf) > bis) || Abschnitt(halte[i]) is var a && a <= ersterAbschnitt) // 8.8.7-osm.244
          continue; // 8.8.7-osm.244
        (letzter, letzterAbschnitt) = (i, a); // 8.8.7-osm.244
        break; // 8.8.7-osm.244
      } // 8.8.7-osm.244

      if (anfang == null && letzter == null) // 8.8.7-osm.244
        return null; // 8.8.7-osm.244
      var abschnitte = weg.Abschnitte.Skip(ersterAbschnitt).Take(letzterAbschnitt - ersterAbschnitt + 1); // 8.8.7-osm.244
      if (start != null) // 8.8.7-osm.244
        abschnitte = abschnitte.Skip(1).Prepend(new Wegabschnitt(start, null)); // 8.8.7-osm.244
      return (new Zugkuerzung(anfang, aufgleiszeit, letzter), abschnitte); // 8.8.7-osm.244
    } // 8.8.7-osm.244

    // Regeln wie getusedmodules (BuildTempTimeTable2), sonst bleiben mehr oder weniger Zuege uebrig:
    // - Abschnitte ohne Zeitangabe zaehlen mit ihrem Startmodul, wenn der letzte mit Zeitangabe im Zeitfenster lag.
    // - Nachbarn kommen nur zu einem Startmodul dazu, das nicht schon als Ziel oder Nachbar dabei ist.
    private static HashSet<string> ImZeitfenster(Fahrstrassennetz netz, Zugweg weg, DateTime? von, DateTime? bis, bool mitNachbarn)
    {
      var module = new HashSet<string>();
      bool drin = false;
      foreach (var (fahrstrasse, halt) in weg.Abschnitte)
      {
        bool mitZeit = halt != null && (halt.Ank != null || halt.Abf != null);
        if (mitZeit)
          drin = (halt!.Ank ?? halt.Abf) <= bis && (halt.Abf ?? halt.Ank) >= von;
        if (!drin)
          continue;
        if (module.Add(fahrstrasse.Start.Modul) && mitNachbarn)
          module.UnionWith(netz.Nachbarn(fahrstrasse.Start.Modul));
        if (mitZeit)
          module.Add(fahrstrasse.Ziel.Modul);
      }
      return module;
    }
  }
}
