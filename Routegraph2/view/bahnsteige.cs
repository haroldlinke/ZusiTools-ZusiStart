// bahnsteige.cs - Version: 8.8.4-osm.67 (2026-11-28) - Bahnsteige zeichnen (portiert aus routegraph2 0.1.22, view/bahnsteige.cpp)
//
// Graue Flaechen entlang der Streckenelemente vom Bahnsteiganfang- bis zum Bahnsteigende-Ereignis
// (Suche ueber die Nachfolger, hoechstens 1000 m) und dunkelgraue Dreiecke fuer Bahnsteigmitte-Ereignisse,
// deren Spitze in Richtung Bahnsteigende zeigt. Koordinaten in Metern wie die Gleise (Szenenkoordinaten).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using ZusiCLIProject.Routegraph2.Modell;

namespace ZusiCLIProject.Routegraph2
{
  public static class Bahnsteige
  {
    // Ereignis-Nummern (Attribut "Er")
    private const int BahnsteiganfangRechts = 1000007;
    private const int BahnsteigmitteRechts = 1000008;
    private const int BahnsteigendeRechts = 1000009;
    private const int BahnsteiganfangLinks = 1000010;
    private const int BahnsteigmitteLinks = 1000011;
    private const int BahnsteigendeLinks = 1000012;

    private const double BahnsteigBreite = 5.0;
    private const double MitteDreieckSeite = BahnsteigBreite * 0.8;
    private const float MaxLaenge = 1000.0f;

    private static readonly Brush s_flaeche = Gefroren(Brushes.LightGray.Color);
    private static readonly Brush s_mitte = Gefroren(Colors.DarkGray);

    private static Brush Gefroren(Color c)
    {
      var b = new SolidColorBrush(c);
      b.Freeze();
      return b;
    }

    /// <summary>Erzeugt die Bahnsteig-Formen aller Strecken des Netzes.</summary>
    /// <param name="offset">Versatz einer Strecke gegenueber dem Szenen-Referenzpunkt (utm_dx, utm_dy)</param>
    public static List<UIElement> Erzeuge(Streckennetz netz, Func<Strecke?, Vector> offset)
    {
      var result = new List<UIElement>();
      foreach (var kv in netz)
      {
        foreach (var element in kv.Value.Streckenelemente)
        {
          foreach (var er in new[] { element.BlueDirectionInfo, element.GreenDirectionInfo })
          {
            if (er.Ereignisse == null)
              continue;
            foreach (int seite in new[] { +1, -1 }) // +1 rechts, -1 links
            {
              if (er.HatEreignis(seite > 0 ? BahnsteiganfangRechts : BahnsteiganfangLinks))
                SucheBahnsteig(result, er, seite, offset);
              if (er.HatEreignis(seite > 0 ? BahnsteigmitteRechts : BahnsteigmitteLinks))
                ZeichneMitte(result, er, seite, offset);
            }
          }
        }
      }
      return result;
    }

    private static Location Richtung(Strecke.ElementInfo er) => er.Endpunkt.Subtract(er.GegenrichtungBuffer.Endpunkt);

    private static float Laenge(Strecke.ElementInfo er)
    {
      var v = Richtung(er);
      return (float)Math.Sqrt(v.X * v.X + v.Y * v.Y);
    }

    // Senkrechte zur Elementrichtung, auf die Breite skaliert und zur angegebenen Seite ausgerichtet
    private static Vector Senkrechte(Location dir, int seite, double breite)
    {
      double len = Math.Sqrt(dir.X * dir.X + dir.Y * dir.Y);
      if (len < 1e-6)
        return new Vector(0, 0);
      return new Vector(dir.Y * breite * seite / len, -dir.X * breite * seite / len);
    }

    // Tiefensuche ueber die Nachfolger bis zum passenden Bahnsteigende-Ereignis (hoechstens MaxLaenge)
    private static void SucheBahnsteig(List<UIElement> result, Strecke.ElementInfo anfang, int seite, Func<Strecke?, Vector> offset)
    {
      int endeTyp = seite > 0 ? BahnsteigendeRechts : BahnsteigendeLinks;
      var stack = new Stack<(Strecke.ElementInfo Element, List<Strecke.ElementInfo> Pfad, float Laenge)>();
      stack.Push((anfang, new List<Strecke.ElementInfo> { anfang }, 0.0f));
      while (stack.Count > 0)
      {
        var (cur, pfad, laenge) = stack.Pop();
        if (cur.HatEreignis(endeTyp))
        {
          result.Add(ZeichnePolygon(pfad, seite, offset));
          continue;
        }
        foreach (var next in cur.NachfolgerBuffer)
        {
          if (next == null)
            continue;
          float neueLaenge = laenge + Laenge(next);
          if (neueLaenge > MaxLaenge)
            continue;
          if (pfad.Contains(next)) // Zyklen vermeiden
            continue;
          var neuerPfad = new List<Strecke.ElementInfo>(pfad) { next };
          stack.Push((next, neuerPfad, neueLaenge));
        }
      }
    }

