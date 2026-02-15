using FifteenPuzzle.Game;

namespace FifteenPuzzle.IO;

/// <summary>
/// Renders the board and game messages to the player.
/// </summary>
public interface IRenderer
{
    void RenderBoard(Board board);
    void RenderMessage(string message);
}
