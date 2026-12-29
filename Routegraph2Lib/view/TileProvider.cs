// TileProvider.cs
// Version: 8.8.7-osm.225 (2026-12-29) - Kartenspeicher auf der Platte begrenzt (Issue 93)
// Version: 8.8.4-osm.2 (2026-11-23) - Abbruch beim Zoomen ohne OperationCanceledException
// Version: 8.8.4-osm.1 (2026-11-23) - OsmTileProvider (Download + Platten-Cache) ergaenzt, Interface nullable/cancelbar
using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

public interface ITileProvider
{
  Task<BitmapImage?> GetTileAsync(int z, int x, int y, CancellationToken ct = default);
}

public class FileTileProvider : ITileProvider
{
  private readonly string _basePath;

  public FileTileProvider(string basePath)
  {
    _basePath = basePath;
  }

  public async Task<BitmapImage?> GetTileAsync(int z, int x, int y, CancellationToken ct = default)
  {
    string path = Path.Combine(_basePath, z.ToString(), x.ToString(), $"{y}.png");
    if (!File.Exists(path)) return null;

    var bmp = new BitmapImage();
    bmp.BeginInit();
    bmp.CacheOption = BitmapCacheOption.OnLoad;
    bmp.UriSource = new Uri(path);
    bmp.EndInit();
    bmp.Freeze();
    return await Task.FromResult(bmp);
  }
}

/// <summary>
/// Laedt Slippy-Map-Kacheln (Standard: tile.openstreetmap.org) und legt sie im lokalen Cache ab.
/// Beachtet die OSM Tile Usage Policy: eigener User-Agent, max. 2 parallele Verbindungen,
/// lokaler Cache (Kacheln werden erst nach CacheMaxAge erneut geladen; offline wird der alte Stand genutzt).
/// </summary>
public sealed class OsmTileProvider : ITileProvider
{
  public const string DefaultUrlTemplate = "https://tile.openstreetmap.org/{z}/{x}/{y}.png";

  private static readonly HttpClient s_http = CreateHttpClient();
  private static readonly SemaphoreSlim s_throttle = new(2);

  private static OsmTileProvider? s_default;
  //public static OsmTileProvider Default => s_default ??= new OsmTileProvider(DefaultUrlTemplate, // 8.8.7-osm.225
    //Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ZusiStart", "OsmTileCache")); // 8.8.7-osm.225
  public static OsmTileProvider Default => s_default ??= ErzeugeStandard(); // 8.8.7-osm.225

  private const long PlattenCacheMax = 300L * 1024 * 1024; // 300 MB // 8.8.7-osm.225

  private static OsmTileProvider ErzeugeStandard() // 8.8.7-osm.225
  { // 8.8.7-osm.225
    string ordner = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ZusiStart", "OsmTileCache"); // 8.8.7-osm.225
    // einmal je Programmlauf im Hintergrund aufraeumen, erst nach dem Aufbau der Karte
    _ = Task.Run(async () => // 8.8.7-osm.225
    { // 8.8.7-osm.225
      await Task.Delay(TimeSpan.FromSeconds(30)); // 8.8.7-osm.225
      int anzahl = KachelCache.Begrenze(ordner, PlattenCacheMax); // 8.8.7-osm.225
      if (anzahl > 0) // 8.8.7-osm.225
        log4net.LogManager.GetLogger(typeof(OsmTileProvider)).Info($"Kartenspeicher begrenzt: {anzahl} alte Kacheln geloescht"); // 8.8.7-osm.225
    }); // 8.8.7-osm.225
    return new OsmTileProvider(DefaultUrlTemplate, ordner); // 8.8.7-osm.225
  } // 8.8.7-osm.225

  private readonly string _urlTemplate;
  private readonly string _cacheDir;

  // Speicher-Cache, damit ein Neuaufbau der Szene (z.B. Visualisierung wechseln) die Kacheln sofort wieder hat
  private const int MemoryCacheMax = 600;
  private readonly System.Collections.Concurrent.ConcurrentDictionary<(int, int, int), BitmapImage> _memCache = new();

