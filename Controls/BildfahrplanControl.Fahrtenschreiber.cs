// BildfahrplanControl.Fahrtenschreiber.cs - Version: 8.8.6-osm.174 (2026-12-19) - Position des gefahrenen Zuges aus dem Zusi-Weg und dem Laufweg des Buchfahrplans statt aus den km (Richtungswechsel Kassel-Wilhelmshoehe)
// BildfahrplanControl.Fahrtenschreiber.cs - Version: 8.8.6-osm.173 (2026-12-19) - Name der km-Zeile hat Vorrang (Kassel Hbf hiess "ZBF A 78", Startanker fehlte)
// BildfahrplanControl.Fahrtenschreiber.cs - Version: 8.8.6-osm.172 (2026-12-19) - Fahrtrichtung an jedem Halt neu aus dem folgenden Halt bestimmen (Richtungswechsel)
// BildfahrplanControl.Fahrtenschreiber.cs - Version: 8.8.6-osm.171 (2026-12-19) - Fahrtrichtung im Bildfahrplan aus dem naechsten Halt (Wende der km in Altenbeken)
// BildfahrplanControl.Fahrtenschreiber.cs - Version: 8.8.6-osm.170 (2026-12-18) - km im Bereich eines km-Sprungs zuordnen, kein Springen auf die andere Seite bei kurzen Unstimmigkeiten (Altenbeken)
// BildfahrplanControl.Fahrtenschreiber.cs - Version: 8.8.6-osm.169 (2026-12-18) - Startpunkt: Zuordnung der km beginnt an der Start-Betriebsstelle und folgt dem gefahrenen Weg (Strecken mit doppelten km)
// BildfahrplanControl.Fahrtenschreiber.cs - Version: 8.8.6-osm.167 (2026-12-17) - alle Buchfahrplan-Teile einer Datei (ZusiKlassenLib 8.1.1)
// BildfahrplanControl.Fahrtenschreiber.cs - Version: 8.8.6-osm.166 (2026-12-17) - unplausible km-Wechsel (erste Zeile km -0,013) nicht als Strecke, Halt-Toleranz 400 m
// BildfahrplanControl.Fahrtenschreiber.cs - Version: 8.8.6-osm.165 (2026-12-17) - Diagnose: Profil (Zeilen mit Zeit) und Spruenge der Verspaetung im Log
// BildfahrplanControl.Fahrtenschreiber.cs - Version: 8.8.6-osm.164 (2026-12-17) - Wendezug: bei mehreren Kandidaten nach vorn entscheidet die kleinste Abweichung vom Fahrplan
// BildfahrplanControl.Fahrtenschreiber.cs - Version: 8.8.6-osm.163 (2026-12-17) - Verspaetung bei Wendezuegen: Position im Zugfahrplan nur vorwaerts
// BildfahrplanControl.Fahrtenschreiber.cs - Version: 8.8.6-osm.162 (2026-12-17) - Wendeerkennung nur ueber Betriebsstellen mit Zeit
// BildfahrplanControl.Fahrtenschreiber.cs - Version: 8.8.6-osm.161 (2026-12-17) - Wendezuege: Strecke des Bildfahrplans endet am Wendebahnhof, Verspaetung aus dem ganzen Buchfahrplan
// BildfahrplanControl.Fahrtenschreiber.cs - Version: 8.8.6-osm.160 (2026-12-16) - Live-Uhrzeit gehoert zur fixierten Zeitleiste
// BildfahrplanControl.Fahrtenschreiber.cs - Version: 8.8.6-osm.150 (2026-12-16) - Gegengleis-Zeilen (FplRglGgl) im km-Profil gefiltert
// BildfahrplanControl.Fahrtenschreiber.cs - Version: 8.8.6-osm.143 (2026-12-16) - geladene Zusi-Aufzeichnungen mit einzeichnen
// BildfahrplanControl.Fahrtenschreiber.cs - Version: 8.8.6-osm.142 (2026-12-16) - Position aus dem Streckenkilometer, Verspaetung nach dem Buchfahrplan des gefahrenen Zuges (nicht des Bezugszuges des Bildfahrplans)
// BildfahrplanControl.Fahrtenschreiber.cs - Version: 8.8.6-osm.141 (2026-12-16) - neu: Fahrtenschreiber (Live-Zuglinie, Zeitlinie, Infozeile mit Verspaetung) nach Vorlage ZusiTimeTableGraph
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using ZusiKlassenLib.Fahrplan;
using ZusiStart.Data;

namespace ZusiStart.Controls
{
  // Fahrtenschreiber: waehrend der Zugfahrt in Zusi die aktuelle Uhrzeit (Zeitlinie) und die tatsaechlich // 8.8.6-osm.141
  // gefahrene Linie des ausgewaehlten Zuges (Zuglinie aus Weg und Streckenkilometer) in den Bildfahrplan zeichnen // 8.8.6-osm.141
  public partial class BildfahrplanControl // 8.8.6-osm.141
  {
    private const double KmLuecke = 15; // groesserer km-Wechsel ohne km-Sprung zwischen zwei Zeilen ist keine Fahrt // 8.8.6-osm.166

    // eine Zeile des Buchfahrplans mit km-Angabe // 8.8.6-osm.141
    private class FsProfilZeile // 8.8.6-osm.141
    {
      public double Km; // km am Anfang der Zeile // 8.8.6-osm.141
      public double KmNach; // km nach einem km-Sprung (sonst = Km) // 8.8.6-osm.141
      public double Strecke; // zurueckgelegte km seit der ersten Zeile mit km (wie BaueStreckeAusBuchfahrplan) // 8.8.6-osm.141
      public string Name; // Betriebsstelle dieser Zeile (bzw. der Zeile ohne km direkt davor) // 8.8.6-osm.169
      public double Laufweg = double.NaN; // Laufweg ab Zugstart in m (FplLaufweg, ueber Folgeteile fortlaufend) // 8.8.6-osm.174
      public bool Luecke; // unplausibler km-Wechsel zur Zeile davor (z. B. erste Zeile km -0,013, dann 173): Abschnitt nicht verwenden // 8.8.6-osm.166
      public TimeSpan? Ankunft; // Tageszeit // 8.8.6-osm.141
      public TimeSpan? Abfahrt; // Tageszeit // 8.8.6-osm.141
    }

    private List<FsProfilZeile> _fsProfil; // Buchfahrplan des ausgewaehlten Zuges // 8.8.6-osm.141
    private string _fsProfilZug; // 8.8.6-osm.141
    private List<StationPoint> _fsStationen; // Stationen mit X und Strecke (nur bei Strecke aus Buchfahrplan) // 8.8.6-osm.141

    private string _fsZug; // Zug, zu dem die Aufzeichnung gehoert // 8.8.6-osm.141
    //private readonly List<(DateTime Zeit, double Strecke)> _fsPunkte = new List<(DateTime, double)>(); // 8.8.6-osm.141 // 8.8.6-osm.142
    //private readonly List<(DateTime Zeit, double Km)> _fsPunkte = new List<(DateTime, double)>(); // Streckenkilometer je Sekunde; unabhaengig vom Bezugszug des Bildfahrplans // 8.8.6-osm.142 // 8.8.6-osm.169
    private readonly List<(DateTime Zeit, double Km, double Weg)> _fsPunkte = new List<(DateTime, double, double)>(); // Streckenkilometer und gefahrener Weg (m) je Sekunde // 8.8.6-osm.169

    // Anker der Zuordnung km -> Strecke: letzte sichere Position S und der gefahrene Weg (m) dort. // 8.8.6-osm.169
    // Anfangs die Start-Betriebsstelle des gefahrenen Zuges mit Weg 0; die erwartete Position ist S + (Weg - Anker.Weg). // 8.8.6-osm.169
    // Damit landet der Zug bei Strecken, auf denen dieselben km zweimal vorkommen (Salzkotten - Altenbeken - Warburg), auf der richtigen Seite. // 8.8.6-osm.169
    private class FsAnker // 8.8.6-osm.169
    {
      public bool Init; // Startanker bestimmt // 8.8.6-osm.169
      public double S = double.NaN; // 8.8.6-osm.169
      public double Weg = double.NaN; // 8.8.6-osm.169
      public bool AmStart; // noch kein Punkt zugeordnet // 8.8.6-osm.169
      public int Richtung; // +1 = Zug faehrt im Profil vorwaerts, -1 = rueckwaerts (Bildfahrplan eines Zuges der Gegenrichtung), 0 = unbekannt // 8.8.6-osm.171
      public List<string> Halte; // Halte des Zuges in Fahrtreihenfolge // 8.8.6-osm.172
      public int HaltNr = -1; // zuletzt erreichter Halt (Index in Halte) // 8.8.6-osm.172
      public bool Fest; // Richtung bleibt +1 (Buchfahrplan des gefahrenen Zuges, dort faehrt er immer vorwaerts) // 8.8.6-osm.172
    }
    private FsAnker _fsAnkerPlan = new FsAnker(); // Strecke des Bildfahrplans (Infozeile, Mitlaufen) // 8.8.6-osm.169
    private FsAnker _fsAnkerZeichnen = new FsAnker(); // Strecke des Bildfahrplans (Zuglinie) // 8.8.6-osm.169
    private FsAnker _fsAnkerZug = new FsAnker(); // Buchfahrplan des gefahrenen Zuges (Verspaetung) // 8.8.6-osm.169
    //private double? _fsOffset; // Strecke = Weg/1000 + Offset // 8.8.6-osm.141 // 8.8.6-osm.142
    private double _fsLetzterWeg = double.NaN; // nur noch zum Erkennen eines neuen Zuges in Zusi // 8.8.6-osm.141 // 8.8.6-osm.142
    private List<FsProfilZeile> _fsZugProfil; // Buchfahrplan des in Zusi gefahrenen Zuges (fuer die Verspaetung) // 8.8.6-osm.142
    private double _fsSZug = double.NaN; // letzte Position im Buchfahrplan des gefahrenen Zuges // 8.8.6-osm.142
    private double? _fsDiagVersp; // zuletzt protokollierte Verspaetung // 8.8.6-osm.165
    private double _fsSPlan = double.NaN; // letzte Position auf der Strecke des Bildfahrplans (Infozeile, Mitlaufen) // 8.8.6-osm.142
    private double _fsSZeichnen = double.NaN; // letzte gezeichnete Position (Zuordnung bei mehrdeutigen km) // 8.8.6-osm.142
    private TimeSpan _fsLetzteUhr = TimeSpan.MinValue; // 8.8.6-osm.141
    private bool _fsLetztVerbunden; // 8.8.6-osm.141

