// FahrstrassenDetailsFenster.cs - Version: 8.8.4-osm.69 (2026-11-28) - Fahrstrassen-Details (portiert aus routegraph2 0.1.22, ohne Signalbilder)
//
// Links: alle Eintraege der Fahrstrasse (Start, Ziel, Register, Weichen, Signale, Vorsignale, Aufloesung ...).
// Auswahl markiert das Element im Routegraph mit einem roten Kreis, Doppelklick zentriert die Karte darauf.
// Rechts: Vorgaenger-Fahrstrassen (Ziel = Start der aktuellen) und Nachfolger-Fahrstrassen (Start = Ziel der aktuellen);
// Doppelklick wechselt zu dieser Fahrstrasse.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ZusiCLIProject.Routegraph2.Modell;

namespace ZusiCLIProject.Routegraph2
{
  public class FahrstrassenDetailsFenster : Window
  {
    /// <summary>Gewaehltes Element (null = keine Auswahl / nicht aufgeloest).</summary>
    public event Action<Strecke.ElementInfo?>? ElementAusgewaehlt;
    public event Action<Strecke.ElementInfo>? ElementDoppelklick;
    /// <summary>Index in der Fahrstrassenliste des Routegraphs.</summary>
    public event Action<int>? WechselZuFahrstrasse;

    private readonly TextBlock m_titel = new() { FontWeight = FontWeights.Bold, Margin = new Thickness(4), TextWrapping = TextWrapping.Wrap };
    private readonly ListBox m_elemente = new();
    private readonly ListBox m_vorgaenger = new();
    private readonly ListBox m_nachfolger = new();

    private record ElementZeile(string Text, Strecke.ElementInfo? Ziel, string Tooltip);
    private record FahrstrZeile(string Text, int Index, string Tooltip);

    public FahrstrassenDetailsFenster()
    {
      Title = "Fahrstraßen-Details";
      Width = 720;
      Height = 480;
      WindowStartupLocation = WindowStartupLocation.CenterOwner;

      var grid = new Grid();
      grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
      grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
      grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(3, GridUnitType.Star) });
      grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) });

      Grid.SetColumnSpan(m_titel, 2);
      grid.Children.Add(m_titel);

      var links = Gruppe("Elemente", m_elemente);
      Grid.SetRow(links, 1);
      grid.Children.Add(links);

      var rechts = new Grid();
      rechts.RowDefinitions.Add(new RowDefinition());
      rechts.RowDefinitions.Add(new RowDefinition());
      var vg = Gruppe("Vorgänger-Fahrstraßen", m_vorgaenger);
      var ng = Gruppe("Nachfolger-Fahrstraßen", m_nachfolger);
      Grid.SetRow(ng, 1);
      rechts.Children.Add(vg);
      rechts.Children.Add(ng);
      Grid.SetRow(rechts, 1);
      Grid.SetColumn(rechts, 1);
      grid.Children.Add(rechts);
      Content = grid;

      m_elemente.DisplayMemberPath = nameof(ElementZeile.Text);
      m_vorgaenger.DisplayMemberPath = nameof(FahrstrZeile.Text);
      m_nachfolger.DisplayMemberPath = nameof(FahrstrZeile.Text);
      foreach (var lb in new[] { m_elemente, m_vorgaenger, m_nachfolger })
      {
        lb.ItemContainerStyle = TooltipStil();
      }

      m_elemente.SelectionChanged += (s, e) => ElementAusgewaehlt?.Invoke((m_elemente.SelectedItem as ElementZeile)?.Ziel);
      m_elemente.MouseDoubleClick += (s, e) =>
      {
        if (m_elemente.SelectedItem is ElementZeile z && z.Ziel != null)
          ElementDoppelklick?.Invoke(z.Ziel);
      };
      MouseButtonEventHandler wechsel = (s, e) =>
      {
        if ((s as ListBox)?.SelectedItem is FahrstrZeile f && f.Index >= 0)
          WechselZuFahrstrasse?.Invoke(f.Index);
      };
      m_vorgaenger.MouseDoubleClick += wechsel;
      m_nachfolger.MouseDoubleClick += wechsel;
    }

    private static GroupBox Gruppe(string titel, ListBox liste)
    {
      return new GroupBox { Header = titel, Margin = new Thickness(4), Content = liste };
    }

    private static Style TooltipStil()
    {
      var stil = new Style(typeof(ListBoxItem));
      stil.Setters.Add(new Setter(ToolTipProperty, new System.Windows.Data.Binding("Tooltip")));
      return stil;
    }

    /// <summary>Zeigt die Fahrstrasse mit dem Index (oder leert das Fenster bei index &lt; 0).</summary>
    public void ZeigeFahrstrasse(Streckennetz netz, IReadOnlyList<AufgeloesteFahrstrasse> liste, int index)
    {
      m_elemente.ItemsSource = null;
      m_vorgaenger.ItemsSource = null;
      m_nachfolger.ItemsSource = null;
      if (index < 0 || index >= liste.Count)
      {
        m_titel.Text = "Keine Fahrstraße ausgewählt";
        return;
      }
      var fs = liste[index];
      m_titel.Text = fs.Name + (fs.Typ.Length > 0 ? "  (" + fs.Typ + ")" : "") + (fs.Betriebsstelle.Length > 0 ? "  –  " + fs.Betriebsstelle : "");

      var zeilen = new List<ElementZeile>();
      foreach (var e in fs.Quelle.Eintraege)
      {
        var er = Fahrstrassen.LoeseVerweisAuf(netz, e.Verweis, out string fehler);
        string text = e.Art;
        string tooltip;
        if (er != null)
        {
          string signal = er.Signale.Count > 0
            ? (er.Signale[0].NameBetriebsstelle + " " + er.Signale[0].Signalname).Trim()
            : "";
          text += ": " + (signal.Length > 0 ? signal : "Element " + er.ParentBuffer.Nummer + (er.IstNorm ? " Norm" : " Gegen"));
          if (e.Wert.Length > 0)
            text += " – " + e.Wert;
          tooltip = $"Element {er.ParentBuffer.Nummer} ({(er.IstNorm ? "Norm" : "Gegen")}), Modul {e.Verweis.Modul}, Referenz {e.Verweis.Ref}";
        }
        else
        {
          text += ": (nicht aufgelöst)" + (e.Wert.Length > 0 ? " – " + e.Wert : "");
          tooltip = fehler;
        }
        zeilen.Add(new ElementZeile(text, er, tooltip));
      }
      m_elemente.ItemsSource = zeilen;

      // Vorgaenger/Nachfolger: gleiche Elemente und Richtung an Ziel bzw. Start
      var vorgaenger = new List<FahrstrZeile>();
      var nachfolger = new List<FahrstrZeile>();
      for (int i = 0; i < liste.Count; i++)
      {
        if (i == index || !liste[i].IstOk)
          continue;
        var andere = liste[i];
        string text = (andere.Betriebsstelle.Length > 0 ? andere.Betriebsstelle + ": " : "") + andere.Name;
        if (fs.Start != null && andere.Ziel != null && ReferenceEquals(andere.Ziel, fs.Start))
          vorgaenger.Add(new FahrstrZeile(text, i, andere.Typ));
        if (fs.Ziel != null && andere.Start != null && ReferenceEquals(andere.Start, fs.Ziel))
          nachfolger.Add(new FahrstrZeile(text, i, andere.Typ));
      }
      m_vorgaenger.ItemsSource = vorgaenger;
      m_nachfolger.ItemsSource = nachfolger;
    }
  }
}
