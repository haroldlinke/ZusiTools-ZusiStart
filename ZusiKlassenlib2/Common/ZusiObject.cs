// ZusiObject.cs - Version: 8.8.4-osm.65 (2026-11-28) - OhneUnbekannte: reiner Lesemodus (Routegraph) bewahrt keine unbekannten XML-Teile auf
// ZusiObject.cs - Version: 8.8.4-osm.42 (2026-11-27) - Clone<T> erzeugt den tatsaechlichen Typ der Quelle (bisher z.B. Zugdaten statt ZugdatenIndusiRechner)
// ZusiObject.cs - Version: 8.8.4-osm.40 (2026-11-27) - unbekannte Attribute und Elemente werden aufbewahrt und beim Speichern
//                  unveraendert wieder geschrieben (fuer Fahrplanoptimierung mit neueren Zusi-Dateien)
// History of Change:
//   8.8.4-osm.40  2026-11-27  _unbekannteAttribute/_unbekannteElemente, Kopie im Kopier-Konstruktor, Ausgabe in Save,
//                             Schutz gegen doppelte Attribute (AttributNamenWriter), Protokoll nur einmal pro Klasse und Name
using log4net;
using Sovoma;
using Sovoma.WPF;
using System;
using System.Collections.Generic; // 8.8.4-osm.40
using System.Reflection;
using System.Xml;
using System.Xml.Linq;
using ZusiKlassenLib2.Common;

namespace ZusiKlassenLib2
{
  [Serializable]
  public class ZusiObject : DirtyObjectBase, IZusiObject, IZusiObjectParent
  {
    private static readonly ILog _log = LogManager.GetLogger(typeof(ZusiObject));

    #region private fields

    private ulong _id;

    private string _nodeName;
    private IZusiObjectParent _parent;

    // 8.8.4-osm.40: Attribute und Elemente, die diese Klasse nicht kennt (null = keine vorhanden)
    private List<XAttribute> _unbekannteAttribute;

    // 8.8.4-osm.65: reiner Lesemodus je Thread - unbekannte Attribute/Elemente werden weder aufbewahrt noch gemeldet.
    // Fuer Daten, die nie zurueckgeschrieben werden (z.B. alle Strecken fuer den Routegraph): spart Speicher und Zeit.
    [ThreadStatic] public static bool OhneUnbekannte;
    private List<XElement> _unbekannteElemente;

    #endregion

    #region public attributes

    public ulong ID { get { return _id; } }

    public string NodeName
    {
      get { return _nodeName; }
      set { _nodeName = value; }
    }

    public IZusiObjectParent Parent
    {
      get { return _parent; }
    }

    // 8.8.4-osm.40: zur Auswertung (z.B. Roundtrip-Pruefung, Protokoll bei der Fahrplanoptimierung)
    public IReadOnlyList<XAttribute> UnbekannteAttribute => (IReadOnlyList<XAttribute>)_unbekannteAttribute ?? Array.Empty<XAttribute>();
    public IReadOnlyList<XElement> UnbekannteElemente => (IReadOnlyList<XElement>)_unbekannteElemente ?? Array.Empty<XElement>();

    #endregion

    #region public static method's

    //---------------------------------------------------------------------
    public static T Clone<T>(IZusiObjectParent parent, T source) where T : class
    {
      //return source is T ? (T)Activator.CreateInstance(typeof(T), parent, source) : null; // 8.8.4-osm.42
      // 8.8.4-osm.42: mit dem Laufzeittyp kopieren, sonst gehen Felder abgeleiteter Klassen verloren.
      //   Hat die abgeleitete Klasse keinen Kopier-Konstruktor, wie bisher mit typeof(T).
      if (source is not T)
        return null;
      Type typ = source.GetType();
      if (typ != typeof(T) && typ.GetConstructor(new[] { typeof(IZusiObjectParent), typ }) != null)
        return (T)Activator.CreateInstance(typ, parent, source);
      return (T)Activator.CreateInstance(typeof(T), parent, source);
    }

    //---------------------------------------------------------------------
    public static T CreateNew<T>(IZusiObjectParent parent, string nodeName) where T : ZusiObject
    {
      T t = Activator.CreateInstance<T>();
      t.AssignID();
      t._nodeName = nodeName;
      t._parent = parent;
      return t;
    }

