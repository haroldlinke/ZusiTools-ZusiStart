﻿// streckennetz.cs
// Version: 8.8.4-osm.69 (2026-11-28) - Version: zaehlt Aenderungen (Fahrstrassenliste neu aufbauen)
// Version: 8.8.4-osm.65 (2026-11-28) - Streckennetz auf Basis des eigenen Modells (ZusiKlassenlib2 statt ZusiBfpl.dll);
//                                      Verknuepfung der Module wie routegraph2 0.1.22 (streckennetz.cpp, inkl. dortiger Korrekturen)
// Version: 8.8.4-osm.4 (2026-11-23) - AddFrom() zum Kopieren eines Streckennetzes (Zwischenspeicher)
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ZusiCLIProject.Routegraph2.Modell;

namespace ZusiCLIProject.Routegraph2
{
  public class Streckennetz : IEnumerable<KeyValuePair<string, Strecke>>
  {
    private readonly Dictionary<string, Strecke> m_strecken = new(System.StringComparer.OrdinalIgnoreCase);

    // Elemente, deren Nachfolger in einem (noch) nicht geladenen Modul liegt - nach dem fehlenden Modul (Zusi-Pfad)
    // geordnet, damit beim Hinzufuegen eines Moduls nur die darauf wartenden Elemente geprueft werden
    // (routegraph2 durchsucht jedes Mal die ganze Liste - beim ZUSI-Netz mit tausenden Modulen zu langsam)
    private readonly Dictionary<string, HashSet<Strecke.Element>> m_wartendAufModul = new(System.StringComparer.OrdinalIgnoreCase);

    //---------------------------------------------------------------------
    // 8.8.4-osm.65: Modul hinzufuegen und mit den bereits geladenen Modulen verknuepfen (routegraph2 Streckennetz::add).
    // Danach muss AktualisiereNachfolger() aufgerufen werden, damit die Nachfolger-Arrays der Richtungen stimmen.
    public bool Add(Strecke strecke)
    {
      string key = strecke.Pfad;
      if (m_strecken.ContainsKey(key))
        return false;

      // Neues Modul mit den anderen geladenen Modulen verknuepfen
      foreach (var element in strecke.Streckenelemente)
      {
        if (element.NachfolgerNorm.Count == 0 && element.NachNormModul != null)
          VerknuepfeNeu(element, element.NachNormModul, element.NachfolgerNorm, true);
        if (element.NachfolgerGegen.Count == 0 && element.NachGegenModul != null)
          VerknuepfeNeu(element, element.NachGegenModul, element.NachfolgerGegen, false);
      }

      // Das neue Modul muss bereits im Netz liegen, bevor die zuvor geladenen Module nachverknuepft werden,
      // damit deren Suche dieses Modul findet (Korrektur aus routegraph2 0.1.19).
      m_strecken.Add(key, strecke);
      Version++; // 8.8.4-osm.69

      // Zuvor geladene Module, die auf dieses Modul warten, verknuepfen
      if (m_wartendAufModul.Remove(key, out var wartende))
      {
        foreach (var element in wartende)
        {
          if (element.NachNormModul != null && element.NachfolgerNorm.Count == element.NachNormModul.Count)
            VerknuepfeNach(element, element.NachNormModul, element.NachfolgerNorm, true);
          if (element.NachGegenModul != null && element.NachfolgerGegen.Count == element.NachGegenModul.Count)
            VerknuepfeNach(element, element.NachGegenModul, element.NachfolgerGegen, false);
        }
      }
      return true;
    }

    private void Warte(Strecke.Element element, string modul)
    {
      if (!m_wartendAufModul.TryGetValue(modul, out var set))
        m_wartendAufModul[modul] = set = new HashSet<Strecke.Element>();
      set.Add(element);
    }

    // Erstverknuepfung: fuellt nachfolger (leer) mit einem Eintrag je Verweis; false, wenn ein Modul fehlt.
    private bool VerknuepfeNeu(Strecke.Element element, List<(long Nr, string Datei)> verweise, List<Strecke.Element?> nachfolger, bool istNorm)
    {
      bool alleGefunden = true;
      foreach (var verweis in verweise)
      {
        int index = nachfolger.Count; // Index des neuen Eintrags (Korrektur anschluss_shift aus routegraph2 0.1.19)
        var ziel = Get(verweis.Datei);
        if (ziel == null)
        {
          nachfolger.Add(null);
          alleGefunden = false;
          if (verweis.Datei.Length > 0)
            Warte(element, verweis.Datei);
          continue;
        }
        nachfolger.Add(ZielMitIndex(element, ziel, verweis.Nr, index, istNorm));
      }
      return alleGefunden;
    }

    // Nachverknuepfung: ersetzt fehlende Eintraege; true, wenn danach alle Module gefunden wurden.
    private bool VerknuepfeNach(Strecke.Element element, List<(long Nr, string Datei)> verweise, List<Strecke.Element?> nachfolger, bool istNorm)
    {
      bool result = true;
      for (int i = 0; i < verweise.Count; i++)
      {
        if (nachfolger[i] != null)
          continue;
        var ziel = Get(verweise[i].Datei);
        if (ziel == null)
        {
          result = false;
          if (verweise[i].Datei.Length > 0)
            Warte(element, verweise[i].Datei); // wartet weiter auf ein anderes, noch fehlendes Modul
          continue;
        }
        nachfolger[i] = ZielMitIndex(element, ziel, verweise[i].Nr, i, istNorm);
      }
      return result;
    }