    private static Polygon ZeichnePolygon(List<Strecke.ElementInfo> pfad, int seite, Func<Strecke?, Vector> offset)
    {
      var dirs = pfad.Select(Richtung).ToList();
      var innen = new List<Point>(pfad.Count + 1);
      var aussen = new List<Point>(pfad.Count + 1);

      // erster Knotenpunkt: Anfang des ersten Elements
      {
        var off = offset(pfad[0].ParentBuffer.Strecke);
        var p = pfad[0].GegenrichtungBuffer.Endpunkt;
        var perp = Senkrechte(dirs[0], seite, BahnsteigBreite);
        innen.Add(new Point(p.X + off.X, p.Y + off.Y));
        aussen.Add(new Point(p.X + off.X + perp.X, p.Y + off.Y + perp.Y));
      }
      // innere Knotenpunkte: Mittel der angrenzenden Senkrechten (zusammenhaengend an Kruemmungen/Weichen)
      for (int i = 1; i < pfad.Count; i++)
      {
        var off = offset(pfad[i].ParentBuffer.Strecke);
        var p = pfad[i].GegenrichtungBuffer.Endpunkt;
        var perp = (Senkrechte(dirs[i - 1], seite, BahnsteigBreite) + Senkrechte(dirs[i], seite, BahnsteigBreite)) / 2.0;
        innen.Add(new Point(p.X + off.X, p.Y + off.Y));
        aussen.Add(new Point(p.X + off.X + perp.X, p.Y + off.Y + perp.Y));
      }
      // letzter Knotenpunkt: Ende des letzten Elements
      {
        var letzter = pfad[pfad.Count - 1];
        var off = offset(letzter.ParentBuffer.Strecke);
        var p = letzter.Endpunkt;
        var perp = Senkrechte(dirs[dirs.Count - 1], seite, BahnsteigBreite);
        innen.Add(new Point(p.X + off.X, p.Y + off.Y));
        aussen.Add(new Point(p.X + off.X + perp.X, p.Y + off.Y + perp.Y));
      }

      var punkte = new PointCollection(innen.Count + aussen.Count);
      foreach (var pt in innen)
        punkte.Add(pt);
      for (int i = aussen.Count - 1; i >= 0; i--)
        punkte.Add(aussen[i]);
      punkte.Freeze();
      return new Polygon { Points = punkte, Fill = s_flaeche, StrokeThickness = 0, IsHitTestVisible = false };
    }

    private static void ZeichneMitte(List<UIElement> result, Strecke.ElementInfo er, int seite, Func<Strecke?, Vector> offset)
    {
      var off = offset(er.ParentBuffer.Strecke);
      var p = er.Endpunkt; // Ereignisse wirken am Ende des Elements
      var dir = Richtung(er);
      double len = Math.Sqrt(dir.X * dir.X + dir.Y * dir.Y);
      if (len < 1e-6)
        return;
      double dx = dir.X / len, dy = dir.Y / len; // Richtung Bahnsteigende
      double px = dy, py = -dx;                   // Senkrechte (symmetrisch verwendet)
      var perp = Senkrechte(dir, seite, BahnsteigBreite / 2.0);
      double bx = p.X + off.X + perp.X;
      double by = p.Y + off.Y + perp.Y;
      const double hoehe = MitteDreieckSeite * 0.8660254037844386;
      const double halbeBasis = MitteDreieckSeite / 2.0;

      var punkte = new PointCollection
      {
        new Point(bx + dx * hoehe, by + dy * hoehe),
        new Point(bx + px * halbeBasis, by + py * halbeBasis),
        new Point(bx - px * halbeBasis, by - py * halbeBasis),
      };
      punkte.Freeze();
      result.Add(new Polygon { Points = punkte, Fill = s_mitte, StrokeThickness = 0, IsHitTestVisible = false });
    }
  }
}
