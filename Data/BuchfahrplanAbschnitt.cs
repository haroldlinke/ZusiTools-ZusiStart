// BuchfahrplanAbschnitt.cs - Version: 8.8.7-osm.246 (2027-01-01) - neu: Buchfahrplan (timetable.xml) an einen gefahrenen Abschnitt anpassen
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;

namespace ZusiStart.Data
{
  /// <summary>Lage eines Abschnitts im Zuglauf, in m ab der Startfahrstrasse des ungekuerzten Zuges (wie FplLaufweg).</summary>
  /// <param name="Anfang">Beginn der neuen Startfahrstrasse, 0 = Start wie im Fahrplan</param>
  /// <param name="Ende">letztes Signal; null = Ende des Fahrplans oder unbekannt</param>
  public record Abschnittslage(double Anfang, double? Ende);

  /// <summary>
  /// Kuerzt den Buchfahrplan eines Zuges, damit Buchfahrplan und EBuLa zum gefahrenen Abschnitt passen.
  /// Zusi zaehlt den Laufweg ab dem Beginn der Startfahrstrasse; nachgemessen an Hagen-Kassel 1981: Das Signal am Ende der
  /// Startfahrstrasse steht im Buchfahrplan genau bei deren Laenge, jedes weitere Signal um die Laenge der naechsten Fahrstrasse dahinter.
  /// </summary>
  public static class BuchfahrplanAbschnitt
  {
    private sealed record Zeile(XElement Element, XElement Teil, double Laufweg, bool EigenerNullpunkt)
    {
      public bool Gegengleis => (string?)Element.Attribute("FplRglGgl") == "3";
    }

    /// <summary>Rechnet die Lage des Abschnitts aus den Laengen der Fahrstrassen. null = Weg des Zuges bis zum Startsignal unbekannt.</summary>
    /// <param name="zug">der ungekuerzte Zug</param>
    public static Abschnittslage? Lage(Fahrstrassennetz netz, Zugdaten zug, Startstelle? start, Endstelle? ende)
    {
      int startEintrag = start == null ? -1 : Enumerable.Range(0, zug.Halte.Count).FirstOrDefault(i => i >= start.ErsterEintrag && zug.Halte[i].Signale.Count > 0, -1);
      double? anfang = start == null ? 0 : null, schluss = null;
      double laufweg = 0;
      int geprueft = 0;
      foreach (var (fahrstrasse, halt) in netz.SucheWeg(zug).Abschnitte)
      {
        laufweg += fahrstrasse.Laenge;
        if (halt == null)
          continue;
        int nr = Enumerable.Range(0, zug.Halte.Count).First(i => ReferenceEquals(zug.Halte[i], halt));
        for (; geprueft < nr; geprueft++)
          if (zug.Halte[geprueft].Verbandsaktion) // nach dem Wenden beginnt der Weg an einer anderen Stelle
            return anfang == null ? null : new Abschnittslage(anfang.Value, schluss);
        if (nr == startEintrag && netz.NachName(start!.Fahrstrasse) is { } neu)
          anfang = laufweg - neu.Laenge;
        if (nr == ende?.LetzterEintrag)
          schluss = laufweg;
      }
      return anfang == null ? null : new Abschnittslage(anfang.Value, schluss);
    }

    /// <summary>Kuerzt den Buchfahrplan. false = es passt nichts zusammen, er bleibt dann unveraendert.</summary>
    /// <param name="zug">der ungekuerzte Zug</param>
    public static bool Kuerze(XDocument buchfahrplan, Zugdaten zug, Startstelle? start, Endstelle? ende, Abschnittslage lage)
    {
      var zeilen = Zeilen(buchfahrplan);
      double von = lage.Anfang;
      double bis = ende == null ? double.MaxValue : LetzterLaufweg(zeilen, zug, ende, lage.Ende);
      var startzeile = start == null ? null : zeilen.FirstOrDefault(z => Passt(z, zug.Halte[start.ErsterEintrag]));
      var bleiben = zeilen.Where(z => (start == null || z.Laufweg >= von || z == startzeile) && z.Laufweg <= bis + 1).ToList();
      if (bleiben.Count == 0)
        return false;

      if (start != null)
      {
        var erste = bleiben[0];
        var vorher = zeilen.Where(z => z.Laufweg < von && !z.Gegengleis).ToList();
        double? km = Kilometer(zeilen, von);
        if (km != null)
          erste.Teil.SetAttributeValue("kmStart", Zahl(km.Value));
        foreach (var z in bleiben.Where(z => !z.EigenerNullpunkt))
          z.Element.SetAttributeValue("FplLaufweg", Zahl(Math.Max(0, z.Laufweg - von)));
        if (Anfangszeile(vorher, km) is { } neu)
          erste.Element.AddBeforeSelf(neu, new XText("\n"));
      }
      foreach (var z in zeilen.Except(bleiben))
      {
        if (z.Element.NextNode is XText leer && string.IsNullOrWhiteSpace(leer.Value))
          leer.Remove();
        z.Element.Remove();
      }
      // Nach einem Zugnummernwechsel hat der Buchfahrplan mehrere Teile
      foreach (var teil in zeilen.Select(z => z.Teil).Distinct().Where(t => t.Element("FplZeile") == null).ToList())
        teil.Remove();
      return true;
    }

