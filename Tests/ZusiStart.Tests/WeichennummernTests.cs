// WeichennummernTests.cs - Version: 8.8.7-osm.238 (2027-01-01) - neu: Weichennummern im Gleisplan des Fahrstrassen-Finders
using ZusiCLIProject.Routegraph2;
using Xunit;

namespace ZusiStart.Tests
{
  public class WeichennummernTests
  {
    [Fact]
    public void Jede_Weiche_mit_Namen_wie_in_der_Fahrwegliste()
    {
      var s = TestModul.Baue();
      s.ReferenzNr(102)!.Info = "Weiche W1";
      var weichen = Weichennummer.Von(s);
      Assert.Equal(new[] { "W1", "Ref 107" }, weichen.Select(w => w.Name)); // Signale zaehlen nicht
      Assert.Equal(new[] { 2, 7 }, weichen.Select(w => w.Ort.ParentBuffer.Nummer));
    }

    [Fact]
    public void Nummer_steht_gegenueber_dem_abzweigenden_Strang()
    {
      // der abzweigende Strang liegt bei beiden Weichen noerdlich, Weiche 7 wird nach Westen hin spitz befahren
      foreach (var w in Weichennummer.Von(TestModul.Baue()))
      {
        Assert.Equal(0, w.Seite.X, 6);
        Assert.Equal(-1, w.Seite.Y, 6);
      }
    }
  }
}
