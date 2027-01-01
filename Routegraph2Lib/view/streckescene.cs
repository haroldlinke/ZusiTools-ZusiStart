// streckescene.cs - Version: 8.8.7-osm.238 (2027-01-01) - SetzeWeichennummern() fuer den Fahrstrassen-Finder
// streckescene.cs - Version: 8.8.7-osm.196 (2026-12-26) - SetzeFinderWege(): gesperrte Verbindungen des Fahrstrassen-Finders
// streckescene.cs - Version: 8.8.7-osm.195 (2026-12-26) - SetzeFinderMarken(): farbige Kreise fuer den Fahrstrassen-Finder
// streckescene.cs - Version: 8.8.6-osm.110 (2026-12-08) - Routegraph2Lib: Zugriffe auf ZusiStart ueber RoutegraphHost/RoutegraphDaten
// streckescene.cs
// Version: 8.8.4-osm.78 (2026-11-30) - Betriebsstellen-Beschriftungen gemerkt, FaerbeBetriebsstellen() faerbt die des ausgewaehlten Zuges rot
// Version: 8.8.4-osm.74 (2026-11-30) - Gleissegmente je Modul und Stift in einem GleisSammelItem zusammengefasst (wenige statt zehntausender WPF-Elemente)
// Version: 8.8.4-osm.70 (2026-11-28) - PixelBreitenPfad/PixelKreis von Shape statt vom versiegelten Path abgeleitet
// Version: 8.8.4-osm.69 (2026-11-28) - Fahrstrassen: Hervorhebung des Pfads, Detail-Marker, Begrenzungsrechteck (routegraph2 0.1.22)
// Version: 8.8.4-osm.68 (2026-11-28) - ohneKeineGleisfunktion: Elemente ohne Gleisfunktion (z.B. Strassen) nicht zeichnen
// Version: 8.8.4-osm.67 (2026-11-28) - Bahnsteige (zeigeBahnsteige) und Modulgrenzen fuer das Kontextmenue "Nachbarmodul laden" (routegraph2 0.1.22)
// Version: 8.8.4-osm.65 (2026-11-28) - Datenmodell Routegraph2.Modell (ZusiKlassenlib2) statt ZusiBfpl.dll
// Version: 8.8.4-osm.51 (2026-11-27) - UtmNachSzene(): UTM-Koordinate (km, Zone) in Szenenkoordinaten umrechnen (Fahrplanwechsel)
// Version: 8.8.4-osm.49 (2026-11-27) - IsStationName: "Bü" und "Üs" nur noch als ganzes Wort (Büchen, Bückeburg, Bünde sind wieder Bahnhöfe)
// Version: 8.8.4-osm.48 (2026-11-27) - IsStationName: "Bue ..." und "Posten ..." sind keine Bahnhoefe; "Bft" wieder entfernt (es gibt Bahnhoefe, die nur als "Bft Name" eingetragen sind)
// Version: 8.8.4-osm.47 (2026-11-27) - IsStationName: auch "ETCS..." (z.B. ETCS-Bk) und "Bft..." sind keine Bahnhoefe
// Version: 8.8.4-osm.39 (2026-11-27) - IsStationName public (Suchformular: nur Bahnhoefe in den Auswahllisten)
// Version: 8.8.4-osm.19 (2026-11-25) - Rand um die Strecken proportional (5 %, mind. 200 m) und auf allen Seiten gleich
// Version: 8.8.4-osm.17 (2026-11-25) - Parameter strichbreite und standardFarbe (einstellbare Linien)
// Version: 8.8.4-osm.14 (2026-11-25) - Parameter nurBahnhoefe (nur Betriebsstellen anzeigen, die Bahnhoefe sind)
// Version: 8.8.4-osm.13 (2026-11-25) - Parameter istZusiNetz (Kontextmenue der Betriebsstellen)
// Version: 8.8.4-osm.8 (2026-11-24) - Property Zugmarker (fuer wiederverwendete Szenen)
// Version: 8.8.4-osm.5 (2026-11-24) - Signale/Aufgleispunkte abschaltbar (zeigeSignale), wichtig fuer das grosse ZUSI-Netz
using System;
using System.Collections.Generic;
using System.Linq; // 8.8.4-osm.67
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
//using ZusiCLIProject.FileLibrary.Zusi3; // 8.8.4-osm.65
using ZusiCLIProject.Routegraph2.Modell; // 8.8.4-osm.65
using ZusiCLIProject.Routegraph2;
//using ZusiStart.Data; // 8.8.6-osm.110
using Colors = System.Windows.Media.Colors;

namespace ZusiCLIProject.Routegraph2
{
  public class StreckeScene : System.Windows.Controls.Canvas
  {

    private enum SignalTyp
    {
      Unbestimmt = 0,
      Tafel = 1,
      Weiche = 2,
      Gleissperre = 3,
      Bahnuebergang = 4,
      Rangiersignal = 5,
      Vorsignal = 6,
      Einfahrsignal = 7,
      Zwischensignal = 8,
      Ausfahrsignal = 9,
      Blocksignal = 10,
      Deckungssignal = 11,
      LZB_Block = 12,
      Hilfshauptsignal = 13,
      Sonstiges = 14,
    };
    private enum ReferenzpunktTyp
    {
      Aufgleispunkt = 0,
      Modulgrenze = 1,
      Register = 2,
      Weiche = 3,
      Signal = 4,
      Aufloesepunkt = 5,
      Signalhaltfall = 6
    };
    private static Location KonvertiereUtmZone(Location input, Strecke.UTM src, Strecke.UTM dest)
    {
      var destZone = dest.Zone;

      UTM.UtmToLatLon(
        input.X + 1000.0 * src.WE,
        input.Y + 1000.0 * src.NS,
        src.Zone,
        /*southhemi=*/0,
        out double lat,
        out double lon);

      UTM.LatLonToUtm(
        lat,
        lon,
        destZone,
        out double easting,
        out double northing);


      return new Location()
      {
        X = (float)(easting - 1000 * dest.WE),
        Y = (float)(northing - 1000 * dest.NS),
        Z = input.Z
      };
    }

