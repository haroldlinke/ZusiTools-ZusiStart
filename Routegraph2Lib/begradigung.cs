// begradigung.cs - Version: 8.8.6-osm.157 (2026-12-16) - Bahnhofsbereiche (Einfahr- bis Ausfahrsignal, Gleiszahl) fuer die Bahnhofskaesten
// begradigung.cs - Version: 8.8.6-osm.156 (2026-12-16) - Spurplan aus der Topologie (Abschnitte Weiche zu Weiche, Spuren nach Ueberlappung), grosse Bahnhoefe als Rechteck, UTM der Signale
// begradigung.cs - Version: 8.8.6-osm.155 (2026-12-16) - Spurplan: geglaettete Achse mit Bogenausgleich, Wegelemente mit seitlichem Abstand (ProjiziereGeglaettet)
// begradigung.cs - Version: 8.8.6-osm.154 (2026-12-16) - Abzweig mit Richtung entlang des Weges (fuer den Stummel im Gleisbild)
// begradigung.cs - Version: 8.8.6-osm.153 (2026-12-16) - alle Signale eines Fahrplaneintrags als Alternativen (keine Luecken mehr bei Gleis 2/3), Treffer und Streckenkm je Anker
// begradigung.cs - Version: 8.8.6-osm.151 (2026-12-16) - neu: Weg eines Zuges durch das Streckennetz bestimmen und die Gleise daneben "begradigen" (Lage entlang des Weges und seitlicher Abstand) fuer das Gleisbild-Band im Bildfahrplan
//
// Stufe 1: Weg = kuerzeste Verbindung im Elementgraphen von Fahrplansignal zu Fahrplansignal (in Fahrtrichtung).
// Stufe 2: jedes Gleiselement in der Naehe wird auf den Weg projiziert: S = Lage entlang des Weges (m), D = seitlicher Abstand (m, links positiv).
//          Elemente mit einem Ende nah und einem Ende weit weg sind Abzweige (spaeter als kurzer Stummel gezeichnet).
using System;
using System.Collections.Generic;
using System.Linq;
using ZusiCLIProject.Routegraph2.Modell;

namespace ZusiCLIProject.Routegraph2
{
  /// <summary>Fahrplansignal des Zuges (Betriebsstelle + Signal) und seine Lage auf dem Weg. // 8.8.6-osm.151</summary>
  public class BegradigungAnker // 8.8.6-osm.151
  {
    public string Betriebsstelle { get; set; } = ""; // 8.8.6-osm.151
    public string Signal { get; set; } = ""; // 8.8.6-osm.151
    /// <summary>Signal im Streckennetz gefunden. // 8.8.6-osm.151</summary>
    public bool Gefunden { get; set; } // 8.8.6-osm.151
    /// <summary>Lage auf dem Weg (m); NaN = nicht auf dem Weg. // 8.8.6-osm.151</summary>
    public double S { get; set; } = double.NaN; // 8.8.6-osm.151
    /// <summary>Signal, an dem der Weg vorbeifuehrt (bei mehreren Signalen eines Eintrags). // 8.8.6-osm.153</summary>
    public string Treffer { get; set; } = ""; // 8.8.6-osm.153
    /// <summary>Streckenkilometer des Signalelements. // 8.8.6-osm.153</summary>
    public double Km { get; set; } = double.NaN; // 8.8.6-osm.153
    /// <summary>Lage des Signals in UTM (km) fuer den Routegraph. // 8.8.6-osm.156</summary>
    public double WeKm { get; set; } = double.NaN; // 8.8.6-osm.156
    public double NsKm { get; set; } = double.NaN; // 8.8.6-osm.156
    public int Zone { get; set; } // 8.8.6-osm.156
  }

  public enum BegradigtArt { Weg, Nah } // 8.8.6-osm.151

  /// <summary>Gleiselement in begradigten Koordinaten (S entlang des Weges, D seitlich, beides in m). // 8.8.6-osm.151</summary>
  public class BegradigtesElement // 8.8.6-osm.151
  {
    public Strecke.Element Element { get; set; } = null!; // 8.8.6-osm.151
    public BegradigtArt Art { get; set; } // 8.8.6-osm.151
    public double S1 { get; set; } // Ende g // 8.8.6-osm.151
    public double D1 { get; set; } // 8.8.6-osm.151
    public double S2 { get; set; } // Ende b // 8.8.6-osm.151
    public double D2 { get; set; } // 8.8.6-osm.151
  }

  /// <summary>Abzweig: hier verlaesst ein Gleis den Bereich neben dem Weg. // 8.8.6-osm.151</summary>
  public class BegradigterAbzweig // 8.8.6-osm.151
  {
    public double S { get; set; } // Lage entlang des Weges (m) // 8.8.6-osm.151
    public double D { get; set; } // seitlicher Abstand am nahen Ende (m) // 8.8.6-osm.151
    public int Seite { get; set; } // +1 = links, -1 = rechts (Richtung des fernen Endes) // 8.8.6-osm.151
    public int Richtung { get; set; } = 1; // +1 = fernes Ende in Wegrichtung, -1 = entgegen // 8.8.6-osm.154
  }

  /// <summary>Gleisabschnitt von Weiche zu Weiche (bzw. Gleisende / Rand des Bereichs) fuer den Spurplan. // 8.8.6-osm.156</summary>
  public class GleisAbschnitt // 8.8.6-osm.156
  {
    public int Nr { get; set; } // 8.8.6-osm.156
    public List<BegradigtesElement> Elemente { get; } = new(); // 8.8.6-osm.156
    public double S0 { get; set; } // 8.8.6-osm.156
    public double S1 { get; set; } // 8.8.6-osm.156
    /// <summary>mittlerer seitlicher Abstand (m), nur fuer die Reihenfolge links/rechts. // 8.8.6-osm.156</summary>
    public double D { get; set; } // 8.8.6-osm.156
    public bool Weg { get; set; } // 8.8.6-osm.156
    /// <summary>kurzes Stueck zwischen zwei Weichen (Gleisverbindung): keine eigene Spur, wird als Schraege gezeichnet. // 8.8.6-osm.156</summary>
    public bool Verbindung { get; set; } // 8.8.6-osm.156
    /// <summary>Spur im Spurplan (0 = ganz rechts); -1 = keine (nur im Bahnhofsrechteck oder Verbindung). // 8.8.6-osm.156</summary>
    public int Spur { get; set; } = -1; // 8.8.6-osm.156
    /// <summary>Teile ausserhalb der Bahnhofsrechtecke (Lage entlang des Weges von/bis). // 8.8.6-osm.156</summary>
    public List<(double Von, double Bis)> Sichtbar { get; } = new(); // 8.8.6-osm.156
    /// <summary>Lage der beiden Enden und ob dort ein Gleis den Bereich verlaesst. // 8.8.6-osm.156</summary>
    public double SEndeA { get; set; } // 8.8.6-osm.156
    public double SEndeB { get; set; } // 8.8.6-osm.156
    public bool VerlaesstA { get; set; } // 8.8.6-osm.156
    public bool VerlaesstB { get; set; } // 8.8.6-osm.156
    public List<int> NachbarnA { get; } = new(); // 8.8.6-osm.156
    public List<int> NachbarnB { get; } = new(); // 8.8.6-osm.156
  }

  /// <summary>Weiche: zwei Abschnitte stossen bei S aneinander. // 8.8.6-osm.156</summary>
  public class GleisVerbindung // 8.8.6-osm.156
  {
    public int A { get; set; } // 8.8.6-osm.156
    public int B { get; set; } // 8.8.6-osm.156
    public double S { get; set; } // 8.8.6-osm.156
  }

