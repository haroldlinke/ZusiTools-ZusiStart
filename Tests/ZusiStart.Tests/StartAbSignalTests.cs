// StartAbSignalTests.cs - Version: 8.8.7-osm.252 (2027-01-02) - Beginn nach dem Wenden
// StartAbSignalTests.cs - Version: 8.8.7-osm.251 (2027-01-01) - Signale am Gegengleis
// StartAbSignalTests.cs - Version: 8.8.7-osm.245 (2027-01-01) - Abschnitt fahren: Ende der Fahrt
// StartAbSignalTests.cs - Version: 8.8.7-osm.243 (2027-01-01) - Test fuer ZugKuerzen auskommentiert
// StartAbSignalTests.cs - Version: 8.8.7-osm.236 (2026-12-31) - geladener Zug wird wie die Zugdatei gekuerzt
// StartAbSignalTests.cs - Version: 8.8.7-osm.235 (2026-12-30) - Halt oder Durchfahrt an der Startstelle
// StartAbSignalTests.cs - Version: 8.8.7-osm.234 (2026-12-30) - temporaerer Fahrplan mit <trn>
// StartAbSignalTests.cs - Version: 8.8.7-osm.233 (2026-12-30) - neu: Startstellen ermitteln und Zug kuerzen
using System.Text;
using System.Xml.Linq;
using Xunit;
using ZusiStart.Data;
//using ZusiStart.KlLib2; // 8.8.7-osm.236 // 8.8.7-osm.243
//using Zusi = ZusiCLIProject.FileLibrary.Zusi3.Zusi; // 8.8.7-osm.236 // 8.8.7-osm.243

namespace ZusiStart.Tests
{
  public class StartAbSignalTests : MitOrdner
  {
    private const string Zug = """
      <Zug Gattung="N" Nummer="5505" FplZuglaenge="90" spAnfang="10" StartVorschubweg="50" FahrstrName="Aufgleispunkt -&gt; Aachen Hbf N3">
      <Datei Dateiname="Timetables\A.fpn" NurInfo="1"/>
      <FahrplanEintrag Ank="1979-07-27 04:08:00" Abf="1979-07-27 04:15:00" Betrst="Aachen Hbf"><FahrplanSignalEintrag FahrplanSignal="N3"/></FahrplanEintrag>
      <FahrplanEintrag Abf="1979-07-27 04:22:00" Betrst="Abzw Richterich"><FahrplanSignalEintrag FahrplanSignal="K"/></FahrplanEintrag>
      <FahrplanEintrag Abf="1979-07-27 04:24:00" Betrst="Kohlscheid"><FahrplanSignalEintrag FahrplanSignal="A"/><FahrplanFahrstrasseEintrag FahrplanFahrstrasse="Kohlscheid A -&gt; Kohlscheid E1 (rechts)"/></FahrplanEintrag>
      <FahrplanEintrag Ank="1979-07-27 04:24:30" Abf="1979-07-27 04:25:00" Betrst="Kohlscheid"/>
      <FahrplanEintrag Abf="1979-07-27 04:25:00" Betrst="Kohlscheid"><FahrplanSignalEintrag FahrplanSignal="E1"/></FahrplanEintrag>
      <FahrplanEintrag Ank="1979-07-27 04:28:40" Abf="1979-07-27 04:29:20" Betrst="Herzogenrath"><FahrplanSignalEintrag FahrplanSignal="N1"/><FahrplanSignalEintrag FahrplanSignal="N3"/></FahrplanEintrag>
      </Zug>
      """;

    private static readonly Startfahrstrasse[] Fahrstrassen =
    {
      new("Aufgleispunkt -> Aachen Hbf N3", 300),
      new("Abzw Richterich K -> Kohlscheid A", 1500),
      new("Kohlscheid A -> Kohlscheid E1", 700),
      new("Kohlscheid A -> Kohlscheid E1 (rechts)", 700),
      new("Herzogenrath A -> Herzogenrath N3", 800),
      new("Aufgleispunkt -> Herzogenrath N3", 200),
      new("Aufgleispunkt -> Herzogenrath N1", 50),
    };

