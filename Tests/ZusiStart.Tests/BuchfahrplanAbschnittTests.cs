// BuchfahrplanAbschnittTests.cs - Version: 8.8.7-osm.252 (2027-01-02) - Lage nach dem Wenden
// BuchfahrplanAbschnittTests.cs - Version: 8.8.7-osm.246 (2027-01-01) - neu: Buchfahrplan an den gefahrenen Abschnitt anpassen
using System.Globalization;
using System.Xml.Linq;
using Xunit;
using ZusiStart.Data;

namespace ZusiStart.Tests
{
  public class BuchfahrplanAbschnittTests
  {
    // A N1 (300 m) - B F (2300) - B N1 (3000) - C F (6000) - C N1 (6800)
    private const string Buchfahrplan = """
      <Zusi><Buchfahrplan Nummer="1" kmStart="10">
      <FplZeile FplLaufweg="6"><FplIcon FplIconNr="1"/><FplName FplNameText="- ZBF A 73 -"/><FplvMax vMax="25"/></FplZeile>
      <FplZeile FplLaufweg="200"><FplName FplNameText="A"/><Fplkm km="10.2"/><FplAbf Abf="2000-01-01 10:00:00"/></FplZeile>
      <FplZeile FplLaufweg="1000"><FplvMax vMax="30"/><Fplkm km="11"/></FplZeile>
      <FplZeile FplLaufweg="1000" FplRglGgl="3"><FplvMax vMax="10"/><Fplkm km="99"/></FplZeile>
      <FplZeile FplLaufweg="1500"><FplvMax/><Fplkm km="11.5" FplSprung="1" FplkmNeu="50"/></FplZeile>
      <FplZeile FplLaufweg="2300"><FplSignaltyp FplSignaltypNr="7"/><Fplkm km="50.8"/></FplZeile>
      <FplZeile FplLaufweg="2800"><FplName FplNameText="B"/><Fplkm km="51.3"/><FplAnk Ank="2000-01-01 10:05:00"/><FplAbf Abf="2000-01-01 10:06:00"/></FplZeile>
      <FplZeile FplLaufweg="3000"><FplSignaltyp FplSignaltypNr="9"/><Fplkm km="51.5"/></FplZeile>
      <FplZeile FplLaufweg="6000"><FplSignaltyp FplSignaltypNr="7"/><Fplkm km="54.5"/></FplZeile>
      <FplZeile FplLaufweg="6600"><FplName FplNameText="C"/><Fplkm km="55.1"/><FplAnk Ank="2000-01-01 10:10:00"/></FplZeile>
      </Buchfahrplan></Zusi>
      """;

    private static DateTime Uhr(string zeit) => DateTime.Parse("2000-01-01 " + zeit, CultureInfo.InvariantCulture);
    private static Zughalt H(string? ank, string? abf, string ort, string signal, bool wendet = false)
      => new(ank == null ? null : Uhr(ank), abf == null ? null : Uhr(abf), ort, signal.Length == 0 ? Array.Empty<string>() : new[] { signal }, wendet);

    private static Zugdaten Zug(bool wendetInB = false) => new("N 1", "Aufgleispunkt -> A N1", new[]
    {
      H("09:59", "10:00", "A", "N1"), H(null, "10:04", "B", "F"), H("10:05", "10:06", "B", "", wendetInB), H(null, "10:06", "B", "N1"), H(null, "10:09", "C", "F"), H("10:10", null, "C", "N1"),
    });

    private static Fahrstrassennetz Netz()
    {
      var punkte = new[] { "A N1", "B F", "B N1", "C F", "C N1" };
      Streckenpunkt P(string name) => new("m", Array.IndexOf(punkte, name) + 1);
      Zugfahrstrasse F(string von, string nach, double laenge) => new($"{von} -> {nach}", von == "Aufgleispunkt" ? new("m", 99) : P(von), P(nach), laenge, Array.Empty<string>());
      var fahrstrassen = new List<Zugfahrstrasse> { F("Aufgleispunkt", "A N1", 300), F("A N1", "B F", 2000), F("B F", "B N1", 700), F("Aufgleispunkt", "B N1", 400), F("B N1", "C F", 3000), F("C F", "C N1", 800) };
      return new(new[] { new Fahrstrassenmodul("m", fahrstrassen, punkte.ToDictionary(p => P(p).Nr, p => (p[..1], p[2..])), new()) });
    }

    private static Startstelle Start(int eintrag, string fahrstrasse) => new(eintrag, "B", "", default, fahrstrasse, false, true);
    private static Endstelle Ende(int eintrag, string ort) => new(eintrag, ort, "", default, true, default, false);

    private static (XDocument Dokument, string Laufwege) Kuerze(Startstelle? start, Endstelle? ende, bool wendetInB = false)
    {
      var dokument = XDocument.Parse(Buchfahrplan);
      var lage = BuchfahrplanAbschnitt.Lage(Netz(), Zug(wendetInB), start, ende);
      Assert.True(BuchfahrplanAbschnitt.Kuerze(dokument, Zug(wendetInB), start, ende, lage!));
      return (dokument, string.Join(",", dokument.Descendants("FplZeile").Select(z => (string?)z.Attribute("FplLaufweg"))));
    }