  /// <summary>grosser Bahnhof: im Spurplan nur als Rechteck. // 8.8.6-osm.156</summary>
  public class BegradigterBahnhof // 8.8.6-osm.156
  {
    public string Name { get; set; } = ""; // 8.8.6-osm.156
    public double S0 { get; set; } // 8.8.6-osm.156
    public double S1 { get; set; } // 8.8.6-osm.156
    public int Gleise { get; set; } // 8.8.6-osm.156
    public double WeKm { get; set; } // 8.8.6-osm.156
    public double NsKm { get; set; } // 8.8.6-osm.156
    public int Zone { get; set; } // 8.8.6-osm.156
  }

  public class BegradigterWeg // 8.8.6-osm.151
  {
    /// <summary>Elemente des Weges in Fahrtrichtung. // 8.8.6-osm.151</summary>
    public List<Strecke.ElementInfo> Weg { get; } = new(); // 8.8.6-osm.151
    /// <summary>Lage (m) am Ende jedes Wegelements. // 8.8.6-osm.151</summary>
    public List<double> WegS { get; } = new(); // 8.8.6-osm.151
    /// <summary>Indizes in Weg, an denen nach einer Luecke (kein Weg gefunden) ein neues Teilstueck beginnt. // 8.8.6-osm.151</summary>
    public List<int> Luecken { get; } = new(); // 8.8.6-osm.151
    public List<BegradigungAnker> Anker { get; } = new(); // 8.8.6-osm.151
    public List<BegradigtesElement> Elemente { get; } = new(); // 8.8.6-osm.151
    public List<BegradigterAbzweig> Abzweige { get; } = new(); // 8.8.6-osm.151
    public List<string> Meldungen { get; } = new(); // 8.8.6-osm.151
    public double Laenge => WegS.Count > 0 ? WegS[WegS.Count - 1] : 0; // 8.8.6-osm.151
    public long MsWeg { get; set; } // 8.8.6-osm.151
    public long MsProjektion { get; set; } // 8.8.6-osm.151
    public List<GleisAbschnitt> Abschnitte { get; } = new(); // 8.8.6-osm.156
    public List<GleisVerbindung> Verbindungen { get; } = new(); // 8.8.6-osm.156
    public List<BegradigterBahnhof> Bahnhoefe { get; } = new(); // 8.8.6-osm.156
    public int SpurAnzahl { get; set; } // 8.8.6-osm.156
    public long MsSpurplan { get; set; } // 8.8.6-osm.156
  }

  public static class Begradigung // 8.8.6-osm.151
  {
    private const double MaxSuche = 100000; // m: weiter wird zwischen zwei Fahrplansignalen nicht gesucht // 8.8.6-osm.151
    private const double Zelle = 100; // m: Rastergroesse fuer die Suche des naechsten Wegstuecks // 8.8.6-osm.151

    // Koordinaten im Netz (m): Modul-Koordinaten + UTM-Bezugspunkt des Moduls (km) // 8.8.6-osm.151
    private static (double X, double Y) Global(Strecke.Element e, Location l) // 8.8.6-osm.151
    {
      var u = e.Strecke?.UTMPoint; // 8.8.6-osm.151
      return (l.X + 1000.0 * (u?.WE ?? 0), l.Y + 1000.0 * (u?.NS ?? 0)); // 8.8.6-osm.151
    }

    private static (double X, double Y) Anfang(Strecke.ElementInfo ei) => Global(ei.ParentBuffer, ei.GegenrichtungBuffer.Endpunkt); // 8.8.6-osm.151
    private static (double X, double Y) Ende(Strecke.ElementInfo ei) => Global(ei.ParentBuffer, ei.Endpunkt); // 8.8.6-osm.151

    private static double Laenge(Strecke.Element e) // 8.8.6-osm.151
    {
      double dx = e.BlueLocation.X - e.GreenLocation.X, dy = e.BlueLocation.Y - e.GreenLocation.Y, dz = e.BlueLocation.Z - e.GreenLocation.Z; // 8.8.6-osm.151
      return Math.Sqrt(dx * dx + dy * dy + dz * dz); // 8.8.6-osm.151
    }

    private static string Schluessel(string betriebsstelle, string signal) => (betriebsstelle ?? "").Trim() + "|" + (signal ?? "").Trim(); // 8.8.6-osm.151

    /// <summary>Weg des Zuges bestimmen und die Gleise im Abstand bis <paramref name="seitlich"/> m projizieren. // 8.8.6-osm.151</summary>
    /// <param name="anker">Fahrplansignale des Zuges in Fahrplanreihenfolge (Betriebsstelle, Signal)</param>
    public static BegradigterWeg Ermittle(Streckennetz netz, IEnumerable<(string Betriebsstelle, string Signal)> anker, double seitlich = 30) // 8.8.6-osm.151
      => Ermittle(netz, anker.Select(a => (IReadOnlyList<(string Betriebsstelle, string Signal)>)new[] { a }), seitlich); // jedes Signal ein eigener Anker // 8.8.6-osm.153

