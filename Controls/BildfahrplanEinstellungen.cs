// BildfahrplanEinstellungen.cs - Version: 8.8.6-osm.136 (2026-12-15) - neu: Ansicht-Einstellungen des Bildfahrplans (nach ZusiTimeTableGraph), gespeichert in BildfahrplanEinstellungen.json
using log4net;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Media;
using ZusiStart.Data;

namespace ZusiStart.Controls
{
  // Linienart wie in ZusiTimeTableGraph // 8.8.6-osm.136
  public static class BfpLinientyp // 8.8.6-osm.136
  {
    public const string Durchgezogen = "durchgezogen"; // 8.8.6-osm.136
    public const string Gestrichelt = "gestrichelt"; // 8.8.6-osm.136
    public const string Gepunktet = "gepunktet"; // 8.8.6-osm.136
    public const string Strichpunkt = "Strichpunkt"; // 8.8.6-osm.136
    public const string Keine = "keine Linie"; // 8.8.6-osm.136

    public static readonly string[] Alle = { Durchgezogen, Gestrichelt, Gepunktet, Strichpunkt, Keine }; // 8.8.6-osm.136

    // Anzeige in der Auswahl (wie im Python-Programm) // 8.8.6-osm.136
    public static string Anzeige(string typ) // 8.8.6-osm.136
    {
      switch (typ) // 8.8.6-osm.136
      {
        case Gestrichelt: return "— — — — —"; // 8.8.6-osm.136
        case Gepunktet: return ". . . . . . ."; // 8.8.6-osm.136
        case Strichpunkt: return "-.-.-.-.-.-"; // 8.8.6-osm.136
        case Keine: return "Keine Linie"; // 8.8.6-osm.136
        default: return "—————"; // 8.8.6-osm.136
      }
    }

    // Strichmuster (in Vielfachen der Linienbreite); null = durchgezogen // 8.8.6-osm.136
    public static DoubleCollection Muster(string typ) // 8.8.6-osm.136
    {
      switch (typ) // 8.8.6-osm.136
      {
        case Gestrichelt: return new DoubleCollection { 4, 3 }; // 8.8.6-osm.136
        case Gepunktet: return new DoubleCollection { 1, 2 }; // 8.8.6-osm.136
        case Strichpunkt: return new DoubleCollection { 5, 2, 1, 2 }; // 8.8.6-osm.136
        default: return null; // 8.8.6-osm.136
      }
    }
  }

  // Position der Zugnummer an der Zuglinie // 8.8.6-osm.136
  public static class BfpBeschriftung // 8.8.6-osm.136
  {
    public const string AlleSegmente = "Alle Segmente"; // 8.8.6-osm.136
    public const string AnfangMitteEnde = "Anfang, Mitte, Ende"; // 8.8.6-osm.136
    public const string AnfangEnde = "Anfang, Ende"; // 8.8.6-osm.136
    public const string Anfang = "Anfang"; // 8.8.6-osm.136
    public const string Mitte = "Mitte"; // 8.8.6-osm.136
    public const string Ende = "Ende"; // 8.8.6-osm.136

    public static readonly string[] Alle = { AlleSegmente, AnfangMitteEnde, AnfangEnde, Anfang, Mitte, Ende }; // 8.8.6-osm.136
  }

  // Richtung der Stationsbeschriftung // 8.8.6-osm.136
  public static class BfpRichtung // 8.8.6-osm.136
  {
    public const string Waagerecht = "Waagerecht"; // 8.8.6-osm.136
    public const string Senkrecht = "Senkrecht"; // 8.8.6-osm.136
    public const string Diagonal = "Diagonal"; // 8.8.6-osm.136

    public static readonly string[] Alle = { Waagerecht, Senkrecht, Diagonal }; // 8.8.6-osm.136
  }

  public class BfpLinie // 8.8.6-osm.136
  {
    public string Farbe { get; set; } = "#808080"; // 8.8.6-osm.136
    public double Breite { get; set; } = 1; // 8.8.6-osm.136
    public string Linientyp { get; set; } = BfpLinientyp.Durchgezogen; // 8.8.6-osm.136

    public BfpLinie() { } // 8.8.6-osm.136
    public BfpLinie(string farbe, double breite, string typ) { Farbe = farbe; Breite = breite; Linientyp = typ; } // 8.8.6-osm.136

    public bool Sichtbar => Linientyp != BfpLinientyp.Keine && Breite > 0; // 8.8.6-osm.136
  }

