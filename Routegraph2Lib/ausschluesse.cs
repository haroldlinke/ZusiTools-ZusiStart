// ausschluesse.cs - Version: 8.8.7-osm.207 (2026-12-27) - Fahrstrassen ueber Kennlichtsignale
// ausschluesse.cs - Version: 8.8.7-osm.196 (2026-12-26) - neu: Fahrstrassen-Finder - welche anderen Verbindungen sperrt ein Fahrweg?
//
// Zusi schliesst Fahrstrassen ueber Register aus: Ein verknuepftes Register muss beim Einstellen frei sein und wird dabei
// belegt (zusiwiki, Ereignis 34). Verknuepft sind wie in fahrstr_gen die Register aller befahrenen Elemente in Fahrtrichtung
// (nur mit Referenzpunkt) und die der Ereignisse 34. Ereignis 35 (bedingtes Register) zaehlt nicht, weil es die Fahrstrasse
// immer auch ohne dieses Register gibt; Flankenschutzweichen zaehlen nicht, weil fahrstr_gen deren Register nicht verknuepft.
//
// Module im Bau haben oft noch keine oder unvollstaendige Register. Deshalb gelten zwei Fahrwege auch dann als feindlich, wenn
// sie dasselbe Element benutzen, sich hoehengleich kreuzen oder dieselbe Weiche in anderer Lage brauchen. Solche Faelle ohne
// gemeinsames Register werden gekennzeichnet, denn Zusi wuerde sie nicht verhindern.
//
// Gezaehlt werden Verbindungen (Startsignal -> Zielsignal), nicht einzelne Wege. Verbindungen mit demselben Start oder Ziel
// bleiben aussen vor: Sie sind bei jeder Wegwahl gesperrt.
//
// 8.8.7-osm.207: Eine Verbindung reicht immer nur bis zum naechsten Hauptsignal. Fahrstrassen ueber Kennlichtsignale werden als
// Gegner nicht eigens gezaehlt, weil jeder Konflikt mit ihnen auch einer mit einem ihrer Abschnitte ist.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using ZusiCLIProject.Routegraph2.Modell;

namespace ZusiCLIProject.Routegraph2
{
  /// <summary>Alle Fahrwege von einem Start- zu einem Zielsignal, in Suchreihenfolge.</summary>
  public sealed class Verbindung
  {
    public Verbindung(IReadOnlyList<Fahrweg> wege) => Wege = wege;

    public IReadOnlyList<Fahrweg> Wege { get; }
    public Strecke.ElementInfo Start => Wege[0].Start;
    public Strecke.ElementInfo Ziel => Wege[0].Ziel;
    public int Typ => Wege[0].Typ;
    public string Name => Wege[0].Name;
  }

  //---------------------------------------------------------------------
  /// <summary>Verbindung, von der ein Fahrweg mindestens einen Weg sperrt.</summary>
  public sealed class Ausschluss
  {
    /// <summary>Je Weg der Verbindung der Grund der Sperrung, null = frei.</summary>
    private readonly Konflikt?[] m_konflikte;

    internal Ausschluss(Verbindung verbindung, Konflikt?[] konflikte)
    {
      Verbindung = verbindung;
      m_konflikte = konflikte;
    }

    public Verbindung Verbindung { get; }
    /// <summary>Kein Weg der Verbindung ist mehr frei.</summary>
    public bool Gesperrt => Array.TrueForAll(m_konflikte, k => k != null);
    public Konflikt? KonfliktMit(Fahrweg weg) => m_konflikte[weg.Nummer - 1];
  }

  /// <summary>Grund, warum zwei Fahrwege nicht gleichzeitig eingestellt werden koennen.</summary>
  public sealed record Konflikt(bool Register, string Text);

  public sealed class AusschlussErgebnis
  {
    /// <summary>Je Fahrweg des Startsignals die ganz oder teilweise gesperrten Verbindungen.</summary>
    public Dictionary<Fahrweg, IReadOnlyList<Ausschluss>> JeFahrweg { get; } = new();
    public int AnzahlVerbindungen { get; internal set; }
    public bool Unvollstaendig { get; internal set; }
  }