    /// <summary>Wie oben, aber je Fahrplaneintrag alle Signale als Alternativen (der Zug faehrt an einem davon vorbei). // 8.8.6-osm.153</summary>
    public static BegradigterWeg Ermittle(Streckennetz netz, IEnumerable<IReadOnlyList<(string Betriebsstelle, string Signal)>> anker, double seitlich = 30) // 8.8.6-osm.153
    {
      var ergebnis = new BegradigterWeg(); // 8.8.6-osm.151
      var sw = System.Diagnostics.Stopwatch.StartNew(); // 8.8.6-osm.151

      // Signale im Netz: Betriebsstelle|Signal -> Elementrichtungen mit diesem Signal // 8.8.6-osm.151
      var signale = new Dictionary<string, List<Strecke.ElementInfo>>(StringComparer.OrdinalIgnoreCase); // 8.8.6-osm.151
      foreach (var kv in netz) // 8.8.6-osm.151
        foreach (var e in kv.Value.Streckenelemente) // 8.8.6-osm.151
          foreach (var ei in new[] { e.BlueDirectionInfo, e.GreenDirectionInfo }) // 8.8.6-osm.151
            foreach (var sig in ei.Signale) // 8.8.6-osm.151
            {
              string k = Schluessel(sig.NameBetriebsstelle, sig.Signalname); // 8.8.6-osm.151
              if (!signale.TryGetValue(k, out var l)) // 8.8.6-osm.151
                signale[k] = l = new List<Strecke.ElementInfo>(); // 8.8.6-osm.151
              if (!l.Contains(ei)) // 8.8.6-osm.151
                l.Add(ei); // 8.8.6-osm.151
            }

      //// 1. Weg von Anker zu Anker // 8.8.6-osm.151 // 8.8.6-osm.153
      //List<Strecke.ElementInfo>? letzte = null; // Elementrichtungen des letzten gefundenen Ankers // 8.8.6-osm.151 // 8.8.6-osm.153
      //BegradigungAnker? letzterAnker = null; // 8.8.6-osm.151 // 8.8.6-osm.153
      //foreach (var (bst, sig) in anker) // 8.8.6-osm.151 // 8.8.6-osm.153
      //{ // 8.8.6-osm.153
      //if (string.IsNullOrWhiteSpace(sig)) // 8.8.6-osm.151 // 8.8.6-osm.153
      //continue; // 8.8.6-osm.151 // 8.8.6-osm.153
      //var a = new BegradigungAnker { Betriebsstelle = bst ?? "", Signal = sig }; // 8.8.6-osm.151 // 8.8.6-osm.153
      //if (ergebnis.Anker.Count > 0 && Schluessel(ergebnis.Anker[^1].Betriebsstelle, ergebnis.Anker[^1].Signal) == Schluessel(a.Betriebsstelle, a.Signal)) // 8.8.6-osm.151 // 8.8.6-osm.153
      //continue; // gleiches Signal zweimal hintereinander // 8.8.6-osm.151 // 8.8.6-osm.153
      //ergebnis.Anker.Add(a); // 8.8.6-osm.151 // 8.8.6-osm.153
      //if (!signale.TryGetValue(Schluessel(a.Betriebsstelle, a.Signal), out var ziele)) // 8.8.6-osm.151 // 8.8.6-osm.153
      //{ // 8.8.6-osm.153
      //ergebnis.Meldungen.Add($"Signal {a.Betriebsstelle} {a.Signal} nicht im Streckennetz"); // 8.8.6-osm.151 // 8.8.6-osm.153
      //continue; // 8.8.6-osm.151 // 8.8.6-osm.153
      //} // 8.8.6-osm.153
      //a.Gefunden = true; // 8.8.6-osm.151 // 8.8.6-osm.153
      //if (letzte == null) // erster Anker: Weg beginnt hier // 8.8.6-osm.151 // 8.8.6-osm.153
      //{ // 8.8.6-osm.153
      //FuegeAn(ergebnis, new List<Strecke.ElementInfo> { ziele[0] }, false); // 8.8.6-osm.151 // 8.8.6-osm.153
      //a.S = ergebnis.Laenge; // 8.8.6-osm.151 // 8.8.6-osm.153
      //letzte = new List<Strecke.ElementInfo> { ziele[0] }; // 8.8.6-osm.151 // 8.8.6-osm.153
      //letzterAnker = a; // 8.8.6-osm.151 // 8.8.6-osm.153
      //continue; // 8.8.6-osm.151 // 8.8.6-osm.153
      //} // 8.8.6-osm.153
      //var pfad = SuchePfad(letzte, ziele); // 8.8.6-osm.151 // 8.8.6-osm.153
      //if (pfad == null) // 8.8.6-osm.151 // 8.8.6-osm.153
      //{ // 8.8.6-osm.153
      //ergebnis.Meldungen.Add($"kein Weg von {letzterAnker?.Betriebsstelle} {letzterAnker?.Signal} nach {a.Betriebsstelle} {a.Signal} (Richtungswechsel?), neues Teilstueck"); // 8.8.6-osm.151 // 8.8.6-osm.153
      //FuegeAn(ergebnis, new List<Strecke.ElementInfo> { ziele[0] }, true); // 8.8.6-osm.151 // 8.8.6-osm.153
      //letzte = new List<Strecke.ElementInfo> { ziele[0] }; // 8.8.6-osm.151 // 8.8.6-osm.153
      //} // 8.8.6-osm.153
      //else // 8.8.6-osm.151 // 8.8.6-osm.153
      //{ // 8.8.6-osm.153
      //FuegeAn(ergebnis, pfad, false); // 8.8.6-osm.151 // 8.8.6-osm.153
      //letzte = new List<Strecke.ElementInfo> { pfad[^1] }; // 8.8.6-osm.151 // 8.8.6-osm.153
      //} // 8.8.6-osm.153
      //a.S = ergebnis.Laenge; // 8.8.6-osm.151 // 8.8.6-osm.153
      //letzterAnker = a; // 8.8.6-osm.151 // 8.8.6-osm.153
      //} // 8.8.6-osm.153
      // 1. Weg von Anker zu Anker; ein Anker = alle Signale eines Fahrplaneintrags (Alternativen, z. B. Gleis 2 oder 3) // 8.8.6-osm.153
      List<Strecke.ElementInfo>? letzte = null; // Kandidaten des letzten gefundenen Ankers // 8.8.6-osm.153
      BegradigungAnker? letzterAnker = null; // 8.8.6-osm.153
      BegradigungAnker? offenerAnker = null; // Anker am Anfang eines Teilstuecks, Lage folgt mit dem naechsten Pfad // 8.8.6-osm.153
      bool neuesStueck = false; // 8.8.6-osm.153
      var signalVon = new Dictionary<Strecke.ElementInfo, string>(); // Kandidat -> Signalname // 8.8.6-osm.153
      foreach (var gruppe in anker) // 8.8.6-osm.153
      {
        var sigs = gruppe.Where(g => !string.IsNullOrWhiteSpace(g.Signal)).ToList(); // 8.8.6-osm.153
        if (sigs.Count == 0) // 8.8.6-osm.153
          continue; // 8.8.6-osm.153
        var a = new BegradigungAnker { Betriebsstelle = sigs[0].Betriebsstelle ?? "", Signal = string.Join("/", sigs.Select(g => g.Signal.Trim())) }; // 8.8.6-osm.153
        if (ergebnis.Anker.Count > 0 && ergebnis.Anker[^1].Betriebsstelle == a.Betriebsstelle && ergebnis.Anker[^1].Signal == a.Signal) // 8.8.6-osm.153
          continue; // gleicher Eintrag zweimal hintereinander // 8.8.6-osm.153
        ergebnis.Anker.Add(a); // 8.8.6-osm.153
        var ziele = new List<Strecke.ElementInfo>(); // 8.8.6-osm.153
        foreach (var (bst, sig) in sigs) // 8.8.6-osm.153
          if (signale.TryGetValue(Schluessel(bst, sig), out var l)) // 8.8.6-osm.153
            foreach (var ei in l) // 8.8.6-osm.153
            {
              ziele.Add(ei); // 8.8.6-osm.153
              signalVon[ei] = sig.Trim(); // 8.8.6-osm.153
            }
        if (ziele.Count == 0) // 8.8.6-osm.153
        {
          ergebnis.Meldungen.Add($"Signal {a.Betriebsstelle} {a.Signal} nicht im Streckennetz"); // 8.8.6-osm.153
          continue; // 8.8.6-osm.153
        }
        a.Gefunden = true; // 8.8.6-osm.153
        if (letzte == null) // erster Anker: Weg beginnt hier // 8.8.6-osm.153
        {
          letzte = ziele; // 8.8.6-osm.153
          offenerAnker = letzterAnker = a; // 8.8.6-osm.153
          continue; // 8.8.6-osm.153
        }
        var pfad = SuchePfad(letzte, ziele); // 8.8.6-osm.153
        if (pfad == null) // 8.8.6-osm.153
        {
          ergebnis.Meldungen.Add($"kein Weg von {letzterAnker?.Betriebsstelle} {letzterAnker?.Signal} nach {a.Betriebsstelle} {a.Signal} (Richtungswechsel?), neues Teilstueck"); // 8.8.6-osm.153
          letzte = ziele; // 8.8.6-osm.153
          offenerAnker = letzterAnker = a; // 8.8.6-osm.153
          neuesStueck = ergebnis.Weg.Count > 0; // 8.8.6-osm.153
          continue; // 8.8.6-osm.153
        }
        int vorher = ergebnis.Weg.Count; // 8.8.6-osm.153
        bool fortsetzung = !neuesStueck && vorher > 0 && ReferenceEquals(ergebnis.Weg[^1], pfad[0]); // 8.8.6-osm.153
        FuegeAn(ergebnis, pfad, neuesStueck); // 8.8.6-osm.153
        neuesStueck = false; // 8.8.6-osm.153
        if (offenerAnker != null) // 8.8.6-osm.153
        {
          int idx = fortsetzung ? vorher - 1 : vorher; // 8.8.6-osm.153
          offenerAnker.S = ergebnis.WegS[idx]; // 8.8.6-osm.153
          offenerAnker.Treffer = signalVon.TryGetValue(pfad[0], out var t0) ? t0 : ""; // 8.8.6-osm.153
          offenerAnker.Km = pfad[0].Km; // 8.8.6-osm.153
          SetzeUtm(offenerAnker, pfad[0]); // 8.8.6-osm.156
          offenerAnker = null; // 8.8.6-osm.153
        }
        a.S = ergebnis.Laenge; // 8.8.6-osm.153
        a.Treffer = signalVon.TryGetValue(pfad[^1], out var t1) ? t1 : ""; // 8.8.6-osm.153
        a.Km = pfad[^1].Km; // 8.8.6-osm.153
        SetzeUtm(a, pfad[^1]); // 8.8.6-osm.156
        letzte = new List<Strecke.ElementInfo> { pfad[^1] }; // 8.8.6-osm.153
        letzterAnker = a; // 8.8.6-osm.153
      }
      ergebnis.MsWeg = sw.ElapsedMilliseconds; // 8.8.6-osm.151
      if (ergebnis.Weg.Count < 2) // 8.8.6-osm.151
        return ergebnis; // 8.8.6-osm.151

      // 2. Projektion der Gleise neben dem Weg // 8.8.6-osm.151
      sw.Restart(); // 8.8.6-osm.151
      //Projiziere(netz, ergebnis, seitlich); // 8.8.6-osm.151 // 8.8.6-osm.155
      ProjiziereGeglaettet(netz, ergebnis, seitlich); // Spurplan: geglaettete Achse, Bogenausgleich // 8.8.6-osm.155
      ergebnis.MsProjektion = sw.ElapsedMilliseconds; // 8.8.6-osm.151
      return ergebnis; // 8.8.6-osm.151
    }