    private static List<Startstelle> Stellen(XElement zug) => StartAbSignal.Ermittle(zug, Fahrstrassen);

    [Fact]
    public void StartfahrstrasseEndetAmGewaehltenSignal()
    {
      Assert.Equal(new[]
      {
        "2 Kohlscheid A 04:24:00 Abzw Richterich K -> Kohlscheid A",
        "3 Kohlscheid E1 04:24:30 Kohlscheid A -> Kohlscheid E1 (rechts)", // vorgeschriebene Fahrstrasse, Halt davor bleibt
        "5 Herzogenrath N1 04:28:40 Aufgleispunkt -> Herzogenrath N1",
        "5 Herzogenrath N3 04:28:40 Aufgleispunkt -> Herzogenrath N3",     // Aufgleispunkt vor Hauptsignal
      }, Stellen(XElement.Parse(Zug)).Select(s => $"{s.ErsterEintrag} {s.Betriebsstelle} {s.Signal} {s.ZeitText} {s.Fahrstrasse}"));
    }

    [Theory] // 8.8.7-osm.251
    [InlineData("Abzw Richterich K -> Kohlscheid A\\")] // Signal am Gegengleis
    [InlineData("Abzw Richterich K -> Kohlscheid A\\ (1)")]
    [InlineData("Aachen Hbf N3 -> Kohlscheid A (Kbd)")] // anderes Signal, dessen Name mit einer Klammer endet
    public void StartNichtAmFalschenSignal(string falsch) // 8.8.7-osm.251
    {
      var fahrstrassen = Fahrstrassen.Where(f => f.Name != "Abzw Richterich K -> Kohlscheid A")
        .Append(new(falsch, 1500)).Append(new("Sbk 21 Sbk 21 -> Kohlscheid A", 1500));
      Assert.Equal("Sbk 21 Sbk 21 -> Kohlscheid A", StartAbSignal.Ermittle(XElement.Parse(Zug), fahrstrassen).Single(s => s.Signal == "A").Fahrstrasse);
    }

    [Fact]
    public void ZuKurzeFahrstrasseWirdGekennzeichnet()
      => Assert.Equal(new[] { "N1" }, Stellen(XElement.Parse(Zug)).Where(s => s.ZuKurz).Select(s => s.Signal));

    [Fact]
    public void OhneHaltStartetDerZugImFahren() // 8.8.7-osm.235
      => Assert.Equal(new[] { "fahrend ab Abzw Richterich K", "steht vor dem Signal", "steht vor dem Signal", "steht vor dem Signal" },
                      Stellen(XElement.Parse(Zug)).Select(s => s.StartText));

    //[Fact] // 8.8.7-osm.252
    //public void NachWendenKeineStartstelleMehr() // 8.8.7-osm.252
    //{ // 8.8.7-osm.252
      //var zug = XElement.Parse(Zug); // 8.8.7-osm.252
      //zug.Elements("FahrplanEintrag").ElementAt(3).SetAttributeValue("FzgVerbandAktion", "2"); // 8.8.7-osm.252
      //Assert.Equal(new[] { "A", "E1" }, Stellen(zug).Select(s => s.Signal)); // 8.8.7-osm.252
    //} // 8.8.7-osm.252

