// GleisZuordnungTests.cs - Version: 8.8.7-osm.231 (2026-12-30) - neu: Zuordnungsdatei Signal zu Gleis (Fund 32)
using Xunit;
using ZusiStart.Gleisbelegung;

namespace ZusiStart.Tests
{
  public class GleisZuordnungTests : MitOrdner
  {
    [Fact]
    public void Signalnamen_mit_Sonderzeichen_ueberstehen_Speichern_und_Laden()
    {
      var zeilen = new List<(string Signal, int Gleis, string Richtung)>
      {
        ("N1", 1, "Norden"), ("Hbf, P 12", 12, "Süden"), ("\"A\", 3", 3, ""), ("Asig \"B\"", 4, "Osten, Westen"),
      };
      string pfad = Datei("SignalGleisMapping_Test.csv");
      GleisZuordnung.SchreibeDatei(pfad, zeilen);
      Assert.Equal(zeilen, GleisZuordnung.LiesDatei(pfad));
    }

    [Fact]
    public void Leere_Signale_werden_nicht_gespeichert()
    {
      string pfad = Datei("a.csv");
      GleisZuordnung.SchreibeDatei(pfad, new List<(string, int, string)> { ("", 0, ""), ("N2", 2, "") });
      Assert.Equal(("N2", 2, ""), Assert.Single(GleisZuordnung.LiesDatei(pfad)));
    }

    [Theory]
    [InlineData("N1,1,Norden", "N1", 1, "Norden")]
    [InlineData("N1,1", "N1", 1, "")]
    [InlineData("Hbf, P 12,12,Süden", "Hbf, P 12", 12, "Süden")] // Datei einer frueheren Version
    [InlineData("Sig \"X\",5,?", "Sig \"X\"", 5, "?")]
    public void Alte_Zeilen_bleiben_lesbar(string zeile, string signal, int gleis, string richtung)
    {
      Assert.True(GleisZuordnung.LiesCsvZeile(zeile, out string s, out int g, out string r));
      Assert.Equal((signal, gleis, richtung), (s, g, r));
    }

    [Fact]
    public void Unbrauchbare_Zeilen_werden_ausgelassen()
    {
      Assert.False(GleisZuordnung.LiesCsvZeile("", out _, out _, out _));
      Assert.False(GleisZuordnung.LiesCsvZeile("N1,abc,Norden", out _, out _, out _));
    }

    [Theory]
    [InlineData(" Bad Nauheim ", "Bad_Nauheim")]
    [InlineData("Köln Hbf/Süd", "Köln_Hbf_Süd")]
    [InlineData("Halle: \"Ost\" <1>?*|", "Halle___Ost___1____")]
    public void Dateiname_enthaelt_keine_verbotenen_Zeichen(string bahnhof, string erwartet)
    {
      Assert.Equal(erwartet, GleisZuordnung.SichererName(bahnhof));
    }
  }
}
