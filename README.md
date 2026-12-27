# ChessGame

A desktop chess game developed with **C#**, **.NET 8**, and **Avalonia UI**.

ChessGame is a desktop application featuring traditional chess rules, multiple game modes, several AI difficulty levels, customizable board themes, and an achievement system.

## Features

### Chess Gameplay
- Complete chess board and piece system
- Legal piece movement and move validation
- Piece captures
- Check and checkmate detection
- Stalemate detection
- Castling
- En passant
- Pawn promotion
- King safety validation

### Game Modes
- Play against AI
- Local two-player mode
- Five AI difficulty levels:
  - RNG (Random Number Generator)
  - Easy
  - Normal
  - Hard
  - AI (Absolutely Impossible)

### Customization
- Multiple board color themes
- Unlockable board themes
- Show Legal Moves toggle
- Sound Effects toggle

### Additional Features
- Undo move
- New Game
- Fullscreen mode
- Captured piece display
- Check highlighting
- Achievement system

## Technologies

- C#
- .NET 8
- Avalonia UI
- xUnit
- Visual Studio Code

## Project Architecture

The solution separates the chess game logic from the desktop user interface.

### ChessGame.Core
- Board representation
- Chess pieces and positions
- Move validation
- Attack detection
- Game-state detection
- Chess AI

### ChessGame.Avalonia
- Desktop user interface
- Chess board rendering
- Game controls
- AI difficulty selection
- Board theme customization
- Sound effects

### ChessGame.Tests
- Automated unit tests
- Chess movement validation
- Chess rule verification

## Download

Download the latest Windows desktop version from the [Releases](../../releases) page.

Extract the downloaded ZIP file and launch `ChessGame.Avalonia.exe` to play.

## License

This project is licensed under the MIT License.

See the [LICENSE](LICENSE) file for details.
