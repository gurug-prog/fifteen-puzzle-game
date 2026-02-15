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
