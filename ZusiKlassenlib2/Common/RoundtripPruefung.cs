// RoundtripPruefung.cs - Version: 8.8.4-osm.42 (2026-11-27) - zusaetzlich Pruefung ueber eine Kopie (Weg der Fahrplanoptimierung)
// RoundtripPruefung.cs - Version: 8.8.4-osm.40 (2026-11-27) - neu: Datei lesen, mit der Klassenbibliothek wieder schreiben
//                         und mit dem Original vergleichen
// Name:        RoundtripPruefung.cs
// Path:        ZusiKlassenlib2/Common/RoundtripPruefung.cs
// Author:      Harold Linke
// History of Change:
//   8.8.4-osm.40  2026-11-27  neu
//   8.8.4-osm.42  2026-11-27  zweiter Durchgang: lesen -> kopieren (Kopier-Konstruktoren) -> schreiben; Unterschiede mit "KOPIE:"

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using ZusiKlassenLib2.Fahrplan;
using ZusiKlassenLib2.TimeTable;

namespace ZusiKlassenLib2.Common
{
  public enum RoundtripArt
  {
    /// <summary>Im Original vorhanden, nach dem Schreiben nicht mehr: Daten gehen verloren.</summary>
    Fehlt,
    /// <summary>Wert ist nach dem Schreiben ein anderer (nach Normalisierung von Zahlen und Datumswerten).</summary>
    Geaendert,
    /// <summary>Nach dem Schreiben zusaetzlich vorhanden (z.B. Standardwerte, die die Bibliothek immer schreibt).</summary>
    Neu
  }

  public sealed class RoundtripUnterschied
  {
    public RoundtripArt Art { get; init; }
    /// <summary>Pfad mit Positionen, z.B. /Zusi/Fahrplan/Zug[3]@Gattung</summary>
    public string Pfad { get; init; } = "";
    /// <summary>Pfad ohne Positionen, zum Zusammenfassen ueber alle Dateien, z.B. Zusi/Fahrplan/Zug@Gattung</summary>
    public string Schluessel { get; init; } = "";
    public string? Original { get; init; }
    public string? Neu { get; init; }

    public override string ToString() => Art switch
    {
      RoundtripArt.Fehlt => $"FEHLT     {Pfad}" + (Original != null ? $" = \"{Kurz(Original)}\"" : ""),
      RoundtripArt.Geaendert => $"GEÄNDERT  {Pfad}: \"{Kurz(Original)}\" -> \"{Kurz(Neu)}\"",
      _ => $"NEU       {Pfad}" + (Neu != null ? $" = \"{Kurz(Neu)}\"" : "")
    };

    private static string Kurz(string? s) => s == null ? "" : (s.Length > 80 ? s.Substring(0, 77) + "..." : s);
  }

  public sealed class RoundtripErgebnis
  {
    public string Datei { get; init; } = "";
    public string? Fehler { get; set; }
    public List<RoundtripUnterschied> Unterschiede { get; } = new();
    public bool Abgeschnitten { get; set; }
    public bool Ok => Fehler == null && Unterschiede.Count == 0;
  }

  /// <summary>
  /// Prueft, ob eine Zusi-Datei (.fpn, .trn) nach Lesen und Schreiben mit der Klassenbibliothek noch alle Daten enthaelt.
  /// Verglichen werden Elemente und Attribute (nicht die Formatierung). Zahlen und Datumswerte werden normalisiert,
  /// damit z.B. "1.50" und "1.5" als gleich gelten.
  /// </summary>
  public static class RoundtripPruefung
  {
    public const int MaxUnterschiedeProDatei = 200;

    public static bool KannPruefen(string datei)
    {
      string ext = Path.GetExtension(datei).ToLowerInvariant();
      return ext == ".fpn" || ext == ".trn";
    }

