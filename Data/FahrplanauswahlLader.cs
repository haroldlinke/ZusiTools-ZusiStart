// FahrplanauswahlLader.cs - Version: 8.8.7-osm.252 (2027-01-02) - Abschnitt fahren: Beginn nach dem Wenden
// FahrplanauswahlLader.cs - Version: 8.8.7-osm.248 (2027-01-01) - Streckenmodule schon beim Auswaehlen eines Fahrplans im Hintergrund lesen
// FahrplanauswahlLader.cs - Version: 8.8.7-osm.246 (2027-01-01) - Lage eines gefahrenen Abschnitts fuer den Buchfahrplan
// FahrplanauswahlLader.cs - Version: 8.8.7-osm.245 (2027-01-01) - Abschnitt fahren: Der ausgewaehlte Zug kann auch frueher enden
// FahrplanauswahlLader.cs - Version: 8.8.7-osm.244 (2027-01-01) - Bei Fahrt ab Signal auf Wunsch auch die anderen Zuege kuerzen
// FahrplanauswahlLader.cs - Version: 8.8.7-osm.242 (2027-01-01) - Auswahl der Zuege und Module fuer BuildTempTimeTable
// FahrplanauswahlLader.cs - Version: 8.8.7-osm.241 (2027-01-01) - neu: Streckenmodule und Zuege fuer die Auswahl in Zugweg.cs mit ZusiKlassenLib lesen
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading; // 8.8.7-osm.248
using System.Threading.Tasks;
using ZusiCLIProject.Routegraph2.Modell;
using ZusiKlassenLib.Fahrplan;

namespace ZusiStart.Data
{
  public static class FahrplanauswahlLader
  {
    private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(FahrplanauswahlLader));
    // Voller Pfad -> gelesenes Modul; gilt, solange die Datei unveraendert ist
    private static readonly ConcurrentDictionary<string, (DateTime Stand, Fahrstrassenmodul Modul)> s_module = new(StringComparer.OrdinalIgnoreCase);
    // Voller Pfad -> Sperre, damit Zugstart und Vorablesen dasselbe Modul nicht doppelt lesen // 8.8.7-osm.248
    private static readonly ConcurrentDictionary<string, object> s_sperren = new(StringComparer.OrdinalIgnoreCase); // 8.8.7-osm.248
    private static CancellationTokenSource? s_vorab; // 8.8.7-osm.248

