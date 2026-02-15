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
    public void MoveAction_WhenMoveFails_ReturnsFailedAndRendersMessage()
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
    public void QuitAction_WhenExecuted_ReturnsQuitAndRendersMessage()
    {
        var board = BoardWithEmptyInMiddle();
        var action = new QuitAction(_renderer);

        var result = action.Execute(board);

        Assert.Equal(ActionResult.Quit, result);
        _renderer.Received().RenderMessage(Arg.Is<string>(m => m.Contains("Thanks for playing")));
    }

    [Fact]
    public void InvalidAction_WhenExecuted_ReturnsFailedAndRendersMessage()
    {
        var board = BoardWithEmptyInMiddle();
        var action = new InvalidAction(_renderer);

        var result = action.Execute(board);

        Assert.Equal(ActionResult.Failed, result);
        _renderer.Received().RenderMessage(Arg.Is<string>(m => m.Contains("Invalid key")));
    }
}
