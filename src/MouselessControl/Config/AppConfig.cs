namespace MouselessControl.Config;

/// <summary>
/// Nutzerkonfiguration. Wird als lesbares JSON unter
/// %AppData%\MouselessControl\config.json abgelegt. JSON statt TOML, um im
/// Minimalkern ohne zusätzliche NuGet-Abhängigkeit auszukommen
/// (System.Text.Json ist Teil des .NET-SDK); ein Wechsel auf TOML ist bei
/// Bedarf ein reiner Serializer-Austausch, da <see cref="AppConfig"/> als
/// reines Datenmodell keine JSON-spezifischen Attribute nutzt.
/// </summary>
public sealed class AppConfig
{
    public string PaletteHotkey { get; set; } = "Alt+Space";
    public bool StartWithWindows { get; set; }
    public string Theme { get; set; } = "system"; // system | dark | light
    public string AccentColor { get; set; } = "#0A84FF";
}
