# 15 Puzzle

A terminal-based implementation of the classic [15 Puzzle](https://en.wikipedia.org/wiki/15_puzzle) sliding tile game, built with .NET 10.

```
  ╔════╦════╦════╦════╗
  ║  1 ║  2 ║  3 ║  4 ║
  ╠════╬════╬════╬════╣
  ║  5 ║  6 ║  7 ║  8 ║
  ╠════╬════╬════╬════╣
  ║  9 ║    ║ 10 ║ 11 ║
  ╠════╬════╬════╬════╣
  ║ 12 ║ 13 ║ 14 ║ 15 ║
  ╚════╩════╩════╩════╝
```

## How to Play

Slide numbered tiles into the empty space to arrange them in order from 1 to 15 (left-to-right, top-to-bottom) with the empty space at the bottom-right corner.

**Controls:**
- **W / ↑** — Slide tile up
- **A / ←** — Slide tile left
- **S / ↓** — Slide tile down
- **D / →** — Slide tile right
- **Q / Esc** — Quit

## Run

### With `dotnet run`

```bash
dotnet run --project src/FifteenPuzzle
```

### With Docker

```bash
docker build -t fifteen-puzzle .
docker run -it fifteen-puzzle
```

## Test

```bash
dotnet test
```

### With Docker

```bash
docker build -f Dockerfile.test -t fifteen-puzzle-tests .
docker run fifteen-puzzle-tests
```

## Project Structure

```
├── src/FifteenPuzzle/
│   ├── Game/               # Domain logic (Board, BoardGenerator, Direction, Position)
│   ├── IO/                 # Presentation & input abstractions
│   │   ├── Actions/        # Command pattern (MoveAction, QuitAction, InvalidAction)
│   │   ├── ActionDispatcher.cs
│   │   └── ...
│   ├── GameSession.cs      # Game loop orchestrator
│   ├── ServiceRegistration.cs  # DI container configuration
│   └── Program.cs          # Entry point
├── tests/FifteenPuzzle.Tests/
│   ├── BoardTests.cs
│   ├── BoardGeneratorTests.cs
│   ├── ActionTests.cs
│   └── GameSessionTests.cs
├── Dockerfile              # Game image (runtime only)
└── Dockerfile.test         # Test runner image
```

## Design

- **Separation of concerns** — Game logic (`Board`, `BoardGenerator`) knows nothing about rendering or input. The `GameSession` orchestrates them through `IRenderer` and `IInputReader` interfaces.
- **Command pattern** — Each player input maps to an `IGameAction` implementation (`MoveAction`, `QuitAction`, `InvalidAction`). The `ActionDispatcher` resolves commands to actions, eliminating switch statements from the game loop.
- **Dependency injection** — `Microsoft.Extensions.DependencyInjection` wires all components. `ServiceRegistration` keeps container config in one place.
- **Testability** — All dependencies are injected. Tests use NSubstitute for mocking interfaces.
- **Correct shuffle** — Board generation uses Fisher-Yates shuffle with a solvability check based on inversion counting, guaranteeing every generated puzzle is solvable.
