// routegraphcache.cs - Version: 8.8.7-osm.210 (2026-12-27) - Format 3: Geschwindigkeitsvorgabe je Zeile der Signalmatrix
// routegraphcache.cs - Version: 8.8.7-osm.195 (2026-12-26) - Format 2: Signalmatrix, Register, Vorzugsstrang (Fahrstrassen-Finder)
// routegraphcache.cs - Version: 8.8.4-osm.73 (2026-11-30) - neu: Zwischenspeicher (Cache) pro Streckenmodul fuer den Routegraph
//
// Fuer jede gelesene .st3-Datei wird das Routegraph-Modell (Strecke ohne Fahrstrassen, vor dem Verknuepfen mit
// anderen Modulen) als kompakte Binaerdatei abgelegt:
//   %LOCALAPPDATA%\ZusiStart\RoutegraphCache\<Hash>.rgc
// Beim naechsten Laden wird die Cache-Datei verwendet, wenn Formatversion, Dateipfad, Zusi-Pfad, Datenverzeichnisse,
// Dateigroesse und Aenderungszeit der .st3 uebereinstimmen. Sonst wird die .st3 neu gelesen und der Cache erneuert.
// Geaenderte oder neue Module werden dadurch automatisch neu eingelesen, unveraenderte kommen aus dem Cache.
//
// Aufbau einer Cache-Datei:
//   Kopf (unkomprimiert): "ZSRG", Formatversion, Vollpfad, Zusi-Pfad, Kontext, Dateigroesse, Aenderungszeit (UTC-Ticks)
//   Inhalt (Deflate):     Strecke (UTM, Landschaftsdatei), Elemente, Referenzen; Texte ueber eine Stringtabelle
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace ZusiCLIProject.Routegraph2.Modell
{
  public static class RoutegraphCache
  {
    private static readonly log4net.ILog Log = log4net.LogManager.GetLogger(typeof(RoutegraphCache));

    private const string Kennung = "ZSRG";
    /// <summary>Bei jeder Aenderung am Format oder am Datenmodell erhoehen - alte Cache-Dateien werden dann verworfen.</summary>
    //private const int FormatVersion = 1; // 8.8.7-osm.195
    //private const int FormatVersion = 2; // 8.8.7-osm.195 // 8.8.7-osm.210
    private const int FormatVersion = 3; // 8.8.7-osm.210
    /// <summary>Platzhalter fuer einen Nachfolger, der im Modul nicht existiert (wird beim Laden wieder zu null).</summary>
    private const int FehlendesElement = int.MinValue;

    /// <summary>Cache verwenden (Einstellung RG_Cache, Menue Ansicht -> "Zwischenspeicher verwenden").</summary>
    public static bool Aktiv { get; set; } = true;

    public static string Verzeichnis =>
      Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ZusiStart", "RoutegraphCache");

    /// <summary>Kennzeichnet die Zusi-Installation; aendern sich die Datenverzeichnisse, passt der Cache nicht mehr.</summary>
    public static string Kontext(IEnumerable<string> verzeichnisse) =>
      string.Join("|", verzeichnisse.Select(v => v.TrimEnd('\\', '/').ToLowerInvariant()));

    private static string CacheDatei(string vollpfad, string zusiPfad)
    {
      byte[] hash = SHA1.HashData(Encoding.UTF8.GetBytes(vollpfad.ToLowerInvariant() + "|" + zusiPfad.ToLowerInvariant()));
      return Path.Combine(Verzeichnis, Convert.ToHexString(hash) + ".rgc");
    }

    //-------------------------------------------------------------------
    /// <summary>Liest ein Modul aus dem Cache; null, wenn kein passender Eintrag vorhanden ist.</summary>
    public static Strecke? Lies(string vollpfad, string zusiPfad, string kontext)
    {
      if (!Aktiv)
        return null;
      string datei = CacheDatei(vollpfad, zusiPfad);
      try
      {
        if (!File.Exists(datei))
          return null;
        var quelle = new FileInfo(vollpfad);
        if (!quelle.Exists)
          return null;

        using var fs = new FileStream(datei, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 16);
        using var kopf = new BinaryReader(fs, Encoding.UTF8, leaveOpen: true);
        if (kopf.ReadString() != Kennung || kopf.ReadInt32() != FormatVersion)
          return null;
        if (!string.Equals(kopf.ReadString(), vollpfad, StringComparison.OrdinalIgnoreCase))
          return null;
        if (!string.Equals(kopf.ReadString(), zusiPfad, StringComparison.OrdinalIgnoreCase))
          return null;
        if (kopf.ReadString() != kontext)
          return null;
        if (kopf.ReadInt64() != quelle.Length || kopf.ReadInt64() != quelle.LastWriteTimeUtc.Ticks)
          return null;

        using var ds = new DeflateStream(fs, CompressionMode.Decompress);
        using var bs = new BufferedStream(ds, 1 << 16);
        using var r = new BinaryReader(bs, Encoding.UTF8);
        return LiesInhalt(r, vollpfad, zusiPfad);
      }
      catch (Exception ex)
      {
        // defekte Cache-Datei: verwerfen, das Modul wird neu gelesen
        Log.Debug("Routegraph-Cache: " + zusiPfad + " nicht verwendbar (" + ex.Message + ")");
        try { File.Delete(datei); } catch (Exception) { }
        return null;
      }
    }

    //-------------------------------------------------------------------
    /// <summary>Schreibt ein frisch gelesenes Modul in den Cache (vor dem Verknuepfen im Streckennetz aufrufen).</summary>
    public static void Schreibe(Strecke strecke, string kontext)
    {
      if (!Aktiv)
        return;
      string datei = CacheDatei(strecke.Vollpfad, strecke.Pfad);
      string tmp = datei + "." + Guid.NewGuid().ToString("N") + ".tmp";
      try
      {
        var quelle = new FileInfo(strecke.Vollpfad);
        if (!quelle.Exists)
          return;
        Directory.CreateDirectory(Verzeichnis);
        using (var fs = new FileStream(tmp, FileMode.CreateNew, FileAccess.Write, FileShare.None, 1 << 16))
        {
          using (var kopf = new BinaryWriter(fs, Encoding.UTF8, leaveOpen: true))
          {
            kopf.Write(Kennung);
            kopf.Write(FormatVersion);
            kopf.Write(strecke.Vollpfad);
            kopf.Write(strecke.Pfad);
            kopf.Write(kontext);
            kopf.Write(quelle.Length);
            kopf.Write(quelle.LastWriteTimeUtc.Ticks);
          }
          using var ds = new DeflateStream(fs, CompressionLevel.Fastest);
          using var bs = new BufferedStream(ds, 1 << 16);
          using var w = new BinaryWriter(bs, Encoding.UTF8);
          SchreibeInhalt(w, strecke);
        }
        File.Move(tmp, datei, overwrite: true);
      }
      catch (Exception ex)
      {
        Log.Debug("Routegraph-Cache: " + strecke.Pfad + " nicht gespeichert (" + ex.Message + ")");
        try { if (File.Exists(tmp)) File.Delete(tmp); } catch (Exception) { }
      }
    }

    //-------------------------------------------------------------------
    /// <summary>Loescht alle Cache-Dateien; liefert die Anzahl der geloeschten Dateien.</summary>
    public static int Loesche()
    {
      int anzahl = 0;
      try
      {
        if (!Directory.Exists(Verzeichnis))
          return 0;
        foreach (var f in Directory.EnumerateFiles(Verzeichnis, "*.rgc*"))
        {
          try { File.Delete(f); anzahl++; } catch (Exception) { }
        }
      }
      catch (Exception ex)
      {
        Log.Error("Routegraph-Cache loeschen fehlgeschlagen", ex);
      }
      Log.Info($"Routegraph-Cache geloescht: {anzahl} Dateien");
      return anzahl;
    }

    /// <summary>Groesse des Caches (Anzahl Dateien, Bytes) fuer die Anzeige.</summary>
    public static (int Dateien, long Bytes) Groesse()
    {
      try
      {
        if (!Directory.Exists(Verzeichnis))
          return (0, 0);
        var dateien = new DirectoryInfo(Verzeichnis).GetFiles("*.rgc");
        return (dateien.Length, dateien.Sum(f => f.Length));
      }
      catch (Exception)
      {
        return (0, 0);
      }
    }

    //===================================================================
    // Inhalt schreiben/lesen
    //===================================================================
    private sealed class TextSchreiber
    {
      private readonly Dictionary<string, int> _index = new();
      public void Schreibe(BinaryWriter w, string s)
      {
        if (_index.TryGetValue(s, out int i))
        {
          w.Write7BitEncodedInt(i);
          return;
        }
        i = _index.Count;
        _index[s] = i;
        w.Write7BitEncodedInt(i);
        w.Write(s);
      }
    }

    private sealed class TextLeser
    {
      private readonly List<string> _texte = new();
      public string Lies(BinaryReader r)
      {
        int i = r.Read7BitEncodedInt();
        if (i == _texte.Count)
          _texte.Add(r.ReadString());
        return _texte[i];
      }
    }

    private static void SchreibeInhalt(BinaryWriter w, Strecke strecke)
    {
      var texte = new TextSchreiber();

      w.Write(strecke.LandschaftsDatei != null);
      if (strecke.LandschaftsDatei != null)
        w.Write(strecke.LandschaftsDatei);
      w.Write(strecke.UTMPoint.WE);
      w.Write(strecke.UTMPoint.NS);
      w.Write(strecke.UTMPoint.Zone);

      w.Write7BitEncodedInt(strecke.Streckenelemente.Count);
      foreach (var e in strecke.Streckenelemente)
      {
        w.Write(e.Nummer);
        SchreibeLocation(w, e.GreenLocation);
        SchreibeLocation(w, e.BlueLocation);
        w.Write7BitEncodedInt64(e.Funktionen);
        w.Write(e.Kruemmung);
        w.Write(e.Ueberhoehung);
        texte.Schreibe(w, e.OberbauTyp ?? "");
        w.Write((byte)e.Stromsystem);
        w.Write(e.Drahthoehe);
        w.Write(e.Anschluss);
        w.Write(e.Priotausch); // 8.8.7-osm.195
        SchreibeRichtung(w, e.BlueDirectionInfo, texte);
        SchreibeRichtung(w, e.GreenDirectionInfo, texte);
        // Nachfolger im selben Modul (nach dem Lesen nur in NachfolgerNorm/-Gegen enthalten)
        SchreibeNachfolger(w, e.NachfolgerNorm);
        SchreibeNachfolger(w, e.NachfolgerGegen);
        SchreibeModulNachfolger(w, e.NachNormModul, texte);
        SchreibeModulNachfolger(w, e.NachGegenModul, texte);
      }

      w.Write7BitEncodedInt(strecke.Referenzen.Count);
      foreach (var re in strecke.Referenzen)
      {
        w.Write(re.Nr);
        w.Write(re.ElementNr);
        w.Write(re.StrNorm);
        w.Write(re.Typ);
        texte.Schreibe(w, re.Info ?? "");
      }
    }

    private static Strecke LiesInhalt(BinaryReader r, string vollpfad, string zusiPfad)
    {
      var texte = new TextLeser();
      var strecke = new Strecke { Pfad = zusiPfad, Vollpfad = vollpfad };

      if (r.ReadBoolean())
        strecke.LandschaftsDatei = r.ReadString();
      strecke.UTMPoint = new Strecke.UTM { WE = r.ReadInt32(), NS = r.ReadInt32(), Zone = r.ReadInt32() };

      int anzahl = r.Read7BitEncodedInt();
      strecke.Streckenelemente.Capacity = anzahl;
      for (int i = 0; i < anzahl; i++)
      {
        var e = new Strecke.Element
        {
          Strecke = strecke,
          Nummer = r.ReadInt32(),
          GreenLocation = LiesLocation(r),
          BlueLocation = LiesLocation(r),
          Funktionen = r.Read7BitEncodedInt64(),
          Kruemmung = r.ReadSingle(),
          Ueberhoehung = r.ReadSingle(),
          OberbauTyp = texte.Lies(r),
          Stromsystem = (Strecke.Element.Stromsysteme)r.ReadByte(),
          Drahthoehe = r.ReadSingle(),
          Anschluss = r.ReadInt32(),
          Priotausch = r.ReadBoolean(), // 8.8.7-osm.195
        };
        LiesRichtung(r, e.BlueDirectionInfo, texte);
        LiesRichtung(r, e.GreenDirectionInfo, texte);
        e.NachNormNr = LiesNachfolger(r);
        e.NachGegenNr = LiesNachfolger(r);
        e.NachNormModul = LiesModulNachfolger(r, texte);
        e.NachGegenModul = LiesModulNachfolger(r, texte);
        strecke.Streckenelemente.Add(e);
      }

      int refs = r.Read7BitEncodedInt();
      for (int i = 0; i < refs; i++)
      {
        strecke.Referenzen.Add(new Strecke.Referenz
        {
          Nr = r.ReadInt32(),
          ElementNr = r.ReadInt32(),
          StrNorm = r.ReadBoolean(),
          Typ = r.ReadInt32(),
          Info = texte.Lies(r),
        });
      }

      // Indexieren, Nachfolger und Referenzziele aufloesen - wie nach dem Lesen der .st3
      StreckenLader.Abschliessen(strecke);
      return strecke;
    }

    private static void SchreibeLocation(BinaryWriter w, Location l)
    {
      w.Write(l.X);
      w.Write(l.Y);
      w.Write(l.Z);
    }

    private static Location LiesLocation(BinaryReader r) => new Location(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());

    private static void SchreibeRichtung(BinaryWriter w, Strecke.ElementInfo info, TextSchreiber texte)
    {
      w.Write(info.vMax);
      w.Write(info.Km);
      w.Write7BitEncodedInt(info.Register); // 8.8.7-osm.195
      w.Write7BitEncodedInt(info.Signale.Count);
      foreach (var s in info.Signale)
      {
        texte.Schreibe(w, s.Signalname ?? "");
        texte.Schreibe(w, s.NameBetriebsstelle ?? "");
        texte.Schreibe(w, s.Stellwerk ?? "");
        w.Write7BitEncodedInt(s.SignalTyp);
        // 8.8.7-osm.195: Signalmatrix
        w.Write7BitEncodedInt(s.Flags);
        w.Write((byte)((s.HatErsatzsignal ? 1 : 0) | (s.IstVorsignal ? 2 : 0)));
        w.Write(s.Zielgeschwindigkeit);
        w.Write7BitEncodedInt(s.Zeilen.Length);
        foreach (var z in s.Zeilen)
        {
          w.Write7BitEncodedInt(z.Typ);
          w.Write(z.Geschwindigkeit);
          w.Write(z.Vorgabe); // 8.8.7-osm.210
        }
      }
      // 0 = keine Ereignisliste (null), sonst Anzahl + 1
      w.Write7BitEncodedInt(info.Ereignisse == null ? 0 : info.Ereignisse.Count + 1);
      if (info.Ereignisse != null)
      {
        foreach (var er in info.Ereignisse)
        {
          w.Write7BitEncodedInt(er.Er);
          w.Write(er.Wert);
          texte.Schreibe(w, er.Beschr ?? "");
        }
      }
    }

    private static void LiesRichtung(BinaryReader r, Strecke.ElementInfo info, TextLeser texte)
    {
      info.vMax = r.ReadSingle();
      info.Km = r.ReadDouble();
      info.Register = r.Read7BitEncodedInt(); // 8.8.7-osm.195
      int signale = r.Read7BitEncodedInt();
      for (int i = 0; i < signale; i++)
      {
        //info.Signale.Add(new SignalInfo // 8.8.7-osm.195
        var s = new SignalInfo // 8.8.7-osm.195
        {
          Signalname = texte.Lies(r),
          NameBetriebsstelle = texte.Lies(r),
          Stellwerk = texte.Lies(r),
          SignalTyp = r.Read7BitEncodedInt(),
          Flags = r.Read7BitEncodedInt(), // 8.8.7-osm.195
        };
        // 8.8.7-osm.195: Signalmatrix
        int merkmale = r.ReadByte();
        s.HatErsatzsignal = (merkmale & 1) != 0;
        s.IstVorsignal = (merkmale & 2) != 0;
        s.Zielgeschwindigkeit = r.ReadSingle();
        int zeilen = r.Read7BitEncodedInt();
        if (zeilen > 0)
        {
          s.Zeilen = new SignalZeile[zeilen];
          for (int z = 0; z < zeilen; z++)
            //s.Zeilen[z] = new SignalZeile(r.Read7BitEncodedInt(), r.ReadSingle()); // 8.8.7-osm.210
            s.Zeilen[z] = new SignalZeile(r.Read7BitEncodedInt(), r.ReadSingle(), r.ReadSingle()); // 8.8.7-osm.210
        }
        info.Signale.Add(s);
      }
      int ereignisse = r.Read7BitEncodedInt() - 1;
      if (ereignisse >= 0)
      {
        info.Ereignisse = new List<EreignisInfo>(ereignisse);
        for (int i = 0; i < ereignisse; i++)
          info.Ereignisse.Add(new EreignisInfo { Er = r.Read7BitEncodedInt(), Wert = r.ReadDouble(), Beschr = texte.Lies(r) });
      }
    }

    private static void SchreibeNachfolger(BinaryWriter w, List<Strecke.Element?> nachfolger)
    {
      w.Write7BitEncodedInt(nachfolger.Count);
      foreach (var n in nachfolger)
        w.Write(n?.Nummer ?? FehlendesElement);
    }

    private static List<int>? LiesNachfolger(BinaryReader r)
    {
      int anzahl = r.Read7BitEncodedInt();
      if (anzahl == 0)
        return null;
      var result = new List<int>(anzahl);
      for (int i = 0; i < anzahl; i++)
        result.Add(r.ReadInt32());
      return result;
    }

    private static void SchreibeModulNachfolger(BinaryWriter w, List<(long Nr, string Datei)>? liste, TextSchreiber texte)
    {
      w.Write7BitEncodedInt(liste?.Count ?? 0);
      if (liste == null)
        return;
      foreach (var (nr, datei) in liste)
      {
        w.Write7BitEncodedInt64(nr);
        texte.Schreibe(w, datei ?? "");
      }
    }

    private static List<(long Nr, string Datei)>? LiesModulNachfolger(BinaryReader r, TextLeser texte)
    {
      int anzahl = r.Read7BitEncodedInt();
      if (anzahl == 0)
        return null;
      var result = new List<(long Nr, string Datei)>(anzahl);
      for (int i = 0; i < anzahl; i++)
        result.Add((r.Read7BitEncodedInt64(), texte.Lies(r)));
      return result;
    }
  }
}