    //#pragma warning disable CA1307
    //---------------------------------------------------------------------
    // 8.8.4-osm.48 true, wenn s mit dem Wort beginnt und danach kein Buchstabe folgt ("bue 12", "bue-3", aber nicht "buer")
    private static bool BeginntMitWort(string s, string wort)
    {
      return s.StartsWith(wort) && (s.Length == wort.Length || !char.IsLetter(s[wort.Length]));
    }

    //private static bool IsStationName(string name) // 8.8.4-osm.39
    public static bool IsStationName(string name) // 8.8.4-osm.39: public, wird auch vom Suchformular benutzt
    {
      if (!string.IsNullOrEmpty(name))
      {
        string s = name.ToLower();
        if (s.StartsWith("- zbf") ||
            s.StartsWith("- zf") ||
            s.StartsWith("- kein ") ||
            s.StartsWith("bk") ||
            s.StartsWith("sbk") ||
            s.StartsWith("va") ||
            s.StartsWith("ve") ||
            s.StartsWith("abzw") ||
            s.StartsWith("esig") ||
            s.StartsWith("asig") ||
            s.StartsWith("avsig") ||
            s.StartsWith("bksig") ||
            s.StartsWith("zsig") ||
            s.StartsWith("zvsig") ||
            //s.StartsWith("bü") || // 8.8.4-osm.49
            BeginntMitWort(s, "bü") ||    // 8.8.4-osm.49 z.B. "Bü 12", aber nicht "Büchen"
            //s.StartsWith("üs") || // 8.8.4-osm.49
            BeginntMitWort(s, "üs") ||    // 8.8.4-osm.49 z.B. "Üs 3", aber nicht "Üsenberg"
            s.StartsWith("lzb") ||
            s.StartsWith("- eingl") ||
            s.StartsWith("betriebs") ||
            s.StartsWith("strende") ||
            s.StartsWith("streckenende") ||
            s.StartsWith("ende") ||
            s.StartsWith("ri.") ||
            s.StartsWith("von ") ||
            s.StartsWith("nach ") ||
            s.StartsWith("sv") ||
            s.StartsWith("etcs") ||  // 8.8.4-osm.47 z.B. "ETCS-Bk 33358"
            //s.StartsWith("bft") ||   // 8.8.4-osm.47 z.B. "Bft Damst Pbf"  // 8.8.4-osm.48 entfernt: es gibt Bahnhoefe, die nur als "Bft Name" eingetragen sind
            BeginntMitWort(s, "bue") ||    // 8.8.4-osm.48 z.B. "Bue 12", aber nicht "Buer"
            BeginntMitWort(s, "posten") || // 8.8.4-osm.48 z.B. "Posten 7"
            s.StartsWith("aufgl"))
        {
          return false;
        }

        return true;
      }

      return false;
    }

