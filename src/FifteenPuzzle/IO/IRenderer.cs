using FifteenPuzzle.Game;

namespace FifteenPuzzle.IO;

public interface IRenderer
{
    void RenderBoard(Board board);
    void RenderMessage(string message);
}
