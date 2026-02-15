using FifteenPuzzle.Game;

namespace FifteenPuzzle.IO;

/// <summary>
/// Renders the 15-puzzle board to the terminal using Unicode box-drawing characters.
/// </summary>
public sealed class ConsoleRenderer : IRenderer
{
    private const string TopBorder    = "╔════╦════╦════╦════╗";
    private const string MiddleBorder = "╠════╬════╬════╬════╣";
    private const string BottomBorder = "╚════╩════╩════╩════╝";

    public void RenderBoard(Board board)
    {
        Console.Clear();
        Console.WriteLine();
        Console.WriteLine("    ═══ 15 PUZZLE ═══");
        Console.WriteLine();
        Console.WriteLine($"  {TopBorder}");

        for (int row = 0; row < Board.Size; row++)
        {
            if (row > 0)
                Console.WriteLine($"  {MiddleBorder}");

            Console.Write("  ");

            for (int col = 0; col < Board.Size; col++)
            {
                int value = board[row, col];
                string cell = value == 0 ? "    " : $" {value,2} ";
                Console.Write($"║{cell}");
            }

            Console.WriteLine("║");
        }

        Console.WriteLine($"  {BottomBorder}");
        Console.WriteLine();
        Console.WriteLine($"  Moves: {board.MoveCount}");
        Console.WriteLine("  W/A/S/D or ↑←↓→ to slide tiles, Q to quit");
    }

    public void RenderMessage(string message)
    {
        Console.WriteLine($"  {message}");
    }
}
