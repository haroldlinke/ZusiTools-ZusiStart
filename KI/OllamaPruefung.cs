// OllamaPruefung.cs - Version: 8.8.4-osm.35 (2026-11-26) - neu: prueft, ob Ollama laeuft und das Modell vorhanden ist
// Name:        OllamaPruefung.cs
// Path:        KI/OllamaPruefung.cs
// Author:      Harold Linke
// History of Change:
//   8.8.4-osm.35  2026-11-26  neu

using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;

namespace ZusiStart.KI
{
  /// <summary>Ergebnis der Pruefung, ob die KI-Suche benutzt werden kann.</summary>
  public enum OllamaZustand
  {
    Unbekannt,
    NichtGefunden,   // Ollama antwortet nicht (nicht installiert oder nicht gestartet)
    ModellFehlt,     // Ollama laeuft, aber das benoetigte Sprachmodell ist nicht geladen
    Bereit
  }

  public class OllamaErgebnis
  {
    public OllamaZustand Zustand { get; set; } = OllamaZustand.Unbekannt;
    public List<string> Modelle { get; set; } = new();
    public string? Fehler { get; set; }
  }

  /// <summary>
  /// Prueft ueber die lokale Ollama-Schnittstelle (http://localhost:11434/api/tags),
  /// ob Ollama laeuft und ob das von ZusiLocalKiEngine benutzte Modell vorhanden ist.
  /// </summary>
  public static class OllamaPruefung
  {
    private static readonly ILog _log = LogManager.GetLogger(typeof(OllamaPruefung));

    /// <summary>Modell, das ZusiLocalKiEngine verwendet (siehe OllamaPsudoFunctionCalling.cs).</summary>
    public const string Modell = "llama3:8b";
    public const string Adresse = "http://localhost:11434";
    public const string DownloadSeite = "https://ollama.com/download";
    public const string ModellBefehl = "ollama pull " + Modell;

    public static OllamaErgebnis LetztesErgebnis { get; private set; } = new();

    private static readonly HttpClient _http = new HttpClient { BaseAddress = new Uri(Adresse) };

    public static async System.Threading.Tasks.Task<OllamaErgebnis> PruefeAsync()
    {
      var erg = new OllamaErgebnis();
      try
      {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));
        using var resp = await _http.GetAsync("/api/tags", cts.Token).ConfigureAwait(false);
        if (!resp.IsSuccessStatusCode)
        {
          erg.Zustand = OllamaZustand.NichtGefunden;
          erg.Fehler = "HTTP " + (int)resp.StatusCode;
        }
        else
        {
          string json = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
          using var doc = JsonDocument.Parse(json);
          if (doc.RootElement.TryGetProperty("models", out var models) && models.ValueKind == JsonValueKind.Array)
          {
            foreach (var m in models.EnumerateArray())
            {
              if (m.TryGetProperty("name", out var n) && n.GetString() is string name)
                erg.Modelle.Add(name);
            }
          }
          erg.Zustand = erg.Modelle.Any(n => string.Equals(n, Modell, StringComparison.OrdinalIgnoreCase))
              ? OllamaZustand.Bereit
              : OllamaZustand.ModellFehlt;
        }
      }
      catch (Exception ex)
      {
        // Verbindung abgelehnt / Zeitueberschreitung: Ollama nicht installiert oder nicht gestartet
        erg.Zustand = OllamaZustand.NichtGefunden;
        erg.Fehler = ex.Message;
      }
      _log.Debug($"OllamaPruefung: {erg.Zustand} ({string.Join(", ", erg.Modelle)}) {erg.Fehler}");
      LetztesErgebnis = erg;
      return erg;
    }

    /// <summary>Kurzer Text fuer die Statuszeile.</summary>
    public static string StatusText(OllamaErgebnis erg) => erg.Zustand switch
    {
      OllamaZustand.Bereit => "KI bereit (Ollama, Modell " + Modell + ")",
      OllamaZustand.ModellFehlt => "Ollama läuft, aber das Modell " + Modell + " fehlt",
      OllamaZustand.NichtGefunden => "Ollama wurde nicht gefunden",
      _ => "Prüfe Ollama …"
    };
  }
}