    public StreckeScene(Streckennetz streckennetz, Visualisierung? visualisierung, bool zeigeBetriebsstellen, bool zeigeEtcsFunkmasten, bool zeigeSignale = true, bool istZusiNetz = false, bool nurBahnhoefe = false, double strichbreite = 1.0, Color? standardFarbe = null, bool zeigeBahnsteige = false, bool ohneKeineGleisfunktion = false) // 8.8.4-osm.68 ohneKeineGleisfunktion // 8.8.4-osm.5: zeigeSignale, 8.8.4-osm.13: istZusiNetz, 8.8.4-osm.14: nurBahnhoefe, 8.8.4-osm.17: strichbreite, standardFarbe
    {
      // 8.8.4-osm.17: ein gemeinsamer, eingefrorener Pinsel fuer alle Segmente
      SolidColorBrush? standardFarbePinsel = null;
      if (standardFarbe != null)
      {
        standardFarbePinsel = new SolidColorBrush(standardFarbe.Value);
        standardFarbePinsel.Freeze();
      }

      int anzahlSegmente = 0;
      int anzahlStreckenelemente = 0;

      // Berechne Bounding-Rect der Szene aus den Koordinaten der Streckenelemente (plus etwas konstantem Puffer)
      // Das genuegt als Annaeherung und spart das aufwaendige, detaillierte Berechnen des Bounding-Rects durch Qt.
      float minX = float.MaxValue;
      float minY = float.MaxValue;
      float maxX = float.MinValue;
      float maxY = float.MinValue;

      // Transformiere Strecken in einheitliche UTM-Zone.
      int anzahlStreckenMitUtmPunkt = 0;
      foreach (var it in streckennetz)
      {
        var strecke = it.Value;
        if (strecke.UTMPoint.Zone == 0)
          continue;

        ++anzahlStreckenMitUtmPunkt;
        if (m_utmRefPunkt.Zone == 0)
        {
          m_utmRefPunkt.Zone = strecke.UTMPoint.Zone;
        }
        else if (strecke.UTMPoint.Zone != m_utmRefPunkt.Zone)
        {
          System.Diagnostics.Debug.WriteLine("Transformiere Strecke von Zone " + strecke.UTMPoint.Zone + " nach " + m_utmRefPunkt.Zone + " (" + it.Key + ")");

          var utmRefPunktKonvertiert = KonvertiereUtmZone(new Location() { X = 0, Y = 0, Z = 0 }, strecke.UTMPoint, m_utmRefPunkt);
          var utmNeu = new Strecke.UTM()
          {
            WE = (int)(utmRefPunktKonvertiert.X / 1000),
            NS = (int)(utmRefPunktKonvertiert.Y / 1000),
            Zone = m_utmRefPunkt.Zone
          };

          foreach (var streckenelement in strecke.Streckenelemente)
          {
            streckenelement.BlueLocation = KonvertiereUtmZone(streckenelement.BlueLocation, strecke.UTMPoint, utmNeu);
            streckenelement.GreenLocation = KonvertiereUtmZone(streckenelement.GreenLocation, strecke.UTMPoint, utmNeu);
          }
          //foreach(var funkmasten in strecke.ETCSFunkmasten)
          //{
          //    funkmasten.Location = KonvertiereUtmZone(funkmasten.Location, strecke.UTMPoint, utmNeu);


          strecke.UTMPoint = utmNeu;
        }
      }


      // Berechne UTM-Referenzpunkt als Mittelwert der Strecken-Referenzpunkte
      double utmRefWe = 0.0;
      double utmRefNs = 0.0;

      var anzahlStrecken = streckennetz.Count;  // TODO .size()
      foreach (var it in streckennetz)
      {
        Strecke strecke = it.Value;
        //if (strecke.UTMPoint != null) {
        utmRefWe += strecke.UTMPoint.WE / (double)anzahlStreckenMitUtmPunkt;
        utmRefNs += strecke.UTMPoint.NS / (double)anzahlStreckenMitUtmPunkt;
        //}
      }
      m_utmRefPunkt.WE = (int)utmRefWe;
      m_utmRefPunkt.NS = (int)utmRefNs;

      // 8.8.4-osm.67: Bahnsteige zuerst einfuegen, damit sie unter den Gleisen liegen
      if (zeigeBahnsteige)
      {
        var bahnsteige = Bahnsteige.Erzeuge(streckennetz, st => st == null ? new Vector(0, 0) :
          new Vector(1000.0 * (st.UTMPoint.WE - m_utmRefPunkt.WE), 1000.0 * (st.UTMPoint.NS - m_utmRefPunkt.NS)));
        foreach (var form in bahnsteige)
          AddChild(form, null);
        AnzahlBahnsteigFormen = bahnsteige.Count;
      }

      Segmentierer segmentierer = (visualisierung == null) ? new NullSegmentierer() : visualisierung.Segmentierer;
      // 8.8.4-osm.68: Elemente ohne Gleisfunktion weglassen - dazu die Segmente an der Grenze Gleis/kein Gleis trennen
      if (ohneKeineGleisfunktion)
        segmentierer = new GleisfunktionSegmentierer(visualisierung?.Segmentierer);
      //var richtungen_zusi2 = { StreckenelementRichtung::Norm };
      //var richtungen_zusi3 = { StreckenelementRichtung::Norm, StreckenelementRichtung::Gegen };

      var dpi = VisualTreeHelper.GetDpi(this);

      // 8.8.4-osm.74: Gleise werden gesammelt und am Ende an dieser Stelle (ueber den Bahnsteigen, unter allem anderen) eingefuegt
      int gleisEinfuegeIndex = this.Children.Count;
      var gleisSammler = new List<GleisSammelItem>();

      foreach (var it in streckennetz)
      {
        Strecke strecke = it.Value;
        Strecke.UTM strecke_utm = strecke.UTMPoint;
        var utm_dx = 1000 * (strecke_utm.WE - m_utmRefPunkt.WE);
        var utm_dy = 1000 * (strecke_utm.NS - m_utmRefPunkt.NS);

        // Die Betriebsstellen werden pro Streckenmodul beschriftet, da manche Betriebsstellennamen
        // (z.B. Sbk-Bezeichnungen) in mehreren Modulen vorkommen und dann falsch platziert wuerden.
        Dictionary<string, System.Windows.Rect> betriebsstellenKoordinaten = new();

        bool istZusi2 = false;
        //var richtungen = istZusi2 ? richtungen_zusi2 : richtungen_zusi3;
        float offset = (segmentierer.BeideRichtungen || istZusi2) ? 0.49f : 0.0f;
        var gleiseDiesesModuls = new Dictionary<string, GleisSammelItem>(); // 8.8.4-osm.74: je Stift ein Sammelobjekt

        foreach (var streckenelement in strecke.Streckenelemente)
        {
          // 8.8.4-osm.67: Modulgrenzen merken (Endpunkt mit Nachfolger in einem anderen Modul)
          if (streckenelement.NachNormModul != null)
            foreach (var n in streckenelement.NachNormModul)
              m_modulgrenzen.Add(new Modulgrenze(new Point(streckenelement.BlueLocation.X + utm_dx, streckenelement.BlueLocation.Y + utm_dy), n.Datei));
          if (streckenelement.NachGegenModul != null)
            foreach (var n in streckenelement.NachGegenModul)
              m_modulgrenzen.Add(new Modulgrenze(new Point(streckenelement.GreenLocation.X + utm_dx, streckenelement.GreenLocation.Y + utm_dy), n.Datei));

          minX = Math.Min(minX, streckenelement.GreenLocation.X + utm_dx);
          minX = Math.Min(minX, streckenelement.BlueLocation.X + utm_dx);
          maxX = Math.Max(maxX, streckenelement.GreenLocation.X + utm_dx);
          maxX = Math.Max(maxX, streckenelement.BlueLocation.X + utm_dx);
          minY = Math.Min(minY, streckenelement.GreenLocation.Y + utm_dy);
          minY = Math.Min(minY, streckenelement.BlueLocation.Y + utm_dy);
          maxY = Math.Max(maxY, streckenelement.GreenLocation.Y + utm_dy);
          maxY = Math.Max(maxY, streckenelement.BlueLocation.Y + utm_dy);

          minUtmX = Math.Min(minUtmX,minX - utm_dx);
          minUtmY = Math.Min(minUtmY, minY - utm_dy);
          maxUtmX = Math.Max(maxUtmX, maxX - utm_dx);
          maxUtmY = Math.Max(maxUtmY, maxY - utm_dy);

          RoutegraphDaten.Instance.utm_dx = utm_dx; // 8.8.6-osm.110
          RoutegraphDaten.Instance.utm_dy = utm_dy; // 8.8.6-osm.110

          anzahlStreckenelemente++;
          foreach (var elementRichtung in new Strecke.ElementInfo[] { streckenelement.GreenDirectionInfo, streckenelement.BlueDirectionInfo})
          {
            // Streckenelement-Segmente
            if (segmentierer.IstSegmentStart(elementRichtung)
                && !(ohneKeineGleisfunktion && streckenelement.HasFunktion(Strecke.Element.Elementfunktion.KeineGleisfunktion))) // 8.8.4-osm.68
            {
              var item = new StreckensegmentItem(elementRichtung, segmentierer, offset);
              var startNr = streckenelement.Nummer;
              var endeNr = item.Ende.ParentBuffer.Nummer;

              // Fuer Zusi-3-Strecken wird jedes Segment doppelt gefunden (einmal von jedem Ende).
              // Manche Visualisierungen sind nicht richtungsspezifisch und brauchen daher nur eines davon.
              // Behalte nur die Segmente, deren Endelement eine groessere Nummer hat als das Startelement.
              // (Fuer 1-Element-Segmente behalte dasjenige, das in Normrichtung beginnt).
              if (istZusi2 || segmentierer.BeideRichtungen || endeNr > startNr ||
                      (endeNr == startNr && elementRichtung == elementRichtung.ParentBuffer.GreenDirectionInfo))
              {
                // Zusi 3: x = Ost, y = Nord
                visualisierung?.SetzeDarstellung(item);
                // 8.8.4-osm.17: einstellbare Linienfarbe (nur ohne Visualisierung uebergeben) ersetzt das Standard-Schwarz;
                // Hellgrau fuer "keine Gleisfunktion" bleibt erhalten
                if (standardFarbePinsel != null && (item.Stroke == null || (item.Stroke is SolidColorBrush scb && scb.Color == Colors.Black)))
                  item.Stroke = standardFarbePinsel;
                if (strichbreite != 1.0) // 8.8.4-osm.17: einstellbare Strichbreite (Bildschirmpixel)
                {
                  item.Breite = strichbreite;
                  item.MinBreite = strichbreite;
                }
                //item.MoveBy(utm_dx, utm_dy); // 8.8.4-osm.74
                //AddChild(item, strecke);     // 8.8.4-osm.74
                if (item.Stroke != null)       // 8.8.4-osm.74: ohne Stift wurde auch bisher nichts gezeichnet
                {
                  string schluessel = item.StiftSchluessel;
                  if (!gleiseDiesesModuls.TryGetValue(schluessel, out var sammler))
                  {
                    sammler = new GleisSammelItem(item);
                    gleiseDiesesModuls.Add(schluessel, sammler);
                    gleisSammler.Add(sammler);
                  }
                  sammler.Fuege(item, utm_dx, utm_dy);
                }
                anzahlSegmente++;
              }
            }

            // Signale
            foreach (var signal in elementRichtung.Signale)
            {
              if (!string.IsNullOrEmpty(signal.Signalname) &&
                      (istZusi2 || (true
                      && (SignalTyp)(signal.SignalTyp) != SignalTyp.Weiche
                      && (SignalTyp)(signal.SignalTyp) != SignalTyp.Unbestimmt
                      && (SignalTyp)(signal.SignalTyp) != SignalTyp.Sonstiges
                      && (SignalTyp)(signal.SignalTyp) != SignalTyp.Bahnuebergang)))
              {
                var vecBlue = elementRichtung.ParentBuffer.BlueLocation.Subtract(elementRichtung.ParentBuffer.GreenLocation);
                float vecNeedReversed = (elementRichtung.ParentBuffer.BlueDirectionInfo == elementRichtung ? 1 : -1);
                System.Windows.Point vec = new(vecNeedReversed * vecBlue.X, vecNeedReversed * vecBlue.Y);
                double phi = Math.Atan2(-vec.Y, vec.X);
                System.Windows.Media.Color farbe = Colors.Red;
                switch ((SignalTyp)(signal.SignalTyp))
                {
                  case SignalTyp.Vorsignal:
                    farbe = Colors.DarkGreen;
                    break;
                  case SignalTyp.Gleissperre:
                  case SignalTyp.Rangiersignal:
                    farbe = Colors.Blue;
                    break;
                  default:
                    break;
                }

                Location posL = elementRichtung.ParentBuffer.BlueDirectionInfo == elementRichtung ? elementRichtung.ParentBuffer.BlueLocation : elementRichtung.ParentBuffer.GreenLocation; // 8.8.4-osm.5: nach oben verschoben
                System.Windows.Point pos = new(posL.X, posL.Y); // 8.8.4-osm.5: nach oben verschoben
                if (zeigeSignale) // 8.8.4-osm.5: Dreieck + Label nur bei Bedarf (je Signal mehrere WPF-Elemente)
                {
                  var si = new DreieckItem(phi, signal.Signalname, farbe);
                  string tooltip = signal.NameBetriebsstelle + " " + signal.Signalname;
                  if (!string.IsNullOrEmpty(signal.Stellwerk))
                  {
                    tooltip += "\n[" + signal.Stellwerk + "]";
                  }
                  si.ToolTip = tooltip;
                  //Location posL = ... // 8.8.4-osm.5: nach oben verschoben
                  //System.Windows.Point pos = new(posL.X, posL.Y); // 8.8.4-osm.5: nach oben verschoben
                  si.MoveBy(pos.X, pos.Y); //si->setPos(pos);
                  si.MoveBy(utm_dx, utm_dy);
                  AddChild(si, strecke);
                  AddChild(si.Label, strecke);
                } // 8.8.4-osm.5

                bool zeige_station = false;

                if (RoutegraphDaten.betriebstelle_in_rot && IsStationName(signal.NameBetriebsstelle)) // 8.8.6-osm.110
                  zeige_station = true;

                if ((zeigeBetriebsstellen && ((SignalTyp)(signal.SignalTyp) != SignalTyp.Vorsignal) && !string.IsNullOrEmpty(signal.NameBetriebsstelle))|| zeige_station )
                {
                  if (!betriebsstellenKoordinaten.TryGetValue(signal.NameBetriebsstelle, out var r))
                  {
                    betriebsstellenKoordinaten.Add(signal.NameBetriebsstelle, new System.Windows.Rect(pos, pos));
                  }
                  else
                  {
                    r.Union(pos);
                    betriebsstellenKoordinaten[signal.NameBetriebsstelle] = r;
                  }
                }
              }
            } //signal
          } //elementRichtung
        } //streckenelement

        foreach (var refpunkt in strecke.Referenzen)
        {
          if (refpunkt.Destination == null) continue;

          if (zeigeSignale && (ReferenzpunktTyp)(refpunkt.Typ) == ReferenzpunktTyp.Aufgleispunkt) // 8.8.4-osm.5: zeigeSignale
          {
            var elementRichtung = refpunkt.Destination;
            var vecBlue = elementRichtung.ParentBuffer.BlueLocation.Subtract(elementRichtung.ParentBuffer.GreenLocation);
            float vecNeedReversed = (elementRichtung.ParentBuffer.BlueDirectionInfo == elementRichtung ? 1 : -1);
            System.Windows.Point vec = new(vecNeedReversed * vecBlue.X, vecNeedReversed * vecBlue.Y);
            double phi = Math.Atan2(-vec.Y, vec.X);

            Location posL = elementRichtung.ParentBuffer.BlueDirectionInfo == elementRichtung ? elementRichtung.ParentBuffer.BlueLocation : elementRichtung.ParentBuffer.GreenLocation;
            System.Windows.Point pos = new(posL.X, posL.Y);

            var si = new DreieckItem(phi, refpunkt.Info, Colors.Magenta);
            si.MoveBy(pos.X, pos.Y); //si.setPos(pos);
            si.MoveBy(utm_dx, utm_dy);
            AddChild(si, strecke);
            AddChild(si.Label, strecke);
          }
        } //refpunkt

        if (zeigeEtcsFunkmasten)
        {
          Brush brush = new SolidColorBrush(Colors.Blue);
          //foreach (var funkmasten in strecke.ETCSFunkmasten)
          //{
          //  CircleItem ellipse = new CircleItem(funkmasten.Senderadius);
          //  var location = new TranslateTransform(utm_dx + funkmasten.Location.X, utm_dy + funkmasten.Location.Y);
          //  ellipse.RenderTransform = location;
          //  ellipse.Stroke = brush;
          //  AddChild(ellipse, strecke);
          //} //funkmasten
        } //zeigeEtcsFunkmasten

        foreach (var p in betriebsstellenKoordinaten)
        {
          string betriebsstelle = p.Key;
          if (nurBahnhoefe && !IsStationName(betriebsstelle)) // 8.8.4-osm.14: Abzw, Bk, Sbk, Signale usw. ausblenden
            continue;
          Rect r = p.Value;
          System.Windows.Point c = r.Location + (((Vector)r.Size) / 2.0);

#if false
                    auto ri = this->addRect(p.second);
                    ri->moveBy(1000 * (strecke->utmPunkt.UTM_WE - this->m_utmRefPunkt.UTM_WE), 1000 * (strecke->utmPunkt.UTM_NS - this->m_utmRefPunkt.UTM_NS));
#endif


          bool show_contextmenu = IsStationName(betriebsstelle);
          var ti = new Label(betriebsstelle, dpi, show_contextmenu, istZusiNetz); // 8.8.4-osm.13: istZusiNetz
          ti.TextAlignment = System.Windows.TextAlignment.Center;
          ti.VerticalAlignment = VerticalAlignment.Center;
          ti.Pos = c;
          ti.MoveBy(utm_dx, utm_dy);
          //ti.Farbe = Colors.Black;
          AddChild(ti, strecke);
          m_betriebsstellenLabels.Add(ti); // 8.8.4-osm.78
        } //betriebsstellenKoordinaten
      }
      // 8.8.4-osm.74: gesammelte Gleise einfuegen
      foreach (var sammler in gleisSammler)
      {
        sammler.Abschliessen();
        this.Children.Insert(gleisEinfuegeIndex++, sammler);
        IgnoreTransformations.Add(sammler);
      }
      AnzahlGleisSegmente = anzahlSegmente;
      AnzahlGleisObjekte = gleisSammler.Count;

      string trackingItemName = "Zug";
      //Rect r = p.Value;
      System.Windows.Point c2 = new Point(0, 0); // r.Location + (((Vector)r.Size) / 2.0);

#if false
                    auto ri = this->addRect(p.second);
                    ri->moveBy(1000 * (strecke->utmPunkt.UTM_WE - this->m_utmRefPunkt.UTM_WE), 1000 * (strecke->utmPunkt.UTM_NS - this->m_utmRefPunkt.UTM_NS));
#endif
      if (streckennetz.Count > 0)
      {
        int radius = 15;
        RoutegraphDaten.Instance.rg_trackingItem = new TrackingItem(trackingItemName, radius, m_utmRefPunkt, dpi); // 8.8.6-osm.110
        RoutegraphDaten.Instance.rg_trackingItem.Pos = c2; // 8.8.6-osm.110
        RoutegraphDaten.Instance.rg_trackingItem.MoveBy(0, 0); // 8.8.6-osm.110
        //DataManager.Instance.rg_trackingItem.Farbe = Colors.Black;
        AddChild(RoutegraphDaten.Instance.rg_trackingItem, null); // 8.8.6-osm.110
        Zugmarker = RoutegraphDaten.Instance.rg_trackingItem; // 8.8.4-osm.8 // 8.8.6-osm.110
      }

      // TODO: Kreise ohne jegliche Weichen werden nicht als Segmente erkannt.

      System.Diagnostics.Debug.WriteLine("{0} Segmente für {1} Streckenelemente", anzahlSegmente, anzahlStreckenelemente);

      if (minX == float.MaxValue)
        minX = 0;
      if (minY == float.MaxValue)
        minY = 0;
      if (maxX == float.MinValue)
        maxX = 0;
      if (maxY == float.MinValue)
        maxY = 0;
      //int framesize = 20; // 8.8.4-osm.19: bei grossen Netzen unsichtbar klein
      // 8.8.4-osm.19: Rand proportional zur Ausdehnung, damit erkennbar ist, wo die Strecken enden
      double ausdehnung = Math.Max(Math.Abs(maxX - minX), Math.Abs(maxY - minY));
      double framesize = Math.Max(200.0, 0.05 * ausdehnung);
      var grpTransf = new TransformGroup();
      grpTransf.Children.Add(new ScaleTransform(1, -1));
      //grpTransf.Children.Add(new TranslateTransform(-(Math.Min(minX, maxX) - 10), Math.Max(minY, maxY) + 10)); // 8.8.4-osm.19: Versatz passte nicht zu framesize
      grpTransf.Children.Add(new TranslateTransform(-(Math.Min(minX, maxX) - framesize), Math.Max(minY, maxY) + framesize)); // 8.8.4-osm.19
      this.RenderTransform = grpTransf;
      this.Width = -Math.Min(minX, maxX) + Math.Max(minX, maxX) + 2*framesize;
      this.Height = -Math.Min(minY, maxY) + Math.Max(minY, maxY) + 2* framesize;
      DisplaArea = new Rect(new System.Windows.Point(Math.Min(minX, maxX) - framesize, Math.Min(minY, maxY) - framesize),
                                 new System.Windows.Point(Math.Max(minX, maxX) + framesize, Math.Max(minY, maxY) + framesize));
      minCanvasX = DisplaArea.BottomLeft.X;
      minCanvasY = DisplaArea.BottomLeft.Y;
      maxCanvasX = DisplaArea.TopRight.X;
      maxCanvasY = DisplaArea.TopRight.Y;

      minCanvasX = 0;
      minCanvasY = 0;
      maxCanvasX = this.ActualWidth;
      maxCanvasY = this.ActualHeight;

      //DataManager.Instance.m_streckeScene = this;

      //DataManager.Instance.utmBounds = new UtmBounds(this.minUtmX, this.minUtmY, this.maxUtmX, this.maxUtmY);
      //DataManager.Instance.canvasBounds = new CanvasBounds(this.minCanvasX, this.minCanvasY, this.maxCanvasX, this.maxCanvasY);
    }