    public static RoundtripErgebnis PruefeDatei(string datei)
    {
      var erg = new RoundtripErgebnis { Datei = datei };
      try
      {
        ZusiDocumentBase doc = Path.GetExtension(datei).ToLowerInvariant() switch
        {
          ".fpn" => new TimeTableFile(datei),
          ".trn" => new ZugDatei(null, datei),
          _ => throw new NotSupportedException("Dateityp wird nicht geprüft: " + Path.GetExtension(datei))
        };
        doc.Parse(true);
        string neu = doc.SpeichereAlsText();

        // Original genauso lesen wie ZusiDocumentBase.Parse (UTF-8)
        XDocument original = XDocument.Parse(File.ReadAllText(datei, Encoding.UTF8));
        XDocument geschrieben = XDocument.Parse(neu);
        Vergleiche(original.Root!, geschrieben.Root!, "/" + original.Root!.Name.LocalName, original.Root!.Name.LocalName, erg);

        // 8.8.4-osm.42: zweiter Durchgang ueber eine Kopie, wie bei der Fahrplanoptimierung.
        //   Nur wenn der direkte Durchgang fehlerfrei war, sonst wuerden dieselben Unterschiede doppelt gemeldet.
        if (erg.Unterschiede.Count == 0)
        {
          ZusiDocumentBase? kopie = doc switch
          {
            ZugDatei zd => new ZugDatei(zd, new Zug(null, zd.Root)),
            TimeTableFile tf => new TimeTableFile(tf, new TimeTable.TimeTable(null, tf.Root, true)),
            _ => null
          };
          if (kopie != null)
          {
            XDocument ausKopie = XDocument.Parse(kopie.SpeichereAlsText());
            Vergleiche(original.Root!, ausKopie.Root!, "KOPIE:/" + original.Root!.Name.LocalName, "KOPIE:" + original.Root!.Name.LocalName, erg);
          }
        }
      }
      catch (Exception ex)
      {
        erg.Fehler = ex.GetType().Name + ": " + ex.Message;
      }
      return erg;
    }

    //---------------------------------------------------------------------
    private static void Melde(RoundtripErgebnis erg, RoundtripUnterschied u)
    {
      if (erg.Unterschiede.Count >= MaxUnterschiedeProDatei)
      {
        erg.Abgeschnitten = true;
        return;
      }
      erg.Unterschiede.Add(u);
    }

    private static void Vergleiche(XElement orig, XElement neu, string pfad, string schluessel, RoundtripErgebnis erg)
    {
      // --- Attribute
      foreach (XAttribute a in orig.Attributes().Where(a => !a.IsNamespaceDeclaration))
      {
        XAttribute? b = neu.Attribute(a.Name);
        if (b == null)
          Melde(erg, new RoundtripUnterschied { Art = RoundtripArt.Fehlt, Pfad = pfad + "@" + a.Name.LocalName, Schluessel = schluessel + "@" + a.Name.LocalName, Original = a.Value });
        else if (!GleicherWert(a.Value, b.Value))
          Melde(erg, new RoundtripUnterschied { Art = RoundtripArt.Geaendert, Pfad = pfad + "@" + a.Name.LocalName, Schluessel = schluessel + "@" + a.Name.LocalName, Original = a.Value, Neu = b.Value });
      }
      foreach (XAttribute b in neu.Attributes().Where(a => !a.IsNamespaceDeclaration))
      {
        if (orig.Attribute(b.Name) == null)
          Melde(erg, new RoundtripUnterschied { Art = RoundtripArt.Neu, Pfad = pfad + "@" + b.Name.LocalName, Schluessel = schluessel + "@" + b.Name.LocalName, Neu = b.Value });
      }

      // --- Textinhalt (selten, z.B. Beschreibungen)
      string to = TextInhalt(orig), tn = TextInhalt(neu);
      if (to != tn)
        Melde(erg, new RoundtripUnterschied { Art = to.Length > 0 && tn.Length == 0 ? RoundtripArt.Fehlt : RoundtripArt.Geaendert, Pfad = pfad + "/text()", Schluessel = schluessel + "/text()", Original = to, Neu = tn });

      // --- Kindelemente: je Name das n-te Vorkommen mit dem n-ten vergleichen (Reihenfolge zwischen verschiedenen Namen egal)
      var kinderOrig = orig.Elements().GroupBy(e => e.Name.LocalName).ToDictionary(g => g.Key, g => g.ToList());
      var kinderNeu = neu.Elements().GroupBy(e => e.Name.LocalName).ToDictionary(g => g.Key, g => g.ToList());
      foreach (var (name, listeO) in kinderOrig)
      {
        kinderNeu.TryGetValue(name, out var listeN);
        listeN ??= new List<XElement>();
        for (int i = 0; i < listeO.Count; i++)
        {
          string p = pfad + "/" + name + (listeO.Count > 1 ? $"[{i + 1}]" : "");
          string k = schluessel + "/" + name;
          if (i < listeN.Count)
            Vergleiche(listeO[i], listeN[i], p, k, erg);
          else
            Melde(erg, new RoundtripUnterschied { Art = RoundtripArt.Fehlt, Pfad = p, Schluessel = k });
        }
        for (int i = listeO.Count; i < listeN.Count; i++)
          Melde(erg, new RoundtripUnterschied { Art = RoundtripArt.Neu, Pfad = pfad + "/" + name + $"[{i + 1}]", Schluessel = schluessel + "/" + name });
      }
      foreach (var (name, listeN) in kinderNeu)
      {
        if (!kinderOrig.ContainsKey(name))
          for (int i = 0; i < listeN.Count; i++)
            Melde(erg, new RoundtripUnterschied { Art = RoundtripArt.Neu, Pfad = pfad + "/" + name + (listeN.Count > 1 ? $"[{i + 1}]" : ""), Schluessel = schluessel + "/" + name });
      }
    }