    private Polyline _fsZuglinie; // 8.8.6-osm.141
    private Line _fsZeitlinie; // 8.8.6-osm.141
    private TextBlock _fsZeitText; // 8.8.6-osm.141

    private static bool _liveUeberwacht; // 8.8.6-osm.141

    // einmal fuer alle Bildfahrplaene an die Live-Daten haengen // 8.8.6-osm.141
    private static void UeberwacheLiveDaten() // 8.8.6-osm.141
    {
      if (_liveUeberwacht) // 8.8.6-osm.141
        return; // 8.8.6-osm.141
      _liveUeberwacht = true; // 8.8.6-osm.141
      ZusiLiveDaten.Aktualisiert += (s, e) => // 8.8.6-osm.141
      {
        foreach (var w in _instanzen.ToList()) // 8.8.6-osm.141
          if (w.TryGetTarget(out var c)) // 8.8.6-osm.141
          {
            try // 8.8.6-osm.141
            {
              c.LiveAktualisieren(false); // 8.8.6-osm.141
            }
            catch (Exception ex) // 8.8.6-osm.141
            {
              _log.Error($"Fahrtenschreiber: Fehler beim Aktualisieren: {ex}"); // 8.8.6-osm.141
            }
          }
      };
    }

    private static string ZugSchluessel(Zug zug) => zug == null ? null : $"{zug.Gattung}|{zug.Nummer}"; // 8.8.6-osm.141

    // am Ende von RenderBildfahrplan: die Zeichenflaeche wurde geleert, Live-Elemente neu anlegen // 8.8.6-osm.141
    private void FahrtenschreiberNachZeichnen(List<StationPoint> stations) // 8.8.6-osm.141
    {
      _fsZuglinie = null; // 8.8.6-osm.141
      _fsZeitlinie = null; // 8.8.6-osm.141
      _fsZeitText = null; // 8.8.6-osm.141
      _fsStationen = _kmModus ? stations.OrderBy(st => st.Strecke).ToList() : null; // 8.8.6-osm.141
      string zug = ZugSchluessel(SelectedZug); // 8.8.6-osm.141
      if (zug != _fsProfilZug) // 8.8.6-osm.141
      {
        _fsProfilZug = zug; // 8.8.6-osm.141
        //_fsProfil = BaueFsProfil(SelectedZug); // 8.8.6-osm.141 // 8.8.6-osm.161
        _fsProfil = BaueFsProfil(SelectedZug, bisWende: true); // Strecke des Bildfahrplans endet am Wendebahnhof // 8.8.6-osm.161
        _fsAnkerPlan = new FsAnker(); // neues Profil: Startanker neu bestimmen // 8.8.6-osm.169
        _fsSPlan = double.NaN; // 8.8.6-osm.169
      }
      ZeichneAufzeichnungen(); // geladene Zusi-Aufzeichnungen (*.result.xml) // 8.8.6-osm.143
      LiveAktualisieren(true); // 8.8.6-osm.141
    }

    // Wendezug: Index der ersten Buchfahrplanzeile nach dem Wendebahnhof, sonst int.MaxValue. // 8.8.6-osm.161
    // Gewendet hat der Zug, wenn ein schon befahrener Betriebsstellenname wieder auftaucht (nicht direkt hintereinander); // 8.8.6-osm.161
    // gewertet werden nur Zeilen mit Ankunfts- oder Abfahrtszeit (FplRichtungswechsel allein reicht nicht: D875 wendet in Kassel Hbf und faehrt anders weiter) // 8.8.6-osm.162
    // die Strecke endet dann mit der letzten Zeile der Betriebsstelle davor (Wendebahnhof). // 8.8.6-osm.161
    private static int WendeEnde(ZusiKlassenLib.Buchfahrplan.Buchfahrplan bfp) // 8.8.6-osm.161
    {
      var gesehen = new HashSet<string>(); // 8.8.6-osm.161
      string letzter = null; // 8.8.6-osm.161
      int letzteZeile = -1; // 8.8.6-osm.161
      int nr = -1; // 8.8.6-osm.161
      //foreach (var z in bfp.FplZeilen) // 8.8.6-osm.161 // 8.8.6-osm.167
      foreach (var z in bfp.AlleFplZeilen) // auch der Folgeteil (Rueckfahrt mit anderer Zugnummer) // 8.8.6-osm.167
      {
        nr++; // 8.8.6-osm.161
        string name = z.Name?.Text?.Trim(); // 8.8.6-osm.161
        if (string.IsNullOrEmpty(name)) // 8.8.6-osm.161
          continue; // 8.8.6-osm.161
        if (z.Ankunft?.Time == null && z.Abfahrt?.Time == null) // nur Betriebsstellen mit Zeit zaehlen; Namen wie "- ZBF A 73 -", "E 50", "Asig" wiederholen sich ohne Wende // 8.8.6-osm.162
          continue; // 8.8.6-osm.162
        if (name != letzter && gesehen.Contains(name)) // 8.8.6-osm.161
          return letzteZeile + 1; // 8.8.6-osm.161
        gesehen.Add(name); // 8.8.6-osm.161
        letzter = name; // 8.8.6-osm.161
        letzteZeile = nr; // 8.8.6-osm.161
      }
      return int.MaxValue; // 8.8.6-osm.161
    }

