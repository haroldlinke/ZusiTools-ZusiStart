// RouteGraph2Control.Finder.cs - Version: 8.8.7-osm.238 (2027-01-01) - Weichennummern im Gleisplan
// RouteGraph2Control.Finder.cs - Version: 8.8.7-osm.227 (2026-12-30) - Beenden anhalten, solange Bedingungen nicht gespeichert sind (Fund 25)
// RouteGraph2Control.Finder.cs - Version: 8.8.7-osm.225 (2026-12-29) - bei Abbruch bleibt der bisherige Routegraph (Issue 94)
// RouteGraph2Control.Finder.cs - Version: 8.8.7-osm.207 (2026-12-27) - Fahrstrassen ueber Kennlichtsignale
// RouteGraph2Control.Finder.cs - Version: 8.8.7-osm.197 (2026-12-27) - Finder in eigenem Fenster
// RouteGraph2Control.Finder.cs - Version: 8.8.7-osm.196 (2026-12-26) - gesperrte Verbindungen in zweiter Farbe zeigen
// RouteGraph2Control.Finder.cs - Version: 8.8.7-osm.195 (2026-12-26) - neu: Fahrstrassen-Finder (Klick auf Signale, Hervorhebung, Fenster "Bedingungen")
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using Z8Routegraph2n;
using ZusiCLIProject.Routegraph2.Modell;

namespace ZusiCLIProject.Routegraph2
{
  public partial class RouteGraph2Control
  {
    private static readonly Color FinderFarbeStart = Color.FromArgb(150, 0, 170, 0);
    private static readonly Color FinderFarbeZiel = Color.FromArgb(110, 0, 90, 255);
    private static readonly Color FinderFarbeWeiche = Color.FromArgb(170, 230, 90, 0);
    private static readonly Color FinderFarbeAusschluss = Color.FromArgb(150, 200, 0, 160); // 8.8.7-osm.196

    private Fahrweg? m_finderWeg;                 // hervorgehobener Weg (aus Seitenleiste oder Fenster)
    private Streckennetz? m_finderNetz;
    private int m_finderVersion = -1;
    private StreckeScene? m_finderScene;          // Szene mit den Markierungen
    private BedingungenFenster? m_bedingungenFenster;
    private Window? m_finderHauptfenster;
    private static readonly Color FinderFarbeWeichennummer = Color.FromRgb(170, 60, 0); // 8.8.7-osm.238
    private StreckeScene? m_weichenScene; // 8.8.7-osm.238: Szene mit den Weichennummern
    private HashSet<Strecke> m_weichenModule = new(); // 8.8.7-osm.238

    private bool FinderAktiv => m_finder.Visibility == Visibility.Visible;

    private void InitFinder()
    {
      m_streckeView.LinksKlick += StreckeView_LinksKlick;
      m_finder.AnzeigeGeaendert += () => ZeigeFinderWeg(m_finder.Auswahl);
      //m_finder.Zoomen += ZoomeAufFahrweg; // 8.8.7-osm.196
      m_finder.Zoomen += weg => ZoomeAufFahrweg(weg, zeigen: m_finder.Auswahl); // 8.8.7-osm.196: bei gesperrten Verbindungen bleibt der gewaehlte Weg hervorgehoben
      m_finder.StartZeigen += er =>
      {
        if (m_streckeScene != null)
          m_streckeView.HalteSichtbar(m_streckeScene.PunktInSzene(er));
      };
      m_finder.Schliessen += () => FahrstrassenFinderMenuItem.IsChecked = false;
      m_finder.BedingungenOeffnen += OeffneBedingungen;
      m_finder.ModuleLaden += LadeFinderModule;
      m_finder.FensterUmschalten += FinderFensterUmschalten; // 8.8.7-osm.197
      m_finder.Verwaltung.Geaendert += UeberwacheProgrammende;
      m_finder.WeichennummernZeigen = RoutegraphHost.Einstellungen.RG_FinderWeichennummern; // 8.8.7-osm.238
      m_finder.WeichennummernGeaendert += () => // 8.8.7-osm.238
      {
        RoutegraphHost.Einstellungen.RG_FinderWeichennummern = m_finder.WeichennummernZeigen;
        RoutegraphHost.Einstellungen.Save();
        ZeigeWeichennummern();
      };
    }

