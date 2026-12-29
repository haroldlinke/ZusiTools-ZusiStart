// ReplacementLocoFile.cs - Version: 8.8.7-osm.217 (2026-12-29) - Ersatzloks und Ersatzzuege gehen beim Speichern nicht mehr verloren (Issue 74)
using Sovoma;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using ZusiStart.Properties;
using ZusiStart.Miscellaneous; // 8.8.7-osm.217

namespace ZusiStart.Data
{
    public class ReadLocoFileEventArgs : EventArgs
    {
        public XElement Locos { get; private set; }
        public XNamespace Namespace { get; private set; }

        public ReadLocoFileEventArgs(XNamespace ns, XElement xlocos)
        {
            Namespace = ns;
            Locos = xlocos;
        }
    }

    public delegate void ReadLocoFileEventHandler(object sender, ReadLocoFileEventArgs e);

    public class SaveLocoFileEventArgs : EventArgs
    {
        public XmlWriter Writer { get; private set; }

        public SaveLocoFileEventArgs(XmlWriter writer)
        {
            Writer = writer;
        }
    }

    public delegate void SaveLocoFileEventHandler(object sender, SaveLocoFileEventArgs e);

    class ReplacementLocoFile
    {
        private const float VERSION = 1.0f;

        private Encoding? _encoding;// = Encoding.GetEncoding("ISO-8859-1");
        private readonly string _filename;

        public Encoding Encoding
        {
            get { return _encoding; }
            set { _encoding = value; }
        }

        public string Filename { get { return _filename; } }

        public event EventHandler? ParseCompleted;

        public event ReadLocoFileEventHandler? ParseDocument;

        public event SaveLocoFileEventHandler? SaveDocument;

        //---------------------------------------------------------------------
        public ReplacementLocoFile(string filename)
        {
            _filename = filename;
        }

        //---------------------------------------------------------------------
        public void Parse()
        {
            XmlReaderSettings xrs = new XmlReaderSettings()
            {
                ValidationType = ValidationType.Schema
            };
            xrs.Schemas.Add(null, "ReplacementLoco.xsd"); // **HLI
            xrs.ValidationType = ValidationType.Schema;   // **HLI
            xrs.ValidationFlags |= XmlSchemaValidationFlags.ProcessSchemaLocation;
            xrs.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
            xrs.ValidationEventHandler += (s, e) => { throw new Exception(e.Message); };

            try
            {
                //using (FileStream fs = new FileStream(_filename, FileMode.Open, FileAccess.Read, FileShare.Read)) // 8.8.7-osm.217
                bool gelesen = SichereDatei.Lies(_filename, LocalizationManager.Translate("Ersatzloks"), pfad => // 8.8.7-osm.217
                {
                    //XDocument xdoc = XDocument.Load(XmlReader.Create(fs, xrs)); // 8.8.7-osm.217
                    //XElement xroot = xdoc.Root; // 8.8.7-osm.217
                    using (FileStream fs = new FileStream(pfad, FileMode.Open, FileAccess.Read, FileShare.Read)) // 8.8.7-osm.217
                    using (XmlReader reader = XmlReader.Create(fs, xrs)) // 8.8.7-osm.217
                        return XDocument.Load(reader).Root; // 8.8.7-osm.217
                }, out XElement? xroot); // 8.8.7-osm.217
                if (gelesen && xroot != null) // 8.8.7-osm.217
                { // 8.8.7-osm.217
                    XElement xlocos = xroot.Element("replacementlocos");
                    OnParseDocument(xroot.Name.Namespace, xlocos);
                }

                OnParseCompleted();
            }
            catch (Exception ex)
            {
                if (!System.ComponentModel.DesignerProperties.GetIsInDesignMode(new DependencyObject()))
                {
                    string msg = string.Format("Die Datei\n{0}\nist beschädigt und kann nicht verwendet werden.\n\nInfo: {1}",
                        _filename, ex.Message);
                    MessageBox.Show(msg, "Beschädigte Datei", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        //---------------------------------------------------------------------
        public void Save()
        {
            CreateOriginal();
            //CreateBackup(); // 8.8.7-osm.217: loeschte die Originaldatei vor dem Schreiben; SichereDatei legt die Sicherung (.bak) an

            XmlWriterSettings xmlWriterSettings = new XmlWriterSettings
            {
                Indent = true,
                OmitXmlDeclaration = false
            };
            if (_encoding != null)
                xmlWriterSettings.Encoding = _encoding;

            //using (XmlWriter writer = XmlWriter.Create(_filename, xmlWriterSettings)) // 8.8.7-osm.217
            SichereDatei.Schreibe(_filename, tmp => // 8.8.7-osm.217
            {
                using XmlWriter writer = XmlWriter.Create(tmp, xmlWriterSettings); // 8.8.7-osm.217
                writer.WriteStartDocument(false);

                writer.WriteStartElement("ZusiRotstift");
                writer.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
                writer.WriteAttributeString("xsi", "noNamespaceSchemaLocation", null, "replacementloco.xsd");
                writer.WriteAttributeFloat("version", VERSION, 1);

                writer.WriteStartElement("replacementlocos");

                OnSaveDocument(writer);

                writer.WriteEndElement();
                writer.WriteEndElement();
                writer.WriteEndDocument();
            //} // 8.8.7-osm.217
            }); // 8.8.7-osm.217
        }

        //---------------------------------------------------------------------
        //private void CreateBackup() // 8.8.7-osm.217
        //{ // 8.8.7-osm.217
            //if (File.Exists(_filename)) // 8.8.7-osm.217
            //{ // 8.8.7-osm.217
                //string ext = Path.GetExtension(_filename); // 8.8.7-osm.217
                //ext.Insert(ext.StartsWith(".") ? 1 : 0, "~"); // 8.8.7-osm.217
                //string bak = Path.ChangeExtension(_filename, ext); // 8.8.7-osm.217
                //if (File.Exists(bak)) // 8.8.7-osm.217
                //{ // 8.8.7-osm.217
                    //File.Delete(bak); // 8.8.7-osm.217
                //} // 8.8.7-osm.217
                //if (File.Exists(_filename)) // 8.8.7-osm.217
                //{ // 8.8.7-osm.217
                    //File.Move(_filename, bak); // 8.8.7-osm.217
                //} // 8.8.7-osm.217
            //} // 8.8.7-osm.217
        //} // 8.8.7-osm.217
        // CreateBackup: ersetzt durch SichereDatei.Schreibe

        //---------------------------------------------------------------------
        private void CreateOriginal()
        {
            if (File.Exists(_filename))
            {
                string org = _filename + ".org";
                if (!File.Exists(org))
                {
                    File.Copy(_filename, org);
                }
            }
        }

        //---------------------------------------------------------------------
        private void OnParseCompleted()
        {
            ParseCompleted?.Invoke(this, EventArgs.Empty);
        }

        //---------------------------------------------------------------------
        private void OnParseDocument(XNamespace ns, XElement xlocos)
        {
            ParseDocument?.Invoke(this, new ReadLocoFileEventArgs(ns, xlocos));
        }

        //---------------------------------------------------------------------
        private void OnSaveDocument(XmlWriter writer)
        {
            SaveDocument?.Invoke(this, new SaveLocoFileEventArgs(writer));
        }
    }
}
