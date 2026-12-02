// VehicleCache.cs - Version: 8.8.4-osm.44 (2026-11-27) - jede Fahrzeugdatei wird nur einmal gelesen, auch wenn viele Threads sie gleichzeitig anfordern (Lazy)
using Sovoma;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using ZusiKlassenLib2.Common;

namespace ZusiKlassenLib2.Vehicle
{
  public class VehicleCache : Singleton<VehicleCache>, ISingletonBase
  {
    //private readonly ConcurrentDictionary<string, Fahrzeug> _cache = // 8.8.4-osm.44
    //    new(StringComparer.OrdinalIgnoreCase);
    // 8.8.4-osm.44: Lazy pro Datei - beim parallelen Laden der Zuege lasen bisher mehrere Threads dieselbe .fzg-Datei
    //   gleichzeitig ein (Cache noch leer), nur eine Kopie wurde behalten. Jetzt liest genau ein Thread, die anderen warten.
    private readonly ConcurrentDictionary<string, Lazy<Fahrzeug>> _cache =
        new(StringComparer.OrdinalIgnoreCase);

    //---------------------------------------------------------------------
    internal static void Add(string path, Fahrzeug fahrzeug)
    {
      Instance.Add_impl(path, fahrzeug);
    }

    //---------------------------------------------------------------------
    public static Fahrzeug GetFahrzeug(Datei datei)
    {
      return Instance.GetFahrzeug_impl(datei);
    }

    //---------------------------------------------------------------------
    public static Fahrzeug GetFahrzeug(string fullPath)
    {
      return Instance.GetFahrzeug_impl(fullPath);
    }

    //---------------------------------------------------------------------
    public void Initialize()
    { }

    //---------------------------------------------------------------------
    internal static void RemoveFahrzeug(string path)
    {
      Instance.RemoveFahrzeug_impl(path);
    }

    //---------------------------------------------------------------------
    private void Add_impl(string path, Fahrzeug fahrzeug)
    {
      if (string.IsNullOrEmpty(path)) return;
      // allow replacement; do not add null values
      if (fahrzeug is null)
        _cache.TryRemove(path, out _);
      else
        //_cache[path] = fahrzeug; // 8.8.4-osm.44
        _cache[path] = new Lazy<Fahrzeug>(fahrzeug); // 8.8.4-osm.44: bereits gelesenes Fahrzeug
    }

    //---------------------------------------------------------------------
    private Fahrzeug GetFahrzeug_impl(Datei datei)
    {
      return GetFahrzeug_impl(datei.FullPath);
    }

    //---------------------------------------------------------------------
    private Fahrzeug GetFahrzeug_impl(string path)
    {
      if (string.IsNullOrEmpty(path)) return null;

      // ConcurrentDictionary uses a case-insensitive comparer,
      // so no explicit ToLowerInvariant required.
      // 8.8.4-osm.44: bisher (mehrfaches gleichzeitiges Lesen moeglich):
      //if (_cache.TryGetValue(path, out var existing))
      //  return existing;
      //// parse outside dictionary operations to avoid storing nulls
      //var fd = new FahrzeugDatei(path);
      //fd.Parse();
      //if (fd.Root == null)
      //  return null;
      //// ensure only one thread stores the parsed object
      //return _cache.GetOrAdd(path, fd.Root);

      var lazy = _cache.GetOrAdd(path, p => new Lazy<Fahrzeug>(() =>
      {
        var fd = new FahrzeugDatei(p);
        fd.Parse();
        return fd.Root;
      }, System.Threading.LazyThreadSafetyMode.ExecutionAndPublication));

      Fahrzeug fahrzeug;
      try
      {
        fahrzeug = lazy.Value;
      }
      catch
      {
        // Fehler nicht dauerhaft merken: beim naechsten Aufruf erneut versuchen (wie bisher)
        _cache.TryRemove(new System.Collections.Generic.KeyValuePair<string, Lazy<Fahrzeug>>(path, lazy));
        throw;
      }
      if (fahrzeug == null)
      {
        // wie bisher keine null-Werte im Cache halten
        _cache.TryRemove(new System.Collections.Generic.KeyValuePair<string, Lazy<Fahrzeug>>(path, lazy));
      }
      return fahrzeug;
    }

    //---------------------------------------------------------------------
    private void RemoveFahrzeug_impl(string path)
    {
      if (!string.IsNullOrEmpty(path))
      {
        _cache.TryRemove(path, out _);
      }
    }
  }
}