    private void FahrstrassenFinderMenuItem_Changed(object sender, RoutedEventArgs e)
    {
      bool ein = FahrstrassenFinderMenuItem.IsChecked;
      m_finder.Visibility = ein ? Visibility.Visible : Visibility.Collapsed;
      if (ein)
      {
        FahrstrassenMenuItem.IsChecked = false; // beide benutzen dieselbe Seitenleiste
        NachDarstellungFinder();
      }
      else
      {
        m_finderFenster?.Close(); // 8.8.7-osm.197
        LoescheFinderMarkierungen();
        ZeigeWeichennummern(); // 8.8.7-osm.238
        WendeFahrstrassenHervorhebungAn();
      }
    }

    // nach jedem Neuzeichnen: geaendertes Netz uebernehmen, Hervorhebung wieder anbringen
    private void NachDarstellungFinder()
    {
      if (!ReferenceEquals(m_finderNetz, m_streckennetz) || m_finderVersion != m_streckennetz.Version)
      {
        m_finderNetz = m_streckennetz;
        m_finderVersion = m_streckennetz.Version;
        m_finderWeg = null;
        m_finder.SetzeNetz(m_streckennetz); // zeichnet ueber AnzeigeGeaendert
        m_bedingungenFenster?.Zeige(null, null);
        return;
      }
      ZeigeFinderWeg(m_finderWeg);
    }

    private void ZeigeFinderWeg(Fahrweg? weg)
    {
      m_finderWeg = weg;
      LoescheFinderMarkierungen();
      ZeigeWeichennummern(); // 8.8.7-osm.238
      if (!FinderAktiv || m_streckeScene == null)
        return;
      double lod = m_streckeView.AktuellerLod();
      if (weg == null)
        m_streckeScene.VerbirgFahrstrasse();
      else
        m_streckeScene.ZeigeFahrstrasse(weg.Pfad, lod);

      var marken = new List<(Point, Color, double)>();
      var start = weg?.Start ?? m_finder.Start;
      if (start != null)
        marken.Add((m_streckeScene.PunktInSzene(start), FinderFarbeStart, 10));
      if (ReferenceEquals(start, m_finder.Start))
        marken.AddRange(m_finder.Ziele.Select(z => (m_streckeScene.PunktInSzene(z), FinderFarbeZiel, ReferenceEquals(z, weg?.Ziel) ? 10.0 : 6.0)));
      else if (weg != null)
        marken.Add((m_streckeScene.PunktInSzene(weg.Ziel), FinderFarbeZiel, 10));
      if (weg != null && !weg.IstStandard) // Weichen, die diesen Weg ausmachen
        //marken.AddRange(BedingungsDatei.KennzeichnendeWeichen(weg, m_finder.Verwaltung.Suche(weg.Start, weg.Typ).Fahrwege.Where(f => ReferenceEquals(f.Ziel, weg.Ziel))) // 8.8.7-osm.207
        marken.AddRange(m_finder.Verwaltung.KennzeichnendeWeichen(weg) // 8.8.7-osm.207
                                       .Select(w => (m_streckeScene.PunktInSzene(w.Ort), FinderFarbeWeiche, 6.0)));
      if (ReferenceEquals(weg, m_finder.Auswahl)) // 8.8.7-osm.196: gesperrte Verbindungen
        m_streckeScene.SetzeFinderWege(m_finder.GezeigteAusschluesse.Select(f => f.Pfad), FinderFarbeAusschluss, lod); // 8.8.7-osm.196
      m_streckeScene.SetzeFinderMarken(marken, lod);
      m_finderScene = m_streckeScene;
    }