    private const string Wendezug = """
      <FahrzeugVarianten Bezeichnung="default" ZufallsWert="1">
      <FahrzeugInfo IDHaupt="1"><Datei Dateiname="wagen1"/></FahrzeugInfo>
      <FahrzeugInfo IDHaupt="1" Gedreht="1"><Datei Dateiname="steuerwagen"/></FahrzeugInfo>
      <FahrzeugVarianten Bezeichnung="Lok" PerZufallUebernehmen="1"><FahrzeugInfo IDHaupt="2"><Datei Dateiname="lok a"/></FahrzeugInfo><FahrzeugInfo IDHaupt="3"><Datei Dateiname="lok b"/></FahrzeugInfo></FahrzeugVarianten>
      <FahrzeugVarianten Bezeichnung="Park" FzgPosition="2"><Datei Dateiname="park"/></FahrzeugVarianten>
      </FahrzeugVarianten></Zug>
      """;

    // So reiht Zusi die Fahrzeuge: Gruppen kommen an ihre Position, von einer Zufallsauswahl faehrt hier das erste Fahrzeug // 8.8.7-osm.252
    private static List<string> Reihung(XElement gruppe) // 8.8.7-osm.252
    { // 8.8.7-osm.252
      var reihe = gruppe.Elements("FahrzeugInfo").Select(f => new List<string> { (string?)f.Element("Datei")!.Attribute("Dateiname") + ((string?)f.Attribute("Gedreht") == "1" ? " <" : " >") }).ToList(); // 8.8.7-osm.252
      if ((string?)gruppe.Attribute("PerZufallUebernehmen") == "1") // 8.8.7-osm.252
        return reihe[0]; // 8.8.7-osm.252
      foreach (var g in gruppe.Elements("FahrzeugVarianten")) // 8.8.7-osm.252
        reihe.Insert((int?)g.Attribute("FzgPosition") ?? 0, g.Element("Datei") != null ? new() { "park" } : Reihung(g)); // 8.8.7-osm.252
      return reihe.SelectMany(r => r).ToList(); // 8.8.7-osm.252
    } // 8.8.7-osm.252

    private static XDocument Park(string datei) => XDocument.Parse("""
      <Zusi><FahrzeugVarianten><FahrzeugInfo><Datei Dateiname="p1"/></FahrzeugInfo><FahrzeugInfo><Datei Dateiname="p2"/></FahrzeugInfo></FahrzeugVarianten></Zusi>
      """); // 8.8.7-osm.252

    [Fact] // 8.8.7-osm.252
    public void GedrehterZugverband() // 8.8.7-osm.252
    { // 8.8.7-osm.252
      var zug = XElement.Parse(Zug.Replace("</Zug>", Wendezug)); // 8.8.7-osm.252
      Assert.Equal(new[] { "lok a >", "wagen1 >", "park", "steuerwagen <" }, Reihung(zug.Element("FahrzeugVarianten")!)); // 8.8.7-osm.252
      Assert.True(ZugDrehen.Drehe(zug, Park)); // 8.8.7-osm.252
      Assert.Equal(new[] { "steuerwagen >", "p2 <", "p1 <", "wagen1 <", "lok a <" }, Reihung(zug.Element("FahrzeugVarianten")!)); // 8.8.7-osm.252
      Assert.True(ZugDrehen.Drehe(zug, Park)); // 8.8.7-osm.252
      Assert.Equal(new[] { "lok a >", "wagen1 >", "p1 >", "p2 >", "steuerwagen <" }, Reihung(zug.Element("FahrzeugVarianten")!)); // zweimal gedreht wie vorher // 8.8.7-osm.252
    } // 8.8.7-osm.252

    [Fact] // 8.8.7-osm.252
    public void FehltEineDateiBleibtDerZugverband() // 8.8.7-osm.252
    { // 8.8.7-osm.252
      var zug = XElement.Parse(Zug.Replace("</Zug>", Wendezug)); // 8.8.7-osm.252
      string vorher = zug.ToString(); // 8.8.7-osm.252
      Assert.False(ZugDrehen.Drehe(zug, _ => null)); // 8.8.7-osm.252
      Assert.Equal(vorher, zug.ToString()); // 8.8.7-osm.252
    } // 8.8.7-osm.252

