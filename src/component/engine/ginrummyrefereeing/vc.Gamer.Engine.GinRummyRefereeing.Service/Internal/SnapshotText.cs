using System.Globalization;
using vc.Gamer.Engine.GinRummyRefereeing.Contract;

namespace vc.Gamer.Engine.GinRummyRefereeing.Service.Internal;

internal static class SnapshotText
{
    private static readonly string[] PhaseTokens = ["", "play", "hand", "game"];
    private static readonly string[] KindTokens = ["knock", "gin", "undercut", "tie", "draw"];

    public static string Write(GinState state) => string.Join(
        ';',
        $"phase={PhaseTokens[(int)state.Phase]}",
        $"dealer={Number(state.Dealer)}",
        $"active={Number(state.Active)}",
        $"stage={(state.Stage == GinStage.Draw ? "draw" : "discard")}",
        $"shown={(state.Revealed ? 1 : 0)}",
        $"score={state.ScoreOne}|{state.ScoreTwo}",
        $"h1={Join(state.HandOne)}",
        $"h2={Join(state.HandTwo)}",
        $"stock={Join(state.Stock)}",
        $"disc={string.Join(' ', state.Discards.Select(d => Cards.Token(d.Card) + (d.By is { } by ? "." + Number(by) : string.Empty)))}",
        $"result={WriteResult(state.Result)}");

    public static GinState? Read(string text)
    {
        string[] parts = text.Split(';');
        if (parts.Length != 11
            || !TryValue(parts[0], "phase=", out string? phaseText) || Array.IndexOf(PhaseTokens, phaseText) is not (1 or 2 or 3)
            || !TryPlayer(parts[1], "dealer=", out GinPlayer dealer)
            || !TryPlayer(parts[2], "active=", out GinPlayer active)
            || !TryValue(parts[3], "stage=", out string? stageText) || stageText is not ("draw" or "discard")
            || !TryValue(parts[4], "shown=", out string? shownText) || shownText is not ("0" or "1")
            || !TryScores(parts[5], out int scoreOne, out int scoreTwo)
            || !TryCards(parts[6], "h1=", out List<GinCard>? handOne)
            || !TryCards(parts[7], "h2=", out List<GinCard>? handTwo)
            || !TryCards(parts[8], "stock=", out List<GinCard>? stock)
            || !TryDiscards(parts[9], out List<GinDiscard>? discards)
            || !TryValue(parts[10], "result=", out string? resultText) || !TryResult(resultText!, out GinHandResult? result))
        {
            return null;
        }

        GinPhase phase = (GinPhase)Array.IndexOf(PhaseTokens, phaseText);
        GinStage stage = stageText == "draw" ? GinStage.Draw : GinStage.Discard;
        GinState state = new(phase, dealer, active, stage, shownText == "1", Cards.Sorted(handOne), Cards.Sorted(handTwo), stock, discards, scoreOne, scoreTwo, result);
        return IsPlausible(state) ? state : null;
    }

    private static bool IsPlausible(GinState state)
    {
        IEnumerable<GinCard> all = state.HandOne.Concat(state.HandTwo).Concat(state.Stock).Concat(state.Discards.Select(d => d.Card));
        if (all.Distinct().Count() != GinRules.DeckSize || all.Count() != GinRules.DeckSize || state.ScoreOne < 0 || state.ScoreTwo < 0)
        {
            return false;
        }

        if (state.Phase == GinPhase.InPlay)
        {
            int activeSize = (state.Active == GinPlayer.One ? state.HandOne : state.HandTwo).Count;
            int otherSize = (state.Active == GinPlayer.One ? state.HandTwo : state.HandOne).Count;
            return state.Result is null
                && state.ScoreOne < GinRules.TargetScore && state.ScoreTwo < GinRules.TargetScore
                && otherSize == GinRules.HandSize
                && (state.Stage == GinStage.Draw ? state.Discards.Count > 0 && activeSize == GinRules.HandSize && state.Stock.Count > 0 : activeSize == GinRules.HandSize + 1)
                && (state.Revealed || state.Stage == GinStage.Draw);
        }

        bool reached = Math.Max(state.ScoreOne, state.ScoreTwo) >= GinRules.TargetScore;
        return state.Result is { } result
            && state.HandOne.Count == GinRules.HandSize && state.HandTwo.Count == GinRules.HandSize
            && !state.Revealed
            && reached == (state.Phase == GinPhase.GameOver)
            && (result.Kind is GinResultKind.Tie or GinResultKind.Draw
                ? result.Scorer is null && result.Points == 0
                : result.Scorer is not null && result.Points >= 0)
            && (result.Kind != GinResultKind.Draw || state.Stock.Count == 0)
            && (result.Kind is GinResultKind.Draw || result.Knocker is not null);
    }