    // 8.8.7-osm.238: Weichennummern der beteiligten Module; neu aufgebaut wird nur, wenn sich Szene oder Module aendern
    private void ZeigeWeichennummern()
    {
      var module = new HashSet<Strecke>();
      if (FinderAktiv && m_finder.WeichennummernZeigen && m_streckeScene != null)
      {
        module.UnionWith(m_finder.BeteiligteModule);
        if (m_finderWeg != null) // Module zwischen Start und Ziel, Fahrweg aus dem Fenster "Bedingungen"
          module.UnionWith(m_finderWeg.Pfad.Select(er => er.ParentBuffer.Strecke).OfType<Strecke>());
      }
      if (ReferenceEquals(m_weichenScene, m_streckeScene) && module.SetEquals(m_weichenModule))
        return;
      var sw = System.Diagnostics.Stopwatch.StartNew();
      m_weichenScene?.SetzeWeichennummern(null, default, Transform.Identity, 1.0); // auch in einer inzwischen ausgetauschten Szene
      m_weichenScene = m_streckeScene;
      m_weichenModule = module;
      if (module.Count == 0)
        return;
      var weichen = module.SelectMany(Weichennummer.Von).ToList();
      m_streckeScene!.SetzeWeichennummern(weichen, FinderFarbeWeichennummer, m_streckeView.m_reverseTransform, m_streckeView.AktuellerLod());
      Log.Info($"Fahrstrassen-Finder: {weichen.Count} Weichennummern aus {module.Count} Modulen, {sw.ElapsedMilliseconds} ms");
    }

    private void LoescheFinderMarkierungen()
    {
      m_finderScene?.SetzeFinderMarken(null, 1.0); // auch in einer inzwischen ausgetauschten Szene
      m_finderScene?.SetzeFinderWege(null, default, 1.0); // 8.8.7-osm.196
      m_finderScene = null;
    }

    //private void ZoomeAufFahrweg(Fahrweg weg) // 8.8.7-osm.196
    private void ZoomeAufFahrweg(Fahrweg weg, Fahrweg? zeigen) // 8.8.7-osm.196
    {
      if (m_streckeScene == null)
        return;
      var bereich = m_streckeScene.BegrenzungFuerPfad(weg.Pfad);
      bereich.Union(m_streckeScene.PunktInSzene(weg.Start));
      bereich.Inflate(50, 50);
      m_streckeView.ZeigeBereich(bereich);
      //ZeigeFinderWeg(weg); // 8.8.7-osm.196
      ZeigeFinderWeg(zeigen); // 8.8.7-osm.196
    }

    //-------------------------------------------------------------------
    // Module laden oder an den angezeigten Routegraph anfuegen
    private static string s_finderOrdner = ""; // zuletzt benutzter Ordner

    private void LadeFinderModule(bool anfuegen)
    {
      // Module im Bau liegen im eigenen Datenverzeichnis
      string ordner = System.IO.Directory.Exists(s_finderOrdner) ? s_finderOrdner : ZusiDaten.EigenesVerzeichnis();
      var dateinamen = ZeigeStreckeOeffnenDialog(ordner)?.ToList();
      if (dateinamen == null || dateinamen.Count == 0)
        return;
      s_finderOrdner = System.IO.Path.GetDirectoryName(dateinamen[0]) ?? "";
      //var netz = anfuegen ? EigenesStreckennetzFuerAnfuegen() : EigenesStreckennetz(); // 8.8.7-osm.225
      //var vorher = anfuegen ? netz.Select(kv => kv.Value).ToHashSet() : new HashSet<Strecke>(); // 8.8.7-osm.225
      //LoadingWindow.OeffneDateien(ZusiDaten.Verzeichnisse(), dateinamen, netz, anfuegen, false, delegate (LoadingWindow? loadingWindow) // 8.8.7-osm.225
      var vorher = anfuegen ? m_streckennetz.Select(kv => kv.Value).ToHashSet() : new HashSet<Strecke>(); // 8.8.7-osm.225
      LadeStrecken(dateinamen, anfuegen, false, delegate () // 8.8.7-osm.225
      {
        if (!anfuegen)
          SetzeTitel(dateinamen);
        AktualisiereDarstellung(); // uebergibt das Netz auch dem Finder
        var neue = m_streckennetz.Select(kv => kv.Value).Where(s => !vorher.Contains(s)).ToList();
        Log.Info($"Fahrstrassen-Finder: {neue.Count} Module {(anfuegen ? "angefuegt" : "geladen")}");
        if (neue.Count == 0)
          return;
        m_finder.WaehleModul(neue[0]);
        Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Loaded, new Action(() => ZeigeModule(neue)));
      });
    }