  //---------------------------------------------------------------------
  /// <summary>Berechnet Ausschluesse und merkt sich die Fahrwege je Modul. Laeuft im Hintergrund, immer nur eine Berechnung zugleich.</summary>
  public sealed class AusschlussRechner
  {
    private const int RefRegister = 2;
    private const int ErRegisterVerknuepfen = 34;
    private const double MaxHoehenunterschied = 2.0; // m, darueber ist eine Kreuzung ein Ueberwerfungsbauwerk

    private readonly Streckennetz m_netz;
    private readonly object m_sperre = new();
    private readonly Dictionary<(Strecke, int), ModulIndex> m_index = new();
    private readonly Dictionary<Strecke, List<Strecke>> m_nachbarn = new();
    private readonly Dictionary<Strecke, Dictionary<Strecke.Element, List<Strecke.Element>>> m_kreuzungen = new();

    public AusschlussRechner(Streckennetz netz) => m_netz = netz;

    /// <summary>Fahrwege eines Moduls (Startsignal dort) mit Suchtabellen nach allem, was zwei Wege feindlich macht.</summary>
    private sealed class ModulIndex
    {
      public readonly List<Verbindung> Verbindungen = new();
      public readonly List<(int Verbindung, int Weg)> Wege = new();
      public readonly Dictionary<Strecke.Element, List<int>> JeElement = new();
      public readonly Dictionary<(Strecke, int), List<int>> JeRegister = new();
      public readonly Dictionary<Strecke.ElementInfo, List<(int Weg, int Lage)>> JeWeiche = new();
      public bool Unvollstaendig;
    }

    /// <summary>Ausschluesse aller Fahrwege eines Startsignals gegenueber den Verbindungen der angegebenen Typen.</summary>
    /// <exception cref="OperationCanceledException"/>
    public AusschlussErgebnis Berechne(FahrwegErgebnis wege, int gegenTypen, CancellationToken abbruch)
    {
      lock (m_sperre)
      {
        var ergebnis = new AusschlussErgebnis();
        var indizes = (from strecke in Umgebung(wege, abbruch)
                       from typ in BedingungsVerwaltung.Typen(gegenTypen)
                       select Index(strecke, typ, abbruch)).ToList();
        ergebnis.AnzahlVerbindungen = indizes.Sum(i => i.Verbindungen.Count);
        ergebnis.Unvollstaendig = wege.Unvollstaendig || indizes.Any(i => i.Unvollstaendig);
        foreach (var weg in wege.Fahrwege)
        {
          abbruch.ThrowIfCancellationRequested();
          ergebnis.JeFahrweg[weg] = indizes.SelectMany(i => Gegen(weg, i)).ToList();
        }
        return ergebnis;
      }
    }

    //-------------------------------------------------------------------
    // Module, aus denen ein feindlicher Fahrweg kommen kann: die befahrenen und zwei Module weiter in jede Richtung
    private IEnumerable<Strecke> Umgebung(FahrwegErgebnis wege, CancellationToken abbruch)
    {
      var result = new HashSet<Strecke>();
      foreach (var er in wege.Fahrwege.SelectMany(f => f.Pfad))
        if (er.ParentBuffer.Strecke is { } strecke)
          result.Add(strecke);
      for (int i = 0; i < 2; i++)
        foreach (var strecke in result.ToList())
        {
          abbruch.ThrowIfCancellationRequested();
          result.UnionWith(Nachbarn(strecke));
        }
      return result;
    }

    private List<Strecke> Nachbarn(Strecke strecke)
    {
      if (!m_nachbarn.TryGetValue(strecke, out var liste))
        m_nachbarn[strecke] = liste = strecke.Streckenelemente
          .SelectMany(e => e.BlueDirectionInfo.NachfolgerBuffer.Concat(e.GreenDirectionInfo.NachfolgerBuffer))
          .Select(n => n?.ParentBuffer.Strecke).OfType<Strecke>().Where(s => !ReferenceEquals(s, strecke)).Distinct().ToList();
      return liste;
    }

