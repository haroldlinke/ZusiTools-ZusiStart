# Release_erstellen.ps1 - Version: 8.8.7-osm.188 (2026-12-22) - Webseite aktualisieren (Abschnitt "Neu in ...", Versionen, Download-Links)
# Release_erstellen.ps1 - Version: 8.8.7-osm.180 (2026-12-19) - deutsches Handbuch (PDF) neben die ZIP in den Download-Ordner legen
# Release_erstellen.ps1 - Version: 8.8.6-osm.117 (2026-12-09) - pdf.js: Zeichentabellen (cmaps) entfernen
# Release_erstellen.ps1 - Version: 8.8.5-osm.95 (2026-12-03) - Versionserkennung: auskommentierte Zeilen in BuildVersion.cs ignorieren
# Release_erstellen.ps1 - Version: 8.8.5-osm.89 (2026-12-02) - Zusi-Installationsdatei ZusiStart_inst_<Version>.za7 erzeugen (Rahmen aus _releases\ZusiStart_inst)
# Release_erstellen.ps1 - Version: 8.8.4-osm.64 (2026-11-27) - Release-Note: Abschnitt "Hinweise:" der History wird uebernommen
# Release_erstellen.ps1 - Version: 8.8.4-osm.60 (2026-11-27) - Release-Note (BBCode fuers Forum) aus history_of_change.txt erzeugen
# Release_erstellen.ps1 - Version: 8.8.4-osm.59 (2026-11-27) - pdf.js: ungenutzter Ordner xbuild, Source-Maps und Beispiel-PDF entfernen
# Release_erstellen.ps1 - Version: 8.8.4-osm.58 (2026-11-27) - Fehler behoben: alle Dateien wurden als Log/Temp entfernt (leere ZIP); Pruefung vor dem Packen
# Release_erstellen.ps1 - Version: 8.8.4-osm.57 (2026-11-27) - ZusiStart-Release bauen, verkleinern und als ZIP in den Download-Ordner legen
#
# Ablauf:
#   1. (optional) Release-Build mit dem MSBuild von Visual Studio (x64)
#   2. Ausgabeordner bin\x64\Release\net8.0-windows\win-x64 in einen Arbeitsordner (%TEMP%) kopieren
#   3. Im Arbeitsordner Unnoetiges entfernen (der bin-Ordner selbst bleibt unveraendert)
#   4. ZIP ZusiStart_<Version>.zip erzeugen (Version aus Properties\BuildVersion.cs) und in den Download-Ordner legen
#   5. Release-Note ZusiStart_<Version>_Releasenote.txt (BBCode fuers Forum) aus dem obersten Abschnitt von
#      history_of_change.txt erzeugen und daneben legen (8.8.4-osm.60) - vor dem Posten bei Bedarf kuerzen
#   6. (8.8.5-osm.89) Zusi-Installationsdatei ZusiStart_inst_<Version>.za7 fuer die Zusi-Dateiverwaltung erzeugen:
#      Programmdateien nach <Za7Ordner>\inst\_Tools\ZusiStart kopieren (vorher leeren) und den ganzen Rahmen
#      (inst, owndata, data ...) mit 7-Zip packen - wie die bisherigen za7-Dateien: 7z-Format, LZMA, solid, ohne
#      Exe-Filter. Die za7 landet ebenfalls im Download-Ordner.
#   7. (8.8.7-osm.180) Deutsches Handbuch help\ZusiStart_Docu_Deutsch.pdf unter festem Namen neben die ZIP in den
#      Download-Ordner kopieren (bestehende Datei wird ersetzt, damit der Link auf der Webseite gleich bleibt).
#   8. (8.8.7-osm.188) Lokale Webseite aktualisieren (Webseite_aktualisieren.ps1): Abschnitt "Neu in ..." und Version in
#      zusistart.html, Version, Links und Groessen in downloads.html. Hochladen von Hand.
#
# Aufruf (oder per Doppelklick auf Release_erstellen.bat):
#   powershell -ExecutionPolicy Bypass -File Release_erstellen.ps1                 # bauen + packen
#   powershell -ExecutionPolicy Bypass -File Release_erstellen.ps1 -OhneBuild      # nur vorhandenen Release-Ordner packen
#   powershell -ExecutionPolicy Bypass -File Release_erstellen.ps1 -Probelauf      # nur anzeigen, was entfernt wuerde, keine ZIP
#   powershell -ExecutionPolicy Bypass -File Release_erstellen.ps1 -Version 8.8.4  # anderer Versionsname in der ZIP
#   powershell -ExecutionPolicy Bypass -File Release_erstellen.ps1 -OhneZa7        # ohne za7-Datei (8.8.5-osm.89)
#   powershell -ExecutionPolicy Bypass -File Release_erstellen.ps1 -OhneHandbuch   # Handbuch-PDF nicht kopieren (8.8.7-osm.180)
#   powershell -ExecutionPolicy Bypass -File Release_erstellen.ps1 -OhneWebseite   # Webseite nicht aktualisieren (8.8.7-osm.188)

