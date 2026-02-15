using FifteenPuzzle.Game;

namespace FifteenPuzzle.IO.Actions;

public sealed class QuitAction : IGameAction
{
    private readonly IRenderer _renderer;

    public QuitAction(IRenderer renderer)
    {
        _renderer = renderer;
    }

    public ActionResult Execute(Board board)
    {
        _renderer.RenderMessage("Thanks for playing!");
        return ActionResult.Quit;
    }
}
