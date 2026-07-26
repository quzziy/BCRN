using System.Windows.Input;

namespace MouselessControl.Input;

/// <summary>
/// Parst konfigurierbare Hotkey-Strings wie "Alt+Space" oder "Ctrl+Shift+F"
/// in Windows-Modifier-Flags und eine WPF-<see cref="Key"/>.
/// </summary>
public static class HotkeyBinding
{
    public static (ModifierKeys Modifiers, Key Key) Parse(string spec)
    {
        if (string.IsNullOrWhiteSpace(spec))
            throw new FormatException("Hotkey-Definition ist leer.");

        var parts = spec.Split('+', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        var modifiers = ModifierKeys.None;
        Key key = Key.None;

        foreach (var part in parts)
        {
            switch (part.ToLowerInvariant())
            {
                case "alt":
                    modifiers |= ModifierKeys.Alt;
                    break;
                case "ctrl":
                case "control":
                    modifiers |= ModifierKeys.Control;
                    break;
                case "shift":
                    modifiers |= ModifierKeys.Shift;
                    break;
                case "win":
                case "windows":
                    modifiers |= ModifierKeys.Windows;
                    break;
                case "space":
                    key = Key.Space;
                    break;
                default:
                    if (!Enum.TryParse(part, ignoreCase: true, out key))
                        throw new FormatException($"Unbekannte Taste im Hotkey: '{part}' (in '{spec}').");
                    break;
            }
        }

        if (key == Key.None)
            throw new FormatException($"Hotkey '{spec}' enthält keine Haupttaste.");

        return (modifiers, key);
    }

    public static string Format(ModifierKeys modifiers, Key key)
    {
        var parts = new List<string>();
        if (modifiers.HasFlag(ModifierKeys.Control)) parts.Add("Ctrl");
        if (modifiers.HasFlag(ModifierKeys.Alt)) parts.Add("Alt");
        if (modifiers.HasFlag(ModifierKeys.Shift)) parts.Add("Shift");
        if (modifiers.HasFlag(ModifierKeys.Windows)) parts.Add("Win");
        parts.Add(key.ToString());
        return string.Join("+", parts);
    }
}