param(
  [string]$ProjektOrdner  = $PSScriptRoot,
  [string]$DownloadOrdner = 'D:\Development\ZUSI-Tools\_webseite\zusi-tools.hlinke.de\downloads',
  [string]$Version        = '',
  [string[]]$Sprachen     = @('de', 'en', 'fr'),   # Sprachordner (Satelliten-Ressourcen), die erhalten bleiben
  [string]$ReleaseArt     = 'Beta-Version',                                  # 8.8.4-osm.60 Text in der Release-Note, z.B. 'Version'
  [string]$DownloadUrl    = 'https://zusi-tools.de/downloads',               # 8.8.4-osm.60
  [string]$Signatur       = 'Harold',                                        # 8.8.4-osm.60
  [string]$Za7Ordner      = 'D:\Development\ZUSI-Tools\_releases\ZusiStart_inst\ZusiStart_inst',  # 8.8.5-osm.89 Rahmen der za7
  [string]$SiebenZip      = '',                                              # 8.8.5-osm.89 Pfad zu 7z.exe (leer = suchen)
  [switch]$OhneZa7,                                                          # 8.8.5-osm.89
  [string[]]$Handbuecher  = @('help\ZusiStart_Docu_Deutsch.pdf'),           # 8.8.7-osm.180 PDF(s) relativ zum Projektordner
  [switch]$OhneHandbuch,                                                     # 8.8.7-osm.180
  [switch]$OhneWebseite,                                                     # 8.8.7-osm.188
  [switch]$OhneBuild,
  [switch]$Probelauf,
  [switch]$Ueberschreiben
)

$ErrorActionPreference = 'Stop'

function Groesse([long]$bytes) { '{0:N1} MB' -f ($bytes / 1MB) }
function OrdnerGroesse([string]$pfad) {
  $s = (Get-ChildItem -LiteralPath $pfad -Recurse -File -Force | Measure-Object -Property Length -Sum).Sum
  if ($null -eq $s) { 0 } else { [long]$s }
}

# 8.8.5-osm.89: 7z.exe suchen (Parameter, PATH, Programmordner)
function Finde7z([string]$vorgabe) {
  if ($vorgabe -ne '') {
    if (Test-Path -LiteralPath $vorgabe) { return $vorgabe }
    throw "7z.exe nicht gefunden: $vorgabe"
  }
  $cmd = Get-Command 7z.exe -ErrorAction SilentlyContinue
  if ($cmd) { return $cmd.Source }
  foreach ($p in (Join-Path $env:ProgramFiles '7-Zip\7z.exe'), (Join-Path ${env:ProgramFiles(x86)} '7-Zip\7z.exe')) {
    if (Test-Path -LiteralPath $p) { return $p }
  }
  throw '7z.exe nicht gefunden - 7-Zip installieren oder mit -SiebenZip "<Pfad zu 7z.exe>" aufrufen (oder -OhneZa7)'
}

