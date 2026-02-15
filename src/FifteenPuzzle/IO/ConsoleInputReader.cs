namespace FifteenPuzzle.IO;

/// <summary>
/// Reads game commands from the console via single key presses.
/// Supports WASD, arrow keys, and Q/Escape to quit.
/// </summary>
public sealed class ConsoleInputReader : IInputReader
{
    public GameCommand ReadCommand()
    {
        var key = Console.ReadKey(intercept: true);

        return key.Key switch
        {
            ConsoleKey.W or ConsoleKey.UpArrow    => GameCommand.MoveUp,
            ConsoleKey.S or ConsoleKey.DownArrow  => GameCommand.MoveDown,
            ConsoleKey.A or ConsoleKey.LeftArrow  => GameCommand.MoveLeft,
            ConsoleKey.D or ConsoleKey.RightArrow => GameCommand.MoveRight,
            ConsoleKey.Q or ConsoleKey.Escape     => GameCommand.Quit,
            _ => GameCommand.Invalid
        };
    }
}
