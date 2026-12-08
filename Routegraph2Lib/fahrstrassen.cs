// fahrstrassen.cs - Version: 8.8.6-osm.109 (2026-12-08) - ZusiKlassenLib 8.1.0 (NuGet) statt eigenem Ordner ZusiKlassenlib2
// fahrstrassen.cs - Version: 8.8.4-osm.69 (2026-11-28) - Fahrstrassen lesen und aufloesen (portiert aus routegraph2 0.1.22, model/fahrstrasse.cpp)
//
// FahrstrasseDaten: die fuer den Routegraph noetigen Angaben einer <Fahrstrasse> aus der .st3 (gelesen mit der ZusiKlassenlib2).
// AufgeloesteFahrstrasse: Start/Ziel als Streckenelement mit Richtung und der Pfad dazwischen (an Weichen nach FahrstrWeiche).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ZusiCLIProject.Routegraph2.Modell;

namespace ZusiCLIProject.Routegraph2
{
  //---------------------------------------------------------------------
  /// <summary>Verweis aus einer Fahrstrasse auf ein Referenzelement (Modul + Referenznummer).</summary>
  public class FahrstrVerweis
  {
    public string Modul { get; set; } = "";   // Zusi-Pfad des Moduls (schon aufgeloest)
    public int Ref { get; set; }
  }

  /// <summary>Ein Eintrag einer Fahrstrasse in Dateireihenfolge (fuer das Detailfenster).</summary>
  public class FahrstrEintrag
  {
    public string Art { get; set; } = "";    // "Start", "Ziel", "Signal", "Vorsignal", "Weiche", "Register", ...
    public FahrstrVerweis Verweis { get; set; } = new();
    public string Wert { get; set; } = "";   // z.B. Zeile, Spalte, Weichenlage
  }

  public class FahrstrasseDaten
  {
    public string Name { get; set; } = "";
    public string Typ { get; set; } = "";
    public string Modul { get; set; } = "";  // Modul, in dem die Fahrstrasse steht
    public FahrstrVerweis? Start { get; set; }
    public FahrstrVerweis? Ziel { get; set; }
    public List<(FahrstrVerweis Verweis, int Lage)> Weichen { get; } = new();
    public List<FahrstrEintrag> Eintraege { get; } = new();
  }

  //---------------------------------------------------------------------
  public class AufgeloesteFahrstrasse
  {
    public string Name { get; set; } = "";
    public string Typ { get; set; } = "";
    public string Betriebsstelle { get; set; } = "";
    public Strecke.ElementInfo? Start { get; set; }
    public Strecke.ElementInfo? Ziel { get; set; }
    /// <summary>Elemente zwischen Start und Ziel (ohne Start, mit Ziel); leer bei Fehler.</summary>
    public List<Strecke.ElementInfo> Pfad { get; } = new();
    /// <summary>leer = aufgeloest; sonst Grund (Tooltip)</summary>
    public string Fehler { get; set; } = "";
    public FahrstrasseDaten Quelle { get; set; } = new();
    public bool IstOk => Fehler.Length == 0;
  }

  //---------------------------------------------------------------------
  public static class Fahrstrassen
  {
    private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(Fahrstrassen));

    /// <summary>Uebernimmt die Fahrstrassen einer gelesenen Strecke (ZusiKlassenlib2) in die schlanke Form.</summary>
    public static List<FahrstrasseDaten> Uebernimm(ZusiKlassenLib.Route.Strecke quelle, string modulPfad) // 8.8.6-osm.109
    {
      var result = new List<FahrstrasseDaten>(quelle.FahrStrassen.Count);
      var modulNamen = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); // gleiche Strings teilen
      FahrstrVerweis Verweis(ZusiKlassenLib.Route.FahrstrItem item) // 8.8.6-osm.109
      {
        string modul = ZusiDaten.VerweisAlsZusiPfad(item.Datei?.Dateiname ?? "", modulPfad);
        if (!modulNamen.TryGetValue(modul, out var geteilt))
          modulNamen[modul] = geteilt = modul;
        return new FahrstrVerweis { Modul = geteilt, Ref = item.Ref };
      }