# 8.8.5-osm.89: Zusi-Installationsdatei (za7) aus dem Rahmen <Za7Ordner> und den Programmdateien erzeugen
function ErzeugeZa7([string]$programmOrdner, [string]$rahmen, [string]$version, [string]$zielOrdner) {
  if (-not (Test-Path -LiteralPath $rahmen)) { throw "za7-Rahmen nicht gefunden: $rahmen" }
  foreach ($pflicht in 'owndata\temp\scriptnachinst.script.xml', 'owndata\temp\InstallInfo.htm') {
    if (-not (Test-Path -LiteralPath (Join-Path $rahmen $pflicht))) {
      Write-Host "Hinweis: $pflicht fehlt im za7-Rahmen" -ForegroundColor Yellow
    }
  }
  $siebenZ = Finde7z $SiebenZip

  # Programmdateien in den Rahmen kopieren (alter Stand wird vorher entfernt)
  $tools = Join-Path $rahmen 'inst\_Tools\ZusiStart'
  if (Test-Path -LiteralPath $tools) { Remove-Item -LiteralPath $tools -Recurse -Force }
  New-Item -ItemType Directory -Path $tools -Force | Out-Null
  Copy-Item -Path (Join-Path $programmOrdner '*') -Destination $tools -Recurse -Force
  if (-not (Test-Path -LiteralPath (Join-Path $tools 'ZusiStart.exe'))) { throw "ZusiStart.exe fehlt in $tools - keine za7 erzeugt" }

  $za7 = Join-Path $zielOrdner ("ZusiStart_inst_{0}.za7" -f ($version -replace '\.', '_'))
  if (Test-Path -LiteralPath $za7) {
    if (-not $Ueberschreiben) {
      $antwort = Read-Host "$za7 existiert bereits. Ueberschreiben? (j/n)"
      if ($antwort -ne 'j') { Write-Host 'za7 nicht erzeugt.'; return }
    }
    Remove-Item -LiteralPath $za7 -Force
  }

  # alles im Rahmen packen (inst, owndata, data ...), aber keine alten Archive
  $eintraege = @(Get-ChildItem -LiteralPath $rahmen -Force | Where-Object { $_.Extension -notin '.za7', '.7z', '.zip' } | ForEach-Object { $_.Name })
  Write-Host ("Packe za7 mit {0}: {1}" -f $siebenZ, ($eintraege -join ', ')) -ForegroundColor Cyan
  Push-Location -LiteralPath $rahmen
  try {
    # 7z-Format, LZMA (8 MB Woerterbuch), solid, Kopf komprimiert, ohne BCJ-Filter fuer exe/dll - wie die bisherigen za7
    & $siebenZ a -t7z '-m0=LZMA:d=8m' -mf=off -ms=on -mhc=on -bso0 -bsp1 $za7 @eintraege
    if ($LASTEXITCODE -ne 0) { throw "7-Zip fehlgeschlagen (Exitcode $LASTEXITCODE)" }
  }
  finally { Pop-Location }
  Write-Host ("Fertig: {0} ({1})" -f $za7, (Groesse (Get-Item -LiteralPath $za7).Length)) -ForegroundColor Green
}

