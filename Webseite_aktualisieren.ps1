# Webseite_aktualisieren.ps1 - Version: 8.8.7-osm.188 (2026-12-22) - Webseite nach einem Release aktualisieren (neu)
#
# Aktualisiert im lokalen Webseiten-Ordner (das Hochladen macht Harold):
#   zusistart.html  - Abschnitt "Neu in x.y.z" aus history_of_change.txt (alle Builds von x.y.z bis zur Release-Version)
#                   - Version und Datum unter "Was du brauchst"
#   downloads.html  - Version, Datum, Dateinamen und Groessen im Abschnitt ZusiStart
# Ersetzt wird nur zwischen den Markierungen <!-- NEU:ANFANG --> / <!-- NEU:ENDE --> und
# <!-- VERSION:ANFANG --> / <!-- VERSION:ENDE -->; alles andere kann von Hand bearbeitet werden.
#
# Wird von Release_erstellen.ps1 aufgerufen, geht aber auch einzeln:
#   powershell -ExecutionPolicy Bypass -File Webseite_aktualisieren.ps1                      # neueste ZIP im Download-Ordner
#   powershell -ExecutionPolicy Bypass -File Webseite_aktualisieren.ps1 -Version 8.8.7.187
#   powershell -ExecutionPolicy Bypass -File Webseite_aktualisieren.ps1 -Probelauf           # Ergebnis nur nach %TEMP%

param(
  [string]$WebseitenOrdner = 'D:\Development\ZUSI-Tools\_webseite\zusi-tools.hlinke.de',
  [string]$HistoryDatei    = (Join-Path $PSScriptRoot 'history_of_change.txt'),
  [string]$Version         = '',
  [switch]$Probelauf
)

$ErrorActionPreference = 'Stop'
$nl = "`r`n"

function HtmlText([string]$t) {
  $t = $t.Replace('&', '&amp;').Replace('<', '&lt;').Replace('>', '&gt;')
  $t = [regex]::Replace($t, '"([^"]+)"', ([string][char]0x201E + '$1' + [char]0x201C))   # deutsche Anfuehrungszeichen
  return $t
}

# Nur der erste Satz eines Punktes; Abkuerzungen wie "z. B." oder "ca." beenden den Satz nicht
function ErsterSatz([string]$t) {
  $m = [regex]::Match($t, '^(.*?[\p{L}\d"\)]{4,}\.)\s+(?=[\p{Lu}"])')
  if ($m.Success) { return $m.Groups[1].Value }
  return $t
}

# Punkte aus "Neu:" und "Korrekturen:" aller Abschnitte von x.y.z bis zur Release-Version, neueste zuerst
function LeseNeuerungen([string]$datei, [version]$bis) {
  $erg = @{ Neu = (New-Object System.Collections.Generic.List[object]); Korrekturen = (New-Object System.Collections.Generic.List[object]); Datum = '' }
  $drin = $false; $art = ''; $bereich = ''; $letzter = $null
  foreach ($roh in [IO.File]::ReadAllLines($datei, [Text.Encoding]::UTF8)) {
    $z = $roh.TrimEnd()
    if ($z -match '^\s*(\d+\.\d+\.\d+(\.\d+)?)\S*\s+-\s+(\S+)') {
      $v = [version]$Matches[1]; $datum = $Matches[3]
      $drin = ($v.Major -eq $bis.Major -and $v.Minor -eq $bis.Minor -and $v.Build -eq $bis.Build -and $v -le $bis)
      if ($v -eq $bis) { $erg.Datum = $datum }
      $art = ''; $bereich = ''; $letzter = $null
      continue
    }
    if (-not $drin) { continue }
    if ($z -match '^\s*(Neu|Neue Funktionen)\s*:\s*$') { $art = 'Neu'; $bereich = ''; $letzter = $null; continue }
    if ($z -match '^\s*Korrekturen\s*:\s*$')           { $art = 'Korrekturen'; $bereich = ''; $letzter = $null; continue }
    if ($z -match '^\s*Hinweise?\s*:\s*$')             { $art = ''; $letzter = $null; continue }
    if ($art -eq '') { continue }
    if ($z -match '^\s{2,}-\s+(.*)$') {
      $letzter = [pscustomobject]@{ Bereich = $bereich; Text = $Matches[1] }
      $erg[$art].Add($letzter); continue
    }
    if ($z -match '^-\s+([^:]{1,40}):\s*$') { $bereich = $Matches[1]; $letzter = $null; continue }   # "- Routegraph:" mit Unterpunkten
    if ($z -match '^-\s+(.*)$') {
      $bereich = ''; $text = $Matches[1]
      if ($text -match '^(\p{Lu}[\p{L}\d-]{2,30}):\s+(.*)$') { $bereich = $Matches[1]; $text = $Matches[2] }   # "Bildfahrplan: ..."
      $letzter = [pscustomobject]@{ Bereich = $bereich; Text = $text }
      $erg[$art].Add($letzter); continue
    }
    if ($z.Trim() -ne '' -and $letzter) { $letzter.Text += ' ' + $z.Trim() }   # Fortsetzungszeile
  }
  return $erg
}

