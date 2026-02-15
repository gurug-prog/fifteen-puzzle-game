using FifteenPuzzle.Game;

namespace FifteenPuzzle.IO.Actions;

/// <summary>
/// Handles unrecognised input.
/// </summary>
public sealed class InvalidAction : IGameAction
{
    private readonly IRenderer _renderer;

    public InvalidAction(IRenderer renderer)
    {
        _renderer = renderer;
    }

    public ActionResult Execute(Board board)
    {
        _renderer.RenderMessage("Invalid key. Use W/A/S/D or arrow keys to move, Q to quit.");
        return ActionResult.Failed;
    }
}
