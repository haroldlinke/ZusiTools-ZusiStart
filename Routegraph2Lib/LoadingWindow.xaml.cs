// LoadingWindow.xaml.cs
// Version: 8.8.7-osm.225 (2026-12-29) - Wartefenster wird immer geschlossen, Abbruch gilt nicht mehr als Erfolg (Issue 94)
// Version: 8.8.7-osm.218 (2026-12-29) - Fehler abfangen und melden, statt ZusiStart zu beenden (Issue 76)
// Version: 8.8.4-osm.65 (2026-11-28) - Strecken werden mit der ZusiKlassenlib2 gelesen (NetzLader, parallel) statt mit ZusiBfpl.dll
// Version: 8.8.4-osm.16 (2026-11-25) - beide Ladefenster werden immer geschlossen (sonst beendet sich ZusiStart nicht mehr)
// Version: 8.8.4-osm.5 (2026-11-24) - Fortschrittsbalken mit Prozentwert (BerechneFortschritt)
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
//using ZusiCLIProject.FileLibrary.Zusi3;
using ZusiCLIProject.Routegraph2;
//using ZusiCLIProject.FileLibrary.Zusi3; // 8.8.4-osm.65
using ZusiCLIProject.Routegraph2.Modell;   // 8.8.4-osm.65


namespace Z8Routegraph2n
{
    /// <summary>
    /// Interaktionslogik für LoadingWindow.xaml
    /// </summary>
    public partial class LoadingWindow : Window
    {
        public LoadingWindow()
        {
            InitializeComponent();
			m_defaultTitel = this.Title;
		}

		private string m_defaultTitel;
		private void SetzeTitel(IEnumerable<string> dateinamen)
		{
			if (dateinamen.Count() != 1)
			{
				this.Title = m_defaultTitel;
				return;
			}
			string single = dateinamen.Single();
			string dateiname = System.IO.Path.GetFileName(single);
			if (string.IsNullOrEmpty(dateiname))
				this.Title = m_defaultTitel;
			else
				this.Title = m_defaultTitel + " [" + dateiname + "]";
		}


		private bool m_canceling = false;
		private DateTime m_startedAt;
		private bool m_sucheStrDone = false;
		private int m_sucheStrNum = 0;
		private string m_sucheStrAktuell = "";
		private DateTime m_sucheStrAt;
		private bool m_ladeStrDone = false;
		private int m_ladeStrNum = 0;
		private int m_ladeFpnNum = 0;
		private DateTime m_ladeStrAt;
		private int m_linkStrNum = 0;
		private bool m_linkStrDone = false;
		private DateTime m_linkStrAt;
		private DateTime m_linkStrAfterDialogAt;

		private System.Windows.Threading.DispatcherTimer m_refreshingTimer = new();