    [Theory]
    [InlineData(1, "A N1 -> B F", 300)]
    [InlineData(2, "Aufgleispunkt -> B N1", 2600)] // Halt am Bahnsteig, das Signal steht erst im naechsten Eintrag
    [InlineData(2, "B F -> B N1", 2300)]
    public void BeginnDerNeuenStartfahrstrasse(int eintrag, string fahrstrasse, double erwartet)
      => Assert.Equal(new Abschnittslage(erwartet, 6000), BuchfahrplanAbschnitt.Lage(Netz(), Zug(), Start(eintrag, fahrstrasse), Ende(4, "C")));

    [Fact]
    public void LaufwegZaehltAbNeuemStart()
    {
      var (dokument, laufwege) = Kuerze(Start(2, "Aufgleispunkt -> B N1"), null);
      Assert.Equal("0,200,400,3400,4000", laufwege);
      var erste = dokument.Descendants("FplZeile").First();
      Assert.Equal(("- ZBF A 73 -", "30", "51.1"), ((string?)erste.Element("FplName")!.Attribute("FplNameText"), (string?)erste.Element("FplvMax")!.Attribute("vMax"), (string?)erste.Element("Fplkm")!.Attribute("km")));
      Assert.Equal("51.1", (string?)dokument.Descendants("Buchfahrplan").Single().Attribute("kmStart")); // hinter dem Kilometersprung
    }

    [Fact]
    public void OhneNeuenBeginnBleibtDerAnfang()
    {
      var (dokument, laufwege) = Kuerze(null, Ende(3, "B"));
      Assert.Equal("6,200,1000,1000,1500,2300,2800,3000", laufwege); // mit dem Ausfahrsignal
      Assert.Equal("10", (string?)dokument.Descendants("Buchfahrplan").Single().Attribute("kmStart"));
    }

    [Fact]
    public void NachDemWendenZaehltDieBetriebsstelle()
    {
      Assert.Equal(new Abschnittslage(0, null), BuchfahrplanAbschnitt.Lage(Netz(), Zug(true), null, Ende(5, "C")));
      Assert.EndsWith(",2800", Kuerze(null, Ende(3, "B"), true).Laufwege);
    }

    // wendet in B nach dem Signal F; der Zug faehrt dabei 500 m weiter, als die Fahrstrassen lang sind // 8.8.7-osm.252
    [Fact] // 8.8.7-osm.252
    public void LageNachDemWenden() // 8.8.7-osm.252
    { // 8.8.7-osm.252
      var dokument = XDocument.Parse(Buchfahrplan.Replace("\"3000\"", "\"3500\"").Replace("\"6000\"", "\"6500\"").Replace("\"6600\"", "\"7100\"")); // 8.8.7-osm.252
      var signale = BuchfahrplanAbschnitt.Signale(dokument); // 8.8.7-osm.252
      Assert.Equal(new double[] { 2300, 3500, 6500 }, signale); // 8.8.7-osm.252
      var start = Start(4, "B N1 -> C F"); // 8.8.7-osm.252
      Assert.Equal(new Abschnittslage(3500, null, 2301), BuchfahrplanAbschnitt.Lage(Netz(), Zug(true), start, null, signale)); // 8.8.7-osm.252
      Assert.Null(BuchfahrplanAbschnitt.Lage(Netz(), Zug(true), start, null, new double[] { 2300, 3600 })); // ein Signal reicht nicht // 8.8.7-osm.252
      Assert.Equal(6500, BuchfahrplanAbschnitt.Lage(Netz(), Zug(true), null, Ende(4, "C"), signale)!.Ende); // 8.8.7-osm.252
    } // 8.8.7-osm.252

    [Fact] // 8.8.7-osm.252
    public void ZeilenVorDemWendenEntfallen() // 8.8.7-osm.252
    { // 8.8.7-osm.252
      // Die Startfahrstrasse ab 900 reicht hinter den Wendepunkt zurueck // 8.8.7-osm.252
      var dokument = XDocument.Parse(Buchfahrplan); // 8.8.7-osm.252
      Assert.True(BuchfahrplanAbschnitt.Kuerze(dokument, Zug(true), Start(3, ""), null, new Abschnittslage(900, null, 2301))); // 8.8.7-osm.252
      Assert.Equal("0,1900,2100,5100,5700", string.Join(",", dokument.Descendants("FplZeile").Select(z => (string?)z.Attribute("FplLaufweg")))); // 8.8.7-osm.252
      Assert.Equal("49.4", (string?)dokument.Descendants("Buchfahrplan").Single().Attribute("kmStart")); // 8.8.7-osm.252
    } // 8.8.7-osm.252

    [Fact]
    public void UnbekannterBeginn()
      => Assert.Null(BuchfahrplanAbschnitt.Lage(Netz(), Zug(), Start(1, "gibt es nicht"), null));

    [Fact]
    public void EntferntTeileAusserhalbDesAbschnitts()
    {
      var dokument = XDocument.Parse(Buchfahrplan.Replace("<FplZeile FplLaufweg=\"6000\">", "</Buchfahrplan><Buchfahrplan Nummer=\"2\" kmStart=\"3\">\n<FplZeile FplLaufweg=\"6000\">"));
      Assert.True(BuchfahrplanAbschnitt.Kuerze(dokument, Zug(), null, Ende(3, "B"), new Abschnittslage(0, 3000)));
      Assert.Equal("1", (string?)dokument.Descendants("Buchfahrplan").Single().Attribute("Nummer"));
    }
  }
}
