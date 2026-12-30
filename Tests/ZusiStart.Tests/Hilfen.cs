// Hilfen.cs - Version: 8.8.7-osm.226 (2026-12-29) - neu: Ersatz fuer Meldungsfenster und Uebersetzung, Ordner fuer Testdateien
namespace ZusiStart.Data
{
  internal static class LocalizationManager
  {
    public static string Translate(string text) => text;
  }
}

namespace ZusiStart.Miscellaneous
{
  /// <summary>Ersatz fuer das Meldungsfenster: merkt sich die Texte.</summary>
  internal static class Meldung
  {
    public static readonly List<string> Texte = new();
    public static void Zeige(string text, Exception? ex = null)
    {
      lock (Texte)
        Texte.Add(text);
    }
  }
}

namespace ZusiStart.Tests
{
  /// <summary>Eigener Ordner je Test, wird danach geloescht.</summary>
  public abstract class MitOrdner : IDisposable
  {
    protected string Ordner { get; } = Directory.CreateTempSubdirectory("ZusiStartTest").FullName;
    protected string Datei(params string[] teile) => Path.Combine(teile.Prepend(Ordner).ToArray());
    public void Dispose() => Directory.Delete(Ordner, recursive: true);
  }
}
