@echo off
rem Release_erstellen.bat - Version: 8.8.5-osm.89 (2026-12-02) - erzeugt jetzt zusaetzlich die za7-Datei (ohne: -OhneZa7)
rem Release_erstellen.bat - Version: 8.8.4-osm.64 (2026-11-27) - startet Release_erstellen.ps1 (Parameter werden durchgereicht, z.B. -OhneBuild oder -Probelauf)
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Release_erstellen.ps1" %*
pause
