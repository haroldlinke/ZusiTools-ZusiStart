// OsmBackgroundLayer.cs
// Version: 8.8.6-osm.177 (2026-12-19) - ZeichneKacheln(): geladene Kacheln fuer den Export in ein Bild zeichnen
// Version: 8.8.4-osm.65 (2026-11-28) - Datenmodell Routegraph2.Modell (ZusiKlassenlib2) statt ZusiBfpl.dll
// Version: 8.8.4-osm.5 (2026-11-24) - Kacheln als Dreiecksnetz verzerrt (keine Luecken mehr bei kleinen Zoomstufen)
// Version: 8.8.4-osm.1 (2026-11-23) - neu: OpenStreetMap-Hintergrund fuer den Routegraph
//
// Die Kacheln werden direkt in die StreckeScene gelegt, also im selben Koordinatensystem wie die
// Gleise (Meter relativ zum UTM-Referenzpunkt der Szene, x = Ost, y = Nord). Jede Kachel bekommt
// ein Dreiecksnetz; jedes Dreieck wird exakt affin abgebildet (Web-Mercator -> lat/lon -> UTM).  // 8.8.4-osm.5
// Dadurch stimmen Meridiankonvergenz (Drehung) und Massstab, und Zoomen/Drehen der Ansicht wirkt
// automatisch auch auf die Karte.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
//using ZusiCLIProject.FileLibrary.Zusi3; // 8.8.4-osm.65
using ZusiCLIProject.Routegraph2.Modell; // 8.8.4-osm.65

namespace ZusiCLIProject.Routegraph2
{
  public sealed class OsmBackgroundLayer : Canvas
  {
    private const int TileSize = 256;
    private const int MinZoom = 3;
    private const int MaxZoom = 19;
    private const int MaxTiles = 300;  // Schutz gegen zu viele Kacheln auf einmal

    private readonly int _zone;
    private readonly double _refEasting;
    private readonly double _refNorthing;
    private readonly Rect _area;
    private readonly double _latCenter;
    private readonly ITileProvider _provider;

    private readonly Dictionary<(int z, int x, int y), FrameworkElement> _tiles = new(); // 8.8.4-osm.5: war Image
    private readonly Dictionary<(int z, int x, int y), CancellationTokenSource> _loading = new();
    private HashSet<(int z, int x, int y)> _wanted = new();
    private readonly HashSet<(int z, int x, int y)> _pending = new();

    /// <summary>Zuschlag auf die automatisch gewaehlte Zoomstufe (z.B. +1 fuer schaerfere Karte).</summary>
    public int ZoomOffset { get; set; } = 0;

    public bool IsUsable => _zone >= 1 && _zone <= 60 && !_area.IsEmpty && _area.Width > 0 && _area.Height > 0;

    public OsmBackgroundLayer(Strecke.UTM refPunkt, Rect area, ITileProvider provider)
    {
      _zone = refPunkt.Zone;
      _refEasting = refPunkt.WE * 1000.0;
      _refNorthing = refPunkt.NS * 1000.0;
      _area = area;
      _provider = provider;

      IsHitTestVisible = false;
      Clip = new RectangleGeometry(area);
      // verhindert feine Haarlinien zwischen benachbarten Kacheln
      RenderOptions.SetEdgeMode(this, EdgeMode.Aliased);

      if (IsUsable)
        SceneToLatLon(area.X + area.Width / 2, area.Y + area.Height / 2, out _latCenter, out _);
    }

    // ---------------------------------------------------------------- Koordinaten

    private void SceneToLatLon(double x, double y, out double lat, out double lon)
    {
      global::UTM.UtmToLatLon(x + _refEasting, y + _refNorthing, _zone, 0, out lat, out lon);
    }

    private Point LatLonToScene(double lat, double lon)
    {
      global::UTM.LatLonToUtm(lat, lon, _zone, out double e, out double n);
      return new Point(e - _refEasting, n - _refNorthing);
    }

    // 8.8.4-osm.5: double statt int, damit auch Punkte innerhalb einer Kachel berechnet werden koennen
    private static double TileXToLon(double x, int z) => x / (1 << z) * 360.0 - 180.0;