    [Theory] // 8.8.7-osm.252
    [InlineData(3, "1", false)] // Lok wieder vorn // 8.8.7-osm.252
    [InlineData(3, "2", true)]  // Halt ohne Signal, das Signal folgt im naechsten Eintrag // 8.8.7-osm.252
    [InlineData(4, "2", true)] // 8.8.7-osm.252
    public void BeginnNachDemWenden(int eintrag, string aktion, bool gedreht) // 8.8.7-osm.252
    { // 8.8.7-osm.252
      string verband = Wendezug.Replace("<Datei Dateiname=\"park\"/>", "<FahrzeugInfo><Datei Dateiname=\"p\"/></FahrzeugInfo>"); // 8.8.7-osm.252
      var zug = XElement.Parse(Zug.Replace("</Zug>", verband)); // 8.8.7-osm.252
      var halt = zug.Elements("FahrplanEintrag").ElementAt(eintrag); // 8.8.7-osm.252
      halt.SetAttributeValue("FzgVerbandAktion", aktion); // 8.8.7-osm.252
      halt.SetAttributeValue("FzgVerbandWendeSignalabstand", "100"); // 8.8.7-osm.252
      var stellen = Stellen(zug); // 8.8.7-osm.252
      Assert.Equal(new[] { "A", "E1", "N1", "N3" }, stellen.Select(s => s.Signal)); // 8.8.7-osm.252
      Assert.Equal(new[] { false, eintrag == 3, true, true }, stellen.Select(s => s.NachWende)); // 8.8.7-osm.252
      Assert.Equal("steht vor dem Signal (nach dem Wenden)", stellen[3].StartText); // 8.8.7-osm.252
      Assert.True(StartAbSignal.Kuerze(zug, stellen[eintrag == 3 ? 1 : 3])); // 8.8.7-osm.252
      Assert.DoesNotContain(zug.Elements("FahrplanEintrag").Attributes(), a => a.Name.LocalName.StartsWith("FzgVerband")); // 8.8.7-osm.252
      Assert.Equal(gedreht ? "steuerwagen >" : "lok a >", Reihung(zug.Element("FahrzeugVarianten")!)[0]); // 8.8.7-osm.252
    } // 8.8.7-osm.252

    [Fact] // 8.8.7-osm.252
    public void ZweiFuehrerstandswechselHebenSichAuf() // 8.8.7-osm.252
    { // 8.8.7-osm.252
      var zug = XElement.Parse(Zug.Replace("</Zug>", Wendezug)); // 8.8.7-osm.252
      foreach (int i in new[] { 0, 3 }) // 8.8.7-osm.252
        zug.Elements("FahrplanEintrag").ElementAt(i).SetAttributeValue("FzgVerbandAktion", "2"); // 8.8.7-osm.252
      Assert.True(StartAbSignal.Kuerze(zug, Stellen(zug).Last())); // 8.8.7-osm.252
      Assert.Equal("lok a >", Reihung(zug.Element("FahrzeugVarianten")!)[0]); // 8.8.7-osm.252
    } // 8.8.7-osm.252

    [Fact] // 8.8.7-osm.252
    public void WendeNachDemBeginnBleibt() // 8.8.7-osm.252
    { // 8.8.7-osm.252
      var zug = XElement.Parse(Zug); // 8.8.7-osm.252
      zug.Elements("FahrplanEintrag").ElementAt(4).SetAttributeValue("FzgVerbandAktion", "2"); // 8.8.7-osm.252
      Assert.True(StartAbSignal.Kuerze(zug, Stellen(zug)[1])); // steht vor E1 und wendet dort // 8.8.7-osm.252
      Assert.Equal("2", (string?)zug.Elements("FahrplanEintrag").ElementAt(1).Attribute("FzgVerbandAktion")); // 8.8.7-osm.252
    } // 8.8.7-osm.252

