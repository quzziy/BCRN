# Architektur

## Module

```
src/MouselessControl/
├── App.xaml(.cs)          Composition Root, Single-Instance-Mutex, Lifecycle
├── AppController.cs       Verdrahtet Config, Provider, Hotkeys, Palette, Tray
├── Interop/                Rohe Win32-/DWM-P/Invoke-Deklarationen
│   ├── NativeMethods.cs    RegisterHotKey / UnregisterHotKey
│   └── DwmInterop.cs       Rounded Corners, Mica-Backdrop, Immersive Dark Mode
├── Input/                  Globale Tastatureingabe
│   ├── GlobalHotkeyManager.cs   WM_HOTKEY über natives Message-Only-Fenster
│   └── HotkeyBinding.cs         Parser für "Alt+Space"-artige Config-Strings
├── Core/                   Provider-unabhängige Abstraktionen
│   ├── ISearchProvider.cs
│   ├── SearchResult.cs
│   ├── FuzzyMatcher.cs     Abhängigkeitsfreier Teilfolgen-Scorer
│   └── FrecencyStore.cs    Nutzungshäufigkeit + Aktualität, persistiert als JSON
├── Providers/               Ergebnisquellen der Palette
│   └── AppLauncherProvider.cs   Start-Menü-Indexierung (.lnk)
├── Palette/                 Die Command-Palette selbst
│   ├── PaletteWindow.xaml(.cs)  Randloses, Mica-hinterlegtes Fenster
│   ├── PaletteViewModel.cs      Parallele Provider-Abfrage, Ranking, Cancellation
│   └── MonitorHelper.cs         DPI-korrekte Zentrierung auf dem aktiven Monitor
├── Theme/
│   └── ThemeHelper.cs      System-Dark/Light-Erkennung, Brush-Resourcen
├── Config/
│   ├── AppConfig.cs         Datenmodell
│   └── ConfigService.cs     Laden/Speichern als JSON in %AppData%
└── Tray/
    └── TrayIconService.cs   Tray-Icon + Kontextmenü
```

## Datenfluss (Minimalkern)

```
Hotkey-Druck (z. B. Alt+Space)
  → WM_HOTKEY an natives Message-Only-Fenster (HwndSource, HWND_MESSAGE)
  → GlobalHotkeyManager.WndProc löst registrierten Callback aus
  → PaletteWindow.ShowCentered()
      – ViewModel zurücksetzen
      – Arbeitsbereich des Monitors unter dem Mauszeiger ermitteln (DPI-korrekt)
      – Fenster zentriert positionieren, anzeigen, Eingabefeld fokussieren
  → Nutzer tippt
      → PaletteViewModel.Query-Setter
      → laufende Suche wird per CancellationToken abgebrochen
      → alle ISearchProvider parallel abgefragt (Task.WhenAll)
      → Ergebnisse gemischt, nach Score sortiert (Fuzzy-Score + Frecency-Bonus)
      → ObservableCollection aktualisiert (UI-Thread via Dispatcher)
  → Enter → SearchResult.Execute() (z. B. Prozessstart) + Frecency-Eintrag + Fenster ausblenden
  → Escape / Fokusverlust → Fenster ausblenden (kein Prozessende, State bleibt warm)
```

## Warum ein natives Message-Only-Fenster für Hotkeys?

`RegisterHotKey` benötigt ein HWND, das `WM_HOTKEY`-Nachrichten empfängt. Ein
sichtbares WPF-`Window` dafür zu missbrauchen würde unnötigen Fensterzustand
(Taskleiste, Alt-Tab, Layout) erzeugen. `HwndSource` kann mit
`ParentWindow = HWND_MESSAGE` ein reines Nachrichtenfenster erzeugen, das direkt
in die bestehende WPF-Dispatcher-Loop eingehängt wird — kein zusätzlicher
Message-Pump, kein sichtbares Fenster.

## Warum Pre-Warming der Palette?

