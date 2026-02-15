using FifteenPuzzle.Game;
using FifteenPuzzle.IO;
using FifteenPuzzle.IO.Actions;

namespace FifteenPuzzle;

public sealed class GameSession
{
    private readonly Board _board;
    private readonly IRenderer _renderer;
    private readonly IInputReader _inputReader;
    private readonly Dictionary<GameCommand, IGameAction> _actions;

    public GameSession(Board board, IRenderer renderer, IInputReader inputReader)
    {
        _board = board;
        _renderer = renderer;
        _inputReader = inputReader;
        _actions = new Dictionary<GameCommand, IGameAction>
        {
            [GameCommand.MoveUp]    = new MoveAction(Direction.Up, renderer),
            [GameCommand.MoveDown]  = new MoveAction(Direction.Down, renderer),
            [GameCommand.MoveLeft]  = new MoveAction(Direction.Left, renderer),
            [GameCommand.MoveRight] = new MoveAction(Direction.Right, renderer),
            [GameCommand.Quit]      = new QuitAction(renderer),
            [GameCommand.Invalid]   = new InvalidAction(renderer),
        };
    }

    public void Run()
    {
        while (true)
        {
            _renderer.RenderBoard(_board);

            if (_board.IsSolved())
            {
                _renderer.RenderMessage($"Congratulations! You solved the puzzle in {_board.MoveCount} moves!");
                break;
            }

            var command = _inputReader.ReadCommand();
            var action = _actions.GetValueOrDefault(command) ?? _actions[GameCommand.Invalid];
            var result = action.Execute(_board);

            if (result == ActionResult.Quit)
                return;
        }
    }
}