    // Pfad an den Weg anhaengen (das erste Element entfaellt, wenn es das letzte des Weges ist) // 8.8.6-osm.151
    private static void FuegeAn(BegradigterWeg w, List<Strecke.ElementInfo> pfad, bool luecke) // 8.8.6-osm.151
    {
      int start = w.Weg.Count > 0 && !luecke && ReferenceEquals(w.Weg[^1], pfad[0]) ? 1 : 0; // 8.8.6-osm.151
      if (luecke) // 8.8.6-osm.151
        w.Luecken.Add(w.Weg.Count); // 8.8.6-osm.151
      double s = w.Laenge; // 8.8.6-osm.151
      for (int i = start; i < pfad.Count; i++) // 8.8.6-osm.151
      {
        s += Laenge(pfad[i].ParentBuffer); // 8.8.6-osm.151
        w.Weg.Add(pfad[i]); // 8.8.6-osm.151
        w.WegS.Add(s); // 8.8.6-osm.151
      }
    }

    // kuerzeste Verbindung (Dijkstra) in Fahrtrichtung von einem der Startelemente zu einem der Zielelemente, beide eingeschlossen // 8.8.6-osm.151
    private static List<Strecke.ElementInfo>? SuchePfad(List<Strecke.ElementInfo> starts, List<Strecke.ElementInfo> ziele) // 8.8.6-osm.151
    {
      var zielMenge = new HashSet<Strecke.ElementInfo>(ziele); // 8.8.6-osm.151
      var dist = new Dictionary<Strecke.ElementInfo, double>(); // 8.8.6-osm.151
      var vorher = new Dictionary<Strecke.ElementInfo, Strecke.ElementInfo?>(); // 8.8.6-osm.151
      var offen = new PriorityQueue<Strecke.ElementInfo, double>(); // 8.8.6-osm.151
      foreach (var s in starts) // 8.8.6-osm.151
      {
        dist[s] = 0; // 8.8.6-osm.151
        vorher[s] = null; // 8.8.6-osm.151
        offen.Enqueue(s, 0); // 8.8.6-osm.151
      }
      Strecke.ElementInfo? gefunden = null; // 8.8.6-osm.151
      while (offen.TryDequeue(out var ei, out double d)) // 8.8.6-osm.151
      {
        if (d > dist[ei]) // veralteter Eintrag // 8.8.6-osm.151
          continue; // 8.8.6-osm.151
        if (zielMenge.Contains(ei)) // 8.8.6-osm.151
        {
          gefunden = ei; // 8.8.6-osm.151
          break; // 8.8.6-osm.151
        }
        if (d > MaxSuche) // 8.8.6-osm.151
          break; // 8.8.6-osm.151
        foreach (var n in ei.NachfolgerBuffer) // 8.8.6-osm.151
        {
          if (n == null) // 8.8.6-osm.151
            continue; // 8.8.6-osm.151
          double nd = d + Laenge(n.ParentBuffer); // 8.8.6-osm.151
          if (dist.TryGetValue(n, out double alt) && alt <= nd) // 8.8.6-osm.151
            continue; // 8.8.6-osm.151
          dist[n] = nd; // 8.8.6-osm.151
          vorher[n] = ei; // 8.8.6-osm.151
          offen.Enqueue(n, nd); // 8.8.6-osm.151
        }
      }
      if (gefunden == null) // 8.8.6-osm.151
        return null; // 8.8.6-osm.151
      var pfad = new List<Strecke.ElementInfo>(); // 8.8.6-osm.151
      for (var p = gefunden; p != null; p = vorher[p]) // 8.8.6-osm.151
        pfad.Add(p); // 8.8.6-osm.151
      pfad.Reverse(); // 8.8.6-osm.151
      return pfad; // 8.8.6-osm.151
    }

    // ein Stueck des Weges als Strecke in Netzkoordinaten // 8.8.6-osm.151
    private readonly struct WegStueck // 8.8.6-osm.151
    {
      public readonly double AX, AY, BX, BY, S0, L; // L = Elementlaenge (wie in WegS) // 8.8.6-osm.151
      public WegStueck(double ax, double ay, double bx, double by, double s0, double l) { AX = ax; AY = ay; BX = bx; BY = by; S0 = s0; L = l; } // 8.8.6-osm.151
    }

