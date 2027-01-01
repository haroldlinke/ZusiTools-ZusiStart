// ZugwegTests.cs - Version: 8.8.7-osm.248 (2027-01-01) - Module vorab lesen
// ZugwegTests.cs - Version: 8.8.7-osm.245 (2027-01-01) - ausgewaehlter Zug endet frueher
// ZugwegTests.cs - Version: 8.8.7-osm.244 (2027-01-01) - andere Zuege bei Fahrt ab Signal kuerzen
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

    // --- 8.8.7-osm.244: andere Zuege kuerzen ---
    private static Zugkuerzung? Kuerzung(Zugdaten anderer, out Fahrplanauswahl r, string von = "10:40", string bis = "10:41")
    {
      var ich = Z("Ich", "A N1 -> B F", H(von, bis, "B", "F"));
      r = Fahrplanauswahl.Berechne(Netz(), ich, new[] { ich, anderer }, 0, 0, andereKuerzen: true);
      Assert.Contains(anderer, r.Zuege);
      return r.Kuerzungen.GetValueOrDefault(anderer);
    }

    [Fact]
    public void KuerztAnderenZugVornUndHinten()
    {
      // haelt in B (Bahnsteig ohne Signal, dann Signal), wendet spaeter in A und faehrt wieder nach C
      var k = Kuerzung(Z("Z", "Aufgleispunkt -> A N1", H("09:00", "09:00", "A", "N1"), H(null, "10:00", "B", "F"), H("10:10", "10:40", "B", ""), H(null, "10:40", "B", "N1"),
        H("10:45", "10:50", "A", "N1"), H(null, "11:00", "B", "F"), H(null, "11:10", "B", "N1"), H("11:30", null, "C", "N1")), out var r);
      Assert.Equal(new Startstelle(2, "B", "N1", Uhr("10:10")!.Value, "B F -> B N1", false, true), k!.Anfang);
      Assert.Equal((Uhr("10:40"), 5), (k.Aufgleiszeit, k.LetzterEintrag)); // steht schon seit 10:10, gleist zu Beginn des Zeitfensters auf
      Assert.Equal("a,b", Text(r.Module));                                  // ohne c und x am Ende des Laufwegs
    }

    [Fact]
    public void KuerztNichtUeberDasWendenHinaus()
    {
      var k = Kuerzung(Z("Z", "Aufgleispunkt -> A N1", H("09:00", "09:00", "A", "N1"), H("09:10", "09:20", "B", "F", wendet: true), H("10:20", "10:45", "B", "N1"), H("11:00", null, "C", "N1")), out _);
      Assert.Equal((1, Uhr("09:10"), null), (k!.Anfang!.ErsterEintrag, k.Aufgleiszeit, k.LetzterEintrag)); // hinten bleibt es beim letzten Eintrag
    }

    [Theory]
    [InlineData(100, "Aufgleispunkt -> A N1")] // moeglichst ab Aufgleispunkt
    [InlineData(101, "B N1 -> A N1")]          // dort zu lang
    [InlineData(901, null)]
    public void StartfahrstrasseMussLangGenugSein(double laenge, string? name)
    {
      var netz = Netz();
      var weg = netz.SucheWeg(Z("Z", "B N1 -> A N1", H("10:00", "10:00", "A", "N1")));
      Assert.Equal(name, netz.Startfahrstrasse(weg.Abschnitte[0].Fahrstrasse, laenge)?.Name);
    }

    [Fact]
    public void SchreibtGekuerzteZuegeInDenFahrplan()
    {
      static string Eintrag(string ort, string zeiten) => $"""<FahrplanEintrag {zeiten} Betrst="{ort}"><FahrplanSignalEintrag FahrplanSignal="N1"/></FahrplanEintrag>""";
      string Zug(string nummer, string b) => $"""<trn Gattung="N" Nummer="{nummer}" FahrstrName="alt" spAnfang="5">{Eintrag("A", "Abf=\"2000-01-01 09:00:00\"")}{Eintrag("B", b)}{Eintrag("C", "Abf=\"2000-01-01 11:00:00\"")}{Eintrag("D", "Abf=\"2000-01-01 12:00:00\"")}</trn>""";
      string datei = Datei("T.fpn"), b = "Ank=\"2000-01-01 10:00:00\" Abf=\"2000-01-01 10:40:00\"";
      File.WriteAllText(datei, $"<Zusi><Fahrplan AnfangsZeit=\"2000-01-01 09:00:00\">{Zug("1", b)}{Zug("1", b)}{Zug("2", b)}</Fahrplan></Zusi>");
      var k = new Zugkuerzung(new Startstelle(1, "B", "N1", Uhr("10:00")!.Value, "neu", false, true), Uhr("10:30"), 2);

      Assert.Equal(new[] { "N 3" }, StartAbSignal.KuerzeAndere(datei, new (string?, string?, Zugkuerzung)[] { ("N", "1", k), ("N", "1", k), ("N", "3", k) }));

      var zuege = XDocument.Load(datei).Descendants("trn").ToList();
      string Orte(XElement z) => string.Concat(z.Elements("FahrplanEintrag").Select(e => (string?)e.Attribute("Betrst")));
      Assert.Equal(new[] { "BC", "BC", "ABCD" }, zuege.Select(Orte));
      Assert.Equal(("neu", null, "2000-01-01 10:30:00"), ((string?)zuege[0].Attribute("FahrstrName"), (string?)zuege[0].Attribute("spAnfang"), (string?)zuege[0].Element("FahrplanEintrag")!.Attribute("Ank")));
      Assert.Equal("alt", (string?)zuege[2].Attribute("FahrstrName"));
    }

    [Fact] // 8.8.7-osm.245
    public void AusgewaehlterZugEndetFrueher()
    {
      var zug = new ZusiKlassenLib.Fahrplan.Zug(null, XElement.Parse("""
        <Zug Gattung="N" Nummer="1" FahrstrName="Aufgleispunkt -&gt; A N1">
        <FahrplanEintrag Ank="2000-01-01 10:00:00" Abf="2000-01-01 10:01:00" Betrst="A"/>
        <FahrplanEintrag Ank="2000-01-01 11:00:00" Abf="2000-01-01 11:01:00" Betrst="B"/>
        <FahrplanEintrag Ank="2000-01-01 12:00:00" Abf="2000-01-01 12:01:00" Betrst="C"/>
        <FahrzeugVarianten Bezeichnung="default" ZufallsWert="1"/></Zug>
        """));
      var d = FahrplanauswahlLader.Uebernimm(zug, "0123", ende: new Endstelle(1, "B", "", default, true, default, false));
      Assert.Equal((2, Uhr("11:01")), (d.Halte.Count, d.Abgleiszeit));
      Assert.Equal(3, FahrplanauswahlLader.Uebernimm(zug, "0123").Halte.Count);
    }

    [Fact] // 8.8.7-osm.248
    public async Task VorabGelesenesModulWirdNichtNochmalGelesen()
    {
      string pfad = Datei("V.st3");
      string Inhalt(string signal) => $"""
        <?xml version="1.0" encoding="UTF-8"?><Zusi><Info DateiTyp="Strecke" Version="A.1" MinVersion="A.1"/><Strecke>
        <ReferenzElemente ReferenzNr="1" StrElement="1" StrNorm="1" RefTyp="4"/>
        <StrElement Nr="1"><g/><b X="100"/><InfoNormRichtung><Signal NameBetriebsstelle="V" Signalname="{signal}"><p/><phi/></Signal></InfoNormRichtung></StrElement>
        <Fahrstrasse FahrstrName="Aufgleispunkt -&gt; V" FahrstrTyp="TypZug" Laenge="100"><FahrstrStart Ref="9"><Datei/></FahrstrStart><FahrstrZiel Ref="1"><Datei/></FahrstrZiel></Fahrstrasse>
        </Strecke></Zusi>
        """;
      string Fehler(string signal) => FahrplanauswahlLader.LadeNetz(new[] { FahrplanauswahlLader.Modulpfad(pfad) }).SucheWeg(Z("Z", "Aufgleispunkt -> V", H("10:00", "10:01", "V", signal))).Fehler;
      File.WriteAllText(pfad, Inhalt("A"));
      DateTime stand = File.GetLastWriteTimeUtc(pfad);
      await FahrplanauswahlLader.LiesVorab(new[] { pfad }, 0);

      File.WriteAllText(pfad, Inhalt("B"));
      File.SetLastWriteTimeUtc(pfad, stand); // gleicher Stand: der gemerkte Inhalt gilt
      Assert.Equal("", Fehler("A"));
      File.SetLastWriteTimeUtc(pfad, stand.AddSeconds(5));
      Assert.Equal("", Fehler("B"));
    }
  }
}