    [Fact] // 8.8.7-osm.252
    public void NachUnbekannterAktionKeineStartstelleMehr() // 8.8.7-osm.252
    { // 8.8.7-osm.252
      var zug = XElement.Parse(Zug); // 8.8.7-osm.252
      zug.Elements("FahrplanEintrag").ElementAt(4).SetAttributeValue("FzgVerbandAktion", "7"); // 8.8.7-osm.252
      Assert.Equal(new[] { "A", "E1" }, Stellen(zug).Select(s => s.Signal)); // 8.8.7-osm.252
    } // 8.8.7-osm.252

    [Fact]
    public void DurchfahrtBekommtAnkunftEineMinuteVorher()
    {
      var zug = XElement.Parse(Zug);
      Assert.True(StartAbSignal.Kuerze(zug, Stellen(zug)[0]));
      Assert.Equal("Abzw Richterich K -> Kohlscheid A", (string?)zug.Attribute("FahrstrName"));
      Assert.Null(zug.Attribute("spAnfang"));
      Assert.Null(zug.Attribute("StartVorschubweg"));
      Assert.Equal(4, zug.Elements("FahrplanEintrag").Count());
      Assert.Equal("1979-07-27 04:23:00", (string?)zug.Element("FahrplanEintrag")!.Attribute("Ank"));
      Assert.NotNull(zug.Element("Datei"));
    }

    [Fact]
    public void AndererZugWirdNichtGekuerzt()
    {
      var stelle = Stellen(XElement.Parse(Zug))[1];
      var anderer = XElement.Parse(Zug.Replace("04:24:30", "05:24:30"));
      Assert.False(StartAbSignal.Kuerze(anderer, stelle));
      Assert.Equal(6, anderer.Elements("FahrplanEintrag").Count());
    }

    [Theory]
    [InlineData("Zug", false, "1979-07-27 04:24:30")] // Zug faehrt allein: Fahrplan beginnt mit ihm
    [InlineData("Zug", true, "1979-07-27 04:00:00")]
    [InlineData("trn", false, "1979-07-27 04:24:30")] // so schreibt die Fahrplan-Optimierung die Zuege // 8.8.7-osm.234
    [InlineData("trn", true, "1979-07-27 04:00:00")] // 8.8.7-osm.234
    public void ZugInDerFahrplandatei(string element, bool weitererZug, string anfangszeit) // 8.8.7-osm.234
    {
      string pfad = Datei("Test.fpn");
      File.WriteAllText(pfad, "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\r\n<Zusi><Fahrplan AnfangsZeit=\"1979-07-27 04:00:00\">\r\n"
        + ((weitererZug ? "<Zug><Datei Dateiname=\"x.trn\"/></Zug>" : "") + Zug).Replace("<Zug", "<" + element).Replace("</Zug", "</" + element) + "</Fahrplan></Zusi>", new UTF8Encoding(true));
      var stelle = Stellen(XElement.Parse(Zug))[1];
      StartAbSignal.KuerzeDateien(new[] { pfad, Datei("fehlt.trn") }, "N", "5505", stelle);

      var fahrplan = XDocument.Load(pfad).Root!.Element("Fahrplan")!;
      Assert.Equal(anfangszeit, (string?)fahrplan.Attribute("AnfangsZeit"));
      Assert.Equal(3, fahrplan.Elements(element).Last().Elements("FahrplanEintrag").Count());
      Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, File.ReadAllBytes(pfad).Take(3));
      Assert.Throws<InvalidOperationException>(() => StartAbSignal.KuerzeDateien(new[] { pfad }, "N", "1", stelle));
    }

    // 8.8.7-osm.243: nicht mehr benutzt, ZugKuerzen ist auskommentiert
    //private static ZusiCLIProject.FileLibrary.Zusi3.Zug Geladen(string zug) // 8.8.7-osm.236
    //  => Zusi.Deserialize(new MemoryStream(Encoding.UTF8.GetBytes("<Zusi>" + zug + "</Zusi>"))).Zuege.Single(); // 8.8.7-osm.236