    private static double TileYToLat(double y, int z)
    {
      double n = Math.PI * (1.0 - 2.0 * y / (1 << z));
      return Math.Atan(Math.Sinh(n)) * 180.0 / Math.PI;
    }

    private static int LonToTileX(double lon, int z) =>
      Math.Clamp((int)Math.Floor((lon + 180.0) / 360.0 * (1 << z)), 0, (1 << z) - 1);

    private static int LatToTileY(double lat, int z)
    {
      double r = lat * Math.PI / 180.0;
      double y = (1.0 - Math.Log(Math.Tan(r) + 1.0 / Math.Cos(r)) / Math.PI) / 2.0 * (1 << z);
      return Math.Clamp((int)Math.Floor(y), 0, (1 << z) - 1);
    }

    // ---------------------------------------------------------------- Aktualisierung

    /// <param name="visibleScene">sichtbarer Bereich in Szenenkoordinaten (Meter)</param>
    /// <param name="metersPerDip">Meter pro Bildschirmpunkt (geraeteunabhaengig)</param>
    public void Update(Rect visibleScene, double metersPerDip)
    {
      if (!IsUsable || metersPerDip <= 0 || double.IsNaN(metersPerDip) || double.IsInfinity(metersPerDip))
        return;

      var vis = Rect.Intersect(visibleScene, _area);
      if (vis.IsEmpty || vis.Width <= 0 || vis.Height <= 0)
        return;

      // Zoomstufe so waehlen, dass ein Kachelpixel etwa einem Bildschirmpunkt entspricht
      double mercatorMetersPerPixelZ0 = 156543.03392804097 * Math.Cos(_latCenter * Math.PI / 180.0);
      int z = (int)Math.Round(Math.Log2(mercatorMetersPerPixelZ0 / metersPerDip)) + ZoomOffset;
      z = Math.Clamp(z, MinZoom, MaxZoom);

      // lat/lon-Huelle des sichtbaren Bereichs (Ecken + Kantenmitten, da UTM-Kanten in lat/lon leicht gekruemmt sind)
      double minLat = double.MaxValue, maxLat = double.MinValue, minLon = double.MaxValue, maxLon = double.MinValue;
      foreach (var fx in new[] { 0.0, 0.5, 1.0 })
        foreach (var fy in new[] { 0.0, 0.5, 1.0 })
        {
          SceneToLatLon(vis.X + fx * vis.Width, vis.Y + fy * vis.Height, out double lat, out double lon);
          minLat = Math.Min(minLat, lat); maxLat = Math.Max(maxLat, lat);
          minLon = Math.Min(minLon, lon); maxLon = Math.Max(maxLon, lon);
        }

      int x0, x1, y0, y1;
      while (true)
      {
        x0 = LonToTileX(minLon, z); x1 = LonToTileX(maxLon, z);
        y0 = LatToTileY(maxLat, z); y1 = LatToTileY(minLat, z);
        if ((long)(x1 - x0 + 1) * (y1 - y0 + 1) <= MaxTiles || z <= MinZoom)
          break;
        z--;
      }

      var wanted = new HashSet<(int z, int x, int y)>();
      for (int x = x0; x <= x1; x++)
        for (int y = y0; y <= y1; y++)
          wanted.Add((z, x, y));

      if (wanted.SetEquals(_wanted))
        return;
      _wanted = wanted;

      // nicht mehr benoetigte Ladevorgaenge abbrechen
      foreach (var key in _loading.Keys.Where(k => !_wanted.Contains(k)).ToList())
      {
        _loading[key].Cancel();
        _loading.Remove(key);
      }

      _pending.Clear();
      // von der Bildmitte aus laden, damit das Wichtigste zuerst erscheint
      double cx = (x0 + x1) / 2.0, cy = (y0 + y1) / 2.0;
      foreach (var key in _wanted.OrderBy(k => Math.Abs(k.x - cx) + Math.Abs(k.y - cy)))
      {
        if (_tiles.ContainsKey(key))
          continue;
        _pending.Add(key);
        if (!_loading.ContainsKey(key))
          LoadTile(key);
      }

      if (_pending.Count == 0)
        RemoveUnwantedTiles();
    }