    public double minUtmX = 0;
    public double minUtmY = 0;
    public double maxUtmX = 0;
    public double maxUtmY = 0;
    public double minCanvasX = 0;
    public double minCanvasY = 0;
    public double maxCanvasX = 0;
    public double maxCanvasY = 0;

    public Rect DisplaArea { get; private set; }

    // 8.8.4-osm.78: Beschriftungen der Betriebsstellen (fuer die rote Kennzeichnung des ausgewaehlten Zuges)
    private readonly List<Label> m_betriebsstellenLabels = new();

    /// <summary>8.8.4-osm.78: Betriebsstellen des ausgewaehlten Zuges rot, alle anderen schwarz; liefert die Anzahl roter Beschriftungen.</summary>
    public int FaerbeBetriebsstellen(IEnumerable<string> namen)
    {
      var menge = new HashSet<string>(namen, StringComparer.OrdinalIgnoreCase);
      int rot = 0;
      foreach (var l in m_betriebsstellenLabels)
      {
        l.SetzeFahrplanFarbe(menge);
        if (RoutegraphDaten.betriebstelle_in_rot && menge.Contains(l.Text)) // 8.8.6-osm.110
          rot++;
      }
      return rot;
    }

    /// <summary>8.8.4-osm.74: Anzahl der Gleissegmente und der WPF-Objekte, in denen sie gezeichnet werden (Log).</summary>
    public int AnzahlGleisSegmente { get; private set; }
    public int AnzahlGleisObjekte { get; private set; }