    private static List<Zeile> Zeilen(XDocument buchfahrplan)
    {
      var liste = new List<Zeile>();
      foreach (var teil in buchfahrplan.Descendants("Buchfahrplan"))
      {
        var elemente = teil.Elements("FplZeile").Where(z => z.Attribute("FplLaufweg") != null).ToList();
        // Meist zaehlt der Laufweg ueber alle Teile weiter, sonst beginnt er im neuen Teil wieder bei 0
        double bisher = liste.Count == 0 ? 0 : liste.Max(z => z.Laufweg);
        bool neuBeginn = elemente.Count > 0 && Wert(elemente[0], "FplLaufweg") < bisher - 1000;
        liste.AddRange(elemente.Select(e => new Zeile(e, teil, Wert(e, "FplLaufweg") + (neuBeginn ? bisher : 0), neuBeginn)));
      }
      return liste;
    }

    // Die Betriebsstelle mit der Ankunftszeit steht oft hinter dem letzten Signal und soll trotzdem stehen bleiben
    private static double LetzterLaufweg(List<Zeile> zeilen, Zugdaten zug, Endstelle ende, double? signal)
    {
      int erster = ende.LetzterEintrag;
      while (erster > 0 && zug.Halte[erster - 1].Betriebsstelle == ende.Betriebsstelle && zug.Halte[erster].Signale.Count > 0 && zug.Halte[erster - 1].Signale.Count == 0)
        erster--; // Halt am Bahnsteig als eigener Eintrag vor dem Signal
      var halte = zug.Halte.Skip(erster).Take(ende.LetzterEintrag - erster + 1).ToList();
      double? betriebsstelle = zeilen.LastOrDefault(z => halte.Any(h => Passt(z, h)))?.Laufweg;
      if (signal != null || betriebsstelle != null)
        return Math.Max(signal ?? 0, betriebsstelle ?? 0);
      // weder Weg noch Betriebsstelle bekannt: bis vor die erste spaetere Zeitangabe
      var danach = zeilen.FirstOrDefault(z => (Zeit(z, "Ank") ?? Zeit(z, "Abf")) > (zug.Halte[ende.LetzterEintrag].Abf ?? ende.Zeit));
      return danach == null ? double.MaxValue : danach.Laufweg - 2;
    }

    private static bool Passt(Zeile z, Zughalt halt)
      => (string?)z.Element.Element("FplName")?.Attribute("FplNameText") == halt.Betriebsstelle
         && (halt.Ank != null && Zeit(z, "Ank") == halt.Ank || halt.Abf != null && Zeit(z, "Abf") == halt.Abf);

    // Am Anfang steht wie in den mitgelieferten Buchfahrplaenen, was dort schon gilt: Zugbahnfunk und Geschwindigkeit
    private static XElement? Anfangszeile(List<Zeile> vorher, double? km)
    {
      XElement? Letztes(string name, string attribut) => vorher.Select(z => z.Element.Element(name)).LastOrDefault(e => e?.Attribute(attribut) != null);
      var funk = vorher.LastOrDefault(z => (string?)z.Element.Element("FplIcon")?.Attribute("FplIconNr") == "1" && z.Element.Element("FplName") != null)?.Element;
      var inhalt = new List<XElement?> { funk?.Element("FplIcon"), funk?.Element("FplName"), Letztes("FplvMax", "vMax"), Letztes("FplvMaxGNT", "vMax") };
      if (inhalt.All(e => e == null))
        return null;
      if (km != null)
        inhalt.Add(new XElement("Fplkm", new XAttribute("km", Zahl(km.Value))));
      return new XElement("FplZeile", new XAttribute("FplLaufweg", "0"), inhalt.Where(e => e != null).Select(e => new XElement(e!)));
    }

    // Streckenkilometer an einer Stelle zwischen zwei Zeilen; bei einem Kilometersprung gilt dahinter FplkmNeu
    private static double? Kilometer(List<Zeile> zeilen, double laufweg)
    {
      double? Km(Zeile z, string attribut) => z.Element.Element("Fplkm")?.Attribute(attribut) != null ? Wert(z.Element.Element("Fplkm")!, attribut) : null;
      var mitKm = zeilen.Where(z => !z.Gegengleis && Km(z, "km") != null).ToList();
      var vor = mitKm.LastOrDefault(z => z.Laufweg <= laufweg);
      var nach = mitKm.FirstOrDefault(z => z.Laufweg > laufweg);
      if (vor == null || nach == null)
        return vor == null ? null : Km(vor, "FplkmNeu") ?? Km(vor, "km");
      double a = Km(vor, "FplkmNeu") ?? Km(vor, "km")!.Value, b = Km(nach, "km")!.Value, weg = nach.Laufweg - vor.Laufweg;
      if (Math.Abs(Math.Abs(b - a) * 1000 - weg) > 100 + 0.1 * weg) // passt nicht zum Weg, z. B. Wechsel auf eine andere Strecke
        return b;
      return a + (b - a) * (laufweg - vor.Laufweg) / weg;
    }

    private static DateTime? Zeit(Zeile z, string art)
      => DateTime.TryParse((string?)z.Element.Element("Fpl" + art)?.Attribute(art), CultureInfo.InvariantCulture, DateTimeStyles.None, out var zeit) ? zeit : null;

    private static double Wert(XElement e, string attribut)
      => double.TryParse((string?)e.Attribute(attribut), NumberStyles.Float, CultureInfo.InvariantCulture, out double wert) ? wert : 0;

    private static string Zahl(double wert) => Math.Round(wert, 4).ToString(CultureInfo.InvariantCulture);
  }
}
