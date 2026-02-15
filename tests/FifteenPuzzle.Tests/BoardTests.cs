using FifteenPuzzle.Game;

namespace FifteenPuzzle.Tests;

public class BoardTests
{
    private static Board CreateBoard(int[,] tiles) => new Board(tiles);

    private static readonly int[,] SolvedTiles =
    {
        {  1,  2,  3,  4 },
        {  5,  6,  7,  8 },
        {  9, 10, 11, 12 },
        { 13, 14, 15,  0 }
    };

    [Fact]
    public void Constructor_WhenCreated_SetsCorrectTileValues()
    {
        var board = CreateBoard(SolvedTiles);

        Assert.Equal(1, board[0, 0]);
        Assert.Equal(15, board[3, 2]);
        Assert.Equal(0, board[3, 3]);
    }

    [Fact]
    public void Constructor_WhenCreated_IdentifiesEmptyPosition()
    {
        var board = CreateBoard(SolvedTiles);

        Assert.Equal(new Position(3, 3), board.EmptyPosition);
    }

    [Fact]
    public void Constructor_WhenEmptyInMiddle_FindsCorrectPosition()
    {
        var tiles = new int[,]
        {
            {  1,  2,  3,  4 },
            {  5,  0,  6,  7 },
            {  8,  9, 10, 11 },
            { 12, 13, 14, 15 }
        };

        var board = CreateBoard(tiles);

        Assert.Equal(new Position(1, 1), board.EmptyPosition);
    }

    [Fact]
    public void Constructor_WhenInvalidDimensionsPassed_Throws()
    {
        var tiles = new int[3, 3];

        Assert.Throws<ArgumentException>(() => CreateBoard(tiles));
    }

    [Fact]
    public void Constructor_WhenDuplicateValuesPassed_Throws()
    {
        var tiles = new int[,]
        {
            { 1, 1, 3, 4 },
            { 5, 6, 7, 8 },
            { 9, 10, 11, 12 },
            { 13, 14, 15, 0 }
        };

        Assert.Throws<ArgumentException>(() => CreateBoard(tiles));
    }

    [Fact]
    public void Constructor_WhenValueIsOutOfRange_Throws()
    {
        var tiles = new int[,]
        {
            { 1, 2, 3, 4 },
            { 5, 6, 7, 8 },
            { 9, 10, 11, 12 },
            { 13, 14, 16, 0 }
        };

        Assert.Throws<ArgumentException>(() => CreateBoard(tiles));
    }

    [Fact]
    public void Constructor_WhenInputTilesMutated_BoardShouldBeUnaffected()
    {
        var tiles = (int[,])SolvedTiles.Clone();
        var board = CreateBoard(tiles);

        tiles[0, 0] = 99;

        Assert.NotEqual(tiles[0, 0], board[0, 0]);
    }

    [Fact]
    public void IsSolved_WhenSolvedBoard_ReturnsTrue()
    {
        var board = CreateBoard(SolvedTiles);

        Assert.True(board.IsSolved());
    }

    [Fact]
    public void IsSolved_WhenUnsolvedBoard_ReturnsFalse()
    {
        var tiles = new int[,]
        {
            {  1,  2,  3,  4 },
            {  5,  6,  7,  8 },
            {  9, 10, 11, 12 },
            { 13, 15, 14,  0 }
        };

        var board = CreateBoard(tiles);

        Assert.False(board.IsSolved());
    }

    [Fact]
    public void IsSolved_WhenEmptyNotAtBottomRight_ReturnsFalse()
    {
        var tiles = new int[,]
        {
            {  1,  2,  3,  4 },
            {  5,  6,  7,  8 },
            {  9, 10, 11,  0 },
            { 13, 14, 15, 12 }
        };

        var board = CreateBoard(tiles);

        Assert.False(board.IsSolved());
    }

    [Fact]
    public void TryMove_WhenDirectionIsUp_SlidesTileUpIntoEmptySpace()
    {
        var board = CreateBoard(new int[,]
        {
            {  1,  2,  3,  4 },
            {  5,  6,  0,  7 },
            {  8,  9, 10, 11 },
            { 12, 13, 14, 15 }
        });

        bool result = board.TryMove(Direction.Up);

        Assert.True(result);
        Assert.Equal(10, board[1, 2]);
        Assert.Equal(0, board[2, 2]);
        Assert.Equal(new Position(2, 2), board.EmptyPosition);
    }

    [Fact]
    public void TryMove_WhenDirectionIsDown_SlidesTileDownIntoEmptySpace()
    {
        var board = CreateBoard(new int[,]
        {
            {  1,  2,  3,  4 },
            {  5,  6,  0,  7 },
            {  8,  9, 10, 11 },
            { 12, 13, 14, 15 }
        });

        bool result = board.TryMove(Direction.Down);

        Assert.True(result);
        Assert.Equal(3, board[1, 2]);
        Assert.Equal(0, board[0, 2]);
        Assert.Equal(new Position(0, 2), board.EmptyPosition);
    }