  public class BfpZuggattung // 8.8.6-osm.136
  {
    public string Gattungen { get; set; } = ""; // mehrere mit Komma getrennt, z. B. "D, DZ" // 8.8.6-osm.136
    public string Farbe { get; set; } = "#FF0000"; // 8.8.6-osm.136
    public double Breite { get; set; } = 2; // 8.8.6-osm.136
    public string Linientyp { get; set; } = BfpLinientyp.Durchgezogen; // 8.8.6-osm.136
    public string Beschriftung { get; set; } = BfpBeschriftung.Anfang; // 8.8.6-osm.136
    public double Schriftgroesse { get; set; } = 12; // 8.8.6-osm.136

    public bool Passt(string gattung) // 8.8.6-osm.136
    {
      if (string.IsNullOrWhiteSpace(Gattungen) || string.IsNullOrWhiteSpace(gattung)) // 8.8.6-osm.136
        return false; // 8.8.6-osm.136
      return Gattungen.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries) // 8.8.6-osm.136
        .Any(g => string.Equals(g.Trim(), gattung.Trim(), StringComparison.OrdinalIgnoreCase)); // 8.8.6-osm.136
    }
  }

  // alle Ansicht-Einstellungen des Bildfahrplans; Standardwerte = bisheriges Aussehen auf dunklem Hintergrund // 8.8.6-osm.136
  public class BildfahrplanEinstellungen // 8.8.6-osm.136
  {
    private static readonly ILog _log = LogManager.GetLogger(typeof(BildfahrplanEinstellungen)); // 8.8.6-osm.136

    public string Hintergrund { get; set; } = "#111111"; // 8.8.6-osm.136
    public string Textfarbe { get; set; } = "#FFFFFF"; // 8.8.6-osm.136

    public BfpLinie Stationslinie { get; set; } = new BfpLinie("#808080", 2, BfpLinientyp.Gestrichelt); // 8.8.6-osm.136
    public double StationSchriftgroesse { get; set; } = 14; // 8.8.6-osm.136
    public string StationRichtung { get; set; } = BfpRichtung.Diagonal; // 8.8.6-osm.136

    public BfpLinie Gleislinie { get; set; } = new BfpLinie("#808080", 1, BfpLinientyp.Durchgezogen); // 8.8.6-osm.136

    public BfpLinie Stundenlinie { get; set; } = new BfpLinie("#A9A9A9", 2, BfpLinientyp.Durchgezogen); // 8.8.6-osm.136
    public double StundenSchriftgroesse { get; set; } = 14; // 8.8.6-osm.136
    public BfpLinie Minutenlinie { get; set; } = new BfpLinie("#A9A9A9", 1, BfpLinientyp.Gestrichelt); // 8.8.6-osm.136
    public int MinutenAbstand { get; set; } = 15; // 8.8.6-osm.136

    public double MinutenSchriftgroesse { get; set; } = 12; // Ankunfts-/Abfahrtsminuten // 8.8.6-osm.136

    public BfpZuggattung AlleGattungen { get; set; } = new BfpZuggattung(); // 8.8.6-osm.136
    public List<BfpZuggattung> Gattungen { get; set; } = new List<BfpZuggattung>(); // 8.8.6-osm.136

    // Einstellung fuer die Gattung eines Zuges: erste passende Zeile, sonst "Alle Zuggattungen" // 8.8.6-osm.136
    public BfpZuggattung FuerGattung(string gattung) // 8.8.6-osm.136
    {
      return Gattungen?.FirstOrDefault(g => g.Passt(gattung)) ?? AlleGattungen; // 8.8.6-osm.136
    }

    // ---------------------------------------------------------
    // Laden / Speichern // 8.8.6-osm.136
    // ---------------------------------------------------------

    private static string DateiPfad => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), DataManager.localfoldername, "BildfahrplanEinstellungen.json"); // 8.8.6-osm.136

    private static BildfahrplanEinstellungen _aktuell; // 8.8.6-osm.136

    public static BildfahrplanEinstellungen Aktuell // 8.8.6-osm.136
    {
      get // 8.8.6-osm.136
      {
        if (_aktuell == null) // 8.8.6-osm.136
          _aktuell = Laden(); // 8.8.6-osm.136
        return _aktuell; // 8.8.6-osm.136
      }
    }

    private static BildfahrplanEinstellungen Laden() // 8.8.6-osm.136
    {
      try // 8.8.6-osm.136
      {
        if (File.Exists(DateiPfad)) // 8.8.6-osm.136
        {
          var e = JsonSerializer.Deserialize<BildfahrplanEinstellungen>(File.ReadAllText(DateiPfad)); // 8.8.6-osm.136
          if (e != null) // 8.8.6-osm.136
          {
            e.Vervollstaendigen(); // 8.8.6-osm.136
            _log.Info($"Bildfahrplan: Einstellungen geladen aus {DateiPfad}"); // 8.8.6-osm.136
            return e; // 8.8.6-osm.136
          }
        }
      }
      catch (Exception ex) // 8.8.6-osm.136
      {
        _log.Error($"Bildfahrplan: Einstellungen konnten nicht geladen werden ({DateiPfad}): {ex.Message}"); // 8.8.6-osm.136
      }
      return new BildfahrplanEinstellungen(); // 8.8.6-osm.136
    }

    // fehlende Teile (aeltere oder beschaedigte Datei) mit Standardwerten fuellen // 8.8.6-osm.136
    private void Vervollstaendigen() // 8.8.6-osm.136
    {
      var std = new BildfahrplanEinstellungen(); // 8.8.6-osm.136
      Stationslinie ??= std.Stationslinie; // 8.8.6-osm.136
      Gleislinie ??= std.Gleislinie; // 8.8.6-osm.136
      Stundenlinie ??= std.Stundenlinie; // 8.8.6-osm.136
      Minutenlinie ??= std.Minutenlinie; // 8.8.6-osm.136
      AlleGattungen ??= std.AlleGattungen; // 8.8.6-osm.136
      Gattungen ??= new List<BfpZuggattung>(); // 8.8.6-osm.136
      if (MinutenAbstand < 1) MinutenAbstand = 15; // 8.8.6-osm.136
      if (StationSchriftgroesse <= 0) StationSchriftgroesse = std.StationSchriftgroesse; // 8.8.6-osm.136
      if (StundenSchriftgroesse <= 0) StundenSchriftgroesse = std.StundenSchriftgroesse; // 8.8.6-osm.136
      if (MinutenSchriftgroesse <= 0) MinutenSchriftgroesse = std.MinutenSchriftgroesse; // 8.8.6-osm.136
    }

    public static void Speichern(BildfahrplanEinstellungen e) // 8.8.6-osm.136
    {
      try // 8.8.6-osm.136
      {
        e.Vervollstaendigen(); // 8.8.6-osm.136
        Directory.CreateDirectory(Path.GetDirectoryName(DateiPfad)); // 8.8.6-osm.136
        File.WriteAllText(DateiPfad, JsonSerializer.Serialize(e, new JsonSerializerOptions { WriteIndented = true })); // 8.8.6-osm.136
        _aktuell = e; // 8.8.6-osm.136
        _log.Info($"Bildfahrplan: Einstellungen gespeichert in {DateiPfad}"); // 8.8.6-osm.136
      }
      catch (Exception ex) // 8.8.6-osm.136
      {
        _log.Error($"Bildfahrplan: Einstellungen konnten nicht gespeichert werden ({DateiPfad}): {ex.Message}"); // 8.8.6-osm.136
      }
    }

    // tiefe Kopie zum Bearbeiten im Einstellungsfenster // 8.8.6-osm.136
    public BildfahrplanEinstellungen Kopie() // 8.8.6-osm.136
    {
      var k = JsonSerializer.Deserialize<BildfahrplanEinstellungen>(JsonSerializer.Serialize(this)); // 8.8.6-osm.136
      k.Vervollstaendigen(); // 8.8.6-osm.136
      return k; // 8.8.6-osm.136
    }

    // ---------------------------------------------------------
    // Hilfen zum Zeichnen // 8.8.6-osm.136
    // ---------------------------------------------------------

    public static Color ZuFarbe(string text, Color ersatz) // 8.8.6-osm.136
    {
      if (string.IsNullOrWhiteSpace(text)) // 8.8.6-osm.136
        return ersatz; // 8.8.6-osm.136
      try // 8.8.6-osm.136
      {
        return (Color)ColorConverter.ConvertFromString(text.Trim()); // 8.8.6-osm.136
      }
      catch // 8.8.6-osm.136
      {
        return ersatz; // 8.8.6-osm.136
      }
    }

    public static Brush ZuPinsel(string text, Color ersatz) // 8.8.6-osm.136
    {
      var b = new SolidColorBrush(ZuFarbe(text, ersatz)); // 8.8.6-osm.136
      b.Freeze(); // 8.8.6-osm.136
      return b; // 8.8.6-osm.136
    }

    public static string ZuText(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}"; // 8.8.6-osm.136
  }
}