# 8.8.4-osm.60: Release-Note aus dem obersten Versionsabschnitt der history_of_change.txt
#   "Neu:" -> "Neue Funktionen:", "Korrekturen:" bleibt; "- Punkt" -> [*]Punkt, eingerueckte "  - Punkt" -> Unterliste
function ErzeugeReleasenote([string]$historyDatei, [string]$version) {
  $zeilen = @(Get-Content -LiteralPath $historyDatei -Encoding UTF8)
  $kopf = '^\s*\d+\.\d+\.\d+\S*\s+-\s+'
  $start = -1
  for ($i = 0; $i -lt $zeilen.Count; $i++) { if ($zeilen[$i] -match $kopf) { $start = $i; break } }
  if ($start -lt 0) { throw "Kein Versionsabschnitt in $historyDatei gefunden" }

  $abschnitte = [ordered]@{}
  $aktuell = 'Korrekturen und neue Funktionen'
  $letzter = $null
  for ($i = $start + 1; $i -lt $zeilen.Count; $i++) {
    $z = $zeilen[$i].TrimEnd()
    if ($z -match $kopf) { break }                     # naechste (aeltere) Version
    if ($z -match '^\s*(Neu|Neue Funktionen)\s*:\s*$') { $aktuell = 'Neue Funktionen'; $letzter = $null; continue }
    if ($z -match '^\s*Korrekturen\s*:\s*$')           { $aktuell = 'Korrekturen';     $letzter = $null; continue }
    if ($z -match '^\s*Hinweise?\s*:\s*$')             { $aktuell = 'Wichtige Hinweise'; $letzter = $null; continue }  # 8.8.4-osm.64
    if (-not $abschnitte.Contains($aktuell)) { $abschnitte[$aktuell] = New-Object System.Collections.Generic.List[object] }
    if ($z -match '^\s{2,}-\s+(.*)$' -and $letzter) { $letzter.Unter.Add($Matches[1]); continue }
    if ($z -match '^\s*-\s+(.*)$') {
      $letzter = [pscustomobject]@{ Text = $Matches[1]; Unter = (New-Object System.Collections.Generic.List[string]) }
      $abschnitte[$aktuell].Add($letzter); continue
    }
    if ($z.Trim() -ne '' -and $letzter) { $letzter.Text += ' ' + $z.Trim() }   # Fortsetzungszeile
  }

  $nl = "`r`n"
  $t = "Hallo Zusammen,$nl$nl" + "es gibt eine neue $ReleaseArt $version.$nl$nl" + "$version - $(Get-Date -Format 'dd.MM.yyyy')$nl"
  foreach ($name in $abschnitte.Keys) {
    $punkte = $abschnitte[$name]
    if ($punkte.Count -eq 0) { continue }
    $t += "$nl$name`:$nl[list]"
    foreach ($p in $punkte) {
      $t += "[*]" + $p.Text
      if ($p.Unter.Count -gt 0) {
        $t += "$nl  [list]" + (($p.Unter | ForEach-Object { "[*]$_" }) -join "$nl  ") + "[/list]"
      }
      $t += $nl
    }
    $t += "[/list]$nl"
  }
  $t += "$nl[url]$($DownloadUrl.TrimEnd('/'))/ZusiStart_$version.zip[/url]$nl$nl$Signatur$nl"
  return $t
}

$projektDatei = Join-Path $ProjektOrdner 'ZusiStart.csproj'
$ausgabe      = Join-Path $ProjektOrdner 'bin\x64\Release\net8.0-windows\win-x64'
if (-not (Test-Path -LiteralPath $projektDatei)) { throw "ZusiStart.csproj nicht gefunden in $ProjektOrdner" }

# --- Version ---------------------------------------------------------------
if ($Version -eq '') {
  $bv = Join-Path $ProjektOrdner 'Properties\BuildVersion.cs'
  if (Test-Path -LiteralPath $bv) {
    #$m = Select-String -LiteralPath $bv -Pattern 'Text\s*=\s*"([^"]+)"' | Select-Object -First 1  # 8.8.5-osm.95
    $m = Select-String -LiteralPath $bv -Pattern '^\s*public\s+const\s+string\s+Text\s*=\s*"([^"]+)"' | Select-Object -First 1  # 8.8.5-osm.95 auskommentierte alte Versionen ueberspringen
    if ($m) { $Version = $m.Matches[0].Groups[1].Value }
  }
  if ($Version -eq '') { throw 'Version nicht gefunden (Properties\BuildVersion.cs) - bitte -Version angeben' }
}
Write-Host "ZusiStart Version $Version" -ForegroundColor Cyan

# --- 1. Build --------------------------------------------------------------
if (-not $OhneBuild -and -not $Probelauf) {
  $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
  if (-not (Test-Path -LiteralPath $vswhere)) { throw 'vswhere.exe nicht gefunden - ist Visual Studio installiert? Sonst mit -OhneBuild aufrufen.' }
  $msbuild = & $vswhere -latest -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
  if (-not $msbuild) { throw 'MSBuild.exe nicht gefunden' }
  Write-Host "Baue Release mit $msbuild ..." -ForegroundColor Cyan
  # MSBuild aus Visual Studio (nicht 'dotnet build'), weil das Projekt eine COM-Referenz (IWshRuntimeLibrary) hat
  & $msbuild $projektDatei /restore /t:Rebuild /p:Configuration=Release /p:Platform=x64 /m /v:minimal /nologo
  if ($LASTEXITCODE -ne 0) { throw "Build fehlgeschlagen (Exitcode $LASTEXITCODE)" }
}

