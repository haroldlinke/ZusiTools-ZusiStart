// weichennummern.cs - Version: 8.8.7-osm.240 (2027-01-01) - ohne Betriebsstelle, damit sich die Namen weniger ueberdecken
// weichennummern.cs - Version: 8.8.7-osm.238 (2027-01-01) - neu: Weichennummern fuer den Gleisplan des Fahrstrassen-Finders
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using ZusiCLIProject.Routegraph2.Modell;

namespace ZusiCLIProject.Routegraph2
{
  /// <summary>Beschriftung einer Weiche im Gleisplan.</summary>
  /// <param name="Ort">Weichenelement, Richtung zur Verzweigung hin.</param>
  /// <param name="Name">Name wie in der Fahrwegliste und im Fenster "Bedingungen", aber ohne Betriebsstelle (siehe Kurz).</param>
  /// <param name="Seite">Einheitsvektor quer zum Gleis (x = Ost, y = Nord), zeigt vom abzweigenden Strang weg.</param>
  public sealed record Weichennummer(Strecke.ElementInfo Ort, string Name, Vector Seite)
  {
    /// <summary>Alle Weichen eines Moduls, die einen Referenzpunkt haben.</summary>
    public static List<Weichennummer> Von(Strecke strecke)
      => strecke.Referenzen.Where(r => r.Typ == FahrwegSuche.RefWeiche && r.Destination != null)
                           //.Select(r => new Weichennummer(r.Destination!, FahrwegWeiche.NameVon(r), FreieSeite(r.Destination!))) // 8.8.7-osm.240
                           .Select(r => new Weichennummer(r.Destination!, Kurz(FahrwegWeiche.NameVon(r)), FreieSeite(r.Destination!))) // 8.8.7-osm.240
                           .DistinctBy(w => (w.Ort, w.Name)).ToList();

    // 8.8.7-osm.240
    /// <summary>"Northeim/Han Gbf Z4" -> "Z4". Kurze Vorsaetze ("W 12", "EKW 3", "Ref 107") gehoeren zur Nummer und bleiben.</summary>
    internal static string Kurz(string name)
    {
      int i = name.LastIndexOf(' ');
      return i > 3 && name.Skip(i + 1).Any(char.IsDigit) ? name.Substring(i + 1) : name;
    }

    private static Vector FreieSeite(Strecke.ElementInfo er)
    {
      var richtung = Verlauf(er);
      // groesste seitliche Abweichung der Straenge von der Richtung der Weiche, positiv = links
      double abweichung = er.NachfolgerBuffer.Where(n => n != null).Select(n => Vector.CrossProduct(richtung, Verlauf(n!)))
                            .OrderByDescending(Math.Abs).FirstOrDefault();
      return abweichung > 0 ? new Vector(richtung.Y, -richtung.X) : new Vector(-richtung.Y, richtung.X);
    }

    private static Vector Verlauf(Strecke.ElementInfo er)
    {
      var von = er.GegenrichtungBuffer.Endpunkt;
      var bis = er.Endpunkt;
      var v = new Vector(bis.X - von.X, bis.Y - von.Y);
      if (v.Length < 1e-6)
        return new Vector(1, 0);
      v.Normalize();
      return v;
    }
  }
}
