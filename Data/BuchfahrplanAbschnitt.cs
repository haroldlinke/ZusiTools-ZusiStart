// BuchfahrplanAbschnitt.cs - Version: 8.8.7-osm.252 (2027-01-02) - Lage auch nach dem Wenden bestimmen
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
  /// <param name="AbZeile">Zeilen davor gehoeren zur Fahrt vor dem Wenden; null = der Zug hat bis dahin nicht gewendet</param> // 8.8.7-osm.252
  //public record Abschnittslage(double Anfang, double? Ende); // 8.8.7-osm.252
  public record Abschnittslage(double Anfang, double? Ende, double? AbZeile = null); // 8.8.7-osm.252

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
    /// <param name="signale">Laufweg der Signale im Buchfahrplan (<see cref="Signale"/>), nur fuer den Weg nach dem Wenden noetig</param> // 8.8.7-osm.252
    public static Abschnittslage? Lage(Fahrstrassennetz netz, Zugdaten zug, Startstelle? start, Endstelle? ende, IReadOnlyList<double>? signale = null) // 8.8.7-osm.252
    { // 8.8.7-osm.252
      int startEintrag = start == null ? -1 : Enumerable.Range(0, zug.Halte.Count).FirstOrDefault(i => i >= start.ErsterEintrag && zug.Halte[i].Signale.Count > 0, -1); // 8.8.7-osm.252
      double? anfang = start == null ? 0 : null, schluss = null, abZeile = null; // 8.8.7-osm.252

      // Teile des Weges zwischen zwei Wenden; Laufweg der Signale ab dem ersten Signal des Teils, im ersten Teil ab dem Start // 8.8.7-osm.252
      var teile = new List<List<(int Eintrag, double Laufweg)>> { new() }; // 8.8.7-osm.252
      double laufweg = 0; // 8.8.7-osm.252
      int geprueft = 0; // 8.8.7-osm.252
      foreach (var (fahrstrasse, halt) in netz.SucheWeg(zug).Abschnitte) // 8.8.7-osm.252
      { // 8.8.7-osm.252
        laufweg += fahrstrasse.Laenge; // 8.8.7-osm.252
        int nr = halt == null ? -1 : Enumerable.Range(0, zug.Halte.Count).First(i => ReferenceEquals(zug.Halte[i], halt)); // 8.8.7-osm.252
        bool gewendet = false; // 8.8.7-osm.252
        for (; geprueft < nr; geprueft++) // 8.8.7-osm.252
          gewendet |= zug.Halte[geprueft].Verbandsaktion; // 8.8.7-osm.252
        if (gewendet) // 8.8.7-osm.252
        { // 8.8.7-osm.252
          teile.Add(new()); // 8.8.7-osm.252
          laufweg = 0; // 8.8.7-osm.252
        } // 8.8.7-osm.252
        teile[^1].Add((nr, laufweg)); // 8.8.7-osm.252
      } // 8.8.7-osm.252

      double? beginn = 0; // Laufweg, ab dem der Teil zaehlt; null = unbekannt // 8.8.7-osm.252
      double bisher = 0;  // letztes bekanntes Signal der Teile davor // 8.8.7-osm.252
      for (int t = 0; t < teile.Count; t++) // 8.8.7-osm.252
      { // 8.8.7-osm.252
        if (t > 0) // 8.8.7-osm.252
          beginn = BeginnNachWenden(teile[t].Select(p => p.Laufweg).ToList(), signale ?? Array.Empty<double>(), bisher); // 8.8.7-osm.252
        if (beginn == null) // 8.8.7-osm.252
          continue; // 8.8.7-osm.252
        foreach (var (nr, weg) in teile[t]) // 8.8.7-osm.252
        { // 8.8.7-osm.252
          if (nr >= 0 && nr == startEintrag && netz.NachName(start!.Fahrstrasse) is { } neu) // 8.8.7-osm.252
          { // 8.8.7-osm.252
            anfang = beginn.Value + weg - neu.Laenge; // 8.8.7-osm.252
            if (t > 0) // 8.8.7-osm.252
              abZeile = Math.Min(bisher + 1, beginn.Value); // 8.8.7-osm.252
          } // 8.8.7-osm.252
          if (nr >= 0 && nr == ende?.LetzterEintrag) // 8.8.7-osm.252
            schluss = beginn.Value + weg; // 8.8.7-osm.252
        } // 8.8.7-osm.252
        if (teile[t].Count > 0) // 8.8.7-osm.252
          bisher = beginn.Value + teile[t][^1].Laufweg; // 8.8.7-osm.252
      } // 8.8.7-osm.252
      return anfang == null ? null : new Abschnittslage(anfang.Value, schluss, abZeile); // 8.8.7-osm.252
    } // 8.8.7-osm.252

    /// <summary>Laufweg der Signale im Buchfahrplan.</summary> // 8.8.7-osm.252
    public static List<double> Signale(XDocument buchfahrplan) // 8.8.7-osm.252
      => Zeilen(buchfahrplan).Where(z => z.Element.Element("FplSignaltyp") != null).Select(z => z.Laufweg).Distinct().ToList(); // 8.8.7-osm.252

    // Wie weit der Zug beim Wenden faehrt, steht nirgends. Der Buchfahrplan zaehlt aber weiter: Gesucht ist die Verschiebung, bei der die // 8.8.7-osm.252
    // Signale des Weges auf Signale im Buchfahrplan fallen. Nachgemessen an 25 Zuegen aus vier Fahrplaenen: Mit mehreren Signalen ist sie eindeutig. // 8.8.7-osm.252
    private static double? BeginnNachWenden(List<double> weg, IReadOnlyList<double> signale, double bisher) // 8.8.7-osm.252
    { // 8.8.7-osm.252
      const double Toleranz = 3; // 8.8.7-osm.252
      const double Rueckweg = 1500; // das erste Signal nach dem Wenden kann hinter dem letzten davor liegen // 8.8.7-osm.252
      int Treffer(double beginn) => weg.Count(w => signale.Any(s => Math.Abs(beginn + w - s) < Toleranz)); // 8.8.7-osm.252
      var moegliche = signale.SelectMany(s => weg.Select(w => s - w)).Where(b => b > bisher - Rueckweg).Distinct() // 8.8.7-osm.252
                             .Select(b => (Beginn: b, Treffer: Treffer(b))).OrderByDescending(m => m.Treffer).ThenBy(m => m.Beginn).ToList(); // 8.8.7-osm.252
      if (moegliche.Count == 0 || moegliche[0].Treffer < 2) // 8.8.7-osm.252
        return null; // 8.8.7-osm.252
      var bester = moegliche[0]; // 8.8.7-osm.252
      // ein fast gleich guter zweiter Platz heisst, dass es Zufall sein kann // 8.8.7-osm.252
      bool eindeutig = moegliche.All(m => Math.Abs(m.Beginn - bester.Beginn) <= 2 * Toleranz || m.Treffer < bester.Treffer); // 8.8.7-osm.252
      return eindeutig ? bester.Beginn : null; // 8.8.7-osm.252
    } // 8.8.7-osm.252

    // bisher, ohne den Weg nach dem Wenden: // 8.8.7-osm.252
    //public static Abschnittslage? Lage(Fahrstrassennetz netz, Zugdaten zug, Startstelle? start, Endstelle? ende) // 8.8.7-osm.252
    //{ // 8.8.7-osm.252
      //int startEintrag = start == null ? -1 : Enumerable.Range(0, zug.Halte.Count).FirstOrDefault(i => i >= start.ErsterEintrag && zug.Halte[i].Signale.Count > 0, -1); // 8.8.7-osm.252
      //double? anfang = start == null ? 0 : null, schluss = null; // 8.8.7-osm.252
      //double laufweg = 0; // 8.8.7-osm.252
      //int geprueft = 0; // 8.8.7-osm.252
      //foreach (var (fahrstrasse, halt) in netz.SucheWeg(zug).Abschnitte) // 8.8.7-osm.252
      //{ // 8.8.7-osm.252
        //laufweg += fahrstrasse.Laenge; // 8.8.7-osm.252
        //if (halt == null) // 8.8.7-osm.252
          //continue; // 8.8.7-osm.252
        //int nr = Enumerable.Range(0, zug.Halte.Count).First(i => ReferenceEquals(zug.Halte[i], halt)); // 8.8.7-osm.252
        //for (; geprueft < nr; geprueft++) // 8.8.7-osm.252
          //if (zug.Halte[geprueft].Verbandsaktion) // nach dem Wenden beginnt der Weg an einer anderen Stelle // 8.8.7-osm.252
            //return anfang == null ? null : new Abschnittslage(anfang.Value, schluss); // 8.8.7-osm.252
        //if (nr == startEintrag && netz.NachName(start!.Fahrstrasse) is { } neu) // 8.8.7-osm.252
          //anfang = laufweg - neu.Laenge; // 8.8.7-osm.252
        //if (nr == ende?.LetzterEintrag) // 8.8.7-osm.252
          //schluss = laufweg; // 8.8.7-osm.252
      //} // 8.8.7-osm.252
      //return anfang == null ? null : new Abschnittslage(anfang.Value, schluss); // 8.8.7-osm.252
    //} // 8.8.7-osm.252

    /// <summary>Kuerzt den Buchfahrplan. false = es passt nichts zusammen, er bleibt dann unveraendert.</summary>
    /// <param name="zug">der ungekuerzte Zug</param>
    public static bool Kuerze(XDocument buchfahrplan, Zugdaten zug, Startstelle? start, Endstelle? ende, Abschnittslage lage)
    {
      var zeilen = Zeilen(buchfahrplan);
      double von = lage.Anfang;
      double bis = ende == null ? double.MaxValue : LetzterLaufweg(zeilen, zug, ende, lage.Ende);
      var startzeile = start == null ? null : zeilen.FirstOrDefault(z => Passt(z, zug.Halte[start.ErsterEintrag]));
      //var bleiben = zeilen.Where(z => (start == null || z.Laufweg >= von || z == startzeile) && z.Laufweg <= bis + 1).ToList(); // 8.8.7-osm.252
      double ab = Math.Max(von, lage.AbZeile ?? von); // nach dem Wenden nicht auch Zeilen der Fahrt davor // 8.8.7-osm.252
      var bleiben = zeilen.Where(z => (start == null || z.Laufweg >= ab || z == startzeile) && z.Laufweg <= bis + 1).ToList(); // 8.8.7-osm.252
      if (bleiben.Count == 0)
        return false;

      if (start != null)
      {
        var erste = bleiben[0];
        //var vorher = zeilen.Where(z => z.Laufweg < von && !z.Gegengleis).ToList(); // 8.8.7-osm.252
        var vorher = zeilen.Where(z => z.Laufweg < ab && !z.Gegengleis).ToList(); // 8.8.7-osm.252
        //double? km = Kilometer(zeilen, von); // 8.8.7-osm.252
        double? km = ab > von ? KilometerDavor(zeilen, ab, von) : Kilometer(zeilen, von); // 8.8.7-osm.252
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

    // Die Startfahrstrasse reicht hinter den Wendepunkt zurueck: von den ersten beiden Kilometern danach zurueckrechnen // 8.8.7-osm.252
    private static double? KilometerDavor(List<Zeile> zeilen, double ab, double laufweg) // 8.8.7-osm.252
    { // 8.8.7-osm.252
      var mitKm = zeilen.Where(z => !z.Gegengleis && z.Laufweg >= ab && z.Element.Element("Fplkm")?.Attribute("km") != null).Take(2).ToList(); // 8.8.7-osm.252
      if (mitKm.Count < 2) // 8.8.7-osm.252
        return null; // 8.8.7-osm.252
      double a = Wert(mitKm[0].Element.Element("Fplkm")!, "km"), b = Wert(mitKm[1].Element.Element("Fplkm")!, "km"); // 8.8.7-osm.252
      return a - Math.Sign(b - a) * (mitKm[0].Laufweg - laufweg) / 1000; // 8.8.7-osm.252
    } // 8.8.7-osm.252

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
