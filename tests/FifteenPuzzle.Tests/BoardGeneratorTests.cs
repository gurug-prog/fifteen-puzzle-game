using FifteenPuzzle.Game;

namespace FifteenPuzzle.Tests;

public class BoardGeneratorTests
{
    [Fact]
    public void Generate_ProducesSolvableBoard()
    {
        var generator = new BoardGenerator(new Random(42));
        var board = generator.Generate();
        var flat = board.ToFlatArray();

        Assert.True(BoardGenerator.IsSolvable(flat));
    }

    [Fact]
    public void Generate_MultipleTimes_AlwaysProducesSolvableBoards()
    {
        var generator = new BoardGenerator(new Random(123));

        for (int i = 0; i < 100; i++)
        {
            var board = generator.Generate();
            var flat = board.ToFlatArray();

            Assert.True(BoardGenerator.IsSolvable(flat), $"Board #{i} was not solvable.");
        }
    }

    [Fact]
    public void Generate_BoardContainsAllTileValues()
    {
        var generator = new BoardGenerator(new Random(42));
        var board = generator.Generate();
        var flat = board.ToFlatArray();

        var sorted = flat.Order().ToArray();
        var expected = Enumerable.Range(0, Board.TileCount).ToArray();

        Assert.Equal(expected, sorted);
    }

    [Fact]
    public void Generate_DifferentSeeds_ProduceDifferentBoards()
    {
        var board1 = new BoardGenerator(new Random(1)).Generate();
        var board2 = new BoardGenerator(new Random(2)).Generate();

        Assert.NotEqual(board1.ToFlatArray(), board2.ToFlatArray());
    }

    [Fact]
    public void IsSolvable_SolvedState_ReturnsTrue()
    {
        int[] solved = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 0];

        Assert.True(BoardGenerator.IsSolvable(solved));
    }

    [Fact]
    public void IsSolvable_ClassicUnsolvable_ReturnsFalse()
    {
        // 14 and 15 swapped — the classic unsolvable configuration
        int[] unsolvable = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 15, 14, 0];

        Assert.False(BoardGenerator.IsSolvable(unsolvable));
    }

    [Fact]
    public void IsSolvable_KnownSolvableConfiguration_ReturnsTrue()
    {
        // A shuffled but solvable configuration
        int[] solvable = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 0, 13, 14, 15, 12];
        // Inversions: 3 (15>12, 14>12, 13>12 — wait let me recount)
        // Actually: 0 is at index 11 (row 2, col 3). Row from bottom = 4-2 = 2.
        // Values without 0: 1,2,3,4,5,6,7,8,9,10,11,13,14,15,12
        // Inversions: (13,12), (14,12), (15,12) = 3
        // 3 + 2 = 5 (odd) → solvable

        Assert.True(BoardGenerator.IsSolvable(solvable));
    }

    [Fact]
    public void CountInversions_SolvedState_ReturnsZero()
    {
        int[] solved = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 0];

        Assert.Equal(0, BoardGenerator.CountInversions(solved));
    }

    [Fact]
    public void CountInversions_SingleSwap_ReturnsOne()
    {
        int[] oneInversion = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 15, 14, 0];

        Assert.Equal(1, BoardGenerator.CountInversions(oneInversion));
    }

    [Fact]
    public void CountInversions_ReverseSorted_ReturnsMaxInversions()
    {
        int[] reversed = [15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1, 0];
        // 15 non-zero values in descending order: C(15,2) = 105 inversions
        Assert.Equal(105, BoardGenerator.CountInversions(reversed));
    }

    [Fact]
    public void CountInversions_IgnoresEmptyTile()
    {
        // 0 at front, then sorted → 0 inversions (0 is ignored)
        int[] values = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15];

        Assert.Equal(0, BoardGenerator.CountInversions(values));
    }

    [Fact]
    public void EnsureSolvable_FixesUnsolvableConfiguration()
    {
        int[] unsolvable = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 15, 14, 0];
        Assert.False(BoardGenerator.IsSolvable(unsolvable));

        BoardGenerator.EnsureSolvable(unsolvable);

        Assert.True(BoardGenerator.IsSolvable(unsolvable));
    }

    [Fact]
    public void EnsureSolvable_PreservesSolvableConfiguration()
    {
        int[] solvable = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 0];
        var original = solvable.ToArray();

        BoardGenerator.EnsureSolvable(solvable);

        Assert.Equal(original, solvable); // unchanged
    }

    [Fact]
    public void EnsureSolvable_ResultContainsAllValues()
    {
        int[] unsolvable = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 15, 14, 0];

        BoardGenerator.EnsureSolvable(unsolvable);

        var sorted = unsolvable.Order().ToArray();
        var expected = Enumerable.Range(0, Board.TileCount).ToArray();
        Assert.Equal(expected, sorted);
    }
}