    private async void LoadTile((int z, int x, int y) key)
    {
      var cts = new CancellationTokenSource();
      _loading[key] = cts;
      BitmapImage? bmp = null;
      try
      {
        bmp = await _provider.GetTileAsync(key.z, key.x, key.y, cts.Token);
      }
      catch (OperationCanceledException) { }
      catch (Exception ex)
      {
        System.Diagnostics.Debug.WriteLine($"OSM-Kachel {key} konnte nicht geladen werden: {ex.Message}");
      }

      // wir sind wieder im UI-Thread
      if (_loading.TryGetValue(key, out var current) && current == cts)
        _loading.Remove(key);
      cts.Dispose();

      if (bmp != null && _wanted.Contains(key) && !_tiles.ContainsKey(key))
      {
        var tile = CreateTileElement(key, bmp); // 8.8.4-osm.5: war CreateTileImage
        _tiles[key] = tile;
        Children.Add(tile);
      }

      // alte Kacheln (andere Zoomstufe) erst entfernen, wenn die neuen da sind -> kein Flackern
      if (_pending.Remove(key) && _pending.Count == 0)
        RemoveUnwantedTiles();
    }

    // 8.8.4-osm.5: ersetzt CreateTileImage(). Die Kachel wird in k x k Zellen mit je zwei Dreiecken zerlegt.
    // Jedes Dreieck bekommt seine exakte affine Abbildung Pixel -> Szene. Benachbarte Kacheln teilen sich
    // die Randpunkte, daher entstehen keine Luecken; die Kruemmung der Projektion wird stueckweise angenaehert.
    private FrameworkElement CreateTileElement((int z, int x, int y) key, BitmapSource bmp)
    {
      // Kantenlaenge der Kachel in Metern -> Unterteilung so waehlen, dass eine Zelle hoechstens ca. 8 km gross ist
      double kachelMeter = 40075016.686 * Math.Cos(_latCenter * Math.PI / 180.0) / (1 << key.z);
      int k = Math.Clamp((int)Math.Ceiling(kachelMeter / 8000.0), 1, 16);

      var pix = new Point[k + 1, k + 1];
      var scene = new Point[k + 1, k + 1];
      for (int i = 0; i <= k; i++)
      {
        double lon = TileXToLon(key.x + (double)i / k, key.z);
        for (int j = 0; j <= k; j++)
        {
          double lat = TileYToLat(key.y + (double)j / k, key.z);
          pix[i, j] = new Point((double)TileSize * i / k, (double)TileSize * j / k);
          scene[i, j] = LatLonToScene(lat, lon);
        }
      }

      var parts = new List<(Transform, Geometry)>(2 * k * k);
      for (int i = 0; i < k; i++)
        for (int j = 0; j < k; j++)
        {
          AddTriangle(parts, pix[i, j], pix[i + 1, j], pix[i, j + 1], scene[i, j], scene[i + 1, j], scene[i, j + 1]);
          AddTriangle(parts, pix[i + 1, j], pix[i + 1, j + 1], pix[i, j + 1], scene[i + 1, j], scene[i + 1, j + 1], scene[i, j + 1]);
        }

      var element = new TileElement(bmp, parts);
      Panel.SetZIndex(element, key.z);  // feinere Zoomstufe liegt oben
      return element;
    }

