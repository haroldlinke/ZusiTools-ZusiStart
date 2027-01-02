// StartAbSignal.cs - Version: 8.8.7-osm.252 (2027-01-02) - Die Fahrt kann auch nach dem Wenden beginnen
// StartAbSignal.cs - Version: 8.8.7-osm.251 (2027-01-01) - Startfahrstrasse nicht mehr ueber das Gegengleis
// StartAbSignal.cs - Version: 8.8.7-osm.246 (2027-01-01) - Speichern auch fuer den Buchfahrplan
// StartAbSignal.cs - Version: 8.8.7-osm.245 (2027-01-01) - Abschnitt fahren: Der Zug kann auch frueher enden (Fahrtdauer begrenzen)
// StartAbSignal.cs - Version: 8.8.7-osm.244 (2027-01-01) - auch die anderen Zuege im temporaeren Fahrplan kuerzen
// StartAbSignal.cs - Version: 8.8.7-osm.236 (2026-12-31) - Aufgleiszeit der Startstelle fuer die Fahrplan-Optimierung
// StartAbSignal.cs - Version: 8.8.7-osm.235 (2026-12-30) - Startstellen unterscheiden: Halt am Signal oder Durchfahrt (Start im Fahren)
// StartAbSignal.cs - Version: 8.8.7-osm.234 (2026-12-30) - Zuege im temporaeren Fahrplan heissen <trn> statt <Zug>
// StartAbSignal.cs - Version: 8.8.7-osm.233 (2026-12-30) - neu: Fahrt ab einem Signal im Zuglauf starten (Zug im temporaeren Fahrplan kuerzen)
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace ZusiStart.Data
{
  /// <summary>Eine Fahrstrasse, ueber die ein Zug aufgleisen kann (Name "Start -> Ziel" aus der .st3).</summary>
  public record Startfahrstrasse(string Name, double Laenge);

  /// <summary>Ein Signal im Zuglauf, vor dem der Zug starten kann.</summary>
  /// <param name="ErsterEintrag">Index des ersten Fahrplaneintrags, der erhalten bleibt</param>
  /// <param name="Fahrstrasse">Startfahrstrasse; der Zug steht vor ihrem Zielsignal</param>
  /// <param name="Halt">Der Zug haelt hier laut Fahrplan und steht dann vor dem Signal; sonst faehrt er beim Start schon</param>
  //public record Startstelle(int ErsterEintrag, string Betriebsstelle, string Signal, DateTime Zeit, string Fahrstrasse, bool ZuKurz) // 8.8.7-osm.235
  public record Startstelle(int ErsterEintrag, string Betriebsstelle, string Signal, DateTime Zeit, string Fahrstrasse, bool ZuKurz, bool Halt) // 8.8.7-osm.235
  {
    /// <summary>Ankunft am ersten Eintrag; Durchfahrten haben keine und gleisen eine Minute vorher auf.</summary> // 8.8.7-osm.236
    public DateTime Aufgleiszeit => Halt ? Zeit : Zeit.AddMinutes(-1); // 8.8.7-osm.236
    public string ZeitText => Zeit.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
    //public string StartText => Halt ? "steht vor dem Signal" : "fahrend ab " + Fahrstrasse.Substring(0, Fahrstrasse.IndexOf(" -> ", StringComparison.Ordinal)); // 8.8.7-osm.235 // 8.8.7-osm.245
    //public string StartText => ErsterEintrag == 0 ? "wie im Fahrplan" : Halt ? "steht vor dem Signal" : "fahrend ab " + Fahrstrasse.Substring(0, Fahrstrasse.IndexOf(" -> ", StringComparison.Ordinal)); // 8.8.7-osm.245 // 8.8.7-osm.252
    public string StartText => ErsterEintrag == 0 ? "wie im Fahrplan" : (Halt ? "steht vor dem Signal" : "fahrend ab " + Fahrstrasse.Substring(0, Fahrstrasse.IndexOf(" -> ", StringComparison.Ordinal))) + (NachWende ? " (nach dem Wenden)" : ""); // 8.8.7-osm.252
    /// <summary>Der Zug hat vorher mindestens einmal gewendet.</summary> // 8.8.7-osm.252
    public bool NachWende { get; init; } // 8.8.7-osm.252
    public string Hinweis => ZuKurz ? "Fahrstraße kürzer als der Zug" : "";
  }

  /// <summary>Ein Eintrag im Zuglauf, an dem die Fahrt frueher enden kann. Der Zug bleibt vor dem Signal stehen, weil danach nichts mehr im Fahrplan steht.</summary> // 8.8.7-osm.245
  /// <param name="LetzterEintrag">Index des letzten Fahrplaneintrags, der erhalten bleibt</param> // 8.8.7-osm.245
  /// <param name="Halt">planmaessiger Halt, sonst ein Signal unterwegs</param> // 8.8.7-osm.245
  /// <param name="Dauer">ab der Abfahrt am Beginn der Fahrt</param> // 8.8.7-osm.245
  /// <param name="Fahrplanende">Der Zug faehrt bis zum letzten Eintrag, es ist nichts zu kuerzen.</param> // 8.8.7-osm.245
  public record Endstelle(int LetzterEintrag, string Betriebsstelle, string Signal, DateTime Zeit, bool Halt, TimeSpan Dauer, bool Fahrplanende) // 8.8.7-osm.245
  { // 8.8.7-osm.245
    public string ZeitText => Zeit.ToString("HH:mm:ss", CultureInfo.InvariantCulture); // 8.8.7-osm.245
    public string DauerText => $"{Math.Round(Dauer.TotalMinutes)} min"; // 8.8.7-osm.245
    public string EndeText => Fahrplanende ? "Ende des Fahrplans" : Halt ? "Halt laut Fahrplan" : "Signal auf der Strecke"; // 8.8.7-osm.245
  } // 8.8.7-osm.245

  /// <summary>
  /// Fahrt ab einem Signal: Zusi kann nicht zurueckspringen. Stattdessen bekommt der Zug im temporaeren Fahrplan eine andere
  /// Startfahrstrasse, und die Fahrplaneintraege davor entfallen. Massgeblich ist das ZIEL der Startfahrstrasse:
  /// Mit "Kohlscheid A -> Kohlscheid E1" steht der Zug vor E1 (in Zusi ausprobiert am 30.12.2026).
  /// Haelt der Zug am Ziel nicht, faehrt er schon ab dem Anfang der Startfahrstrasse: mit "Abzw Richterich K -> Kohlscheid A" // 8.8.7-osm.235
  /// beginnt er im Fahren am Abzw Richterich und kommt am Fahrt zeigenden Signal A vorbei (ebenso ausprobiert). // 8.8.7-osm.235
  /// </summary>
  public static class StartAbSignal
  {
    private const string Pfeil = " -> ";
    private const string Aufgleispunkt = "Aufgleispunkt";
    private const string Zeitformat = "yyyy-MM-dd HH:mm:ss";

    /// <summary>Liest nur die Zugfahrstrassen eines Streckenmoduls (.st3).</summary>
    public static List<Startfahrstrasse> LeseFahrstrassen(Stream st3)
    {
      var liste = new List<Startfahrstrasse>();
      using var reader = XmlReader.Create(st3, new XmlReaderSettings { IgnoreComments = true, IgnoreWhitespace = true, DtdProcessing = DtdProcessing.Prohibit });
      while (reader.Read())
      {
        if (reader.NodeType != XmlNodeType.Element || reader.Name != "Fahrstrasse")
          continue;
        string? name = reader.GetAttribute("FahrstrName");
        string? typ = reader.GetAttribute("FahrstrTyp");
        if (string.IsNullOrEmpty(name) || (typ != null && typ != "TypZug"))
          continue;
        double.TryParse(reader.GetAttribute("Laenge"), NumberStyles.Float, CultureInfo.InvariantCulture, out double laenge);
        liste.Add(new Startfahrstrasse(name, laenge));
      }
      return liste;
    }

    /// <summary>Streckenmodule (.st3) eines Fahrplans, relativ zum Zusi-Datenordner.</summary>
    public static List<string> Streckenmodule(XDocument fpn)
      => fpn.Descendants("StrModul").Elements("Datei").Select(d => (string?)d.Attribute("Dateiname") ?? "")
            .Where(d => d.EndsWith(".st3", StringComparison.OrdinalIgnoreCase)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

    // Eingebettete Zuege stehen in Zusi-Dateien als <Zug>, im optimierten temporaeren Fahrplan aber als <trn>
    private static bool IstZug(XElement e) => e.Name == "Zug" || e.Name == "trn"; // 8.8.7-osm.234

    /// <summary>Alle Zuege mit dieser Gattung und Nummer; Verweise auf Zugdateien haben keine Nummer und zaehlen nicht.</summary>
    public static IEnumerable<XElement> Zuege(XDocument dokument, string? gattung, string? nummer)
      //=> dokument.Descendants("Zug").Where(z => ((string?)z.Attribute("Nummer") ?? "") == (nummer ?? "") // 8.8.7-osm.234
      => dokument.Descendants().Where(z => IstZug(z) && ((string?)z.Attribute("Nummer") ?? "") == (nummer ?? "") // 8.8.7-osm.234
                                             && ((string?)z.Attribute("Gattung") ?? "") == (gattung ?? "")
                                             && z.Elements("FahrplanEintrag").Any());

    /// <summary>Abfahrt des ersten Eintrags, der eine hat (wie Zug.Aufgleiszeit), sonst dessen Ankunft.</summary>
    public static DateTime? Startzeit(XElement zug)
      => zug.Elements("FahrplanEintrag").Select(e => Zeit(e, "Abf")).FirstOrDefault(z => z != null)
      ?? zug.Elements("FahrplanEintrag").Select(e => Zeit(e, "Ank")).FirstOrDefault(z => z != null);

    /// <summary>Alle Signale im Zuglauf, vor denen der Zug starten kann, in der Reihenfolge der Fahrt.</summary>
    public static List<Startstelle> Ermittle(XElement zug, IEnumerable<Startfahrstrasse> fahrstrassen)
    {
      var nachZiel = fahrstrassen.Where(f => f.Name.Contains(Pfeil)).DistinctBy(f => f.Name).ToLookup(f => Ziel(f.Name));
      var eintraege = zug.Elements("FahrplanEintrag").ToList();
      double.TryParse((string?)zug.Attribute("FplZuglaenge"), NumberStyles.Float, CultureInfo.InvariantCulture, out double zuglaenge);
      var stellen = new List<Startstelle>();
      var vorherige = new List<string>();       // Signale des vorigen Eintrags mit Signal
      var vorgegeben = new HashSet<string>();   // dort vorgeschriebene Fahrstrassen
      for (int i = 0; i < eintraege.Count; i++)
      {
        if (i > 0 && AendertZugverband(eintraege[i - 1])) // nach dem Wenden geht es in die andere Richtung weiter // 8.8.7-osm.252
        { // 8.8.7-osm.252
          vorherige = new(); // 8.8.7-osm.252
          vorgegeben = new(); // 8.8.7-osm.252
        } // 8.8.7-osm.252
        var signale = Signale(eintraege[i]);
        if (signale.Count == 0)
          continue;
        string betrst = Betriebsstelle(eintraege[i]);

        // Der Halt am Bahnsteig steht oft als eigener Eintrag ohne Signal davor und gehoert dann dazu
        int erster = i;
        while (erster > 0 && Betriebsstelle(eintraege[erster - 1]) == betrst && Signale(eintraege[erster - 1]).Count == 0)
          erster--;
        //// Nach dem Wenden, Kuppeln oder Abhaengen passt der Zugverband vom Start nicht mehr // 8.8.7-osm.252
        //if (eintraege.Take(erster).Any(AendertZugverband)) // 8.8.7-osm.252
          //break; // 8.8.7-osm.252
        // Gewendet wird auch an einem Halt ohne Signal, wenn das Signal dazu erst im naechsten Eintrag steht // 8.8.7-osm.252
        var vorDemSignal = eintraege.Take(i).ToList(); // 8.8.7-osm.252
        if (vorDemSignal.Any(e => AendertZugverband(e) && Verbandsaktion(e) is not (Wenden or Fuehrerstandswechsel))) // 8.8.7-osm.252
          break; // unbekannte Aktion, der Zugverband danach ist nicht bekannt // 8.8.7-osm.252
        bool nachWende = vorDemSignal.Any(AendertZugverband); // 8.8.7-osm.252

        DateTime? zeit = Zeit(eintraege[erster], "Ank") ?? Zeit(eintraege[erster], "Abf");
        if (erster > 0 && zeit != null)
        {
          foreach (string signal in signale)
          {
            string ziel = betrst + " " + signal;
            var beste = nachZiel[Schluessel(ziel)]
              .OrderBy(f => ZuKurz(f, zuglaenge))
              .ThenBy(f => Rang(f.Name, vorherige, vorgegeben))
              .ThenBy(f => !f.Name.EndsWith(Pfeil + ziel, StringComparison.Ordinal)) // "Kassel Hbf A (Kbd)" ist ein anderes Signal als "Kassel Hbf A" // 8.8.7-osm.251
              .ThenBy(f => f.Name, StringComparer.Ordinal)
              .FirstOrDefault();
            if (beste != null)
              //stellen.Add(new Startstelle(erster, betrst, signal, zeit.Value, beste.Name, ZuKurz(beste, zuglaenge))); // 8.8.7-osm.235
              //stellen.Add(new Startstelle(erster, betrst, signal, zeit.Value, beste.Name, ZuKurz(beste, zuglaenge), Zeit(eintraege[erster], "Ank") != null)); // 8.8.7-osm.235 // 8.8.7-osm.252
              stellen.Add(new Startstelle(erster, betrst, signal, zeit.Value, beste.Name, ZuKurz(beste, zuglaenge), Zeit(eintraege[erster], "Ank") != null) { NachWende = nachWende }); // 8.8.7-osm.235 // 8.8.7-osm.252
          }
        }
        vorherige = signale.Select(s => Schluessel(betrst + " " + s)).ToList();
        vorgegeben = eintraege[i].Elements("FahrplanFahrstrasseEintrag").Select(f => (string?)f.Attribute("FahrplanFahrstrasse") ?? "").ToHashSet();
      }
      return stellen;
    }

    /// <summary>Der Start wie im Fahrplan, als Zeile fuer die Auswahl (ErsterEintrag = 0).</summary> // 8.8.7-osm.245
    public static Startstelle? NormalerStart(XElement zug) // 8.8.7-osm.245
    { // 8.8.7-osm.245
      var erster = zug.Element("FahrplanEintrag"); // 8.8.7-osm.245
      return erster != null && (Zeit(erster, "Abf") ?? Zeit(erster, "Ank")) is { } zeit // 8.8.7-osm.245
        ? new Startstelle(0, Betriebsstelle(erster), string.Join("/", Signale(erster)), zeit, (string?)zug.Attribute("FahrstrName") ?? "", false, true) : null; // 8.8.7-osm.245
    } // 8.8.7-osm.245

    /// <summary>Alle Stellen, an denen die Fahrt enden kann, wenn sie mit diesem Eintrag beginnt; zuletzt das Ende des Fahrplans.</summary> // 8.8.7-osm.245
    public static List<Endstelle> ErmittleEnden(XElement zug, int ersterEintrag = 0) // 8.8.7-osm.245
    { // 8.8.7-osm.245
      var eintraege = zug.Elements("FahrplanEintrag").ToList(); // 8.8.7-osm.245
      var enden = new List<Endstelle>(); // 8.8.7-osm.245
      int start = eintraege.FindIndex(ersterEintrag, e => Signale(e).Count > 0); // bis hierher gehoert alles zum Startbahnhof // 8.8.7-osm.245
      if (start < 0 || (Zeit(eintraege[ersterEintrag], "Abf") ?? Zeit(eintraege[start], "Abf") ?? Zeit(eintraege[ersterEintrag], "Ank")) is not { } abfahrt) // 8.8.7-osm.245
        return enden; // 8.8.7-osm.245
      int letzter = eintraege.Count - 1; // 8.8.7-osm.245
      for (int i = start + 1; i < letzter; i++) // 8.8.7-osm.245
      { // 8.8.7-osm.245
        var eintrag = eintraege[i]; // 8.8.7-osm.245
        string betrst = Betriebsstelle(eintrag); // 8.8.7-osm.245
        DateTime? ank = Zeit(eintrag, "Ank"); // 8.8.7-osm.245
        // Nach dem Wenden steht derselbe Halt noch einmal im Fahrplan // 8.8.7-osm.245
        if (ank != null && Betriebsstelle(eintraege[i - 1]) == betrst && Zeit(eintraege[i - 1], "Ank") == ank) // 8.8.7-osm.245
          continue; // 8.8.7-osm.245
        // Das Signal zum Halt am Bahnsteig steht oft erst im naechsten Eintrag und gehoert dann dazu // 8.8.7-osm.245
        int mitSignal = i; // 8.8.7-osm.245
        while (ank != null && Signale(eintraege[mitSignal]).Count == 0 && !AendertZugverband(eintraege[mitSignal]) // 8.8.7-osm.245
               && mitSignal < letzter && Betriebsstelle(eintraege[mitSignal + 1]) == betrst) // 8.8.7-osm.245
          mitSignal++; // 8.8.7-osm.245
        if (mitSignal == letzter) // 8.8.7-osm.245
          break; // der letzte Halt gehoert zum Ende des Fahrplans // 8.8.7-osm.245
        if (Signale(eintraege[mitSignal]).Count == 0 || (ank ?? Zeit(eintrag, "Abf")) is not { } zeit) // 8.8.7-osm.245
          continue; // 8.8.7-osm.245
        enden.Add(new Endstelle(mitSignal, betrst, string.Join("/", Signale(eintraege[mitSignal])), zeit, ank != null, zeit - abfahrt, false)); // 8.8.7-osm.245
        i = mitSignal; // 8.8.7-osm.245
      } // 8.8.7-osm.245
      if (letzter > start && (Zeit(eintraege[letzter], "Ank") ?? Zeit(eintraege[letzter], "Abf")) is { } ende) // 8.8.7-osm.245
        enden.Add(new Endstelle(letzter, Betriebsstelle(eintraege[letzter]), string.Join("/", Signale(eintraege[letzter])), ende, true, ende - abfahrt, true)); // 8.8.7-osm.245
      return enden; // 8.8.7-osm.245
    } // 8.8.7-osm.245

    /// <summary> // 8.8.7-osm.245
    /// Ende fuer eine gewuenschte Fahrtdauer: der Halt, der ihr am naechsten liegt. Weicht er um mehr als ein Viertel ab, das naechstliegende Signal. // 8.8.7-osm.245
    /// </summary> // 8.8.7-osm.245
    public static Endstelle? SchlageEndeVor(IReadOnlyCollection<Endstelle> enden, int minuten) // 8.8.7-osm.245
    { // 8.8.7-osm.245
      if (enden.Count == 0 || enden.Last().Dauer.TotalMinutes <= minuten) // 8.8.7-osm.245
        return enden.LastOrDefault(); // 8.8.7-osm.245
      double Abweichung(Endstelle e) => Math.Abs(e.Dauer.TotalMinutes - minuten); // 8.8.7-osm.245
      var halt = enden.Where(e => e.Halt).MinBy(Abweichung); // 8.8.7-osm.245
      return halt != null && Abweichung(halt) <= minuten / 4.0 ? halt : enden.MinBy(Abweichung); // 8.8.7-osm.245
    } // 8.8.7-osm.245

    /// <summary>Kuerzt den Zug vorn und hinten. false = Zug passt nicht, er bleibt dann unveraendert.</summary> // 8.8.7-osm.245
    public static bool Kuerze(XElement zug, Startstelle? stelle, Endstelle? ende) // 8.8.7-osm.245
    { // 8.8.7-osm.245
      var eintraege = zug.Elements("FahrplanEintrag").ToList(); // 8.8.7-osm.245
      if (ende != null) // 8.8.7-osm.245
      { // 8.8.7-osm.245
        if (ende.LetzterEintrag >= eintraege.Count || ende.LetzterEintrag <= (stelle?.ErsterEintrag ?? 0)) // 8.8.7-osm.245
          return false; // 8.8.7-osm.245
        var e = eintraege[ende.LetzterEintrag]; // 8.8.7-osm.245
        if (Betriebsstelle(e) != ende.Betriebsstelle || string.Join("/", Signale(e)) != ende.Signal) // 8.8.7-osm.245
          return false; // 8.8.7-osm.245
      } // 8.8.7-osm.245
      if (stelle != null ? !Kuerze(zug, stelle) : ende == null) // 8.8.7-osm.245
        return false; // 8.8.7-osm.245
      if (ende == null) // 8.8.7-osm.245
        return true; // 8.8.7-osm.245
      Entferne(eintraege.Skip(ende.LetzterEintrag + 1)); // 8.8.7-osm.245
      var letzter = eintraege[ende.LetzterEintrag]; // 8.8.7-osm.245
      // Wie in den mitgelieferten Fahrplaenen hat der letzte Eintrag Ankunft und Abfahrt; gewendet oder gekuppelt wird dort nicht mehr // 8.8.7-osm.245
      if (letzter.Attribute("Ank") == null) // 8.8.7-osm.245
        letzter.SetAttributeValue("Ank", (string?)letzter.Attribute("Abf")); // 8.8.7-osm.245
      letzter.Attributes().Where(a => a.Name.LocalName.StartsWith("FzgVerband", StringComparison.Ordinal)).Remove(); // 8.8.7-osm.245
      return true; // 8.8.7-osm.245
    } // 8.8.7-osm.245

    private static void Entferne(IEnumerable<XElement> eintraege) // 8.8.7-osm.245
    { // 8.8.7-osm.245
      foreach (var e in eintraege) // 8.8.7-osm.245
      { // 8.8.7-osm.245
        if (e.NextNode is XText leer && string.IsNullOrWhiteSpace(leer.Value)) // 8.8.7-osm.245
          leer.Remove(); // 8.8.7-osm.245
        e.Remove(); // 8.8.7-osm.245
      } // 8.8.7-osm.245
    } // 8.8.7-osm.245

    /// <summary>Kuerzt den Zug, sodass er vor dem Signal der Startstelle steht. false = Zug passt nicht zur Startstelle.</summary>
    //public static bool Kuerze(XElement zug, Startstelle stelle) // 8.8.7-osm.244
    /// <param name="aufgleiszeit">ersetzt die Ankunft am ersten Eintrag</param> // 8.8.7-osm.244
    public static bool Kuerze(XElement zug, Startstelle stelle, DateTime? aufgleiszeit = null) // 8.8.7-osm.244
    {
      var eintraege = zug.Elements("FahrplanEintrag").ToList();
      if (stelle.ErsterEintrag <= 0 || stelle.ErsterEintrag >= eintraege.Count)
        return false;
      XElement erster = eintraege[stelle.ErsterEintrag];
      XElement? mitSignal = eintraege.Skip(stelle.ErsterEintrag).FirstOrDefault(e => Signale(e).Count > 0);
      if (Betriebsstelle(erster) != stelle.Betriebsstelle || mitSignal == null || !Signale(mitSignal).Contains(stelle.Signal)
          || (Zeit(erster, "Ank") ?? Zeit(erster, "Abf")) != stelle.Zeit)
        return false;

      // Wendet der Zug vor dem Startsignal, beginnt er erst danach // 8.8.7-osm.252
      var vorDemSignal = eintraege.TakeWhile(e => e != mitSignal).ToList(); // 8.8.7-osm.252
      bool drehen = vorDemSignal.Count(e => Verbandsaktion(e) == Fuehrerstandswechsel) % 2 == 1; // 8.8.7-osm.252
      foreach (var e in vorDemSignal) // 8.8.7-osm.252
        e.Attributes().Where(a => a.Name.LocalName.StartsWith("FzgVerband", StringComparison.Ordinal)).Remove(); // 8.8.7-osm.252
      foreach (var e in eintraege.Take(stelle.ErsterEintrag))
      {
        if (e.NextNode is XText leer && string.IsNullOrWhiteSpace(leer.Value))
          leer.Remove();
        e.Remove();
      }
      // Durchfahrten haben nur eine Abfahrtzeit, der erste Eintrag eines Zuges hat auch eine Ankunft: eine Minute vorher aufgleisen
      if (Zeit(erster, "Ank") == null && Zeit(erster, "Abf") is DateTime abfahrt)
        erster.SetAttributeValue("Ank", abfahrt.AddMinutes(-1).ToString(Zeitformat, CultureInfo.InvariantCulture));
      if (aufgleiszeit is { } auf) // 8.8.7-osm.244
        erster.SetAttributeValue("Ank", auf.ToString(Zeitformat, CultureInfo.InvariantCulture)); // 8.8.7-osm.244

      zug.SetAttributeValue("FahrstrName", stelle.Fahrstrasse);
      zug.SetAttributeValue("spAnfang", null);         // galt fuer die alte Startfahrstrasse // 8.8.7-osm.235
      zug.SetAttributeValue("StartVorschubweg", null); // ebenso
      zug.Elements("Aufgleisreferenz").Remove();       // ebenso
      if (drehen) // 8.8.7-osm.252
        ZugDrehen.Drehe(zug); // 8.8.7-osm.252
      return true;
    }

    /// <summary>Kuerzt den Zug in den Dateien des temporaeren Fahrplans. Ausnahme, wenn er in keiner davon gefunden wurde.</summary>
    //public static void KuerzeDateien(IEnumerable<string> dateien, string? gattung, string? nummer, Startstelle stelle) // 8.8.7-osm.245
    public static void KuerzeDateien(IEnumerable<string> dateien, string? gattung, string? nummer, Startstelle? stelle, Endstelle? ende = null) // 8.8.7-osm.245
    {
      bool gefunden = false;
      foreach (string datei in dateien.Where(d => !string.IsNullOrEmpty(d)).Distinct(StringComparer.OrdinalIgnoreCase).Where(File.Exists))
      {
        var dokument = XDocument.Load(datei, LoadOptions.PreserveWhitespace);
        //XElement? zug = Zuege(dokument, gattung, nummer).FirstOrDefault(z => Kuerze(z, stelle)); // 8.8.7-osm.245
        XElement? zug = Zuege(dokument, gattung, nummer).FirstOrDefault(z => Kuerze(z, stelle, ende)); // 8.8.7-osm.245
        if (zug == null)
          continue;
        gefunden = true;
        // Faehrt der Zug allein, muss Zusi nicht erst ab der alten Startzeit vorspulen
        XElement? fahrplan = dokument.Root?.Element("Fahrplan");
        //if (fahrplan?.Attribute("AnfangsZeit") != null && fahrplan.Elements("Zug").Count() == 1 // 8.8.7-osm.234
        //if (fahrplan?.Attribute("AnfangsZeit") != null && fahrplan.Elements().Count(IstZug) == 1 // 8.8.7-osm.234 // 8.8.7-osm.245
        if (stelle != null && fahrplan?.Attribute("AnfangsZeit") != null && fahrplan.Elements().Count(IstZug) == 1 // 8.8.7-osm.245
            && Zeit(zug.Element("FahrplanEintrag")!, "Ank") is DateTime start)
          fahrplan.SetAttributeValue("AnfangsZeit", start.ToString(Zeitformat, CultureInfo.InvariantCulture));
        //using var writer = XmlWriter.Create(datei, new XmlWriterSettings { Encoding = new UTF8Encoding(true), Indent = false, NewLineHandling = NewLineHandling.None }); // 8.8.7-osm.244
        //dokument.Save(writer); // 8.8.7-osm.244
        Speichere(dokument, datei); // 8.8.7-osm.244
      }
      if (!gefunden)
        throw new InvalidOperationException($"Zug {gattung} {nummer} wurde im temporären Fahrplan nicht gefunden und konnte nicht gekürzt werden.");
    }

    //private static void Speichere(XDocument dokument, string datei) // 8.8.7-osm.244 // 8.8.7-osm.246
    public static void Speichere(XDocument dokument, string datei) // 8.8.7-osm.246
    { // 8.8.7-osm.244
      using var writer = XmlWriter.Create(datei, new XmlWriterSettings { Encoding = new UTF8Encoding(true), Indent = false, NewLineHandling = NewLineHandling.None }); // 8.8.7-osm.244
      dokument.Save(writer); // 8.8.7-osm.244
    } // 8.8.7-osm.244

    /// <summary>Kuerzt andere Zuege in einer Datei des temporaeren Fahrplans. Ergebnis: die Zuege, die dort nicht passend gefunden wurden.</summary> // 8.8.7-osm.244
    public static List<string> KuerzeAndere(string datei, IEnumerable<(string? Gattung, string? Nummer, Zugkuerzung Kuerzung)> zuege) // 8.8.7-osm.244
    { // 8.8.7-osm.244
      var dokument = XDocument.Load(datei, LoadOptions.PreserveWhitespace); // 8.8.7-osm.244
      var fehlend = new List<string>(); // 8.8.7-osm.244
      var fertig = new HashSet<XElement>(); // Nummern koennen doppelt vorkommen // 8.8.7-osm.244
      foreach (var (gattung, nummer, kuerzung) in zuege) // 8.8.7-osm.244
      { // 8.8.7-osm.244
        var zug = Zuege(dokument, gattung, nummer).FirstOrDefault(z => !fertig.Contains(z) && Kuerze(z, kuerzung)); // 8.8.7-osm.244
        if (zug == null) // 8.8.7-osm.244
          fehlend.Add($"{gattung} {nummer}"); // 8.8.7-osm.244
        else // 8.8.7-osm.244
          fertig.Add(zug); // 8.8.7-osm.244
      } // 8.8.7-osm.244
      Speichere(dokument, datei); // 8.8.7-osm.244
      return fehlend; // 8.8.7-osm.244
    } // 8.8.7-osm.244

    /// <summary>Kuerzt einen Zug vorn und hinten. false = Zug passt nicht, er bleibt dann unveraendert.</summary> // 8.8.7-osm.244
    public static bool Kuerze(XElement zug, Zugkuerzung kuerzung) // 8.8.7-osm.244
    { // 8.8.7-osm.244
      var ende = kuerzung.LetzterEintrag is { } letzter ? zug.Elements("FahrplanEintrag").Skip(letzter + 1).ToList() : new(); // 8.8.7-osm.244
      if (kuerzung.LetzterEintrag != null && ende.Count == 0 || kuerzung.Anfang != null && !Kuerze(zug, kuerzung.Anfang, kuerzung.Aufgleiszeit)) // 8.8.7-osm.244
        return false; // 8.8.7-osm.244
      foreach (var e in ende) // 8.8.7-osm.244
      { // 8.8.7-osm.244
        if (e.NextNode is XText leer && string.IsNullOrWhiteSpace(leer.Value)) // 8.8.7-osm.244
          leer.Remove(); // 8.8.7-osm.244
        e.Remove(); // 8.8.7-osm.244
      } // 8.8.7-osm.244
      return true; // 8.8.7-osm.244
    } // 8.8.7-osm.244

    // zuerst Aufgleispunkte, dann die im Fahrplan vorgeschriebene Fahrstrasse, dann die ab dem vorigen Signal, zuletzt andere
    private static int Rang(string name, List<string> vorherige, HashSet<string> vorgegeben)
      => Start(name) == Aufgleispunkt ? 0 : vorgegeben.Contains(name) ? 1 : vorherige.Contains(Start(name)) ? 2 : 3;

    private static bool ZuKurz(Startfahrstrasse f, double zuglaenge) => f.Laenge > 0 && zuglaenge > 0 && f.Laenge < zuglaenge;
    private static string Start(string name) => Schluessel(name.Substring(0, name.IndexOf(Pfeil, StringComparison.Ordinal)));
    private static string Ziel(string name) => Schluessel(name.Substring(name.LastIndexOf(Pfeil, StringComparison.Ordinal) + Pfeil.Length));

    //// "Geilenkirchen N2 (Bahnsteigkreuzung)" -> "Geilenkirchen N2", "Abzw Richterich H\" -> "Abzw Richterich H" // 8.8.7-osm.251
    //private static string Schluessel(string name) => Regex.Replace(name, @"\s*\([^()]*\)\s*$", "").TrimEnd('\\', ' '); // 8.8.7-osm.251
    // "Geilenkirchen N2 (Bahnsteigkreuzung)" -> "Geilenkirchen N2". Der Backslash bleibt: "Liebenau A\" ist ein anderes Signal als // 8.8.7-osm.251
    // "Liebenau A", es steht am Gegengleis; im Fahrplan stehen nur Signale ohne Backslash // 8.8.7-osm.251
    private static string Schluessel(string name) => Regex.Replace(name, @"\s*\([^()]*\)\s*$", "").Trim(); // 8.8.7-osm.251

    //private static bool AendertZugverband(XElement eintrag) => ((string?)eintrag.Attribute("FzgVerbandAktion") ?? "0") != "0"; // 8.8.7-osm.252
    // FzgVerbandAktion: Beim Wenden ist die Lok danach wieder vorn, der Zugverband passt also wie im Fahrplan. // 8.8.7-osm.252
    // Beim Fuehrerstandswechsel (Wendezug, Triebwagen) faehrt das bisher letzte Fahrzeug voraus. // 8.8.7-osm.252
    private const string Wenden = "1", Fuehrerstandswechsel = "2"; // 8.8.7-osm.252
    private static string Verbandsaktion(XElement eintrag) => (string?)eintrag.Attribute("FzgVerbandAktion") ?? "0"; // 8.8.7-osm.252
    private static bool AendertZugverband(XElement eintrag) => Verbandsaktion(eintrag) != "0"; // 8.8.7-osm.252
    private static string Betriebsstelle(XElement eintrag) => (string?)eintrag.Attribute("Betrst") ?? "";
    private static List<string> Signale(XElement eintrag)
      => eintrag.Elements("FahrplanSignalEintrag").Select(s => (string?)s.Attribute("FahrplanSignal") ?? "").Where(s => s.Length > 0).ToList();

    private static DateTime? Zeit(XElement eintrag, string attribut)
      => DateTime.TryParse((string?)eintrag.Attribute(attribut), CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime zeit) ? zeit : null;
  }
}
