namespace FifteenPuzzle.Game;

/// <summary>
/// Generates random, guaranteed-solvable 15-puzzle boards.
/// </summary>
public sealed class BoardGenerator
{
    private readonly Random _random;

    public BoardGenerator(Random? random = null)
    {
        _random = random ?? Random.Shared;
    }

    public Board Generate()
    {
        var values = Enumerable.Range(0, Board.TileCount).ToArray();
        Shuffle(values);
        EnsureSolvable(values);
        return FromFlatArray(values);
    }

    private void Shuffle(int[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = _random.Next(i + 1);
            (array[i], array[j]) = (array[j], array[i]);
        }
    }

    internal static void EnsureSolvable(int[] values)
    {
        if (IsSolvable(values))
            return;

        // Find the first two non-empty tiles and swap them
        int first = -1, second = -1;

        for (int i = 0; i < values.Length; i++)
        {
            if (values[i] == 0) continue;

            if (first == -1)
                first = i;
            else
            {
                second = i;
                break;
            }
        }

        (values[first], values[second]) = (values[second], values[first]);
    }

    /// <summary>
    /// A 4×4 sliding puzzle is solvable when (inversions + blankRowFromBottom) is odd.
    /// </summary>
    internal static bool IsSolvable(int[] values)
    {
        int inversions = CountInversions(values);
        int blankIndex = Array.IndexOf(values, 0);
        int blankRow = blankIndex / Board.Size;
        int blankRowFromBottom = Board.Size - blankRow;

        return (inversions + blankRowFromBottom) % 2 != 0;
    }

    /// <summary>
    /// Counts the number of inversions — pairs (a, b) where a appears before b in
    /// the sequence and a > b, ignoring the empty tile (0).
    /// </summary>
    internal static int CountInversions(int[] values)
    {
        int inversions = 0;

        for (int i = 0; i < values.Length; i++)
        {
            if (values[i] == 0) continue;

            for (int j = i + 1; j < values.Length; j++)
            {
                if (values[j] == 0) continue;

                if (values[i] > values[j])
                    inversions++;
            }
        }

        return inversions;
    }

    private static Board FromFlatArray(int[] values)
    {
        var tiles = new int[Board.Size, Board.Size];

        for (int i = 0; i < values.Length; i++)
            tiles[i / Board.Size, i % Board.Size] = values[i];

        return new Board(tiles);
    }
}
