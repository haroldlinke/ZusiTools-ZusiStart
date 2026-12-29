// Meldung.cs - Version: 8.8.7-osm.215 (2026-12-29) - neu: Hinweise an den Anwender, die das Programm nicht anhalten
using log4net;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Threading;
using ZusiStart.Data;

namespace ZusiStart.Miscellaneous
{
  /// <summary>
  /// Zeigt Hinweise an den Anwender. Darf aus jedem Thread aufgerufen werden und kehrt sofort zurueck;
  /// mehrere Hinweise kurz hintereinander (z. B. beim Programmstart) erscheinen gemeinsam in einem Fenster.
  /// </summary>
  public static class Meldung
  {
    private static readonly ILog _log = LogManager.GetLogger(typeof(Meldung));
    private static readonly List<string> _wartend = new();

    public static void Zeige(string text, Exception? ex = null)
    {
      _log.Error(ex != null ? text + " " + ex : text);
      if (ex != null)
        text += "\n\n" + ex.Message;

      Dispatcher? dispatcher = Application.Current?.Dispatcher;
      if (dispatcher == null || dispatcher.HasShutdownStarted)
        return;
      lock (_wartend)
      {
        if (!_wartend.Contains(text))
          _wartend.Add(text);
        if (_wartend.Count > 1)
          return; // wird mit dem schon angemeldeten Fenster gezeigt
      }
      dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(ZeigeWartende));
    }

    private static void ZeigeWartende()
    {
      string text;
      lock (_wartend)
      {
        if (_wartend.Count == 0)
          return;
        text = string.Join("\n\n", _wartend);
        _wartend.Clear();
      }
      MessageBox.Show(text, LocalizationManager.Translate("Hinweis"), MessageBoxButton.OK, MessageBoxImage.Warning);
    }
  }
}
