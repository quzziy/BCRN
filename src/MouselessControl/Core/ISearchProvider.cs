namespace MouselessControl.Core;

/// <summary>
/// Eine Ergebnisquelle der Command Palette. Implementierungen müssen threadsicher
/// und schnell sein — <see cref="Search"/> läuft für jede Eingabe parallel zu allen
/// anderen Providern (siehe PaletteViewModel) und wird bei jedem Tastendruck neu
/// aufgerufen und ggf. abgebrochen.
/// </summary>
public interface ISearchProvider
{
    IEnumerable<SearchResult> Search(string query);
}
