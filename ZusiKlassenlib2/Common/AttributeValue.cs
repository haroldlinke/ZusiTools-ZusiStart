// AttributeValue.cs - Version: 8.8.4-osm.41 (2026-11-27) - Attribute, die im Original vorhanden waren, werden immer wieder geschrieben (auch mit Standardwert); BoolAttribute schreibt 0 oder 1
using Sovoma;
using System;
using System.Xml;
using System.Xml.Linq;

namespace ZusiKlassenLib2.Common
{
    //=========================================================================
    [Serializable]
    public abstract class AttributeValue<T> : ICloneable
    {
        protected string _name;
        protected T _value;
        protected bool _writeAlways;
        protected bool _vorhanden; // 8.8.4-osm.41: Attribut war in der gelesenen Datei vorhanden

        /// <summary>8.8.4-osm.41: true, wenn das Attribut in der gelesenen Datei stand.</summary>
        public bool Vorhanden { get => _vorhanden; set => _vorhanden = value; }

        // 8.8.4-osm.41
        protected void MerkeVorhanden(XElement x, string name)
        {
            _vorhanden = x?.Attribute(name) != null;
        }

        //---------------------------------------------------------------------
        public string Name { get { return _name; } }

        //---------------------------------------------------------------------
        public T Value
        {
            get { return _value; }
            set { _value = value; }
        }

        //---------------------------------------------------------------------
        public AttributeValue(string name, T value, bool writeAlways = false)
        {
            _name = name;
            _value = value;
            _writeAlways = writeAlways;
        }

        //---------------------------------------------------------------------
        public AttributeValue(XElement x, string name, bool writeAlways = false)
        {
            _name = name;
            _value = x.GetAttrValue(_name, default(T));
            _writeAlways = writeAlways;
            MerkeVorhanden(x, name); // 8.8.4-osm.41
        }

        //---------------------------------------------------------------------
        public AttributeValue(XElement x, string name, T defaultValue, bool writeAlways = false)
        {
            _name = name;
            _value = x.GetAttrValue(_name, defaultValue);
            _writeAlways = writeAlways;
            MerkeVorhanden(x, name); // 8.8.4-osm.41
        }

        //---------------------------------------------------------------------
        public AttributeValue(AttributeValue<T> source)
        {
            _name = source._name;
            _value = source._value;
            _writeAlways = source._writeAlways;
            _vorhanden = source._vorhanden; // 8.8.4-osm.41
        }

        //---------------------------------------------------------------------
        protected AttributeValue(string name, bool writeAlways = false)
        {
            _name = name;
            _writeAlways = writeAlways;
        }

        //---------------------------------------------------------------------
        private AttributeValue()
        { }

        //---------------------------------------------------------------------
        public object Clone()
        {
            AttributeValue<T> clone = (AttributeValue<T>)Activator.CreateInstance(GetType());
            clone._name = _name;
            clone._value = _value;
            clone._writeAlways = _writeAlways;
            clone._vorhanden = _vorhanden; // 8.8.4-osm.41
            return clone;
        }

        //---------------------------------------------------------------------
        public override string ToString()
        {
            return _value.ToString();
        }

        //---------------------------------------------------------------------
        public abstract void Write(XmlWriter writer);

        //---------------------------------------------------------------------
        public virtual void Write(XmlWriter writer, T defaultValue)
        {
            throw new NotImplementedException();
        }
    }

    //=========================================================================
    [Serializable]
    public class BoolAttribute : AttributeValue<bool>
    {
        //---------------------------------------------------------------------
        public BoolAttribute(string name, bool value, bool writeAlways = false)
            : base(name, value, writeAlways)
        { }

        //---------------------------------------------------------------------
        public BoolAttribute(XElement x, string name, bool writeAlways = false)
            : base(name, writeAlways)
        {
            _value = x.GetAttrValue(name, false);
            MerkeVorhanden(x, name); // 8.8.4-osm.41
        }

        //---------------------------------------------------------------------
        public BoolAttribute(XElement x, string name, bool defaultValue, bool writeAlways = false)
            : base(name, defaultValue, writeAlways)
        {
            _value = x.GetAttrValue(name, defaultValue);
            MerkeVorhanden(x, name); // 8.8.4-osm.41
        }

        //---------------------------------------------------------------------
        public BoolAttribute(BoolAttribute source)
            : base(source)
        { }

        //---------------------------------------------------------------------
        public override void Write(XmlWriter writer)
        {
            //writer.WriteAttributeIf(_writeAlways || _value, _name, 1); // 8.8.4-osm.41: schrieb immer 1, auch fuer false
            writer.WriteAttributeIf(_writeAlways || _vorhanden || _value, _name, _value ? 1 : 0); // 8.8.4-osm.41
        }

        //---------------------------------------------------------------------
        public static implicit operator bool(BoolAttribute ba)
        {
            return ba.Value;
        }
    }

    //=========================================================================
    [Serializable]
    public class EnumAttribute<T> : AttributeValue<T>
    {
        public EnumAttribute(string name, T value, bool writeAlways = false)
            : base(name, value, writeAlways)
        { }

        //---------------------------------------------------------------------
        public EnumAttribute(XElement x, string name, bool writeAlways = false)
            : base(name, writeAlways)
        {
            int i = x.GetAttrValue(name, -1);
            _value = i == -1 ? default : (T)(object)i;
            MerkeVorhanden(x, name); // 8.8.4-osm.41
        }

