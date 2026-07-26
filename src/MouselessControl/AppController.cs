using System.Diagnostics;
using System.Windows;
using MouselessControl.Config;
using MouselessControl.Core;
using MouselessControl.Input;
using MouselessControl.Palette;
using MouselessControl.Providers;
using MouselessControl.Tray;

namespace MouselessControl;

/// <summary>
/// Composition Root des Minimalkerns: lädt Konfiguration, verdrahtet Suchprovider,
/// registriert den globalen Hotkey und initialisiert Tray-Icon und Palette.
/// Weitere Module (Hint-/Grid-/Cursor-Modus, Fenstermanagement, Zwischenablage)
/// werden hier später als zusätzliche Provider bzw. Hotkey-Handler ergänzt,
/// siehe docs/ARCHITECTURE.md.
/// </summary>
public sealed class AppController : IDisposable
{
    private readonly ConfigService _configService;
    private readonly GlobalHotkeyManager _hotkeys;
    private readonly PaletteWindow _paletteWindow;
    private readonly TrayIconService _tray;

    public AppController()
    {
        _configService = new ConfigService();
        _configService.Load();

        var frecency = new FrecencyStore();
        var providers = new List<ISearchProvider>
        {
            new AppLauncherProvider(frecency),
        };
        var viewModel = new PaletteViewModel(providers);

        _paletteWindow = new PaletteWindow(viewModel);
        PreWarmPaletteWindow();

        _hotkeys = new GlobalHotkeyManager();
        RegisterPaletteHotkey();

        _tray = new TrayIconService(
            onOpenPalette: () => _paletteWindow.ShowCentered(),
            onOpenSettings: OpenConfigFile,
            onExit: () => Application.Current.Shutdown());
    }

    /// <summary>
    /// Erzeugt HWND und komplette Visual-Tree/Layout der Palette einmalig im Voraus,
    /// damit der erste echte Hotkey-Aufruf nicht durch Fenster- und DWM-Initialisierung
    /// verzögert wird (Zielwert lt. Anforderung: &lt;50ms Anzeigezeit).
    /// </summary>
    private void PreWarmPaletteWindow()
    {
        _paletteWindow.Show();
        _paletteWindow.Hide();
    }

    private void RegisterPaletteHotkey()
    {
        var (modifiers, key) = HotkeyBinding.Parse(_configService.Config.PaletteHotkey);
        try
        {
            _hotkeys.Register(modifiers, key, () => _paletteWindow.ShowCentered());
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(
                $"{ex.Message}\n\nBitte den Hotkey in der Konfiguration ändern:\n" +
                GetConfigPathForDisplay(),
                "MouselessControl", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void OpenConfigFile()
    {
        try
        {
            Process.Start(new ProcessStartInfo(GetConfigPathForDisplay()) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            Trace.WriteLine($"Konnte Konfigurationsdatei nicht öffnen: {ex.Message}");
        }
    }

    private static string GetConfigPathForDisplay() => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "MouselessControl", "config.json");

    public void Dispose()
    {
        _hotkeys.Dispose();
        _tray.Dispose();
    }
}
