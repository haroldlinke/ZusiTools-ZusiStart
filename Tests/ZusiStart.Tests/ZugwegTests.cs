// ZugwegTests.cs - Version: 8.8.7-osm.242 (2027-01-01) - Auswahl aus gelesenen Zuegen und Modulen
// ZugwegTests.cs - Version: 8.8.7-osm.241 (2027-01-01) - neu: Weg eines Zuges und Auswahl der Zuege und Module
using System.Xml.Linq;
using Xunit;
using ZusiStart.Data;

namespace ZusiStart.Tests
{
  public class ZugwegTests : MitOrdner
  {
    // Strecke a - b - c, dazu d: nur Nachbar von b. Referenzpunkte: Signale je Modul
    //   a: 1 = A N1    b: 1 = B N1, 2 = B N2 (Stumpfgleis), 3 = B F    c: 1 = C N1
    private static Zugfahrstrasse F(string name, string von, int vonNr, string nach, int nachNr, double laenge, params string[] weichen)
      => new(name, new(von, vonNr), new(nach, nachNr), laenge, weichen);

    private static Fahrstrassennetz Netz() => new(new[]
    {
      new Fahrstrassenmodul("a", new()
      {
        F("Aufgleispunkt -> A N1", "a", 9, "a", 1, 100),
        F("A N1 -> B F", "a", 1, "b", 3, 1000),
      }, new() { [1] = ("A", "N1") }, new() { "b" }),
      new Fahrstrassenmodul("b", new()
      {
        F("B F -> B N1", "b", 3, "b", 1, 500),
        F("B F -> B N2", "b", 3, "b", 2, 100),
        F("B N1 -> C N1", "b", 1, "c", 1, 2000, "x"),
        F("Umweg B F -> C N1", "b", 3, "c", 1, 9000),
        F("B N1 -> A N1", "b", 1, "a", 1, 900),
      }, new() { [1] = ("B", "N1"), [2] = ("B", "N2"), [3] = ("B", "F") }, new() { "a", "c", "d" }),
      new Fahrstrassenmodul("c", new() { F("Aufgleispunkt -> C N1", "c", 9, "c", 1, 100) }, new() { [1] = ("C", "N1") }, new() { "b" }),
    });

    private static DateTime? Uhr(string? zeit) => zeit == null ? null : DateTime.Parse("2000-01-01 " + zeit);
    private static Zughalt H(string? ank, string? abf, string ort, string signale, bool wendet = false)
      => new(Uhr(ank), Uhr(abf), ort, signale.Split(',', StringSplitOptions.RemoveEmptyEntries), wendet);
    private static Zugdaten Z(string name, string start, params Zughalt[] halte) => new(name, start, halte);
    private static string Weg(Zugdaten z) => string.Join(" | ", Netz().SucheWeg(z).Abschnitte.Select(a => a.Fahrstrasse.Name));
    private static string Text(IEnumerable<string> namen) => string.Join(",", namen.OrderBy(n => n, StringComparer.Ordinal));

    private static Zugdaten AnachC(string name = "AC", string ab = "10:00", string an = "10:20")
      => Z(name, "Aufgleispunkt -> A N1", H(ab, ab, "A", "N1"), H(null, an, "C", "N1"));

    [Fact]
    public void NimmtDenKuerzestenWeg()
      => Assert.Equal("Aufgleispunkt -> A N1 | A N1 -> B F | B F -> B N1 | B N1 -> C N1", Weg(AnachC()));

    [Fact]
    public void ErstesSignalHatVorrang()
      => Assert.EndsWith("B F -> B N1", Weg(Z("Z", "Aufgleispunkt -> A N1", H("10:00", "10:00", "A", "N1"), H("10:10", "10:11", "B", "N1,N2"))));

    [Fact]
    public void WeichtBeiStumpfgleisAus()
      => Assert.EndsWith("B F -> B N1 | B N1 -> C N1",
           Weg(Z("Z", "Aufgleispunkt -> A N1", H("10:00", "10:00", "A", "N1"), H("10:10", "10:11", "B", "N2,N1"), H("10:20", null, "C", "N1"))));