    [Fact]
    public void TryMove_WhenDirectionIsLeft_SlidesTileLeftIntoEmptySpace()
    {
        var tiles = new int[,]
        {
            {  1,  2,  3,  4 },
            {  5,  6,  0,  7 },
            {  8,  9, 10, 11 },
            { 12, 13, 14, 15 }
        };

        var board = CreateBoard(tiles);

        bool result = board.TryMove(Direction.Left);

        Assert.True(result);
        Assert.Equal(7, board[1, 2]);
        Assert.Equal(0, board[1, 3]);
        Assert.Equal(new Position(1, 3), board.EmptyPosition);
    }

    [Fact]
    public void TryMove_WhenDirectionIsRight_SlidesTileRightIntoEmptySpace()
    {
        var board = CreateBoard(new int[,]
        {
            {  1,  2,  3,  4 },
            {  5,  6,  0,  7 },
            {  8,  9, 10, 11 },
            { 12, 13, 14, 15 }
        });

        bool result = board.TryMove(Direction.Right);

        Assert.True(result);
        Assert.Equal(6, board[1, 2]);
        Assert.Equal(0, board[1, 1]);
        Assert.Equal(new Position(1, 1), board.EmptyPosition);
    }

    [Fact]
    public void TryMove_WhenMoveIsOutOfBounds_ReturnsFalse()
    {
        var board = CreateBoard(new int[,]
        {
            {  1,  2,  0,  4 },
            {  5,  6,  3,  7 },
            {  8,  9, 10, 11 },
            { 12, 13, 14, 15 }
        });

        Assert.False(board.TryMove(Direction.Down));
    }

    [Fact]
    public void TryMove_WhenDirectionIsDownOrRightAndEmptyAtTopLeft_ReturnsFalse()
    {
        var board = CreateBoard(new int[,]
        {
            {  0,  1,  2,  3 },
            {  4,  5,  6,  7 },
            {  8,  9, 10, 11 },
            { 12, 13, 14, 15 }
        });

        Assert.False(board.TryMove(Direction.Down));
        Assert.False(board.TryMove(Direction.Right));
    }

    [Fact]
    public void TryMove_WhenMoveIsSuccessful_IncrementsCounter()
    {
        var board = CreateBoard(new int[,]
        {
            {  1,  2,  3,  4 },
            {  5,  6,  0,  7 },
            {  8,  9, 10, 11 },
            { 12, 13, 14, 15 }
        });

        Assert.Equal(0, board.MoveCount);

        board.TryMove(Direction.Up);
        Assert.Equal(1, board.MoveCount);

        board.TryMove(Direction.Left);
        Assert.Equal(2, board.MoveCount);
    }

    [Fact]
    public void TryMove_WhenMoveIsNotSuccessful_DoesNotIncrementCounter()
    {
        var board = CreateBoard(new int[,]
        {
            {  1,  2,  0,  4 },
            {  5,  6,  3,  7 },
            {  8,  9, 10, 11 },
            { 12, 13, 14, 15 }
        });

        var beforeMoveCount = board.MoveCount;
        board.TryMove(Direction.Down);
        var afterMoveCount = board.MoveCount;

        Assert.Equal(beforeMoveCount, afterMoveCount);
    }

    [Fact]
    public void TryMove_WhenBoardIsAlmostSolved_Solves()
    {
        var board = CreateBoard(new int[,]
        {
            {  1,  2,  3,  4 },
            {  5,  6,  7,  8 },
            {  9, 10, 11, 12 },
            { 13, 14,  0, 15 }
        });

        var isNotSolved = board.IsSolved();
        var moved = board.TryMove(Direction.Left);

        Assert.False(isNotSolved);
        Assert.True(moved);
        Assert.True(board.IsSolved());
        Assert.Equal(1, board.MoveCount);
    }

    [Fact]
    public void ToFlatArray_ReturnsRowMajorOrder()
    {
        var board = CreateBoard(SolvedTiles);
        var flat = board.ToFlatArray();

        int[] expected = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 0];
        Assert.Equal(expected, flat);
    }

    [Fact]
    public void Indexer_WhenOutOfBounds_Throws()
    {
        var board = CreateBoard(SolvedTiles);

        Assert.Throws<ArgumentOutOfRangeException>(() => board[-1, 0]);
        Assert.Throws<ArgumentOutOfRangeException>(() => board[0, 4]);
        Assert.Throws<ArgumentOutOfRangeException>(() => board[4, 0]);
    }
}
