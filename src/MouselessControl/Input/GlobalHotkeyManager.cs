using System.Windows.Input;
using System.Windows.Interop;
using MouselessControl.Interop;

namespace MouselessControl.Input;

/// <summary>
/// Registriert systemweite Hotkeys über <c>RegisterHotKey</c>. Empfängt WM_HOTKEY
/// über ein natives Message-Only-Fenster (HWND_MESSAGE), das direkt via
/// <see cref="HwndSource"/> erzeugt wird — es existiert also kein sichtbares
/// WPF-<c>Window</c>-Objekt, nur ein Hook in die bestehende WPF-Dispatcher-Message-Loop.
/// Dadurch reagiert der Hotkey unabhängig davon, welches Fenster gerade fokussiert ist.
/// </summary>
public sealed class GlobalHotkeyManager : IDisposable
{
    private const int WM_HOTKEY = 0x0312;
    private static readonly IntPtr HWND_MESSAGE = new(-3);

    private readonly HwndSource _source;
    private readonly Dictionary<int, Action> _handlers = new();
    private int _nextId = 0xA000;
    private bool _disposed;

    public GlobalHotkeyManager()
    {
        var parameters = new HwndSourceParameters("MouselessControlHotkeySink")
        {
            WindowStyle = 0,
            ParentWindow = HWND_MESSAGE,
        };
        _source = new HwndSource(parameters);
        _source.AddHook(WndProc);
    }

    /// <summary>
    /// Registriert einen Hotkey und gibt dessen interne ID zurück (für <see cref="Unregister"/>).
    /// Wirft <see cref="InvalidOperationException"/>, wenn die Kombination bereits von
    /// einem anderen Prozess belegt ist — der Aufrufer sollte das dem Nutzer anzeigen,
    /// statt es stillschweigend zu ignorieren.
    /// </summary>
    public int Register(ModifierKeys modifiers, Key key, Action callback)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        int id = _nextId++;
        uint vk = (uint)KeyInterop.VirtualKeyFromKey(key);

        if (!NativeMethods.RegisterHotKey(_source.Handle, id, (uint)modifiers, vk))
        {
            throw new InvalidOperationException(
                $"Hotkey '{HotkeyBinding.Format(modifiers, key)}' konnte nicht registriert werden " +
                "(vermutlich bereits durch ein anderes Programm belegt).");
        }

        _handlers[id] = callback;
        return id;
    }

    public void Unregister(int id)
    {
        if (_handlers.Remove(id))
        {
            NativeMethods.UnregisterHotKey(_source.Handle, id);
        }
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_HOTKEY && _handlers.TryGetValue(wParam.ToInt32(), out var callback))
        {
            handled = true;
            callback();
        }
        return IntPtr.Zero;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        foreach (var id in _handlers.Keys)
        {
            NativeMethods.UnregisterHotKey(_source.Handle, id);
        }
        _handlers.Clear();

        _source.RemoveHook(WndProc);
        _source.Dispose();
    }
}
