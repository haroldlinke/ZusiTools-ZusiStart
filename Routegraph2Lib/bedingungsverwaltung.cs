// bedingungsverwaltung.cs - Version: 8.8.7-osm.197 (2026-12-27) - Bedingung eines Fahrwegs entfernen
// bedingungsverwaltung.cs - Version: 8.8.7-osm.195 (2026-12-26) - neu: Bedingungsdateien der geladenen Module und Fahrwegsuche (gemeinsam fuer Finder und Fenster "Bedingungen")
//
// Eine Bedingung gehoert in die Datei des Moduls, in dem das Startsignal steht (fahrstr_gen erzeugt je Modul die dort
// beginnenden Fahrstrassen). Nicht gespeicherte Aenderungen bleiben auch beim erneuten Laden der Module erhalten.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using ZusiCLIProject.Routegraph2.Modell;

namespace ZusiCLIProject.Routegraph2
{
  public enum ModulAblage
  {
    Eigenes,
    /// <summary>Offizielles Datenverzeichnis: dort wird nichts gespeichert.</summary>
    Offiziell,
    /// <summary>Ausserhalb der Datenverzeichnisse: Zusi-Pfad unbekannt, fahrstr_gen findet die Weichen nicht.</summary>
    Ausserhalb,
  }

  /// <summary>Eintrag der Modulauswahl.</summary>
  public sealed record ModulZeile(Strecke Strecke, string Name, bool Eigenes);

  public sealed class BedingungsVerwaltung
  {
    private readonly Dictionary<string, BedingungsDatei> m_dateien = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> m_fehler = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<(Strecke.ElementInfo, int), FahrwegErgebnis> m_ergebnisse = new();
    private readonly Dictionary<(Strecke, int), List<Strecke.ElementInfo>> m_starts = new();
    private string m_eigenes = "";
    private string[] m_verzeichnisse = Array.Empty<string>();

    public Streckennetz? Netz { get; private set; }

    /// <summary>Bedingungen wurden geaendert, geladen oder gespeichert.</summary>
    public event Action? Geaendert;

    public void MeldeAenderung() => Geaendert?.Invoke();

    /// <summary>Neues oder neu geladenes Streckennetz uebernehmen.</summary>
    public void SetzeNetz(Streckennetz netz)
    {
      Netz = netz;
      m_ergebnisse.Clear();
      m_starts.Clear();
      m_fehler.Clear();
      m_eigenes = ZusiDaten.EigenesVerzeichnis();
      m_verzeichnisse = ZusiDaten.Verzeichnisse();
      foreach (var pfad in m_dateien.Where(d => !d.Value.Geaendert).Select(d => d.Key).ToList())
        m_dateien.Remove(pfad); // werden bei Bedarf neu gelesen
    }

    //-------------------------------------------------------------------
    // Module und Startsignale
    public ModulAblage AblageVon(Strecke strecke)
    {
      if (Unter(strecke.Vollpfad, m_eigenes))
        return ModulAblage.Eigenes;
      return m_verzeichnisse.Any(v => Unter(strecke.Vollpfad, v)) ? ModulAblage.Offiziell : ModulAblage.Ausserhalb;
    }

    private static bool Unter(string pfad, string verzeichnis)
      => verzeichnis.Length > 0 && pfad.StartsWith(verzeichnis.TrimEnd('\\', '/') + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);

    /// <summary>Alle geladenen Module, die eigenen zuerst.</summary>
    public List<ModulZeile> Module()
      => Netz == null ? new List<ModulZeile>()
         : Netz.Select(kv => new ModulZeile(kv.Value, KurzName(kv.Value), AblageVon(kv.Value) != ModulAblage.Offiziell))
               .OrderByDescending(m => m.Eigenes).ThenBy(m => m.Name, StringComparer.CurrentCultureIgnoreCase).ToList();

    public static string KurzName(Strecke strecke) => Path.GetFileNameWithoutExtension(strecke.Vollpfad);

    /// <summary>Startsignale eines Moduls, nach Namen sortiert.</summary>
    public IReadOnlyList<Strecke.ElementInfo> Startsignale(Strecke strecke, int typ)
    {
      if (!m_starts.TryGetValue((strecke, typ), out var liste))
        m_starts[(strecke, typ)] = liste = FahrwegSuche.Startsignale(strecke, typ)
          .OrderBy(er => SortierSchluessel(er.Signale[0].Beschreibung), StringComparer.CurrentCultureIgnoreCase).ToList();
      return liste;
    }

    /// <summary>Zahlen im Namen der Groesse nach sortieren (N2 vor N10).</summary>
    public static string SortierSchluessel(string name) => Regex.Replace(name, @"\d+", m => m.Value.PadLeft(8, '0'));

    //-------------------------------------------------------------------
    // Fahrwege
    public FahrwegErgebnis Suche(Strecke.ElementInfo start, int typ)
    {
      if (!m_ergebnisse.TryGetValue((start, typ), out var ergebnis))
        m_ergebnisse[(start, typ)] = ergebnis = FahrwegSuche.Suche(start, typ);
      return ergebnis;
    }

    /// <summary>Alle Fahrwege, fuer die eine Bedingung mit diesem Namen gilt.</summary>
    public List<Fahrweg> WegeMitName(Strecke strecke, string name, int typen)
    {
      var result = new List<Fahrweg>();
      foreach (int typ in Typen(typen))
        foreach (var start in Startsignale(strecke, typ))
          if (name.StartsWith(start.Signale[0].Beschreibung + " -> ", StringComparison.Ordinal))
            result.AddRange(Suche(start, typ).Fahrwege.Where(f => f.Name == name));
      return result;
    }

