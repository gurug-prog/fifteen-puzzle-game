namespace FifteenPuzzle.IO;

/// <summary>
/// The outcome of executing a game action.
/// </summary>
public enum ActionResult
{
    /// <summary>The action was processed and the game loop continues normally.</summary>
    Continue,

    /// <summary>The player chose to quit.</summary>
    Quit,

    /// <summary>The action failed (e.g. invalid move) — loop continues but a message was shown.</summary>
    Failed
}
