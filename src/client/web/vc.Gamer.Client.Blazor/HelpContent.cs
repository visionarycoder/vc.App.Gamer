namespace vc.Gamer.Client.Blazor;

/// <summary>
/// How each game is played in this client (UI-FR-006): its controls and the first-play coach mark. The rules text
/// (Goal, Rules, Tips) is not here; it comes from the Catalog Manager so both clients show the same words.
/// </summary>
public static class HelpContent
{
    private const string Keyboard = "Everything works from the keyboard: press Tab to move between controls, Enter or Space to activate the focused one, and Escape to cancel a selection.";

    private static readonly Dictionary<string, (string Coach, string[] Controls)> Games = new()
    {
        ["tic-tac-toe"] = (
            "Select an empty cell to place the mark of the player whose turn it is. The status line says who moves next.",
            [
                "Click, tap or press Enter or Space on an empty cell to place the active mark.",
                "Cells are named by column and row, for example A1, and a screen reader announces the name and what is in it.",
                "The status line says whose turn it is and, at the end, who won or that it is a draw; a winning line is marked.",
                Keyboard,
            ]),
        ["checkers"] = (
            "Select one of your pieces, then select a highlighted square to move it there. Captures are mandatory.",
            [
                "Select one of your pieces, then select the square to move it to. Squares you may move or jump to are highlighted and also named in the square's description.",
                "When a capture is available only capturing moves are legal; if the piece can jump again, select the next square to continue.",
                "Select the piece again or press Escape to cancel a selection. A refused move shows the reason and changes nothing.",
                Keyboard,
            ]),
        ["chess"] = (
            "Select a piece, then select a highlighted square to move it there. A refused move explains why.",
            [
                "Select one of your pieces, then select the square to move it to. Legal destinations are highlighted and a hint line explains the selection.",
                "For castling select the king and then the square two files away; en passant and promotion happen by selecting the target square.",
                "Press Escape or select the piece again to cancel. Check, checkmate and draws are announced in the status line.",
                "Squares are labelled by file A to H and rank 1 to 8. " + Keyboard,
            ]),
        ["solitaire"] = (
            "Select a card, then select a highlighted pile to move it; select the stock to turn a card. You can also drag a card onto a pile.",
            [
                "Select the stock to turn a card onto the waste. Select a face-up card (or the top of the waste), then select the pile you want to move it to.",
                "After you select a card the piles where it may legally go are highlighted. Press Escape or Cancel selection to change your mind.",
                "Where dragging is available you may instead drag a card onto a highlighted pile and drop it. Dropping anywhere else leaves the card where it was.",
                "Choose the card deck on the games list; the deck changes how cards look, not how the game plays. " + Keyboard,
            ]),
        ["gin-rummy"] = (
            "Pass the device when asked. Draw a card, select one of your cards, then discard it, knock or go gin.",
            [
                "Take turns on one device. A hand-over screen hides both hands; the next player selects Show hand when they have the device.",
                "Draw from the stock or the discard pile, then select a card in your hand and choose Discard, Knock or Go gin. Knock and Go gin are available only when the rules allow them.",
                "The page lists your deadwood and melds so you do not have to count. The hand-over screen is a courtesy, not a security feature.",
                "Choose the card deck on the games list. " + Keyboard,
            ]),
        ["five-card-stud"] = (
            "Both hands are dealt face up. Select Showdown to compare them and see who wins; then select New deal to play again.",
            [
                "Select Deal to deal five face-up cards to each player, then select Showdown to compare the hands.",
                "The result names the winning hand or a tie; select New deal to play again.",
                "Choose the card deck on the games list. " + Keyboard,
            ]),
    };

    public static bool IsKnown(string gameKey) => Games.ContainsKey(gameKey);

    public static string CoachMark(string gameKey) => Games[gameKey].Coach;

    public static IReadOnlyList<string> Controls(string gameKey) => Games[gameKey].Controls;
}
