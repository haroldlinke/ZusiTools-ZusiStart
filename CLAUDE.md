<!-- CLAUDE.md - Version: 8.8.6-osm.110 (2026-12-08) - Routegraph als Projekt Routegraph2Lib -->
<!-- CLAUDE.md - Version: 8.8.6-osm.109 (2026-12-08) - ZusiKlassenlib2 ersetzt durch NuGet-Paket ZusiKlassenLib -->
<!-- CLAUDE.md - Version: 8.8.5-osm.89 (2026-12-02) - Arbeitsanweisungen für Claude Code im Projekt ZusiStart -->

# ZusiStart – Hinweise für Claude Code

ZusiStart ist ein Open-Source-Werkzeug von Harold Linke für den Zugsimulator **Zusi 3**: komfortable Fahrplan- und Zugauswahl, Zugsuche, Favoriten, Tracking, Routegraph (Streckenkarte) u. a.
Projektseite: https://zusi-tools.de/zusistart.html – Quellen: https://github.com/haroldlinke/ZusiTools-ZusiStart

## Kommunikation

- Immer **auf Deutsch** antworten; die Oberfläche von ZusiStart ist deutsch.
- Sammelt Harold mehrere Punkte, zuerst kurz **nach Aufwand sortiert** antworten und erst umsetzen, wenn er „umsetzen“ schreibt. Einzelne klare Aufträge und blockierende Fehler sofort erledigen.
- Am Ende jeder Änderung eine kurze Tabelle **Datei | Version | Änderung** ausgeben.
- Vor größeren Umbauten (viele Dateien, Architektur) kurz den Plan nennen und Zustimmung abwarten.

## Technik

- C# / WPF, **.NET 8** (`net8.0-windows`, `win-x64`), Dock-Layout mit **AvalonDock** (Dirkster), Logging mit **log4net**, Karten mit GMap.NET (OSM).
- Lösung: `ZusiStart.sln`, Projekt `ZusiStart.csproj` (SDK-Stil, *.cs werden automatisch eingebunden).
- Wichtige Ordner:
  - `MainWindow.xaml(.cs)` + Teil-Klassen `MainWindow.*.cs` – Hauptfenster, Befehle, Dock-Fenster
  - `Data/DataManager.cs` – zentrale Daten (Fahrpläne, Züge, Fahrzeuge), Laden in zwei Phasen, Ereignis `ZuegeGeladen`
  - Zusi-Dateien (.fpn, .trn, .st3, .fzg …) liest und schreibt das NuGet-Paket **ZusiKlassenLib** (ab 8.1.0, Namespace `ZusiKlassenLib`, Repo haroldlinke/ZusiTools-ZusiKlassenLib); **die einzige Stelle, die Zusi-Daten liest**. Der frühere Ordner `ZusiKlassenlib2/` ist dort aufgegangen (8.8.6-osm.109); Änderungen an der Bibliothek dort machen und das Paket neu bauen (die alte ZusiBfpl.dll wird nicht mehr verwendet)
  - `Routegraph2Lib/` – Routegraph (Port von zusitools/routegraph2 0.1.22) als eigenes Projekt `Routegraph2Lib.csproj` (in ZusiStart.csproj per ProjectReference, Ordner vom ZusiStart-Build ausgeschlossen; NuGet-Paket Routegraph2Lib fuer ZusiMeter). Zugriffe auf die Anwendung nur ueber `RoutegraphHost.cs` (IRoutegraphHost, IRoutegraphEinstellungen = RG_*-Einstellungen, RoutegraphDaten); ZusiStart-Seite: `Data/ZusiStartRoutegraphHost.cs` (8.8.6-osm.110):
    - `modell.cs` (Strecke, Element, `NetzLader`, `StreckenLader`), `streckennetz.cs` (Verknüpfung der Module), `routegraphcache.cs` (Cache je Modul unter `%LOCALAPPDATA%\ZusiStart\RoutegraphCache`), `fahrstrassen.cs`
    - `view/streckescene.cs` (Szene), `view/streckeview.cs` (Zoom/Scroll, Zoom in Prozent), `view/graphicsitems/` (u. a. `GleisSammelItem` = alle Gleise eines Moduls je Stift in einer Geometrie, mit Detailstufen je Zoom)
    - Fahrstraßen-Finder (8.8.7-osm.195): `fahrwegsuche.cs` (alle Fahrwege ab einem Startsignal, Regeln und Reihenfolge wie zusitools/fahrstr_gen – Abweichungen machen die Bedingungen unbrauchbar), `bedingungsdatei.cs` (`<Modul>.fahrstr_gen.xml`), `bedingungsverwaltung.cs`, `ausschluesse.cs` (gesperrte Verbindungen je Fahrweg, maßgeblich sind gemeinsame Register, 8.8.7-osm.196), `kennlichtfahrstrassen.cs` (Fahrstraßen über Kennlichtsignale aus mehreren Abschnitten, Bedingungen gelten je Abschnitt, 8.8.7-osm.207), `FahrstrassenFinderLeiste.xaml(.cs)`, `BedingungenFenster.xaml(.cs)`, `RouteGraph2Control.Finder.cs`, `RouteGraph2Control.FinderFenster.cs` (Finder als eigenes Fenster)
    - `RouteGraph2Control.xaml(.cs)` – Menüs, Optionen, Vorladen, Vollbild, Zoomleiste
  - `Properties/` – `Settings.*`, `BuildVersion.cs`, `AsmInfo.cs`