    private ModulIndex Index(Strecke strecke, int typ, CancellationToken abbruch)
    {
      if (m_index.TryGetValue((strecke, typ), out var index))
        return index;
      index = new ModulIndex();
      //foreach (var start in FahrwegSuche.Startsignale(strecke, typ)) // 8.8.7-osm.207
      foreach (var start in FahrwegSuche.Startsignale(strecke, typ).Union(KennlichtFahrstrassen.Zwischensignale(strecke, typ))) // 8.8.7-osm.207
      {
        var suche = FahrwegSuche.Suche(start, typ, () => abbruch.IsCancellationRequested);
        abbruch.ThrowIfCancellationRequested(); // abgebrochene Suche nicht merken
        index.Unvollstaendig |= suche.Unvollstaendig;
        foreach (var gruppe in suche.Fahrwege.GroupBy(f => f.Ziel))
        {
          var verbindung = new Verbindung(gruppe.ToList());
          index.Verbindungen.Add(verbindung);
          for (int i = 0; i < verbindung.Wege.Count; i++)
          {
            var weg = verbindung.Wege[i];
            int nr = index.Wege.Count;
            index.Wege.Add((index.Verbindungen.Count - 1, i));
            foreach (var er in weg.Pfad)
              Eintragen(index.JeElement, er.ParentBuffer, nr);
            foreach (var register in Register(weg))
              Eintragen(index.JeRegister, register, nr);
            foreach (var weiche in weg.Weichen)
              Eintragen(index.JeWeiche, weiche.Ort, (nr, weiche.Lage));
          }
        }
      }
      return m_index[(strecke, typ)] = index;
    }

    private static void Eintragen<K, V>(Dictionary<K, List<V>> tabelle, K schluessel, V wert) where K : notnull
    {
      if (!tabelle.TryGetValue(schluessel, out var liste))
        tabelle[schluessel] = liste = new List<V>();
      liste.Add(wert);
    }

    /// <summary>Register, die fahrstr_gen mit dem Fahrweg verknuepft (Modul und Registernummer).</summary>
    public HashSet<(Strecke Modul, int Nummer)> Register(Fahrweg weg)
    {
      var result = new HashSet<(Strecke, int)>();
      foreach (var er in weg.Pfad)
      {
        if (er.ParentBuffer.Strecke is not { } strecke)
          continue;
        if (er.Register != 0 && strecke.ReferenzAn(er, RefRegister) != null)
          result.Add((strecke, er.Register));
        if (er.Ereignisse == null)
          continue;
        foreach (var e in er.Ereignisse.Where(e => e.Er == ErRegisterVerknuepfen))
        {
          var modul = string.IsNullOrWhiteSpace(e.Beschr) ? strecke : m_netz.Get(e.Beschr.Trim().TrimStart('\\'));
          if (modul?.ReferenzNr((int)Math.Round(e.Wert)) is { Destination: { Register: not 0 } ort })
            result.Add((modul, ort.Register));
        }
      }
      return result;
    }

    //-------------------------------------------------------------------
    // feindliche Verbindungen aus einem Modul
    private IEnumerable<Ausschluss> Gegen(Fahrweg weg, ModulIndex index)
    {
      var konflikte = new Dictionary<int, Konflikt>(); // je Weg des Moduls; der erste Grund bleibt stehen
      foreach (var register in Register(weg))
        if (index.JeRegister.TryGetValue(register, out var liste))
          Merke(liste, new Konflikt(true, $"Register {register.Nummer}"));
      foreach (var er in weg.Pfad)
        if (index.JeElement.TryGetValue(er.ParentBuffer, out var liste))
          Merke(liste, new Konflikt(false, $"gemeinsames Gleis an Element {er.ParentBuffer.Nummer}"));
      foreach (var er in weg.Pfad)
        if (er.ParentBuffer.Strecke is { } strecke && Kreuzungen(strecke).TryGetValue(er.ParentBuffer, out var andere))
          foreach (var element in andere)
            if (index.JeElement.TryGetValue(element, out var liste))
              Merke(liste, new Konflikt(false, $"Kreuzung der Elemente {er.ParentBuffer.Nummer} und {element.Nummer}"));
      foreach (var weiche in weg.Weichen)
        if (index.JeWeiche.TryGetValue(weiche.Ort, out var liste))
          Merke(liste.Where(w => w.Lage != weiche.Lage).Select(w => w.Weg), new Konflikt(false, $"Weiche {weiche.Name} in anderer Lage"));

      // 8.8.7-osm.207: bei Kennlicht-Fahrstrassen zaehlt jedes Zwischensignal als Start und Ziel
      var starts = weg.Einzelwege.Select(t => t.Start).ToHashSet();
      var ziele = weg.Einzelwege.Select(t => t.Ziel).ToHashSet();
      return konflikte.GroupBy(k => index.Wege[k.Key].Verbindung).OrderBy(g => g.Key)
        //.Where(g => !ReferenceEquals(index.Verbindungen[g.Key].Start, weg.Start) && !ReferenceEquals(index.Verbindungen[g.Key].Ziel, weg.Ziel)) // 8.8.7-osm.207
        .Where(g => !starts.Contains(index.Verbindungen[g.Key].Start) && !ziele.Contains(index.Verbindungen[g.Key].Ziel)) // 8.8.7-osm.207
        .Select(g =>
        {
          var verbindung = index.Verbindungen[g.Key];
          var jeWeg = new Konflikt?[verbindung.Wege.Count];
          foreach (var (nr, konflikt) in g)
            jeWeg[index.Wege[nr].Weg] = konflikt;
          return new Ausschluss(verbindung, jeWeg);
        });

      void Merke(IEnumerable<int> nummern, Konflikt konflikt)
      {
        foreach (int nr in nummern)
          konflikte.TryAdd(nr, konflikt);
      }
    }