    private static Strecke.Element? ZielMitIndex(Strecke.Element element, Strecke zielStrecke, long referenzNr, int index, bool istNorm)
    {
      if (referenzNr < 0 || referenzNr > int.MaxValue)
        return null;
      var referenz = zielStrecke.ReferenzNr((int)referenzNr);
      if (referenz == null)
        return null;
      var zielElement = zielStrecke.ElementNr(referenz.ElementNr);
      if (zielElement == null)
        return null;

      if (istNorm)
        element.NachfolgerNormSindInAnderemModul = true;
      else
        element.NachfolgerGegenSindInAnderemModul = true;

      int shift = index + (istNorm ? 0 : 8);
      if (referenz.StrNorm)
        element.Anschluss |= (1 << shift);   // Ziel zeigt mit Normrichtung zur Modulgrenze -> Nachfolger in Gegenrichtung
      else
        element.Anschluss &= ~(1 << shift);  // Nachfolger in Normrichtung
      return zielElement;
    }

    /// <summary>Baut fuer alle Elemente die Nachfolger-Arrays (nach dem Hinzufuegen von Modulen aufrufen).</summary>
    public void AktualisiereNachfolger()
    {
      foreach (var strecke in m_strecken.Values)
        foreach (var element in strecke.Streckenelemente)
          element.AktualisiereNachfolgerBuffer();
    }

    // 8.8.4-osm.4: alle Strecken eines anderen Netzes uebernehmen (gleiche Objekte, kein Neuladen)
    public void AddFrom(Streckennetz other)
    {
      foreach (var item in other.m_strecken)
        m_strecken.TryAdd(item.Key, item.Value);
      foreach (var w in other.m_wartendAufModul) // 8.8.4-osm.65
        foreach (var element in w.Value)
          Warte(element, w.Key);
      Version++; // 8.8.4-osm.69
    }

    public void Clear()
    {
      m_strecken.Clear();
      m_wartendAufModul.Clear(); // 8.8.4-osm.65
      Version++; // 8.8.4-osm.69
    }

    public bool Contains(string pfad) => m_strecken.ContainsKey(pfad); // 8.8.4-osm.65

    public Strecke? Get(string pfad)
    {
      if (!string.IsNullOrEmpty(pfad) && m_strecken.TryGetValue(pfad, out Strecke? value))
        return value;
      return null;
    }

    public string? GetPfad(Strecke strecke)
    {
      foreach (var item in m_strecken)
        if (item.Value == strecke)
          return item.Key;
      return null;
    }

    /// <summary>8.8.4-osm.69: wird bei jeder Aenderung des Netzes erhoeht.</summary>
    public int Version { get; private set; }

    public int Count { get { return m_strecken.Count; } }
    public bool IsEmpty { get { return m_strecken.Count == 0; } }

    public IEnumerator<KeyValuePair<string, Strecke>> GetEnumerator()
    {
      return m_strecken.GetEnumerator();
    }
    IEnumerator IEnumerable.GetEnumerator()
    {
      return m_strecken.GetEnumerator();
    }
  }
}

// 8.8.4-osm.65: bisherige Fassung (Strecken aus ZusiBfpl.dll, Verknuepfung durch die Bibliothek):
//using System.Collections;
//using System.Collections.Generic;
//using System.Linq;
//using ZusiCLIProject.FileLibrary.Zusi3;
//using ZusiCLIProject.Routegraph2;
//
//namespace ZusiCLIProject.Routegraph2
//{
//	public class Streckennetz : IEnumerable<KeyValuePair<string, Strecke>>
//    { 
//        public void AddByBuffer(Dictionary<string, Zusi> buffer)
//        {
//            //In dieser Implementierung wird das Linking der Strecken durch die Library erledigt.
//            foreach(var item in buffer)
//            {
//                if (item.Value.Strecken.Length == 1)
//                {
//                    if (m_strecken.TryGetValue(item.Key, out var strecke))
//                    {
//                        if (strecke == item.Value.Strecken[0])
//                            continue;
//                    }
//                    m_strecken.Add(item.Key, item.Value.Strecken[0]);
//				}
//            }
//
//        }
//        public void Clear()
//        {
//			m_strecken.Clear();
//		}
//        public Strecke? Get(string pfad)
//        {
//            if (m_strecken.TryGetValue(pfad, out Strecke? value))
//                return value;
//            else
//                return null;
//        }
//        public string? GetPfad(Strecke strecke)
//        {
//            var itr = m_strecken.Where(delegate (KeyValuePair<string, Strecke> suche) { return suche.Value == strecke; });
//            foreach(var item in itr) { return item.Key; }
//            return null;
//        }
//        public int Count { get { return m_strecken.Count; } }
//        public bool IsEmpty { get { return m_strecken.Count == 0; } }
//
//		private readonly Dictionary<string, Strecke> m_strecken = new (System.StringComparer.InvariantCultureIgnoreCase);
//
//		public IEnumerator<KeyValuePair<string, Strecke>> GetEnumerator()
//		{
//			return m_strecken.GetEnumerator();
//		}
//		IEnumerator IEnumerable.GetEnumerator()
//		{
//			return m_strecken.GetEnumerator();
//		}
//	}
//}
