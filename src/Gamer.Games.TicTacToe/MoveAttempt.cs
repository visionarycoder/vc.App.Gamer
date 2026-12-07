namespace Gamer.Games.TicTacToe;

/// <summary>
/// The outcome of one attempt: accepted or rejected with the first applicable reason.
/// A rejected attempt leaves board, turn and result unchanged.
/// </summary>
/// <param name="Accepted">True when the placement changed exactly the chosen cell and passed the turn.</param>
/// <param name="Reason">The first applicable rejection reason; null when accepted.</param>
/// <param name="Result">The game result after the attempt.</param>
/// <param name="ActiveMark">The role to move after the attempt; None when the game is finished.</param>
public readonly record struct MoveAttempt(bool Accepted, RejectionReason? Reason, GameResult Result, Mark ActiveMark);
