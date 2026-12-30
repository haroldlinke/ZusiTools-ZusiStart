// BedingungsDateiTests.cs - Version: 8.8.7-osm.226 (2026-12-29) - neu: Bedingungsdatei von fahrstr_gen
using System.Text;
using Xunit;
using ZusiCLIProject.Routegraph2;

namespace ZusiStart.Tests
{
  public class BedingungsDateiTests : MitOrdner
  {
    private const string Name = "Test A -> Test B";
    private static readonly BedingungsWeiche Gerade = new(102, TestModul.Pfad, 1), Abzweig = new(102, TestModul.Pfad, 2);

    [Fact]
    public void SpeichernUndLesen()
    {
      string pfad = Datei("Bahnhof.fahrstr_gen.xml");
      Assert.Equal(pfad, BedingungsDatei.PfadFuer(Datei("Bahnhof.st3")));
      var datei = BedingungsDatei.LadeOderNeu(pfad);
      Assert.False(datei.Geaendert);
      datei.Setze(Name, new[] { Abzweig });
      Assert.True(datei.Geaendert);
      datei.Speichere();
      Assert.False(datei.Geaendert);
      Assert.False(File.Exists(pfad + ".tmp"));

      var gelesen = BedingungsDatei.Lade(pfad);
      Assert.Equal(new[] { Name }, gelesen.Namen);
      Assert.Equal(new[] { Abzweig }, gelesen.Weichen(Name));
      Assert.True(gelesen.Flankenschutz);
      gelesen.Setze(Name, Array.Empty<BedingungsWeiche>()); // leer = entfernen
      gelesen.Speichere();
      Assert.Empty(BedingungsDatei.Lade(pfad).Namen);
      Assert.Equal(new[] { Name }, BedingungsDatei.Lade(pfad + ".bak").Namen);
    }

    [Fact]
    public void UnbekanntesBleibtErhaltenUndDoppelteNamenZaehlenZuletzt()
    {
      string pfad = Datei("a.xml");
      string xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?><Bedingungen neu=\"7\"><!-- Notiz -->"
        + "<Bedingung EinzelFahrstrName=\"X\"><FahrstrWeiche Ref=\"1\" FahrstrWeichenlage=\"1\"><Datei Dateiname=\"m\"/></FahrstrWeiche></Bedingung>"
        + "<Bedingung EinzelFahrstrName=\"X\"><FahrstrWeiche Ref=\"2\" FahrstrWeichenlage=\"1\"><Datei Dateiname=\"m\"/></FahrstrWeiche></Bedingung><Extra/></Bedingungen>";
      byte[] bom = Encoding.UTF8.GetPreamble();
      File.WriteAllBytes(pfad, bom.Concat(bom).Concat(Encoding.UTF8.GetBytes(xml)).ToArray()); // zwei Byte-Order-Marks wie im Beispiel von fahrstr_gen
      var datei = BedingungsDatei.Lade(pfad);
      Assert.Equal(2, Assert.Single(datei.Weichen("X")!).Ref);
      datei.Setze(Name, new[] { Gerade });
      string text = datei.AlsText();
      Assert.Contains("neu=\"7\"", text);
      Assert.Contains("<!-- Notiz -->", text);
      Assert.Contains("<Extra", text);
    }

    [Fact]
    public void FremdeXmlDateiWirdAbgelehnt()
    {
      File.WriteAllText(Datei("b.xml"), "<Zusi/>");
      Assert.Throws<InvalidDataException>(() => BedingungsDatei.Lade(Datei("b.xml")));
    }

    [Fact]
    public void PruefungUndWirksamerWeg()
    {
      var wege = TestModul.Suche(TestModul.Baue()).Fahrwege;
      Assert.Equal(BedingungsStatus.OhneWirkung, BedingungsDatei.Pruefe(wege, new[] { Gerade }));
      Assert.Equal(BedingungsStatus.Ok, BedingungsDatei.Pruefe(wege, new[] { Abzweig }));
      Assert.Equal(BedingungsStatus.PasstNicht, BedingungsDatei.Pruefe(wege, new[] { Abzweig with { Ref = 999 } }));
      Assert.Equal(BedingungsStatus.Mehrdeutig, BedingungsDatei.Pruefe(wege, Array.Empty<BedingungsWeiche>()));
      Assert.Equal(BedingungsStatus.Unbekannt, BedingungsDatei.Pruefe(Array.Empty<Fahrweg>(), new[] { Gerade }));
      Assert.Same(wege[0], BedingungsDatei.Wirksam(wege, null));
      Assert.Same(wege[1], BedingungsDatei.Wirksam(wege, new[] { Abzweig }));
    }

    [Fact]
    public void KennzeichnendeWeichenMachenDenWegEindeutig()
    {
      var wege = TestModul.Suche(TestModul.Baue()).Fahrwege;
      foreach (var weg in wege)
      {
        var weichen = BedingungsDatei.KennzeichnendeWeichen(weg, wege).Select(BedingungsWeiche.Von).ToList();
        Assert.Single(weichen); // eine der beiden Weichen genuegt
        Assert.Same(weg, Assert.Single(BedingungsDatei.Filtere(wege, weichen)));
      }
    }
  }
}