    // Buchfahrplan des Zuges als Liste der Zeilen mit km (km-Spruenge beruecksichtigt) // 8.8.6-osm.141
    //private static List<FsProfilZeile> BaueFsProfil(Zug zug) // 8.8.6-osm.141 // 8.8.6-osm.161
    private static List<FsProfilZeile> BaueFsProfil(Zug zug, bool bisWende = false) // 8.8.6-osm.161
    {
      var liste = new List<FsProfilZeile>(); // 8.8.6-osm.141
      try // 8.8.6-osm.141
      {
        var bfp = zug?.Buchfahrplan; // 8.8.6-osm.141
        if (bfp?.FplZeilen == null) // 8.8.6-osm.141
          return liste; // 8.8.6-osm.141
        double? letzterKm = null; // 8.8.6-osm.141
        double strecke = 0; // 8.8.6-osm.141
        int ende = bisWende ? WendeEnde(bfp) : int.MaxValue; // 8.8.6-osm.161
        int nr = -1; // 8.8.6-osm.161
        int ohneRgl = 0, ohneKm = 0; // Diagnose // 8.8.6-osm.165
        var zeitZeilen = new List<string>(); // Diagnose // 8.8.6-osm.165
        string nameOhneKm = null; // Betriebsstelle einer Zeile ohne km, gilt fuer die naechste km-Zeile // 8.8.6-osm.169
        double lwLetzter = double.NaN, lwOffset = 0; // Laufweg fortlaufend machen (Folgeteil beginnt wieder bei 0) // 8.8.6-osm.174
        //foreach (var z in bfp.FplZeilen) // 8.8.6-osm.141 // 8.8.6-osm.167
        foreach (var z in bfp.AlleFplZeilen) // Hin- und Rueckfahrt (zwei Buchfahrplaene in einer Datei) // 8.8.6-osm.167
        {
          if (++nr >= ende) // nach dem Wenden faehrt der Zug dieselbe Strecke zurueck // 8.8.6-osm.161
            break; // 8.8.6-osm.161
          double lw = z.Laufweg; // 8.8.6-osm.174
          if (lw <= 0 && !double.IsNaN(lwLetzter)) // fehlender Laufweg (oder Folgeteil bei 0) // 8.8.6-osm.174
            lw = double.NaN; // 8.8.6-osm.174
          else // 8.8.6-osm.174
          {
            if (!double.IsNaN(lwLetzter) && lw + lwOffset < lwLetzter - 1) // Folgeteil: Laufweg beginnt neu // 8.8.6-osm.174
              lwOffset = lwLetzter - lw; // 8.8.6-osm.174
            lw += lwOffset; // 8.8.6-osm.174
            lwLetzter = lw; // 8.8.6-osm.174
          }
          if (!RglGglErlaubt(z.RglGgl)) // Gegengleis-Zeilen mit eigenen km auslassen // 8.8.6-osm.150
          {
            ohneRgl++; // 8.8.6-osm.165
            continue; // 8.8.6-osm.150
          }
          string zName = z.Name?.Text?.Trim(); // 8.8.6-osm.169
          if (z.Km == null || z.Km.Km == 0) // 8.8.6-osm.141
          {
            if (!string.IsNullOrEmpty(zName) && nameOhneKm == null) nameOhneKm = zName; // 8.8.6-osm.169
            ohneKm++; // 8.8.6-osm.165
            continue; // 8.8.6-osm.141
          }
          double km = z.Km.Km; // 8.8.6-osm.141
          letzterKm ??= km; // 8.8.6-osm.141
          //strecke += Math.Abs(km - letzterKm.Value); // 8.8.6-osm.141 // 8.8.6-osm.166
          bool luecke = Math.Abs(km - letzterKm.Value) > KmLuecke; // 8.8.6-osm.166
          if (!luecke) // 8.8.6-osm.166
            strecke += Math.Abs(km - letzterKm.Value); // 8.8.6-osm.166
          double kmNach = z.Km.Sprung && z.Km.KmNeu != 0 ? z.Km.KmNeu : km; // 8.8.6-osm.141
          letzterKm = kmNach; // 8.8.6-osm.141
          liste.Add(new FsProfilZeile // 8.8.6-osm.141
          {
            Km = km, // 8.8.6-osm.141
            KmNach = kmNach, // 8.8.6-osm.141
            Strecke = strecke, // 8.8.6-osm.141
            Luecke = luecke, // 8.8.6-osm.166
            //Name = nameOhneKm ?? zName, // 8.8.6-osm.169 // 8.8.6-osm.173
            Name = !string.IsNullOrEmpty(zName) ? zName : nameOhneKm, // eigener Name zuerst, sonst der einer Zeile ohne km davor // 8.8.6-osm.173
            Laufweg = lw, // 8.8.6-osm.174
            Ankunft = z.Ankunft?.Time?.TimeOfDay, // 8.8.6-osm.141
            Abfahrt = z.Abfahrt?.Time?.TimeOfDay, // 8.8.6-osm.141
          });
          nameOhneKm = null; // 8.8.6-osm.169
          if (z.Ankunft?.Time != null || z.Abfahrt?.Time != null) // 8.8.6-osm.165
            zeitZeilen.Add($"{nr}:{z.Name?.Text} km {km:0.000} s {strecke:0.000} {z.Ankunft?.Time:HH:mm}/{z.Abfahrt?.Time:HH:mm}"); // 8.8.6-osm.165
        }
        _log.Info($"Fahrtenschreiber: Profil {zug.Gattung}{zug.Nummer} bisWende={bisWende} Ende={(ende == int.MaxValue ? "-" : ende.ToString())}, {bfp.AlleFplZeilen.Count} Zeilen ({1 + bfp.Folgeteile.Count} Teile), ohne Rgl {ohneRgl}, ohne km {ohneKm}; Zeiten: {string.Join(" | ", zeitZeilen)}"); // Diagnose Wendezug // 8.8.6-osm.165
        _log.Info($"Fahrtenschreiber: Buchfahrplan von {zug.Gattung}{zug.Nummer} mit {liste.Count} km-Zeilen, {liste.Count(p => p.Ankunft != null || p.Abfahrt != null)} mit Zeiten"); // 8.8.6-osm.141
      }
      catch (Exception ex) // 8.8.6-osm.141
      {
        _log.Error($"Fahrtenschreiber: Buchfahrplan nicht lesbar: {ex.Message}"); // 8.8.6-osm.141
      }
      return liste; // 8.8.6-osm.141
    }

    //// Streckenkilometer -> zurueckgelegte km im Buchfahrplan; NaN wenn nicht auf der Strecke // 8.8.6-osm.141 // 8.8.6-osm.142
    //private double StreckeAusKm(double km) // 8.8.6-osm.141 // 8.8.6-osm.142
    //{ // 8.8.6-osm.142
      //if (_fsProfil == null || _fsProfil.Count < 2 || double.IsNaN(km)) // 8.8.6-osm.141 // 8.8.6-osm.142
        //return double.NaN; // 8.8.6-osm.141 // 8.8.6-osm.142
      //for (int i = 0; i < _fsProfil.Count - 1; i++) // 8.8.6-osm.141 // 8.8.6-osm.142
      //{ // 8.8.6-osm.142
        //double a = _fsProfil[i].KmNach, b = _fsProfil[i + 1].Km; // 8.8.6-osm.141 // 8.8.6-osm.142
        //if (km >= Math.Min(a, b) - 0.01 && km <= Math.Max(a, b) + 0.01) // 8.8.6-osm.141 // 8.8.6-osm.142
          //return _fsProfil[i].Strecke + Math.Abs(km - a); // 8.8.6-osm.141 // 8.8.6-osm.142
      //} // 8.8.6-osm.142
      //return double.NaN; // 8.8.6-osm.141 // 8.8.6-osm.142
    //} // 8.8.6-osm.142

    // Streckenkilometer -> zurueckgelegte km im Buchfahrplan; NaN wenn nicht auf der Strecke. // 8.8.6-osm.142
    // Passen mehrere Abschnitte (km-Spruenge, Strecke kommt zweimal vor), den naechsten zu "vorher" nehmen // 8.8.6-osm.142
    // Position im Buchfahrplan des gefahrenen Zuges. Der Zug faehrt dort nur vorwaerts: nach einer Wende liegen Hin- und // 8.8.6-osm.163
    // Rueckfahrt auf denselben km, deshalb nur Kandidaten ab der letzten Position nehmen. Ohne letzte Position (Verbinden // 8.8.6-osm.163
    // unterwegs) den Kandidaten mit der kleinsten Abweichung vom Fahrplan. // 8.8.6-osm.163
    private double StreckeImZugfahrplan(double km, TimeSpan uhr) // 8.8.6-osm.163
    {
      var profil = _fsZugProfil; // 8.8.6-osm.163
      if (profil == null || profil.Count < 2 || double.IsNaN(km)) // 8.8.6-osm.163
        return double.NaN; // 8.8.6-osm.163
      var kandidaten = new List<double>(); // 8.8.6-osm.163
      for (int i = 0; i < profil.Count - 1; i++) // 8.8.6-osm.163
      {
        if (profil[i + 1].Luecke) // 8.8.6-osm.166
          continue; // 8.8.6-osm.166
        double a = profil[i].KmNach, b = profil[i + 1].Km; // 8.8.6-osm.163
        if (km < Math.Min(a, b) - 0.01 || km > Math.Max(a, b) + 0.01) // 8.8.6-osm.163
          continue; // 8.8.6-osm.163
        kandidaten.Add(profil[i].Strecke + Math.Abs(km - a)); // 8.8.6-osm.163
      }
      if (kandidaten.Count == 0) // 8.8.6-osm.163
        return double.NaN; // 8.8.6-osm.163
      if (!double.IsNaN(_fsSZug)) // 8.8.6-osm.163
      {
        var vorwaerts = kandidaten.Where(k => k >= _fsSZug - 0.05).ToList(); // 8.8.6-osm.163
        if (vorwaerts.Count > 0) // 8.8.6-osm.163
          //return vorwaerts.OrderBy(k => k - _fsSZug).First(); // 8.8.6-osm.163 // 8.8.6-osm.164
          return vorwaerts.Count == 1 ? vorwaerts[0] : vorwaerts.OrderBy(k => Math.Abs(Verspaetung(profil, k, uhr) ?? 1e6)).ThenBy(k => k - _fsSZug).First(); // nach einer Luecke (Wendebahnhof ohne passende km) zaehlt die Zeit // 8.8.6-osm.164
        return kandidaten.OrderBy(k => Math.Abs(k - _fsSZug)).First(); // 8.8.6-osm.163
      }
      if (kandidaten.Count == 1) // 8.8.6-osm.163
        return kandidaten[0]; // 8.8.6-osm.163
      return kandidaten.OrderBy(k => Math.Abs(Verspaetung(profil, k, uhr) ?? 1e6)).First(); // 8.8.6-osm.163
    }

    // Start-Betriebsstelle eines Zuges: erste Buchfahrplanzeile mit Namen und Zeit (sonst erste mit Namen) // 8.8.6-osm.169
    private static string StartBetriebsstelle(Zug zug) // 8.8.6-osm.169
    {
      var zeilen = zug?.Buchfahrplan?.AlleFplZeilen; // 8.8.6-osm.169
      if (zeilen == null) // 8.8.6-osm.169
        return null; // 8.8.6-osm.169
      string ersterName = null; // 8.8.6-osm.169
      foreach (var z in zeilen) // 8.8.6-osm.169
      {
        string name = z.Name?.Text?.Trim(); // 8.8.6-osm.169
        if (string.IsNullOrEmpty(name)) // 8.8.6-osm.169
          continue; // 8.8.6-osm.169
        ersterName ??= name; // 8.8.6-osm.169
        if (z.Ankunft?.Time != null || z.Abfahrt?.Time != null) // 8.8.6-osm.169
          return name; // 8.8.6-osm.169
      }
      return ersterName; // 8.8.6-osm.169
    }