if (-not (Test-Path -LiteralPath (Join-Path $ausgabe 'ZusiStart.exe'))) { throw "ZusiStart.exe nicht gefunden in $ausgabe" }

# --- 2. Arbeitskopie -------------------------------------------------------
$arbeit = Join-Path $env:TEMP "ZusiStart_Release_$Version"
if (Test-Path -LiteralPath $arbeit) { Remove-Item -LiteralPath $arbeit -Recurse -Force }
New-Item -ItemType Directory -Path $arbeit | Out-Null
Copy-Item -Path (Join-Path $ausgabe '*') -Destination $arbeit -Recurse -Force
$vorher = OrdnerGroesse $arbeit

# --- 3. Aufraeumen ---------------------------------------------------------
$entfernt = New-Object System.Collections.Generic.List[object]
function Entferne($item, [string]$grund) {
  $len = if ($item.PSIsContainer) { OrdnerGroesse $item.FullName } else { $item.Length }
  $entfernt.Add([pscustomobject]@{ Datei = $item.FullName.Substring($arbeit.Length + 1); Groesse = $len; Grund = $grund })
  Remove-Item -LiteralPath $item.FullName -Recurse -Force
}

# a) Debug-Symbole
Get-ChildItem -LiteralPath $arbeit -Recurse -File -Filter *.pdb | ForEach-Object { Entferne $_ 'Debug-Symbole' }

# b) XML-Dokumentation der Bibliotheken: nur .xml, zu denen eine gleichnamige .dll existiert
#    (Konfigurationsdateien wie GaugePool.xml oder log4net.config bleiben)
Get-ChildItem -LiteralPath $arbeit -Recurse -File -Filter *.xml | Where-Object {
  Test-Path -LiteralPath ([IO.Path]::ChangeExtension($_.FullName, '.dll'))
} | ForEach-Object { Entferne $_ 'XML-Dokumentation' }

# c) Sprachordner fremder Sprachen (enthalten nur *.resources.dll)
Get-ChildItem -LiteralPath $arbeit -Directory | ForEach-Object {
  $name = $_.Name
  $istKultur = $false
  try { [void][Globalization.CultureInfo]::GetCultureInfo($name); $istKultur = ($name -cmatch '^[a-z]{2,3}(-[A-Za-z]{2,4})*$') } catch {}
  if ($istKultur) {
    $basis = $name.Split('-')[0].ToLower()
    $nurRessourcen = -not (Get-ChildItem -LiteralPath $_.FullName -Recurse -File | Where-Object { $_.Name -notlike '*.resources.dll' })
    if ($nurRessourcen -and ($Sprachen -notcontains $basis)) { Entferne $_ "Sprachressourcen ($name)" }
  }
}

# d) Laufzeitdateien anderer Plattformen (falls ein Paket sie trotz win-x64 mitkopiert hat)
$rt = Join-Path $arbeit 'runtimes'
if (Test-Path -LiteralPath $rt) {
  Get-ChildItem -LiteralPath $rt -Directory | Where-Object { $_.Name -ne 'win-x64' -and $_.Name -ne 'win' } |
    ForEach-Object { Entferne $_ "andere Plattform ($($_.Name))" }
}

# e) Logs und Reste von Testlaeufen
# 8.8.4-osm.58: -Include wirkt zusammen mit -LiteralPath nicht als Filter - dadurch wurde ALLES entfernt
#Get-ChildItem -LiteralPath $arbeit -Recurse -File -Include *.log, *.log.*, *.tmp, *.bak | ForEach-Object { Entferne $_ 'Log/Temp' }  # 8.8.4-osm.58
Get-ChildItem -LiteralPath $arbeit -Recurse -File |
  Where-Object { $_.Name -like '*.log' -or $_.Name -like '*.log.*' -or $_.Name -like '*.tmp' -or $_.Name -like '*.bak' } |
  ForEach-Object { Entferne $_ 'Log/Temp' }  # 8.8.4-osm.58

