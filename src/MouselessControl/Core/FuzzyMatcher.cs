namespace MouselessControl.Core;

/// <summary>
/// Einfacher, abhängigkeitsfreier Teilfolgen-Fuzzy-Matcher (wie in Vimium/Raycast).
/// Bewertet Wortanfangs-Treffer und zusammenhängende Zeichenketten höher, damit
/// z. B. "vc" "Visual Studio Code" vor "Virtualbox Cleanup" einordnet.
/// </summary>
public static class FuzzyMatcher
{
    /// <summary>
    /// Gibt einen Score zurück (höher = besser) oder <c>null</c>, wenn <paramref name="query"/>
    /// keine Teilfolge von <paramref name="text"/> ist.
    /// </summary>
    public static int? Score(string text, string query)
    {
        if (string.IsNullOrEmpty(query)) return 0;
        if (string.IsNullOrEmpty(text)) return null;

        int ti = 0, qi = 0, score = 0, consecutiveBonus = 0;

        while (ti < text.Length && qi < query.Length)
        {
            if (char.ToLowerInvariant(text[ti]) == char.ToLowerInvariant(query[qi]))
            {
                score += 10 + consecutiveBonus;
                consecutiveBonus += 5;
                if (ti == 0 || !char.IsLetterOrDigit(text[ti - 1]))
                {
                    score += 15; // Bonus für Treffer am Wortanfang
                }
                qi++;
            }
            else
            {
                consecutiveBonus = 0;
            }
            ti++;
        }

        if (qi < query.Length) return null;

        score -= Math.Max(0, text.Length - query.Length) / 4; // kürzere Treffer leicht bevorzugen
        return score;
    }
}
