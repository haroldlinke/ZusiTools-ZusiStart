// FahrwegSucheTests.cs - Version: 8.8.7-osm.226 (2026-12-29) - neu: Fahrwegsuche und Kennlichtfahrstrassen
using Xunit;
using ZusiCLIProject.Routegraph2;

namespace ZusiStart.Tests
{
  public class FahrwegSucheTests
  {
    [Fact]
    public void FindetBeideWegeMitVorzugsstrangZuerst()
    {
      var wege = TestModul.Suche(TestModul.Baue()).Fahrwege;
      Assert.Equal(2, wege.Count);
      Assert.Equal(new[] { 2, 3, 4, 7, 8 }, TestModul.Nummern(wege[0]));
      Assert.Equal(new[] { 2, 5, 6, 7, 8 }, TestModul.Nummern(wege[1]));
      Assert.All(wege, w => Assert.Equal("Test A -> Test B", w.Name));
      Assert.True(wege[0].IstStandard);
      Assert.Equal((2, 2), (wege[1].Nummer, wege[1].AnzahlZumZiel));
    }

    [Fact]
    public void GetauschterVorzugsstrangKehrtReihenfolgeUm()
    {
      var wege = TestModul.Suche(TestModul.Baue(vorzugAbzweig: true)).Fahrwege;
      Assert.Equal(new[] { 2, 5, 6, 7, 8 }, TestModul.Nummern(wege[0]));
    }

    [Fact]
    public void WeichenUndGeschwindigkeit()
    {
      var wege = TestModul.Suche(TestModul.Baue()).Fahrwege;
      Assert.Equal(new[] { (102, 1), (107, 1) }, wege[0].Weichen.Select(w => (w.Referenz.Nr, w.Lage)));
      Assert.Equal(new[] { (102, 2), (107, 2) }, wege[1].Weichen.Select(w => (w.Referenz.Nr, w.Lage)));
      Assert.True(wege[0].VmaxSignal < 0);  // ohne Einschraenkung = am schnellsten
      Assert.True(wege[0].IstSchnellster);
      Assert.Equal(TestModul.V40, wege[1].VmaxSignal, 3);
      Assert.False(wege[1].IstSchnellster);
    }

    [Fact]
    public void WeicheOhneReferenzpunktErgibtHinweis()
    {
      var modul = TestModul.Baue();
      modul.Referenzen.RemoveAll(r => r.Nr == 102);
      var ergebnis = TestModul.Suche(modul);
      Assert.Empty(ergebnis.Fahrwege);
      Assert.Contains("Weiche ohne Referenzpunkt", Assert.Single(ergebnis.Hinweise));
    }

    [Fact]
    public void KeineZugfahrstrasseSperrtDenStrang()
    {
      var modul = TestModul.Baue();
      modul.ElementNr(3)!.BlueDirectionInfo.Ereignisse = new() { new() { Er = 21 } };
      Assert.Equal(new[] { 2, 5, 6, 7, 8 }, TestModul.Nummern(Assert.Single(TestModul.Suche(modul).Fahrwege)));
    }

    [Fact]
    public void OhneKennlichtEndetDieFahrstrasseAmHauptsignal()
    {
      var modul = TestModul.Baue();
      var abschnitte = TestModul.Suche(modul);
      Assert.Same(abschnitte, KennlichtFahrstrassen.Ergaenze(abschnitte, e => FahrwegSuche.Suche(e, FahrstrTyp.Zug)));
    }

    [Theory]
    [InlineData(16, new[] { "Test A -> Test B", "Test A -> Test B -> Test C", "Test A -> Test B", "Test A -> Test B -> Test C" })] // Nachfolgersignal
    [InlineData(32, new[] { "Test A -> Test B -> Test C", "Test A -> Test B -> Test C" })]                                        // Vorgaengersignal
    public void KennlichtFuehrtUeberDasZwischensignal(int flags, string[] namen)
    {
      var modul = TestModul.Baue(flags, kennlichtB: true);
      var ergebnis = KennlichtFahrstrassen.Ergaenze(TestModul.Suche(modul), e => FahrwegSuche.Suche(e, FahrstrTyp.Zug));
      Assert.Equal(namen, ergebnis.Fahrwege.Select(w => w.Name));
      var lang = ergebnis.Fahrwege.Last();
      Assert.Equal(new[] { 2, 5, 6, 7, 8, 9, 10 }, TestModul.Nummern(lang));
      Assert.Equal(2, lang.Nummer); // zweiter Weg ueber dieselben Signale
      Assert.Equal(TestModul.V40, lang.VmaxSignal, 3); // die Einschraenkung gilt weiter
    }

    [Fact]
    public void KennlichtOhneZeileErgibtHinweis()
    {
      var ergebnis = KennlichtFahrstrassen.Ergaenze(TestModul.Suche(TestModul.Baue(flagsB: 16)), e => FahrwegSuche.Suche(e, FahrstrTyp.Zug));
      Assert.All(ergebnis.Fahrwege, w => Assert.Equal("Test A -> Test B", w.Name));
      Assert.Contains("Kennlichtsignal ohne Zeile", Assert.Single(ergebnis.Hinweise));
    }
  }
}