    //[Theory] // 8.8.7-osm.236
    //[InlineData(0)] // Durchfahrt // 8.8.7-osm.236
    //[InlineData(1)] // Halt vor dem Signal // 8.8.7-osm.236
    //[InlineData(3)] // 8.8.7-osm.236
    //public void GeladenerZugWirdGenausoGekuerztWieDieDatei(int nr) // 8.8.7-osm.236
    //{ // 8.8.7-osm.236
    //  var datei = XElement.Parse(Zug); // 8.8.7-osm.236
    //  var stelle = Stellen(datei)[nr]; // 8.8.7-osm.236
    //  Assert.True(StartAbSignal.Kuerze(datei, stelle)); // 8.8.7-osm.236
    //  var zug = Geladen(Zug); // 8.8.7-osm.236
    //  Assert.True(zug.Kuerze(stelle)); // 8.8.7-osm.236

    //  var erwartet = Geladen(datei.ToString()); // 8.8.7-osm.236
    //  Assert.Equal(erwartet.FahrstrName, zug.FahrstrName); // 8.8.7-osm.236
    //  Assert.Equal(erwartet.Attributes.Select(a => a.Name), zug.Attributes.Select(a => a.Name)); // 8.8.7-osm.236
    //  Assert.Equal(erwartet.Eintraege.Select(e => (e.Betrst, e.Ank, e.Abf)), zug.Eintraege.Select(e => (e.Betrst, e.Ank, e.Abf))); // 8.8.7-osm.236
    //  Assert.Equal(stelle.Aufgleiszeit, zug.Eintraege[0].Ank); // 8.8.7-osm.236
    //  Assert.False(zug.Kuerze(stelle)); // schon gekuerzt // 8.8.7-osm.236
    //} // 8.8.7-osm.236
    // Ende 8.8.7-osm.243

    [Fact]
    public void LiestNurZugfahrstrassen()
    {
      var st3 = new MemoryStream(Encoding.UTF8.GetBytes("<Zusi><Strecke><StrElement Nr=\"1\"/>"
        + "<Fahrstrasse FahrstrName=\"A -&gt; B\" FahrstrTyp=\"TypZug\" Laenge=\"12.5\"><FahrstrStart Ref=\"1\"/></Fahrstrasse>"
        + "<Fahrstrasse FahrstrName=\"C -&gt; D\" FahrstrTyp=\"TypRangier\"/></Strecke></Zusi>"));
      Assert.Equal(new[] { new Startfahrstrasse("A -> B", 12.5) }, StartAbSignal.LeseFahrstrassen(st3));
    }

    // --- 8.8.7-osm.245: Ende der Fahrt ---
    private static string Text(IEnumerable<Endstelle> enden)
      => string.Join("|", enden.Select(e => $"{e.LetzterEintrag} {e.Betriebsstelle} {e.Signal} {e.DauerText}{(e.Fahrplanende ? " Ende" : e.Halt ? "" : " Signal")}"));

    [Theory]
    [InlineData(0, "1 Abzw Richterich K 7 min Signal|2 Kohlscheid A 9 min Signal|4 Kohlscheid E1 10 min|5 Herzogenrath N1/N3 14 min Ende")] // Halt am Bahnsteig mit Signal danach
    [InlineData(2, "4 Kohlscheid E1 0 min|5 Herzogenrath N1/N3 5 min Ende")]
    [InlineData(3, "5 Herzogenrath N1/N3 4 min Ende")] // der Startbahnhof selbst ist kein Ende
    [InlineData(5, "")]
    public void EndenAbBeginn(int ersterEintrag, string erwartet)
      => Assert.Equal(erwartet, Text(StartAbSignal.ErmittleEnden(XElement.Parse(Zug), ersterEintrag)));