Die 50ms-Zielzeit für das Erscheinen der Palette lässt sich nicht einhalten,
wenn beim ersten Hotkey-Druck zusätzlich noch HWND-Erzeugung, XAML-Layout und
DWM-Attribut-Aufrufe (Mica, Rounded Corners) passieren. Deshalb wird das
Fenster beim Programmstart einmal `Show()` → `Hide()` durchlaufen; alle
folgenden `Show()`-Aufrufe treffen auf ein bereits initialisiertes Fenster.

## Mica/Acrylic: Windows-Versionsunterschiede

`DWMWA_SYSTEMBACKDROP_TYPE` existiert erst ab Windows 11 (Build 22000+), der
"Mica Alt"-artige `DWMSBT_TRANSIENTWINDOW`-Look für Popup-Fenster ist erst ab
22H2 zuverlässig. Auf Windows 10 und älteren Windows-11-Builds gibt
`DwmSetWindowAttribute` einen Fehlercode zurück, der bewusst ignoriert wird —
`ThemeHelper.ApplyPaletteTheme` setzt in jedem Fall einen halbtransparenten
Fallback-`SolidColorBrush`, der ohne Mica als normaler Fensterhintergrund
sichtbar bleibt. Kein Sonderfall im Code nötig, nur ein optischer Unterschied.

## Administratorrechte

Die App läuft standardmäßig **unelevated** (`asInvoker` im `app.manifest`).
Das reicht für praktisch alle Alltagsprogramme. Windows' User Interface
Privilege Isolation (UIPI) verhindert jedoch, dass ein unelevated Prozess
UI Automation oder `SendInput` gegenüber einem **erhöhten** (als Administrator
laufenden) Fenster einsetzt — z. B. ein mit "Als Administrator ausführen"
gestarteter Explorer-Dialog oder bestimmte Installer. Für den späteren
Hint-/Grid-Modus ist geplant, das zu erkennen (Zielfenster-Prozess-Token
prüfen) und dem Nutzer eine klare Meldung zu zeigen statt eines stillen
Fehlschlags; ein optionaler, separat elevierter Helper-Prozess (per UAC-Prompt,
Kommunikation über Named Pipe) ist als Erweiterung vorgesehen, aber nicht
Teil des Minimalkerns.

## Roadmap (noch nicht implementiert)

Diese Module aus der Anforderung sind bewusst noch nicht Teil dieses ersten
lauffähigen Kerns und folgen in weiteren Schritten:

- **Hint-Modus**: UI-Automation-Enumeration (FlaUI) des Vordergrundfensters,
  Label-Overlay pro Monitor, Klick per `Invoke`-Pattern oder `SendInput`.
- **Grid-Modus**: rekursives Overlay als Fallback, wenn UI Automation keine
  Elemente liefert (z. B. Canvas-/Game-UIs).
- **Cursor-Modus**: `hjkl`-Bewegung über einen `WH_KEYBOARD_LL`-Hook, mit
  Grob-/Fein-Modifiern und Klick-Aktionen.
- **Fenstermanagement**: Snapping, Monitor-/virtuelle-Desktop-Verschiebung
  (`IVirtualDesktopManager`-COM-Wrapper), durchsuchbarer Fensterwechsler.
- **Zwischenablage-Verlauf**: `AddClipboardFormatListener`, Ringpuffer,
  Persistenz, Palette-Integration.
- **Weitere Provider**: Dateisuche, Systemeinstellungen, Rechner, Websuche,
  Systembefehle (Sperren/Herunterfahren/Lautstärke), frei definierbare
  Custom-Commands.
- **Settings-GUI**: aktuell öffnet "Einstellungen" im Tray nur `config.json`
  im Standardeditor; eine echte WPF-Einstellungsseite mit
  Shortcut-Konflikterkennung ist geplant.
- **Autostart-Toggle**: `StartWithWindows` existiert im Config-Modell,
  ist aber noch nicht mit dem Registry-`Run`-Key verdrahtet.