    [Fact]
    public void NachDemWendenBeginntDerWegNeu()
      => Assert.Equal("Aufgleispunkt -> C N1 | Aufgleispunkt -> A N1",
           Weg(Z("Z", "Aufgleispunkt -> C N1", H("10:00", "10:05", "C", "N1", wendet: true), H("10:20", null, "A", "N1"))));

    [Theory]
    [InlineData("gibt es nicht", "A", "N1", "Startfahrstraße")]
    [InlineData("Aufgleispunkt -> A N1", "X", "N7", "kein Weg zu X N7")]
    public void MeldetFehlendenWeg(string start, string ort, string signal, string fehler)
      => Assert.Contains(fehler, Netz().SucheWeg(Z("Z", start, H("10:00", "10:01", ort, signal))).Fehler);

    [Fact]
    public void WaehltZuegeUndModule()
    {
      var ausgewaehlt = Z("Ich", "Aufgleispunkt -> A N1", H("10:00", "10:00", "A", "N1")); // braucht a, Nachbar b
      var zuege = new[]
      {
        ausgewaehlt,
        AnachC("gleichzeitig", "09:50", "10:20"),
        AnachC("zu spaet", "11:00", "11:20"),
        Z("woanders", "Aufgleispunkt -> C N1", H("09:00", "11:00", "C", "N1")),
        AnachC("LOD aus", "10:00", "10:20") with { LodErlaubt = false },
      };
      var r = Fahrplanauswahl.Berechne(Netz(), ausgewaehlt, zuege, 0, 0);
      Assert.False(r.AlleModule);
      Assert.Equal("Ich", Text(r.Zuege.Select(z => z.Name)));
      Assert.Equal("a,b", Text(r.Module));

      r = Fahrplanauswahl.Berechne(Netz(), ausgewaehlt, zuege, 10, 0); // Vorlauf: 09:50 liegt jetzt im Zeitfenster
      Assert.Equal("Ich,gleichzeitig", Text(r.Zuege.Select(z => z.Name)));
      Assert.Equal("a,b,c,x", Text(r.Module)); // ganzer Laufweg des anderen Zuges, auch das Modul der Weichen
    }

    [Fact]
    public void OhneWegBleibenZugUndAlleModule()
    {
      var ich = AnachC("Ich");
      var r = Fahrplanauswahl.Berechne(Netz(), ich, new[] { ich, Z("unklar", "gibt es nicht", H("10:00", "10:10", "B", "N1")) }, 0, 0);
      Assert.True(r.AlleModule);
      Assert.Equal("Ich,unklar", Text(r.Zuege.Select(z => z.Name)));
      Assert.Contains("unklar", Assert.Single(r.Hinweise));
    }

    [Fact]
    public void LiestFahrstrassenUndSignale()
    {
      string pfad = Datei("M.st3");
      File.WriteAllText(pfad, """
        <?xml version="1.0" encoding="UTF-8"?><Zusi><Info DateiTyp="Strecke" Version="A.1" MinVersion="A.1"/><Strecke>
        <ModulDateien><Datei Dateiname="Routes\X\Nachbar.st3"/></ModulDateien>
        <ReferenzElemente ReferenzNr="5" StrElement="1" StrNorm="1" RefTyp="4"/><ReferenzElemente ReferenzNr="6" StrElement="1" RefTyp="4"/>
        <StrElement Nr="1"><g/><b X="100"/><InfoNormRichtung><Signal NameBetriebsstelle="M" Signalname="N1"><p/><phi/></Signal></InfoNormRichtung><InfoGegenRichtung><Signal NameBetriebsstelle="M" Signalname="P1"><p/><phi/></Signal></InfoGegenRichtung></StrElement>
        <Fahrstrasse FahrstrName="M N1 -&gt; M P1" FahrstrTyp="TypZug" Laenge="12.5"><FahrstrStart Ref="5"><Datei/></FahrstrStart><FahrstrZiel Ref="6"><Datei Dateiname="Routes\X\Ziel.st3"/></FahrstrZiel></Fahrstrasse>
        <Fahrstrasse FahrstrName="Rangieren" FahrstrTyp="TypRangier"><FahrstrStart Ref="5"><Datei/></FahrstrStart><FahrstrZiel Ref="6"><Datei/></FahrstrZiel></Fahrstrasse>
        </Strecke></Zusi>
        """);
      var m = FahrplanauswahlLader.LeseModul(pfad, @"routes\x\m.st3");
      var f = Assert.Single(m.Fahrstrassen);
      Assert.Equal(("M N1 -> M P1", new Streckenpunkt(@"routes\x\m.st3", 5), new Streckenpunkt(@"routes\x\ziel.st3", 6), 12.5), (f.Name, f.Start, f.Ziel, f.Laenge));
      Assert.Equal((("M", "N1"), ("M", "P1")), (m.Signale[5], m.Signale[6]));
      Assert.Equal(new[] { @"routes\x\nachbar.st3" }, m.Nachbarn);
    }