    /// <summary>8.8.4-osm.67: Anzahl der gezeichneten Bahnsteigflaechen und -dreiecke (Log).</summary>
    public int AnzahlBahnsteigFormen { get; private set; }

    /// <summary>8.8.4-osm.67: Modulgrenze in Szenenkoordinaten und das dort anschliessende Nachbarmodul (Zusi-Pfad).</summary>
    public record Modulgrenze(Point SzenePunkt, string NachbarModul);
    private readonly List<Modulgrenze> m_modulgrenzen = new();

    /// <summary>8.8.4-osm.67: Modulgrenzen in einem Quadrat mit halber Kantenlaenge radius um den Szenenpunkt.</summary>
    public List<Modulgrenze> ModulgrenzenInUmgebung(Point szenePunkt, double radius)
    {
      return m_modulgrenzen.Where(m => Math.Abs(m.SzenePunkt.X - szenePunkt.X) <= radius && Math.Abs(m.SzenePunkt.Y - szenePunkt.Y) <= radius).ToList();
    }

    /// <summary>8.8.4-osm.8: Fadenkreuz dieser Szene; bei Wiederverwendung wieder in DataManager eintragen.</summary>
    public TrackingItem? Zugmarker { get; private set; }

    public List<IIgnoreTransformation> IgnoreTransformations { get; private set; } = new();
    private Dictionary<Strecke, Canvas> m_subareas = new();
    public void AddChild(UIElement? element, Strecke strecke)
    {
      if (element == null)
        return;
      /*if (!m_subareas.TryGetValue(strecke, out Canvas canvas))
      {
          canvas = new Canvas();
          this.Children.Add(canvas);
      }
      canvas.Children.Add(element);*/
      this.Children.Add(element);
      if (element is IIgnoreTransformation)
        IgnoreTransformations.Add((IIgnoreTransformation)element);
    }