# f) 8.8.4-osm.59: pdf.js (PDF-Anzeige im WebView2)
#    Der Viewer wird aus Assets\pdfjs\web geladen (virtueller Host "pdfjs"), viewer.html nutzt web\build\pdf.js.
#    Assets\pdfjs\xbuild ist eine ungenutzte zweite Kopie; *.map sind Source-Maps fuer die Fehlersuche im Browser;
#    compressed.tracemonkey-pldi-09.pdf ist das Beispiel-PDF von pdf.js.
$pdfjs = Join-Path $arbeit 'Assets\pdfjs'
if (Test-Path -LiteralPath $pdfjs) {
  $xbuild = Join-Path $pdfjs 'xbuild'
  if (Test-Path -LiteralPath $xbuild) { Entferne (Get-Item -LiteralPath $xbuild) 'pdf.js: ungenutzte Kopie xbuild' }
  Get-ChildItem -LiteralPath $pdfjs -Recurse -File | Where-Object { $_.Name -like '*.map' } |
    ForEach-Object { Entferne $_ 'pdf.js: Source-Maps' }
  $beispiel = Join-Path $pdfjs 'web\compressed.tracemonkey-pldi-09.pdf'
  if (Test-Path -LiteralPath $beispiel) { Entferne (Get-Item -LiteralPath $beispiel) 'pdf.js: Beispiel-PDF' }
  # 8.8.6-osm.117: Zeichentabellen (cmaps, *.bcmap) nur fuer chinesische/japanische/koreanische PDFs ohne eingebettete Schriften
  $cmaps = Join-Path $pdfjs 'web\cmaps'  # 8.8.6-osm.117
  if (Test-Path -LiteralPath $cmaps) { Entferne (Get-Item -LiteralPath $cmaps) 'pdf.js: CJK-Zeichentabellen' }  # 8.8.6-osm.117
}

$nachher = OrdnerGroesse $arbeit

# --- Bericht ---------------------------------------------------------------
Write-Host ''
Write-Host 'Entfernt:' -ForegroundColor Cyan
$entfernt | Group-Object Grund | ForEach-Object {
  '  {0,-35} {1,5} Dateien/Ordner  {2,10}' -f $_.Name, $_.Count, (Groesse (($_.Group | Measure-Object Groesse -Sum).Sum))
}
Write-Host ("Groesse vorher {0}, nachher {1}" -f (Groesse $vorher), (Groesse $nachher)) -ForegroundColor Cyan
Write-Host ''
Write-Host 'Die 15 groessten verbleibenden Dateien:' -ForegroundColor Cyan
Get-ChildItem -LiteralPath $arbeit -Recurse -File | Sort-Object Length -Descending | Select-Object -First 15 |
  ForEach-Object { '  {0,10}  {1}' -f (Groesse $_.Length), $_.FullName.Substring($arbeit.Length + 1) }

# --- Release-Note (8.8.4-osm.60) -------------------------------------------
$historyDatei = Join-Path $ProjektOrdner 'history_of_change.txt'
$releasenote = $null
if (Test-Path -LiteralPath $historyDatei) {
  try { $releasenote = ErzeugeReleasenote $historyDatei $Version }
  catch { Write-Host "Release-Note konnte nicht erzeugt werden: $($_.Exception.Message)" -ForegroundColor Yellow }
} else {
  Write-Host "history_of_change.txt nicht gefunden - keine Release-Note" -ForegroundColor Yellow
}

if ($Probelauf) {
  if ($releasenote) {
    $rnDatei = Join-Path $env:TEMP "ZusiStart_$($Version)_Releasenote.txt"
    Set-Content -LiteralPath $rnDatei -Value $releasenote -Encoding UTF8 -NoNewline
    Write-Host ''
    Write-Host "Release-Note (Probelauf): $rnDatei" -ForegroundColor Yellow
  }
  Write-Host ''
  Write-Host "Probelauf - keine ZIP erzeugt. Arbeitskopie zum Ansehen: $arbeit" -ForegroundColor Yellow
  return
}