      foreach (var fs in quelle.FahrStrassen)
      {
        var d = new FahrstrasseDaten { Name = fs.Name ?? "", Typ = fs.Typ ?? "", Modul = modulPfad };
        if (fs.Start != null)
        {
          d.Start = Verweis(fs.Start);
          d.Eintraege.Add(new FahrstrEintrag { Art = "Start", Verweis = d.Start });
        }
        if (fs.Ziel != null)
        {
          d.Ziel = Verweis(fs.Ziel);
          d.Eintraege.Add(new FahrstrEintrag { Art = "Ziel", Verweis = d.Ziel });
        }
        foreach (var r in fs.Register)
          d.Eintraege.Add(new FahrstrEintrag { Art = "Register", Verweis = Verweis(r) });
        foreach (var w in fs.Weiche)
        {
          var v = Verweis(w);
          int lage = int.TryParse(w.Weichenlage, NumberStyles.Integer, CultureInfo.InvariantCulture, out int l) ? l : 0;
          d.Weichen.Add((v, lage));
          d.Eintraege.Add(new FahrstrEintrag { Art = "Weiche", Verweis = v, Wert = "Lage " + w.Weichenlage });
        }
        foreach (var s in fs.Signal)
        {
          string wert = !string.IsNullOrEmpty(s.ErsatzSignal) && s.ErsatzSignal != "0"
                        ? "Ersatzsignal-Zeile " + s.ErsatzSignal
                        : "Zeile " + (string.IsNullOrEmpty(s.Zeile) ? "0" : s.Zeile);
          d.Eintraege.Add(new FahrstrEintrag { Art = "Signal", Verweis = Verweis(s), Wert = wert });
        }
        foreach (var s in fs.VSignal)
          d.Eintraege.Add(new FahrstrEintrag { Art = "Vorsignal", Verweis = Verweis(s), Wert = "Spalte " + (string.IsNullOrEmpty(s.Spalte) ? "0" : s.Spalte) });
        foreach (var a in fs.Aufloesung)
          d.Eintraege.Add(new FahrstrEintrag { Art = "Auflösung", Verweis = Verweis(a) });
        foreach (var a in fs.Teilaufloesung)
          d.Eintraege.Add(new FahrstrEintrag { Art = "Teilauflösung", Verweis = Verweis(a) });
        foreach (var a in fs.SigHaltfall)
          d.Eintraege.Add(new FahrstrEintrag { Art = "Signalhaltfall", Verweis = Verweis(a) });
        result.Add(d);
      }
      return result;
    }

    /// <summary>Liest fehlende Fahrstrassen nach (Module, die ohne Fahrstrassen geladen wurden, z.B. im grossen ZUSI-Netz).</summary>
    public static void LeseFehlende(Streckennetz netz, Func<bool>? abbrechen = null)
    {
      var fehlend = netz.Select(kv => kv.Value).Where(st => st.Fahrstrassen == null).ToList();
      if (fehlend.Count == 0)
        return;
      var sw = System.Diagnostics.Stopwatch.StartNew();
      System.Threading.Tasks.Parallel.ForEach(fehlend, new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, (st, state) =>
      {
        if (abbrechen != null && abbrechen())
        {
          state.Stop();
          return;
        }
        try
        {
          st.Fahrstrassen = StreckenLader.LeseFahrstrassen(st.Vollpfad, st.Pfad);
        }
        catch (Exception ex)
        {
          Log.Warn("Fahrstrassen von " + st.Pfad + " nicht lesbar: " + ex.Message);
          st.Fahrstrassen = new List<FahrstrasseDaten>();
        }
      });
      Log.Info($"Fahrstrassen nachgelesen: {fehlend.Count} Module in {sw.ElapsedMilliseconds} ms");
    }

    //-------------------------------------------------------------------
    private static Strecke.ElementInfo? LoeseAuf(Streckennetz netz, FahrstrVerweis? verweis, string kontext, out string fehler)
    {
      fehler = "";
      if (verweis == null)
      {
        fehler = kontext + " fehlt";
        return null;
      }
      var strecke = netz.Get(verweis.Modul);
      if (strecke == null)
      {
        fehler = $"{kontext}: Modul \"{verweis.Modul}\" nicht geladen";
        return null;
      }
      var referenz = strecke.ReferenzNr(verweis.Ref);
      if (referenz == null)
      {
        fehler = $"{kontext}: Referenzelement {verweis.Ref} in Modul \"{verweis.Modul}\" nicht vorhanden";
        return null;
      }
      var element = strecke.ElementNr(referenz.ElementNr);
      if (element == null)
      {
        fehler = $"{kontext}: Streckenelement Nr {referenz.ElementNr} ({(referenz.StrNorm ? "Norm" : "Gegen")}) in Modul \"{verweis.Modul}\" nicht vorhanden";
        return null;
      }
      return referenz.StrNorm ? element.BlueDirectionInfo : element.GreenDirectionInfo;
    }

    /// <summary>Loest einen Verweis fuer das Detailfenster auf (null bei Fehler, Grund in fehler).</summary>
    public static Strecke.ElementInfo? LoeseVerweisAuf(Streckennetz netz, FahrstrVerweis verweis, out string fehler)
      => LoeseAuf(netz, verweis, "Verweis", out fehler);

    private static string RichtungText(Strecke.ElementInfo er) => er.IstNorm ? "Norm" : "Gegen";

    // Pfad von Start bis Ziel; an Verzweigungen nur der Weichenlage aus FahrstrWeiche folgen
    private static string ErmittlePfad(Strecke.ElementInfo start, Strecke.ElementInfo ziel,
                                       Dictionary<Strecke.ElementInfo, int> weichenlagen, int maxSchritte, List<Strecke.ElementInfo> pfad)
    {
      pfad.Clear();
      if (ReferenceEquals(start.ParentBuffer, ziel.ParentBuffer))
        return "";
      var cur = start;
      for (int i = 0; i < maxSchritte; i++)
      {
        int anzahl = cur.NachfolgerBuffer.Length;
        if (anzahl == 0)
          return $"Kein Nachfolger an Streckenelement Nr {cur.ParentBuffer.Nummer} ({RichtungText(cur)}) vor Erreichen des Zielelements";
        int idx = 0;
        if (anzahl > 1)
        {
          if (!weichenlagen.TryGetValue(cur, out int lage))
            return $"Weichenlage für Streckenelement Nr {cur.ParentBuffer.Nummer} ({RichtungText(cur)}) fehlt";
          idx = lage - 1;
          if (idx < 0 || idx >= anzahl)
            return $"Weichenlage {lage} an Streckenelement Nr {cur.ParentBuffer.Nummer} ({RichtungText(cur)}) außerhalb des gültigen Bereichs (1-{anzahl})";
        }
        var next = cur.NachfolgerBuffer[idx];
        if (next == null)
          return $"Nachfolger {idx + 1} an Streckenelement Nr {cur.ParentBuffer.Nummer} ({RichtungText(cur)}) nicht aufgelöst (vermutlich Modulgrenze)";
        cur = next;
        pfad.Add(cur);
        if (ReferenceEquals(cur.ParentBuffer, ziel.ParentBuffer))
          return "";
      }
      return $"Maximale Schrittzahl {maxSchritte} überschritten – Endlosschleife?";
    }

    private static string BetriebsstelleVon(Strecke.ElementInfo? er)
      => er == null || er.Signale.Count == 0 ? "" : er.Signale[0].NameBetriebsstelle;

    /// <summary>Alle Fahrstrassen des Netzes aufloesen, sortiert nach Betriebsstelle und Name (routegraph2 ermittleFahrstrassen).</summary>
    public static List<AufgeloesteFahrstrasse> Ermittle(Streckennetz netz)
    {
      var result = new List<AufgeloesteFahrstrasse>();
      int gesamtElemente = netz.Sum(kv => kv.Value.Streckenelemente.Count);
      int maxSchritte = Math.Max(gesamtElemente + 1, 16);

      foreach (var kv in netz)
      {
        if (kv.Value.Fahrstrassen == null)
          continue;
        foreach (var fs in kv.Value.Fahrstrassen)
        {
          var rf = new AufgeloesteFahrstrasse { Name = fs.Name, Typ = fs.Typ, Quelle = fs };
          string fehler;
          rf.Start = LoeseAuf(netz, fs.Start, "FahrstrStart", out fehler);
          if (fehler.Length == 0)
            rf.Ziel = LoeseAuf(netz, fs.Ziel, "FahrstrZiel", out fehler);

          var weichenlagen = new Dictionary<Strecke.ElementInfo, int>();
          if (fehler.Length == 0)
          {
            foreach (var (verweis, lage) in fs.Weichen)
            {
              var w = LoeseAuf(netz, verweis, "FahrstrWeiche", out fehler);
              if (fehler.Length > 0)
                break;
              weichenlagen[w!] = lage;
            }
          }
          if (fehler.Length == 0)
          {
            fehler = ErmittlePfad(rf.Start!, rf.Ziel!, weichenlagen, maxSchritte, rf.Pfad);
            if (fehler.Length > 0)
              rf.Pfad.Clear();
          }
          rf.Betriebsstelle = BetriebsstelleVon(rf.Start);
          if (rf.Betriebsstelle.Length == 0)
            rf.Betriebsstelle = BetriebsstelleVon(rf.Ziel);
          rf.Fehler = fehler;
          result.Add(rf);
        }
      }

      var vergleich = StringComparer.CurrentCultureIgnoreCase;
      result.Sort((a, b) =>
      {
        int c = vergleich.Compare(a.Betriebsstelle, b.Betriebsstelle);
        return c != 0 ? c : vergleich.Compare(a.Name, b.Name);
      });
      return result;
    }
  }
}
