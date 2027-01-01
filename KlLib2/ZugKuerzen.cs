// ZugKuerzen.cs - Version: 8.8.7-osm.243 (2027-01-01) - auskommentiert, gehoerte zu BuildTempTimeTable2
// ZugKuerzen.cs - Version: 8.8.7-osm.236 (2026-12-31) - neu: Fahrt ab Signal, geladenen Zug vor der Fahrplan-Optimierung kuerzen
// 8.8.7-osm.243: nicht mehr benutzt, gekuerzt wird jetzt der fertige Fahrplan (StartAbSignal.KuerzeDateien)
//using System;
//using System.Linq;
//using System.Xml;
//using ZusiStart.Data;

//namespace ZusiStart.KlLib2
//{
//  public static class ZugKuerzen
//  {
//    /// <summary>
//    /// Kuerzt den geladenen Zug, sodass er an der Startstelle beginnt. false = Zug passt nicht zur Startstelle und bleibt unveraendert.
//    /// Gegenstueck zu <see cref="StartAbSignal.Kuerze"/>, das eine Zugdatei kuerzt; Aenderungen immer in beiden vornehmen.
//    /// </summary>
//    public static bool Kuerze(this ZusiCLIProject.FileLibrary.Zusi3.Zug zug, Startstelle stelle)
//    {
//      var eintraege = zug.Eintraege;
//      if (eintraege == null || stelle.ErsterEintrag <= 0 || stelle.ErsterEintrag >= eintraege.Length)
//        return false;
//      var rest = eintraege.Skip(stelle.ErsterEintrag).ToArray();
//      var erster = rest[0];
//      var mitSignal = rest.FirstOrDefault(e => e.Eintraege != null && e.Eintraege.Any(s => !string.IsNullOrEmpty(s.FahrplanSignal)));
//      DateTime zeit = erster.Ank != DateTime.MinValue ? erster.Ank : erster.Abf; // MinValue = Angabe fehlt
//      if ((erster.Betrst ?? "") != stelle.Betriebsstelle || zeit != stelle.Zeit
//          || mitSignal == null || !mitSignal.Eintraege.Any(s => s.FahrplanSignal == stelle.Signal))
//        return false;

//      if (erster.Ank == DateTime.MinValue)
//        erster.Ank = stelle.Aufgleiszeit;
//      zug.Eintraege = rest;
//      zug.FahrstrName = stelle.Fahrstrasse;
//      // galten fuer die alte Startfahrstrasse
//      zug.Attributes = (zug.Attributes ?? Array.Empty<XmlAttribute>()).Where(a => a.Name != "spAnfang" && a.Name != "StartVorschubweg").ToArray();
//      zug.Aufgleisreferenzen = Array.Empty<ZusiCLIProject.FileLibrary.Zusi3.Strecke.Referenz.Eintrag>();
//      return true;
//    }
//  }
//}
// Ende 8.8.7-osm.243