- Einstellungen: Jede neue Einstellung **in drei Dateien** eintragen: `Properties/Settings.settings`, `Properties/Settings.Designer.cs`, `App.config`. Einstellungen werden pro exe-Pfad gespeichert (Debug und Release haben getrennte Einstellungen).

## Bauen und prüfen

- **Mit MSBuild aus Visual Studio bauen, nicht mit `dotnet build`** – das Projekt hat eine COM-Referenz (IWshRuntimeLibrary). MSBuild über vswhere finden:
  ```powershell
  $vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
  $msbuild = & $vswhere -latest -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
  & $msbuild ZusiStart.csproj /restore /p:Configuration=Debug /p:Platform=x64 /m /v:minimal /nologo
  ```
- Nach jeder Änderung bauen und Compilerfehler selbst beheben, bevor die Änderung als fertig gemeldet wird.
- Automatische Tests für Teile ohne Oberfläche: `dotnet test Tests\ZusiStart.Tests` (Fahrwegsuche, Bedingungsdatei, Kennlichtfahrstraßen, sicheres Speichern, Temp-Fahrplan; ab 8.8.7-osm.226). Nach Änderungen an diesen Teilen laufen lassen und bei neuen Regeln ergänzen.
- Ausprobieren in der Oberfläche kann nur Harold; dafür sagen, **was** er prüfen soll und welche Log-Zeilen interessant sind.
- Logdateien:
  - Hauptlog: `C:\Users\Public\Documents\Zusi3\Temp\ZusiStart\ZusiStart.log` (ältere Tage: `ZusiStart.log.JJJJ-MM-TT`)
  - Startlog (nur die ersten Zeilen): `%LOCALAPPDATA%\zusistart\zusistart.log`
  - In ZusiStart: Info → „Logdatei öffnen“
- Für Zeitmessungen Log-Zeilen mit Stopwatch-Werten einbauen (Beispiele: `Routegraph laden: …`, `Routegraph: … bis sichtbar … ms`).

## Versionsnummern und Markierungen (wichtig)

Aktuelle Version: **8.8.7**, Build-Zähler läuft weiter (8.8.7.180, 8.8.7.181, …; Markierungen `8.8.7-osm.N`). Jede Änderung bekommt die nächste Nummer N.

1. **`Properties/BuildVersion.cs` bei jeder Änderung hochzählen**: `Text = "8.8.5.N"`, `Datum = "JJJJ-MM-TT"`; die Info und das Log zeigen diese Nummer.
2. **Versionskopf am Dateianfang** jeder geänderten Datei, neue Zeile **über** den bisherigen (die alten bleiben als Historie):
   - C#: `// <Datei> - Version: 8.8.5-osm.N (JJJJ-MM-TT) - kurze Beschreibung`
   - Hat die Datei schon einen Kopfblock mit `// Version: …`-Zeilen, eine neue `// Version: 8.8.5-osm.N (…) - …` als erste dieser Zeilen einfügen.
   - Steht am Anfang `#define`, den Kopf danach einfügen.
   - XAML/XML: `<!-- <Datei> - Version: 8.8.5-osm.N (JJJJ-MM-TT) - … -->` direkt nach der XML-Deklaration bzw. am Anfang.
   - PowerShell `#`, Batch `rem`.
