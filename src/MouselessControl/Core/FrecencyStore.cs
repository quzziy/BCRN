using System.Text.Json;

namespace MouselessControl.Core;

/// <summary>
/// Merkt sich, wie oft und wie kürzlich ein Ergebnis ausgeführt wurde, und liefert
/// daraus einen Rangierungs-Bonus ("Frecency" = Frequency + Recency). Persistiert
/// als JSON unter %AppData%\MouselessControl\frecency.json.
/// </summary>
public sealed class FrecencyStore
{
    private sealed class Entry
    {
        public int Count { get; set; }
        public DateTime LastUsedUtc { get; set; }
    }

    private readonly Dictionary<string, Entry> _entries = new();
    private readonly string _path;
    private readonly object _lock = new();

    public FrecencyStore()
    {
        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MouselessControl");
        Directory.CreateDirectory(dir);
        _path = Path.Combine(dir, "frecency.json");
        Load();
    }

    public void RecordUsage(string key)
    {
        lock (_lock)
        {
            if (!_entries.TryGetValue(key, out var entry))
            {
                entry = new Entry();
                _entries[key] = entry;
            }
            entry.Count++;
            entry.LastUsedUtc = DateTime.UtcNow;
        }
        Save();
    }

    public int GetBoost(string key)
    {
        lock (_lock)
        {
            if (!_entries.TryGetValue(key, out var entry)) return 0;

            var ageHours = (DateTime.UtcNow - entry.LastUsedUtc).TotalHours;
            var recencyFactor = Math.Max(0, 48 - ageHours) / 48.0; // klingt über 48h ab
            return (int)(entry.Count * 8 * (0.3 + 0.7 * recencyFactor));
        }
    }

    private void Load()
    {
        try
        {
            if (!File.Exists(_path)) return;
            var json = File.ReadAllText(_path);
            var data = JsonSerializer.Deserialize<Dictionary<string, Entry>>(json);
            if (data is null) return;
            foreach (var (key, entry) in data)
            {
                _entries[key] = entry;
            }
        }
        catch (Exception)
        {
            // Beschädigte Frecency-Daten sind nicht kritisch — einfach bei Null beginnen.
        }
    }

    private void Save()
    {
        try
        {
            Dictionary<string, Entry> snapshot;
            lock (_lock)
            {
                snapshot = new Dictionary<string, Entry>(_entries);
            }
            File.WriteAllText(_path, JsonSerializer.Serialize(snapshot));
        }
        catch (Exception)
        {
            // Persistenz ist best-effort; ein fehlgeschlagener Schreibvorgang darf
            // die Palette nicht blockieren.
        }
    }
}
