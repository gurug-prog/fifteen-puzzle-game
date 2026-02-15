using FifteenPuzzle.Game;
using FifteenPuzzle.IO;
using FifteenPuzzle.IO.Actions;
using NSubstitute;

namespace FifteenPuzzle.Tests;

public class ActionTests
{
    private readonly IRenderer _renderer = Substitute.For<IRenderer>();

    private static Board CreateBoard(int[,] tiles) => new(tiles);

    private static Board BoardWithEmptyInMiddle() => CreateBoard(new int[,]
    {
        {  1,  2,  3,  4 },
        {  5,  6,  0,  7 },
        {  8,  9, 10, 11 },
        { 12, 13, 14, 15 }
    });

    [Fact]
    public void MoveAction_WhenMoveSucceeds_ReturnsContinue()
    {
        var board = BoardWithEmptyInMiddle();
        var action = new MoveAction(Direction.Up, _renderer);

        var result = action.Execute(board);

        Assert.Equal(ActionResult.Continue, result);
        Assert.Equal(1, board.MoveCount);
    }

    [Fact]
    public void MoveAction_WhenMoveFails_ReturnsFailed_AndRendersMessage()
    {
        var board = CreateBoard(new int[,]
        {
            {  1,  2,  3,  4 },
            {  5,  6,  7,  8 },
            {  9, 10, 11, 12 },
            { 13, 14, 15,  0 }
        });
        var action = new MoveAction(Direction.Up, _renderer);

        var result = action.Execute(board);

        Assert.Equal(ActionResult.Failed, result);
        Assert.Equal(0, board.MoveCount);
        _renderer.Received().RenderMessage(Arg.Is<string>(m => m.Contains("Can't move")));
    }

    [Fact]
    public void QuitAction_ReturnsQuit_AndRendersMessage()
    {
        var board = BoardWithEmptyInMiddle();
        var action = new QuitAction(_renderer);

        var result = action.Execute(board);

        Assert.Equal(ActionResult.Quit, result);
        _renderer.Received().RenderMessage(Arg.Is<string>(m => m.Contains("Thanks for playing")));
    }

    [Fact]
    public void InvalidAction_ReturnsFailed_AndRendersMessage()
    {
        var board = BoardWithEmptyInMiddle();
        var action = new InvalidAction(_renderer);

        var result = action.Execute(board);

        Assert.Equal(ActionResult.Failed, result);
        _renderer.Received().RenderMessage(Arg.Is<string>(m => m.Contains("Invalid key")));
    }
}

public class ActionDispatcherTests
{
    private readonly IRenderer _renderer = Substitute.For<IRenderer>();

    [Theory]
    [InlineData(GameCommand.MoveUp)]
    [InlineData(GameCommand.MoveDown)]
    [InlineData(GameCommand.MoveLeft)]
    [InlineData(GameCommand.MoveRight)]
    public void Resolve_MoveCommands_ReturnsMoveAction(GameCommand command)
    {
        var dispatcher = new ActionDispatcher(_renderer);

        var action = dispatcher.Resolve(command);

        Assert.IsType<MoveAction>(action);
    }

    [Fact]
    public void Resolve_Quit_ReturnsQuitAction()
    {
        var dispatcher = new ActionDispatcher(_renderer);

        var action = dispatcher.Resolve(GameCommand.Quit);

        Assert.IsType<QuitAction>(action);
    }

    [Fact]
    public void Resolve_Invalid_ReturnsInvalidAction()
    {
        var dispatcher = new ActionDispatcher(_renderer);

        var action = dispatcher.Resolve(GameCommand.Invalid);

        Assert.IsType<InvalidAction>(action);
    }

    [Fact]
    public void Resolve_UnknownCommand_ReturnsFallbackInvalidAction()
    {
        var dispatcher = new ActionDispatcher(_renderer);

        var action = dispatcher.Resolve((GameCommand)999);

        Assert.IsType<InvalidAction>(action);
    }
}
