using FifteenPuzzle.Game;
using FifteenPuzzle.IO;
using NSubstitute;

namespace FifteenPuzzle.Tests;

public class GameSessionTests
{
    private readonly IRenderer _renderer = Substitute.For<IRenderer>();
    private readonly IInputReader _inputReader = Substitute.For<IInputReader>();

    private GameSession CreateSession(Board board) =>
        new(board, _renderer, _inputReader);

    private static Board CreateAlmostSolvedBoard() =>
        new(new int[,]
        {
            {  1,  2,  3,  4 },
            {  5,  6,  7,  8 },
            {  9, 10, 11, 12 },
            { 13, 14,  0, 15 }
        });

    private void SetupCommands(params GameCommand[] commands)
    {
        var queue = new Queue<GameCommand>(commands);
        _inputReader.ReadCommand().Returns(_ => queue.Dequeue());
    }

    [Fact]
    public void Run_WhenQuitInput_EndsGameImmediately()
    {
        var board = CreateAlmostSolvedBoard();
        SetupCommands(GameCommand.Quit);

        CreateSession(board).Run();

        _renderer.Received(1).RenderBoard(board);
        _renderer.Received().RenderMessage(Arg.Is<string>(m => m.Contains("Thanks for playing")));
    }

    [Fact]
    public void Run_WhenInvalidInput_ShowsErrorAndContinues()
    {
        var board = CreateAlmostSolvedBoard();
        SetupCommands(GameCommand.Invalid, GameCommand.Quit);

        CreateSession(board).Run();

        _renderer.Received().RenderMessage(Arg.Is<string>(m => m.Contains("Invalid key")));
    }

    [Fact]
    public void Run_WhenFailedMove_ShowsCannotMoveMessage()
    {
        var board = new Board(new int[,]
        {
            {  1,  2,  3,  4 },
            {  5,  6,  7,  8 },
            {  9, 10, 11, 12 },
            { 13, 15, 14,  0 }
        });
        SetupCommands(GameCommand.MoveUp, GameCommand.Quit);

        CreateSession(board).Run();

        _renderer.Received().RenderMessage(Arg.Is<string>(m => m.Contains("Can't move")));
    }

    [Fact]
    public void Run_WhenSolvingMove_ShowsCongratulations()
    {
        var board = CreateAlmostSolvedBoard();
        SetupCommands(GameCommand.MoveLeft);

        CreateSession(board).Run();

        _renderer.Received(2).RenderBoard(board);
        _renderer.Received().RenderMessage(Arg.Is<string>(m => m.Contains("Congratulations")));
    }

    [Fact]
    public void Run_WhenMultipleMovesBeforeSolving_TracksCorrectMoveCount()
    {
        var board = new Board(new int[,]
        {
            {  1,  2,  3,  4 },
            {  5,  6,  7,  8 },
            {  9, 10,  0, 12 },
            { 13, 14, 11, 15 }
        });
        SetupCommands(GameCommand.MoveUp, GameCommand.MoveLeft);

        CreateSession(board).Run();

        Assert.Equal(2, board.MoveCount);
        _renderer.Received().RenderMessage(Arg.Is<string>(m => m.Contains("2 moves")));
    }
}