    [Fact]
    public void GekuerzterZugBeginntAnDerStartstelle()
    {
      var x = XElement.Parse("""
        <Zug Gattung="N" Nummer="1" FahrstrName="Aufgleispunkt -&gt; A N1">
        <FahrplanEintrag Ank="2000-01-01 10:00:00" Abf="2000-01-01 10:00:00" Betrst="A"><FahrplanSignalEintrag FahrplanSignal="N1"/></FahrplanEintrag>
        <FahrplanEintrag Abf="2000-01-01 10:10:00" Betrst="B" FzgVerbandAktion="2"><FahrplanSignalEintrag FahrplanSignal="F"/></FahrplanEintrag>
        <FahrzeugVarianten Bezeichnung="default" ZufallsWert="1"/>
        </Zug>
        """);
      var zug = new ZusiKlassenLib.Fahrplan.Zug(null, x);
      var z = FahrplanauswahlLader.Uebernimm(zug, "0123", new Startstelle(1, "B", "F", Uhr("10:10")!.Value, "A N1 -> B F", false, false));
      Assert.Equal(("N 1", "A N1 -> B F", Uhr("10:09"), true), (z.Name, z.Startfahrstrasse, z.Aufgleiszeit, z.LodErlaubt));
      Assert.True(Assert.Single(z.Halte).Verbandsaktion);
      Assert.False(FahrplanauswahlLader.Uebernimm(zug, "123").LodErlaubt);
      Assert.Equal(2, FahrplanauswahlLader.Uebernimm(zug, "0").Halte.Count);
    }

    // wie in BuildTempTimeTable: der Zug aus einer Zugdatei steht danach als <trn> im Fahrplan, Zusi liest ihn dort
    [Fact]
    public void ZugStehtImFahrplanSelbst()
    {
      string zugdatei = Datei("N1.trn"), fahrplan = Datei("Alt.fpn"), neu = Datei("Neu.fpn");
      File.WriteAllText(zugdatei, """
        <?xml version="1.0" encoding="UTF-8"?><Zusi><Info DateiTyp="Zug" Version="A.7" MinVersion="A.1"/>
        <Zug Gattung="N" Nummer="1" FahrstrName="Aufgleispunkt -&gt; A N1"><Datei Dateiname="Timetables\Alt.fpn" NurInfo="1"/>
        <FahrplanEintrag Ank="2000-01-01 10:00:00" Abf="2000-01-01 10:01:00" Betrst="A"><FahrplanSignalEintrag FahrplanSignal="N1"/></FahrplanEintrag>
        <FahrzeugVarianten Bezeichnung="default" ZufallsWert="1"/></Zug></Zusi>
        """);
      File.WriteAllText(fahrplan, """
        <?xml version="1.0" encoding="UTF-8"?><Zusi><Info DateiTyp="Fahrplan" Version="A.7" MinVersion="A.1"/>
        <Fahrplan AnfangsZeit="2000-01-01 09:00:00" trnDateien="1"><Zug><Datei Dateiname="Timetables\Alt\N1.trn"/></Zug><StrModul><Datei Dateiname="Routes\A.st3"/><p/><phi/></StrModul></Fahrplan></Zusi>
        """);
      var quelle = new ZusiKlassenLib.Fahrplan.ZugDatei(null, zugdatei);
      quelle.Parse(true);
      var alt = new ZusiKlassenLib.TimeTable.TimeTableFile(fahrplan);
      alt.Parse(true);

      var tt = new ZusiKlassenLib.TimeTable.TimeTable(null, alt.Root, false);
      var zug = new ZusiKlassenLib.Fahrplan.Zug(null, quelle.Root);
      _ = new ZusiKlassenLib.Fahrplan.ZugDatei(Datei("N1_neu.trn"), zug);
      zug.NodeName = "trn";
      tt.Trains.Add(new ZusiKlassenLib.TimeTable.TrainReference(zug));
      new ZusiKlassenLib.TimeTable.TimeTableFile(alt, tt).SaveAs(neu);

      var x = XDocument.Load(neu).Root!.Element("Fahrplan")!;
      Assert.Equal(new[] { "trn", "StrModul" }, x.Elements().Select(e => e.Name.LocalName));
      Assert.Equal("N1", (string?)x.Element("trn")!.Element("FahrplanEintrag")!.Element("FahrplanSignalEintrag")!.Attribute("FahrplanSignal"));
      Assert.NotNull(x.Element("trn")!.Element("FahrzeugVarianten"));
      Assert.False(File.Exists(Datei("N1_neu.trn")));
      var gelesen = new ZusiKlassenLib.TimeTable.TimeTableFile(neu);
      gelesen.Parse(true);
      Assert.Equal("1", Assert.Single(gelesen.Root.Trains).Train.Nummer);
    }