    // Ausschnitt auf die Module setzen
    private void ZeigeModule(IEnumerable<Strecke> module)
    {
      if (m_streckeScene == null)
        return;
      var bereich = m_streckeScene.BegrenzungFuerPfad(module.SelectMany(s => s.Streckenelemente).Select(e => e.BlueDirectionInfo));
      if (bereich.IsEmpty)
        return;
      bereich.Inflate(50, 50);
      m_streckeView.ZeigeBereich(bereich);
    }

    //-------------------------------------------------------------------
    // Klick auf ein Signal
    private void StreckeView_LinksKlick(Point viewPos)
    {
      if (!FinderAktiv || m_streckeScene == null)
        return;
      var p = m_streckeView.ViewNachSzene(viewPos);
      var p2 = m_streckeView.ViewNachSzene(viewPos + new Vector(15, 15)); // Trefferzone 15 Bildpunkte
      if (p == null || p2 == null)
        return;
      double radius = Math.Max(Math.Abs(p2.Value.X - p.Value.X), Math.Abs(p2.Value.Y - p.Value.Y));
      var treffer = SignaleInUmgebung(p.Value, radius);
      if (treffer.Count == 0)
        return;
      int typ = m_finder.Typ;
      var nutzbar = treffer.Where(t => m_finder.IstZiel(t.Signal) || FahrwegSuche.IstStart(t.Signal, typ)).ToList();
      if (nutzbar.Count == 0)
      {
        m_finder.ZeigeMeldung($"{treffer[0].Signal.Signale[0].Beschreibung}: Hier beginnt keine Fahrstraße dieser Art.");
        return;
      }
      // liegen mehrere Signale fast gleich nah, nachfragen
      var nahe = nutzbar.Where(t => t.Abstand <= nutzbar[0].Abstand + radius / 3).Take(12).ToList();
      if (nahe.Count == 1)
      {
        m_finder.SignalAngeklickt(nahe[0].Signal);
        return;
      }
      var menue = new System.Windows.Controls.ContextMenu { PlacementTarget = m_streckeView, Placement = System.Windows.Controls.Primitives.PlacementMode.MousePoint };
      foreach (var (signal, _) in nahe)
      {
        var eintrag = new System.Windows.Controls.MenuItem
        {
          Header = new System.Windows.Controls.TextBlock { Text = signal.Signale[0].Beschreibung + (m_finder.IstZiel(signal) ? " (Ziel)" : "") },
        };
        eintrag.Click += (s, e) => m_finder.SignalAngeklickt(signal);
        menue.Items.Add(eintrag);
      }
      menue.IsOpen = true;
    }

