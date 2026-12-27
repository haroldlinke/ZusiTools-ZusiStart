// kennlichtfahrstrassen.cs - Version: 8.8.7-osm.210 (2026-12-27) - Geschwindigkeitsvorgabe allein stehender Zs 3
// kennlichtfahrstrassen.cs - Version: 8.8.7-osm.207 (2026-12-27) - neu: Fahrstrassen-Finder - Fahrstrassen ueber Kennlichtsignale
//
// Eine Fahrstrasse kann ueber ein Hauptsignal hinweg fuehren, das dabei Kennlicht zeigt. fahrstr_gen setzt sie aus den
// Abschnitten von Signal zu Signal zusammen (_get_fahrstrassen_rek):
//   - Zielsignal mit "Kennlichtschaltung Nachfolgersignal": die Fahrstrasse endet hier und fuehrt ausserdem weiter
//   - Zielsignal mit "Kennlichtschaltung Vorgaengersignal": ein einzelner Abschnitt endet hier nicht, sondern fuehrt nur weiter
//   - ohne Zeile fuer Kennlicht (Geschwindigkeit -2) am Zwischensignal wird die Fahrstrasse nicht eingerichtet
// Bedingungen gelten auch dort nur je Abschnitt.
using System;
using System.Collections.Generic;
using System.Linq;
using ZusiCLIProject.Routegraph2.Modell;

namespace ZusiCLIProject.Routegraph2
{
  public static class KennlichtFahrstrassen
  {
    private const int FlagNachfolgersignal = 16;
    private const int FlagVorgaengersignal = 32;

    /// <summary>Kann eine Fahrstrasse dieses Typs ueber dieses Signal hinwegfuehren?</summary>
    public static bool IstZwischensignal(Strecke.ElementInfo er, int typ)
      => er.Signale.Count > 0 && (er.Signale[0].Flags & (FlagNachfolgersignal | FlagVorgaengersignal)) != 0
         && er.Signale[0].IstHauptsignal(typ) && HatKennlicht(er.Signale[0], typ) && FahrwegSuche.HatSignalReferenz(er);

    /// <summary>Alle Zwischensignale eines Moduls.</summary>
    public static IEnumerable<Strecke.ElementInfo> Zwischensignale(Strecke strecke, int typ)
      => strecke.Streckenelemente.SelectMany(e => new[] { e.BlueDirectionInfo, e.GreenDirectionInfo }).Where(er => IstZwischensignal(er, typ));

    private static bool HatKennlicht(SignalInfo signal, int typ) => signal.Zeilen.Any(z => (z.Typ & typ) != 0 && z.Geschwindigkeit == -2);

    /// <summary>Ergaenzt die Fahrwege eines Startsignals um die Fahrstrassen ueber Kennlichtsignale, Reihenfolge wie fahrstr_gen.</summary>
    /// <param name="suche">liefert die Fahrwege bis zum naechsten Hauptsignal</param>
    public static FahrwegErgebnis Ergaenze(FahrwegErgebnis abschnitte, Func<Strecke.ElementInfo, FahrwegErgebnis> suche)
    {
      const int Alle = FlagNachfolgersignal | FlagVorgaengersignal;
      if (!abschnitte.Fahrwege.Any(f => (f.Ziel.Signale[0].Flags & Alle) != 0))
        return abschnitte;

      int typ = abschnitte.Typ;
      var ergebnis = new FahrwegErgebnis { Start = abschnitte.Start, Typ = typ, Unvollstaendig = abschnitte.Unvollstaendig };
      var hinweise = new HashSet<string>(abschnitte.Hinweise);
      foreach (var weg in abschnitte.Fahrwege)
        Verfolge(new[] { weg });
      ergebnis.Hinweise.AddRange(hinweise);
      FahrwegSuche.Bewerte(ergebnis);
      return ergebnis;

      void Verfolge(Fahrweg[] teile)
      {
        if (ergebnis.Fahrwege.Count >= FahrwegSuche.MaxFahrwege)
        {
          ergebnis.Unvollstaendig = true;
          return;
        }
        var ziel = teile[^1].Ziel;
        var signal = ziel.Signale[0];
        bool nurWeiter = teile.Length == 1 && (signal.Flags & FlagVorgaengersignal) != 0;
        if (!nurWeiter)
          ergebnis.Fahrwege.Add(teile.Length == 1 ? teile[0] : Verbinde(teile));
        if (!nurWeiter && (signal.Flags & FlagNachfolgersignal) == 0)
          return;
        if (!HatKennlicht(signal, typ))
        {
          if (typ == FahrstrTyp.Zug) // fuer Rangierfahrten ist Kennlicht unueblich
            hinweise.Add($"Kennlichtsignal ohne Zeile für Kennlicht: {signal.Beschreibung}, Element {ziel.ParentBuffer.Nummer} – darüber hinweg sind keine Fahrstraßen möglich.");
          return;
        }
        if (ReferenceEquals(ziel, abschnitte.Start) || teile.Take(teile.Length - 1).Any(t => ReferenceEquals(t.Ziel, ziel)))
          return; // Ringverkehr
        var folgende = suche(ziel);
        hinweise.UnionWith(folgende.Hinweise);
        ergebnis.Unvollstaendig |= folgende.Unvollstaendig;
        foreach (var weg in folgende.Fahrwege)
          Verfolge(teile.Append(weg).ToArray());
      }
    }