  public TimeSpan CacheMaxAge { get; set; } = TimeSpan.FromDays(14);

  public OsmTileProvider(string urlTemplate, string cacheDir)
  {
    _urlTemplate = urlTemplate;
    _cacheDir = cacheDir;
  }

  private static HttpClient CreateHttpClient()
  {
    var handler = new SocketsHttpHandler { MaxConnectionsPerServer = 2 };
    var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(20) };
    string version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "1.0";
    client.DefaultRequestHeaders.UserAgent.ParseAdd($"ZusiStart/{version} (+https://zusi-tools.de/zusistart.html)");
    return client;
  }

  // 8.8.4-osm.2: Abbruch (beim Zoomen/Verschieben normal) wirft keine Ausnahme mehr, sondern liefert null
  public async Task<BitmapImage?> GetTileAsync(int z, int x, int y, CancellationToken ct = default)
  {
    if (_memCache.TryGetValue((z, x, y), out var cached))
      return cached;
    if (ct.IsCancellationRequested)
      return null;

    string file = Path.Combine(_cacheDir, z.ToString(), x.ToString(), y + ".png");
    var fi = new FileInfo(file);
    byte[]? data = null;

    if (fi.Exists && DateTime.UtcNow - fi.LastWriteTimeUtc < CacheMaxAge)
      data = await TryReadAsync(file);

    if (data == null)
    {
      // Warteschlange: max. 2 gleichzeitige Downloads. Abbruch beim Warten -> einfach aufgeben.
      bool acquired = await s_throttle.WaitAsync(Timeout.Infinite, ct).ContinueWith(
        t => t.Status == TaskStatus.RanToCompletion && t.Result,
        CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
      if (!acquired)
        return null;

      try
      {
        if (ct.IsCancellationRequested)
          return null;
        string url = _urlTemplate.Replace("{z}", z.ToString()).Replace("{x}", x.ToString()).Replace("{y}", y.ToString());
        data = await DownloadAsync(url, ct);
        if (data != null)
        {
          try
          {
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            await File.WriteAllBytesAsync(file, data);
          }
          catch (IOException) { /* Cache ist optional */ }
          catch (UnauthorizedAccessException) { }
        }
        else if (!ct.IsCancellationRequested && fi.Exists)
        {
          // offline/Serverfehler/Timeout: veraltete Cache-Kachel ist besser als keine
          data = await TryReadAsync(file);
        }
      }
      finally
      {
        s_throttle.Release();
      }
    }

    if (data == null || ct.IsCancellationRequested)
      return null;

    var result = await Task.Run<BitmapImage?>(() =>
    {
      try
      {
        var bmp = new BitmapImage();
        bmp.BeginInit();
        bmp.CacheOption = BitmapCacheOption.OnLoad;
        bmp.StreamSource = new MemoryStream(data);
        bmp.EndInit();
        bmp.Freeze();
        return bmp;
      }
      catch (Exception)
      {
        try { File.Delete(file); } catch { }  // defekte Cache-Datei entfernen
        return null;
      }
    });

    if (result != null)
    {
      if (_memCache.Count >= MemoryCacheMax)
        _memCache.Clear();
      _memCache[(z, x, y)] = result;
    }
    return result;
  }

  /// <summary>Laedt die Kachel; liefert null bei Abbruch, Timeout oder Netzfehler (keine Ausnahme).</summary>
  private static async Task<byte[]?> DownloadAsync(string url, CancellationToken ct)
  {
    try
    {
      using var response = await s_http.GetAsync(url, ct);
      if (!response.IsSuccessStatusCode)
        return null;
      return await response.Content.ReadAsByteArrayAsync(ct);
    }
    catch (OperationCanceledException) { return null; }   // Abbruch oder Timeout
    catch (HttpRequestException) { return null; }          // offline / DNS / Verbindungsfehler
  }

  private static async Task<byte[]?> TryReadAsync(string file)
  {
    try { return await File.ReadAllBytesAsync(file); }
    catch (IOException) { return null; }
    catch (UnauthorizedAccessException) { return null; }
  }
}