		/** Liefert eine Liste von ST3-Dateien in diesem Verzeichnis zurueck. */
		// 8.8.4-osm.65: ohne ZusiBfpl.Datei - liegt ein Ordner in einem Datenverzeichnis, wird derselbe relative Ordner
		// in allen Datenverzeichnissen durchsucht (offizielle und eigene Daten)
		private IEnumerable<string>? FindeSt3Rekursiv(IEnumerable<string> zusiDataDirs, IEnumerable<string>? ordnernamen, string filter)
		{
			if (ordnernamen == null)
				return null;
			var value = new List<string>();
			foreach (var dateiname in ordnernamen)
			{
				if (m_canceling)
					return null;
				string? relativ = null;
				foreach (var pfad1 in zusiDataDirs)
				{
					string basis = pfad1.TrimEnd('\\') + "\\";
					if (dateiname.StartsWith(basis, StringComparison.OrdinalIgnoreCase) || string.Equals(dateiname.TrimEnd('\\'), pfad1.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
					{
						relativ = dateiname.Length > basis.Length ? dateiname.Substring(basis.Length) : "";
						break;
					}
				}
				if (relativ == null)
				{
					FindeSt3RekursivIntern(dateiname, filter, value);
					continue;
				}
				foreach (var pfad2 in zusiDataDirs)
				{
					if (m_canceling)
						return null;
					var pfad3 = System.IO.Path.Combine(pfad2, relativ);
					if (!System.IO.Directory.Exists(pfad3))
						continue;
					FindeSt3RekursivIntern(pfad3, filter, value);
				}
			}
			return value;
		}
		// 8.8.4-osm.65: bisherige Fassung mit ZusiCLIProject.FileLibrary.Zusi3.Datei:
//		/** Liefert eine Liste von ST3-Dateien in diesem Verzeichnis zurueck. */
//		private IEnumerable<string>? FindeSt3Rekursiv(IEnumerable<string> zusiDataDirs, IEnumerable<string>? ordnernamen, string filter)
//		{
//			if (ordnernamen == null)
//				return null;
//			var value = new List<string>();
//			foreach (var dateiname in ordnernamen)
//			{
//				var dat = new Datei();
//				dat.Dateiname = dateiname;
//				foreach (var pfad1 in zusiDataDirs)
//				{
//					if (m_canceling)
//						return null;
//					if (!dat.Dateiname.ToLower().StartsWith(pfad1.ToLower()))
//						continue;
//					dat.Dateiname = dateiname.Substring(pfad1.Length);
//					if (dat.Dateiname.StartsWith("\\"))
//						dat.Dateiname = dat.Dateiname.Substring(1);
//
//					foreach (var pfad2 in zusiDataDirs)
//					{
//						if (m_canceling)
//							return null;
//						var pfad3 = System.IO.Path.Combine(pfad2, dat.Dateiname);
//						if (!System.IO.Directory.Exists(pfad3))
//							continue;
//						FindeSt3RekursivIntern(pfad3, filter, value);
//					}
//					goto exitForDateiname;
//				}
//				{
//					if (m_canceling)
//						return null;
//					FindeSt3RekursivIntern(dateiname, filter, value);
//				}
//				exitForDateiname:
//				;
//			}
//			return value;
//		}
		private void FindeSt3RekursivIntern(string dir, string filter, List<string> value)
		{
			if (m_canceling)
				return;
			m_sucheStrAktuell = dir;
			//var subfiles = System.IO.Directory.GetFiles(dir, filter, System.IO.SearchOption.TopDirectoryOnly); // 8.8.7-osm.218
			string[] subfiles; // 8.8.7-osm.218
			string[] subdirs; // 8.8.7-osm.218
			try // 8.8.7-osm.218
			{ // 8.8.7-osm.218
				subfiles = System.IO.Directory.GetFiles(dir, filter, System.IO.SearchOption.TopDirectoryOnly); // 8.8.7-osm.218
				subdirs = System.IO.Directory.GetDirectories(dir, "*", System.IO.SearchOption.TopDirectoryOnly); // 8.8.7-osm.218
			} // 8.8.7-osm.218
			catch (Exception ex) when (ex is UnauthorizedAccessException || ex is System.IO.IOException) // 8.8.7-osm.218
			{ // 8.8.7-osm.218
				LogHelper.LogException(ex, "Ordner uebersprungen: " + dir); // 8.8.7-osm.218
				return; // 8.8.7-osm.218
			} // 8.8.7-osm.218
			m_sucheStrNum += subfiles.Length;
			value.AddRange(subfiles);
			//var subdirs = System.IO.Directory.GetDirectories(dir, "*", System.IO.SearchOption.TopDirectoryOnly); // 8.8.7-osm.218
			foreach (var subdir in subdirs)
			{
				FindeSt3RekursivIntern(subdir, filter, value);
			}
		}


		/** Oeffnet Streckendateien und fuegt sie zur Liste der offenen Strecken hinzu. */
		// 8.8.4-osm.65: Lesen und Verknuepfen ueber NetzLader (ZusiKlassenlib2) statt ZusiBfpl.dll
		//private void OeffneStrecken(IEnumerable<string> zusiDataDirs, IEnumerable<string> dateinamen, Streckennetz streckennetz, bool anfuegen, bool ausDatenverzeichnis, System.Threading.SynchronizationContext synchronizationContext) // 8.8.7-osm.225
		/// <returns>false bei Abbruch: das Netz ist dann unveraendert</returns>
		private bool OeffneStrecken(IEnumerable<string> zusiDataDirs, IEnumerable<string> dateinamen, Streckennetz streckennetz, bool anfuegen, bool ausDatenverzeichnis, System.Threading.SynchronizationContext synchronizationContext) // 8.8.7-osm.225
		{
			m_sucheStrNum = dateinamen.Count();
			m_sucheStrAt = DateTime.Now;
			m_sucheStrDone = true;
			var messages = new List<string>();

			m_fortschritt = new NetzLadeFortschritt { Gefunden = m_sucheStrNum, Abbrechen = () => m_canceling };
			bool ok = NetzLader.Lade(dateinamen, streckennetz, anfuegen, ausDatenverzeichnis, m_fortschritt, messages, out bool hasErrors);
			m_ladeStrAt = DateTime.Now;
			m_ladeStrDone = true;
			m_linkStrAt = DateTime.Now;
			m_linkStrAfterDialogAt = m_linkStrAt;
			m_linkStrDone = true;
			System.Diagnostics.Debug.WriteLine("Lesen + Linken der Strecke in {0}", m_linkStrAt.Subtract(m_sucheStrAt));
			if (!ok)
				//return; // 8.8.7-osm.225
				return false; // 8.8.7-osm.225

			if (messages.Count > 0)
				//WPF bekommt es offenbar nicht hin, die MessageBox mit Visuellen Stilen zu zeichnen...
				synchronizationContext.Send(delegate(object? o)
				{
					System.Windows.Forms.MessageBox.Show((hasErrors ? "Fehler beim Laden:" : "Hinweis:") + "\r\n" + string.Join("\r\n", messages.Take(40)) + (messages.Count > 40 ? "\r\n..." : ""), hasErrors ? "Fehler beim Laden:" : "Hinweis:");
				}, null);
			m_linkStrAfterDialogAt = DateTime.Now;
			return true; // 8.8.7-osm.225
		}
		private NetzLadeFortschritt? m_fortschritt; // 8.8.4-osm.65
		// 8.8.4-osm.65: bisherige Fassung mit ZusiBfpl.dll (Datei.LoadAsync, FillParentBuffer, RefreshStreckenelementNachfolgerBuffer):
//		/** Oeffnet Streckendateien und fuegt sie zur Liste der offenen Strecken hinzu. */
//		private void OeffneStrecken(IEnumerable<string> zusiDataDirs, IEnumerable<string> dateinamen, Streckennetz streckennetz, bool anfuegen, System.Threading.SynchronizationContext synchronizationContext)
//		{
//			m_sucheStrNum = dateinamen.Count();
//			m_sucheStrAt = DateTime.Now;
//			m_sucheStrDone = true;
//			var messages = new List<string>();
//			bool hasErrors = false;
//
//			var datList = new List<Datei>();
//			var bufA = new Dictionary<string, Task<Zusi>>(System.StringComparer.InvariantCultureIgnoreCase);
//			if (anfuegen)
//				foreach (var kv in streckennetz)
//					bufA.Add(kv.Key, Task<Zusi>.FromResult(kv.Value.ParentBuffer));
//			foreach (var dateiname in dateinamen)
//			{
//				if (m_canceling)
//					return;
//				var dat = new ZusiCLIProject.FileLibrary.Zusi3.Datei();
//				dat.Dateiname = dateiname;
//				foreach (var pfad1 in zusiDataDirs)
//				{
//					if (!dat.Dateiname.ToLower().StartsWith(pfad1.ToLower()))
//						continue;
//					dat.Dateiname = dateiname.Substring(pfad1.Length);
//					if (dat.Dateiname.StartsWith("\\"))
//						dat.Dateiname = dat.Dateiname.Substring(1);
//					if (dateiname.ToLower() != Datei.TryFindFirstExistingFile(zusiDataDirs, dat.Dateiname).ToLower())
//						messages.Add("Datei " + dat.Dateiname + " wird aus den Eigenen Daten geladen.");
//					if (bufA.ContainsKey(dat.Dateiname))
//						messages.Add("Datei " + dat.Dateiname + " bereits geladen.");
//					break;
//				}
//				datList.Add(dat);
//			}
//			var datListNoAddList = new List<Datei>();
//			while ((datListNoAddList.Count + datList.Count) > 0)
//			{
//				if (m_canceling)
//					return;
//				while (datList.Count > 0)
//				{
//					if (m_canceling)
//						return;
//					Datei dat = datList[0];
//					datList.RemoveAt(0);
//					dat.LoadAsync(zusiDataDirs, bufA);
//					datListNoAddList.Add(dat);
//				}
//				if (datListNoAddList.Count > 0)
//				{
//					Datei dat = datListNoAddList[0];
//					datListNoAddList.RemoveAt(0);
//
//					try
//					{
//						if (dat.Content.Fahrplaene.Length > 0)
//							m_ladeFpnNum++;
//						else
//							m_ladeStrNum++;
//						foreach (var f1 in dat.Content.Fahrplaene) //Der Aufruf von dat.Content sorgt dafür, dass das Loading finalisiert wird.
//						{
//							foreach (var fs1 in f1.Streckendateien)
//							{
//								++m_sucheStrNum;
//								datList.Add(fs1.Datei);
//							}
//						}
//					}
//					catch (Exception ex)
//					{
//						messages.Add("Fehler beim Laden von " + dat.Dateiname + " (" + ex.Message + ")");
//						hasErrors = true;
//					}
//
//				}
//			}
//			m_ladeStrAt = DateTime.Now;
//			m_ladeStrDone = true;
//			var buf = new Dictionary<string, Zusi>(System.StringComparer.InvariantCultureIgnoreCase);
//			foreach (var kv in bufA)
//			{
//				if (!kv.Value.IsFaulted)
//					buf.Add(kv.Key, kv.Value.Result);
//			}
//			var clearBuf = new List<string>();
//			foreach (var b in buf)
//			{
//				if (m_canceling)
//					return;
//				try
//				{
//					var sub = b.Value.CollectDateiSubmemberExceptHauptlandschaft();
//					foreach (var dat1 in sub)
//					{
//						dat1.Peek(buf);
//					}
//					b.Value.FillParentBuffer();
//				}
//				catch (Exception ex)
//				{
//					messages.Add("Fehler beim Vorbereiten von " + b.Key + " (" + ex.Message + ")");
//					hasErrors = true;
//					clearBuf.Add(b.Key);
//				}
//				++m_linkStrNum;
//			}
//			foreach (string b in clearBuf)
//				buf.Remove(b);
//			clearBuf.Clear();
//			foreach (var b in buf)
//			{
//				try
//				{
//					foreach (Strecke s in b.Value.Strecken)
//					{
//						s.UpdateBufferIfInvalidated();
//						s.LoadReferenzenDestinationBuffer();
//						foreach (Strecke.Referenz.Eintrag e in b.Value.CollectReferenzSubmember())
//						{
//							e.TryLoad(s);
//						}
//					}
//				}
//				catch (Exception ex)
//				{
//					messages.Add("Fehler beim Linken von " + b.Key + " (" + ex.Message + ")");
//					hasErrors = true;
//					clearBuf.Add(b.Key);
//				}
//				++m_linkStrNum;
//			}
//			foreach (var b in buf)
//			{
//				try
//				{
//					foreach (Strecke s in b.Value.Strecken)
//					{
//						s.RefreshStreckenelementNachfolgerBuffer(delegate (int src, Datei d1, int target) { });
//					}
//				}
//				catch (Exception ex)
//				{
//					messages.Add("Fehler beim Linken von " + b.Key + " (" + ex.Message + ")");
//					hasErrors = true;
//					clearBuf.Add(b.Key);
//				}
//				++m_linkStrNum;
//			}
//			foreach (string b in clearBuf)
//				buf.Remove(b);
//			clearBuf.Clear();
//			var streckenMitUtmPunkt = new Dictionary<string, Zusi>(System.StringComparer.InvariantCultureIgnoreCase);
//			foreach (var b in buf)
//			{
//				foreach (Strecke s in b.Value.Strecken)
//				{
//					if (s.UTMPoint.Zone != 0 && !streckenMitUtmPunkt.ContainsKey(b.Key))
//						streckenMitUtmPunkt.Add(b.Key, b.Value);
//				}
//			}
//
//
//			m_linkStrAt = DateTime.Now;
//			m_linkStrAfterDialogAt = m_linkStrAt;
//			m_linkStrDone = true;
//			var timeDiff = m_linkStrAt.Subtract(m_sucheStrAt);
//			System.Diagnostics.Debug.WriteLine("Lesen + Linken der Strecke in {0}", timeDiff);
//
//			if (messages.Count > 0)
//				//WPF bekommt es offenbar nicht hin, die MessageBox mit Visuellen Stilen zu zeichnen...
//				//System.Windows.Application.Current.Dispatcher.Invoke(delegate ()
//				synchronizationContext.Send(delegate(object? o)
//				{
//					System.Windows.Forms.MessageBox.Show((hasErrors ? "Fehler beim Laden:" : "Hinweis:") + "\r\n" + string.Join("\r\n", messages.ToArray()), hasErrors ? "Fehler beim Laden:" : "Hinweis:");
//				}, null);
//			m_linkStrAfterDialogAt = DateTime.Now;
//			if (!anfuegen)
//				streckennetz.Clear();
//			streckennetz.AddByBuffer((streckenMitUtmPunkt.Count > 0) ? streckenMitUtmPunkt : buf);
//
//			//ActionModulAnfuegen.IsEnabled = !m_streckennetz.IsEmpty;
//			//ActionOrdnerAnfuegen.IsEnabled = !m_streckennetz.IsEmpty;
//		}


		private bool OeffneDateienIntern(IEnumerable<string> zusiDataDirs, IEnumerable<string> ausgewaehlteDateien, Streckennetz streckennetz, bool anfuegen, bool findeSt3Rekursiv, System.Threading.SynchronizationContext synchronizationContext)
		{
			//IEnumerable<string> ordnernamen = ZeigeOrdnerOeffnenDialog();
			//IEnumerable<string>? dateinamen = FindeSt3RekursivAssyncGui(ordnernamen, "*.st3");
			IEnumerable<string>? dateinamen;
			if (findeSt3Rekursiv)
				dateinamen = FindeSt3Rekursiv(zusiDataDirs, ausgewaehlteDateien, "*.st3");
			else
				dateinamen = ausgewaehlteDateien;

			if (dateinamen != null && dateinamen.GetEnumerator().MoveNext())
			{
				//OeffneStrecken(zusiDataDirs, dateinamen, streckennetz, anfuegen, findeSt3Rekursiv, synchronizationContext); // 8.8.4-osm.65 findeSt3Rekursiv = aus Datenverzeichnis // 8.8.7-osm.225
				//return true; // 8.8.7-osm.225
				return OeffneStrecken(zusiDataDirs, dateinamen, streckennetz, anfuegen, findeSt3Rekursiv, synchronizationContext); // 8.8.4-osm.65 findeSt3Rekursiv = aus Datenverzeichnis // 8.8.7-osm.225
			}
			else
				return false;

		}

		private bool m_fertig = false; // Fenster darf geschlossen werden; vorher gilt das X als "Abbrechen" // 8.8.7-osm.225

		/// <summary>Laedt die Dateien in das Netz. Liefert false bei Abbruch oder Fehler, das Netz ist dann nicht (vollstaendig)
		/// geladen und beforeCloseDialog wurde nicht oder nicht bis zum Ende ausgefuehrt.</summary>
		public static bool OeffneDateien(IEnumerable<string> zusiDataDirs, IEnumerable<string> ausgewaehlteDateien, Streckennetz streckennetz, bool anfuegen, bool findeSt3Rekursiv, Action<LoadingWindow?> beforeCloseDialog)
		{
			if (ausgewaehlteDateien.Count() == 0)
				return false;

			var value = new LoadingWindow();
			var reference = new LoadingWindow();
			bool success = false;
			value.SetzeTitel(ausgewaehlteDateien);
			value.m_startedAt = DateTime.Now;

			value.m_refreshingTimer.Interval = new TimeSpan(0, 0, 0, 0, 100);
			value.m_refreshingTimer.Tick += new EventHandler(delegate (object? sender, EventArgs e)
			{
				value.AktualisiereGui(reference);
			});

			//var syncCtx = System.Threading.SynchronizationContext.Current; // 8.8.7-osm.225
			value.Closing += delegate (object? sender, System.ComponentModel.CancelEventArgs e) // 8.8.7-osm.225
			{ // 8.8.7-osm.225
				if (value.m_fertig) // 8.8.7-osm.225
					return; // 8.8.7-osm.225
				e.Cancel = true; // das Laden laeuft noch: abbrechen, geschlossen wird danach // 8.8.7-osm.225
				value.m_canceling = true; // 8.8.7-osm.225
				value.btnCancel.IsEnabled = false; // 8.8.7-osm.225
			}; // 8.8.7-osm.225

			System.Threading.SynchronizationContext syncCtx = System.Threading.SynchronizationContext.Current ?? new System.Windows.Threading.DispatcherSynchronizationContext(value.Dispatcher); // 8.8.7-osm.225
			var loadingTask = Task.Run(delegate ()
			{
				success = value.OeffneDateienIntern(zusiDataDirs, ausgewaehlteDateien, streckennetz, anfuegen, findeSt3Rekursiv, syncCtx);
			});

			//if (loadingTask.Wait(500)) // 8.8.7-osm.218
			bool fertig; // 8.8.7-osm.218
			try // 8.8.7-osm.218
			{
				fertig = loadingTask.Wait(500); // 8.8.7-osm.218
			} // 8.8.7-osm.218
			catch (AggregateException ex) // 8.8.7-osm.218
			{ // 8.8.7-osm.218
				value.m_fertig = true; // 8.8.7-osm.225
				value.Close(); // 8.8.7-osm.218
				reference.Close(); // 8.8.7-osm.218
				MeldeLadefehler(ex); // 8.8.7-osm.218
				return false; // 8.8.7-osm.218
			} // 8.8.7-osm.218
			if (fertig) // 8.8.7-osm.218
			{ // 8.8.7-osm.218
				// 8.8.4-osm.16: nie angezeigte Fenster trotzdem schliessen - WPF zaehlt sie ab dem Konstruktor als offen,
				// die Anwendung wuerde sich sonst beim Schliessen des Hauptfensters nicht beenden
				value.m_fertig = true; // 8.8.7-osm.225
				value.Close();
				reference.Close();
				if (success)
					beforeCloseDialog(null);
				return success;
			}

			Exception? ansichtFehler = null; // 8.8.7-osm.225
			value.AktualisiereGui(reference);
			//if (syncCtx == null) // 8.8.7-osm.225
				//throw new InvalidOperationException(); // 8.8.7-osm.225
			loadingTask.ContinueWith(delegate(Task t)
			{
				//System.Windows.Application.Current.Dispatcher.Invoke(delegate ()
				syncCtx.Post(delegate(object? o)
				{
					value.AktualisiereGui(reference);
					value.UpdateLayout();
					var refreshingTimer = new System.Windows.Threading.DispatcherTimer();
					refreshingTimer.Interval = new TimeSpan(0, 0, 0, 0, 10);
					refreshingTimer.Tick += new EventHandler(delegate (object? sender, EventArgs e)
					{
						refreshingTimer.Stop();
						//if (success) // 8.8.7-osm.225
							//beforeCloseDialog(value); // 8.8.7-osm.225
						//value.m_refreshingTimer.Stop(); // 8.8.7-osm.225
						//value.Close(); // 8.8.7-osm.225
						//reference.Close(); // 8.8.4-osm.16: wurde nie geschlossen // 8.8.7-osm.225
						try // 8.8.7-osm.225
						{ // 8.8.7-osm.225
							if (success) // 8.8.7-osm.225
								beforeCloseDialog(value); // 8.8.7-osm.225
						} // 8.8.7-osm.225
						catch (Exception ex) // 8.8.7-osm.225
						{ // 8.8.7-osm.225
							ansichtFehler = ex; // wird nach dem Schliessen gemeldet // 8.8.7-osm.225
						} // 8.8.7-osm.225
						finally // 8.8.7-osm.225
						{ // 8.8.7-osm.225
							value.m_refreshingTimer.Stop(); // 8.8.7-osm.225
							value.m_fertig = true; // 8.8.7-osm.225
							value.Close(); // 8.8.7-osm.225
							reference.Close(); // 8.8.4-osm.16: wurde nie geschlossen // 8.8.7-osm.225
						} // 8.8.7-osm.225
					});
					refreshingTimer.Start();
				}, null);
			});

			value.m_refreshingTimer.Start();
			//value.ShowDialog(); // 8.8.7-osm.225
			try // 8.8.7-osm.225
			{ // 8.8.7-osm.225
				value.ShowDialog(); // 8.8.7-osm.225
			} // 8.8.7-osm.225
			finally // 8.8.7-osm.225
			{ // 8.8.7-osm.225
				value.m_refreshingTimer.Stop(); // 8.8.7-osm.225
				value.m_fertig = true; // 8.8.7-osm.225
				value.Close(); // 8.8.7-osm.225
				reference.Close(); // 8.8.7-osm.225
			} // 8.8.7-osm.225
			if (ansichtFehler != null) // 8.8.7-osm.225
			{ // 8.8.7-osm.225
				MeldeLadefehler(new AggregateException(ansichtFehler)); // 8.8.7-osm.225
				return false; // 8.8.7-osm.225
			} // 8.8.7-osm.225
			if (loadingTask.IsFaulted) // 8.8.7-osm.218
			{ // 8.8.7-osm.218
				MeldeLadefehler(loadingTask.Exception); // 8.8.7-osm.218
				return false; // 8.8.7-osm.218
			} // 8.8.7-osm.218
			return success;
		}

		private static void MeldeLadefehler(AggregateException? fehler) // 8.8.7-osm.218
		{ // 8.8.7-osm.218
			Exception ex = fehler?.GetBaseException() ?? new InvalidOperationException(); // 8.8.7-osm.218
			LogHelper.LogException(ex, "Strecken laden fehlgeschlagen"); // 8.8.7-osm.218
			MessageBox.Show(RoutegraphHost.Current.Uebersetze("Die Strecken konnten nicht geladen werden.") + "\n\n" + ex.Message, "Routegraph", MessageBoxButton.OK, MessageBoxImage.Error); // 8.8.7-osm.218
		} // 8.8.7-osm.218



		private bool AktualisiereGui(LoadingWindow reference)
		{
			var now = DateTime.Now;
			if (m_fortschritt != null) // 8.8.4-osm.65 Zaehler aus dem NetzLader
			{
				m_sucheStrNum = Math.Max(m_sucheStrNum, m_fortschritt.Gefunden);
				m_ladeFpnNum = m_fortschritt.FahrplaeneGeladen;
				m_ladeStrNum = m_fortschritt.StreckenGeladen;
				m_linkStrNum = m_fortschritt.Verknuepft;
				if (!m_ladeStrDone && m_fortschritt.Verknuepft > 0)
				{
					m_ladeStrDone = true;
					m_ladeStrAt = now;
				}
			}
			pbFortschritt.Value = BerechneFortschritt(); // 8.8.4-osm.5
			if (!m_sucheStrDone)
			{
				lblSuchen.Content = $"{reference.lblSuchen.Content} ({m_sucheStrNum} gefunden, {now.Subtract(m_startedAt).ToString("%m\\:ss")}, {m_sucheStrAktuell})";
			}
			else if (!reference.m_sucheStrDone)
			{
				lblSuchen.Content = $"{reference.lblSuchen.Content} Fertig! ({m_sucheStrNum} in {m_sucheStrAt.Subtract(m_startedAt).ToString("%m\\:ss\\.fff")})";
				reference.m_sucheStrDone = true;
			}

			if (!m_sucheStrDone)
			{ }
			else if (!m_ladeStrDone)
			{
				lblLaden.Content = $"{reference.lblLaden.Content} ({m_ladeFpnNum} Fpl, {m_ladeStrNum} Str von {m_sucheStrNum}, {now.Subtract(m_sucheStrAt).ToString("%m\\:ss")})";
			}
			else if (!reference.m_ladeStrDone)
			{
				lblLaden.Content = $"{reference.lblLaden.Content} Fertig! ({m_ladeFpnNum} Fpl, {m_ladeStrNum} Str, in {m_ladeStrAt.Subtract(m_sucheStrAt).ToString("%m\\:ss\\.fff")})";
				reference.m_ladeStrDone = true;
			}

			if (!m_ladeStrDone)
			{ }
			else if (!m_linkStrDone)
			{
				lblLink.Content = $"{reference.lblLink.Content} ({((double)m_linkStrNum / Math.Max(1, m_sucheStrNum) * 100.0).ToString("0")} %, {now.Subtract(m_ladeStrAt).ToString("%m\\:ss")})"; // 8.8.4-osm.65 ein Durchgang statt drei
			}
			else if (!reference.m_linkStrDone)
			{
				lblLink.Content = $"{reference.lblLink.Content} Fertig! (in {m_linkStrAt.Subtract(m_ladeStrAt).ToString("%m\\:ss\\.fff")})";
				reference.m_linkStrDone = true;
				btnCancel.IsEnabled = false;
				return true;
			}

			if (!m_linkStrDone)
			{ }
			else
			{
				lblView.Content = $"{reference.lblView.Content} ({now.Subtract(m_linkStrAfterDialogAt).ToString("%m\\:ss")})";
			}

			return false;
		}

		/** 8.8.4-osm.5: Fortschritt in Prozent: Suchen 0-10, Laden 10-55, Verknuepfen 55-95, Ansicht vorbereiten 95-100. */
		private double BerechneFortschritt()
		{
			int gesamt = Math.Max(1, m_sucheStrNum);
			if (!m_sucheStrDone)
				return 5;
			if (!m_ladeStrDone)
				return 10 + 45.0 * Math.Min(1.0, (double)(m_ladeStrNum + m_ladeFpnNum) / gesamt);
			if (!m_linkStrDone)
				return 55 + 40.0 * Math.Min(1.0, (double)m_linkStrNum / gesamt); // 8.8.4-osm.65 ein Durchgang
			return 97;
		}

		private void btnCancel_Click(object sender, RoutedEventArgs e)
		{
			m_canceling = true;
			btnCancel.IsEnabled = false;
		}
	}
}