    [Theory]
    [InlineData("10", "20,50,70,100", 60, 50)]   // gleich weit weg: der fruehere
    [InlineData("", "20,58,100", 60, 58)]
    [InlineData("59", "20,100", 60, 59)]         // kein Halt in der Naehe: Signal
    [InlineData("59", "20,70,100", 60, 70)]      // Halt geht vor
    [InlineData("", "20,40", 60, 40)]            // Fahrplan ist kuerzer
    public void EndeZurFahrtdauer(string signale, string halte, int minuten, int erwartet)
    {
      static IEnumerable<int> Zahlen(string s) => s.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse);
      var enden = Zahlen(halte).Select(m => (m, true)).Concat(Zahlen(signale).Select(m => (m, false))).OrderBy(x => x.m)
        .Select(x => new Endstelle(x.m, "B", "N1", default, x.Item2, TimeSpan.FromMinutes(x.m), false)).ToList();
      Assert.Equal(erwartet, StartAbSignal.SchlageEndeVor(enden, minuten)!.LetzterEintrag);
    }

    [Fact]
    public void KuerztVornUndHinten()
    {
      var zug = XElement.Parse(Zug);
      var start = Stellen(zug)[0];
      var ende = StartAbSignal.ErmittleEnden(zug, start.ErsterEintrag)[0];
      Assert.True(StartAbSignal.Kuerze(zug, start, ende));
      var eintraege = zug.Elements("FahrplanEintrag").ToList();
      Assert.Equal(new[] { "Kohlscheid", "Kohlscheid", "Kohlscheid" }, eintraege.Select(e => (string?)e.Attribute("Betrst")));
      Assert.Equal("1979-07-27 04:25:00", (string?)eintraege[2].Attribute("Ank"));
      Assert.NotNull(zug.Element("Datei"));
    }

    [Fact]
    public void EndetVorDemWenden()
    {
      var zug = XElement.Parse(Zug.Replace("</Zug>", """
        <FahrplanEintrag Ank="1979-07-27 04:28:40" Abf="1979-07-27 04:29:20" Betrst="Herzogenrath"><FahrplanSignalEintrag FahrplanSignal="L1"/></FahrplanEintrag>
        <FahrplanEintrag Ank="1979-07-27 05:00:00" Abf="1979-07-27 05:01:00" Betrst="Kohlscheid"><FahrplanSignalEintrag FahrplanSignal="F"/></FahrplanEintrag></Zug>
        """));
      var halt = zug.Elements("FahrplanEintrag").ElementAt(5);
      halt.SetAttributeValue("FzgVerbandAktion", "2");
      halt.SetAttributeValue("FzgVerbandWendeSignalabstand", "100");
      var enden = StartAbSignal.ErmittleEnden(zug);
      Assert.Equal(new[] { 1, 2, 4, 5, 7 }, enden.Select(e => e.LetzterEintrag)); // der Halt nach dem Wenden ist derselbe
      Assert.True(StartAbSignal.Kuerze(zug, null, enden[3]));
      Assert.Equal(6, zug.Elements("FahrplanEintrag").Count());
      Assert.DoesNotContain(halt.Attributes(), a => a.Name.LocalName.StartsWith("FzgVerband"));
      Assert.Equal("Aufgleispunkt -> Aachen Hbf N3", (string?)zug.Attribute("FahrstrName"));
      Assert.Equal("10", (string?)zug.Attribute("spAnfang")); // der Anfang bleibt, wie er war
    }

    [Fact]
    public void UnpassendesEndeKuerztNichts()
    {
      var zug = XElement.Parse(Zug);
      var ende = StartAbSignal.ErmittleEnden(zug)[1] with { Betriebsstelle = "Aachen Hbf" };
      Assert.False(StartAbSignal.Kuerze(zug, Stellen(zug)[0], ende));
      Assert.Equal(6, zug.Elements("FahrplanEintrag").Count());
    }
  }
}
