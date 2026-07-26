using System.Runtime.InteropServices;

namespace MouselessControl.Interop;

/// <summary>
/// Rohe Win32-P/Invoke-Deklarationen. Bewusst ohne Wrapper-Bibliothek (z. B. CsWin32),
/// damit der Minimalkern ohne zusätzliche NuGet-Pakete baubar bleibt.
/// </summary>
internal static class NativeMethods
{
    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool UnregisterHotKey(IntPtr hWnd, int id);
}
