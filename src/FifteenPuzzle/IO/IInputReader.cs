namespace FifteenPuzzle.IO;

/// <summary>
/// Reads player commands from an input source.
/// </summary>
public interface IInputReader
{
    GameCommand ReadCommand();
}