    private static void Projiziere(Streckennetz netz, BegradigterWeg w, double seitlich) // 8.8.6-osm.151
    {
      // Wegstuecke in ein Raster eintragen (mit Rand "seitlich") // 8.8.6-osm.151
      var stuecke = new List<WegStueck>(); // 8.8.6-osm.151
      var raster = new Dictionary<(long, long), List<int>>(); // 8.8.6-osm.151
      double minX = double.MaxValue, minY = double.MaxValue, maxX = double.MinValue, maxY = double.MinValue; // 8.8.6-osm.151
      var wegElemente = new Dictionary<Strecke.Element, int>(); // 8.8.6-osm.151
      for (int i = 0; i < w.Weg.Count; i++) // 8.8.6-osm.151
      {
        var ei = w.Weg[i]; // 8.8.6-osm.151
        wegElemente.TryAdd(ei.ParentBuffer, i); // 8.8.6-osm.151
        var (ax, ay) = Anfang(ei); // 8.8.6-osm.151
        var (bx, by) = Ende(ei); // 8.8.6-osm.151
        double l = Laenge(ei.ParentBuffer); // 8.8.6-osm.151
        double s0 = w.WegS[i] - l; // 8.8.6-osm.151
        int idx = stuecke.Count; // 8.8.6-osm.151
        stuecke.Add(new WegStueck(ax, ay, bx, by, s0, l)); // 8.8.6-osm.151
        for (long cx = Zellnr(Math.Min(ax, bx) - seitlich); cx <= Zellnr(Math.Max(ax, bx) + seitlich); cx++) // 8.8.6-osm.151
          for (long cy = Zellnr(Math.Min(ay, by) - seitlich); cy <= Zellnr(Math.Max(ay, by) + seitlich); cy++) // 8.8.6-osm.151
          {
            if (!raster.TryGetValue((cx, cy), out var liste)) // 8.8.6-osm.151
              raster[(cx, cy)] = liste = new List<int>(); // 8.8.6-osm.151
            liste.Add(idx); // 8.8.6-osm.151
          }
        minX = Math.Min(minX, Math.Min(ax, bx)); maxX = Math.Max(maxX, Math.Max(ax, bx)); // 8.8.6-osm.151
        minY = Math.Min(minY, Math.Min(ay, by)); maxY = Math.Max(maxY, Math.Max(ay, by)); // 8.8.6-osm.151
      }

      // naechstes Wegstueck zu einem Punkt: (S, D, Stueck) oder null, wenn weiter als "seitlich" // 8.8.6-osm.151
      (double S, double D, int K)? Naechstes(double px, double py) // 8.8.6-osm.151
      {
        if (!raster.TryGetValue((Zellnr(px), Zellnr(py)), out var kand)) // 8.8.6-osm.151
          return null; // 8.8.6-osm.151
        double best = double.MaxValue; // 8.8.6-osm.151
        (double S, double D, int K)? res = null; // 8.8.6-osm.151
        foreach (int k in kand) // 8.8.6-osm.151
        {
          var st = stuecke[k]; // 8.8.6-osm.151
          double vx = st.BX - st.AX, vy = st.BY - st.AY; // 8.8.6-osm.151
          double l2 = vx * vx + vy * vy; // 8.8.6-osm.151
          double t = l2 > 0 ? ((px - st.AX) * vx + (py - st.AY) * vy) / l2 : 0; // 8.8.6-osm.151
          t = Math.Max(0, Math.Min(1, t)); // 8.8.6-osm.151
          double qx = st.AX + t * vx, qy = st.AY + t * vy; // 8.8.6-osm.151
          double abst = Math.Sqrt((px - qx) * (px - qx) + (py - qy) * (py - qy)); // 8.8.6-osm.151
          if (abst >= best || abst > seitlich) // 8.8.6-osm.151
            continue; // 8.8.6-osm.151
          best = abst; // 8.8.6-osm.151
          double kreuz = vx * (py - st.AY) - vy * (px - st.AX); // > 0: links vom Weg // 8.8.6-osm.151
          res = (st.S0 + t * st.L, kreuz >= 0 ? abst : -abst, k); // 8.8.6-osm.151
        }
        return res; // 8.8.6-osm.151
      }

      foreach (var kv in netz) // 8.8.6-osm.151
        foreach (var e in kv.Value.Streckenelemente) // 8.8.6-osm.151
        {
          if (wegElemente.TryGetValue(e, out int wi)) // 8.8.6-osm.151
          {
            var ei = w.Weg[wi]; // 8.8.6-osm.151
            double s1 = w.WegS[wi], s0 = s1 - Laenge(e); // 8.8.6-osm.151
            bool norm = ei.IstNorm; // in Normrichtung: g = Anfang, b = Ende // 8.8.6-osm.151
            w.Elemente.Add(new BegradigtesElement { Element = e, Art = BegradigtArt.Weg, S1 = norm ? s0 : s1, S2 = norm ? s1 : s0 }); // 8.8.6-osm.151
            continue; // 8.8.6-osm.151
          }
          if (e.HasFunktion(Strecke.Element.Elementfunktion.KeineGleisfunktion)) // 8.8.6-osm.151
            continue; // 8.8.6-osm.151
          var (gx, gy) = Global(e, e.GreenLocation); // 8.8.6-osm.151
          var (bx, by) = Global(e, e.BlueLocation); // 8.8.6-osm.151
          if (Math.Max(gx, bx) < minX - seitlich || Math.Min(gx, bx) > maxX + seitlich || Math.Max(gy, by) < minY - seitlich || Math.Min(gy, by) > maxY + seitlich) // 8.8.6-osm.151
            continue; // 8.8.6-osm.151
          var pg = Naechstes(gx, gy); // 8.8.6-osm.151
          var pb = Naechstes(bx, by); // 8.8.6-osm.151
          if (pg != null && pb != null) // 8.8.6-osm.151
          {
            w.Elemente.Add(new BegradigtesElement { Element = e, Art = BegradigtArt.Nah, S1 = pg.Value.S, D1 = pg.Value.D, S2 = pb.Value.S, D2 = pb.Value.D }); // 8.8.6-osm.151
          }
          else if (pg != null || pb != null) // ein Ende nah, eins weit weg: Abzweig // 8.8.6-osm.151
          {
            var nah = (pg ?? pb)!.Value; // 8.8.6-osm.151
            var st = stuecke[nah.K]; // 8.8.6-osm.151
            double fx = pg == null ? gx : bx, fy = pg == null ? gy : by; // fernes Ende // 8.8.6-osm.151
            int seite = (st.BX - st.AX) * (fy - st.AY) - (st.BY - st.AY) * (fx - st.AX) >= 0 ? 1 : -1; // 8.8.6-osm.151
            //w.Abzweige.Add(new BegradigterAbzweig { S = nah.S, D = nah.D, Seite = seite }); // 8.8.6-osm.151 // 8.8.6-osm.154
            double nx = pg == null ? bx : gx, ny = pg == null ? by : gy; // nahes Ende // 8.8.6-osm.154
            int richtung = (fx - nx) * (st.BX - st.AX) + (fy - ny) * (st.BY - st.AY) >= 0 ? 1 : -1; // 8.8.6-osm.154
            w.Abzweige.Add(new BegradigterAbzweig { S = nah.S, D = nah.D, Seite = seite, Richtung = richtung }); // 8.8.6-osm.154
          }
        }
      w.Abzweige.Sort((a, b) => a.S.CompareTo(b.S)); // 8.8.6-osm.151
    }

