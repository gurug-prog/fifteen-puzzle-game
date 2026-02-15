using FifteenPuzzle.Game;

namespace FifteenPuzzle.IO;

/// <summary>
/// Represents an action that can be executed during the game loop.
/// Returns whether the game loop should continue.
/// </summary>
public interface IGameAction
{
    /// <summary>
    /// Executes the action. Returns a result indicating what happened.
    /// </summary>
    ActionResult Execute(Board board);
}
