using FifteenPuzzle.Game;

namespace FifteenPuzzle.Tests;

public class BoardGeneratorTests
{
    [Fact]
    public void Generate_WhenCalled_ProducesSolvableBoard()
    {
        var generator = new BoardGenerator(new Random(42));
        var board = generator.Generate();
        var flat = board.ToFlatArray();

        Assert.True(BoardGenerator.IsSolvable(flat));
    }

    [Fact]
    public void Generate_WhenCalledMultipleTimes_AlwaysProducesSolvableBoards()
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
    public void Generate_WhenCalled_ContainsAllTileValues()
    {
        var generator = new BoardGenerator(new Random(42));
        var board = generator.Generate();
        var flat = board.ToFlatArray();

        var sorted = flat.Order().ToArray();
        var expected = Enumerable.Range(0, Board.TileCount).ToArray();

        Assert.Equal(expected, sorted);
    }

    [Fact]
    public void Generate_WhenDifferentSeeds_ProduceDifferentBoards()
    {
        var board1 = new BoardGenerator(new Random(1)).Generate();
        var board2 = new BoardGenerator(new Random(2)).Generate();

        Assert.NotEqual(board1.ToFlatArray(), board2.ToFlatArray());
    }

    [Fact]
    public void IsSolvable_WhenSolvedState_ReturnsTrue()
    {
        int[] solved = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 0];

        Assert.True(BoardGenerator.IsSolvable(solved));
    }

    [Fact]
    public void IsSolvable_WhenClassicUnsolvable_ReturnsFalse()
    {
        int[] unsolvable = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 15, 14, 0];

        Assert.False(BoardGenerator.IsSolvable(unsolvable));
    }

    [Fact]
    public void IsSolvable_WhenKnownSolvableConfiguration_ReturnsTrue()
    {
        int[] solvable = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 0, 13, 14, 15, 12];

        Assert.True(BoardGenerator.IsSolvable(solvable));
    }

    [Fact]
    public void CountInversions_WhenSolvedState_ReturnsZero()
    {
        int[] solved = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 0];

        Assert.Equal(0, BoardGenerator.CountInversions(solved));
    }

    [Fact]
    public void CountInversions_WhenSingleSwap_ReturnsOne()
    {
        int[] oneInversion = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 15, 14, 0];

        Assert.Equal(1, BoardGenerator.CountInversions(oneInversion));
    }

    [Fact]
    public void CountInversions_WhenReverseSorted_ReturnsMaxInversions()
    {
        int[] reversed = [15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1, 0];

        Assert.Equal(105, BoardGenerator.CountInversions(reversed));
    }

    [Fact]
    public void CountInversions_WhenEmptyTilePresent_IgnoresIt()
    {
        int[] values = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15];

        Assert.Equal(0, BoardGenerator.CountInversions(values));
    }

    [Fact]
    public void EnsureSolvable_WhenUnsolvable_FixesConfiguration()
    {
        int[] unsolvable = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 15, 14, 0];
        Assert.False(BoardGenerator.IsSolvable(unsolvable));

        BoardGenerator.EnsureSolvable(unsolvable);

        Assert.True(BoardGenerator.IsSolvable(unsolvable));
    }

    [Fact]
    public void EnsureSolvable_WhenAlreadySolvable_PreservesConfiguration()
    {
        int[] solvable = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 0];
        var original = solvable.ToArray();

        BoardGenerator.EnsureSolvable(solvable);

        Assert.Equal(original, solvable);
    }

    [Fact]
    public void EnsureSolvable_WhenApplied_ResultContainsAllValues()
    {
        int[] unsolvable = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 15, 14, 0];

        BoardGenerator.EnsureSolvable(unsolvable);

        var sorted = unsolvable.Order().ToArray();
        var expected = Enumerable.Range(0, Board.TileCount).ToArray();
        Assert.Equal(expected, sorted);
    }
}