    // Betriebsstellen mit Ankunfts- oder Abfahrtszeit in Fahrtreihenfolge // 8.8.6-osm.171
    private static IEnumerable<string> Halte(Zug zug) // 8.8.6-osm.171
    {
      var zeilen = zug?.Buchfahrplan?.AlleFplZeilen; // 8.8.6-osm.171
      if (zeilen == null) // 8.8.6-osm.171
        yield break; // 8.8.6-osm.171
      foreach (var z in zeilen) // 8.8.6-osm.171
      {
        string name = z.Name?.Text?.Trim(); // 8.8.6-osm.171
        if (!string.IsNullOrEmpty(name) && (z.Ankunft?.Time != null || z.Abfahrt?.Time != null)) // 8.8.6-osm.171
          yield return name; // 8.8.6-osm.171
      }
    }

    // Position einer Betriebsstelle im Profil (erste Zeile mit diesem Namen), NaN wenn nicht vorhanden // 8.8.6-osm.172
    private static double HaltImProfil(List<FsProfilZeile> profil, string name) // 8.8.6-osm.172
    {
      var z = profil?.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)); // 8.8.6-osm.172
      return z?.Strecke ?? double.NaN; // 8.8.6-osm.172
    }

    // Richtung ab dem Halt Nr. nr (Position s): Lage des naechsten Halts im Profil; 0 wenn keiner gefunden // 8.8.6-osm.172
    private static int RichtungAb(List<FsProfilZeile> profil, List<string> halte, int nr, double s, out string naechster) // 8.8.6-osm.172
    {
      naechster = null; // 8.8.6-osm.172
      for (int j = nr + 1; j < halte.Count; j++) // 8.8.6-osm.172
      {
        double pos = HaltImProfil(profil, halte[j]); // 8.8.6-osm.172
        if (double.IsNaN(pos) || Math.Abs(pos - s) < 0.05) // 8.8.6-osm.172
          continue; // 8.8.6-osm.172
        naechster = halte[j]; // 8.8.6-osm.172
        return pos > s ? 1 : -1; // 8.8.6-osm.172
      }
      return 0; // 8.8.6-osm.172
    }

    // erreicht oder ueberfaehrt der Zug zwischen sAlt und sNeu den naechsten Halt (400 m vorher genuegt), dort die Richtung // 8.8.6-osm.172
    // neu bestimmen (Richtungswechsel, Wendezug); mehrere Halte auf einmal beim Verbinden unterwegs oder im Zeitraffer // 8.8.6-osm.172
    private static void FsHaltPruefen(List<FsProfilZeile> profil, FsAnker anker, double sAlt, double sNeu) // 8.8.6-osm.172
    {
      if (anker.Fest || anker.Halte == null || double.IsNaN(sAlt)) // 8.8.6-osm.172
        return; // 8.8.6-osm.172
      for (int j = anker.HaltNr + 1; j < anker.Halte.Count; j++) // 8.8.6-osm.172
      {
        double pos = HaltImProfil(profil, anker.Halte[j]); // 8.8.6-osm.172
        if (double.IsNaN(pos)) // Halt nicht auf der Strecke des Bildfahrplans: ueberspringen // 8.8.6-osm.172
          continue; // 8.8.6-osm.172
        if (pos < Math.Min(sAlt, sNeu) - 0.4 || pos > Math.Max(sAlt, sNeu) + 0.4) // naechster Halt noch nicht erreicht // 8.8.6-osm.172
          return; // 8.8.6-osm.172
        anker.HaltNr = j; // 8.8.6-osm.172
        int r = RichtungAb(profil, anker.Halte, j, pos, out string naechster); // 8.8.6-osm.172
        if (r != 0 && r != anker.Richtung) // 8.8.6-osm.172
          _log.Info($"Fahrtenschreiber: Richtungswechsel in {anker.Halte[j]}: {anker.Richtung:+0;-0;0} -> {r:+0;-0;0} (naechster Halt {naechster})"); // 8.8.6-osm.172
        if (r != 0) // 8.8.6-osm.172
          anker.Richtung = r; // 8.8.6-osm.172
        sAlt = pos; // weitere Halte ab hier // 8.8.6-osm.172
      }
    }

    // Startanker: Position der Start-Betriebsstelle des Zuges im Profil, Weg 0 // 8.8.6-osm.169
    //private static FsAnker StartAnker(List<FsProfilZeile> profil, Zug zug) // 8.8.6-osm.169 // 8.8.6-osm.172
    private static FsAnker StartAnker(List<FsProfilZeile> profil, Zug zug, bool fest) // 8.8.6-osm.172
    {
      var anker = new FsAnker { Init = true }; // 8.8.6-osm.169
      string start = StartBetriebsstelle(zug); // 8.8.6-osm.169
      var zeile = start == null ? null : profil?.FirstOrDefault(p => string.Equals(p.Name, start, StringComparison.OrdinalIgnoreCase)); // 8.8.6-osm.169
      if (zeile != null) // 8.8.6-osm.169
      {
        anker.S = zeile.Strecke; // 8.8.6-osm.169
        anker.Weg = 0; // 8.8.6-osm.169
        anker.AmStart = true; // 8.8.6-osm.169
        //// Richtung: wo liegt der naechste Halt des Zuges im Profil? Nur ueber km waere sie dort mehrdeutig, wo die km wenden (Altenbeken) // 8.8.6-osm.171 // 8.8.6-osm.172
        //string naechster = null; // 8.8.6-osm.171 // 8.8.6-osm.172
        //foreach (string halt in Halte(zug).SkipWhile(h => !string.Equals(h, start, StringComparison.OrdinalIgnoreCase)).Skip(1)) // 8.8.6-osm.171 // 8.8.6-osm.172
        //{ // 8.8.6-osm.172
        //var z2 = profil.FirstOrDefault(p => string.Equals(p.Name, halt, StringComparison.OrdinalIgnoreCase)); // 8.8.6-osm.171 // 8.8.6-osm.172
        //if (z2 == null || Math.Abs(z2.Strecke - zeile.Strecke) < 0.05) // 8.8.6-osm.171 // 8.8.6-osm.172
        //continue; // 8.8.6-osm.171 // 8.8.6-osm.172
        //anker.Richtung = z2.Strecke > zeile.Strecke ? 1 : -1; // 8.8.6-osm.171 // 8.8.6-osm.172
        //naechster = halt; // 8.8.6-osm.171 // 8.8.6-osm.172
        //break; // 8.8.6-osm.171 // 8.8.6-osm.172
        //} // 8.8.6-osm.172
        //_log.Info($"Fahrtenschreiber: Richtung {anker.Richtung:+0;-0;0} (naechster Halt {naechster ?? "-"})"); // 8.8.6-osm.171 // 8.8.6-osm.172
        // Richtung aus dem naechsten Halt; an jedem weiteren Halt neu bestimmt (FsHaltPruefen) // 8.8.6-osm.172
        anker.Halte = Halte(zug).ToList(); // 8.8.6-osm.172
        anker.HaltNr = Math.Max(0, anker.Halte.FindIndex(h => string.Equals(h, start, StringComparison.OrdinalIgnoreCase))); // 8.8.6-osm.172
        anker.Fest = fest; // 8.8.6-osm.172
        string naechster = null; // 8.8.6-osm.172
        anker.Richtung = fest ? 1 : RichtungAb(profil, anker.Halte, anker.HaltNr, zeile.Strecke, out naechster); // 8.8.6-osm.172
        _log.Info($"Fahrtenschreiber: Richtung {anker.Richtung:+0;-0;0} ab {start} ({(fest ? "Buchfahrplan des Zuges" : "naechster Halt " + (naechster ?? "-"))})"); // 8.8.6-osm.172
      }
      _log.Info($"Fahrtenschreiber: Startpunkt {zug?.Gattung}{zug?.Nummer} = {start ?? "-"}, Strecke {(zeile != null ? zeile.Strecke.ToString("0.000") : "nicht im Profil")}"); // 8.8.6-osm.169
      return anker; // 8.8.6-osm.169
    }

    // alle Positionen (zurueckgelegte km) im Profil, an denen der Streckenkilometer km vorkommt // 8.8.6-osm.169
    private static List<double> KmKandidaten(List<FsProfilZeile> profil, double km) // 8.8.6-osm.169
    {
      var kandidaten = new List<double>(); // 8.8.6-osm.169
      if (profil == null || profil.Count < 2 || double.IsNaN(km)) // 8.8.6-osm.169
        return kandidaten; // 8.8.6-osm.169
      for (int i = 0; i < profil.Count - 1; i++) // 8.8.6-osm.169
      {
        if (profil[i + 1].Luecke) // 8.8.6-osm.169
          continue; // 8.8.6-osm.169
        double a = profil[i].KmNach, b = profil[i + 1].Km; // 8.8.6-osm.169
        if (km < Math.Min(a, b) - 0.01 || km > Math.Max(a, b) + 0.01) // 8.8.6-osm.169
          continue; // 8.8.6-osm.169
        kandidaten.Add(profil[i].Strecke + Math.Abs(km - a)); // 8.8.6-osm.169
      }
      foreach (var p in profil) // km zwischen altem und neuem km eines km-Sprungs (Zusi meldet z. B. 113,612 bei Sprung 113,740 -> 113,588) // 8.8.6-osm.170
        if (p.KmNach != p.Km && km >= Math.Min(p.Km, p.KmNach) - 0.01 && km <= Math.Max(p.Km, p.KmNach) + 0.01) // 8.8.6-osm.170
          kandidaten.Add(p.Strecke); // 8.8.6-osm.170
      return kandidaten; // 8.8.6-osm.169
    }

    // km -> Strecke ueber den Anker: den Kandidaten nehmen, der am naechsten an Anker.S + gefahrenem Weg liegt. // 8.8.6-osm.169
    // Liegt keiner nahe genug: am Start (erste 5 km Weg) gilt der Zug als noch nicht auf der Strecke, sonst wie bisher (bisher()). // 8.8.6-osm.169
    // Position aus dem gefahrenen Weg: Zusi zaehlt den Weg ab Zugstart wie der Laufweg im Buchfahrplan. Damit braucht der // 8.8.6-osm.174
    // gefahrene Zug keine km (Richtungswechsel, km-Spruenge, doppelte km). NaN ausserhalb des Profils. // 8.8.6-osm.174
    private static double SAusLaufweg(List<FsProfilZeile> profil, double weg) // 8.8.6-osm.174
    {
      if (profil == null || profil.Count < 2 || double.IsNaN(weg)) // 8.8.6-osm.174
        return double.NaN; // 8.8.6-osm.174
      FsProfilZeile vor = null; // 8.8.6-osm.174
      foreach (var p in profil) // 8.8.6-osm.174
      {
        if (double.IsNaN(p.Laufweg)) // 8.8.6-osm.174
          continue; // 8.8.6-osm.174
        if (p.Laufweg >= weg) // 8.8.6-osm.174
        {
          if (vor == null) // vor der ersten Zeile (Zug steht noch vor der Start-Betriebsstelle) // 8.8.6-osm.174
            return weg >= p.Laufweg - 400 ? p.Strecke : double.NaN; // 8.8.6-osm.174
          double d = p.Laufweg - vor.Laufweg; // 8.8.6-osm.174
          double f = d <= 0 ? 0 : (weg - vor.Laufweg) / d; // 8.8.6-osm.174
          return vor.Strecke + (p.Strecke - vor.Strecke) * f; // 8.8.6-osm.174
        }
        vor = p; // 8.8.6-osm.174
      }
      return vor != null && weg <= vor.Laufweg + 400 ? vor.Strecke : double.NaN; // hinter der letzten Zeile (Wendezug: Strecke des Bildfahrplans endet am Wendebahnhof) // 8.8.6-osm.174
    }

    //private static double FsZuordnen(List<FsProfilZeile> profil, double km, double weg, ref FsAnker anker, Zug zug, Func<double> bisher) // 8.8.6-osm.169 // 8.8.6-osm.172
    //private static double FsZuordnen(List<FsProfilZeile> profil, double km, double weg, ref FsAnker anker, Zug zug, Func<double> bisher, bool fest = false) // 8.8.6-osm.172 // 8.8.6-osm.174
    private static double FsZuordnen(List<FsProfilZeile> profil, double km, double weg, ref FsAnker anker, Zug zug, Func<double> bisher, bool fest = false, bool eigenesProfil = false) // 8.8.6-osm.174
    {
      if (!anker.Init) // 8.8.6-osm.169
        //anker = StartAnker(profil, zug); // 8.8.6-osm.169 // 8.8.6-osm.172
        anker = StartAnker(profil, zug, fest); // 8.8.6-osm.172
      if (eigenesProfil && !double.IsNaN(weg)) // Profil gehoert zum gefahrenen Zug: Position direkt aus dem Weg // 8.8.6-osm.174
      {
        double sw = SAusLaufweg(profil, weg); // 8.8.6-osm.174
        if (!double.IsNaN(sw)) // 8.8.6-osm.174
        {
          double sAlt0 = anker.S; // 8.8.6-osm.174
          anker.S = sw; // 8.8.6-osm.174
          anker.Weg = weg; // 8.8.6-osm.174
          anker.AmStart = false; // 8.8.6-osm.174
          FsHaltPruefen(profil, anker, sAlt0, sw); // Richtung je Halt fuer den Fall, dass es danach ueber die km weitergeht // 8.8.6-osm.174
          return sw; // 8.8.6-osm.174
        }
        if (anker.AmStart) // vor dem Start noch nicht auf der Strecke // 8.8.6-osm.174
          return double.NaN; // 8.8.6-osm.174
      }
      if (double.IsNaN(anker.S) || double.IsNaN(anker.Weg) || double.IsNaN(weg) || double.IsNaN(km)) // ohne Weg oder Start: wie bisher // 8.8.6-osm.169
        return bisher(); // 8.8.6-osm.169
      var kandidaten = KmKandidaten(profil, km); // 8.8.6-osm.169
      if (kandidaten.Count == 0) // 8.8.6-osm.169
        return double.NaN; // 8.8.6-osm.169
      double gefahren = (weg - anker.Weg) / 1000.0; // 8.8.6-osm.169
      //double erwartet = anker.S + gefahren; // fuer das Log // 8.8.6-osm.169 // 8.8.6-osm.171
      double erwartet = anker.S + (anker.Richtung == 0 ? 1 : anker.Richtung) * gefahren; // 8.8.6-osm.171
      double toleranz = 2.0 + 0.05 * Math.Abs(gefahren); // Bahnsteiglaenge am Start, Unterschied Weg/km // 8.8.6-osm.169
      // Abstand zum Anker soll dem gefahrenen Weg entsprechen; Richtung offen (Bildfahrplan eines Zuges der Gegenrichtung) // 8.8.6-osm.169
      double ankerS = anker.S; // ref-Parameter nicht im Lambda verwendbar // 8.8.6-osm.169
      //Func<double, double> abweichung = k => Math.Abs(Math.Abs(k - ankerS) - Math.Abs(gefahren)); // 8.8.6-osm.169 // 8.8.6-osm.171
      Func<double, double> abweichung = anker.Richtung != 0 ? (k => Math.Abs(k - erwartet)) // Richtung bekannt: nur vorwaerts in Fahrtrichtung // 8.8.6-osm.171
        : (k => Math.Abs(Math.Abs(k - ankerS) - Math.Abs(gefahren))); // Richtung offen // 8.8.6-osm.171
      double best = kandidaten.OrderBy(abweichung).First(); // 8.8.6-osm.169
      double s; // 8.8.6-osm.169
      if (abweichung(best) <= toleranz) // 8.8.6-osm.169
        s = best; // 8.8.6-osm.169
      else if (anker.AmStart && gefahren < 5) // Zug steht noch vor der Start-Betriebsstelle (km nur auf der anderen Seite) // 8.8.6-osm.169
        return double.NaN; // 8.8.6-osm.169
      else if (!anker.AmStart && Math.Abs(gefahren) < 1.0) // kurze Unstimmigkeit (km-Sprung, Weiche): Punkt auslassen statt auf die andere Seite zu springen // 8.8.6-osm.170
        return double.NaN; // 8.8.6-osm.170
      else // 8.8.6-osm.169
      {
        s = bisher(); // 8.8.6-osm.169
        if (double.IsNaN(s)) // 8.8.6-osm.169
          return s; // 8.8.6-osm.169
        _log.Info($"Fahrtenschreiber: km {km:0.000} passt nicht zum Weg (erwartet {erwartet:0.000}, nimmt {s:0.000})"); // 8.8.6-osm.169
      }
      double sAlt = anker.S; // 8.8.6-osm.172
      anker.S = s; // 8.8.6-osm.169
      anker.Weg = weg; // 8.8.6-osm.169
      anker.AmStart = false; // 8.8.6-osm.169
      FsHaltPruefen(profil, anker, sAlt, s); // 8.8.6-osm.172
      return s; // 8.8.6-osm.169
    }

    private static double StreckeAusKm(List<FsProfilZeile> profil, double km, double vorher) // 8.8.6-osm.142
    {
      if (profil == null || profil.Count < 2 || double.IsNaN(km)) // 8.8.6-osm.142
        return double.NaN; // 8.8.6-osm.142
      double best = double.NaN; // 8.8.6-osm.142
      for (int i = 0; i < profil.Count - 1; i++) // 8.8.6-osm.142
      {
        if (profil[i + 1].Luecke) // 8.8.6-osm.166
          continue; // 8.8.6-osm.166
        double a = profil[i].KmNach, b = profil[i + 1].Km; // 8.8.6-osm.142
        if (km < Math.Min(a, b) - 0.01 || km > Math.Max(a, b) + 0.01) // 8.8.6-osm.142
          continue; // 8.8.6-osm.142
        double kandidat = profil[i].Strecke + Math.Abs(km - a); // 8.8.6-osm.142
        if (double.IsNaN(vorher)) // 8.8.6-osm.142
          return kandidat; // 8.8.6-osm.142
        if (double.IsNaN(best) || Math.Abs(kandidat - vorher) < Math.Abs(best - vorher)) // 8.8.6-osm.142
          best = kandidat; // 8.8.6-osm.142
      }
      return best; // 8.8.6-osm.142
    }

    // der in Zusi gefahrene Zug: beim Verbinden ausgewaehlt, sonst der ausgewaehlte Zug // 8.8.6-osm.142
    private Zug GefahrenerZug() // 8.8.6-osm.142
    {
      Zug zug = ZusiLiveDaten.GefahrenerZug ?? DataManager.Instance.SelectedZug ?? SelectedZug; // 8.8.6-osm.142
      var ausListe = Zugliste?.FirstOrDefault(z => IstGleicherZug(z, zug)); // Zug des Bildfahrplans bevorzugen // 8.8.6-osm.142
      return ausListe ?? zug; // 8.8.6-osm.142
    }

    // zurueckgelegte km -> X auf der Zeichenflaeche (zwischen den Stationen linear); NaN ausserhalb // 8.8.6-osm.141
    private double XAusStrecke(double s) // 8.8.6-osm.141
    {
      var st = _fsStationen; // 8.8.6-osm.141
      if (st == null || st.Count < 2 || double.IsNaN(s)) // 8.8.6-osm.141
        return double.NaN; // 8.8.6-osm.141
      if (s < st[0].Strecke - 0.05 || s > st[st.Count - 1].Strecke + 0.05) // 8.8.6-osm.141
        return double.NaN; // 8.8.6-osm.141
      for (int i = 0; i < st.Count - 1; i++) // 8.8.6-osm.141
      {
        var a = st[i]; var b = st[i + 1]; // 8.8.6-osm.141
        if (s <= b.Strecke || i == st.Count - 2) // 8.8.6-osm.141
        {
          double d = b.Strecke - a.Strecke; // 8.8.6-osm.141
          double f = d <= 0 ? 0 : Math.Clamp((s - a.Strecke) / d, 0, 1); // 8.8.6-osm.141
          return a.X + (b.X - a.X) * f; // 8.8.6-osm.141
        }
      }
      return double.NaN; // 8.8.6-osm.141
    }

    // Simulationszeit (Tageszeit) auf den Tag des Bildfahrplans legen // 8.8.6-osm.141
    private DateTime ZeitImPlan(TimeSpan uhr) // 8.8.6-osm.141
    {
      DateTime best = _displayStartTime.Date + uhr; // 8.8.6-osm.141
      double bestAbstand = double.MaxValue; // 8.8.6-osm.141
      for (int tag = -1; tag <= 1; tag++) // 8.8.6-osm.141
      {
        DateTime t = _displayStartTime.Date.AddDays(tag) + uhr; // 8.8.6-osm.141
        double abstand = t < _displayStartTime ? (_displayStartTime - t).TotalMinutes : t > _displayEndTime ? (t - _displayEndTime).TotalMinutes : 0; // 8.8.6-osm.141
        if (abstand < bestAbstand) // 8.8.6-osm.141
        {
          bestAbstand = abstand; // 8.8.6-osm.141
          best = t; // 8.8.6-osm.141
        }
      }
      return best; // 8.8.6-osm.141
    }

    // Differenz zweier Tageszeiten in Minuten, auf -12 h .. +12 h gebracht // 8.8.6-osm.141
    private static double MinutenDiff(TimeSpan jetzt, TimeSpan plan) // 8.8.6-osm.141
    {
      double d = (jetzt - plan).TotalMinutes; // 8.8.6-osm.141
      while (d > 720) d -= 1440; // 8.8.6-osm.141
      while (d < -720) d += 1440; // 8.8.6-osm.141
      return d; // 8.8.6-osm.141
    }

    // Verspaetung in Minuten an der Position s (zurueckgelegte km) zur Uhrzeit jetzt; null = unbekannt // 8.8.6-osm.141
    //private double? Verspaetung(double s, TimeSpan jetzt) // 8.8.6-osm.141 // 8.8.6-osm.142
    private static double? Verspaetung(List<FsProfilZeile> profil, double s, TimeSpan jetzt) // 8.8.6-osm.142
    {
      //var zeiten = _fsProfil?.Where(p => p.Ankunft != null || p.Abfahrt != null).ToList(); // 8.8.6-osm.141 // 8.8.6-osm.142
      var zeiten = profil?.Where(p => p.Ankunft != null || p.Abfahrt != null).ToList(); // 8.8.6-osm.141
      if (zeiten == null || zeiten.Count == 0 || double.IsNaN(s)) // 8.8.6-osm.141
        return null; // 8.8.6-osm.141
      //const double halt = 0.15; // km: innerhalb davon steht der Zug am Halt // 8.8.6-osm.141 // 8.8.6-osm.166
      const double halt = 0.4; // km: innerhalb davon steht der Zug am Halt (lange Bahnsteige, Halt vor dem Fahrplanpunkt) // 8.8.6-osm.166
      foreach (var p in zeiten) // 8.8.6-osm.141
      {
        if (Math.Abs(s - p.Strecke) > halt) // 8.8.6-osm.141
          continue; // 8.8.6-osm.141
        TimeSpan von = (p.Ankunft ?? p.Abfahrt).Value; // 8.8.6-osm.141
        TimeSpan bis = (p.Abfahrt ?? p.Ankunft).Value; // 8.8.6-osm.141
        double vorAnkunft = MinutenDiff(jetzt, von); // 8.8.6-osm.141
        double nachAbfahrt = MinutenDiff(jetzt, bis); // 8.8.6-osm.141
        if (vorAnkunft < 0) return vorAnkunft; // zu frueh angekommen // 8.8.6-osm.141
        if (nachAbfahrt > 0) return nachAbfahrt; // noch nicht abgefahren // 8.8.6-osm.141
        return 0; // 8.8.6-osm.141
      }
      if (s < zeiten[0].Strecke - halt || s > zeiten[zeiten.Count - 1].Strecke + halt) // ausserhalb des Fahrplans keine Angabe // 8.8.6-osm.142
        return null; // 8.8.6-osm.142
      if (s <= zeiten[0].Strecke) // 8.8.6-osm.141
        return MinutenDiff(jetzt, (zeiten[0].Abfahrt ?? zeiten[0].Ankunft).Value); // 8.8.6-osm.141
      for (int i = 0; i < zeiten.Count - 1; i++) // 8.8.6-osm.141
      {
        var a = zeiten[i]; var b = zeiten[i + 1]; // 8.8.6-osm.141
        if (s < a.Strecke || s > b.Strecke) // 8.8.6-osm.141
          continue; // 8.8.6-osm.141
        TimeSpan ta = (a.Abfahrt ?? a.Ankunft).Value; // 8.8.6-osm.141
        TimeSpan tb = (b.Ankunft ?? b.Abfahrt).Value; // 8.8.6-osm.141
        double dauer = MinutenDiff(tb, ta); // 8.8.6-osm.141
        double d = b.Strecke - a.Strecke; // 8.8.6-osm.141
        double f = d <= 0 ? 0 : (s - a.Strecke) / d; // 8.8.6-osm.141
        return MinutenDiff(jetzt, ta) - dauer * f; // 8.8.6-osm.141
      }
      var letzte = zeiten[zeiten.Count - 1]; // 8.8.6-osm.141
      return MinutenDiff(jetzt, (letzte.Ankunft ?? letzte.Abfahrt).Value); // 8.8.6-osm.141
    }

    // Live-Daten in den Bildfahrplan uebernehmen; immer = auch ohne neue Uhrzeit neu zeichnen // 8.8.6-osm.141
    private void LiveAktualisieren(bool immer) // 8.8.6-osm.141
    {
      bool aktiv = E.FahrtenschreiberAktiv && ZusiLiveDaten.Verbunden && ZusiLiveDaten.HatDaten && SelectedZug != null && _displayStartTime != default; // 8.8.6-osm.141
      if (!aktiv) // 8.8.6-osm.141
      {
        TxtLive.Text = E.FahrtenschreiberAktiv && ZusiLiveDaten.Verbunden ? "Fahrtenschreiber: warte auf Daten von Zusi" : ""; // 8.8.6-osm.141
        if (_fsZeitlinie != null) _fsZeitlinie.Visibility = Visibility.Collapsed; // 8.8.6-osm.141
        if (_fsZeitText != null) _fsZeitText.Visibility = Visibility.Collapsed; // 8.8.6-osm.141
        _fsLetztVerbunden = false; // 8.8.6-osm.141
        return; // 8.8.6-osm.141
      }

      TimeSpan uhr = ZusiLiveDaten.Uhrzeit; // 8.8.6-osm.141
      if (!immer && uhr == _fsLetzteUhr && _fsLetztVerbunden) // nur einmal je Sekunde Simulationszeit zeichnen // 8.8.6-osm.141
        return; // 8.8.6-osm.141
      _fsLetzteUhr = uhr; // 8.8.6-osm.141
      _fsLetztVerbunden = true; // 8.8.6-osm.141

      //// neuer Zug ausgewaehlt: Aufzeichnung verwerfen // 8.8.6-osm.141 // 8.8.6-osm.142
      //string zug = ZugSchluessel(SelectedZug); // 8.8.6-osm.141 // 8.8.6-osm.142
      //if (zug != _fsZug) // 8.8.6-osm.141 // 8.8.6-osm.142
      //{ // 8.8.6-osm.142
        //_fsZug = zug; // 8.8.6-osm.141 // 8.8.6-osm.142
        //_fsPunkte.Clear(); // 8.8.6-osm.141 // 8.8.6-osm.142
        //_fsOffset = null; // 8.8.6-osm.141 // 8.8.6-osm.142
        //_fsLetzterWeg = double.NaN; // 8.8.6-osm.141 // 8.8.6-osm.142
        //if (_fsZuglinie != null) _fsZuglinie.Points.Clear(); // 8.8.6-osm.141 // 8.8.6-osm.142
      //} // 8.8.6-osm.142

      //DateTime jetzt = ZeitImPlan(uhr); // 8.8.6-osm.141 // 8.8.6-osm.142

      //// Position aus dem gefahrenen Weg; Bezug einmal ueber den Streckenkilometer herstellen // 8.8.6-osm.141 // 8.8.6-osm.142
      //double s = double.NaN; // 8.8.6-osm.141 // 8.8.6-osm.142
      //double weg = ZusiLiveDaten.WegM; // 8.8.6-osm.141 // 8.8.6-osm.142
      //if (_fsProfil != null && _fsProfil.Count >= 2 && !double.IsNaN(weg)) // 8.8.6-osm.141 // 8.8.6-osm.142
      //{ // 8.8.6-osm.142
        //if (!double.IsNaN(_fsLetzterWeg) && weg < _fsLetzterWeg - 50) // Weg zurueckgesetzt (neuer Zug in Zusi) // 8.8.6-osm.141 // 8.8.6-osm.142
        //{ // 8.8.6-osm.142
          //_log.Info($"Fahrtenschreiber: Weg zurueckgesetzt ({_fsLetzterWeg:0} -> {weg:0} m), Aufzeichnung neu"); // 8.8.6-osm.141 // 8.8.6-osm.142
          //_fsPunkte.Clear(); // 8.8.6-osm.141 // 8.8.6-osm.142
          //_fsOffset = null; // 8.8.6-osm.141 // 8.8.6-osm.142
          //if (_fsZuglinie != null) _fsZuglinie.Points.Clear(); // 8.8.6-osm.141 // 8.8.6-osm.142
        //} // 8.8.6-osm.142
        //_fsLetzterWeg = weg; // 8.8.6-osm.141 // 8.8.6-osm.142
        //if (_fsOffset == null) // 8.8.6-osm.141 // 8.8.6-osm.142
        //{ // 8.8.6-osm.142
          //double sKm = StreckeAusKm(ZusiLiveDaten.StreckenKm); // 8.8.6-osm.141 // 8.8.6-osm.142
          //if (!double.IsNaN(sKm)) // 8.8.6-osm.141 // 8.8.6-osm.142
          //{ // 8.8.6-osm.142
            //_fsOffset = sKm - weg / 1000.0; // 8.8.6-osm.141 // 8.8.6-osm.142
            //_log.Info($"Fahrtenschreiber: Bezug hergestellt, km {ZusiLiveDaten.StreckenKm:0.000} = {sKm:0.000} km im Buchfahrplan, Weg {weg:0} m"); // 8.8.6-osm.141 // 8.8.6-osm.142
          //} // 8.8.6-osm.142
        //} // 8.8.6-osm.142
        //if (_fsOffset != null) // 8.8.6-osm.141 // 8.8.6-osm.142
          //s = weg / 1000.0 + _fsOffset.Value; // 8.8.6-osm.141 // 8.8.6-osm.142
      //} // 8.8.6-osm.142

      //if (!double.IsNaN(s) && (_fsPunkte.Count == 0 || _fsPunkte[_fsPunkte.Count - 1].Zeit != jetzt)) // 8.8.6-osm.141 // 8.8.6-osm.142
        //_fsPunkte.Add((jetzt, s)); // 8.8.6-osm.141 // 8.8.6-osm.142

      // gefahrener Zug gewechselt: Aufzeichnung verwerfen, Buchfahrplan des gefahrenen Zuges laden // 8.8.6-osm.142
      Zug gefahren = GefahrenerZug(); // 8.8.6-osm.142
      string zug = ZugSchluessel(gefahren); // 8.8.6-osm.142
      if (zug != _fsZug) // 8.8.6-osm.142
      {
        _fsZug = zug; // 8.8.6-osm.142
        //_fsZugProfil = IstGleicherZug(gefahren, SelectedZug) && _fsProfil != null ? _fsProfil : BaueFsProfil(gefahren); // 8.8.6-osm.142 // 8.8.6-osm.161
        _fsZugProfil = BaueFsProfil(gefahren); // ganzer Buchfahrplan (auch nach dem Wenden) fuer die Verspaetung // 8.8.6-osm.161
        FsAufzeichnungNeu(); // 8.8.6-osm.142
      }

      DateTime jetzt = ZeitImPlan(uhr); // 8.8.6-osm.142

      double weg = ZusiLiveDaten.WegM; // 8.8.6-osm.142
      if (!double.IsNaN(weg) && !double.IsNaN(_fsLetzterWeg) && weg < _fsLetzterWeg - 50) // Weg zurueckgesetzt (neuer Zug in Zusi) // 8.8.6-osm.142
      {
        _log.Info($"Fahrtenschreiber: Weg zurueckgesetzt ({_fsLetzterWeg:0} -> {weg:0} m), Aufzeichnung neu"); // 8.8.6-osm.142
        FsAufzeichnungNeu(); // 8.8.6-osm.142
      }
      _fsLetzterWeg = weg; // 8.8.6-osm.142

      // Position aus dem Streckenkilometer: einmal auf der Strecke des Bildfahrplans, einmal im Buchfahrplan des gefahrenen Zuges // 8.8.6-osm.142
      double km = ZusiLiveDaten.StreckenKm; // 8.8.6-osm.142
      //double s = StreckeAusKm(_fsProfil, km, _fsSPlan); // 8.8.6-osm.142 // 8.8.6-osm.169
      //double s = FsZuordnen(_fsProfil, km, weg, ref _fsAnkerPlan, gefahren, () => StreckeAusKm(_fsProfil, km, _fsSPlan)); // ab Start-Betriebsstelle dem Weg folgen // 8.8.6-osm.169 // 8.8.6-osm.174
      double s = FsZuordnen(_fsProfil, km, weg, ref _fsAnkerPlan, gefahren, () => StreckeAusKm(_fsProfil, km, _fsSPlan), eigenesProfil: IstGleicherZug(gefahren, SelectedZug)); // 8.8.6-osm.174
      if (!double.IsNaN(s)) _fsSPlan = s; // 8.8.6-osm.142
      //double sZug = StreckeAusKm(_fsZugProfil, km, _fsSZug); // 8.8.6-osm.142 // 8.8.6-osm.163
      //double sZug = StreckeImZugfahrplan(km, uhr); // nur vorwaerts im Buchfahrplan (Wendezug: Rueckfahrt hat dieselben km) // 8.8.6-osm.163 // 8.8.6-osm.169
      //double sZug = FsZuordnen(_fsZugProfil, km, weg, ref _fsAnkerZug, gefahren, () => StreckeImZugfahrplan(km, uhr)); // 8.8.6-osm.169 // 8.8.6-osm.172
      //double sZug = FsZuordnen(_fsZugProfil, km, weg, ref _fsAnkerZug, gefahren, () => StreckeImZugfahrplan(km, uhr), fest: true); // im eigenen Buchfahrplan immer vorwaerts // 8.8.6-osm.172 // 8.8.6-osm.174
      double sZug = FsZuordnen(_fsZugProfil, km, weg, ref _fsAnkerZug, gefahren, () => StreckeImZugfahrplan(km, uhr), fest: true, eigenesProfil: true); // 8.8.6-osm.174
      if (!double.IsNaN(sZug)) _fsSZug = sZug; // 8.8.6-osm.142

      bool neuerPunkt = !double.IsNaN(km) && km != 0 && (_fsPunkte.Count == 0 || _fsPunkte[_fsPunkte.Count - 1].Zeit != jetzt); // 8.8.6-osm.142
      if (neuerPunkt) // 8.8.6-osm.142
        //_fsPunkte.Add((jetzt, km)); // 8.8.6-osm.142 // 8.8.6-osm.169
        _fsPunkte.Add((jetzt, km, weg)); // 8.8.6-osm.169
      if (neuerPunkt && _fsPunkte.Count == 1) // 8.8.6-osm.142
        _log.Info($"Fahrtenschreiber: Aufzeichnung {zug} ab km {km:0.000}, Strecke im Bildfahrplan {s:0.000} km, im Buchfahrplan des Zuges {sZug:0.000} km ({_fsZugProfil?.Count ?? 0} km-Zeilen)"); // 8.8.6-osm.142

      //ZeichneFahrtenschreiber(jetzt, s); // 8.8.6-osm.141 // 8.8.6-osm.142
      //ZeichneFahrtenschreiber(jetzt, s, neuerPunkt ? km : double.NaN); // 8.8.6-osm.142 // 8.8.6-osm.169
      ZeichneFahrtenschreiber(jetzt, s, neuerPunkt ? km : double.NaN, weg); // 8.8.6-osm.169

      // Infozeile // 8.8.6-osm.141
      //string text = $"Zusi {uhr:hh\\:mm\\:ss}"; // 8.8.6-osm.141 // 8.8.6-osm.142
      string text = $"{(gefahren != null ? ZugAnzeigeName(gefahren) + ": " : "")}Zusi {uhr:hh\\:mm\\:ss}"; // 8.8.6-osm.142
      if (!double.IsNaN(ZusiLiveDaten.StreckenKm)) // 8.8.6-osm.141
        text += $"   km {ZusiLiveDaten.StreckenKm:0.000}"; // 8.8.6-osm.141
      text += $"   {ZusiLiveDaten.GeschwindigkeitKmh:0} km/h"; // 8.8.6-osm.141
      //double? versp = Verspaetung(s, uhr); // 8.8.6-osm.141 // 8.8.6-osm.142
      double? versp = Verspaetung(_fsZugProfil, sZug, uhr); // Fahrplan des gefahrenen Zuges // 8.8.6-osm.142
      if (versp.HasValue && (_fsDiagVersp == null || Math.Abs(versp.Value - _fsDiagVersp.Value) >= 3)) // Diagnose: Spruenge der Verspaetung // 8.8.6-osm.165
      {
        _log.Info($"Fahrtenschreiber: Verspaetung {versp.Value:+0.0;-0.0} min bei {uhr:hh\\:mm\\:ss}, km {km:0.000}, s im Zugfahrplan {sZug:0.000} km"); // 8.8.6-osm.165
        _fsDiagVersp = versp; // 8.8.6-osm.165
      }
      if (versp != null) // 8.8.6-osm.141
      {
        int min = (int)Math.Round(versp.Value); // 8.8.6-osm.141
        text += min == 0 ? "   pünktlich" : min > 0 ? $"   +{min} min" : $"   {min} min"; // 8.8.6-osm.141
        TxtLive.Foreground = min >= 3 ? Brushes.OrangeRed : min > 0 ? Brushes.Orange : Brushes.LimeGreen; // 8.8.6-osm.141
      }
      else // 8.8.6-osm.141
        TxtLive.ClearValue(TextBlock.ForegroundProperty); // 8.8.6-osm.141
      if (_fsStationen == null) // 8.8.6-osm.141
        text += "   (Zuglinie nur mit Buchfahrplan)"; // 8.8.6-osm.141
      else if (double.IsNaN(s)) // 8.8.6-osm.141
        text += "   (Zug nicht auf der Strecke)"; // 8.8.6-osm.141
      TxtLive.Text = text; // 8.8.6-osm.141
    }

    //private void ZeichneFahrtenschreiber(DateTime jetzt, double s) // 8.8.6-osm.141 // 8.8.6-osm.142
    //private void ZeichneFahrtenschreiber(DateTime jetzt, double s, double neuerKm) // 8.8.6-osm.142 // 8.8.6-osm.169
    private void ZeichneFahrtenschreiber(DateTime jetzt, double s, double neuerKm, double weg) // 8.8.6-osm.169
    {
      double y = TopOffset + TimeToY(jetzt - _displayStartTime); // 8.8.6-osm.141
      bool imPlan = jetzt >= _displayStartTime && jetzt <= _displayEndTime; // 8.8.6-osm.141

      // Zeitlinie // 8.8.6-osm.141
      if (E.FsZeitlinie.Sichtbar) // 8.8.6-osm.141
      {
        if (_fsZeitlinie == null) // 8.8.6-osm.141
        {
          _fsZeitlinie = new Line { IsHitTestVisible = false }; // 8.8.6-osm.141
          Gestalte(_fsZeitlinie, E.FsZeitlinie, Colors.Orange); // 8.8.6-osm.141
          Panel.SetZIndex(_fsZeitlinie, 20); // 8.8.6-osm.141
          PlanCanvas.Children.Add(_fsZeitlinie); // 8.8.6-osm.141
          _fsZeitText = new TextBlock { FontWeight = FontWeights.Bold, IsHitTestVisible = false }; // 8.8.6-osm.141
          _fsZeitText.Foreground = _fsZeitlinie.Stroke; // 8.8.6-osm.141
          Panel.SetZIndex(_fsZeitText, 20); // 8.8.6-osm.141
          PlanCanvas.Children.Add(_fsZeitText); // 8.8.6-osm.141
          AnZeitleisteHaengen(_fsZeitText); // Uhrzeit bleibt mit der Zeitleiste sichtbar // 8.8.6-osm.160
        }
        _fsZeitlinie.X1 = LeftOffset / 2; // 8.8.6-osm.141
        _fsZeitlinie.X2 = Math.Max(PlanCanvas.Width - 50, LeftOffset); // 8.8.6-osm.141
        _fsZeitlinie.Y1 = y; // 8.8.6-osm.141
        _fsZeitlinie.Y2 = y; // 8.8.6-osm.141
        _fsZeitlinie.Visibility = imPlan ? Visibility.Visible : Visibility.Collapsed; // 8.8.6-osm.141
        _fsZeitText.Text = jetzt.ToString("HH:mm:ss"); // 8.8.6-osm.141
        Canvas.SetLeft(_fsZeitText, 2); // 8.8.6-osm.141
        Canvas.SetTop(_fsZeitText, y - 16); // 8.8.6-osm.141
        _fsZeitText.Visibility = _fsZeitlinie.Visibility; // 8.8.6-osm.141
      }

      // Zuglinie // 8.8.6-osm.141
      if (E.FsZuglinie.Sichtbar && _fsStationen != null) // 8.8.6-osm.141
      {
        if (_fsZuglinie == null) // 8.8.6-osm.141
        {
          _fsZuglinie = new Polyline { IsHitTestVisible = false, StrokeLineJoin = PenLineJoin.Round }; // 8.8.6-osm.141
          Gestalte(_fsZuglinie, E.FsZuglinie, Colors.DeepPink); // 8.8.6-osm.141
          Panel.SetZIndex(_fsZuglinie, 15); // 8.8.6-osm.141
          PlanCanvas.Children.Add(_fsZuglinie); // 8.8.6-osm.141
          _fsSZeichnen = double.NaN; // 8.8.6-osm.142
          _fsAnkerZeichnen = new FsAnker(); // 8.8.6-osm.169
          foreach (var p in _fsPunkte) // alle bisher aufgezeichneten Punkte // 8.8.6-osm.141
            //FsPunktHinzu(p.Zeit, p.Strecke); // 8.8.6-osm.141 // 8.8.6-osm.142
            //FsPunktHinzu(p.Zeit, p.Km); // 8.8.6-osm.142 // 8.8.6-osm.169
            FsPunktHinzu(p.Zeit, p.Km, p.Weg); // 8.8.6-osm.169
        }
        //else if (!double.IsNaN(s)) // 8.8.6-osm.141 // 8.8.6-osm.142
        //  FsPunktHinzu(jetzt, s); // 8.8.6-osm.141 // 8.8.6-osm.142
        else if (!double.IsNaN(neuerKm)) // 8.8.6-osm.142
          //FsPunktHinzu(jetzt, neuerKm); // 8.8.6-osm.142 // 8.8.6-osm.169
          FsPunktHinzu(jetzt, neuerKm, weg); // 8.8.6-osm.169
      }

      // Plan laeuft mit // 8.8.6-osm.141
      if (E.FahrtenschreiberMitlaufen && imPlan && Scroll != null && Scroll.ViewportHeight > 0) // 8.8.6-osm.141
      {
        if (y < Scroll.VerticalOffset || y > Scroll.VerticalOffset + Scroll.ViewportHeight - 20) // 8.8.6-osm.141
          Scroll.ScrollToVerticalOffset(Math.Max(0, y - Scroll.ViewportHeight / 3)); // 8.8.6-osm.141
        double x = XAusStrecke(s); // 8.8.6-osm.141
        if (!double.IsNaN(x) && (x < Scroll.HorizontalOffset || x > Scroll.HorizontalOffset + Scroll.ViewportWidth - 20)) // 8.8.6-osm.141
          Scroll.ScrollToHorizontalOffset(Math.Max(0, x - Scroll.ViewportWidth / 2)); // 8.8.6-osm.141
      }
    }

    private void FsAufzeichnungNeu() // 8.8.6-osm.142
    {
      _fsPunkte.Clear(); // 8.8.6-osm.142
      _fsSZug = double.NaN; // 8.8.6-osm.142
      _fsSPlan = double.NaN; // 8.8.6-osm.142
      _fsSZeichnen = double.NaN; // 8.8.6-osm.142
      _fsAnkerPlan = new FsAnker(); // wieder an der Start-Betriebsstelle beginnen // 8.8.6-osm.169
      _fsAnkerZeichnen = new FsAnker(); // 8.8.6-osm.169
      _fsAnkerZug = new FsAnker(); // 8.8.6-osm.169
      if (_fsZuglinie != null) _fsZuglinie.Points.Clear(); // 8.8.6-osm.142
    }

    //private void FsPunktHinzu(DateTime zeit, double s) // 8.8.6-osm.141 // 8.8.6-osm.142
    //private void FsPunktHinzu(DateTime zeit, double km) // 8.8.6-osm.142 // 8.8.6-osm.169
    private void FsPunktHinzu(DateTime zeit, double km, double weg) // 8.8.6-osm.169
    {
      //double s = StreckeAusKm(_fsProfil, km, _fsSZeichnen); // 8.8.6-osm.142 // 8.8.6-osm.169
      //double s = FsZuordnen(_fsProfil, km, weg, ref _fsAnkerZeichnen, GefahrenerZug(), () => StreckeAusKm(_fsProfil, km, _fsSZeichnen)); // 8.8.6-osm.169 // 8.8.6-osm.174
      Zug gz = GefahrenerZug(); // 8.8.6-osm.174
      double s = FsZuordnen(_fsProfil, km, weg, ref _fsAnkerZeichnen, gz, () => StreckeAusKm(_fsProfil, km, _fsSZeichnen), eigenesProfil: IstGleicherZug(gz, SelectedZug)); // 8.8.6-osm.174
      if (!double.IsNaN(s)) _fsSZeichnen = s; // 8.8.6-osm.142
      double x = XAusStrecke(s); // 8.8.6-osm.141
      if (double.IsNaN(x) || zeit < _displayStartTime || zeit > _displayEndTime) // 8.8.6-osm.141
        return; // 8.8.6-osm.141
      _fsZuglinie.Points.Add(new Point(x, TopOffset + TimeToY(zeit - _displayStartTime))); // 8.8.6-osm.141
    }
  }
}