    // 8.8.6-osm.155: Spurplan-Darstellung. Achse = ueber +-glaettung m gemittelter Weg (das Durchgangsgleis bleibt gerade, der Zug darf im // 8.8.6-osm.155
    // Bahnhof auf ein Parallelgleis wechseln). Der Versatz der gemittelten Achse in Boegen wird ausgeglichen: Median der seitlichen Lage // 8.8.6-osm.155
    // des Weges ueber +-ausgleich m wird von allen Abstaenden abgezogen. Auch die Elemente des Weges bekommen so einen seitlichen Abstand. // 8.8.6-osm.155
    private static void ProjiziereGeglaettet(Streckennetz netz, BegradigterWeg w, double seitlich, double glaettung = 150, double ausgleich = 400) // 8.8.6-osm.155
    {
      int n = w.Weg.Count; // 8.8.6-osm.155
      var px = new double[n + 1]; var py = new double[n + 1]; var ps = new double[n + 1]; // 8.8.6-osm.155
      (px[0], py[0]) = Anfang(w.Weg[0]); // 8.8.6-osm.155
      ps[0] = w.WegS[0] - Laenge(w.Weg[0].ParentBuffer); // 8.8.6-osm.155
      for (int i = 0; i < n; i++) // 8.8.6-osm.155
      {
        (px[i + 1], py[i + 1]) = Ende(w.Weg[i]); // 8.8.6-osm.155
        ps[i + 1] = w.WegS[i]; // 8.8.6-osm.155
      }
      // gleitender Mittelwert nach S // 8.8.6-osm.155
      var ax = new double[n + 1]; var ay = new double[n + 1]; // 8.8.6-osm.155
      double sx = 0, sy = 0; // 8.8.6-osm.155
      int lo = 0, hi = -1; // 8.8.6-osm.155
      for (int i = 0; i <= n; i++) // 8.8.6-osm.155
      {
        while (hi + 1 <= n && ps[hi + 1] <= ps[i] + glaettung) { hi++; sx += px[hi]; sy += py[hi]; } // 8.8.6-osm.155
        while (ps[lo] < ps[i] - glaettung) { sx -= px[lo]; sy -= py[lo]; lo++; } // 8.8.6-osm.155
        int anz = hi - lo + 1; // 8.8.6-osm.155
        ax[i] = sx / anz; ay[i] = sy / anz; // 8.8.6-osm.155
      }

      double rand = seitlich + 20; // Suchradius (vor dem Ausgleich) // 8.8.6-osm.155
      var stuecke = new List<WegStueck>(); // 8.8.6-osm.155
      var raster = new Dictionary<(long, long), List<int>>(); // 8.8.6-osm.155
      double minX = double.MaxValue, minY = double.MaxValue, maxX = double.MinValue, maxY = double.MinValue; // 8.8.6-osm.155
      for (int i = 0; i < n; i++) // 8.8.6-osm.155
      {
        double x0 = ax[i], y0 = ay[i], x1 = ax[i + 1], y1 = ay[i + 1]; // 8.8.6-osm.155
        int idx = stuecke.Count; // 8.8.6-osm.155
        stuecke.Add(new WegStueck(x0, y0, x1, y1, ps[i], ps[i + 1] - ps[i])); // 8.8.6-osm.155
        for (long cx = Zellnr(Math.Min(x0, x1) - rand); cx <= Zellnr(Math.Max(x0, x1) + rand); cx++) // 8.8.6-osm.155
          for (long cy = Zellnr(Math.Min(y0, y1) - rand); cy <= Zellnr(Math.Max(y0, y1) + rand); cy++) // 8.8.6-osm.155
          {
            if (!raster.TryGetValue((cx, cy), out var liste)) // 8.8.6-osm.155
              raster[(cx, cy)] = liste = new List<int>(); // 8.8.6-osm.155
            liste.Add(idx); // 8.8.6-osm.155
          }
        minX = Math.Min(minX, Math.Min(x0, x1)); maxX = Math.Max(maxX, Math.Max(x0, x1)); // 8.8.6-osm.155
        minY = Math.Min(minY, Math.Min(y0, y1)); maxY = Math.Max(maxY, Math.Max(y0, y1)); // 8.8.6-osm.155
      }

      (double S, double D, int K)? Naechstes(double qx, double qy) // 8.8.6-osm.155
      {
        if (!raster.TryGetValue((Zellnr(qx), Zellnr(qy)), out var kand)) // 8.8.6-osm.155
          return null; // 8.8.6-osm.155
        double best = double.MaxValue; // 8.8.6-osm.155
        (double S, double D, int K)? res = null; // 8.8.6-osm.155
        foreach (int k in kand) // 8.8.6-osm.155
        {
          var st = stuecke[k]; // 8.8.6-osm.155
          double vx = st.BX - st.AX, vy = st.BY - st.AY; // 8.8.6-osm.155
          double l2 = vx * vx + vy * vy; // 8.8.6-osm.155
          double t = l2 > 0 ? ((qx - st.AX) * vx + (qy - st.AY) * vy) / l2 : 0; // 8.8.6-osm.155
          t = Math.Max(0, Math.Min(1, t)); // 8.8.6-osm.155
          double fx = st.AX + t * vx, fy = st.AY + t * vy; // 8.8.6-osm.155
          double abst = Math.Sqrt((qx - fx) * (qx - fx) + (qy - fy) * (qy - fy)); // 8.8.6-osm.155
          if (abst >= best || abst > rand) // 8.8.6-osm.155
            continue; // 8.8.6-osm.155
          best = abst; // 8.8.6-osm.155
          double kreuz = vx * (qy - st.AY) - vy * (qx - st.AX); // > 0: links // 8.8.6-osm.155
          res = (st.S0 + t * st.L, kreuz >= 0 ? abst : -abst, k); // 8.8.6-osm.155
        }
        return res; // 8.8.6-osm.155
      }

      // Ausgleich: Median der seitlichen Lage des Weges ueber +-ausgleich m // 8.8.6-osm.155
      var wegD = new double[n + 1]; // 8.8.6-osm.155
      for (int i = 0; i <= n; i++) // 8.8.6-osm.155
        wegD[i] = Naechstes(px[i], py[i])?.D ?? 0; // 8.8.6-osm.155
      var bias = new double[n + 1]; // 8.8.6-osm.155
      var fenster = new List<double>(); // 8.8.6-osm.155
      lo = 0; hi = -1; // 8.8.6-osm.155
      for (int i = 0; i <= n; i++) // 8.8.6-osm.155
      {
        while (hi + 1 <= n && ps[hi + 1] <= ps[i] + ausgleich) hi++; // 8.8.6-osm.155
        while (ps[lo] < ps[i] - ausgleich) lo++; // 8.8.6-osm.155
        fenster.Clear(); // 8.8.6-osm.155
        for (int j = lo; j <= hi; j++) // 8.8.6-osm.155
          fenster.Add(wegD[j]); // 8.8.6-osm.155
        fenster.Sort(); // 8.8.6-osm.155
        bias[i] = fenster[fenster.Count / 2]; // 8.8.6-osm.155
      }
      double Bias(double sPos) // 8.8.6-osm.155
      {
        int k = Array.BinarySearch(ps, sPos); // 8.8.6-osm.155
        if (k >= 0) return bias[k]; // 8.8.6-osm.155
        k = ~k; // 8.8.6-osm.155
        if (k <= 0) return bias[0]; // 8.8.6-osm.155
        if (k > n) return bias[n]; // 8.8.6-osm.155
        double f = ps[k] > ps[k - 1] ? (sPos - ps[k - 1]) / (ps[k] - ps[k - 1]) : 0; // 8.8.6-osm.155
        return bias[k - 1] + f * (bias[k] - bias[k - 1]); // 8.8.6-osm.155
      }
      (double S, double D, int K)? Lage(double qx, double qy) // ausgeglichen, null = zu weit weg // 8.8.6-osm.155
      {
        var r = Naechstes(qx, qy); // 8.8.6-osm.155
        if (r == null) return null; // 8.8.6-osm.155
        double d = r.Value.D - Bias(r.Value.S); // 8.8.6-osm.155
        return Math.Abs(d) > seitlich ? null : (r.Value.S, d, r.Value.K); // 8.8.6-osm.155
      }

      var wegElemente = new HashSet<Strecke.Element>(w.Weg.Select(ei => ei.ParentBuffer)); // 8.8.6-osm.155
      foreach (var kv in netz) // 8.8.6-osm.155
        foreach (var e in kv.Value.Streckenelemente) // 8.8.6-osm.155
        {
          bool aufWeg = wegElemente.Contains(e); // 8.8.6-osm.155
          if (!aufWeg && e.HasFunktion(Strecke.Element.Elementfunktion.KeineGleisfunktion)) // 8.8.6-osm.155
            continue; // 8.8.6-osm.155
          var (gx, gy) = Global(e, e.GreenLocation); // 8.8.6-osm.155
          var (bx, by) = Global(e, e.BlueLocation); // 8.8.6-osm.155
          if (Math.Max(gx, bx) < minX - rand || Math.Min(gx, bx) > maxX + rand || Math.Max(gy, by) < minY - rand || Math.Min(gy, by) > maxY + rand) // 8.8.6-osm.155
            continue; // 8.8.6-osm.155
          var pg = Lage(gx, gy); // 8.8.6-osm.155
          var pb = Lage(bx, by); // 8.8.6-osm.155
          if (pg != null && pb != null) // 8.8.6-osm.155
          {
            w.Elemente.Add(new BegradigtesElement { Element = e, Art = aufWeg ? BegradigtArt.Weg : BegradigtArt.Nah, S1 = pg.Value.S, D1 = pg.Value.D, S2 = pb.Value.S, D2 = pb.Value.D }); // 8.8.6-osm.155
          }
          else if (!aufWeg && (pg != null || pb != null)) // Abzweig // 8.8.6-osm.155
          {
            var nah = (pg ?? pb)!.Value; // 8.8.6-osm.155
            var st = stuecke[nah.K]; // 8.8.6-osm.155
            double fx = pg == null ? gx : bx, fy = pg == null ? gy : by; // fernes Ende // 8.8.6-osm.155
            double nx = pg == null ? bx : gx, ny = pg == null ? by : gy; // nahes Ende // 8.8.6-osm.155
            int seite = (st.BX - st.AX) * (fy - ny) - (st.BY - st.AY) * (fx - nx) >= 0 ? 1 : -1; // 8.8.6-osm.155
            int richtung = (fx - nx) * (st.BX - st.AX) + (fy - ny) * (st.BY - st.AY) >= 0 ? 1 : -1; // 8.8.6-osm.155
            w.Abzweige.Add(new BegradigterAbzweig { S = nah.S, D = nah.D, Seite = seite, Richtung = richtung }); // 8.8.6-osm.155
          }
        }
      w.Abzweige.Sort((a, b) => a.S.CompareTo(b.S)); // 8.8.6-osm.155
    }

