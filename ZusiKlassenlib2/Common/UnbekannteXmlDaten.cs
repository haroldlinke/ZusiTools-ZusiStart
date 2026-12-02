// UnbekannteXmlDaten.cs - Version: 8.8.4-osm.40 (2026-11-27) - neu: Unterstuetzung, um unbekannte XML-Attribute und -Elemente
//                         beim Lesen aufzubewahren und beim Schreiben unveraendert wieder auszugeben
// Name:        UnbekannteXmlDaten.cs
// Path:        ZusiKlassenlib2/Common/UnbekannteXmlDaten.cs
// Author:      Harold Linke
// History of Change:
//   8.8.4-osm.40  2026-11-27  neu: BekannteNamen (Cache), TypNachName (Cache), UnbekanntProtokoll, AttributNamenWriter, ZusiRohElement

using log4net;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace ZusiKlassenLib2.Common
{
  //===========================================================================
  /// <summary>
  /// Bekannte Attribut- und Elementnamen pro Klasse (aus _knownAttribs/_knownElems der Klasse und ihrer Basisklassen).
  /// Wird einmal pro Typ per Reflection ermittelt und danach aus dem Cache geliefert.
  /// </summary>
  public sealed class BekannteNamen
  {
    private static readonly ConcurrentDictionary<Type, BekannteNamen> s_cache = new();

    public HashSet<string> Attribute { get; }
    public HashSet<string> Elemente { get; }

    private BekannteNamen(Type typ)
    {
      Attribute = new HashSet<string>(ZusiObject.EnumerateKnownAttributes(typ, null) ?? Array.Empty<string>(), StringComparer.Ordinal);
      Elemente = new HashSet<string>(ZusiObject.EnumerateKnownElements(typ, null) ?? Array.Empty<string>(), StringComparer.Ordinal);
    }

    public static BekannteNamen Fuer(Type typ) => s_cache.GetOrAdd(typ, t => new BekannteNamen(t));
  }

  //===========================================================================
  /// <summary>Klassen der Bibliothek nach Namen (fuer ZusiGenericObject.Fabric), statt Assembly.GetTypes() pro Element.</summary>
  public static class TypNachName
  {
    private static readonly ILog _log = LogManager.GetLogger(typeof(TypNachName));
    private static readonly Lazy<Dictionary<string, Type[]>> s_typen = new(() =>
        Assembly.GetExecutingAssembly().GetTypes()
                .GroupBy(t => t.Name, StringComparer.Ordinal)
                .ToDictionary(g => g.Key, g => g.ToArray(), StringComparer.Ordinal));
    private static readonly ConcurrentDictionary<string, byte> s_gemeldet = new();

    /// <summary>Liefert den eindeutigen Typ zum Elementnamen oder null (nicht vorhanden oder mehrdeutig).</summary>
    public static Type? Finde(string name)
    {
      if (!s_typen.Value.TryGetValue(name, out var typen) || typen.Length == 0)
        return null;
      if (typen.Length > 1)
      {
        if (s_gemeldet.TryAdd(name, 0))
          _log.WarnFormat("Mehrdeutiger Typ für Element '{0}' – Element wird unverändert übernommen", name);
        return null;
      }
      return typen[0];
    }
  }

  //===========================================================================
  /// <summary>Meldet jeden unbekannten Namen nur einmal pro Klasse ins Protokoll (statt FATAL bei jedem Objekt).</summary>
  public static class UnbekanntProtokoll
  {
    private static readonly ILog _log = LogManager.GetLogger(typeof(UnbekanntProtokoll));
    private static readonly ConcurrentDictionary<string, byte> s_gemeldet = new();

    public static void Melde(string art, string klasse, string name, string? datei) => Melde(art, klasse, name, () => datei);

    /// <summary>Wie Melde, der Dateiname wird aber nur ermittelt, wenn wirklich protokolliert wird.</summary>
    public static void Melde(string art, string klasse, string name, Func<string?> datei)
    {
      if (s_gemeldet.TryAdd(art + "|" + klasse + "|" + name, 0))
      {
        string? d = null;
        try { d = datei(); } catch { }
        _log.InfoFormat("Unbekanntes {0} '{1}' in '{2}' wird gespeichert und beim Schreiben unverändert übernommen (erste Datei: {3})",
            art, name, klasse, d ?? "?");
      }
    }
  }

  //===========================================================================
  /// <summary>
  /// Platzhalter fuer ein Element, das die Bibliothek nicht kennt (in ZusiGenericObject).
  /// Bewahrt eine Kopie des Elements auf und schreibt sie beim Speichern unveraendert zurueck.
  /// </summary>
  [Serializable]
  public class ZusiRohElement : ZusiObject
  {
#pragma warning disable IDE0052
    private static readonly string[] _knownAttribs = Array.Empty<string>();
    private static readonly string[] _knownElems = Array.Empty<string>();
#pragma warning restore IDE0052

    private readonly XElement _element;

    public XElement Element => _element;

    public ZusiRohElement(IZusiObjectParent parent, XElement x)
        : base(parent, (XElement)null!, x.Name.LocalName)   // null: der Basiskonstruktor soll nichts auswerten
    {
      _element = new XElement(x);
      NodeName = x.Name.LocalName;   // der Basiskonstruktor setzt Name und Parent nur, wenn ein XElement uebergeben wird
      ChangeParent(parent);
    }

    public ZusiRohElement(IZusiObjectParent parent, ZusiRohElement source)
        : base(parent, source)
    {
      _element = new XElement(source._element);
    }

    public override void Save(XmlWriter writer)
    {
      _element.WriteTo(writer);
      IsDirty = false;
    }
  }

  //===========================================================================
  /// <summary>
  /// Leitet alle Aufrufe an einen XmlWriter weiter und merkt sich die Namen der geschriebenen Attribute und Kindelemente.
  /// Damit wird ein unbekanntes Attribut/Element nicht ein zweites Mal geschrieben, falls die Klasse es doch selbst schreibt,
  /// weil der Name nur in _knownAttribs/_knownElems fehlt (bei Attributen sonst Ausnahme "doppeltes Attribut").
  /// </summary>
  internal sealed class AttributNamenWriter : XmlWriter
  {
    private readonly XmlWriter _innen;
    private int _tiefe;   // 0 = Ebene des Elements, dessen Attribute/Kinder gerade geschrieben werden

    /// <summary>Namen der Attribute, die auf Ebene 0 geschrieben wurden.</summary>
    public HashSet<string> Geschrieben { get; } = new(StringComparer.Ordinal);

    /// <summary>Namen der direkten Kindelemente, die geschrieben wurden.</summary>
    public HashSet<string> Kindelemente { get; } = new(StringComparer.Ordinal);

    public AttributNamenWriter(XmlWriter innen) { _innen = innen; }

    public override XmlWriterSettings? Settings => _innen.Settings;
    public override WriteState WriteState => _innen.WriteState;
    public override string? XmlLang => _innen.XmlLang;
    public override XmlSpace XmlSpace => _innen.XmlSpace;

    public override void WriteStartAttribute(string? prefix, string localName, string? ns)
    {
      if (_tiefe == 0)
        Geschrieben.Add(localName);
      _innen.WriteStartAttribute(prefix, localName, ns);
    }

    public override void WriteEndAttribute() => _innen.WriteEndAttribute();
    public override void WriteStartDocument() => _innen.WriteStartDocument();
    public override void WriteStartDocument(bool standalone) => _innen.WriteStartDocument(standalone);
    public override void WriteEndDocument() => _innen.WriteEndDocument();
    public override void WriteDocType(string name, string? pubid, string? sysid, string? subset) => _innen.WriteDocType(name, pubid, sysid, subset);
    public override void WriteStartElement(string? prefix, string localName, string? ns)
    {
      if (_tiefe == 0)
        Kindelemente.Add(localName);
      _tiefe++;
      _innen.WriteStartElement(prefix, localName, ns);
    }
    public override void WriteEndElement() { _tiefe--; _innen.WriteEndElement(); }
    public override void WriteFullEndElement() { _tiefe--; _innen.WriteFullEndElement(); }
    public override void WriteCData(string? text) => _innen.WriteCData(text);
    public override void WriteComment(string? text) => _innen.WriteComment(text);
    public override void WriteProcessingInstruction(string name, string? text) => _innen.WriteProcessingInstruction(name, text);
    public override void WriteEntityRef(string name) => _innen.WriteEntityRef(name);
    public override void WriteCharEntity(char ch) => _innen.WriteCharEntity(ch);
    public override void WriteWhitespace(string? ws) => _innen.WriteWhitespace(ws);
    public override void WriteString(string? text) => _innen.WriteString(text);
    public override void WriteSurrogateCharEntity(char lowChar, char highChar) => _innen.WriteSurrogateCharEntity(lowChar, highChar);
    public override void WriteChars(char[] buffer, int index, int count) => _innen.WriteChars(buffer, index, count);
    public override void WriteRaw(char[] buffer, int index, int count) => _innen.WriteRaw(buffer, index, count);
    public override void WriteRaw(string data) => _innen.WriteRaw(data);
    public override void WriteBase64(byte[] buffer, int index, int count) => _innen.WriteBase64(buffer, index, count);
    public override void Flush() => _innen.Flush();
    public override Task FlushAsync() => _innen.FlushAsync();
    public override string? LookupPrefix(string ns) => _innen.LookupPrefix(ns);

    // typisierte Werte direkt weiterreichen, damit die Formatierung genau wie bisher bleibt
    public override void WriteValue(bool value) => _innen.WriteValue(value);
    public override void WriteValue(DateTime value) => _innen.WriteValue(value);
    public override void WriteValue(DateTimeOffset value) => _innen.WriteValue(value);
    public override void WriteValue(decimal value) => _innen.WriteValue(value);
    public override void WriteValue(double value) => _innen.WriteValue(value);
    public override void WriteValue(float value) => _innen.WriteValue(value);
    public override void WriteValue(int value) => _innen.WriteValue(value);
    public override void WriteValue(long value) => _innen.WriteValue(value);
    public override void WriteValue(object value) => _innen.WriteValue(value);
    public override void WriteValue(string? value) => _innen.WriteValue(value);

    // Der innere Writer gehoert dem Aufrufer und wird hier nicht geschlossen.
    protected override void Dispose(bool disposing) { }
  }
}