    // ------------------------------------------------------------ 8.8.4-osm.69: Fahrstrassen
    /// <summary>Versatz einer Strecke gegenueber dem Szenen-Referenzpunkt (wie utm_dx/utm_dy beim Aufbau).</summary>
    public Vector OffsetVon(Strecke? strecke)
    {
      if (strecke == null)
        return new Vector(0, 0);
      return new Vector(1000.0 * (strecke.UTMPoint.WE - m_utmRefPunkt.WE), 1000.0 * (strecke.UTMPoint.NS - m_utmRefPunkt.NS));
    }

    /// <summary>Endpunkt eines Elements in der angegebenen Richtung in Szenenkoordinaten.</summary>
    public Point PunktInSzene(Strecke.ElementInfo er)
    {
      var off = OffsetVon(er.ParentBuffer.Strecke);
      return new Point(er.Endpunkt.X + off.X, er.Endpunkt.Y + off.Y);
    }

    private PixelBreitenPfad? m_fahrstrasseHervorhebung;
    private PixelKreis? m_detailMarker;

    /// <summary>Hebt den Pfad einer Fahrstrasse orange hervor (ersetzt eine vorherige Hervorhebung).</summary>
    public void ZeigeFahrstrasse(IReadOnlyList<Strecke.ElementInfo> pfad, double lod)
    {
      VerbirgFahrstrasse();
      if (pfad.Count == 0)
        return;
      var geo = PfadGeometrie(new[] { pfad }); // 8.8.7-osm.196: ausgelagert
      m_fahrstrasseHervorhebung = new PixelBreitenPfad(geo, 8.0, new SolidColorBrush(Color.FromArgb(200, 255, 200, 0)));
      m_fahrstrasseHervorhebung.SetLod(lod);
      AddChild(m_fahrstrasseHervorhebung, null!);
    }

