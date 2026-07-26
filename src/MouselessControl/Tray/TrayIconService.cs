using System.Windows.Forms;

namespace MouselessControl.Tray;

/// <summary>
/// Tray-Icon mit minimalem Kontextmenü. Nutzt <c>System.Windows.Forms.NotifyIcon</c>
/// (via <c>UseWindowsForms</c> im csproj) statt einer zusätzlichen WPF-Tray-Bibliothek,
/// um im Minimalkern ohne externe NuGet-Pakete auszukommen.
/// </summary>
public sealed class TrayIconService : IDisposable
{
    private readonly NotifyIcon _icon;

    public TrayIconService(Action onOpenPalette, Action onOpenSettings, Action onExit)
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("Palette öffnen", null, (_, _) => onOpenPalette());
        menu.Items.Add("Einstellungen", null, (_, _) => onOpenSettings());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Beenden", null, (_, _) => onExit());

        _icon = new NotifyIcon
        {
            // TODO: durch ein eigenes Icon-Asset ersetzen (aktuell Platzhalter aus SystemIcons)
            Icon = System.Drawing.SystemIcons.Application,
            Visible = true,
            Text = "MouselessControl",
            ContextMenuStrip = menu,
        };
        _icon.DoubleClick += (_, _) => onOpenPalette();
    }

    public void Dispose()
    {
        _icon.Visible = false;
        _icon.Dispose();
    }
}
