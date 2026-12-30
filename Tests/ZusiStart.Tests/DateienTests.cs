// DateienTests.cs - Version: 8.8.7-osm.226 (2026-12-29) - neu: sicheres Speichern, temporaerer Fahrplan, Aufraeumen von Logs und Kartenspeicher
using System.Text.Json;
using Xunit;
using ZusiStart.Data;
using ZusiStart.Miscellaneous;

namespace ZusiStart.Tests
{
  public class SichereDateiTests : MitOrdner
  {
    private string Pfad => Datei("neu", "liste.json");
    private bool Lies(out List<int>? liste) => SichereDatei.Lies(Pfad, "Test", p => JsonSerializer.Deserialize<List<int>>(File.ReadAllText(p))!, out liste);

    [Fact]
    public void FehlendeDateiErgibtStandardwerte() => Assert.False(Lies(out _));

    [Fact]
    public void VorigerStandBleibtAlsSicherung()
    {
      SichereDatei.SchreibeText(Pfad, "[1]");
      SichereDatei.SchreibeText(Pfad, "[1,2]");
      Assert.Equal("[1,2]", File.ReadAllText(Pfad));
      Assert.Equal("[1]", File.ReadAllText(Pfad + ".bak"));
      Assert.False(File.Exists(Pfad + ".tmp"));
    }

    [Fact]
    public void FehlerBeimSpeichernLaesstDasOriginal()
    {
      SichereDatei.SchreibeText(Pfad, "[1,2]");
      Assert.Throws<InvalidOperationException>(() => SichereDatei.Schreibe(Pfad, tmp =>
      {
        File.WriteAllText(tmp, "[1,");
        throw new InvalidOperationException();
      }));
      Assert.Equal("[1,2]", File.ReadAllText(Pfad));
      Assert.False(File.Exists(Pfad + ".tmp"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("[1,")]
    [InlineData("\0\0\0")]
    public void BeschaedigteDateiWirdAusDerSicherungErsetzt(string inhalt)
    {
      SichereDatei.SchreibeText(Pfad, "[1]");
      SichereDatei.SchreibeText(Pfad, "[1,2]");
      File.WriteAllText(Pfad, inhalt);
      Assert.True(Lies(out var liste));
      Assert.Equal(new[] { 1 }, liste);
      Assert.Equal("[1]", File.ReadAllText(Pfad));
      Assert.Equal(inhalt, File.ReadAllText(Pfad + ".defekt"));
    }

    [Fact]
    public void GesperrteDateiGehtBeimNaechstenSpeichernNichtVerloren()
    {
      SichereDatei.SchreibeText(Pfad, "[7]");
      Assert.False(SichereDatei.Lies<List<int>>(Pfad, "Test", _ => throw new IOException("gesperrt"), out _));
      SichereDatei.SchreibeText(Pfad, "[8]");
      Assert.Equal("[7]", File.ReadAllText(Pfad + ".defekt"));
    }
  }

  public class TempFahrplanDateienTests : MitOrdner
  {
    [Fact]
    public void GleicheZugnummernBekommenEigeneDateien()
    {
      var dateien = new TempFahrplanDateien();
      Assert.Equal("RB1234.trn", dateien.Zugdatei("RB", "1234"));
      Assert.Equal("RB1234_2.trn", dateien.Zugdatei("RB", "1234"));
      Assert.Equal("RB12_34.trn", dateien.Zugdatei("RB", "12/34"));
      Assert.EndsWith(".trn", dateien.Zugdatei(null, null));
    }

    [Fact]
    public void KopienDerselbenQuelleBehaltenIhrenNamen()
    {
      var dateien = new TempFahrplanDateien();
      Assert.Equal("RB1.timetable.xml", dateien.Kopie(@"C:\A\RB1.timetable.xml"));
      Assert.Equal("RB1_2.timetable.xml", dateien.Kopie(@"C:\B\RB1.timetable.xml"));
      Assert.Equal("RB1.timetable.xml", dateien.Kopie(@"c:\a\rb1.timetable.xml"), ignoreCase: true); // dieselbe Datei
    }

    [Theory]
    [InlineData(@"Timetables\Deutschland\Gruppe", @"Temp\Deutschland\Gruppe")]
    [InlineData(@"timetables/X\", @"Temp\X")]
    [InlineData(@"Routes\X", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    public void TempOrdner(string? ordner, string? erwartet) => Assert.Equal(erwartet, TempFahrplanDateien.TempOrdnerZu(ordner));

    [Fact]
    public void NurUnterordnerVonTempDuerfenGeleertWerden()
    {
      Assert.True(TempFahrplanDateien.DarfGeleertWerden(Datei("Temp", "X"), Ordner));
      Assert.False(TempFahrplanDateien.DarfGeleertWerden(Datei("Temp"), Ordner));
      Assert.False(TempFahrplanDateien.DarfGeleertWerden(Datei("Temp", "..", "Timetables"), Ordner));
      Assert.False(TempFahrplanDateien.DarfGeleertWerden(Datei("Temporaer", "X"), Ordner));
      Assert.False(TempFahrplanDateien.DarfGeleertWerden("", Ordner));
    }
  }

  public class AufraeumenTests : MitOrdner
  {
    private string Lege(string name, int alterTage, int groesse = 1)
    {
      string pfad = Datei(name);
      Directory.CreateDirectory(Path.GetDirectoryName(pfad)!);
      File.WriteAllBytes(pfad, new byte[groesse]);
      File.SetLastWriteTimeUtc(pfad, DateTime.UtcNow.AddDays(-alterTage));
      return pfad;
    }

    [Fact]
    public void NurAlteTageslogsWerdenGeloescht()
    {
      string alt = Lege("ZusiStart.log.2026-01-01", 40), neu = Lege("ZusiStart.log.2026-12-20", 5);
      string aktuell = Lege("ZusiStart.log", 40), fremd = Lege("ZusiStart.log.sichern", 40);
      Assert.Equal(1, LogVerwaltung.LoescheAlte(Ordner));
      Assert.False(File.Exists(alt));
      Assert.All(new[] { neu, aktuell, fremd }, f => Assert.True(File.Exists(f)));
      Assert.Equal(0, LogVerwaltung.LoescheAlte(Datei("gibt es nicht")));
    }

    [Fact]
    public void KartenspeicherBehaeltDieNeuestenKacheln()
    {
      var kacheln = Enumerable.Range(0, 10).Select(i => Lege(Path.Combine("7", "" + i, "1.png"), alterTage: 10 - i, groesse: 100)).ToList();
      Assert.Equal(0, KachelCache.Begrenze(Ordner, 1000)); // Grenze nicht ueberschritten
      Assert.Equal(3, KachelCache.Begrenze(Ordner, 900));  // bis auf 80 % (720)
      Assert.Equal(kacheln.Skip(3), kacheln.Where(File.Exists));
    }
  }
}
