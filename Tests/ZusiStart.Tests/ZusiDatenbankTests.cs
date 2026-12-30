// ZusiDatenbankTests.cs - Version: 8.8.7-osm.231 (2026-12-30) - neu: Herkunft des Zugstarts und Umstellung der Adresse (Fund 30)
using Xunit;
using ZusiStart.Miscellaneous;

namespace ZusiStart.Tests
{
  public class ZusiDatenbankTests
  {
    [Theory]
    [InlineData("https://zusidatenbank.de/fahrplanzug/Timetables%5CDeutschland%5C21319.trn/", true)]
    [InlineData("https://www.zusidatenbank.de/?zusistart", true)]
    [InlineData("http://zusidatenbank.de/", false)]
    [InlineData("https://zusidatenbank.de.example.org/", false)]
    [InlineData("https://bösezusidatenbank.de/", false)]
    [InlineData("https://example.org/?x=zusidatenbank.de", false)]
    [InlineData("about:blank", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Nur_Seiten_der_Zusi_Datenbank(string? adresse, bool erwartet)
    {
      Assert.Equal(erwartet, ZusiDatenbank.IstSeite(adresse));
    }

    [Theory]
    [InlineData("http://zusidatenbank.de/?zusistart", ZusiDatenbank.Startseite)]
    [InlineData("https://www.zusidatenbank.de", ZusiDatenbank.Startseite)]
    [InlineData("https://example.org/", "https://example.org/")]
    [InlineData(null, null)]
    public void Alte_Vorgaben_werden_umgestellt(string? alt, string? neu)
    {
      Assert.Equal(neu, ZusiDatenbank.Umgestellt(alt));
    }
  }
}
