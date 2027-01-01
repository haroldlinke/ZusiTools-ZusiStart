// FahrplanauswahlVergleich.cs - Version: 8.8.7-osm.241 (2027-01-01) - neu: Auswahl ohne ZusiCLIProject laeuft beim Zugstart mit, Unterschiede zu BuildTempTimeTable2 stehen im Log
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using ZusiKlassenLib.Fahrplan;
using ZusiKlassenLib.TimeTable;

namespace ZusiStart.Data
{
  /// <summary>Probelauf vor der Umstellung: gestartet wird weiter mit dem Ergebnis von BuildTempTimeTable2.</summary>
  public static class FahrplanauswahlVergleich
  {
    private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(FahrplanauswahlVergleich));

    /// <summary>Was BuildTempTimeTable2 behalten hat: Zuege als "Gattung Nummer", Module als Zusi-Pfad.</summary>
    public record Ergebnis(List<string> Zuege, List<string> Module);

    /// <summary>Rechnet im Hintergrund, der Zugstart wartet nicht darauf.</summary>
    public static void Starte(Zug ausgewaehlt, TimeTable fahrplan, Startstelle? startstelle, Ergebnis alt)
    {
      // alles, was sich waehrend der Rechnung aendern kann, schon jetzt uebernehmen
      var verweise = fahrplan.Trains.ToList();
      var module = fahrplan.StrModules.Select(m => FahrplanauswahlLader.Modulpfad(m.Datei?.Dateiname)).Where(m => m.Length > 0).Distinct().ToList();
      var optionen = DataManager.Instance.options;
      string lodZuege = DataManager.Instance.LODZugList ?? "";
      int vorlauf = (int)optionen.RO_vorlaufzeit, nachlauf = (int)optionen.RO_nachlaufzeit;
      bool mitModulen = optionen.RO_trainselection_Streckenmodule;

      Task.Run(() =>
      {
        string name = $"{ausgewaehlt.Gattung} {ausgewaehlt.Nummer}";
        try
        {
          var uhr = Stopwatch.StartNew();
          var netz = FahrplanauswahlLader.LadeNetz(module);
          long msModule = uhr.ElapsedMilliseconds;

          uhr.Restart();
          var gelesen = new Zug?[verweise.Count];
          Parallel.For(0, verweise.Count, FahrplanauswahlLader.Parallel, i => gelesen[i] = Lese(verweise[i]));
          var zuege = gelesen.Where(z => z != null).Select(z => z!).ToList();
          long msZuege = uhr.ElapsedMilliseconds;

          uhr.Restart();
          Zug gewaehlt = DataManager.FindeAusgewaehltenZug(ausgewaehlt, zuege) ?? throw new InvalidOperationException("Zug im Fahrplan nicht gefunden");
          var daten = zuege.Select(z => FahrplanauswahlLader.Uebernimm(z, lodZuege, ReferenceEquals(z, gewaehlt) ? startstelle : null)).ToList();
          var neu = Fahrplanauswahl.Berechne(netz, daten[zuege.IndexOf(gewaehlt)], daten, vorlauf, nachlauf);
          long msAuswahl = uhr.ElapsedMilliseconds;

          var neueModule = !mitModulen || neu.AlleModule ? module : module.Where(neu.Module.Contains).ToList();
          var alteModule = alt.Module.Select(m => FahrplanauswahlLader.Modulpfad(m)).ToList();
          var neueZuege = neu.Zuege.Select(z => z.Name).ToList();
          var unterschiede = new[]
          {
            ("Züge nur alt", Ohne(alt.Zuege, neueZuege)), ("Züge nur neu", Ohne(neueZuege, alt.Zuege)),
            ("Module nur alt", Ohne(alteModule, neueModule)), ("Module nur neu", Ohne(neueModule, alteModule)),
          }.Where(u => u.Item2.Count > 0).ToList();

          _log.Info($"Vergleich Fahrplanauswahl {name}: {(unterschiede.Count == 0 ? "gleich" : "UNTERSCHIEDE")}, Züge alt {alt.Zuege.Count} neu {neueZuege.Count}, Module alt {alteModule.Count} neu {neueModule.Count}"
                  + $" (Module lesen {msModule} ms, {zuege.Count} Züge lesen {msZuege} ms, Auswahl {msAuswahl} ms)");
          foreach (var (was, liste) in unterschiede)
            _log.Info($"Vergleich Fahrplanauswahl {name}: {was}: {Kurz(liste)}");
          if (neu.Hinweise.Count > 0)
            _log.Info($"Vergleich Fahrplanauswahl {name}: ohne Weg: {Kurz(neu.Hinweise)}");
        }
        catch (Exception ex)
        {
          _log.Error($"Vergleich Fahrplanauswahl {name} gescheitert (der Zugstart ist nicht betroffen): {ex}");
        }
      });
    }

    private static Zug? Lese(TrainReference verweis)
    {
      if (verweis.Link == null)
        return verweis.Train;
      var datei = new ZugDatei(verweis.Link, verweis.Link.Datei.FullPath);
      datei.Parse();
      return datei.Root;
    }

    /// <summary>a ohne b; mehrfach vorkommende Namen zaehlen einzeln.</summary>
    public static List<string> Ohne(IEnumerable<string> a, IEnumerable<string> b)
    {
      var rest = a.ToList();
      foreach (string s in b)
        rest.Remove(s);
      return rest;
    }

    private static string Kurz(List<string> liste) => string.Join("; ", liste.Take(10)) + (liste.Count > 10 ? $" … ({liste.Count} insgesamt)" : "");
  }
}