# --- 4. ZIP ----------------------------------------------------------------
# 8.8.4-osm.58: Sicherheitspruefung - nie eine ZIP ohne Programm erzeugen
foreach ($pflicht in 'ZusiStart.exe', 'ZusiStart.dll', 'ZusiStart.deps.json', 'ZusiStart.runtimeconfig.json') {
  if (-not (Test-Path -LiteralPath (Join-Path $arbeit $pflicht))) { throw "$pflicht fehlt nach dem Aufraeumen - keine ZIP erzeugt. Arbeitskopie: $arbeit" }
}
if (-not (Test-Path -LiteralPath $DownloadOrdner)) { throw "Download-Ordner nicht gefunden: $DownloadOrdner" }
$zip = Join-Path $DownloadOrdner "ZusiStart_$Version.zip"
if (Test-Path -LiteralPath $zip) {
  if (-not $Ueberschreiben) {
    $antwort = Read-Host "$zip existiert bereits. Ueberschreiben? (j/n)"
    if ($antwort -ne 'j') { Write-Host 'Abgebrochen.'; return }
  }
  Remove-Item -LiteralPath $zip -Force
}
Add-Type -AssemblyName System.IO.Compression.FileSystem
[IO.Compression.ZipFile]::CreateFromDirectory($arbeit, $zip, [IO.Compression.CompressionLevel]::Optimal, $false)

Write-Host ''
Write-Host ("Fertig: {0} ({1})" -f $zip, (Groesse (Get-Item -LiteralPath $zip).Length)) -ForegroundColor Green

# --- 6. za7 fuer die Zusi-Dateiverwaltung (8.8.5-osm.89) ---------------------
if (-not $OhneZa7) {
  try { ErzeugeZa7 $arbeit $Za7Ordner $Version $DownloadOrdner }
  catch { Write-Host "za7 konnte nicht erzeugt werden: $($_.Exception.Message)" -ForegroundColor Red }
}
Remove-Item -LiteralPath $arbeit -Recurse -Force  # 8.8.5-osm.89: erst nach der za7 (vorher direkt nach der ZIP)

# --- 5. Release-Note neben die ZIP (8.8.4-osm.60) ---------------------------
if ($releasenote) {
  $rnDatei = Join-Path $DownloadOrdner "ZusiStart_$($Version)_Releasenote.txt"
  Set-Content -LiteralPath $rnDatei -Value $releasenote -Encoding UTF8 -NoNewline
  Write-Host "Release-Note: $rnDatei" -ForegroundColor Green
}

# --- 7. Handbuch-PDF neben die ZIP (8.8.7-osm.180) ---------------------------------
if (-not $OhneHandbuch) {  # 8.8.7-osm.180
  foreach ($hb in $Handbuecher) {  # 8.8.7-osm.180
    $hbQuelle = Join-Path $ProjektOrdner $hb  # 8.8.7-osm.180
    if (-not (Test-Path -LiteralPath $hbQuelle)) { Write-Host "Handbuch nicht gefunden: $hbQuelle" -ForegroundColor Red; continue }  # 8.8.7-osm.180
    $hbZiel = Join-Path $DownloadOrdner (Split-Path -Leaf $hbQuelle)  # 8.8.7-osm.180
    Copy-Item -LiteralPath $hbQuelle -Destination $hbZiel -Force  # 8.8.7-osm.180
    Write-Host ("Handbuch: {0} ({1}, Stand {2:dd.MM.yyyy HH:mm})" -f $hbZiel, (Groesse (Get-Item -LiteralPath $hbZiel).Length), (Get-Item -LiteralPath $hbQuelle).LastWriteTime) -ForegroundColor Green  # 8.8.7-osm.180
  }  # 8.8.7-osm.180
}  # 8.8.7-osm.180

# --- 8. Webseite aktualisieren (8.8.7-osm.188) ---------------------------------------
if (-not $OhneWebseite) {  # 8.8.7-osm.188
  try { & (Join-Path $PSScriptRoot 'Webseite_aktualisieren.ps1') -WebseitenOrdner (Split-Path -Parent $DownloadOrdner) -HistoryDatei $historyDatei -Version $Version }  # 8.8.7-osm.188
  catch { Write-Host "Webseite nicht aktualisiert: $($_.Exception.Message)" -ForegroundColor Red }  # 8.8.7-osm.188
}  # 8.8.7-osm.188
