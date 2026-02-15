using FifteenPuzzle.Game;
using FifteenPuzzle.IO;

namespace FifteenPuzzle;

/// <summary>
/// Orchestrates the game loop: render → input → resolve action → execute → repeat.
/// Decoupled from concrete I/O implementations for testability.
/// </summary>
public sealed class GameSession
{
    private readonly Board _board;
    private readonly IRenderer _renderer;
    private readonly IInputReader _inputReader;
    private readonly ActionDispatcher _dispatcher;

    public GameSession(Board board, IRenderer renderer, IInputReader inputReader, ActionDispatcher dispatcher)
    {
        _board = board;
        _renderer = renderer;
        _inputReader = inputReader;
        _dispatcher = dispatcher;
    }

    public void Run()
    {
        while (true)
        {
            _renderer.RenderBoard(_board);

            if (_board.IsSolved())
            {
                _renderer.RenderMessage($"🎉 Congratulations! You solved the puzzle in {_board.MoveCount} moves!");
                break;
            }

            var command = _inputReader.ReadCommand();
            var action = _dispatcher.Resolve(command);
            var result = action.Execute(_board);

            if (result == ActionResult.Quit)
                return;
        }
    }
}
