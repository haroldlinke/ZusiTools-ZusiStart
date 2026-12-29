#define WITH_TIMETABLE
// RecentTrain.cs - Version: 8.8.7-osm.219 (2026-12-29) - Favorit aus einem Fahrplan mit eingebetteten Zuegen wechselt beim Neuladen nicht mehr (Issue 73)
// RecentTrain.cs - Version: 8.8.7-osm.216 (2026-12-29) - Favoriten gehen nicht mehr verloren (Issue 73)
// RecentTrain.cs - Version: 8.8.6-osm.168 (2026-12-18) - Compiler-Warnungen: OnPropertyChanged private (sealed)
// RecentTrain.cs - Version: 8.8.6-osm.109 (2026-12-08) - ZusiKlassenLib 8.1.0 (NuGet) statt eigenem Ordner ZusiKlassenlib2
// RecentTrain.cs - Version: 8.8.4-osm.22 (2026-11-25) - Favoriten-Gruppen (Eigenschaft Gruppe, gespeichert als <gruppe>)

using Sovoma;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using System.Windows;
using ZusiDisplayLib;
using ZusiKlassenLib; // 8.8.6-osm.109
using ZusiKlassenLib.Common; // 8.8.6-osm.109
using ZusiKlassenLib.Fahrplan; // 8.8.6-osm.109
using ZusiKlassenLib.TimeTable; // 8.8.6-osm.109
using ZusiStart.Data;
using log4net;

namespace ZusiStart.Miscellaneous
{
  public sealed class RecentTrain : INotifyPropertyChanged
  {
    private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    private readonly string _timeTableName;
    private int _used;
    private string _comment;
    private bool _commentedit;
    private readonly Zug _train;
    private string _gruppe = ""; // 8.8.4-osm.22

    /// <summary>8.8.4-osm.22: frei waehlbare Gruppe zum Ordnen der Favoriten ("" = ohne Gruppe).</summary>
    public string Gruppe
    {
      get => _gruppe;
      set
      {
        string neu = (value ?? "").Trim();
        if (_gruppe != neu)
        {
          _gruppe = neu;
          OnPropertyChanged(nameof(Gruppe));
          OnPropertyChanged(nameof(GruppeAnzeige));
          OnPropertyChanged(nameof(GruppeSortierung));
        }
      }
    }

    /// <summary>8.8.4-osm.22: Ueberschrift der Gruppe in der Favoritenliste.</summary>
    public string GruppeAnzeige => string.IsNullOrWhiteSpace(_gruppe) ? "ohne Gruppe" : _gruppe;

    /// <summary>8.8.4-osm.22: Gruppen alphabetisch, "ohne Gruppe" ans Ende.</summary>
    public string GruppeSortierung => string.IsNullOrWhiteSpace(_gruppe) ? "2" : "1" + _gruppe.ToLowerInvariant();