    private static void SetzeUtm(BegradigungAnker a, Strecke.ElementInfo ei) // 8.8.6-osm.156
    {
      var (x, y) = Ende(ei); // 8.8.6-osm.156
      a.WeKm = x / 1000.0; // 8.8.6-osm.156
      a.NsKm = y / 1000.0; // 8.8.6-osm.156
      a.Zone = ei.ParentBuffer.Strecke?.UTMPoint.Zone ?? 0; // 8.8.6-osm.156
    }

    /// <summary>8.8.6-osm.156: Spurplan aus der Topologie. Die Gleise neben dem Weg werden an den Weichen in Abschnitte zerlegt, // 8.8.6-osm.156
    /// sich ueberlappende Abschnitte bekommen verschiedene Spuren (Reihenfolge links/rechts wie in der Wirklichkeit). // 8.8.6-osm.156
    /// Bahnhoefe mit mehr als maxGleise Gleisen werden nur als Rechteck gezeigt (ihre Gleise bekommen dort keine Spur). // 8.8.6-osm.156
    /// </summary>
    public static void BaueSpurplan(BegradigterWeg w, int maxGleise = 4) // 8.8.6-osm.156
    {
      var sw = System.Diagnostics.Stopwatch.StartNew(); // 8.8.6-osm.156
      w.Abschnitte.Clear(); w.Verbindungen.Clear(); w.Bahnhoefe.Clear(); w.SpurAnzahl = 0; // 8.8.6-osm.156
      var info = new Dictionary<Strecke.Element, BegradigtesElement>(); // 8.8.6-osm.156
      foreach (var be in w.Elemente) // 8.8.6-osm.156
        info[be.Element] = be; // 8.8.6-osm.156

      // Nachbarn an einem Ende (amB = Ende b) innerhalb des Bereichs; verlaesst = es gibt einen Nachbarn ausserhalb // 8.8.6-osm.156
      List<(Strecke.Element E, bool AmB)> Nachbarn(Strecke.Element e, bool amB, out bool verlaesst) // 8.8.6-osm.156
      {
        verlaesst = false; // 8.8.6-osm.156
        var res = new List<(Strecke.Element, bool)>(); // 8.8.6-osm.156
        var buf = amB ? e.BlueDirectionInfo.NachfolgerBuffer : e.GreenDirectionInfo.NachfolgerBuffer; // 8.8.6-osm.156
        foreach (var n in buf) // 8.8.6-osm.156
        {
          if (n == null) // 8.8.6-osm.156
            continue; // 8.8.6-osm.156
          if (!info.ContainsKey(n.ParentBuffer)) // 8.8.6-osm.156
          {
            verlaesst = true; // 8.8.6-osm.156
            continue; // 8.8.6-osm.156
          }
          var t = (n.ParentBuffer, !n.IstNorm); // Norm: Eintritt bei g, sonst bei b // 8.8.6-osm.156
          if (!res.Contains(t)) // 8.8.6-osm.156
            res.Add(t); // 8.8.6-osm.156
        }
        return res; // 8.8.6-osm.156
      }
      double SAm(Strecke.Element e, bool amB) => amB ? info[e].S2 : info[e].S1; // S1/D1 = Ende g, S2/D2 = Ende b // 8.8.6-osm.156

      // 1. Abschnitte: Ketten ohne Verzweigung // 8.8.6-osm.156
      var abschnittVon = new Dictionary<Strecke.Element, int>(); // 8.8.6-osm.156
      var enden = new List<((Strecke.Element E, bool AmB) A, (Strecke.Element E, bool AmB) B)>(); // 8.8.6-osm.156
      foreach (var start in w.Elemente.OrderByDescending(be => be.Art == BegradigtArt.Weg)) // 8.8.6-osm.156
      {
        if (abschnittVon.ContainsKey(start.Element)) // 8.8.6-osm.156
          continue; // 8.8.6-osm.156
        var ab = new GleisAbschnitt { Nr = w.Abschnitte.Count }; // 8.8.6-osm.156
        w.Abschnitte.Add(ab); // 8.8.6-osm.156
        ab.Elemente.Add(start); // 8.8.6-osm.156
        abschnittVon[start.Element] = ab.Nr; // 8.8.6-osm.156
        var endePaar = new (Strecke.Element E, bool AmB)[2]; // 8.8.6-osm.156
        for (int r = 0; r < 2; r++) // r = 0: Richtung b, r = 1: Richtung g // 8.8.6-osm.156
        {
          var cur = start.Element; // 8.8.6-osm.156
          bool amB = r == 0; // 8.8.6-osm.156
          while (true) // 8.8.6-osm.156
          {
            var nb = Nachbarn(cur, amB, out _); // 8.8.6-osm.156
            if (nb.Count != 1 || abschnittVon.ContainsKey(nb[0].E)) // 8.8.6-osm.156
              break; // 8.8.6-osm.156
            var (n, nAmB) = nb[0]; // 8.8.6-osm.156
            if (Nachbarn(n, nAmB, out _).Count != 1) // am Nachbarn ist eine Weiche // 8.8.6-osm.156
              break; // 8.8.6-osm.156
            ab.Elemente.Add(info[n]); // 8.8.6-osm.156
            abschnittVon[n] = ab.Nr; // 8.8.6-osm.156
            cur = n; // 8.8.6-osm.156
            amB = !nAmB; // weiter am anderen Ende // 8.8.6-osm.156
          }
          endePaar[r] = (cur, amB); // 8.8.6-osm.156
        }
        enden.Add((endePaar[0], endePaar[1])); // 8.8.6-osm.156
      }

      // 2. Eigenschaften und Verbindungen // 8.8.6-osm.156
      var schonVerbunden = new HashSet<(int, int)>(); // 8.8.6-osm.156
      foreach (var ab in w.Abschnitte) // 8.8.6-osm.156
      {
        double sMin = double.MaxValue, sMax = double.MinValue, dSumme = 0, gewicht = 0; // 8.8.6-osm.156
        foreach (var be in ab.Elemente) // 8.8.6-osm.156
        {
          sMin = Math.Min(sMin, Math.Min(be.S1, be.S2)); // 8.8.6-osm.156
          sMax = Math.Max(sMax, Math.Max(be.S1, be.S2)); // 8.8.6-osm.156
          double g = Math.Abs(be.S2 - be.S1) + 0.1; // 8.8.6-osm.156
          dSumme += g * (be.D1 + be.D2) / 2; // 8.8.6-osm.156
          gewicht += g; // 8.8.6-osm.156
          if (be.Art == BegradigtArt.Weg) // 8.8.6-osm.156
            ab.Weg = true; // 8.8.6-osm.156
        }
        ab.S0 = sMin; ab.S1 = sMax; ab.D = dSumme / gewicht; // 8.8.6-osm.156
        var (ea, eb) = enden[ab.Nr]; // 8.8.6-osm.156
        ab.SEndeA = SAm(ea.E, ea.AmB); // 8.8.6-osm.156
        ab.SEndeB = SAm(eb.E, eb.AmB); // 8.8.6-osm.156
        foreach (var (ende, liste, istA) in new[] { (ea, ab.NachbarnA, true), (eb, ab.NachbarnB, false) }) // 8.8.6-osm.156
        {
          foreach (var (n, _) in Nachbarn(ende.E, ende.AmB, out bool verlaesst)) // 8.8.6-osm.156
          {
            int other = abschnittVon[n]; // 8.8.6-osm.156
            if (other == ab.Nr) // 8.8.6-osm.156
              continue; // 8.8.6-osm.156
            if (!liste.Contains(other)) // 8.8.6-osm.156
              liste.Add(other); // 8.8.6-osm.156
            if (schonVerbunden.Add((Math.Min(ab.Nr, other), Math.Max(ab.Nr, other)))) // 8.8.6-osm.156
              w.Verbindungen.Add(new GleisVerbindung { A = ab.Nr, B = other, S = SAm(ende.E, ende.AmB) }); // 8.8.6-osm.156
          }
          if (Nachbarn(ende.E, ende.AmB, out bool raus).Count >= 0 && raus) // 8.8.6-osm.156
          {
            if (istA) ab.VerlaesstA = true; else ab.VerlaesstB = true; // 8.8.6-osm.156
          }
        }
        ab.Verbindung = ab.S1 - ab.S0 < 40 && ab.NachbarnA.Count > 0 && ab.NachbarnB.Count > 0 && !ab.Weg; // 8.8.6-osm.156
      }
      var spurAbschnitte = w.Abschnitte.Where(a => !a.Verbindung).ToList(); // 8.8.6-osm.156

      // 3. grosse Bahnhoefe // 8.8.6-osm.156
      int Gleise(double s) => spurAbschnitte.Count(a => a.S0 <= s && s <= a.S1); // 8.8.6-osm.156
      foreach (var g in w.Anker.Where(a => !double.IsNaN(a.S)).GroupBy(a => a.Betriebsstelle)) // 8.8.6-osm.156
      {
        var letzter = g.Last(); // 8.8.6-osm.156
        double mitte = letzter.S; // wie bei der Ausrichtung an der Stationsspalte // 8.8.6-osm.156
        int anzahl = Math.Max(Gleise(mitte), g.Max(a => Gleise(a.S))); // 8.8.6-osm.156
        if (anzahl <= maxGleise) // 8.8.6-osm.156
          continue; // 8.8.6-osm.156
        double s0 = g.Min(a => a.S), s1 = g.Max(a => a.S); // 8.8.6-osm.156
        while (s0 > mitte - 2000 && Gleise(s0 - 20) > 2) s0 -= 20; // 8.8.6-osm.156
        while (s1 < mitte + 2000 && Gleise(s1 + 20) > 2) s1 += 20; // 8.8.6-osm.156
        var vorh = w.Bahnhoefe.FirstOrDefault(b => b.S0 <= s1 && s0 <= b.S1); // ueberlappende zusammenfassen // 8.8.6-osm.156
        if (vorh != null) // 8.8.6-osm.156
        {
          vorh.S0 = Math.Min(vorh.S0, s0); vorh.S1 = Math.Max(vorh.S1, s1); vorh.Gleise = Math.Max(vorh.Gleise, anzahl); // 8.8.6-osm.156
          continue; // 8.8.6-osm.156
        }
        w.Bahnhoefe.Add(new BegradigterBahnhof { Name = g.Key, S0 = s0, S1 = s1, Gleise = anzahl, WeKm = letzter.WeKm, NsKm = letzter.NsKm, Zone = letzter.Zone }); // 8.8.6-osm.156
      }

      // 4. sichtbare Teile (ausserhalb der Bahnhofsrechtecke) // 8.8.6-osm.156
      foreach (var ab in spurAbschnitte) // 8.8.6-osm.156
      {
        var teile = new List<(double, double)> { (ab.S0, ab.S1) }; // 8.8.6-osm.156
        foreach (var bh in w.Bahnhoefe) // 8.8.6-osm.156
        {
          var neu = new List<(double, double)>(); // 8.8.6-osm.156
          foreach (var (v, b) in teile) // 8.8.6-osm.156
          {
            if (b <= bh.S0 || v >= bh.S1) { neu.Add((v, b)); continue; } // 8.8.6-osm.156
            if (v < bh.S0) neu.Add((v, bh.S0)); // 8.8.6-osm.156
            if (b > bh.S1) neu.Add((bh.S1, b)); // 8.8.6-osm.156
          }
          teile = neu; // 8.8.6-osm.156
        }
        ab.Sichtbar.AddRange(teile); // 8.8.6-osm.156
      }

      // 5. Spuren: von rechts nach links; ein Abschnitt liegt ueber allen ueberlappenden Abschnitten rechts von ihm // 8.8.6-osm.156
      bool Ueberlappt(GleisAbschnitt a, GleisAbschnitt b) => // 8.8.6-osm.156
        a.Sichtbar.Any(x => b.Sichtbar.Any(y => x.Von < y.Bis + 5 && y.Von < x.Bis + 5)); // 8.8.6-osm.156
      var platziert = new List<GleisAbschnitt>(); // 8.8.6-osm.156
      foreach (var ab in spurAbschnitte.Where(a => a.Sichtbar.Count > 0).OrderBy(a => a.D)) // 8.8.6-osm.156
      {
        int spur = 0; // 8.8.6-osm.156
        foreach (var p in platziert) // 8.8.6-osm.156
          if (p.Spur >= spur && Ueberlappt(ab, p)) // 8.8.6-osm.156
            spur = p.Spur + 1; // 8.8.6-osm.156
        ab.Spur = spur; // 8.8.6-osm.156
        platziert.Add(ab); // 8.8.6-osm.156
        w.SpurAnzahl = Math.Max(w.SpurAnzahl, spur + 1); // 8.8.6-osm.156
      }
      w.MsSpurplan = sw.ElapsedMilliseconds; // 8.8.6-osm.156
    }