    private static string TextInhalt(XElement e) =>
        string.Concat(e.Nodes().OfType<XText>().Select(t => t.Value)).Trim();

    private static bool GleicherWert(string a, string b)
    {
      if (a == b)
        return true;
      if (double.TryParse(a, NumberStyles.Float, CultureInfo.InvariantCulture, out double da)
          && double.TryParse(b, NumberStyles.Float, CultureInfo.InvariantCulture, out double db))
      {
        if (da == db)
          return true;
        double m = Math.Max(Math.Abs(da), Math.Abs(db));
        return Math.Abs(da - db) <= 1e-9 * Math.Max(1.0, m);
      }
      if (DateTime.TryParse(a, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime ta)
          && DateTime.TryParse(b, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime tb))
        return ta == tb;
      return string.Equals(a.Trim(), b.Trim(), StringComparison.Ordinal);
    }

    //---------------------------------------------------------------------
    /// <summary>Schreibt den Bericht: zuerst die Zusammenfassung nach Pfaden ueber alle Dateien, dann die Einzelheiten.</summary>
    public static string ErstelleBericht(IReadOnlyCollection<RoundtripErgebnis> ergebnisse, string titel)
    {
      var sb = new StringBuilder();
      sb.AppendLine(titel);
      sb.AppendLine(new string('=', titel.Length));
      int fehler = ergebnisse.Count(e => e.Fehler != null);
      int abweichend = ergebnisse.Count(e => e.Fehler == null && e.Unterschiede.Count > 0);
      sb.AppendLine($"Dateien geprüft: {ergebnisse.Count}, ohne Unterschiede: {ergebnisse.Count(e => e.Ok)}, mit Unterschieden: {abweichend}, nicht lesbar: {fehler}");
      sb.AppendLine();
      sb.AppendLine("FEHLT     = im Original vorhanden, nach dem Schreiben verloren (wichtig!)");
      sb.AppendLine("GEÄNDERT  = Wert nach dem Schreiben anders (Zahlen und Datumswerte sind normalisiert)");
      sb.AppendLine("NEU       = nach dem Schreiben zusätzlich vorhanden (oft Standardwerte, meist harmlos)");
      sb.AppendLine("KOPIE:    = Unterschied erst nach dem Kopieren (Kopier-Konstruktor, Weg der Fahrplanoptimierung)"); // 8.8.4-osm.42
      sb.AppendLine();

      foreach (RoundtripArt art in new[] { RoundtripArt.Fehlt, RoundtripArt.Geaendert, RoundtripArt.Neu })
      {
        var gruppen = ergebnisse
            .SelectMany(e => e.Unterschiede.Where(u => u.Art == art).Select(u => (e.Datei, u)))
            .GroupBy(x => x.u.Schluessel)
            .Select(g => (Schluessel: g.Key, Anzahl: g.Count(), Dateien: g.Select(x => x.Datei).Distinct().Count(),
                          Beispiel: g.First().Datei, Wert: g.First().u))
            .OrderByDescending(g => g.Dateien).ThenBy(g => g.Schluessel)
            .ToList();
        if (gruppen.Count == 0)
          continue;
        sb.AppendLine($"--- Zusammenfassung {art.ToString().ToUpperInvariant()} ({gruppen.Count} Pfade) ---");
        foreach (var g in gruppen)
        {
          sb.AppendLine($"{g.Schluessel,-70} {g.Anzahl,7}x in {g.Dateien,5} Datei(en)   z.B. {g.Beispiel}");
          if (art == RoundtripArt.Geaendert)
            sb.AppendLine($"{"",-70}   \"{g.Wert.Original}\" -> \"{g.Wert.Neu}\"");
        }
        sb.AppendLine();
      }

      if (fehler > 0)
      {
        sb.AppendLine("--- Nicht lesbare Dateien ---");
        foreach (var e in ergebnisse.Where(e => e.Fehler != null).OrderBy(e => e.Datei))
          sb.AppendLine($"{e.Datei}: {e.Fehler}");
        sb.AppendLine();
      }

      sb.AppendLine("--- Einzelheiten je Datei ---");
      foreach (var e in ergebnisse.Where(e => e.Fehler == null && e.Unterschiede.Count > 0).OrderBy(e => e.Datei))
      {
        sb.AppendLine();
        sb.AppendLine(e.Datei);
        foreach (var u in e.Unterschiede)
          sb.AppendLine("  " + u);
        if (e.Abgeschnitten)
          sb.AppendLine($"  ... (mehr als {MaxUnterschiedeProDatei} Unterschiede, Rest nicht aufgeführt)");
      }
      return sb.ToString();
    }
  }
}