    /// <summary>Affine Abbildung, die das Pixeldreieck (a,b,c) exakt auf das Szenendreieck (A,B,C) abbildet.</summary>
    private static void AddTriangle(List<(Transform, Geometry)> parts, Point a, Point b, Point c, Point A, Point B, Point C)
    {
      Vector u = b - a, v = c - a;   // Pixel
      Vector U = B - A, V = C - A;   // Szene
      double det = u.X * v.Y - v.X * u.Y;
      if (Math.Abs(det) < 1e-12)
        return;
      // Inverse von [u v]
      double i00 = v.Y / det, i01 = -v.X / det, i10 = -u.Y / det, i11 = u.X / det;
      // L = [U V] * inv([u v])
      double l00 = U.X * i00 + V.X * i10, l01 = U.X * i01 + V.X * i11;
      double l10 = U.Y * i00 + V.Y * i10, l11 = U.Y * i01 + V.Y * i11;
      double ox = A.X - (l00 * a.X + l01 * a.Y);
      double oy = A.Y - (l10 * a.X + l11 * a.Y);
      // WPF: x' = x*M11 + y*M21 + OffsetX ; y' = x*M12 + y*M22 + OffsetY
      var transform = new MatrixTransform(new Matrix(l00, l10, l01, l11, ox, oy));
      transform.Freeze();

      var clip = new StreamGeometry();
      using (var ctx = clip.Open())
      {
        ctx.BeginFigure(a, true, true);
        ctx.LineTo(b, false, false);
        ctx.LineTo(c, false, false);
      }
      clip.Freeze();
      parts.Add((transform, clip));
    }

    /// <summary>8.8.4-osm.5: Zeichnet eine Kachel stueckweise (Dreiecke) in Szenenkoordinaten.</summary>
    private sealed class TileElement : FrameworkElement
    {
      private readonly BitmapSource _bmp;
      private readonly List<(Transform transform, Geometry clip)> _parts;
      private static readonly Rect s_tileRect = new(0, 0, TileSize, TileSize);

      public TileElement(BitmapSource bmp, List<(Transform, Geometry)> parts)
      {
        _bmp = bmp;
        _parts = parts;
        IsHitTestVisible = false;
        RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.HighQuality);
      }

      protected override void OnRender(DrawingContext dc)
      {
        Zeichne(dc); // 8.8.6-osm.177
      }

      public void Zeichne(DrawingContext dc) // 8.8.6-osm.177: auch fuer den Export
      {
        foreach (var (transform, clip) in _parts)
        {
          dc.PushTransform(transform);  // Pixel -> Szene
          dc.PushClip(clip);            // Clip in Pixelkoordinaten (nach PushTransform)
          dc.DrawImage(_bmp, s_tileRect);
          dc.Pop();
          dc.Pop();
        }
      }
    }

    /// <summary>8.8.6-osm.177: Alle geladenen Kacheln in Ebenen-Koordinaten zeichnen (mit Beschnitt auf den Kartenbereich), z. B. fuer den Export.</summary>
    public void ZeichneKacheln(DrawingContext dc) // 8.8.6-osm.177
    {
      dc.PushClip(new RectangleGeometry(_area)); // 8.8.6-osm.177
      foreach (var kachel in _tiles.Values.OfType<TileElement>()) // 8.8.6-osm.177
      {
        Matrix m = Matrix.Identity; // 8.8.6-osm.177
        try // 8.8.6-osm.177
        {
          if (kachel.TransformToAncestor(this) is Transform t) m = t.Value; // 8.8.6-osm.177
        }
        catch (InvalidOperationException) // 8.8.6-osm.177
        {
          continue; // 8.8.6-osm.177
        }
        dc.PushTransform(new MatrixTransform(m)); // 8.8.6-osm.177
        kachel.Zeichne(dc); // 8.8.6-osm.177
        dc.Pop(); // 8.8.6-osm.177
      }
      dc.Pop(); // 8.8.6-osm.177
    }

    private void RemoveUnwantedTiles()
    {
      foreach (var key in _tiles.Keys.Where(k => !_wanted.Contains(k)).ToList())
      {
        Children.Remove(_tiles[key]);
        _tiles.Remove(key);
      }
    }

    /// <summary>Alle Ladevorgaenge abbrechen und Kacheln verwerfen (z.B. beim Neuaufbau der Szene).</summary>
    public void Clear()
    {
      foreach (var cts in _loading.Values)
        cts.Cancel();
      _loading.Clear();
      _pending.Clear();
      _wanted.Clear();
      _tiles.Clear();
      Children.Clear();
    }
  }
}
