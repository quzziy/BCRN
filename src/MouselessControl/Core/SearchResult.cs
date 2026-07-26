namespace MouselessControl.Core;

/// <summary>
/// Ein einzelner Treffer in der Command Palette, unabhängig davon, von welchem
/// <see cref="ISearchProvider"/> er stammt (App, Datei, Rechner, Websuche, ...).
/// </summary>
public sealed class SearchResult
{
    public required string Title { get; init; }
    public string? Subtitle { get; init; }
    public string Category { get; init; } = "";

    /// <summary>Rangierungswert (Fuzzy-Score + Frecency-Bonus). Höher = weiter oben.</summary>
    public int Score { get; init; }

    /// <summary>Eindeutiger, stabiler Schlüssel für die Frecency-Zählung (z. B. "app:C:\...\foo.lnk").</summary>
    public required string Key { get; init; }

    public required Action Execute { get; init; }
}