    private static Fahrweg Verbinde(Fahrweg[] teile)
    {
      var langsamster = teile.Where(t => t.VmaxGleis > 0).OrderBy(t => t.VmaxGleis).FirstOrDefault();
      return new Fahrweg
      {
        Start = teile[0].Start,
        Ziel = teile[^1].Ziel,
        Typ = teile[0].Typ,
        Teile = teile,
        Pfad = teile.SelectMany(t => t.Pfad).ToArray(),
        Weichen = teile.SelectMany(t => t.Weichen).ToArray(),
        Laenge = teile.Sum(t => t.Laenge),
        Abschnitte = Abschnitte(teile),
        VmaxGleis = langsamster?.VmaxGleis ?? 0,
        VmaxGleisOrt = langsamster?.VmaxGleisOrt,
      };
    }

    // Signalgeschwindigkeiten wie _neue_fahrstrasse in fahrstr_gen: getrennt wird nur an allein stehenden Zs 3, nicht an Kennlichtsignalen
    private static List<float> Abschnitte(Fahrweg[] teile)
    {
      var result = new List<float> { -1 };
      float bisher = -1;
      foreach (var teil in teile)
        for (int i = 0; i < teil.AbschnitteOhneSignale.Count; i++)
        {
          float v = Kleinere(bisher, teil.AbschnitteOhneSignale[i]);
          if (i == 0)
            result[^1] = Kleinere(result[^1], v);
          else
            result.Add(v);
          bisher = Kleinere(bisher, v);
        }
      if (teile[^1].Ziel.Signale[0].Zielgeschwindigkeit is not 0 and var ziel)
        result[^1] = ziel; // Vorgabe des Zielsignals geht vor
      SignalInfo.WendeZusatzsignaleAn(result, teile.SelectMany(t => t.Zusatzsignale).ToList(), teile[0].Typ); // 8.8.7-osm.210
      return result;
    }

    // negativ = ohne Einschraenkung
    private static float Kleinere(float a, float b) => a < 0 ? b : b < 0 ? a : Math.Min(a, b);
  }

  /// <summary>Gleich sind Fahrwege mit demselben Start, Ziel und denselben Zwischensignalen: Nur zwischen ihnen waehlt fahrstr_gen aus.</summary>
  public sealed class VerbindungsVergleich : IEqualityComparer<Fahrweg>
  {
    public static readonly VerbindungsVergleich Standard = new();

    public bool Equals(Fahrweg? a, Fahrweg? b)
      => ReferenceEquals(a, b) || (a != null && b != null && ReferenceEquals(a.Start, b.Start) && ReferenceEquals(a.Ziel, b.Ziel)
         && a.Zwischensignale.SequenceEqual(b.Zwischensignale));

    public int GetHashCode(Fahrweg weg) => HashCode.Combine(weg.Start, weg.Ziel, weg.Teile.Count);
  }
}
