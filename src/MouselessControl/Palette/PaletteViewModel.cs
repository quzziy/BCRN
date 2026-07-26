using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using MouselessControl.Core;

namespace MouselessControl.Palette;

/// <summary>
/// State und Logik der Command Palette. Fragt bei jeder Eingabe alle registrierten
/// <see cref="ISearchProvider"/> parallel ab, bricht noch laufende Suchen bei neuer
/// Eingabe ab (letzte Eingabe gewinnt) und mischt die Ergebnisse nach Score.
/// </summary>
public sealed class PaletteViewModel : INotifyPropertyChanged
{
    private readonly List<ISearchProvider> _providers;
    private CancellationTokenSource? _searchCts;
    private string _query = "";
    private int _selectedIndex;

    public ObservableCollection<SearchResult> Results { get; } = new();

    public string Query
    {
        get => _query;
        set
        {
            if (_query == value) return;
            _query = value;
            OnPropertyChanged();
            _ = UpdateResultsAsync(value);
        }
    }

    public int SelectedIndex
    {
        get => _selectedIndex;
        set
        {
            var clamped = Results.Count == 0 ? 0 : Math.Clamp(value, 0, Results.Count - 1);
            if (_selectedIndex == clamped) return;
            _selectedIndex = clamped;
            OnPropertyChanged();
        }
    }

    public PaletteViewModel(IEnumerable<ISearchProvider> providers)
    {
        _providers = providers.ToList();
    }

    private async Task UpdateResultsAsync(string query)
    {
        _searchCts?.Cancel();
        var cts = new CancellationTokenSource();
        _searchCts = cts;
        var token = cts.Token;

        List<SearchResult>[] providerResults;
        try
        {
            var tasks = _providers.Select(p => Task.Run(() => p.Search(query).ToList(), token));
            providerResults = await Task.WhenAll(tasks);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (token.IsCancellationRequested) return;

        var merged = providerResults
            .SelectMany(r => r)
            .OrderByDescending(r => r.Score)
            .Take(50)
            .ToList();

        Application.Current.Dispatcher.Invoke(() =>
        {
            if (token.IsCancellationRequested) return;
            Results.Clear();
            foreach (var result in merged)
            {
                Results.Add(result);
            }
            SelectedIndex = 0;
        });
    }

    public void ExecuteSelected()
    {
        if (_selectedIndex < 0 || _selectedIndex >= Results.Count) return;
        Results[_selectedIndex].Execute();
    }

    public void Reset()
    {
        _query = "";
        OnPropertyChanged(nameof(Query));
        Results.Clear();
        _selectedIndex = 0;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