    /// <summary>Entfernt Hervorhebung und Detail-Marker.</summary>
    public void VerbirgFahrstrasse()
    {
      if (m_fahrstrasseHervorhebung != null)
      {
        Children.Remove(m_fahrstrasseHervorhebung);
        IgnoreTransformations.Remove(m_fahrstrasseHervorhebung);
        m_fahrstrasseHervorhebung = null;
      }
      SetzeDetailMarker(null, 1.0);
    }

    /// <summary>Halbtransparenter roter Kreis (12 Bildpunkte Radius) am gewaehlten Element des Detailfensters.</summary>
    public void SetzeDetailMarker(Point? punkt, double lod)
    {
      if (m_detailMarker != null)
      {
        Children.Remove(m_detailMarker);
        IgnoreTransformations.Remove(m_detailMarker);
        m_detailMarker = null;
      }
      if (punkt == null)
        return;
      m_detailMarker = new PixelKreis(punkt.Value, 12.0);
      m_detailMarker.SetLod(lod);
      AddChild(m_detailMarker, null!);
    }

    // 8.8.7-osm.196: aus ZeigeFahrstrasse ausgelagert, mehrere Pfade in einer Geometrie
    private StreamGeometry PfadGeometrie(IEnumerable<IReadOnlyList<Strecke.ElementInfo>> pfade)
    {
      var geo = new StreamGeometry();
      using (var ctx = geo.Open())
      {
        foreach (var pfad in pfade)
        {
          bool angefangen = false;
          foreach (var er in pfad)
          {
            var off = OffsetVon(er.ParentBuffer.Strecke);
            var start = er.GegenrichtungBuffer.Endpunkt;
            var ende = er.Endpunkt;
            var p1 = new Point(start.X + off.X, start.Y + off.Y);
            if (!angefangen)
            {
              ctx.BeginFigure(p1, false, false);
              angefangen = true;
            }
            else
              ctx.LineTo(p1, true, true);
            ctx.LineTo(new Point(ende.X + off.X, ende.Y + off.Y), true, true);
          }
        }
      }
      geo.Freeze();
      return geo;
    }

    private PixelBreitenPfad? m_finderWege; // 8.8.7-osm.196

    /// <summary>8.8.7-osm.196: zeichnet weitere Fahrwege des Fahrstrassen-Finders in einer eigenen Farbe (null = nur entfernen).</summary>
    public void SetzeFinderWege(IEnumerable<IReadOnlyList<Strecke.ElementInfo>>? pfade, Color farbe, double lod)
    {
      if (m_finderWege != null)
      {
        Children.Remove(m_finderWege);
        IgnoreTransformations.Remove(m_finderWege);
        m_finderWege = null;
      }
      var liste = pfade?.ToList();
      if (liste == null || liste.Count == 0)
        return;
      m_finderWege = new PixelBreitenPfad(PfadGeometrie(liste), 11.0, new SolidColorBrush(farbe));
      m_finderWege.SetLod(lod);
      AddChild(m_finderWege, null!);
      if (m_fahrstrasseHervorhebung != null) // der gewaehlte Weg liegt obenauf, die gesperrten bleiben als Rand sichtbar
      {
        Children.Remove(m_fahrstrasseHervorhebung);
        Children.Add(m_fahrstrasseHervorhebung);
      }
    }

    // 8.8.7-osm.195: Kreise des Fahrstrassen-Finders (Start, Ziele, Weichen)
    private readonly List<PixelKreis> m_finderMarken = new();

    /// <summary>8.8.7-osm.195: ersetzt die Markierungen des Fahrstrassen-Finders (null = nur entfernen).</summary>
    public void SetzeFinderMarken(IEnumerable<(Point Punkt, Color Farbe, double RadiusPixel)>? marken, double lod)
    {
      foreach (var alt in m_finderMarken)
      {
        Children.Remove(alt);
        IgnoreTransformations.Remove(alt);
      }
      m_finderMarken.Clear();
      if (marken == null)
        return;
      foreach (var (punkt, farbe, radius) in marken)
      {
        var kreis = new PixelKreis(punkt, radius, farbe);
        kreis.SetLod(lod);
        AddChild(kreis, null!);
        m_finderMarken.Add(kreis);
      }
    }

    // 8.8.7-osm.238: Weichennummern des Fahrstrassen-Finders
    private readonly List<Label> m_weichennummern = new();

    /// <summary>8.8.7-osm.238: ersetzt die Weichennummern (null = nur entfernen). kehrTransform haelt die Schrift beim Zoomen gleich gross.</summary>
    public void SetzeWeichennummern(IEnumerable<Weichennummer>? weichen, Color farbe, Transform kehrTransform, double lod)
    {
      foreach (var alt in m_weichennummern)
      {
        Children.Remove(alt);
        IgnoreTransformations.Remove(alt);
        alt.AssignInverseTransform(Transform.Identity); // von der Ansicht abmelden
      }
      m_weichennummern.Clear();
      if (weichen == null)
        return;
      var dpi = VisualTreeHelper.GetDpi(this);
      foreach (var w in weichen)
      {
        var label = new Label(w.Name, dpi) { Farbe = farbe, Pos = PunktInSzene(w.Ort), MinLod = 0.5f, IsHitTestVisible = false }; // MinLod wie bei den Signalnamen
        label.SetzeNeben(new Vector(w.Seite.X, -w.Seite.Y), 5);
        label.AssignInverseTransform(kehrTransform);
        label.SetLod(lod);
        Panel.SetZIndex(label, 5); // ueber der Hervorhebung des Fahrwegs
        AddChild(label, null!);
        m_weichennummern.Add(label);
      }
    }

