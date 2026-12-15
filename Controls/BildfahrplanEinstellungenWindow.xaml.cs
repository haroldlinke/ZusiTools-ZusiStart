// BildfahrplanEinstellungenWindow.xaml.cs - Version: 8.8.6-osm.138 (2026-12-15) - Tooltips wie im Python-Programm ZusiTimeTableGraph
// BildfahrplanEinstellungenWindow.xaml.cs - Version: 8.8.6-osm.137 (2026-12-15) - Reiter Experten, Zugfolgestellen-Linie
// BildfahrplanEinstellungenWindow.xaml.cs - Version: 8.8.6-osm.136 (2026-12-15) - neu: Ansicht-Einstellungen des Bildfahrplans (nach ZusiTimeTableGraph)
using System;
using System.Collections.Generic; // 8.8.6-osm.138
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ZusiStart.Controls
{
  public partial class BildfahrplanEinstellungenWindow : Window // 8.8.6-osm.136
  {
    private BildfahrplanEinstellungen _e; // bearbeitete Kopie // 8.8.6-osm.136

    public BildfahrplanEinstellungenWindow() // 8.8.6-osm.136
    {
      InitializeComponent(); // 8.8.6-osm.136
      _e = BildfahrplanEinstellungen.Aktuell.Kopie(); // 8.8.6-osm.136
      Aufbauen(); // 8.8.6-osm.136
    }

    private void Aufbauen() // 8.8.6-osm.136
    {
      BaueAllgemein(); // 8.8.6-osm.136
      BaueGattungen(); // 8.8.6-osm.136
      BaueExperten(); // 8.8.6-osm.137
    }

    // ---------------------------------------------------------
    // allgemeine Einstellungen // 8.8.6-osm.136
    // ---------------------------------------------------------

    private void BaueAllgemein() // 8.8.6-osm.136
    {
      var g = GridAllgemein; // 8.8.6-osm.136
      NeuesGitter(g, 6); // 8.8.6-osm.136
      int r = 0; // 8.8.6-osm.136

      Zeile(g, r++, "Hintergrund", // 8.8.6-osm.136
        FarbFeld(() => _e.Hintergrund, v => _e.Hintergrund = v, "Hintergrundfarbe des Bildfahrplans"), // 8.8.6-osm.136
        Beschriftet("Textfarbe", FarbFeld(() => _e.Textfarbe, v => _e.Textfarbe = v, "Farbe für Stationsnamen, Uhrzeiten und Minuten"))); // 8.8.6-osm.136

      Zeile(g, r++, "Stationslinien", LinienFelder(_e.Stationslinie), // 8.8.6-osm.136
        //Beschriftet("Beschriftung Schriftgröße", ZahlFeld(() => _e.StationSchriftgroesse, v => _e.StationSchriftgroesse = v, 4, 40)), // 8.8.6-osm.136 // 8.8.6-osm.138
        T(Beschriftet("Beschriftung Schriftgröße", ZahlFeld(() => _e.StationSchriftgroesse, v => _e.StationSchriftgroesse = v, 4, 40)), "Größe der Beschriftung in Punkt"), // 8.8.6-osm.136 // 8.8.6-osm.138
        //Beschriftet("Richtung der Beschriftung", Auswahl(BfpRichtung.Alle, s => s, () => _e.StationRichtung, v => _e.StationRichtung = v, 110))); // 8.8.6-osm.136 // 8.8.6-osm.138
        T(Beschriftet("Richtung der Beschriftung", Auswahl(BfpRichtung.Alle, s => s, () => _e.StationRichtung, v => _e.StationRichtung = v, 110)), "Richtung der Beschriftung der Stationsnamen")); // 8.8.6-osm.136 // 8.8.6-osm.138

      Zeile(g, r++, "Station-Gleisbelegungs-Linie", LinienFelder(_e.Gleislinie)); // 8.8.6-osm.136

      Zeile(g, r++, "Zugfolgestelle Linie", LinienFelder(_e.Zugfolgestellenlinie)); // Kennungen im Reiter Experten // 8.8.6-osm.137

      Zeile(g, r++, "Stundenlinien", LinienFelder(_e.Stundenlinie), // 8.8.6-osm.136
        //Beschriftet("Beschriftung Schriftgröße", ZahlFeld(() => _e.StundenSchriftgroesse, v => _e.StundenSchriftgroesse = v, 4, 40))); // 8.8.6-osm.136 // 8.8.6-osm.138
        T(Beschriftet("Beschriftung Schriftgröße", ZahlFeld(() => _e.StundenSchriftgroesse, v => _e.StundenSchriftgroesse = v, 4, 40)), "Größe der Beschriftung der Uhrzeit in Punkt")); // 8.8.6-osm.136 // 8.8.6-osm.138

      Zeile(g, r++, "Minutenlinien", LinienFelder(_e.Minutenlinie), // 8.8.6-osm.136
        //Beschriftet("Abstand in Minuten", ZahlFeld(() => _e.MinutenAbstand, v => _e.MinutenAbstand = (int)Math.Round(v), 1, 60))); // 8.8.6-osm.136 // 8.8.6-osm.138
        T(Beschriftet("Abstand in Minuten", ZahlFeld(() => _e.MinutenAbstand, v => _e.MinutenAbstand = (int)Math.Round(v), 1, 60)), "Abstand zwischen den Minutenlinien in Minuten")); // 8.8.6-osm.136 // 8.8.6-osm.138

      Zeile(g, r++, "Ank-Abf-Minuten", // 8.8.6-osm.136
        //Beschriftet("Schriftgröße", ZahlFeld(() => _e.MinutenSchriftgroesse, v => _e.MinutenSchriftgroesse = v, 4, 40))); // 8.8.6-osm.136 // 8.8.6-osm.138
        T(Beschriftet("Schriftgröße", ZahlFeld(() => _e.MinutenSchriftgroesse, v => _e.MinutenSchriftgroesse = v, 4, 40)), "Größe der Minuten-Beschriftung für Ankunft und Abfahrt in Punkt")); // 8.8.6-osm.136 // 8.8.6-osm.138
    }

    // Farbe, Linienbreite und Linientyp einer Linie in drei Spalten // 8.8.6-osm.136
    private UIElement[] LinienFelder(BfpLinie l) // 8.8.6-osm.136
    {
      return new UIElement[] // 8.8.6-osm.136
      {
        //FarbFeld(() => l.Farbe, v => l.Farbe = v, "Farbe der Linie"), // 8.8.6-osm.136 // 8.8.6-osm.138
        FarbFeld(() => l.Farbe, v => l.Farbe = v, "Farbe, die für die Linie verwendet werden soll"), // 8.8.6-osm.136 // 8.8.6-osm.138
        //Beschriftet("Linienbreite", ZahlFeld(() => l.Breite, v => l.Breite = v, 0, 20)), // 8.8.6-osm.136 // 8.8.6-osm.138
        T(Beschriftet("Linienbreite", ZahlFeld(() => l.Breite, v => l.Breite = v, 0, 20)), "Breite der Linien in Pixel"), // 8.8.6-osm.136 // 8.8.6-osm.138
        //Beschriftet("Linientyp", Auswahl(BfpLinientyp.Alle, BfpLinientyp.Anzeige, () => l.Linientyp, v => l.Linientyp = v, 110)), // 8.8.6-osm.136 // 8.8.6-osm.138
        T(Beschriftet("Linientyp", Auswahl(BfpLinientyp.Alle, BfpLinientyp.Anzeige, () => l.Linientyp, v => l.Linientyp = v, 110)), "Typ der Linie; \"Keine Linie\" blendet die Linie aus"), // 8.8.6-osm.136 // 8.8.6-osm.138
      };
    }

    // ---------------------------------------------------------
    // Experten // 8.8.6-osm.137
    // ---------------------------------------------------------

    private void BaueExperten() // 8.8.6-osm.137
    {
      var g = GridExperten; // 8.8.6-osm.137
      NeuesGitter(g, 3); // 8.8.6-osm.137
      int r = 0; // 8.8.6-osm.137

      Zeile(g, r++, "Definition der Zugfolgestellen", // 8.8.6-osm.137
        //Beschriftet("Namensanfänge, mit Komma getrennt", TextFeld(() => _e.ZfsKennungen, v => _e.ZfsKennungen = v, 300))); // 8.8.6-osm.137 // 8.8.6-osm.138
        T(Beschriftet("Namensanfänge, mit Komma getrennt", TextFeld(() => _e.ZfsKennungen, v => _e.ZfsKennungen = v, 300)), "Liste von Bezeichnern für Zugfolgestellen, z. B. Abzw,Sbk")); // 8.8.6-osm.137 // 8.8.6-osm.138
      Zeile(g, r++, null, null, new TextBlock { Text = "Stationen, deren Name so beginnt (z. B. Sbk, Abzw, Bk), werden mit der Zugfolgestellen-Linie (Reiter Ansicht) gezeichnet.", Foreground = Brushes.Gray, Margin = new Thickness(0, 0, 0, 8) }); // 8.8.6-osm.137

      Zeile(g, r++, "Zugnummer Spezialoptionen", // 8.8.6-osm.137
        //Haken("Führende Nullen löschen", () => _e.ZugnummerOhneNullen, v => _e.ZugnummerOhneNullen = v), // 8.8.6-osm.137 // 8.8.6-osm.138
        T(Haken("Führende Nullen löschen", () => _e.ZugnummerOhneNullen, v => _e.ZugnummerOhneNullen = v), "Bei der Anzeige von Zugnamen führende Nullen in den Zugnummern unterdrücken"), // 8.8.6-osm.137 // 8.8.6-osm.138
        //Haken("Leerzeichen einfügen", () => _e.ZugnummerLeerzeichen, v => _e.ZugnummerLeerzeichen = v)); // 8.8.6-osm.137 // 8.8.6-osm.138
        T(Haken("Leerzeichen einfügen", () => _e.ZugnummerLeerzeichen, v => _e.ZugnummerLeerzeichen = v), "Leerzeichen zwischen Zuggattung und Zugnummer bei der Ausgabe einfügen")); // 8.8.6-osm.137 // 8.8.6-osm.138

      Zeile(g, r++, "Abstand der Gleislinien (Gleisbelegung)", // 8.8.6-osm.137
        //Beschriftet("Pixel", ZahlFeld(() => _e.GleisAbstand, v => _e.GleisAbstand = v, 2, 100))); // 8.8.6-osm.137 // 8.8.6-osm.138
        T(Beschriftet("Pixel", ZahlFeld(() => _e.GleisAbstand, v => _e.GleisAbstand = v, 2, 100)), "Abstand der Gleislinien eines Bahnhofs, wenn \"Gleisbelegung einzeichnen\" eingeschaltet ist")); // 8.8.6-osm.137 // 8.8.6-osm.138

      Zeile(g, r++, "Zeige Züge in Richtung", // 8.8.6-osm.137
        //Auswahl(BfpZugrichtung.Alle, s => s, () => _e.ZugRichtung, v => _e.ZugRichtung = v, 230)); // 8.8.6-osm.137 // 8.8.6-osm.138
        T(Auswahl(BfpZugrichtung.Alle, s => s, () => _e.ZugRichtung, v => _e.ZugRichtung = v, 230), "Zeige Züge in Richtung: alle, nur in Fahrtrichtung des ausgewählten Zuges oder nur in Gegenrichtung. Der ausgewählte Zug wird immer gezeigt.")); // 8.8.6-osm.137 // 8.8.6-osm.138
    }

    private static UIElement Haken(string text, Func<bool> lesen, Action<bool> schreiben) // 8.8.6-osm.137
    {
      var cb = new CheckBox { Content = text, IsChecked = lesen(), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 3, 20, 3) }; // 8.8.6-osm.137
      cb.Checked += (s, e) => schreiben(true); // 8.8.6-osm.137
      cb.Unchecked += (s, e) => schreiben(false); // 8.8.6-osm.137
      return cb; // 8.8.6-osm.137
    }

    // ---------------------------------------------------------
    // Zuggattungen // 8.8.6-osm.136
    // ---------------------------------------------------------

    private void BaueGattungen() // 8.8.6-osm.136
    {
      var g = GridGattungen; // 8.8.6-osm.136
      NeuesGitter(g, 8); // 8.8.6-osm.136
      int r = 0; // 8.8.6-osm.136
      GattungsZeile(g, r++, _e.AlleGattungen, alle: true); // 8.8.6-osm.136
      foreach (var zg in _e.Gattungen) // 8.8.6-osm.136
        GattungsZeile(g, r++, zg, alle: false); // 8.8.6-osm.136
    }

    private void GattungsZeile(Grid g, int r, BfpZuggattung zg, bool alle) // 8.8.6-osm.136
    {
      UIElement name; // 8.8.6-osm.136
      if (alle) // 8.8.6-osm.136
        //name = new TextBlock { Text = "Alle Zuggattungen", FontWeight = FontWeights.Bold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) }; // 8.8.6-osm.136 // 8.8.6-osm.138
        name = new TextBlock { ToolTip = "Einstellungen für alle Zuggattungen, die nicht unten genannt sind", Text = "Alle Zuggattungen", FontWeight = FontWeights.Bold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) }; // 8.8.6-osm.136 // 8.8.6-osm.138
      else // 8.8.6-osm.136
        //name = Beschriftet("Zuggattung(en)", TextFeld(() => zg.Gattungen, v => zg.Gattungen = v, 90)); // 8.8.6-osm.136 // 8.8.6-osm.138
        name = T(Beschriftet("Zuggattung(en)", TextFeld(() => zg.Gattungen, v => zg.Gattungen = v, 90)), "Bezeichnung der Zuggattung(en), für die die Eigenschaften gelten sollen. Mehrere Zuggattungen können mit Komma getrennt angegeben werden, z. B. D,DZ"); // 8.8.6-osm.136 // 8.8.6-osm.138

      UIElement loeschen = null; // 8.8.6-osm.136
      if (!alle) // 8.8.6-osm.136
      {
        var b = new Button { Content = "Löschen", Padding = new Thickness(6, 1, 6, 1), Margin = new Thickness(5, 2, 0, 2) }; // 8.8.6-osm.136
        b.Click += (s, e) => { _e.Gattungen.Remove(zg); BaueGattungen(); }; // 8.8.6-osm.136
        loeschen = b; // 8.8.6-osm.136
      }

      Zeile(g, r, null, // 8.8.6-osm.136
        name, // 8.8.6-osm.136
        //FarbFeld(() => zg.Farbe, v => zg.Farbe = v, "Farbe der Zuglinie"), // 8.8.6-osm.136 // 8.8.6-osm.138
        FarbFeld(() => zg.Farbe, v => zg.Farbe = v, "Farbe, die für die Linie der Zuggattung verwendet werden soll"), // 8.8.6-osm.136 // 8.8.6-osm.138
        //Beschriftet("Linienbreite", ZahlFeld(() => zg.Breite, v => zg.Breite = v, 0, 20)), // 8.8.6-osm.136 // 8.8.6-osm.138
        T(Beschriftet("Linienbreite", ZahlFeld(() => zg.Breite, v => zg.Breite = v, 0, 20)), "Breite der Linien für die Zuggattung"), // 8.8.6-osm.136 // 8.8.6-osm.138
        //Beschriftet("Linientyp", Auswahl(BfpLinientyp.Alle, BfpLinientyp.Anzeige, () => zg.Linientyp, v => zg.Linientyp = v, 110)), // 8.8.6-osm.136 // 8.8.6-osm.138
        T(Beschriftet("Linientyp", Auswahl(BfpLinientyp.Alle, BfpLinientyp.Anzeige, () => zg.Linientyp, v => zg.Linientyp = v, 110)), "Typ der Linie; \"Keine Linie\" blendet die Züge dieser Gattung aus (außer dem ausgewählten Zug)"), // 8.8.6-osm.136 // 8.8.6-osm.138
        //Beschriftet("Zugnummer an", Auswahl(BfpBeschriftung.Alle, s => s, () => zg.Beschriftung, v => zg.Beschriftung = v, 130)), // 8.8.6-osm.136 // 8.8.6-osm.138
        T(Beschriftet("Zugnummer an", Auswahl(BfpBeschriftung.Alle, s => s, () => zg.Beschriftung, v => zg.Beschriftung = v, 130)), "An welchen Segmenten der Linie soll die Zugnummer angebracht werden (an allen Segmenten, am ersten, in der Mitte, am letzten)?"), // 8.8.6-osm.136 // 8.8.6-osm.138
        //Beschriftet("Schriftgröße", ZahlFeld(() => zg.Schriftgroesse, v => zg.Schriftgroesse = v, 4, 40)), // 8.8.6-osm.136 // 8.8.6-osm.138
        T(Beschriftet("Schriftgröße", ZahlFeld(() => zg.Schriftgroesse, v => zg.Schriftgroesse = v, 4, 40)), "Größe der Beschriftung (Zugnummer) in Punkt"), // 8.8.6-osm.136 // 8.8.6-osm.138
        loeschen); // 8.8.6-osm.136
    }

    private void ZeileHinzufuegen_Click(object sender, RoutedEventArgs e) // 8.8.6-osm.136
    {
      _e.Gattungen.Add(new BfpZuggattung // 8.8.6-osm.136
      {
        Farbe = _e.AlleGattungen.Farbe, // 8.8.6-osm.136
        Breite = _e.AlleGattungen.Breite, // 8.8.6-osm.136
        Linientyp = _e.AlleGattungen.Linientyp, // 8.8.6-osm.136
        Beschriftung = _e.AlleGattungen.Beschriftung, // 8.8.6-osm.136
        Schriftgroesse = _e.AlleGattungen.Schriftgroesse // 8.8.6-osm.136
      });
      BaueGattungen(); // 8.8.6-osm.136
    }

    // ---------------------------------------------------------
    // Schaltflaechen // 8.8.6-osm.136
    // ---------------------------------------------------------

    private void Uebernehmen() // 8.8.6-osm.136
    {
      BildfahrplanEinstellungen.Speichern(_e.Kopie()); // 8.8.6-osm.136
      BildfahrplanControl.EinstellungenGeaendert(); // 8.8.6-osm.136
    }

    private void Uebernehmen_Click(object sender, RoutedEventArgs e) => Uebernehmen(); // 8.8.6-osm.136

    private void Ok_Click(object sender, RoutedEventArgs e) // 8.8.6-osm.136
    {
      Uebernehmen(); // 8.8.6-osm.136
      Close(); // 8.8.6-osm.136
    }

    private void Standard_Click(object sender, RoutedEventArgs e) // 8.8.6-osm.136
    {
      if (MessageBox.Show(this, "Alle Bildfahrplan-Einstellungen auf die Standardwerte zurücksetzen?\n(Gespeichert wird erst mit „Übernehmen“ oder „OK“.)", // 8.8.6-osm.136
            "Bildfahrplan", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) // 8.8.6-osm.136
        return; // 8.8.6-osm.136
      _e = new BildfahrplanEinstellungen(); // 8.8.6-osm.136
      Aufbauen(); // 8.8.6-osm.136
    }

    // ---------------------------------------------------------
    // Bausteine // 8.8.6-osm.136
    // ---------------------------------------------------------

    private static void NeuesGitter(Grid g, int spalten) // 8.8.6-osm.136
    {
      g.Children.Clear(); // 8.8.6-osm.136
      g.RowDefinitions.Clear(); // 8.8.6-osm.136
      g.ColumnDefinitions.Clear(); // 8.8.6-osm.136
      for (int i = 0; i < spalten; i++) // 8.8.6-osm.136
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // 8.8.6-osm.136
    }

    // eine Zeile: optional Titel in Spalte 0, danach die Felder (Arrays werden aufgeloest, null bleibt leer) // 8.8.6-osm.136
    private static void Zeile(Grid g, int r, string titel, params object[] felder) // 8.8.6-osm.136
    {
      while (g.RowDefinitions.Count <= r) // 8.8.6-osm.136
        g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // 8.8.6-osm.136
      int c = 0; // 8.8.6-osm.136
      if (titel != null) // 8.8.6-osm.136
      {
        //Setze(g, new TextBlock { Text = titel, FontWeight = FontWeights.Bold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) }, r, c); // 8.8.6-osm.136 // 8.8.6-osm.138
        Setze(g, new TextBlock { Text = titel, ToolTip = TitelTipp(titel), FontWeight = FontWeights.Bold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) }, r, c); // 8.8.6-osm.136 // 8.8.6-osm.138
        c++; // 8.8.6-osm.136
      }
      foreach (var f in felder) // 8.8.6-osm.136
      {
        if (f is UIElement[] liste) // 8.8.6-osm.136
        {
          foreach (var u in liste) // 8.8.6-osm.136
            Setze(g, u, r, c++); // 8.8.6-osm.136
        }
        else // 8.8.6-osm.136
        {
          if (f is UIElement u) // 8.8.6-osm.136
            Setze(g, u, r, c); // 8.8.6-osm.136
          c++; // 8.8.6-osm.136
        }
      }
    }

    // Tooltips der Zeilentitel (Texte nach ZusiTimeTableGraph) // 8.8.6-osm.138
    private static readonly Dictionary<string, string> _titelTipps = new Dictionary<string, string> // 8.8.6-osm.138
    {
      ["Hintergrund"] = "Hintergrundfarbe des Bildfahrplans und Textfarbe für Stationsnamen, Uhrzeiten und Minuten", // 8.8.6-osm.138
      ["Stationslinien"] = "Einstellungen für die Stationslinien", // 8.8.6-osm.138
      ["Station-Gleisbelegungs-Linie"] = "Einstellungen für die Gleislinien eines Bahnhofs, wenn \"Gleisbelegung einzeichnen\" eingeschaltet ist", // 8.8.6-osm.138
      ["Zugfolgestelle Linie"] = "Einstellungen für die Zugfolgestellenlinien; welche Stationen Zugfolgestellen sind, wird im Reiter \"Experten\" festgelegt", // 8.8.6-osm.138
      ["Stundenlinien"] = "Einstellungen für die Stundenlinien", // 8.8.6-osm.138
      ["Minutenlinien"] = "Einstellungen für die Minutenlinien", // 8.8.6-osm.138
      ["Ank-Abf-Minuten"] = "Größe der Minuten-Beschriftung für Ankunft und Abfahrt", // 8.8.6-osm.138
      ["Definition der Zugfolgestellen"] = "Liste von Bezeichnern für Zugfolgestellen, z. B. Abzw,Sbk. Stationen, deren Name so beginnt, gelten als Zugfolgestelle.", // 8.8.6-osm.138
      ["Zugnummer Spezialoptionen"] = "Spezielle Optionen für die Darstellung der Zugnummer im Bildfahrplan", // 8.8.6-osm.138
      ["Abstand der Gleislinien (Gleisbelegung)"] = "Um die Gleisbelegung haltender Züge sichtbar zu machen, werden die Gleise eines Bahnhofs mit diesem Abstand nebeneinander gezeichnet", // 8.8.6-osm.138
      ["Zeige Züge in Richtung"] = "Zeige Züge in Richtung", // 8.8.6-osm.138
    };

    private static string TitelTipp(string titel) => _titelTipps.TryGetValue(titel, out var t) ? t : null; // 8.8.6-osm.138

    // Tooltip an ein Feld (und seine Bausteine) haengen; vorhandene Hinweise wie "4 bis 40" bleiben angehaengt // 8.8.6-osm.138
    private static UIElement T(UIElement u, string tipp) // 8.8.6-osm.138
    {
      if (u is FrameworkElement fe) // 8.8.6-osm.138
      {
        fe.ToolTip = fe.ToolTip is string alt && alt.Length > 0 ? $"{tipp}\n({alt})" : tipp; // 8.8.6-osm.138
        if (fe is Panel p) // 8.8.6-osm.138
          foreach (UIElement kind in p.Children) // 8.8.6-osm.138
            T(kind, tipp); // 8.8.6-osm.138
      }
      return u; // 8.8.6-osm.138
    }

    private static void Setze(Grid g, UIElement u, int r, int c) // 8.8.6-osm.136
    {
      while (g.ColumnDefinitions.Count <= c) // 8.8.6-osm.136
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // 8.8.6-osm.136
      Grid.SetRow(u, r); // 8.8.6-osm.136
      Grid.SetColumn(u, c); // 8.8.6-osm.136
      g.Children.Add(u); // 8.8.6-osm.136
    }

    private static UIElement Beschriftet(string text, UIElement feld) // 8.8.6-osm.136
    {
      var sp = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 3, 15, 3) }; // 8.8.6-osm.136
      sp.Children.Add(new TextBlock { Text = text, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 5, 0) }); // 8.8.6-osm.136
      sp.Children.Add(feld); // 8.8.6-osm.136
      return sp; // 8.8.6-osm.136
    }

    // Farbknopf (oeffnet die Farbauswahl) und Textfeld mit dem Farbwert (#RRGGBB oder Farbname) // 8.8.6-osm.136
    private UIElement FarbFeld(Func<string> lesen, Action<string> schreiben, string tooltip) // 8.8.6-osm.136
    {
      var sp = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 3, 15, 3) }; // 8.8.6-osm.136
      var knopf = new Button { Content = "Farbe", Width = 70, ToolTip = tooltip + " – Klicken zum Auswählen" }; // 8.8.6-osm.136
      var text = new TextBox { Width = 70, Margin = new Thickness(4, 0, 0, 0), Text = lesen(), VerticalContentAlignment = VerticalAlignment.Center }; // 8.8.6-osm.136

      void Anzeigen() // 8.8.6-osm.136
      {
        Color c = BildfahrplanEinstellungen.ZuFarbe(text.Text, Colors.Transparent); // 8.8.6-osm.136
        knopf.Background = new SolidColorBrush(c); // 8.8.6-osm.136
        double hell = (0.299 * c.R + 0.587 * c.G + 0.114 * c.B) / 255.0; // 8.8.6-osm.136
        knopf.Foreground = (c.A > 0 && hell < 0.5) ? Brushes.White : Brushes.Black; // 8.8.6-osm.136
      }

      text.TextChanged += (s, e) => // 8.8.6-osm.136
      {
        if (BildfahrplanEinstellungen.ZuFarbe(text.Text, Colors.Transparent) != Colors.Transparent) // 8.8.6-osm.136
          schreiben(text.Text.Trim()); // 8.8.6-osm.136
        Anzeigen(); // 8.8.6-osm.136
      };
      knopf.Click += (s, e) => // 8.8.6-osm.136
      {
        Color alt = BildfahrplanEinstellungen.ZuFarbe(lesen(), Colors.Black); // 8.8.6-osm.136
        using var dlg = new System.Windows.Forms.ColorDialog // 8.8.6-osm.136
        {
          Color = System.Drawing.Color.FromArgb(alt.R, alt.G, alt.B), // 8.8.6-osm.136
          FullOpen = true // 8.8.6-osm.136
        };
        if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK) // 8.8.6-osm.136
          text.Text = BildfahrplanEinstellungen.ZuText(Color.FromRgb(dlg.Color.R, dlg.Color.G, dlg.Color.B)); // 8.8.6-osm.136
      };
      Anzeigen(); // 8.8.6-osm.136
      sp.Children.Add(knopf); // 8.8.6-osm.136
      sp.Children.Add(text); // 8.8.6-osm.136
      return sp; // 8.8.6-osm.136
    }

    private static UIElement ZahlFeld(Func<double> lesen, Action<double> schreiben, double min, double max) // 8.8.6-osm.136
    {
      var tb = new TextBox { Width = 45, Text = lesen().ToString(CultureInfo.CurrentCulture), HorizontalContentAlignment = HorizontalAlignment.Right, ToolTip = $"{min} bis {max}" }; // 8.8.6-osm.136
      tb.TextChanged += (s, e) => // 8.8.6-osm.136
      {
        string t = tb.Text.Trim(); // 8.8.6-osm.136
        if (double.TryParse(t, NumberStyles.Float, CultureInfo.CurrentCulture, out double v) || // 8.8.6-osm.136
            double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out v)) // 8.8.6-osm.136
        {
          if (v >= min && v <= max) // 8.8.6-osm.136
          {
            schreiben(v); // 8.8.6-osm.136
            tb.ClearValue(Control.BorderBrushProperty); // 8.8.6-osm.136
            return; // 8.8.6-osm.136
          }
        }
        tb.BorderBrush = Brushes.Red; // ungueltig: Wert bleibt unveraendert // 8.8.6-osm.136
      };
      return tb; // 8.8.6-osm.136
    }

    private static UIElement TextFeld(Func<string> lesen, Action<string> schreiben, double breite) // 8.8.6-osm.136
    {
      var tb = new TextBox { Width = breite, Text = lesen() ?? "" }; // 8.8.6-osm.136
      tb.TextChanged += (s, e) => schreiben(tb.Text); // 8.8.6-osm.136
      return tb; // 8.8.6-osm.136
    }

    private static UIElement Auswahl(string[] werte, Func<string, string> anzeige, Func<string> lesen, Action<string> schreiben, double breite) // 8.8.6-osm.136
    {
      var cb = new ComboBox { Width = breite }; // 8.8.6-osm.136
      foreach (var w in werte) // 8.8.6-osm.136
        cb.Items.Add(new ComboBoxItem { Content = anzeige(w), Tag = w }); // 8.8.6-osm.136
      int idx = Array.IndexOf(werte, lesen()); // 8.8.6-osm.136
      cb.SelectedIndex = idx >= 0 ? idx : 0; // 8.8.6-osm.136
      cb.SelectionChanged += (s, e) => // 8.8.6-osm.136
      {
        if (cb.SelectedItem is ComboBoxItem it && it.Tag is string w) // 8.8.6-osm.136
          schreiben(w); // 8.8.6-osm.136
      };
      return cb; // 8.8.6-osm.136
    }
  }
}