    public string TimeTableName { get => _timeTableName; }
    public string Comment
    {
      get => _comment;
      set
      {
        if (_comment != value)
        {
          _comment = value;
          OnPropertyChanged(nameof(Comment));
        }
      }
    }
    public bool CommentEdit
    {
      get => _commentedit;
      set
      {
        if (_commentedit != value)
        {
          _commentedit = value;
          OnPropertyChanged(nameof(CommentEdit));
        }
      }
    }
    public Zug Train { get => _train; }
    public int Used
    {
      get => _used;
      private set
      {
        if (_used != value)
        {
          _used = value;
          PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Used)));
        }
      }
    }

  public event PropertyChangedEventHandler PropertyChanged;
    
    //protected void OnPropertyChanged(string name) => // 8.8.6-osm.168
    private void OnPropertyChanged(string name) => // 8.8.6-osm.168
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    //---------------------------------------------------------------------
    public RecentTrain(Zug train, string timeTableName, string comment = "")
        : this(train, timeTableName, 1, comment)
    { }

    //---------------------------------------------------------------------
    internal RecentTrain(Zug train, string timeTableName, int used, string comment="", string gruppe = "") // 8.8.4-osm.22: gruppe
    {
      _timeTableName = timeTableName;
      _train = train;
      _used = used;
      _comment = comment;
      _commentedit = false;
      _gruppe = (gruppe ?? "").Trim(); // 8.8.4-osm.22
    }

    //---------------------------------------------------------------------
    public void IncUsed()
    {
      Used += 1;
    }

    //---------------------------------------------------------------------
    public void Save(XmlWriter writer)
    {
      writer.WriteStartElement("recenttrain");
      writer.WriteAttribute("used", _used);

      // train
      writer.WriteStartElement("train");

      ZusiDocumentBase doc = _train.GetDocument();
      DataPathType dpt = DataPathType.Unknown;
      string s = Zusi.GetRelativePathOf(doc.Filename, ref dpt);
      writer.WriteString(s);
      writer.WriteEndElement();
      
      // timetable
      writer.WriteStartElement("timetable");
      s = TimeTableName;
      writer.WriteString(s);
      writer.WriteEndElement();

      // Zugnummer: unterscheidet Zuege, die gemeinsam in der Fahrplandatei stehen (aeltere Versionen ignorieren das Element)
      if (!string.IsNullOrEmpty(_train.Nummer)) // 8.8.7-osm.216
      { // 8.8.7-osm.216
        writer.WriteStartElement("nummer"); // 8.8.7-osm.216
        writer.WriteString(_train.Nummer); // 8.8.7-osm.216
        writer.WriteEndElement(); // 8.8.7-osm.216
      } // 8.8.7-osm.216

      // comment
      writer.WriteStartElement("comment");
      s = Comment;
      //if (s=="")
      //{
      //  s = "------";
      //}
      writer.WriteString(s);
      writer.WriteEndElement();

      // 8.8.4-osm.22: Gruppe (nur wenn gesetzt; aeltere Versionen ignorieren das Element)
      if (!string.IsNullOrWhiteSpace(_gruppe))
      {
        writer.WriteStartElement("gruppe");
        writer.WriteString(_gruppe);
        writer.WriteEndElement();
      }

      writer.WriteEndElement();
    }
  }

  public sealed class RecentTrainsCollection : ObservableCollection<RecentTrain>
  {
    private static readonly ILog _log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    private string _path;
    private bool _dirty;
    // Eintraege der Datei, deren Zug gerade nicht gefunden wird: nicht angezeigt, aber unveraendert mitgespeichert
    private List<XElement> _nichtGefunden = new(); // 8.8.7-osm.216
    private bool _geladen;             // true, sobald die Datei gelesen ist - vorher darf nicht gespeichert werden // 8.8.7-osm.216
    private bool _speichernNachLaden;  // Speichern wurde angefordert, bevor das Lesen fertig war // 8.8.7-osm.216

    //public static readonly string FileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ZusiStart", "recenttrains.dat");
    public static readonly string FileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), DataManager.localfoldername, "recenttrains.dat");

    public bool IsDirty { get => _dirty; }

    //---------------------------------------------------------------------
    public new void Add(RecentTrain item)
    {
      RecentTrain r = this.FirstOrDefault(x => x.Train.ID == item.Train.ID);
      if (r != null)
      {
        r.IncUsed();

        bool swapped;
        do
        {
          swapped = false;
          for (int i = 0, j = 1; j < Count; i++, j++)
          {
            if (Items[i].Used < Items[j].Used)
            {
              RecentTrain swap = Items[i];
              Items[i] = Items[j];
              Items[j] = swap;
              swapped = true;
            }
          }

        } while (swapped);

        _dirty = true;
      }
      else
      {
        int index = 0;
        for (; index < Count && Items[index].Used >= item.Used; index++)
        { }
        Insert(index, item);
      }
    }

    //---------------------------------------------------------------------
    public new void Clear()
    {
      base.Clear();
      _nichtGefunden.Clear(); // 8.8.7-osm.216
      _dirty = true;
    }

    //---------------------------------------------------------------------
    public new void Insert(int index, RecentTrain item)
    {
      base.Insert(index, item);
      _dirty = true;
    }

    //---------------------------------------------------------------------
    public new bool Remove(RecentTrain item)
    {
      _dirty |= base.Remove(item);
      return _dirty;
    }

    //---------------------------------------------------------------------
    public new void RemoveAt(int index)
    {
      base.RemoveAt(index);
      _dirty = true;
    }

    //---------------------------------------------------------------------
    public void LoadFromFile(IEnumerable<Zug> trains, IEnumerable<TimeTable> timeTables)
    {
      LoadFromFile(FileName, trains, timeTables);
    }

    //---------------------------------------------------------------------
    public void LoadFromFile(string path, IEnumerable<Zug> trains, IEnumerable<TimeTable> timeTables)
    {
      _path = path;

      //if (File.Exists(path)) // 8.8.7-osm.216
      List<RecentTrain> gefunden = new(); // 8.8.7-osm.216
      List<XElement> fehlend = new(); // 8.8.7-osm.216
      XElement? wurzel = LiesDatei(path); // 8.8.7-osm.216
      if (wurzel != null) // 8.8.7-osm.216
        Zuordnen(wurzel.Elements("recenttrain"), trains, timeTables, gefunden, fehlend); // 8.8.7-osm.216
      Application.Current.Dispatcher.Invoke(() => Uebernehmen(gefunden, fehlend)); // 8.8.7-osm.216
      if (fehlend.Count > 0) // 8.8.7-osm.216
        _log.Info($"Favoriten: {gefunden.Count} gefunden, {fehlend.Count} (noch) nicht gefunden - sie bleiben gespeichert"); // 8.8.7-osm.216
    } // 8.8.7-osm.216

    //---------------------------------------------------------------------
    // vor "Fahrplaene neu laden": Liste leeren, sie wird aus der Datei neu gefuellt (sonst stehen alle Favoriten doppelt darin)
    public void NeuLaden() // 8.8.7-osm.216
    { // 8.8.7-osm.216
      if (!_geladen) // 8.8.7-osm.216
        return; // erster Ladevorgang: schon hinzugefuegte Favoriten behalten // 8.8.7-osm.216
      _geladen = false; // 8.8.7-osm.216
      base.Clear(); // 8.8.7-osm.216
    } // 8.8.7-osm.216

    //---------------------------------------------------------------------
    // nach dem Laden aller Zuege: Favoriten suchen, die in der ersten Phase gefehlt haben (z. B. umbenannter Fahrplan)
    public void NichtGefundeneNachtragen(IEnumerable<Zug> trains, IEnumerable<TimeTable> timeTables) // 8.8.7-osm.216
    { // 8.8.7-osm.216
      if (_nichtGefunden.Count == 0) // 8.8.7-osm.216
        return; // 8.8.7-osm.216
      List<RecentTrain> gefunden = new(); // 8.8.7-osm.216
      List<XElement> fehlend = new(); // 8.8.7-osm.216
      Zuordnen(_nichtGefunden.ToList(), trains, timeTables, gefunden, fehlend); // 8.8.7-osm.216
      Application.Current.Dispatcher.Invoke(() => Uebernehmen(gefunden, fehlend)); // 8.8.7-osm.216
      foreach (XElement x in fehlend) // 8.8.7-osm.216
        _log.Info("Favorit nicht gefunden, bleibt gespeichert: " + x.Element("train")?.Value); // 8.8.7-osm.216
    } // 8.8.7-osm.216

    //---------------------------------------------------------------------
    // Laden abgebrochen oder Programmende vor dem Ende des Ladens: angeforderte Aenderungen trotzdem speichern, ohne Eintraege zu verlieren
    public void LadenAbschliessen() // 8.8.7-osm.216
    { // 8.8.7-osm.216
      if (!_geladen) // 8.8.7-osm.216
        LoadFromFile(FileName, Array.Empty<Zug>(), Array.Empty<TimeTable>()); // 8.8.7-osm.216
    } // 8.8.7-osm.216

    //---------------------------------------------------------------------
    private static XElement? LiesDatei(string path) // 8.8.7-osm.216
    { // 8.8.7-osm.216
      SichereDatei.Lies(path, LocalizationManager.Translate("Favoriten"), pfad => XDocument.Load(pfad).Root, out XElement? wurzel); // 8.8.7-osm.216
      return wurzel; // 8.8.7-osm.216
    } // 8.8.7-osm.216

    //---------------------------------------------------------------------
    private static string DateiVon(Zug zug) // 8.8.7-osm.216
    { // 8.8.7-osm.216
      DataPathType dpt = DataPathType.Unknown; // 8.8.7-osm.216
      return Zusi.GetRelativePathOf(zug.GetDocument().Filename, ref dpt); // 8.8.7-osm.216
    } // 8.8.7-osm.216

    private static bool GleicherZug(Zug a, Zug b) // 8.8.7-osm.216
    { // 8.8.7-osm.216
      return a.Nummer == b.Nummer && string.Equals(DateiVon(a), DateiVon(b), StringComparison.OrdinalIgnoreCase); // 8.8.7-osm.216
    } // 8.8.7-osm.216

    //---------------------------------------------------------------------
    // sucht zu jedem Eintrag der Datei den geladenen Zug; laeuft im Hintergrund-Thread
    private static void Zuordnen(IEnumerable<XElement> eintraege, IEnumerable<Zug> trains, IEnumerable<TimeTable> timeTables, List<RecentTrain> gefunden, List<XElement> fehlend) // 8.8.7-osm.216
    { // 8.8.7-osm.216
      List<XElement> liste = eintraege.ToList(); // 8.8.7-osm.216
      var gesucht = new HashSet<string>(liste.Select(x => x.Element("train")?.Value ?? ""), StringComparer.OrdinalIgnoreCase); // 8.8.7-osm.216
      var zuege = new Dictionary<string, List<Zug>>(StringComparer.OrdinalIgnoreCase); // 8.8.7-osm.216
      foreach (Zug t in trains) // 8.8.7-osm.216
      {
        //using FileStream fs = new(path, FileMode.Open, FileAccess.Read, FileShare.Read); // 8.8.7-osm.216
        string datei; // 8.8.7-osm.216
        try
        {
          //using XmlReader reader = XmlReader.Create(fs); // 8.8.7-osm.216
          //XDocument doc = XDocument.Load(reader); // 8.8.7-osm.216
          //LoadDocument(doc.Root, trains, timeTables); // 8.8.7-osm.216
          datei = DateiVon(t); // 8.8.7-osm.216
        }
        //catch { } // 8.8.7-osm.216
        catch (Exception ex) // 8.8.7-osm.216
        { // 8.8.7-osm.216
          _log.Debug("Favoriten: Zug ohne Datei uebersprungen: " + ex.Message); // 8.8.7-osm.216
          continue; // 8.8.7-osm.216
        } // 8.8.7-osm.216
        if (datei == null || !gesucht.Contains(datei)) // 8.8.7-osm.216
          continue; // 8.8.7-osm.216
        if (!zuege.TryGetValue(datei, out List<Zug>? gleicheDatei)) // 8.8.7-osm.216
          zuege[datei] = gleicheDatei = new List<Zug>(); // 8.8.7-osm.216
        gleicheDatei.Add(t); // 8.8.7-osm.216
      } // 8.8.7-osm.216

      List<TimeTable> fahrplaene = timeTables.ToList(); // 8.8.7-osm.216
      foreach (XElement xr in liste) // 8.8.7-osm.216
      { // 8.8.7-osm.216
        try // 8.8.7-osm.216
        { // 8.8.7-osm.216
          Zug? z = null; // 8.8.7-osm.216
          if (zuege.TryGetValue(xr.Element("train")?.Value ?? "", out List<Zug>? kandidaten)) // 8.8.7-osm.216
          { // 8.8.7-osm.216
            //string? nummer = xr.Element("nummer")?.Value; // 8.8.7-osm.216 // 8.8.7-osm.219
            //z = (nummer != null ? kandidaten.FirstOrDefault(k => k.Nummer == nummer) : null) // 8.8.7-osm.216 // 8.8.7-osm.219
              //?? (nummer == null || kandidaten.Count == 1 ? kandidaten[0] : null); // 8.8.7-osm.216 // 8.8.7-osm.219
            string? nummer = xr.Element("nummer")?.Value; // 8.8.7-osm.219
            // die Zuege sind parallel geladen, ihre Reihenfolge ist zufaellig - feste Reihenfolge, damit immer derselbe Zug gewaehlt wird
            kandidaten = kandidaten.OrderBy(k => k.Nummer, StringComparer.Ordinal).ThenBy(k => k.Gattung, StringComparer.Ordinal).ToList(); // 8.8.7-osm.219
            if (nummer != null) // 8.8.7-osm.219
            { // 8.8.7-osm.219
              z = kandidaten.FirstOrDefault(k => k.Nummer == nummer) ?? (kandidaten.Count == 1 ? kandidaten[0] : null); // 8.8.7-osm.219
            } // 8.8.7-osm.219
            else if (kandidaten.Count == 1) // 8.8.7-osm.219
            { // 8.8.7-osm.219
              z = kandidaten[0]; // 8.8.7-osm.219
            } // 8.8.7-osm.219
            else // 8.8.7-osm.219
            { // 8.8.7-osm.219
              // Eintrag einer aelteren Version ohne Zugnummer: der Kommentar enthaelt sie oft (Vorgabe "Gattung + Nummer")
              string kommentar = xr.Element("comment")?.Value ?? ""; // 8.8.7-osm.219
              z = kandidaten.Where(k => !string.IsNullOrEmpty(k.Nummer) && kommentar.Contains(k.Nummer)).OrderByDescending(k => k.Nummer.Length).FirstOrDefault() ?? kandidaten[0]; // 8.8.7-osm.219
              _log.Info($"Favorit ohne Zugnummer in {xr.Element("train")?.Value} ({kandidaten.Count} Zuege): {z.Gattung} {z.Nummer} angenommen"); // 8.8.7-osm.219
            } // 8.8.7-osm.219
          } // 8.8.7-osm.216
          if (z == null) // 8.8.7-osm.216
          { // 8.8.7-osm.216
            fehlend.Add(xr); // 8.8.7-osm.216
            continue; // 8.8.7-osm.216
          } // 8.8.7-osm.216
          TimeTable? timeTable = fahrplaene.FirstOrDefault(tt => tt.ID == z.BelongsToTimeTable); // 8.8.7-osm.216
          ZusiDocumentBase? doc = timeTable?.GetDocument(); // 8.8.7-osm.216
          string? timeTableName = doc != null ? Path.GetFileNameWithoutExtension(doc.Filename) : xr.Element("timetable")?.Value; // 8.8.7-osm.216
          gefunden.Add(new RecentTrain(z, timeTableName, xr.GetAttrValue("used", 1), xr.Element("comment")?.Value, xr.Element("gruppe")?.Value ?? "")); // 8.8.7-osm.216
        } // 8.8.7-osm.216
        catch (Exception ex) // 8.8.7-osm.216
        { // 8.8.7-osm.216
          _log.Error("Favorit nicht lesbar, bleibt gespeichert: " + ex); // 8.8.7-osm.216
          fehlend.Add(xr); // 8.8.7-osm.216
        } // 8.8.7-osm.216
      }
    }

    //---------------------------------------------------------------------
    // traegt die gefundenen Favoriten ein (UI-Thread)
    private void Uebernehmen(List<RecentTrain> gefunden, List<XElement> fehlend) // 8.8.7-osm.216
    { // 8.8.7-osm.216
      var ausDatei = new HashSet<RecentTrain>(); // 8.8.7-osm.216
      foreach (RecentTrain neu in gefunden) // 8.8.7-osm.216
      { // 8.8.7-osm.216
        int index = -1; // 8.8.7-osm.216
        for (int i = 0; i < Count && index < 0; i++) // 8.8.7-osm.216
        { // 8.8.7-osm.216
          if (GleicherZug(Items[i].Train, neu.Train)) // 8.8.7-osm.216
            index = i; // 8.8.7-osm.216
        } // 8.8.7-osm.216
        if (index < 0) // 8.8.7-osm.216
        { // 8.8.7-osm.216
          base.Add(neu); // 8.8.7-osm.216
        } // 8.8.7-osm.216
        else if (ausDatei.Contains(Items[index])) // 8.8.7-osm.216
        { // 8.8.7-osm.216
          // doppelt in der Datei (Folge des frueheren Fehlers beim Neuladen) - nur behalten, wenn sich die Angaben unterscheiden
          if ((Items[index].Comment ?? "") == (neu.Comment ?? "") && Items[index].Gruppe == neu.Gruppe) // 8.8.7-osm.216
            continue; // 8.8.7-osm.216
          base.Add(neu); // 8.8.7-osm.216
        } // 8.8.7-osm.216
        else // 8.8.7-osm.216
        { // 8.8.7-osm.216
          // waehrend des Ladens hinzugefuegt: Eintrag aus der Datei verwenden, neue Angaben behalten
          if (!string.IsNullOrEmpty(Items[index].Comment)) // 8.8.7-osm.216
            neu.Comment = Items[index].Comment; // 8.8.7-osm.216
          if (!string.IsNullOrEmpty(Items[index].Gruppe)) // 8.8.7-osm.216
            neu.Gruppe = Items[index].Gruppe; // 8.8.7-osm.216
          this[index] = neu; // 8.8.7-osm.216
        } // 8.8.7-osm.216
        ausDatei.Add(neu); // 8.8.7-osm.216
      } // 8.8.7-osm.216
      _nichtGefunden = fehlend; // 8.8.7-osm.216
      _geladen = true; // 8.8.7-osm.216
      if (_speichernNachLaden) // 8.8.7-osm.216
      { // 8.8.7-osm.216
        _speichernNachLaden = false; // 8.8.7-osm.216
        Save(); // 8.8.7-osm.216
      } // 8.8.7-osm.216
    } // 8.8.7-osm.216

    //---------------------------------------------------------------------
    public List<string> LoadTimeTableListFromFile()
    {
      _path = FileName;
      List<string> tmp = new();
      _log.Debug($"LoadTimeTableListFromFile: {_path}");

      if (File.Exists(_path))
      {
        //using FileStream fs = new(_path, FileMode.Open, FileAccess.Read, FileShare.Read); // 8.8.7-osm.216
        try
        {
          //using XmlReader reader = XmlReader.Create(fs); // 8.8.7-osm.216
          //XDocument doc = XDocument.Load(reader); // 8.8.7-osm.216
          XElement? wurzel = LiesDatei(_path); // 8.8.7-osm.216

          
          //foreach (XElement xr in doc.Root.Elements("recenttrain")) // 8.8.7-osm.216
          foreach (XElement xr in wurzel?.Elements("recenttrain") ?? Enumerable.Empty<XElement>()) // 8.8.7-osm.216
          {
            if (xr.Element("timetable") != null)
            {
              string timeTableName = xr.Element("timetable").Value;
              tmp.Add(timeTableName);
              //base.Add(new RecentTrain(null, timeTableName, xr.GetAttrValue("used", 1)));
              _log.Debug($"LoadTimeTableListFromFile: {timeTableName}");
            }
          }
          //tmp.Sort((x, y) => x.Used > y.Used ? -1 : (x.Used < y.Used ? 1 : 0));
          //tmp.ForEach(i => base.Add(i));
        }
        //catch { } // 8.8.7-osm.216
        catch (Exception ex) // 8.8.7-osm.216
        { // 8.8.7-osm.216
          _log.Error("LoadTimeTableListFromFile: " + ex); // 8.8.7-osm.216
        } // 8.8.7-osm.216
      }
      return tmp;
    }

    //---------------------------------------------------------------------
    public void Save()
    {
      //if (true) // 8.8.7-osm.216
      // nicht speichern, solange die Datei noch nicht gelesen ist - sonst fehlen die Favoriten aus der Datei
      if (!_geladen) // 8.8.7-osm.216
      { // 8.8.7-osm.216
        _log.Debug("Favoriten werden noch geladen - Speichern danach"); // 8.8.7-osm.216
        _speichernNachLaden = true; // 8.8.7-osm.216
        return; // 8.8.7-osm.216
      } // 8.8.7-osm.216
      try // 8.8.7-osm.216
      {
        XmlWriterSettings xmlWriterSettings = new()
        {
          Indent = true,
          OmitXmlDeclaration = false,
        };

        //EnsureDirectory(); // 8.8.7-osm.216

        //using XmlWriter writer = XmlWriter.Create(_path, xmlWriterSettings); // 8.8.7-osm.216
        //writer.WriteStartDocument(true); // 8.8.7-osm.216
        //SaveDocument(writer); // 8.8.7-osm.216
        //writer.WriteEndDocument(); // 8.8.7-osm.216
        SichereDatei.Schreibe(_path, tmp => // 8.8.7-osm.216
        { // 8.8.7-osm.216
          using XmlWriter writer = XmlWriter.Create(tmp, xmlWriterSettings); // 8.8.7-osm.216
          writer.WriteStartDocument(true); // 8.8.7-osm.216
          SaveDocument(writer); // 8.8.7-osm.216
          writer.WriteEndDocument(); // 8.8.7-osm.216
        }); // 8.8.7-osm.216
      }
      catch (Exception ex) // 8.8.7-osm.216
      { // 8.8.7-osm.216
        Meldung.Zeige(LocalizationManager.Translate("Die Favoriten konnten nicht gespeichert werden."), ex); // 8.8.7-osm.216
      } // 8.8.7-osm.216
    }

    //---------------------------------------------------------------------
    public void SaveAs(string path)
    {
      _path = path;
      Save();
    }

    //---------------------------------------------------------------------
    //private void EnsureDirectory() // 8.8.7-osm.216
    //{ // 8.8.7-osm.216
      //string dir = Path.GetDirectoryName(_path); // 8.8.7-osm.216
      //if (!Directory.Exists(dir)) // 8.8.7-osm.216
      //{ // 8.8.7-osm.216
        //Directory.CreateDirectory(dir); // 8.8.7-osm.216
      //} // 8.8.7-osm.216
    //} // 8.8.7-osm.216
    // EnsureDirectory: erledigt SichereDatei.Schreibe

    //---------------------------------------------------------------------
    //private void LoadDocument(XElement e, IEnumerable<Zug> trains, IEnumerable<TimeTable> timeTables) // 8.8.7-osm.216
    //{ // 8.8.7-osm.216
      //List<RecentTrain> tmp = new(); // 8.8.7-osm.216
      //foreach (XElement xr in e.Elements("recenttrain")) // 8.8.7-osm.216
      //{ // 8.8.7-osm.216
        //string trainFile = xr.Element("train").Value; // 8.8.7-osm.216
        //Zug z = trains.FirstOrDefault(t => // 8.8.7-osm.216
        //{ // 8.8.7-osm.216
          //DataPathType dpt = DataPathType.Unknown; // 8.8.7-osm.216
          //string s = Zusi.GetRelativePathOf(t.GetDocument().Filename, ref dpt); // 8.8.7-osm.216
          //return s == trainFile; // dpt != DataPathType.Unknown; // 8.8.7-osm.216
        //}); // 8.8.7-osm.216
        ////string trainFile = xr.Element("train").Value; // 8.8.7-osm.216
        ////Zug z = trains.FirstOrDefault(t => // 8.8.7-osm.216
        ////{ // 8.8.7-osm.216
        ////  DataPathType dpt = DataPathType.Unknown; // 8.8.7-osm.216
        ////  string s = Zusi.GetAbsolutePathOf(t.GetDocument().Filename, ref dpt); // 8.8.7-osm.216
        ////  return dpt != DataPathType.Unknown; // 8.8.7-osm.216
        ////}); // 8.8.7-osm.216
        //if (z != null) // 8.8.7-osm.216
        //{ // 8.8.7-osm.216
          //TimeTable timeTable = timeTables.FirstOrDefault(tt => tt.ID == z.BelongsToTimeTable); // 8.8.7-osm.216
          //ZusiDocumentBase doc = timeTable?.GetDocument(); // 8.8.7-osm.216
          //string timeTableName = doc != null ? Path.GetFileNameWithoutExtension(doc.Filename) : null; // 8.8.7-osm.216
          //string? comment = xr.Element("comment")?.Value; // 8.8.7-osm.216
          //string gruppe = xr.Element("gruppe")?.Value ?? ""; // 8.8.4-osm.22 // 8.8.7-osm.216
          //Application.Current.Dispatcher.Invoke(() => // 8.8.7-osm.216
          //{ // 8.8.7-osm.216
            //// Code to modify your ObservableCollection // 8.8.7-osm.216
            ////base.Add(new RecentTrain(z, timeTableName, xr.GetAttrValue("used", 1),comment)); // 8.8.4-osm.22 // 8.8.7-osm.216
            //base.Add(new RecentTrain(z, timeTableName, xr.GetAttrValue("used", 1), comment, gruppe)); // 8.8.4-osm.22: gruppe // 8.8.7-osm.216
          //}); // 8.8.7-osm.216
          ////base.Add(new RecentTrain(z, timeTableName, xr.GetAttrValue("used", 1))); // 8.8.7-osm.216
        //} // 8.8.7-osm.216
      //} // 8.8.7-osm.216
      //tmp.Sort((x, y) => x.Used > y.Used ? -1 : (x.Used < y.Used ? 1 : 0)); // 8.8.7-osm.216
      //tmp.ForEach(i => base.Add(i)); // 8.8.7-osm.216
    //} // 8.8.7-osm.216
    // LoadDocument: ersetzt durch Zuordnen/Uebernehmen

    //---------------------------------------------------------------------
    private void SaveDocument(XmlWriter writer)
    {
      writer.WriteStartElement("recenttrains");
      foreach (RecentTrain item in Items)
      {
        item.Save(writer);
      }
      foreach (XElement x in _nichtGefunden) // 8.8.7-osm.216
      { // 8.8.7-osm.216
        x.WriteTo(writer); // 8.8.7-osm.216
      } // 8.8.7-osm.216
      writer.WriteEndElement();
    }
  }
}
