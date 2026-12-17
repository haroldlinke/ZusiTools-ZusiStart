// BildfahrplanControl.Gleisschema.cs - Version: 8.8.6-osm.167 (2026-12-17) - alle Buchfahrplan-Teile einer Datei (ZusiKlassenLib 8.1.1)
// BildfahrplanControl.Gleisschema.cs - Version: 8.8.6-osm.150 (2026-12-16) - neu: Gleisschemalinie (ein-/zweigleisig) aus den Buchfahrplaenen aller Zuege, Filter FplRglGgl
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using ZusiKlassenLib.Fahrplan;

namespace ZusiStart.Controls
{
  // Gleisschemalinie wie im Python-Programm ZusiTimeTableGraph: je Abschnitt zwischen zwei Stationen ein Strich (eingleisig) // 8.8.6-osm.150
  // oder zwei Striche (zweigleisig). FplRglGgl im Buchfahrplan: 1 = eingleisig, 2 = Regelgleis, 3 = Gegengleis. // 8.8.6-osm.150
  // Anders als im Python-Programm werden die Buchfahrplaene aller Zuege ausgewertet (Gegengleis = sicher zweigleisig). // 8.8.6-osm.150
  public partial class BildfahrplanControl // 8.8.6-osm.150
  {
    private const double GsZeile = 12; // Hoehe der Zeile fuer die Gleisschemalinie // 8.8.6-osm.150
    private bool _gsZeigen; // in diesem Plan gezeichnet (Platz ueber den km-Angaben) // 8.8.6-osm.150
    private double GsPlatz => _gsZeigen ? GsZeile : 0; // 8.8.6-osm.150

    // Zeile des Buchfahrplans fuer die Strecke verwenden? Zeilen ohne Angabe immer, sonst nur die Werte aus der Liste (Standard "1,2") // 8.8.6-osm.150
    private static bool RglGglErlaubt(object rglGgl) // 8.8.6-osm.150
    {
      int wert = RglGglWert(rglGgl); // 8.8.6-osm.150
      if (wert == 0) // ohne Angabe // 8.8.6-osm.150
        return true; // 8.8.6-osm.150
      string liste = E.FplRglGgl; // 8.8.6-osm.150
      if (string.IsNullOrWhiteSpace(liste)) // 8.8.6-osm.150
        return true; // 8.8.6-osm.150
      string w = wert.ToString(); // 8.8.6-osm.150
      return liste.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries).Any(t => t.Trim() == w); // 8.8.6-osm.150
    }

    // FplRglGgl als Zahl: 0 = ohne Angabe, 1 = eingleisig, 2 = Regelgleis, 3 = Gegengleis // 8.8.6-osm.150
    private static int RglGglWert(object rglGgl) // 8.8.6-osm.150
    {
      try { return rglGgl == null ? 0 : Convert.ToInt32(rglGgl); } catch { return 0; } // 8.8.6-osm.150
    }

    private class GsAbschnitt // 8.8.6-osm.150
    {
      public int Eingleisig, Regelgleis, Gegengleis; // Anzahl Zeilen // 8.8.6-osm.150
      public readonly HashSet<string> Zuege = new HashSet<string>(); // 8.8.6-osm.150
      public bool? Zweigleisig => Gegengleis > 0 ? true : Eingleisig > 0 ? false : Regelgleis > 0 ? true : (bool?)null; // 8.8.6-osm.150
    }

    private string _gsSchluessel; // Zugliste + Stationen, fuer die _gsAbschnitte gelten // 8.8.6-osm.150
    private Dictionary<string, GsAbschnitt> _gsAbschnitte; // 8.8.6-osm.150

    private static string GsPaar(string a, string b) => string.CompareOrdinal(a, b) < 0 ? a + "\u0001" + b : b + "\u0001" + a; // ohne Richtung // 8.8.6-osm.150

