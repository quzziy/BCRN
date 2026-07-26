# MouselessControl

Ein im Hintergrund laufendes Windows 10/11-Tool, das Maus- und
Navigationsaufgaben durch Tastatureingaben ersetzt — inspiriert von Raycast,
Homerow, warpd, PowerToys Run und Vimium.

> **Status:** Lauffähiger Minimalkern (globaler Hotkey + Command Palette +
> App-Start). Der volle Funktionsumfang (Hint-/Grid-Modus, Fenstermanagement,
> Zwischenablage, ...) ist in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)
> unter "Roadmap" beschrieben und folgt in weiteren Schritten.

## Build-Anleitung

**Voraussetzungen:** Windows 10/11, [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
mit installiertem Workload für Desktop-Entwicklung (`dotnet workload list`
sollte `wpf`/`windowsdesktop`-Bestandteile zeigen — bei Installation über den
offiziellen .NET-SDK-Installer für Windows ist das bereits enthalten).

```powershell
# Debug-Build starten
dotnet run --project src/MouselessControl/MouselessControl.csproj

# Portable Einzeldatei erzeugen (self-contained, keine .NET-Installation beim Nutzer nötig)
dotnet publish src/MouselessControl/MouselessControl.csproj -c Release -r win-x64 --self-contained true

# Ergebnis liegt danach unter:
# src/MouselessControl/bin/Release/net8.0-windows10.0.19041.0/win-x64/publish/MouselessControl.exe
```

Das Projekt ist bereits auf `PublishSingleFile` + `SelfContained` konfiguriert,
`dotnet publish` liefert also direkt eine einzelne, doppelklickbare `.exe`.

Ein Installer (z. B. via Inno Setup/MSIX) ist für einen späteren Schritt
vorgesehen; aktuell erfolgt die Auslieferung als portable Einzeldatei.

### Build kann nicht in diesem Repository verifiziert werden

Dieses Repository wurde in einer Linux-Umgebung ohne .NET-SDK und ohne
Windows entwickelt. WPF-Anwendungen lassen sich nur unter Windows kompilieren
und ausführen — der Code wurde daher sorgfältig nach bekannten
.NET-8/WPF-Mustern geschrieben, aber **nicht** lokal gebaut oder getestet.
Bitte beim ersten Build auf Windows kurz `dotnet build` gegenlaufen lassen
und Fehler melden.

## Konfiguration

Beim ersten Start wird automatisch eine Konfigurationsdatei angelegt unter:

```
%AppData%\MouselessControl\config.json
```

```json
{
  "PaletteHotkey": "Alt+Space",
  "StartWithWindows": false,
  "Theme": "system",
  "AccentColor": "#0A84FF"
}
```

Über das Tray-Icon → "Einstellungen" lässt sich diese Datei direkt im
Standardeditor öffnen (eine grafische Einstellungsseite ist geplant, siehe
Roadmap in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)). Nach Änderungen an
`PaletteHotkey` muss die App aktuell neu gestartet werden (Hot-Reload folgt).

## Standard-Tastenkürzel

| Aktion | Tastenkombination | Status |
|---|---|---|
| Command Palette öffnen | `Alt+Space` (frei konfigurierbar) | ✅ implementiert |
| Ausgewähltes Ergebnis ausführen | `Enter` | ✅ implementiert |
| In Ergebnissen navigieren | `↑` / `↓` | ✅ implementiert |
| Palette schließen | `Esc` oder Fokusverlust | ✅ implementiert |
| Hint-Modus (Klick-Labels einblenden) | *TBD* | 🚧 geplant |
| Grid-Modus (Fallback-Raster) | *TBD* | 🚧 geplant |
| Freie Cursorbewegung | `h` / `j` / `k` / `l` | 🚧 geplant |
| Links-/Rechts-/Mittelklick | *TBD* | 🚧 geplant |
| Fenster-Snapping (Hälften/Viertel/...) | *TBD* | 🚧 geplant |
| Fensterwechsler | *TBD* | 🚧 geplant |
| Zwischenablage-Verlauf | *TBD* | 🚧 geplant |

Alle Kürzel werden über `config.json` (bzw. später die Settings-GUI) frei
belegbar sein, inklusive Konflikterkennung.

## Administratorrechte

Die App läuft standardmäßig **ohne** Administratorrechte (`asInvoker`). Das
genügt für praktisch alle Alltagsanwendungen. Nur wenn du mit dem geplanten
Hint-/Grid-Modus ein **erhöhtes** Fenster (z. B. ein als Administrator
gestartetes Programm) steuern willst, greift Windows' UIPI-Schutz und
verhindert Interaktion aus einem nicht-erhöhten Prozess heraus. Details und
der geplante Umgang damit stehen in
[docs/ARCHITECTURE.md](docs/ARCHITECTURE.md#administratorrechte).

## Architektur

Siehe [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) für Modulübersicht,
Datenfluss und technische Begründungen (globaler Hotkey, Pre-Warming,
Mica/Acrylic-Fallback auf Windows 10).

## Datenschutz

Vollständig offline nutzbar, keine Telemetrie, keine Netzwerkaufrufe.
Konfiguration und Nutzungsstatistiken (Frecency) bleiben lokal unter
`%AppData%\MouselessControl`.