    private static string WriteResult(GinHandResult? result) => result is null
        ? "-"
        : $"{KindTokens[(int)result.Kind]}:{(result.Knocker is { } k ? Number(k) : "-")}:{(result.Scorer is { } s ? Number(s) : "-")}:{result.Points}";

    private static bool TryResult(string text, out GinHandResult? result)
    {
        result = null;
        if (text == "-")
        {
            return true;
        }

        string[] parts = text.Split(':');
        int kind = parts.Length == 4 ? Array.IndexOf(KindTokens, parts[0]) : -1;
        if (kind < 0 || !TryOptionalPlayer(parts[1], out GinPlayer? knocker) || !TryOptionalPlayer(parts[2], out GinPlayer? scorer)
            || !int.TryParse(parts[3], NumberStyles.None, CultureInfo.InvariantCulture, out int points))
        {
            return false;
        }

        result = new GinHandResult((GinResultKind)kind, knocker, scorer, points);
        return true;
    }

    private static bool TryOptionalPlayer(string text, out GinPlayer? player)
    {
        player = text switch { "1" => GinPlayer.One, "2" => GinPlayer.Two, _ => null };
        return player is not null || text == "-";
    }

    private static string Number(GinPlayer player) => player == GinPlayer.One ? "1" : "2";

    private static string Join(IEnumerable<GinCard> cards) => string.Join(' ', cards.Select(Cards.Token));

    private static bool TryValue(string part, string prefix, out string? value)
    {
        value = part.StartsWith(prefix, StringComparison.Ordinal) ? part[prefix.Length..] : null;
        return value is not null;
    }

    private static bool TryPlayer(string part, string prefix, out GinPlayer player)
    {
        player = default;
        if (!TryValue(part, prefix, out string? value) || value is not ("1" or "2"))
        {
            return false;
        }

        player = value == "1" ? GinPlayer.One : GinPlayer.Two;
        return true;
    }

    private static bool TryScores(string part, out int one, out int two)
    {
        one = two = 0;
        string[]? scores = TryValue(part, "score=", out string? value) ? value!.Split('|') : null;
        return scores is { Length: 2 }
            && int.TryParse(scores[0], NumberStyles.None, CultureInfo.InvariantCulture, out one)
            && int.TryParse(scores[1], NumberStyles.None, CultureInfo.InvariantCulture, out two);
    }

    private static bool TryCards(string part, string prefix, out List<GinCard> cards)
    {
        cards = [];
        if (!TryValue(part, prefix, out string? value))
        {
            return false;
        }

        foreach (string token in value!.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (!Cards.TryParse(token, out GinCard? card))
            {
                return false;
            }

            cards.Add(card);
        }

        return true;
    }

    private static bool TryDiscards(string part, out List<GinDiscard> discards)
    {
        discards = [];
        if (!TryValue(part, "disc=", out string? value))
        {
            return false;
        }

        foreach (string token in value!.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] pieces = token.Split('.');
            GinPlayer? by = null;
            if (pieces.Length is < 1 or > 2 || !Cards.TryParse(pieces[0], out GinCard? card) || (pieces.Length == 2 && !TryOptionalPlayer(pieces[1], out by)) || (pieces.Length == 2 && by is null))
            {
                return false;
            }

            discards.Add(new GinDiscard(card, by));
        }

        return true;
    }
}