3. **Geänderte Zeilen** bekommen am Ende den Kommentar `// 8.8.5-osm.N` (XAML: `<!-- 8.8.5-osm.N -->` davor/dahinter).
4. **Entfernte Zeilen nicht löschen**, sondern auskommentieren und markieren: `//alter Code // 8.8.5-osm.N`. Bei großen Umbauten den alten Block gesammelt als Kommentar am Dateiende stehen lassen.
5. Bestehende Markierungen älterer Stände (`8.8.4-osm.80` usw.) nicht anfassen.
6. Dateien behalten ihre Kodierung (meist **UTF-8 mit BOM**) und ihre Zeilenenden (meist **CRLF**).

## history_of_change.txt

- Oberster Abschnitt = nächstes Release (Kopf `8.8.5 - TT.MM.JJJJ`; nach einem Release neuen Abschnitt für die nächste Version anlegen).
- Gliederung: `Hinweise:`, `Neu:`, `Korrekturen:`; Unterpunkte mit zwei Leerzeichen eingerückt (`  - …`), z. B. unter `- Routegraph:`.
- **Für Anwender** formulieren: ein kurzer Satz pro Punkt, keine Klassen-, Methoden- oder Einstellungsnamen. Aus dieser Datei erzeugt das Release-Skript die Forums-Release-Note.
- Rein interne Korrekturen (Fehler, die nur in unveröffentlichten Zwischenständen auftraten) nicht eintragen.
- Punkte thematisch einsortieren, nicht einfach oben anhängen.

## Release

- `Release_erstellen.bat` (ruft `Release_erstellen.ps1` auf): Release-Build, Ausgabe in einen Arbeitsordner kopieren und aufräumen (pdb, XML-Doku, fremde Sprachordner, Logs, pdf.js-Reste), dann
  - `ZusiStart_<Version>.zip` und `ZusiStart_<Version>_Releasenote.txt` (BBCode) nach `D:\Development\ZUSI-Tools\_webseite\zusi-tools.hlinke.de\downloads`
  - `ZusiStart_inst_<Version mit _>.za7` (Zusi-Installationsdatei): Programmdateien nach `D:\Development\ZUSI-Tools\_releases\ZusiStart_inst\ZusiStart_inst\inst\_Tools\ZusiStart`, Rahmen mit 7-Zip packen (7z, LZMA d=8m, solid, ohne Exe-Filter).
- Danach aktualisiert `Webseite_aktualisieren.ps1` (auch einzeln aufrufbar) die lokale Webseite: Abschnitt „Neu in x.y.z“ und Version in `zusistart.html`, Version und Links in `downloads.html`. Ersetzt wird nur zwischen den Markierungen `<!-- NEU:… -->` und `<!-- VERSION:… -->`; Hochladen macht Harold. Auf der Webseite erscheint je Punkt der `history_of_change.txt` nur der erste Satz.
- Parameter: `-OhneBuild`, `-Probelauf`, `-Version`, `-Ueberschreiben`, `-OhneZa7`, `-SiebenZip`, `-OhneHandbuch`, `-OhneWebseite`.
- Release-Notes fürs Forum: BBCode mit `[list][*]…[/list]` (Unterlisten verschachtelt), Rahmen „Hallo Zusammen, es gibt eine neue Beta-Version …“, Download-Link `[url]…[/url]`, Unterschrift Harold.
- Nur auf ausdrückliche Anweisung ein Release erzeugen oder etwas in den Download-Ordner schreiben.

## Bekannte Fallstricke

- `System.Windows.Shapes.Path` ist `sealed` – eigene Formen von `Shape` ableiten und `DefiningGeometry` überschreiben.
- WPF `Loaded`/`Unloaded` kommen beim Ein-/Aushängen (AvalonDock, wiederverwendete Szenen) manchmal in falscher Reihenfolge – keine An-/Abmeldungen pro Element daran knüpfen, lieber zentral reagieren.
- Breite Striche (> 1 Pixel) über sehr viele Punkte sind in WPF teuer – Geometrien zusammenfassen und je Zoom vereinfachen (siehe `GleisSammelItem`).
- Laden läuft parallel (Fahrpläne, Züge, Routegraph-Module): gemeinsam genutzte Zähler/IDs thread-sicher halten (z. B. `Interlocked.Increment` im IDManager).
- PowerShell 5.1: `Get-ChildItem -LiteralPath … -Include …` filtert nicht – stattdessen `Where-Object` verwenden.
- Der Ordner `help\Claude outputs` ist vom Build ausgeschlossen (Ablage der Claude-Desktop-App); dort keine Quellen ablegen.
