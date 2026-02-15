using FifteenPuzzle.Game;
using FifteenPuzzle.IO.Actions;

namespace FifteenPuzzle.IO;

/// <summary>
/// Maps <see cref="GameCommand"/> values to <see cref="IGameAction"/> instances.
/// Acts as a Strategy resolver — eliminates switch statements in the game loop.
/// </summary>
public sealed class ActionDispatcher
{
    private readonly Dictionary<GameCommand, IGameAction> _actions;
    private readonly IGameAction _fallback;

    public ActionDispatcher(IRenderer renderer)
    {
        _fallback = new InvalidAction(renderer);

        _actions = new Dictionary<GameCommand, IGameAction>
        {
            [GameCommand.MoveUp]    = new MoveAction(Direction.Up, renderer),
            [GameCommand.MoveDown]  = new MoveAction(Direction.Down, renderer),
            [GameCommand.MoveLeft]  = new MoveAction(Direction.Left, renderer),
            [GameCommand.MoveRight] = new MoveAction(Direction.Right, renderer),
            [GameCommand.Quit]      = new QuitAction(renderer),
            [GameCommand.Invalid]   = _fallback,
        };
    }

    public IGameAction Resolve(GameCommand command) =>
        _actions.GetValueOrDefault(command, _fallback);
}