    //-------------------------------------------------------------------
    /// <summary>Elemente eines Moduls, die sich hoehengleich kreuzen, ohne miteinander verbunden zu sein.</summary>
    private Dictionary<Strecke.Element, List<Strecke.Element>> Kreuzungen(Strecke strecke)
    {
      if (m_kreuzungen.TryGetValue(strecke, out var result))
        return result;
      m_kreuzungen[strecke] = result = new Dictionary<Strecke.Element, List<Strecke.Element>>();
      const double Raster = 50; // m
      var felder = new Dictionary<(int, int), List<Strecke.Element>>();
      foreach (var e in strecke.Streckenelemente)
      {
        Location a = e.BlueLocation, b = e.GreenLocation;
        for (int x = Feld(Math.Min(a.X, b.X)); x <= Feld(Math.Max(a.X, b.X)); x++)
          for (int y = Feld(Math.Min(a.Y, b.Y)); y <= Feld(Math.Max(a.Y, b.Y)); y++)
            Eintragen(felder, (x, y), e);
      }
      foreach (var feld in felder.Values)
        for (int i = 0; i < feld.Count; i++)
          for (int j = i + 1; j < feld.Count; j++)
            if (KreuzenSich(feld[i], feld[j]) && !(result.TryGetValue(feld[i], out var schon) && schon.Contains(feld[j]))) // Paar in mehreren Feldern
            {
              Eintragen(result, feld[i], feld[j]);
              Eintragen(result, feld[j], feld[i]);
            }
      return result;

      static int Feld(double wert) => (int)Math.Floor(wert / Raster);
    }

    private static bool KreuzenSich(Strecke.Element e1, Strecke.Element e2)
    {
      const double Rand = 0.001; // Beruehrung am Elementende ist keine Kreuzung
      Location a = e1.BlueLocation, b = e1.GreenLocation, c = e2.BlueLocation, d = e2.GreenLocation;
      double rx = b.X - a.X, ry = b.Y - a.Y, sx = d.X - c.X, sy = d.Y - c.Y;
      double nenner = rx * sy - ry * sx;
      if (nenner == 0)
        return false;
      double t = ((c.X - a.X) * sy - (c.Y - a.Y) * sx) / nenner;
      double u = ((c.X - a.X) * ry - (c.Y - a.Y) * rx) / nenner;
      if (t < Rand || t > 1 - Rand || u < Rand || u > 1 - Rand)
        return false;
      double z1 = a.Z + t * (b.Z - a.Z), z2 = c.Z + u * (d.Z - c.Z);
      return Math.Abs(z1 - z2) <= MaxHoehenunterschied && !Verbunden(a, c) && !Verbunden(a, d) && !Verbunden(b, c) && !Verbunden(b, d);

      static bool Verbunden(Location p, Location q) => Math.Abs(p.X - q.X) < 0.05 && Math.Abs(p.Y - q.Y) < 0.05;
    }
  }
}
