using FifteenPuzzle.Game;

namespace FifteenPuzzle.IO;

public interface IGameAction
{
    ActionResult Execute(Board board);
}