    public static IEnumerable<int> Typen(int typen)
      => new[] { FahrstrTyp.Zug, FahrstrTyp.Anzeige, FahrstrTyp.Rangier }.Where(t => (typen & t) != 0);

    /// <summary>Wertet das Attribut fahrstr_typen wie fahrstr_gen aus (auto = Zug und Anzeige).</summary>
    public static int TypenAus(string fahrstrTypen)
    {
      if (fahrstrTypen.Trim() == "auto")
        return FahrstrTyp.Zug | FahrstrTyp.Anzeige;
      int typen = 0;
      foreach (string s in fahrstrTypen.Split(',').Select(t => t.Trim().ToLowerInvariant()))
      {
        if (s.StartsWith("r", StringComparison.Ordinal))
          typen |= FahrstrTyp.Rangier;
        else if (s.StartsWith("z", StringComparison.Ordinal))
          typen |= FahrstrTyp.Zug;
        else if ((s.StartsWith("a", StringComparison.Ordinal) && s != "auto") || s.StartsWith("l", StringComparison.Ordinal))
          typen |= FahrstrTyp.Anzeige;
      }
      return typen;
    }

    //-------------------------------------------------------------------
    // Bedingungsdateien
    /// <summary>Bedingungsdatei des Moduls (leer, wenn es noch keine gibt); null bei unlesbarer Datei, siehe FehlerVon.</summary>
    public BedingungsDatei? Datei(Strecke strecke)
    {
      if (m_dateien.TryGetValue(strecke.Pfad, out var datei))
        return datei;
      if (m_fehler.ContainsKey(strecke.Pfad))
        return null;
      string pfad = BedingungsDatei.PfadFuer(strecke.Vollpfad);
      try
      {
        return m_dateien[strecke.Pfad] = BedingungsDatei.LadeOderNeu(pfad);
      }
      catch (Exception ex)
      {
        m_fehler[strecke.Pfad] = Path.GetFileName(pfad) + " ist nicht lesbar: " + ex.Message;
        return null;
      }
    }

    public string FehlerVon(Strecke strecke) => m_fehler.TryGetValue(strecke.Pfad, out var text) ? text : "";

    /// <summary>Andere Bedingungsdatei fuer das Modul verwenden.</summary>
    public void SetzeDatei(Strecke strecke, BedingungsDatei datei)
    {
      m_dateien[strecke.Pfad] = datei;
      m_fehler.Remove(strecke.Pfad);
      MeldeAenderung();
    }

    /// <summary>Verwirft Aenderungen und liest die Datei neu.</summary>
    public void LiesNeu(Strecke strecke)
    {
      m_dateien.Remove(strecke.Pfad);
      m_fehler.Remove(strecke.Pfad);
      MeldeAenderung();
    }

    public IEnumerable<(string Modul, BedingungsDatei Datei)> Ungespeicherte
      => m_dateien.Where(d => d.Value.Geaendert).Select(d => (d.Key, d.Value)).ToList();

    public BedingungsStatus Status(Strecke strecke, BedingungsDatei datei, string name)
      => BedingungsDatei.Pruefe(WegeMitName(strecke, name, TypenAus(datei.FahrstrTypen)), datei.Weichen(name) ?? new List<BedingungsWeiche>());

    // 8.8.7-osm.197
    public bool HatBedingung(Fahrweg fahrweg)
      => fahrweg.Start.ParentBuffer.Strecke is { } strecke && Datei(strecke)?.Enthaelt(fahrweg.Name) == true;

    // 8.8.7-osm.197
    /// <summary>Entfernt die Bedingung fuer Start und Ziel dieses Fahrwegs und liefert eine Meldung fuer den Anwender.</summary>
    public string Entferne(Fahrweg fahrweg)
    {
      if (!HatBedingung(fahrweg))
        return "Für diese Verbindung gibt es keine Bedingung.";
      Datei(fahrweg.Start.ParentBuffer.Strecke!)!.Entferne(fahrweg.Name);
      MeldeAenderung();
      return "Bedingung entfernt: fahrstr_gen nimmt wieder den Standardweg.";
    }

    /// <summary>Traegt den Fahrweg als Bedingung ein (oder entfernt eine unnoetige) und liefert eine Meldung fuer den Anwender.</summary>
    public string Uebernimm(Fahrweg fahrweg)
    {
      var strecke = fahrweg.Start.ParentBuffer.Strecke;
      if (strecke == null)
        return "";
      var datei = Datei(strecke);
      if (datei == null)
        return FehlerVon(strecke);
      var wege = Suche(fahrweg.Start, fahrweg.Typ).Fahrwege.Where(f => ReferenceEquals(f.Ziel, fahrweg.Ziel)).ToList();
      if (fahrweg.IstStandard)
      {
        if (!datei.Enthaelt(fahrweg.Name))
          return "Keine Bedingung nötig: Diesen Weg nimmt fahrstr_gen von selbst.";
        datei.Entferne(fahrweg.Name);
        MeldeAenderung();
        return "Bedingung entfernt: Diesen Weg nimmt fahrstr_gen von selbst.";
      }
      var weichen = BedingungsDatei.KennzeichnendeWeichen(fahrweg, wege);
      if (weichen.Count == 0)
        return "Dieser Weg lässt sich nicht über Weichenlagen festlegen (Verzweigung an der Modulgrenze).";
      datei.Setze(fahrweg.Name, weichen.Select(BedingungsWeiche.Von).ToList());
      MeldeAenderung();
      return "Bedingung eingetragen: " + string.Join(", ", weichen.Select(w => w.Name + " Lage " + w.Lage)) + ".";
    }
  }
}