    //---------------------------------------------------------------------
    public static string[] EnumerateKnownAttributes(Type type, string[] a)
    {
      FieldInfo fi = type.GetField("_knownAttribs", BindingFlags.NonPublic | BindingFlags.Static);
      if (fi != null)
      {
        string[] k = (string[])fi.GetValue(null);
        if (k != null)
        {
          if (a == null)
          {
            a = k;
          }
          else
          {
            a = ArrayEx.SafeConcat(a, k);
          }
        }
      }

      if (type.BaseType == null || type.BaseType == typeof(ZusiGenericObject) || type.BaseType == typeof(ZusiObject))
      {
        return a;
      }

      return EnumerateKnownAttributes(type.BaseType, a);
    }

    //---------------------------------------------------------------------
    public static string[] EnumerateKnownElements(Type type, string[] a)
    {
      FieldInfo fi = type.GetField("_knownElems", BindingFlags.NonPublic | BindingFlags.Static);
      if (fi != null)
      {
        string[] k = (string[])fi.GetValue(null);
        if (k != null)
        {
          if (a == null)
          {
            a = k;
          }
          else
          {
            a = ArrayEx.SafeConcat(a, k);
          }
        }
      }

      if (type.BaseType == null || type.BaseType == typeof(ZusiGenericObject) || type.BaseType == typeof(ZusiObject))
      {
        return a;
      }

      return EnumerateKnownElements(type.BaseType, a);
    }

    #endregion

    #region ctor

    //---------------------------------------------------------------------
    public ZusiObject(IZusiObjectParent parent, XElement x)
        : this(parent, x, x?.Name.LocalName)
    { }

    //---------------------------------------------------------------------
    public ZusiObject(IZusiObjectParent parent, XElement x, string nodeName)
    {
      AssignID();
      if (x != null)
      {

        _nodeName = nodeName;
        _parent = parent;
        //ZusiDocumentBase doc = null; // 8.8.4-osm.40: nicht mehr benoetigt

        // 8.8.4-osm.40: bisherige Pruefung (nur Protokoll, unbekannte Daten gingen verloren):
        //if (LibrarySettings.CheckAttributes)
        //{
        //  doc = GetDocument();
        //  string[] ka = EnumerateKnownAttributes(GetType(), null);
        //  x.CheckAttributes((xx, a) =>
        //  {
        //    _log.WarnFormat("File {0}:\n    Attribute '{1}' of node '{2}' is unknown", doc?.Filename ?? "<could not be obtained>", a.Name, x.Name);
        //    return true;
        //  }, ka);
        //}
        //if (LibrarySettings.CheckElements)
        //{
        //  doc ??= GetDocument();
        //  string[] ke = EnumerateKnownElements(GetType(), null);
        //  x.CheckElements((n, s) =>
        //  {
        //    _log.WarnFormat("File {0}:\n    Element '{1}' isn't a known child of '{2}'", doc?.Filename ?? "<could not be obtained>", n.Name.LocalName, s.Name);
        //    return true;
        //  }, ke);
        //}
        // 8.8.4-osm.40: unbekannte Attribute und Elemente immer aufbewahren (auch im Release-Build).
        //   ZusiGenericObject speichert alle Attribute selbst (_attributes) und unbekannte Elemente als ZusiRohElement.
        if (this is not ZusiGenericObject && !OhneUnbekannte) // 8.8.4-osm.65 OhneUnbekannte
        {
          BekannteNamen bekannt = BekannteNamen.Fuer(GetType());
          foreach (XAttribute xa in x.Attributes())
          {
            if (xa.IsNamespaceDeclaration || bekannt.Attribute.Contains(xa.Name.LocalName))
              continue;
            (_unbekannteAttribute ??= new List<XAttribute>()).Add(new XAttribute(xa));
            UnbekanntProtokoll.Melde("Attribut", GetType().Name, xa.Name.LocalName, () => GetDocument()?.Filename);
          }
          foreach (XElement xe in x.Elements())
          {
            if (bekannt.Elemente.Contains(xe.Name.LocalName))
              continue;
            (_unbekannteElemente ??= new List<XElement>()).Add(new XElement(xe));
            UnbekanntProtokoll.Melde("Element", GetType().Name, xe.Name.LocalName, () => GetDocument()?.Filename);
          }
        }
      }
    }

