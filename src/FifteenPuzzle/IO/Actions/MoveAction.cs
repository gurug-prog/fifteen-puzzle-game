using FifteenPuzzle.Game;

namespace FifteenPuzzle.IO.Actions;

/// <summary>
/// Slides a tile in the specified direction.
/// </summary>
public sealed class MoveAction : IGameAction
{
    private readonly Direction _direction;
    private readonly IRenderer _renderer;

    public MoveAction(Direction direction, IRenderer renderer)
    {
        _direction = direction;
        _renderer = renderer;
    }

    public ActionResult Execute(Board board)
    {
        if (!board.TryMove(_direction))
        {
            _renderer.RenderMessage("Can't move in that direction.");
            return ActionResult.Failed;
        }

        return ActionResult.Continue;
    }
}