    /// <summary>8.8.6-osm.157: Bahnhofsbereiche fuer die Bahnhofskaesten im Bildfahrplan: je Betriebsstelle vom ersten bis zum letzten // 8.8.6-osm.157
    /// Fahrplansignal des Zuges (Einfahr- bis Ausfahrsignal); Gleise = Gleisabschnitte am letzten Signal (BaueSpurplan vorher aufrufen). // 8.8.6-osm.157
    /// Betriebsstellen mit nur einem Signal und hoechstens zwei Gleisen (Blockstellen) werden weggelassen. // 8.8.6-osm.157
    /// </summary>
    public static List<BegradigterBahnhof> Bahnhofsbereiche(BegradigterWeg w) // 8.8.6-osm.157
    {
      var liste = new List<BegradigterBahnhof>(); // 8.8.6-osm.157
      var spur = w.Abschnitte.Where(a => !a.Verbindung).ToList(); // 8.8.6-osm.157
      foreach (var g in w.Anker.Where(a => !double.IsNaN(a.S)).GroupBy(a => a.Betriebsstelle)) // 8.8.6-osm.157
      {
        var letzter = g.Last(); // 8.8.6-osm.157
        double s0 = g.Min(a => a.S), s1 = g.Max(a => a.S); // 8.8.6-osm.157
        int gleise = spur.Count(a => a.S0 <= letzter.S && letzter.S <= a.S1); // 8.8.6-osm.157
        if (s1 - s0 < 50 && gleise <= 2) // 8.8.6-osm.157
          continue; // 8.8.6-osm.157
        liste.Add(new BegradigterBahnhof { Name = g.Key, S0 = s0, S1 = s1, Gleise = gleise, WeKm = letzter.WeKm, NsKm = letzter.NsKm, Zone = letzter.Zone }); // 8.8.6-osm.157
      }
      return liste; // 8.8.6-osm.157
    }

    private static long Zellnr(double v) => (long)Math.Floor(v / Zelle); // 8.8.6-osm.151
  }
}
