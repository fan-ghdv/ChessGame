# ChessGame
A desktop chess game developed in C# using .NET and Avalonia UI.

The project implements the core rules of chess, including piece movement, captures, check, checkmate, stalemate, castling, en passant, and pawn promotion.

## Features

* Complete chess board and piece system
* Legal piece movement
* Captures
* Check detection
* Checkmate detection
* Stalemate detection
* Castling
* En passant
* Pawn promotion
* Move validation
* Chess AI
* Multiple game modes
* Automated unit tests

## Technologies

* C#
* .NET 8
* Avalonia UI
* xUnit
* Visual Studio Code

## Requirements

* .NET 8 SDK
* Windows, macOS, or Linux

## Architecture

The project separates the chess game logic from the user interface.

The core game logic contains:

* Board representation
* Chess pieces
* Positions
* Move validation
* Attack detection
* Game-state detection
* AI logic

Avalonia is used for the desktop user interface.

This separation makes the game logic easier to test and maintain.

## Testing

The project uses xUnit for automated testing.

Example test areas include:

* Pawn movement
* Knight movement
* Bishop movement
* Rook movement
* Queen movement
* King movement
* Blocked pieces
* Attack detection
* Chess rules

## License

This project is licensed under the MIT License.

See the [LICENSE](LICENSE) file for details.

