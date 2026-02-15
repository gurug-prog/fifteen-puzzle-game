namespace FifteenPuzzle.Game;

/// <summary>
/// Represents a 4×4 sliding puzzle board with 15 numbered tiles and one empty space.
/// </summary>
public sealed class Board
{
    public const int Size = 4;
    public const int TileCount = Size * Size;
    private const int Empty = 0;

    private readonly int[,] _tiles;

    public Position EmptyPosition { get; private set; }
    public int MoveCount { get; private set; }

    public Board(int[,] tiles)
    {
        ArgumentNullException.ThrowIfNull(tiles);

        if (tiles.GetLength(0) != Size || tiles.GetLength(1) != Size)
            throw new ArgumentException($"Board must be {Size}×{Size}.", nameof(tiles));

        _tiles = (int[,])tiles.Clone();
        ValidateTiles();
        EmptyPosition = FindEmpty();
    }

    public int this[int row, int col]
    {
        get
        {
            ValidateBounds(row, col);
            return _tiles[row, col];
        }
    }

    /// <summary>
    /// Attempts to slide a tile in the given direction into the empty space.
    /// Returns true if the move was valid and executed.
    /// </summary>
    public bool TryMove(Direction direction)
    {
        var source = GetTileSourcePosition(direction);

        if (!IsInBounds(source))
            return false;

        SwapWithEmpty(source);
        MoveCount++;
        return true;
    }

    public bool IsSolved()
    {
        int expected = 1;

        for (int row = 0; row < Size; row++)
        {
            for (int col = 0; col < Size; col++)
            {
                if (row == Size - 1 && col == Size - 1)
                    return _tiles[row, col] == Empty;

                if (_tiles[row, col] != expected++)
                    return false;
            }
        }

        return true;
    }

    internal int[] ToFlatArray()
    {
        var flat = new int[TileCount];
        for (int i = 0; i < TileCount; i++)
            flat[i] = _tiles[i / Size, i % Size];
        return flat;
    }

    /// <summary>
    /// Determines which tile would slide into the empty space for a given direction.
    /// The tile comes from the opposite side — e.g. sliding "Up" pulls from below the blank.
    /// </summary>
    private Position GetTileSourcePosition(Direction direction) => direction switch
    {
        Direction.Up    => new Position(EmptyPosition.Row + 1, EmptyPosition.Col),
        Direction.Down  => new Position(EmptyPosition.Row - 1, EmptyPosition.Col),
        Direction.Left  => new Position(EmptyPosition.Row, EmptyPosition.Col + 1),
        Direction.Right => new Position(EmptyPosition.Row, EmptyPosition.Col - 1),
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };

    private void SwapWithEmpty(Position source)
    {
        _tiles[EmptyPosition.Row, EmptyPosition.Col] = _tiles[source.Row, source.Col];
        _tiles[source.Row, source.Col] = Empty;
        EmptyPosition = source;
    }

    private Position FindEmpty()
    {
        for (int row = 0; row < Size; row++)
            for (int col = 0; col < Size; col++)
                if (_tiles[row, col] == Empty)
                    return new Position(row, col);

        throw new InvalidOperationException("Board must contain an empty tile.");
    }

    private void ValidateTiles()
    {
        var seen = new HashSet<int>();

        for (int row = 0; row < Size; row++)
        {
            for (int col = 0; col < Size; col++)
            {
                int value = _tiles[row, col];

                if (value < 0 || value >= TileCount)
                    throw new ArgumentException($"Tile value {value} is out of valid range 0–{TileCount - 1}.");

                if (!seen.Add(value))
                    throw new ArgumentException($"Duplicate tile value: {value}.");
            }
        }
    }

    private static bool IsInBounds(Position pos) =>
        pos.Row >= 0 && pos.Row < Size && pos.Col >= 0 && pos.Col < Size;

    private static void ValidateBounds(int row, int col)
    {
        if (row < 0 || row >= Size || col < 0 || col >= Size)
            throw new ArgumentOutOfRangeException($"Position ({row}, {col}) is out of bounds.");
    }
}