    /// <summary>Begrenzungsrechteck eines Fahrstrassen-Pfads in Szenenkoordinaten (Rect.Empty, wenn leer).</summary>
    public Rect BegrenzungFuerPfad(IEnumerable<Strecke.ElementInfo> pfad)
    {
      var rect = Rect.Empty;
      foreach (var er in pfad)
      {
        var off = OffsetVon(er.ParentBuffer.Strecke);
        var a = er.GegenrichtungBuffer.Endpunkt;
        var b = er.Endpunkt;
        rect.Union(new Point(a.X + off.X, a.Y + off.Y));
        rect.Union(new Point(b.X + off.X, b.Y + off.Y));
      }
      return rect;
    }

    public Strecke.UTM m_utmRefPunkt = new();

    // 8.8.4-osm.51: UTM-Koordinate in km (WE/NS, Zone) in Szenenkoordinaten umrechnen - wie TrackingItem.UpdateMarkerPosition,
    // bei anderer UTM-Zone zusaetzlich in die Zone des Referenzpunkts umrechnen
    public System.Windows.Point UtmNachSzene(double weKm, double nsKm, int zone)
    {
      if (zone == 0 || m_utmRefPunkt.Zone == 0 || zone == m_utmRefPunkt.Zone)
        return new System.Windows.Point((weKm - m_utmRefPunkt.WE) * 1000.0, (nsKm - m_utmRefPunkt.NS) * 1000.0);

      int we = (int)Math.Floor(weKm);
      int ns = (int)Math.Floor(nsKm);
      var src = new Strecke.UTM() { WE = we, NS = ns, Zone = zone };
      Location loc = KonvertiereUtmZone(new Location() { X = (float)((weKm - we) * 1000.0), Y = (float)((nsKm - ns) * 1000.0), Z = 0 }, src, m_utmRefPunkt);
      return new System.Windows.Point(loc.X, loc.Y);
    }
  }
  // 8.8.4-osm.69: Pfad mit fester Strichbreite in Bildpunkten (unabhaengig vom Zoom)
  //public class PixelBreitenPfad : System.Windows.Shapes.Path, IIgnoreTransformation // 8.8.4-osm.70 Path ist versiegelt
  public class PixelBreitenPfad : Shape, IIgnoreTransformation // 8.8.4-osm.70
  {
    private readonly double m_pixel;
    private readonly Geometry m_geometrie;                              // 8.8.4-osm.70
    protected override Geometry DefiningGeometry => m_geometrie;       // 8.8.4-osm.70
    public PixelBreitenPfad(Geometry geometrie, double pixel, Brush farbe)
    {
      m_pixel = pixel;
      //Data = geometrie; // 8.8.4-osm.70
      m_geometrie = geometrie; // 8.8.4-osm.70
      Stroke = farbe;
      StrokeStartLineCap = PenLineCap.Flat;
      StrokeEndLineCap = PenLineCap.Flat;
      StrokeLineJoin = PenLineJoin.Round;
      IsHitTestVisible = false;
    }
    public void AssignInverseTransform(Transform transform) { }
    public void SetLod(double value)
    {
      if (value > 0 && !double.IsInfinity(value))
        StrokeThickness = m_pixel / value;
    }
  }

  // 8.8.4-osm.69: Kreis mit festem Radius in Bildpunkten
  //public class PixelKreis : System.Windows.Shapes.Path, IIgnoreTransformation // 8.8.4-osm.70 Path ist versiegelt
  public class PixelKreis : Shape, IIgnoreTransformation // 8.8.4-osm.70
  {
    private readonly Point m_mitte;
    private readonly double m_radiusPixel;
    private Geometry m_geometrie = Geometry.Empty;                    // 8.8.4-osm.70
    protected override Geometry DefiningGeometry => m_geometrie;     // 8.8.4-osm.70
    //public PixelKreis(Point mitte, double radiusPixel) // 8.8.7-osm.195
    public PixelKreis(Point mitte, double radiusPixel, Color? farbe = null) // 8.8.7-osm.195
    {
      m_mitte = mitte;
      m_radiusPixel = radiusPixel;
      //Fill = new SolidColorBrush(Color.FromArgb(110, 255, 0, 0)); // 8.8.7-osm.195
      //Stroke = new SolidColorBrush(Color.FromArgb(220, 180, 0, 0)); // 8.8.7-osm.195
      Fill = new SolidColorBrush(farbe ?? Color.FromArgb(110, 255, 0, 0)); // 8.8.7-osm.195
      Stroke = new SolidColorBrush(farbe is { } f ? Color.FromArgb(230, f.R, f.G, f.B) : Color.FromArgb(220, 180, 0, 0)); // 8.8.7-osm.195
      IsHitTestVisible = false;
      SetLod(1.0);
    }
    public void AssignInverseTransform(Transform transform) { }
    public void SetLod(double value)
    {
      if (value <= 0 || double.IsInfinity(value))
        return;
      double r = m_radiusPixel / value;
      //Data = new EllipseGeometry(m_mitte, r, r); // 8.8.4-osm.70
      m_geometrie = new EllipseGeometry(m_mitte, r, r); // 8.8.4-osm.70
      StrokeThickness = 2.0 / value;
      InvalidateMeasure(); // 8.8.4-osm.70 neue Geometrie
      InvalidateVisual();  // 8.8.4-osm.70
    }
  }

  public interface IIgnoreTransformation
  {
    public void AssignInverseTransform(System.Windows.Media.Transform transform);
    public void SetLod(double value);
  }

  public class CircleItem : MinBreiteGraphicsShape
  {
    public CircleItem(double radius, double breite = 1.0) : base(breite)
    {
      m_DefiningGeometry = new EllipseGeometry();
      m_DefiningGeometry.RadiusX = radius;
      m_DefiningGeometry.RadiusY = radius;
    }
    private EllipseGeometry m_DefiningGeometry;
    protected override Geometry DefiningGeometry { get { return m_DefiningGeometry; } }
  }
}