    //---------------------------------------------------------------------
    public ZusiObject(IZusiObjectParent parent, ZusiObject source)
    {
      AssignID();

      _nodeName = source._nodeName;
      _parent = parent;

      // 8.8.4-osm.40: unbekannte Daten mitkopieren (tiefe Kopie)
      if (source._unbekannteAttribute != null)
        _unbekannteAttribute = source._unbekannteAttribute.ConvertAll(a => new XAttribute(a));
      if (source._unbekannteElemente != null)
        _unbekannteElemente = source._unbekannteElemente.ConvertAll(e => new XElement(e));
    }

    //---------------------------------------------------------------------
    protected ZusiObject()
    { }

    #endregion

    #region public method's

    //---------------------------------------------------------------------
    public void ChangeParent(IZusiObjectParent parent)
    {
      _parent = parent;
    }

    //---------------------------------------------------------------------
    public T FindParent<T>() where T : IZusiObjectParent
    {
      if (_parent is T t)
      {
        return t;
      }

      if (_parent != null)
      {
        return _parent.FindParent<T>();
      }

      return default;
    }

    //---------------------------------------------------------------------
    public ZusiDocumentBase GetDocument()
    {
      return FindParent<ZusiDocumentBase>();
    }

    //---------------------------------------------------------------------
    public virtual void Save(XmlWriter writer)
    {
      writer.WriteStartElement(_nodeName);
      //SaveAttributes(writer); // 8.8.4-osm.40
      if (_unbekannteAttribute == null)                                   // 8.8.4-osm.40
      {
        SaveAttributes(writer);
      }
      else
      {
        // Namen der von der Klasse geschriebenen Attribute merken, damit kein Attribut doppelt geschrieben wird
        using var aw = new AttributNamenWriter(writer);
        SaveAttributes(aw);
        foreach (XAttribute xa in _unbekannteAttribute)
        {
          if (aw.Geschrieben.Add(xa.Name.LocalName))
            writer.WriteAttributeString(xa.Name.LocalName, xa.Name.NamespaceName, xa.Value);
        }
      }
      //SaveElements(writer); // 8.8.4-osm.40
      if (_unbekannteElemente == null)                                    // 8.8.4-osm.40
      {
        SaveElements(writer);
      }
      else
      {
        // Namen der von der Klasse geschriebenen Kindelemente merken: ein Element, das die Klasse doch selbst
        // schreibt (Name fehlt nur in _knownElems), wird nicht ein zweites Mal ausgegeben
        using var ew = new AttributNamenWriter(writer);
        SaveElements(ew);
        foreach (XElement xe in _unbekannteElemente)
        {
          if (!ew.Kindelemente.Contains(xe.Name.LocalName))
            xe.WriteTo(writer);
        }
      }
      writer.WriteEndElement();
      IsDirty = false;
    }

    #endregion

    #region protected method's

    protected double GetAttrValueDouble(XElement element, XName name, double defaultValue)
    {
      double res = defaultValue;

      try
      {
        res = element.GetAttrValue(name, defaultValue);
      }
      catch (Exception ex)
      {
        ZusiDocumentBase doc = GetDocument();
        _log.Error($"{doc.Filename}: {ex.Message}");
      }

      return res;
    }

    protected float GetAttrValueFloat(XElement element, XName name, float defaultValue)
    {
      float res = defaultValue;

      try
      {
        res = element.GetAttrValue(name, defaultValue);
      }
      catch (Exception ex)
      {
        ZusiDocumentBase doc = GetDocument();
        _log.Error($"{doc.Filename}: {ex.Message}");
      }

      return res;
    }

    //---------------------------------------------------------------------
    protected static T GetOptionalObject<T>(IZusiObjectParent parent, XElement x) where T : class
    {
      return x != null ? (T)Activator.CreateInstance(typeof(T), parent, x) : null;
    }

    //---------------------------------------------------------------------
    protected static T GetOptionalObject<T>(IZusiObjectParent parent, XElement x, string nodeName) where T : class
    {
      return x != null ? (T)Activator.CreateInstance(typeof(T), parent, x, nodeName) : null;
    }

    //---------------------------------------------------------------------
    protected virtual void SaveAttributes(XmlWriter writer)
    { }

    //---------------------------------------------------------------------
    protected virtual void SaveElements(XmlWriter writer)
    { }

    #endregion

    #region private method's

    //---------------------------------------------------------------------
    private void AssignID()
    {
      if (_id == 0)
      {
        _id = IDManager.GetNextID();
      }
    }

    #endregion
  }
}