function ListeHtml($punkte, [string]$einzug) {
  $t = "$einzug<ul>$nl"
  foreach ($p in $punkte) { $t += "$einzug  <li>" + (HtmlText (ErsterSatz $p.Text)) + "</li>$nl" }
  return $t + "$einzug</ul>$nl"
}

function NeuHtml($daten, [version]$v) {
  $kurz = '{0}.{1}.{2}' -f $v.Major, $v.Minor, $v.Build
  $t = "      <h2>Neu in $kurz</h2>$nl"
  if ($daten.Neu.Count -gt 0) {
    $t += "      <div class=""neues"">$nl"
    $bereiche = New-Object System.Collections.Generic.List[string]
    foreach ($p in $daten.Neu) { if (-not $bereiche.Contains($p.Bereich)) { $bereiche.Add($p.Bereich) } }
    foreach ($b in $bereiche) {
      $name = $b; if ($name -eq '') { $name = 'Allgemein' }
      $t += "        <div>$nl          <h3>" + (HtmlText $name) + "</h3>$nl"
      $t += ListeHtml @($daten.Neu | Where-Object { $_.Bereich -eq $b }) '          '
      $t += "        </div>$nl"
    }
    $t += "      </div>$nl"
  }
  if ($daten.Korrekturen.Count -gt 0) {
    $offen = ''; if ($daten.Neu.Count -eq 0) { $offen = ' open' }
    $t += "      <details$offen>$nl        <summary>Behobene Fehler ($($daten.Korrekturen.Count))</summary>$nl"
    $t += "        <ul>$nl"
    foreach ($p in $daten.Korrekturen) {
      $text = ErsterSatz $p.Text; if ($p.Bereich -ne '') { $text = $p.Bereich + ': ' + $text }
      $t += "          <li>" + (HtmlText $text) + "</li>$nl"
    }
    $t += "        </ul>$nl      </details>$nl"
  }
  return $t
}

# Text zwischen <!-- NAME:ANFANG --> und <!-- NAME:ENDE --> ersetzen; fehlt die Markierung, wird abgebrochen
function ErsetzeBlock([string]$html, [string]$name, [scriptblock]$neu) {
  $a = "<!-- ${name}:ANFANG -->"; $e = "<!-- ${name}:ENDE -->"
  $i = $html.IndexOf($a); $j = $html.IndexOf($e)
  if ($i -lt 0 -or $j -lt $i) { throw "Markierung $a ... $e nicht gefunden" }
  $i += $a.Length
  $alt = $html.Substring($i, $j - $i)
  return $html.Substring(0, $i) + (& $neu $alt) + $html.Substring($j)
}

function MByte([string]$pfad) { '~{0} MByte' -f [math]::Round((Get-Item -LiteralPath $pfad).Length / 1MB) }