    /// <summary>Hoechstens die halbe Rechenleistung, damit der Start von Zusi nicht ausgebremst wird.</summary>
    public static ParallelOptions Parallel => new() { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) };

    /// <summary>Zusi-Pfad einer Datei in einheitlicher Schreibweise; ein Name ohne Ordner liegt neben der Bezugsdatei.</summary>
    public static string Modulpfad(string? dateiname, string bezug = "") => ZusiDaten.VerweisAlsZusiPfad(dateiname ?? "", bezug).ToLowerInvariant();

    /// <summary>Liest die Zugfahrstrassen, Signalnamen und Nachbarmodule einer .st3.</summary>
    public static Fahrstrassenmodul LeseModul(string vollpfad, string modul)
    {
      bool alt = ZusiKlassenLib.ZusiObject.OhneUnbekannte;
      ZusiKlassenLib.ZusiObject.OhneUnbekannte = true;
      try
      {
        var datei = new ZusiKlassenLib.Route.StreckenDatei(vollpfad);
        datei.Parse(true);
        var strecke = datei.Strecke;

        string Verweis(ZusiKlassenLib.Common.Datei? d) => string.IsNullOrEmpty(d?.Dateiname) ? modul : Modulpfad(d.Dateiname, modul);
        Streckenpunkt Punkt(ZusiKlassenLib.Route.FahrstrItem f) => new(Verweis(f.Datei), f.Ref);

        var signale = new Dictionary<(int Element, bool Norm), (string, string)>();
        foreach (var e in strecke.StrElements)
        {
          if (e.InfoNormRichtung?.Signal is { } norm)
            signale[((int)e.Nr, true)] = (norm.NameBetriebsstelle ?? "", norm.Signalname ?? "");
          if (e.InfoGegenRichtung?.Signal is { } gegen)
            signale[((int)e.Nr, false)] = (gegen.NameBetriebsstelle ?? "", gegen.Signalname ?? "");
        }
        var nachReferenz = new Dictionary<int, (string Betriebsstelle, string Signal)>();
        foreach (var r in strecke.RefElements)
          if (signale.TryGetValue((r.StrElement, r.SstrNorm == 1), out var s))
            nachReferenz[r.ReferenzNr] = s;

        var fahrstrassen = new List<Zugfahrstrasse>();
        foreach (var f in strecke.FahrStrassen)
        {
          if (f.Typ != "TypZug" || f.Start == null || f.Ziel == null)
            continue;
          double.TryParse(f.Laenge, NumberStyles.Float, CultureInfo.InvariantCulture, out double laenge);
          fahrstrassen.Add(new Zugfahrstrasse(f.Name ?? "", Punkt(f.Start), Punkt(f.Ziel), laenge, f.Weiche.Select(x => Verweis(x.Datei)).Distinct().ToArray()));
        }
        var nachbarn = strecke.ModulDateien.Where(m => !string.IsNullOrEmpty(m.Datei?.Dateiname)).Select(m => Verweis(m.Datei)).Distinct().ToList();
        return new Fahrstrassenmodul(modul, fahrstrassen, nachReferenz, nachbarn);
      }
      finally
      {
        ZusiKlassenLib.ZusiObject.OhneUnbekannte = alt;
      }
    }

    /// <summary>Liest alle Module (Schreibweise wie <see cref="Modulpfad"/>). Nicht lesbare fehlen im Netz; Zuege, die sie brauchen, haben dann keinen Weg.</summary>
    //public static Fahrstrassennetz LadeNetz(IReadOnlyList<string> module) // 8.8.7-osm.248
    //{ // 8.8.7-osm.248
      //var gelesen = new Fahrstrassenmodul?[module.Count]; // 8.8.7-osm.248
      //System.Threading.Tasks.Parallel.For(0, module.Count, Parallel, i => // 8.8.7-osm.248
      //{ // 8.8.7-osm.248
        //try // 8.8.7-osm.248
        //{ // 8.8.7-osm.248
          //string pfad = ZusiDaten.Aufloesen(module[i]) ?? throw new FileNotFoundException("Datei nicht gefunden"); // 8.8.7-osm.248
          //DateTime stand = File.GetLastWriteTimeUtc(pfad); // 8.8.7-osm.248
          //if (!s_module.TryGetValue(pfad, out var gemerkt) || gemerkt.Stand != stand) // 8.8.7-osm.248
            //s_module[pfad] = gemerkt = (stand, LeseModul(pfad, module[i])); // 8.8.7-osm.248
          //gelesen[i] = gemerkt.Modul; // 8.8.7-osm.248
        //} // 8.8.7-osm.248
        //catch (Exception ex) // 8.8.7-osm.248
        //{ // 8.8.7-osm.248
          //_log.Warn($"Fahrplanauswahl: Fahrstrassen von {module[i]} nicht lesbar: {ex.Message}"); // 8.8.7-osm.248
        //} // 8.8.7-osm.248
      //}); // 8.8.7-osm.248
      //return new Fahrstrassennetz(gelesen.Where(m => m != null)!); // Reihenfolge wie im Fahrplan, nicht wie gelesen // 8.8.7-osm.248
    //} // 8.8.7-osm.248
    public static Fahrstrassennetz LadeNetz(IReadOnlyList<string> module) // 8.8.7-osm.248
      => new(LiesModule(module, Parallel).Where(m => m != null)!); // Reihenfolge wie im Fahrplan, nicht wie gelesen // 8.8.7-osm.248

    private static Fahrstrassenmodul?[] LiesModule(IReadOnlyList<string> module, ParallelOptions optionen) // 8.8.7-osm.248
    { // 8.8.7-osm.248
      var gelesen = new Fahrstrassenmodul?[module.Count]; // 8.8.7-osm.248
      System.Threading.Tasks.Parallel.For(0, module.Count, optionen, i => // 8.8.7-osm.248
      { // 8.8.7-osm.248
        try // 8.8.7-osm.248
        { // 8.8.7-osm.248
          string pfad = ZusiDaten.Aufloesen(module[i]) ?? throw new FileNotFoundException("Datei nicht gefunden"); // 8.8.7-osm.248
          lock (s_sperren.GetOrAdd(pfad, _ => new object())) // 8.8.7-osm.248
          { // 8.8.7-osm.248
            DateTime stand = File.GetLastWriteTimeUtc(pfad); // 8.8.7-osm.248
            if (!s_module.TryGetValue(pfad, out var gemerkt) || gemerkt.Stand != stand) // 8.8.7-osm.248
              s_module[pfad] = gemerkt = (stand, LeseModul(pfad, module[i])); // 8.8.7-osm.248
            gelesen[i] = gemerkt.Modul; // 8.8.7-osm.248
          } // 8.8.7-osm.248
        } // 8.8.7-osm.248
        catch (Exception ex) // 8.8.7-osm.248
        { // 8.8.7-osm.248
          _log.Warn($"Fahrplanauswahl: Fahrstrassen von {module[i]} nicht lesbar: {ex.Message}"); // 8.8.7-osm.248
        } // 8.8.7-osm.248
      }); // 8.8.7-osm.248
      return gelesen; // 8.8.7-osm.248
    } // 8.8.7-osm.248

    /// <summary> // 8.8.7-osm.248
    /// Liest die Module im Hintergrund, damit der erste Zugstart eines Fahrplans nicht darauf warten muss. Beginnt etwas verzoegert // 8.8.7-osm.248
    /// und mit wenig Rechenleistung; die Auswahl eines anderen Fahrplans bricht es ab. Gelesenes bleibt gemerkt. // 8.8.7-osm.248
    /// </summary> // 8.8.7-osm.248
    public static Task LiesVorab(IEnumerable<string?> moduldateien, int verzoegerungMs = 1000) // 8.8.7-osm.248
    { // 8.8.7-osm.248
      var dateien = moduldateien.ToList(); // 8.8.7-osm.248
      var abbruch = new CancellationTokenSource(); // 8.8.7-osm.248
      Interlocked.Exchange(ref s_vorab, abbruch)?.Cancel(); // 8.8.7-osm.248
      return Task.Run(async () => // 8.8.7-osm.248
      { // 8.8.7-osm.248
        try // 8.8.7-osm.248
        { // 8.8.7-osm.248
          await Task.Delay(verzoegerungMs, abbruch.Token); // 8.8.7-osm.248
          var uhr = System.Diagnostics.Stopwatch.StartNew(); // 8.8.7-osm.248
          var module = dateien.Select(m => Modulpfad(m)).Where(m => m.Length > 0).Distinct().ToList(); // 8.8.7-osm.248
          LiesModule(module, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 4), CancellationToken = abbruch.Token }); // 8.8.7-osm.248
          _log.Info($"Fahrplanauswahl: {module.Count} Module vorab gelesen in {uhr.ElapsedMilliseconds} ms"); // 8.8.7-osm.248
        } // 8.8.7-osm.248
        catch (OperationCanceledException) // 8.8.7-osm.248
        { // 8.8.7-osm.248
          // anderer Fahrplan ausgewaehlt // 8.8.7-osm.248
        } // 8.8.7-osm.248
        catch (Exception ex) // 8.8.7-osm.248
        { // 8.8.7-osm.248
          _log.Warn($"Fahrplanauswahl: Module nicht vorab gelesen: {ex.Message}"); // dann liest sie der Zugstart // 8.8.7-osm.248
        } // 8.8.7-osm.248
      }); // 8.8.7-osm.248
    } // 8.8.7-osm.248

    /// <summary>Zuglaenge in m. Viele Fahrplaene nennen sie nicht, dann grosszuegig geschaetzt, damit der Zug in seine Startfahrstrasse passt.</summary> // 8.8.7-osm.244
    private static double Zuglaenge(Zug zug) // 8.8.7-osm.244
    { // 8.8.7-osm.244
      static int Anzahl(FahrzeugVarianten? v) // 8.8.7-osm.244
      { // 8.8.7-osm.244
        if (v == null) // 8.8.7-osm.244
          return 0; // 8.8.7-osm.244
        var gruppen = v.FahrzeugGruppen.Select(Anzahl).ToList(); // 8.8.7-osm.244
        return v.PerZufallUebernehmen ? Math.Max(gruppen.DefaultIfEmpty(0).Max(), Math.Min(1, v.Fahrzeuge.Count)) : gruppen.Sum() + v.Fahrzeuge.Count; // 8.8.7-osm.244
      } // 8.8.7-osm.244
      const double MeterJeFahrzeug = 27; // 8.8.7-osm.244
      return zug.FplZugLaenge > 0 ? zug.FplZugLaenge : Anzahl(zug.Fahrzeuge) * MeterJeFahrzeug; // 8.8.7-osm.244
    } // 8.8.7-osm.244

    /// <param name="lodZuege">die in den Optionen eingeschalteten LOD-Stufen, z.B. "0123"</param>
    /// <param name="startstelle">nur fuer den ausgewaehlten Zug: er beginnt erst dort</param>
    /// <param name="ende">nur fuer den ausgewaehlten Zug: er endet schon dort</param> // 8.8.7-osm.245
    //public static Zugdaten Uebernimm(Zug zug, string lodZuege, Startstelle? startstelle = null) // 8.8.7-osm.245
    public static Zugdaten Uebernimm(Zug zug, string lodZuege, Startstelle? startstelle = null, Endstelle? ende = null) // 8.8.7-osm.245
    {
      //var halte = zug.FahrplanEintraege.Skip(startstelle?.ErsterEintrag ?? 0) // 8.8.7-osm.245
      var halte = zug.FahrplanEintraege.Take((ende?.LetzterEintrag ?? int.MaxValue - 1) + 1).Skip(startstelle?.ErsterEintrag ?? 0) // 8.8.7-osm.245
        .Select(e => new Zughalt(e.Arrival, e.Departure, e.Bestrst ?? "", e.FahrplanSignalEintraege.Select(s => s.FahrplanSignal).ToList(), e.FzgVerbandAktion != TrainSetActionType.Default))
        .ToList();
      if (startstelle != null && halte.Count > 0)
        halte[0] = halte[0] with { Ank = halte[0].Ank ?? startstelle.Aufgleiszeit };
      for (int i = 0; startstelle != null && i < halte.Count && halte[i].Signale.Count == 0; i++) // 8.8.7-osm.252
        halte[i] = halte[i] with { Verbandsaktion = false }; // beginnt erst nach dem Wenden, wie in StartAbSignal.Kuerze // 8.8.7-osm.252
      //return new Zugdaten($"{zug.Gattung} {zug.Nummer}", startstelle?.Fahrstrasse ?? zug.FahrstrName ?? "", halte, lodZuege.Contains(string.IsNullOrEmpty(zug.LODZug) ? "0" : zug.LODZug)); // 8.8.7-osm.244
      return new Zugdaten($"{zug.Gattung} {zug.Nummer}", startstelle?.Fahrstrasse ?? zug.FahrstrName ?? "", halte, lodZuege.Contains(string.IsNullOrEmpty(zug.LODZug) ? "0" : zug.LODZug), Zuglaenge(zug)); // 8.8.7-osm.244
    }

    /// <summary>Kuerzt die Kopie des Buchfahrplans auf den gefahrenen Abschnitt. Ergebnis: Laufweg am neuen Beginn, null = nicht angepasst.</summary> // 8.8.7-osm.246
    /// <param name="zug">der ungekuerzte Zug</param> // 8.8.7-osm.246
    public static double? KuerzeBuchfahrplan(string datei, Zug zug, IEnumerable<string?> moduldateien, Startstelle? start, Endstelle? ende) // 8.8.7-osm.246
    { // 8.8.7-osm.246
      var daten = Uebernimm(zug, ""); // 8.8.7-osm.246
      var netz = LadeNetz(moduldateien.Select(m => Modulpfad(m)).Where(m => m.Length > 0).Distinct().ToList()); // 8.8.7-osm.246
      var dokument = datei.Length > 0 ? System.Xml.Linq.XDocument.Load(datei, System.Xml.Linq.LoadOptions.PreserveWhitespace) : null; // 8.8.7-osm.252
      //if (BuchfahrplanAbschnitt.Lage(netz, daten, start, ende) is not { } lage) // 8.8.7-osm.246 // 8.8.7-osm.252
      if (BuchfahrplanAbschnitt.Lage(netz, daten, start, ende, dokument == null ? null : BuchfahrplanAbschnitt.Signale(dokument)) is not { } lage) // 8.8.7-osm.252
      { // 8.8.7-osm.246
        _log.Warn($"Buchfahrplan {daten.Name}: nicht angepasst, Weg bis zum Startsignal unbekannt"); // 8.8.7-osm.246
        return null; // 8.8.7-osm.246
      } // 8.8.7-osm.246
      //if (datei.Length > 0) // 8.8.7-osm.246 // 8.8.7-osm.252
      if (dokument != null) // 8.8.7-osm.252
      { // 8.8.7-osm.246
        //var dokument = System.Xml.Linq.XDocument.Load(datei, System.Xml.Linq.LoadOptions.PreserveWhitespace); // 8.8.7-osm.246 // 8.8.7-osm.252
        int vorher = dokument.Descendants("FplZeile").Count(); // 8.8.7-osm.246
        if (BuchfahrplanAbschnitt.Kuerze(dokument, daten, start, ende, lage)) // 8.8.7-osm.246
        { // 8.8.7-osm.246
          StartAbSignal.Speichere(dokument, datei); // 8.8.7-osm.246
          _log.Info($"Buchfahrplan {daten.Name}: Zeilen {vorher} -> {dokument.Descendants("FplZeile").Count()}, Laufweg ab {lage.Anfang:0} m bis {(lage.Ende is { } bis ? $"{bis:0} m" : ende == null ? "zum Ende" : "zur Betriebsstelle")}"); // 8.8.7-osm.246
        } // 8.8.7-osm.246
        else // 8.8.7-osm.246
          _log.Warn($"Buchfahrplan {daten.Name}: nicht angepasst, keine Zeile im Abschnitt"); // 8.8.7-osm.246
      } // 8.8.7-osm.246
      return lage.Anfang; // 8.8.7-osm.246
    } // 8.8.7-osm.246

    /// <summary>Waehlt aus den gelesenen Zuegen eines Fahrplans die aus, die mit dem ausgewaehlten fahren sollen. Module in der Schreibweise von <see cref="Modulpfad"/>.</summary>
    /// <param name="andereKuerzen">Die anderen Zuege fahren nur in der Zeit der eigenen Fahrt (nur mit startstelle oder ende).</param> // 8.8.7-osm.244
    //public static (HashSet<Zug> Zuege, HashSet<string> Module, bool AlleModule) Waehle(Zug ausgewaehlt, IReadOnlyList<Zug> zuege, IEnumerable<string?> moduldateien, string lodZuege, int vorlaufMinuten, int nachlaufMinuten, Startstelle? startstelle = null) // 8.8.7-osm.242 // 8.8.7-osm.244
    //public static (HashSet<Zug> Zuege, HashSet<string> Module, bool AlleModule, Dictionary<Zug, Zugkuerzung> Kuerzungen) Waehle(Zug ausgewaehlt, IReadOnlyList<Zug> zuege, IEnumerable<string?> moduldateien, string lodZuege, int vorlaufMinuten, int nachlaufMinuten, Startstelle? startstelle = null, bool andereKuerzen = false) // 8.8.7-osm.242 // 8.8.7-osm.244 // 8.8.7-osm.245
    public static (HashSet<Zug> Zuege, HashSet<string> Module, bool AlleModule, Dictionary<Zug, Zugkuerzung> Kuerzungen) Waehle(Zug ausgewaehlt, IReadOnlyList<Zug> zuege, IEnumerable<string?> moduldateien, string lodZuege, int vorlaufMinuten, int nachlaufMinuten, Startstelle? startstelle = null, bool andereKuerzen = false, Endstelle? ende = null) // 8.8.7-osm.245
    { // 8.8.7-osm.242
      var uhr = System.Diagnostics.Stopwatch.StartNew(); // 8.8.7-osm.242
      var module = moduldateien.Select(m => Modulpfad(m)).Where(m => m.Length > 0).Distinct().ToList(); // 8.8.7-osm.242
      var netz = LadeNetz(module); // 8.8.7-osm.242
      long msModule = uhr.ElapsedMilliseconds; // 8.8.7-osm.242
      //var daten = zuege.Select(z => (Zug: z, Daten: Uebernimm(z, lodZuege, ReferenceEquals(z, ausgewaehlt) ? startstelle : null))).ToList(); // 8.8.7-osm.242 // 8.8.7-osm.245
      andereKuerzen &= startstelle != null || ende != null; // 8.8.7-osm.245
      var daten = zuege.Select(z => (Zug: z, Daten: ReferenceEquals(z, ausgewaehlt) ? Uebernimm(z, lodZuege, startstelle, ende) : Uebernimm(z, lodZuege))).ToList(); // 8.8.7-osm.245
      var gewaehlt = daten.First(d => ReferenceEquals(d.Zug, ausgewaehlt)).Daten; // 8.8.7-osm.242
      //var auswahl = Fahrplanauswahl.Berechne(netz, gewaehlt, daten.Select(d => d.Daten), vorlaufMinuten, nachlaufMinuten); // 8.8.7-osm.242 // 8.8.7-osm.244
      //var auswahl = Fahrplanauswahl.Berechne(netz, gewaehlt, daten.Select(d => d.Daten), vorlaufMinuten, nachlaufMinuten, andereKuerzen && startstelle != null); // 8.8.7-osm.242 // 8.8.7-osm.244 // 8.8.7-osm.245
      var auswahl = Fahrplanauswahl.Berechne(netz, gewaehlt, daten.Select(d => d.Daten), vorlaufMinuten, nachlaufMinuten, andereKuerzen); // 8.8.7-osm.245
      var bleiben = new HashSet<Zug>(daten.Where(d => auswahl.Zuege.Contains(d.Daten)).Select(d => d.Zug), ReferenceEqualityComparer.Instance); // 8.8.7-osm.242

      _log.Info($"Fahrplanauswahl {gewaehlt.Name}: Züge {zuege.Count} -> {bleiben.Count}, Module {module.Count} -> {(auswahl.AlleModule ? module.Count : module.Count(auswahl.Module.Contains))}" // 8.8.7-osm.242
              + $" (Module lesen {msModule} ms, Auswahl {uhr.ElapsedMilliseconds - msModule} ms)"); // 8.8.7-osm.242
      if (auswahl.Hinweise.Count > 0) // 8.8.7-osm.242
        _log.Info($"Fahrplanauswahl {gewaehlt.Name}: alle Module bleiben, {auswahl.Hinweise.Count} Züge ohne Weg: {string.Join("; ", auswahl.Hinweise.Take(10))}"); // 8.8.7-osm.242
      var kuerzungen = new Dictionary<Zug, Zugkuerzung>(ReferenceEqualityComparer.Instance); // 8.8.7-osm.244
      foreach (var (zug, d) in daten) // 8.8.7-osm.244
        if (auswahl.Kuerzungen.TryGetValue(d, out var k)) // 8.8.7-osm.244
          kuerzungen[zug] = k; // 8.8.7-osm.244
      //if (andereKuerzen && startstelle != null) // 8.8.7-osm.244 // 8.8.7-osm.245
      if (andereKuerzen) // 8.8.7-osm.245
        _log.Info($"Fahrplanauswahl {gewaehlt.Name}: {kuerzungen.Count} andere Züge gekürzt ({kuerzungen.Values.Count(k => k.Anfang != null)} vorn, {kuerzungen.Values.Count(k => k.LetzterEintrag != null)} hinten)"); // 8.8.7-osm.244
      //return (bleiben, auswahl.Module, auswahl.AlleModule); // 8.8.7-osm.242 // 8.8.7-osm.244
      return (bleiben, auswahl.Module, auswahl.AlleModule, kuerzungen); // 8.8.7-osm.242 // 8.8.7-osm.244
    } // 8.8.7-osm.242
  }
}
