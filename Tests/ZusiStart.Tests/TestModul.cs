// TestModul.cs - Version: 8.8.7-osm.226 (2026-12-29) - neu: kleines Streckenmodul fuer die Tests
using ZusiCLIProject.Routegraph2;
using ZusiCLIProject.Routegraph2.Modell;

namespace ZusiStart.Tests
{
  /// <summary>
  /// Bahnhof mit zwei Gleisen, alle Elemente in Normrichtung von links nach rechts:
  /// <code>
  ///   A(1) - 2 - 3 - 4 - 7 - B(8) - 9 - C(10)      gerade, ohne Einschraenkung
  ///            \\ 5 - 6 /                          abzweigend, Signalgeschwindigkeit 40 km/h
  /// </code>
  /// Weichen an 2 (Referenz 102) und 7 (Referenz 107).
  /// </summary>
  internal static class TestModul
  {
    public const string Pfad = @"Routes\Test\Bahnhof.st3";
    public const float V40 = 40 / 3.6f;

    public static Strecke Baue(int flagsB = 0, bool kennlichtB = false, bool vorzugAbzweig = false)
    {
      var s = new Strecke { Pfad = Pfad, Vollpfad = Pfad };
      Element(s, 1, 0, 0, 100, 0, norm: new[] { 2 });
      Element(s, 2, 100, 0, 200, 0, norm: new[] { 3, 5 }, gegen: new[] { 1 }).Priotausch = vorzugAbzweig;
      Element(s, 3, 200, 0, 300, 0, norm: new[] { 4 }, gegen: new[] { 2 });
      Element(s, 4, 300, 0, 400, 0, norm: new[] { 7 }, gegen: new[] { 3 });
      var e5 = Element(s, 5, 200, 0, 300, 20, norm: new[] { 6 }, gegen: new[] { 2 });
      Element(s, 6, 300, 20, 400, 0, norm: new[] { 7 }, gegen: new[] { 5 });
      Element(s, 7, 400, 0, 500, 0, norm: new[] { 8 }, gegen: new[] { 4, 6 });
      Element(s, 8, 500, 0, 600, 0, norm: new[] { 9 }, gegen: new[] { 7 });
      Element(s, 9, 600, 0, 700, 0, norm: new[] { 10 }, gegen: new[] { 8 });
      Element(s, 10, 700, 0, 800, 0, gegen: new[] { 9 });
      e5.BlueDirectionInfo.Ereignisse = new List<EreignisInfo> { new() { Er = 1, Wert = V40 } };

      Signal(s, 1, "A");
      Signal(s, 8, "B", flagsB, kennlichtB);
      Signal(s, 10, "C");
      s.Referenzen.Add(new Strecke.Referenz { Nr = 102, ElementNr = 2, StrNorm = true, Typ = 3 });
      s.Referenzen.Add(new Strecke.Referenz { Nr = 107, ElementNr = 7, StrNorm = false, Typ = 3 });
      StreckenLader.Abschliessen(s);
      foreach (var e in s.Streckenelemente)
        e.AktualisiereNachfolgerBuffer();
      return s;
    }

    public static Strecke.ElementInfo Start(Strecke s, int nummer = 1) => s.ElementNr(nummer)!.BlueDirectionInfo;

    public static FahrwegErgebnis Suche(Strecke s, int nummer = 1) => FahrwegSuche.Suche(Start(s, nummer), FahrstrTyp.Zug);

    public static int[] Nummern(Fahrweg weg) => weg.Pfad.Select(e => e.ParentBuffer.Nummer).ToArray();

    private static Strecke.Element Element(Strecke s, int nummer, float x1, float y1, float x2, float y2, int[]? norm = null, int[]? gegen = null)
    {
      var e = new Strecke.Element
      {
        Strecke = s,
        Nummer = nummer,
        GreenLocation = new Location(x1, y1, 0),
        BlueLocation = new Location(x2, y2, 0),
        Anschluss = 0xFF00, // die Vorgaenger werden in Gegenrichtung befahren
        NachNormNr = norm?.ToList(),
        NachGegenNr = gegen?.ToList(),
      };
      s.Streckenelemente.Add(e);
      return e;
    }

    private static void Signal(Strecke s, int element, string name, int flags = 0, bool kennlicht = false)
    {
      var zeilen = new List<SignalZeile> { new(FahrstrTyp.Zug, 0, 0), new(FahrstrTyp.Zug, -1, 0) };
      if (kennlicht)
        zeilen.Add(new SignalZeile(FahrstrTyp.Zug, -2, 0));
      s.Streckenelemente.Single(e => e.Nummer == element).BlueDirectionInfo.Signale.Add(
        new SignalInfo { NameBetriebsstelle = "Test", Signalname = name, Flags = flags, Zeilen = zeilen.ToArray() });
      s.Referenzen.Add(new Strecke.Referenz { Nr = 200 + element, ElementNr = element, StrNorm = true, Typ = 4 });
    }
  }
}
