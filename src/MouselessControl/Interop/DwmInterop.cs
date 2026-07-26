using System.Runtime.InteropServices;

namespace MouselessControl.Interop;

/// <summary>
/// Desktop Window Manager-Attribute für abgerundete Ecken, Mica/Acrylic-Hintergrund
/// und den Immersive-Dark-Mode-Fensterrahmen. Alle Aufrufe schlagen auf Windows 10
/// und älteren Windows-11-Builds ohne Fehler fehl (Rückgabewert != 0) — die Palette
/// fällt in diesem Fall auf den halbtransparenten Fallback-Brush aus den Theme-Resourcen
/// zurück (siehe Theme/ThemeHelper.cs).
/// </summary>
internal static class DwmInterop
{
    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
    private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    private const int DWMWA_SYSTEMBACKDROP_TYPE = 38;

    private const int DWMWCP_ROUND = 2;
    private const int DWMSBT_TRANSIENTWINDOW = 3; // Mica Alt / Acrylic-artiger Look für Popup-Fenster

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int dwAttribute, ref int pvAttribute, int cbAttribute);

    public static void ApplyRoundedCorners(IntPtr hwnd)
    {
        int preference = DWMWCP_ROUND;
        DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref preference, sizeof(int));
    }

    public static bool TryApplyMicaBackdrop(IntPtr hwnd)
    {
        int backdrop = DWMSBT_TRANSIENTWINDOW;
        return DwmSetWindowAttribute(hwnd, DWMWA_SYSTEMBACKDROP_TYPE, ref backdrop, sizeof(int)) == 0;
    }

    public static void SetImmersiveDarkMode(IntPtr hwnd, bool dark)
    {
        int value = dark ? 1 : 0;
        DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref value, sizeof(int));
    }
}