    // Abschnitte zwischen benachbarten Stationen aus allen Buchfahrplaenen bestimmen // 8.8.6-osm.150
    private Dictionary<string, GsAbschnitt> BestimmeGleisanzahl(List<StationPoint> stations) // 8.8.6-osm.150
    {
      var namen = stations.Select(s => s.Name).ToList(); // 8.8.6-osm.150
      string schluessel = $"{(Zugliste == null ? 0 : System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(Zugliste))}|{string.Join("|", namen)}"; // 8.8.6-osm.150
      if (schluessel == _gsSchluessel && _gsAbschnitte != null) // 8.8.6-osm.150
        return _gsAbschnitte; // 8.8.6-osm.150
      var sw = System.Diagnostics.Stopwatch.StartNew(); // 8.8.6-osm.150
      var benachbart = new HashSet<string>(); // 8.8.6-osm.150
      for (int i = 0; i < namen.Count - 1; i++) // 8.8.6-osm.150
        benachbart.Add(GsPaar(namen[i], namen[i + 1])); // 8.8.6-osm.150
      var stationsNamen = new HashSet<string>(namen); // 8.8.6-osm.150
      var abschnitte = new Dictionary<string, GsAbschnitt>(); // 8.8.6-osm.150
      int mitBfp = 0; // 8.8.6-osm.150
      foreach (Zug zug in Zugliste ?? Enumerable.Empty<Zug>()) // 8.8.6-osm.150
      {
        ZusiKlassenLib.Buchfahrplan.Buchfahrplan bfp = null; // 8.8.6-osm.150
        try { bfp = zug.Buchfahrplan; } catch { } // 8.8.6-osm.150
        if (bfp?.FplZeilen == null || bfp.FplZeilen.Count == 0) // 8.8.6-osm.150
          continue; // 8.8.6-osm.150
        mitBfp++; // 8.8.6-osm.150
        string zugName = ZugAnzeigeName(zug); // 8.8.6-osm.150
        string letzteStation = null; // 8.8.6-osm.150
        int ein = 0, regel = 0, gegen = 0; // Zeilen seit der letzten Station // 8.8.6-osm.150
        //foreach (var z in bfp.FplZeilen) // 8.8.6-osm.150 // 8.8.6-osm.167
        foreach (var z in bfp.AlleFplZeilen) // alle Buchfahrplan-Teile der Datei // 8.8.6-osm.167
        {
          switch (RglGglWert(z.RglGgl)) // 8.8.6-osm.150
          {
            case 1: ein++; break; // 8.8.6-osm.150
            case 2: regel++; break; // 8.8.6-osm.150
            case 3: gegen++; break; // 8.8.6-osm.150
          }
          string name = z.Name?.Text; // 8.8.6-osm.150
          if (string.IsNullOrWhiteSpace(name) || !stationsNamen.Contains(name) || name == letzteStation) // 8.8.6-osm.150
            continue; // 8.8.6-osm.150
          if (letzteStation != null) // 8.8.6-osm.150
          {
            string paar = GsPaar(letzteStation, name); // 8.8.6-osm.150
            if (benachbart.Contains(paar)) // 8.8.6-osm.150
            {
              if (!abschnitte.TryGetValue(paar, out var a)) // 8.8.6-osm.150
                abschnitte[paar] = a = new GsAbschnitt(); // 8.8.6-osm.150
              a.Eingleisig += ein; // 8.8.6-osm.150
              a.Regelgleis += regel; // 8.8.6-osm.150
              a.Gegengleis += gegen; // 8.8.6-osm.150
              if (ein + regel + gegen > 0) // 8.8.6-osm.150
                a.Zuege.Add(zugName); // 8.8.6-osm.150
            }
          }
          letzteStation = name; // 8.8.6-osm.150
          ein = regel = gegen = 0; // 8.8.6-osm.150
        }
      }
      _log.Info($"Bildfahrplan Gleisschema: {abschnitte.Count} von {benachbart.Count} Abschnitten bestimmt aus {mitBfp} Buchfahrplaenen, {sw.ElapsedMilliseconds} ms"); // 8.8.6-osm.150
      _gsSchluessel = schluessel; // 8.8.6-osm.150
      _gsAbschnitte = abschnitte; // 8.8.6-osm.150
      return abschnitte; // 8.8.6-osm.150
    }

    // vor dem Berechnen von TopOffset: wird die Linie gezeichnet? // 8.8.6-osm.150
    private void GleisschemaVorbereiten() // 8.8.6-osm.150
    {
      _gsZeigen = E.Gleisschemalinie != null && E.Gleisschemalinie.Sichtbar; // 8.8.6-osm.150
    }

