// ZusiDatenbank.cs - Version: 8.8.7-osm.231 (2026-12-30) - neu: Adressen der Zusi-Datenbank an einer Stelle, Zugstart nur von deren Seiten (Fund 30)
using System;

namespace ZusiStart.Miscellaneous
{
  /// <summary>Adressen der Zusi-Datenbank (zusidatenbank.de) und Pruefung, ob eine Seite dazu gehoert.</summary>
  public static class ZusiDatenbank
  {
    public const string Basis = "https://zusidatenbank.de/";
    public const string Startseite = Basis + "?zusistart";

    /// <summary>
    /// true, wenn die Adresse eine verschluesselt geladene Seite der Zusi-Datenbank ist.
    /// Zu pruefen ist die angezeigte Seite, nicht der Startlink: der lautet "//fpndatei=...?zugstart=..." und nennt keinen Rechner.
    /// </summary>
    public static bool IstSeite(string? adresse)
    {
      return Uri.TryCreate(adresse, UriKind.Absolute, out var uri)
             && uri.Scheme == Uri.UriSchemeHttps
             && (uri.Host.Equals("zusidatenbank.de", StringComparison.OrdinalIgnoreCase)
                 || uri.Host.EndsWith(".zusidatenbank.de", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Stellt die Vorgaben frueherer Versionen auf die heutige Startseite um; eigene Adressen bleiben.</summary>
    public static string? Umgestellt(string? adresse)
    {
      return adresse is "https://www.zusidatenbank.de" or "http://zusidatenbank.de/?zusistart" ? Startseite : adresse;
    }
  }
}