# --- Version bestimmen: Parameter oder neueste ZIP im Download-Ordner ---
$downloads = Join-Path $WebseitenOrdner 'downloads'
if ($Version -eq '') {
  $neueste = Get-ChildItem -LiteralPath $downloads -File | Where-Object { $_.Name -match '^ZusiStart_\d+(\.\d+){3}\.zip$' } |
    ForEach-Object { [version]($_.BaseName -replace '^ZusiStart_', '') } | Sort-Object -Descending | Select-Object -First 1
  if (-not $neueste) { throw "Keine ZusiStart_<Version>.zip in $downloads gefunden - bitte -Version angeben" }
  $Version = $neueste.ToString()
}
$v = [version]$Version
$zipName = "ZusiStart_$Version.zip"
$za7Name = 'ZusiStart_inst_{0}.za7' -f ($Version -replace '\.', '_')
$zipPfad = Join-Path $downloads $zipName
$za7Pfad = Join-Path $downloads $za7Name
if (-not (Test-Path -LiteralPath $zipPfad)) { throw "$zipPfad nicht gefunden - Webseite nicht geaendert" }

$daten = LeseNeuerungen $HistoryDatei $v
$datum = $daten.Datum
if ($datum -eq '') { $datum = Get-Date -Format 'dd.MM.yyyy'; Write-Host "Kein Abschnitt $Version in der History - Datum von heute" -ForegroundColor Yellow }

$startDatei = Join-Path $WebseitenOrdner 'zusistart.html'
$downDatei  = Join-Path $WebseitenOrdner 'downloads.html'
$utf8 = New-Object Text.UTF8Encoding($false)
$start = [IO.File]::ReadAllText($startDatei, $utf8)
$down  = [IO.File]::ReadAllText($downDatei, $utf8)

# --- zusistart.html ---
if ($daten.Neu.Count + $daten.Korrekturen.Count -gt 0) {
  $neuHtml = NeuHtml $daten $v
  $start = ErsetzeBlock $start 'NEU' { param($alt) "$nl$neuHtml      " }
} else { Write-Host 'Keine Punkte in der History - Abschnitt "Neu in ..." bleibt unveraendert' -ForegroundColor Yellow }
$start = ErsetzeBlock $start 'VERSION' { param($alt) "$Version vom $datum" }

# --- downloads.html ---
$down = ErsetzeBlock $down 'VERSION' {
  param($alt)
  $b = [regex]::Replace($alt, 'V\d+(\.\d+)+ - \d+\.\d+\.\d+', "V$Version - $datum")
  $b = [regex]::Replace($b, 'ZusiStart_\d+(\.\d+)+\.zip(.*?)~[\d,]+ MByte', { param($m) $zipName + $m.Groups[2].Value + (MByte $zipPfad) }, 'Singleline')
  if (Test-Path -LiteralPath $za7Pfad) {
    $b = [regex]::Replace($b, 'ZusiStart_inst_\d+(_\d+)+\.za7(.*?)~[\d,]+ MByte', { param($m) $za7Name + $m.Groups[2].Value + (MByte $za7Pfad) }, 'Singleline')
  } else { Write-Host "$za7Name nicht vorhanden - der bisherige za7-Link bleibt stehen" -ForegroundColor Yellow }
  if (-not ($b.Contains("V$Version - $datum") -and $b.Contains($zipName))) { throw 'downloads.html: Version oder ZIP-Link nicht gefunden - nichts geaendert' }
  $b
}

# --- erst schreiben, wenn beide Seiten fertig sind ---
if ($Probelauf) {
  $startDatei = Join-Path ([IO.Path]::GetTempPath()) 'zusistart.html'
  $downDatei  = Join-Path ([IO.Path]::GetTempPath()) 'downloads.html'
}
[IO.File]::WriteAllText($startDatei, $start, $utf8)
[IO.File]::WriteAllText($downDatei, $down, $utf8)
Write-Host "Webseite: $startDatei und $downDatei auf $Version ($datum) aktualisiert" -ForegroundColor Green
if (-not $Probelauf) { Write-Host 'Bitte beide Seiten hochladen.' -ForegroundColor Green }
