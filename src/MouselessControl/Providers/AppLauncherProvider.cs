using System.Diagnostics;
using MouselessControl.Core;

namespace MouselessControl.Providers;

/// <summary>
/// Indexiert Verknüpfungen (.lnk) aus den Start-Menü-Ordnern (pro Nutzer und
/// systemweit) und bietet sie in der Command Palette per Fuzzy-Suche an.
/// Auflösen des .lnk-Ziels ist nicht nötig: <see cref="Process.Start(ProcessStartInfo)"/>
/// mit <c>UseShellExecute = true</c> startet Verknüpfungen direkt über die Shell.
/// </summary>
public sealed class AppLauncherProvider : ISearchProvider
{
    private sealed record AppEntry(string Name, string Path);

    private readonly FrecencyStore _frecency;
    private List<AppEntry> _apps = new();

    public AppLauncherProvider(FrecencyStore frecency)
    {
        _frecency = frecency;
        Reindex();
    }

    public void Reindex()
    {
        var apps = new List<AppEntry>();
        var startMenuDirs = new[]
        {
            Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu),
            Environment.GetFolderPath(Environment.SpecialFolder.StartMenu),
        }.Distinct();

        foreach (var dir in startMenuDirs)
        {
            if (!Directory.Exists(dir)) continue;
            foreach (var file in SafeEnumerateFiles(dir, "*.lnk"))
            {
                apps.Add(new AppEntry(Path.GetFileNameWithoutExtension(file), file));
            }
        }

        _apps = apps;
    }

    /// <summary>
    /// Durchläuft Verzeichnisse manuell mit einem Stack statt
    /// <c>SearchOption.AllDirectories</c>, damit ein einzelner unzugänglicher
    /// Unterordner (z. B. wegen Berechtigungen) nicht die komplette Indexierung abbricht.
    /// </summary>
    private static IEnumerable<string> SafeEnumerateFiles(string root, string pattern)
    {
        var result = new List<string>();
        var stack = new Stack<string>();
        stack.Push(root);

        while (stack.Count > 0)
        {
            var dir = stack.Pop();
            IEnumerable<string> subDirs;
            IEnumerable<string> files;
            try
            {
                subDirs = Directory.EnumerateDirectories(dir).ToList();
                files = Directory.EnumerateFiles(dir, pattern).ToList();
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
            {
                continue;
            }

            result.AddRange(files);
            foreach (var sub in subDirs) stack.Push(sub);
        }

        return result;
    }

    public IEnumerable<SearchResult> Search(string query)
    {
        if (string.IsNullOrWhiteSpace(query)) yield break;

        foreach (var app in _apps)
        {
            var matchScore = FuzzyMatcher.Score(app.Name, query);
            if (matchScore is null) continue;

            var key = "app:" + app.Path;
            var totalScore = matchScore.Value + _frecency.GetBoost(key);

            yield return new SearchResult
            {
                Title = app.Name,
                Subtitle = "Programm starten",
                Category = "Anwendungen",
                Score = totalScore,
                Key = key,
                Execute = () =>
                {
                    _frecency.RecordUsage(key);
                    try
                    {
                        Process.Start(new ProcessStartInfo(app.Path) { UseShellExecute = true });
                    }
                    catch (Exception ex)
                    {
                        Trace.WriteLine($"Konnte '{app.Name}' nicht starten: {ex.Message}");
                    }
                },
            };
        }
    }
}
