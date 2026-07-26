using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;

namespace MouselessControl.Theme;

/// <summary>
/// Liest das Windows-Systemtheme (Hell/Dunkel) aus der Registry und pflegt die
/// dynamischen Brush-Resourcen, auf die die Palette per <c>DynamicResource</c>
/// verweist. Läuft der Mica-Backdrop-Aufruf ins Leere (Windows 10 / ältere
/// Windows-11-Builds), bleibt der hier gesetzte halbtransparente Brush als
/// sichtbarer Hintergrund erhalten — kein zusätzlicher Sonderfall nötig.
/// </summary>
internal static class ThemeHelper
{
    public static bool IsSystemDarkTheme()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            return key?.GetValue("AppsUseLightTheme") is int value && value == 0;
        }
        catch (Exception)
        {
            return true; // Registry nicht lesbar: konservativ Dark-Mode annehmen
        }
    }

    public static void ApplyPaletteTheme(bool dark, Color accent)
    {
        var resources = Application.Current.Resources;

        if (dark)
        {
            resources["PaletteBackgroundBrush"] = new SolidColorBrush(Color.FromArgb(235, 32, 32, 34));
            resources["PaletteForegroundBrush"] = new SolidColorBrush(Colors.White);
            resources["PaletteBorderBrush"] = new SolidColorBrush(Color.FromArgb(60, 255, 255, 255));
            resources["PaletteHoverBrush"] = new SolidColorBrush(Color.FromArgb(30, 255, 255, 255));
        }
        else
        {
            resources["PaletteBackgroundBrush"] = new SolidColorBrush(Color.FromArgb(235, 246, 246, 248));
            resources["PaletteForegroundBrush"] = new SolidColorBrush(Color.FromArgb(255, 20, 20, 20));
            resources["PaletteBorderBrush"] = new SolidColorBrush(Color.FromArgb(40, 0, 0, 0));
            resources["PaletteHoverBrush"] = new SolidColorBrush(Color.FromArgb(20, 0, 0, 0));
        }

        resources["AccentBrush"] = new SolidColorBrush(accent);
    }

    public static Color ParseAccent(string hex)
    {
        try
        {
            return (Color)ColorConverter.ConvertFromString(hex)!;
        }
        catch (Exception)
        {
            return Color.FromRgb(0x0A, 0x84, 0xFF); // Standard-Akzentfarbe
        }
    }
}
