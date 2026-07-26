using System.Diagnostics;
using System.Text.Json;

namespace MouselessControl.Config;

/// <summary>
/// Lädt/speichert <see cref="AppConfig"/>. Bei fehlender oder beschädigter
/// Konfigurationsdatei wird stillschweigend auf Standardwerte zurückgefallen und
/// eine neue Datei geschrieben — ein defektes config.json darf den Programmstart
/// nie verhindern.
/// </summary>
public sealed class ConfigService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private readonly string _configPath;

    public AppConfig Config { get; private set; } = new();

    public ConfigService()
    {
        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MouselessControl");
        Directory.CreateDirectory(dir);
        _configPath = Path.Combine(dir, "config.json");
    }

    public void Load()
    {
        try
        {
            if (File.Exists(_configPath))
            {
                var json = File.ReadAllText(_configPath);
                Config = JsonSerializer.Deserialize<AppConfig>(json, JsonOptions) ?? new AppConfig();
            }
            else
            {
                Config = new AppConfig();
                Save();
            }
        }
        catch (Exception ex)
        {
            Config = new AppConfig();
            Trace.WriteLine($"Konfiguration konnte nicht geladen werden, verwende Standardwerte: {ex.Message}");
        }
    }

    public void Save()
    {
        File.WriteAllText(_configPath, JsonSerializer.Serialize(Config, JsonOptions));
    }
}
