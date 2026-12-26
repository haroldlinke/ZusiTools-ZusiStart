// bedingungsdatei.cs - Version: 8.8.7-osm.195 (2026-12-26) - neu: Bedingungsdatei von fahrstr_gen lesen, aendern, pruefen und speichern
//
// Aufbau (<Modul>.fahrstr_gen.xml neben der .st3):
//   <Bedingungen alternative_fahrwege="0" flankenschutz="1" fahrstr_typen="auto" keine_deckungssignal_namen_in_fstr_name="0">
//     <Bedingung EinzelFahrstrName="Start -> Ziel">
//       <FahrstrWeiche Ref="827" FahrstrWeichenlage="2"><Datei Dateiname="Routes\...\Modul.st3" NurInfo="1"/></FahrstrWeiche>
//     </Bedingung>
//   </Bedingungen>
// Alle Weichen einer Bedingung muessen im Fahrweg vorkommen; unter den verbleibenden Wegen nimmt fahrstr_gen den ersten.
// Bei mehreren Bedingungen mit demselben Namen zaehlt nur die letzte. Unbekannte Eintraege und Kommentare bleiben erhalten.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace ZusiCLIProject.Routegraph2
{
  /// <summary>Weichenvorgabe in einer Bedingung.</summary>
  public sealed record BedingungsWeiche(int Ref, string Modul, int Lage)
  {
    public bool PasstZu(FahrwegWeiche w)
      => w.Referenz.Nr == Ref && w.Lage == Lage && string.Equals(w.Modul, Modul, StringComparison.OrdinalIgnoreCase); // wie fahrstr_gen

    public static BedingungsWeiche Von(FahrwegWeiche w) => new(w.Referenz.Nr, w.Modul, w.Lage);
  }

  public enum BedingungsStatus
  {
    Ok,
    /// <summary>Die Bedingung waehlt den Weg, der ohnehin genommen wuerde.</summary>
    OhneWirkung,
    /// <summary>Mehrere Wege passen, fahrstr_gen nimmt den ersten.</summary>
    Mehrdeutig,
    /// <summary>Kein Fahrweg erfuellt die Bedingung (fahrstr_gen uebergeht sie mit einer Warnung).</summary>
    PasstNicht,
    /// <summary>Start oder Ziel nicht gefunden (umbenannt oder Nachbarmodul nicht geladen).</summary>
    Unbekannt,
  }

  //---------------------------------------------------------------------
  public sealed class BedingungsDatei
  {
    private XDocument m_doc;

    private BedingungsDatei(string pfad, XDocument doc)
    {
      Pfad = pfad;
      m_doc = doc;
    }

    public string Pfad { get; private set; }
    public bool Geaendert { get; private set; }

    private DateTime m_stand; // Aenderungszeit der Datei beim Lesen/Speichern (MinValue = gab es nicht)
    private static DateTime StandVon(string pfad) => File.Exists(pfad) ? File.GetLastWriteTimeUtc(pfad) : DateTime.MinValue;
    /// <summary>Wurde die Datei seit dem Lesen von einem anderen Programm geaendert?</summary>
    public bool ExternGeaendert => StandVon(Pfad) != m_stand;

    /// <summary>Name der Bedingungsdatei, die fahrstr_gen zu einer .st3 automatisch findet.</summary>
    public static string PfadFuer(string st3)
      => (st3.EndsWith(".st3", StringComparison.OrdinalIgnoreCase) ? st3.Substring(0, st3.Length - 4) : st3) + ".fahrstr_gen.xml";

    public static BedingungsDatei Neu(string pfad)
      => new(pfad, new XDocument(new XElement("Bedingungen",
           new XAttribute("alternative_fahrwege", "0"),
           new XAttribute("flankenschutz", "1"),
           new XAttribute("fahrstr_typen", "auto"),
           new XAttribute("keine_deckungssignal_namen_in_fstr_name", "0"))));

    /// <summary>Liest die Datei; Ausnahme, wenn sie keine Bedingungsdatei ist.</summary>
    public static BedingungsDatei Lade(string pfad)
    {
      var doc = LiesXml(pfad);
      if (doc.Root?.Name.LocalName != "Bedingungen")
        throw new InvalidDataException("Die Datei enthält keine Bedingungen für fahrstr_gen.");
      return new BedingungsDatei(pfad, doc) { m_stand = StandVon(pfad) };
    }

    public static BedingungsDatei LadeOderNeu(string pfad) => File.Exists(pfad) ? Lade(pfad) : Neu(pfad);

    // vor der XML-Deklaration stehen manchmal zwei Byte-Order-Marks (Beispieldatei von fahrstr_gen)
    private static XDocument LiesXml(string pfad)
    {
      byte[] daten = File.ReadAllBytes(pfad);
      int anfang = 0;
      while (daten.Length - anfang >= 6 && daten[anfang] == 0xEF && daten[anfang + 1] == 0xBB && daten[anfang + 2] == 0xBF
             && daten[anfang + 3] == 0xEF)
        anfang += 3;
      using var ms = new MemoryStream(daten, anfang, daten.Length - anfang);
      return XDocument.Load(ms);
    }

    //-------------------------------------------------------------------
    // Kopf der Datei
    private bool Schalter(string name) => (m_doc.Root!.Attribute(name)?.Value ?? "0") != "0";
    private void SetzeAttribut(string name, string wert)
    {
      if ((m_doc.Root!.Attribute(name)?.Value ?? "") == wert)
        return;
      m_doc.Root.SetAttributeValue(name, wert);
      Geaendert = true;
    }

    public bool AlternativeFahrwege { get => Schalter("alternative_fahrwege"); set { if (value != AlternativeFahrwege) SetzeAttribut("alternative_fahrwege", value ? "1" : "0"); } }
    public bool Flankenschutz { get => Schalter("flankenschutz"); set { if (value != Flankenschutz) SetzeAttribut("flankenschutz", value ? "1" : "0"); } }
    public bool KeineDeckungssignalNamen
    {
      get => Schalter("keine_deckungssignal_namen_in_fstr_name");
      set { if (value != KeineDeckungssignalNamen) SetzeAttribut("keine_deckungssignal_namen_in_fstr_name", value ? "1" : "0"); }
    }
    public string FahrstrTypen
    {
      get => m_doc.Root!.Attribute("fahrstr_typen")?.Value ?? "auto";
      set
      {
        string neu = string.IsNullOrWhiteSpace(value) ? "auto" : value.Trim();
        if (neu != FahrstrTypen)
          SetzeAttribut("fahrstr_typen", neu);
      }
    }

    //-------------------------------------------------------------------
    // Bedingungen
    private IEnumerable<XElement> Elemente(string name)
      => m_doc.Root!.Elements("Bedingung").Where(b => (string?)b.Attribute("EinzelFahrstrName") == name);

    public IEnumerable<string> Namen
      => m_doc.Root!.Elements("Bedingung").Select(b => (string?)b.Attribute("EinzelFahrstrName") ?? "").Where(n => n.Length > 0).Distinct();

    public bool Enthaelt(string name) => Elemente(name).Any();

    /// <summary>Weichen der Bedingung (bei doppelten Namen die letzte, wie fahrstr_gen); null, wenn es keine gibt.</summary>
    public List<BedingungsWeiche>? Weichen(string name)
    {
      var b = Elemente(name).LastOrDefault();
      return b?.Elements("FahrstrWeiche").Select(LiesWeiche).ToList();
    }

    private static BedingungsWeiche LiesWeiche(XElement w)
    {
      static int Zahl(XAttribute? a) => int.TryParse(a?.Value, out int z) ? z : 0;
      return new BedingungsWeiche(Zahl(w.Attribute("Ref")), (string?)w.Element("Datei")?.Attribute("Dateiname") ?? "", Zahl(w.Attribute("FahrstrWeichenlage")));
    }

    /// <summary>Setzt die Weichen einer Bedingung; eine vorhandene wird ersetzt, eine leere Liste entfernt sie.</summary>
    public void Setze(string name, IReadOnlyCollection<BedingungsWeiche> weichen)
    {
      if (weichen.Count == 0)
      {
        Entferne(name);
        return;
      }
      if (Weichen(name) is { } bisher && bisher.SequenceEqual(weichen))
        return;
      var vorhanden = Elemente(name).ToList();
      XElement b;
      if (vorhanden.Count > 0)
      {
        b = vorhanden[^1];
        foreach (var doppelt in vorhanden.Take(vorhanden.Count - 1)) // wurden von fahrstr_gen ohnehin nicht beachtet
          doppelt.Remove();
        b.Elements("FahrstrWeiche").Remove();
      }
      else
      {
        b = new XElement("Bedingung", new XAttribute("EinzelFahrstrName", name));
        m_doc.Root!.Add(b);
      }
      foreach (var w in weichen)
        b.Add(new XElement("FahrstrWeiche", new XAttribute("Ref", w.Ref), new XAttribute("FahrstrWeichenlage", w.Lage),
                new XElement("Datei", new XAttribute("Dateiname", w.Modul), new XAttribute("NurInfo", "1"))));
      Geaendert = true;
    }

    public void Entferne(string name)
    {
      var vorhanden = Elemente(name).ToList();
      foreach (var b in vorhanden)
        b.Remove();
      Geaendert |= vorhanden.Count > 0;
    }

    //-------------------------------------------------------------------
    // Speichern
    /// <summary>Inhalt, wie er gespeichert wird (fuer die Vorschau).</summary>
    public string AlsText()
    {
      using var ms = new MemoryStream();
      Schreibe(ms);
      return Encoding.UTF8.GetString(ms.ToArray());
    }

    private void Schreibe(Stream ziel)
    {
      var einstellungen = new XmlWriterSettings { Indent = true, IndentChars = "  ", NewLineChars = "\r\n", Encoding = new UTF8Encoding(false) };
      using var w = XmlWriter.Create(ziel, einstellungen);
      m_doc.Save(w);
    }

    /// <summary>Speichert (bisheriger Stand als .bak). Mit pfad: unter neuem Namen.</summary>
    public void Speichere(string? pfad = null)
    {
      pfad ??= Pfad;
      string tmp = pfad + ".tmp";
      using (var fs = new FileStream(tmp, FileMode.Create, FileAccess.Write))
        Schreibe(fs);
      if (File.Exists(pfad))
        File.Copy(pfad, pfad + ".bak", overwrite: true);
      File.Move(tmp, pfad, overwrite: true);
      Pfad = pfad;
      m_stand = StandVon(pfad);
      Geaendert = false;
    }

    //-------------------------------------------------------------------
    // Auswertung wie in fahrstr_gen
    /// <summary>Fahrwege, die alle Weichen der Bedingung enthalten.</summary>
    public static List<Fahrweg> Filtere(IEnumerable<Fahrweg> fahrwege, IReadOnlyCollection<BedingungsWeiche> weichen)
      => fahrwege.Where(f => weichen.All(b => f.Weichen.Any(b.PasstZu))).ToList();

    /// <summary>Welchen Weg richtet fahrstr_gen ein? wege = alle Wege von einem Start zu einem Ziel in Suchreihenfolge.</summary>
    public static Fahrweg? Wirksam(IReadOnlyList<Fahrweg> wege, IReadOnlyCollection<BedingungsWeiche>? weichen)
      => (weichen == null ? null : Filtere(wege, weichen).FirstOrDefault()) ?? wege.FirstOrDefault();

    /// <summary>Prueft eine Bedingung gegen alle Fahrwege mit passendem Namen (auch mehrere Start-/Zielpaare oder Typen).</summary>
    public static BedingungsStatus Pruefe(IEnumerable<Fahrweg> fahrwegeMitName, IReadOnlyCollection<BedingungsWeiche> weichen)
    {
      var gruppen = fahrwegeMitName.GroupBy(f => (f.Start, f.Ziel, f.Typ)).Select(g => g.ToList()).ToList();
      if (gruppen.Count == 0)
        return BedingungsStatus.Unbekannt;
      var treffer = gruppen.Select(g => (Wege: g, Passend: Filtere(g, weichen))).Where(t => t.Passend.Count > 0).ToList();
      if (treffer.Count == 0)
        return BedingungsStatus.PasstNicht;
      if (treffer.Any(t => t.Passend.Count > 1))
        return BedingungsStatus.Mehrdeutig;
      return treffer.All(t => ReferenceEquals(t.Passend[0], t.Wege[0])) ? BedingungsStatus.OhneWirkung : BedingungsStatus.Ok;
    }

    /// <summary>
    /// Moeglichst wenige Weichen, die den Fahrweg unter allen Wegen zum selben Ziel eindeutig machen. Leer, wenn es nur
    /// einen Weg gibt oder keine Auswahl ihn eindeutig macht (Verzweigung an der Modulgrenze).
    /// </summary>
    public static List<FahrwegWeiche> KennzeichnendeWeichen(Fahrweg fahrweg, IEnumerable<Fahrweg> wegeZumZiel)
    {
      var andere = wegeZumZiel.Where(f => !ReferenceEquals(f, fahrweg)).ToList();
      if (andere.Count == 0)
        return new List<FahrwegWeiche>();
      // je Weiche: welche anderen Wege schliesst sie aus?
      var kandidaten = fahrweg.Weichen
        .Select(w => (Weiche: w, Aus: andere.Where(f => !f.Weichen.Any(w.GleicheStellung)).ToHashSet()))
        .Where(k => k.Aus.Count > 0)
        .ToList();

      foreach (var k in kandidaten)
        if (k.Aus.Count == andere.Count)
          return new List<FahrwegWeiche> { k.Weiche };
      for (int i = 0; i < kandidaten.Count; i++)
        for (int j = i + 1; j < kandidaten.Count; j++)
          if (kandidaten[i].Aus.Count + kandidaten[j].Aus.Count >= andere.Count
              && andere.All(f => kandidaten[i].Aus.Contains(f) || kandidaten[j].Aus.Contains(f)))
            return new List<FahrwegWeiche> { kandidaten[i].Weiche, kandidaten[j].Weiche };

      // mehr als zwei noetig: schrittweise die Weiche mit den meisten zusaetzlichen Ausschluessen
      var offen = new HashSet<Fahrweg>(andere);
      var gewaehlt = new List<FahrwegWeiche>();
      while (offen.Count > 0)
      {
        var beste = kandidaten.OrderByDescending(k => k.Aus.Count(offen.Contains)).FirstOrDefault();
        if (beste.Weiche == null || !beste.Aus.Any(offen.Contains))
          return new List<FahrwegWeiche>(); // nicht eindeutig unterscheidbar
        offen.ExceptWith(beste.Aus);
        gewaehlt.Add(beste.Weiche);
      }
      return fahrweg.Weichen.Where(gewaehlt.Contains).ToList(); // Reihenfolge im Fahrweg
    }
  }
}
