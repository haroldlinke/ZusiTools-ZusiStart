// StreckenLaderTests.cs - Version: 8.8.7-osm.237 (2027-01-01) - Stromsystem 750 V Gleichstrom
// StreckenLaderTests.cs - Version: 8.8.7-osm.226 (2026-12-29) - neu: Lesen von .st3-Dateien, Abbruch beim Laden (Issues 85, 94)
using Xunit;
using ZusiCLIProject.Routegraph2;
using ZusiCLIProject.Routegraph2.Modell;

namespace ZusiStart.Tests
{
  public class StreckenLaderTests : MitOrdner
  {
    private string SchreibeStrecke(string name)
    {
      string pfad = Datei(name);
      File.WriteAllText(pfad, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Zusi><Info DateiTyp=\"Strecke\" Version=\"A.1\" MinVersion=\"A.1\"/><Strecke>"
        + "<StrElement Nr=\"1\" Anschluss=\"65280\"><g/><b X=\"100\"/><InfoNormRichtung vMax=\"20\"/><NachNorm Nr=\"2\"/></StrElement>"
        + "<StrElement Nr=\"2\" Anschluss=\"65280\"><g X=\"100\"/><b X=\"200\"/><NachGegen Nr=\"1\"/></StrElement>"
        + "</Strecke></Zusi>");
      return pfad;
    }

    // Der Schalter "unbekannte Angaben verwerfen" gilt je Thread. Wuerde er fuer alle gelten, koennten gleichzeitig
    // gelesene Fahrplaene beim Speichern Angaben verlieren.
    [Fact]
    public void SchalterFuerUnbekannteAngabenGiltJeThread()
    {
      ZusiKlassenLib.ZusiObject.OhneUnbekannte = true;
      try
      {
        bool anderer = true;
        var t = new Thread(() => anderer = ZusiKlassenLib.ZusiObject.OhneUnbekannte);
        t.Start();
        t.Join();
        Assert.False(anderer);
      }
      finally
      {
        ZusiKlassenLib.ZusiObject.OhneUnbekannte = false;
      }
    }

    [Fact]
    public void LiestStrecke()
    {
      string pfad = SchreibeStrecke("Modul.st3");
      var strecke = StreckenLader.LeseStrecke(pfad, pfad);
      Assert.False(ZusiKlassenLib.ZusiObject.OhneUnbekannte);
      Assert.Equal(2, strecke.Streckenelemente.Count);
      Assert.Equal(20, strecke.ElementNr(1)!.BlueDirectionInfo.vMax);
      Assert.Same(strecke.ElementNr(2), Assert.Single(strecke.ElementNr(1)!.NachfolgerNorm));
    }

    // 8.8.7-osm.237: Volt="7" ist 750 V Gleichstrom (Stromschiene)
    [Fact]
    public void LiestStromsystem750V()
    {
      string pfad = SchreibeStrecke("Modul750.st3");
      File.WriteAllText(pfad, File.ReadAllText(pfad).Replace("<StrElement Nr=\"1\"", "<StrElement Nr=\"1\" Volt=\"7\""));
      var strecke = StreckenLader.LeseStrecke(pfad, pfad);
      Assert.Equal(Strecke.Element.Stromsysteme.DC_750V_Stromschiene, strecke.ElementNr(1)!.Stromsystem);
      Assert.Equal(Strecke.Element.Stromsysteme.Ohne, strecke.ElementNr(2)!.Stromsystem);
    }

    [Fact]
    public void AbbruchLaesstDasNetzUnveraendert()
    {
      var netz = new Streckennetz();
      netz.Add(TestModul.Baue());
      int version = netz.Version;
      var fortschritt = new NetzLadeFortschritt { Abbrechen = () => true };
      Assert.False(NetzLader.Lade(new[] { SchreibeStrecke("Modul.st3") }, netz, false, false, fortschritt, new List<string>(), out _));
      Assert.True(netz.Contains(TestModul.Pfad));
      Assert.Equal(version, netz.Version);
    }
  }
}