        //---------------------------------------------------------------------
        public EnumAttribute(EnumAttribute<T> source)
            : base(source)
        { }

        //---------------------------------------------------------------------
        public override void Write(XmlWriter writer)
        {
            Write(writer, default);
        }

        //---------------------------------------------------------------------
        public override void Write(XmlWriter writer, T defaultValue)
        {
            //writer.WriteAttributeIf(!_value.Equals(defaultValue) || _writeAlways, _name, (int)(object)_value); // 8.8.4-osm.41
            writer.WriteAttributeIf(!_value.Equals(defaultValue) || _writeAlways || _vorhanden, _name, (int)(object)_value); // 8.8.4-osm.41
        }
    }

    //=========================================================================
    [Serializable]
    public class FloatAttribute : AttributeValue<float>
    {
        //---------------------------------------------------------------------
        public FloatAttribute(string name, float value, bool writeAlways = false)
            : base(name, value, writeAlways)
        { }

        //---------------------------------------------------------------------
        public FloatAttribute(XElement x, string name, bool writeAlways = false)
            : base(name, writeAlways)
        {
            _value = x.GetAttrValue(name, 0.0f);
            MerkeVorhanden(x, name); // 8.8.4-osm.41
        }

        //---------------------------------------------------------------------
        public FloatAttribute(XElement x, string name, float defaultValue, bool writeAlways = false)
            : base(name, defaultValue, writeAlways)
        {
            _value = x.GetAttrValue(name, defaultValue);
            MerkeVorhanden(x, name); // 8.8.4-osm.41
        }

        //---------------------------------------------------------------------
        public FloatAttribute(FloatAttribute source)
            : base(source)
        { }

        //---------------------------------------------------------------------
        public override void Write(XmlWriter writer)
        {
            writer.WriteAttributeFloatIf(_value != 0.0f || _writeAlways || _vorhanden, _name, _value, -1); // 8.8.4-osm.41: _vorhanden
        }

        //---------------------------------------------------------------------
        public void Write(XmlWriter writer, int decimals)
        {
            writer.WriteAttributeFloatIf(_writeAlways || _vorhanden || _value != 0.0f, _name, _value, decimals); // 8.8.4-osm.41: _vorhanden
        }

        //---------------------------------------------------------------------
        public static implicit operator float(FloatAttribute ba)
        {
            return ba.Value;
        }
    }

    //=========================================================================
    [Serializable]
    public class IntAttribute : AttributeValue<int>
    {
        //---------------------------------------------------------------------
        public IntAttribute(string name, int value, bool writeAlways = false)
            : base(name, value, writeAlways)
        { }

        //---------------------------------------------------------------------
        public IntAttribute(XElement x, string name, bool writeAlways = false)
            : base(x, name, writeAlways)
        { }

        //---------------------------------------------------------------------
        public IntAttribute(XElement x, string name, int defaultValue, bool writeAlways = false)
            : base(x, name, defaultValue, writeAlways)
        { }

        //---------------------------------------------------------------------
        public IntAttribute(IntAttribute source)
            : base(source)
        { }

        //---------------------------------------------------------------------
        public override void Write(XmlWriter writer)
        {
            writer.WriteAttributeIf(_writeAlways || _vorhanden || _value != 0, _name, _value); // 8.8.4-osm.41: _vorhanden
        }

        //---------------------------------------------------------------------
        public override void Write(XmlWriter writer, int defaultValue)
        {
            writer.WriteAttributeIf(_writeAlways || _vorhanden || _value != defaultValue, _name, _value); // 8.8.4-osm.41: _vorhanden
        }

        //---------------------------------------------------------------------
        public static implicit operator int(IntAttribute ba)
        {
            return ba?.Value ?? 0;
        }
    }

    //=========================================================================
    [Serializable]
    public class StringAttribute : AttributeValue<string>
    {
        //---------------------------------------------------------------------
        public StringAttribute(string name, string value, bool writeAlways = false)
            : base(name, value, writeAlways)
        { }

        //---------------------------------------------------------------------
        public StringAttribute(XElement x, string name, bool writeAlways = false)
            : base(name, writeAlways)
        {
            _value = x.GetAttrValue(name, "");
            MerkeVorhanden(x, name); // 8.8.4-osm.41
        }

        //---------------------------------------------------------------------
        public StringAttribute(XElement x, string name, string defaultValue, bool writeAlways = false)
            : base(name, defaultValue, writeAlways)
        {
            _value = x.GetAttrValue(name, defaultValue);
            MerkeVorhanden(x, name); // 8.8.4-osm.41
        }

        //---------------------------------------------------------------------
        public StringAttribute(StringAttribute source)
            : base(source)
        { }

        //---------------------------------------------------------------------
        public override void Write(XmlWriter writer)
        {
            writer.WriteAttributeStringIf(_writeAlways || _vorhanden || !string.IsNullOrEmpty(_value), _name, _value ?? ""); // 8.8.4-osm.41: _vorhanden
        }

        //---------------------------------------------------------------------
        public override string ToString()
        {
            return _value;
        }

        //---------------------------------------------------------------------
        public static implicit operator string(StringAttribute ba)
        {
            return ba.Value;
        }
    }
}