    // Linie zwischen den Stationsnamen und den km-Angaben // 8.8.6-osm.150
    private void ZeichneGleisschema(List<StationPoint> stations) // 8.8.6-osm.150
    {
      if (!_gsZeigen || stations.Count < 2) // 8.8.6-osm.150
        return; // 8.8.6-osm.150
      Dictionary<string, GsAbschnitt> abschnitte; // 8.8.6-osm.150
      try // 8.8.6-osm.150
      {
        abschnitte = BestimmeGleisanzahl(stations); // 8.8.6-osm.150
      }
      catch (Exception ex) // 8.8.6-osm.150
      {
        _log.Error($"Bildfahrplan Gleisschema: {ex}"); // 8.8.6-osm.150
        return; // 8.8.6-osm.150
      }
      var linie = E.Gleisschemalinie; // 8.8.6-osm.150
      double abstand = Math.Max(3, linie.Breite + 2); // Abstand der beiden Striche // 8.8.6-osm.150
      double yMitte = TopOffset - (_kmModus ? KmZeile : 0) - GsZeile / 2; // ueber den km-Angaben // 8.8.6-osm.150
      for (int i = 0; i < stations.Count - 1; i++) // 8.8.6-osm.150
      {
        var a = stations[i]; var b = stations[i + 1]; // 8.8.6-osm.150
        if (a.X < 0 || b.X < 0 || a.Name == b.Name) // 8.8.6-osm.150
          continue; // 8.8.6-osm.150
        abschnitte.TryGetValue(GsPaar(a.Name, b.Name), out var ab); // 8.8.6-osm.150
        bool? zwei = ab?.Zweigleisig; // 8.8.6-osm.150
        double x1 = Math.Min(a.X, b.X) + 2, x2 = Math.Max(a.X, b.X) - 2; // 8.8.6-osm.150
        if (x2 <= x1) // 8.8.6-osm.150
          continue; // 8.8.6-osm.150
        string tipp; // 8.8.6-osm.150
        if (zwei == null) // ohne Angabe im Buchfahrplan: duenn gestrichelt // 8.8.6-osm.150
        {
          var l = new Line { X1 = x1, X2 = x2, Y1 = yMitte, Y2 = yMitte, IsHitTestVisible = false }; // 8.8.6-osm.150
          Gestalte(l, linie, Colors.Orange); // 8.8.6-osm.150
          l.StrokeThickness = Math.Max(1, linie.Breite / 2); // 8.8.6-osm.150
          l.StrokeDashArray = new DoubleCollection { 2, 3 }; // 8.8.6-osm.150
          PlanCanvas.Children.Add(l); // 8.8.6-osm.150
          tipp = $"{a.Name} – {b.Name}\nGleisanzahl unbekannt (kein Buchfahrplan mit Angabe)"; // 8.8.6-osm.150
        }
        else // 8.8.6-osm.150
        {
          foreach (double dy in zwei.Value ? new[] { -abstand / 2, abstand / 2 } : new[] { 0.0 }) // 8.8.6-osm.150
          {
            var l = new Line { X1 = x1, X2 = x2, Y1 = yMitte + dy, Y2 = yMitte + dy, IsHitTestVisible = false }; // 8.8.6-osm.150
            Gestalte(l, linie, Colors.Orange); // 8.8.6-osm.150
            PlanCanvas.Children.Add(l); // 8.8.6-osm.150
          }
          string art = zwei.Value ? "zweigleisig" : "eingleisig"; // 8.8.6-osm.150
          string beleg = ab.Gegengleis > 0 ? $"Gegengleis befahren ({ab.Gegengleis} Zeilen)" : ab.Eingleisig > 0 ? $"eingleisig im Buchfahrplan ({ab.Eingleisig} Zeilen)" : "nur Regelgleis im Buchfahrplan"; // 8.8.6-osm.150
          tipp = $"{a.Name} – {b.Name}: {art}\n{beleg}, aus {ab.Zuege.Count} Zügen"; // 8.8.6-osm.150
          if (ab.Eingleisig > 0 && ab.Gegengleis > 0) // widerspruechlich (z. B. Abschnitt teils eingleisig) // 8.8.6-osm.150
            tipp += $"\nteilweise eingleisig ({ab.Eingleisig} Zeilen)"; // 8.8.6-osm.150
        }
        var flaeche = new Rectangle { Width = x2 - x1, Height = GsZeile, Fill = Brushes.Transparent, ToolTip = tipp }; // fuer den Tooltip // 8.8.6-osm.150
        Canvas.SetLeft(flaeche, x1); // 8.8.6-osm.150
        Canvas.SetTop(flaeche, yMitte - GsZeile / 2); // 8.8.6-osm.150
        PlanCanvas.Children.Add(flaeche); // 8.8.6-osm.150
      }
    }
  }
}
