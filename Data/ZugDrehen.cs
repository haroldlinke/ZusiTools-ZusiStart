// ZugDrehen.cs - Version: 8.8.7-osm.252 (2027-01-02) - neu: Zugverband fuer den Beginn nach einem Fuehrerstandswechsel umdrehen
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using ZusiCLIProject.Routegraph2.Modell;

namespace ZusiStart.Data
{
  /// <summary>
  /// Dreht den Zugverband einer Zugdatei: Das letzte Fahrzeug faehrt voraus, und jedes Fahrzeug steht andersherum.
  /// So steht ein Wendezug da, der den Fuehrerstand gewechselt hat.
  /// </summary>
  public static class ZugDrehen
  {
    private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(typeof(ZugDrehen));

    /// <param name="lade">liest eine Datei mit einem Zugverband (Zusi-Pfad); ohne Angabe aus den Zusi-Daten</param>
    /// <returns>false = nicht moeglich, der Zug bleibt dann unveraendert</returns>
    public static bool Drehe(XElement zug, Func<string, XDocument?>? lade = null)
    {
      var gruppen = zug.Elements("FahrzeugVarianten").ToList();
      try
      {
        var gedreht = gruppen.Select(g => Gedreht(g, lade ?? LadeDatei)).ToList();
        for (int i = 0; i < gruppen.Count; i++)
          gruppen[i].ReplaceWith(gedreht[i]);
        _log.Info($"Zug {(string?)zug.Attribute("Gattung")} {(string?)zug.Attribute("Nummer")}: Zugverband gedreht");
        return gruppen.Count > 0;
      }
      catch (Exception ex) // die Fahrt klappt auch falsch herum
      {
        _log.Error($"Zug {(string?)zug.Attribute("Gattung")} {(string?)zug.Attribute("Nummer")}: Zugverband konnte nicht gedreht werden: {ex.Message}");
        return false;
      }
    }

    private static XElement Gedreht(XElement gruppe, Func<string, XDocument?> lade, int tiefe = 0)
    {
      if (tiefe > 20)
        throw new InvalidOperationException("Zugverband verweist auf sich selbst");
      // Reihenfolge wie in Zusi: erst die Fahrzeuge, dann wird jede Gruppe an ihrer Position eingefuegt (0 = ganz vorn)
      var reihe = gruppe.Elements("FahrzeugInfo").ToList();
      var untergruppen = gruppe.Elements("FahrzeugVarianten").ToList();
      if ((string?)gruppe.Element("Datei")?.Attribute("Dateiname") is { Length: > 0 } datei)
        untergruppen.Add(lade(datei)?.Root?.Element("FahrzeugVarianten") ?? throw new InvalidOperationException($"{datei} nicht gefunden"));
      foreach (var g in untergruppen)
      {
        int position = (int?)g.Attribute("FzgPosition") ?? 0;
        reihe.Insert(position >= 0 && position <= reihe.Count ? position : 0, g);
      }

      var neu = new XElement(gruppe.Name, gruppe.Attributes());
      // Bei einer Zufallsauswahl faehrt nur eines davon, dort ist die Reihenfolge gleichgueltig
      if ((string?)gruppe.Attribute("PerZufallUebernehmen") != "1")
        reihe.Reverse();
      var fahrzeuge = new List<XElement>();
      var gruppenNeu = new List<XElement>();
      for (int i = 0; i < reihe.Count; i++)
      {
        bool istGruppe = reihe[i].Name == "FahrzeugVarianten";
        var e = istGruppe ? Gedreht(reihe[i], lade, tiefe + 1) : new XElement(reihe[i]);
        // von vorn nach hinten eingefuegt landet jede Gruppe genau auf ihrem Platz
        if (istGruppe)
          e.SetAttributeValue("FzgPosition", i == 0 ? null : i);
        else
          e.SetAttributeValue("Gedreht", (string?)e.Attribute("Gedreht") == "1" ? null : "1");
        (istGruppe ? gruppenNeu : fahrzeuge).Add(e);
      }
      neu.Add(fahrzeuge, gruppenNeu);
      neu.Add(gruppe.Elements().Where(e => e.Name != "FahrzeugInfo" && e.Name != "FahrzeugVarianten" && e.Name != "Datei").Select(e => new XElement(e)));
      return neu;
    }

    private static XDocument? LadeDatei(string datei) => ZusiDaten.Aufloesen(datei) is { } pfad ? XDocument.Load(pfad) : null;
  }
}