    // Signale im Umkreis (Szenenkoordinaten), das naechste zuerst
    private List<(Strecke.ElementInfo Signal, double Abstand)> SignaleInUmgebung(Point p, double radius)
    {
      const double ModulAusdehnung = 30000; // m, weiter entfernte Module gar nicht erst durchsuchen
      var result = new List<(Strecke.ElementInfo, double)>();
      foreach (var strecke in m_streckennetz.Select(kv => kv.Value))
      {
        var off = m_streckeScene!.OffsetVon(strecke);
        if (strecke.UTMPoint.Zone != 0 && (Math.Abs(off.X - p.X) > ModulAusdehnung || Math.Abs(off.Y - p.Y) > ModulAusdehnung))
          continue;
        foreach (var element in strecke.Streckenelemente)
        {
          Pruefe(element.BlueDirectionInfo);
          Pruefe(element.GreenDirectionInfo);
        }
        void Pruefe(Strecke.ElementInfo er)
        {
          if (er.Signale.Count == 0 || er.Signale[0].Zeilen.Length == 0)
            return;
          double abstand = (m_streckeScene.PunktInSzene(er) - p).Length;
          if (abstand <= radius)
            result.Add((er, abstand));
        }
      }
      return result.OrderBy(t => t.Item2).ToList();
    }

    //-------------------------------------------------------------------
    // Fenster "Bedingungen"
    private void OeffneBedingungen()
    {
      if (m_bedingungenFenster == null)
      {
        //m_bedingungenFenster = new BedingungenFenster(m_finder.Verwaltung) { Owner = Window.GetWindow(this) }; // 8.8.7-osm.197
        m_bedingungenFenster = new BedingungenFenster(m_finder.Verwaltung) { Owner = FinderBesitzer() }; // 8.8.7-osm.197: im Vollbild sonst verdeckt
        m_bedingungenFenster.FahrwegZeigen += ZeigeFinderWeg;
        //m_bedingungenFenster.Zoomen += ZoomeAufFahrweg; // 8.8.7-osm.196
        m_bedingungenFenster.Zoomen += weg => ZoomeAufFahrweg(weg, zeigen: weg); // 8.8.7-osm.196
        m_bedingungenFenster.Closed += (s, e) =>
        {
          m_bedingungenFenster = null;
          ZeigeFinderWeg(m_finder.Auswahl);
        };
      }
      m_bedingungenFenster.Show();
      m_bedingungenFenster.Activate();
      m_bedingungenFenster.Zeige(m_finder.Modul, m_finder.Auswahl);
    }

    // beim Beenden des Programms an nicht gespeicherte Bedingungen erinnern
    private void UeberwacheProgrammende()
    {
      if (m_finderHauptfenster != null || RoutegraphHost.Current.HauptFenster is not { } fenster)
        return;
      m_finderHauptfenster = fenster;
      fenster.Closing += (object? sender, CancelEventArgs e) =>
      {
        int anzahl = m_finder.Verwaltung.Ungespeicherte.Count();
        if (e.Cancel || anzahl == 0)
          return;
        //if (MessageBox.Show(fenster, "Die Bedingungen für fahrstr_gen sind noch nicht gespeichert.\n\nJetzt speichern?", "Fahrstraßen-Finder", // 8.8.7-osm.227
                            //MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes) // 8.8.7-osm.227
        var antwort = MessageBox.Show(fenster, "Die Bedingungen für fahrstr_gen sind noch nicht gespeichert.\n\nJetzt speichern?", "Fahrstraßen-Finder", // 8.8.7-osm.227
                                      MessageBoxButton.YesNoCancel, MessageBoxImage.Question); // 8.8.7-osm.227
        if (antwort == MessageBoxResult.No) // 8.8.7-osm.227
          return; // 8.8.7-osm.227
        if (antwort == MessageBoxResult.Yes) // 8.8.7-osm.227
          BedingungenFenster.SpeichereAlle(fenster, m_finder.Verwaltung);
        // Abbrechen, Dateidialog abgebrochen oder Speichern gescheitert: Programm offen lassen, sonst gehen die Bedingungen verloren
        if (m_finder.Verwaltung.Ungespeicherte.Any()) // 8.8.7-osm.227
        { // 8.8.7-osm.227
          Log.Info($"Beenden angehalten: Bedingungen für fahrstr_gen nicht gespeichert (Antwort {antwort})"); // 8.8.7-osm.227
          e.Cancel = true; // 8.8.7-osm.227
        } // 8.8.7-osm.227
      };
    }
  }
}