    [Fact] // 8.8.7-osm.242
    public void WaehltAusGelesenenDateien()
    {
      string Modul(string ort)
      {
        string pfad = Datei(ort + ".st3");
        File.WriteAllText(pfad, $"""
          <?xml version="1.0" encoding="UTF-8"?><Zusi><Info DateiTyp="Strecke" Version="A.1" MinVersion="A.1"/><Strecke>
          <ReferenzElemente ReferenzNr="1" StrElement="1" StrNorm="1" RefTyp="4"/>
          <StrElement Nr="1"><g/><b X="100"/><InfoNormRichtung><Signal NameBetriebsstelle="{ort}" Signalname="N1"><p/><phi/></Signal></InfoNormRichtung></StrElement>
          <Fahrstrasse FahrstrName="Aufgleispunkt -&gt; {ort} N1" FahrstrTyp="TypZug" Laenge="100"><FahrstrStart Ref="9"><Datei/></FahrstrStart><FahrstrZiel Ref="1"><Datei/></FahrstrZiel></Fahrstrasse>
          </Strecke></Zusi>
          """.TrimStart());
        return pfad;
      }
      ZusiKlassenLib.Fahrplan.Zug Zug(string nummer, string ort, string zeit) => new(null, XElement.Parse($"""
        <Zug Gattung="N" Nummer="{nummer}" FahrstrName="Aufgleispunkt -&gt; {ort} N1">
        <FahrplanEintrag Ank="2000-01-01 {zeit}:00" Abf="2000-01-01 {zeit}:30" Betrst="{ort}"><FahrplanSignalEintrag FahrplanSignal="N1"/></FahrplanEintrag>
        <FahrzeugVarianten Bezeichnung="default" ZufallsWert="1"/></Zug>
        """));
      var module = new[] { Modul("A"), Modul("B") };
      var zuege = new[] { Zug("1", "A", "10:00"), Zug("2", "A", "10:00"), Zug("3", "B", "10:00"), Zug("4", "A", "12:00") };

      var r = FahrplanauswahlLader.Waehle(zuege[0], zuege, module, "0123", 0, 0);
      Assert.Equal("1,2", Text(r.Zuege.Select(z => z.Nummer)));
      Assert.False(r.AlleModule);
      Assert.Equal(FahrplanauswahlLader.Modulpfad(module[0]), Assert.Single(r.Module));
      Assert.Equal("1,2,4", Text(FahrplanauswahlLader.Waehle(zuege[0], zuege, module, "0123", 0, 120).Zuege.Select(z => z.Nummer)));
    }
  }
}
