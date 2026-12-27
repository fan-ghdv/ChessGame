using ChessGame.Core.Models;

namespace ChessGame.Core.Game;

public static class ChessAI
{
    private static readonly Random Random = new Random();

    // =========================================================
    // PIECE VALUES
    // =========================================================

    private static int GetPieceValue(PieceType pieceType)
    {
        return pieceType switch
        {
            PieceType.Pawn => 100,
            PieceType.Knight => 320,
            PieceType.Bishop => 330,
            PieceType.Rook => 500,
            PieceType.Queen => 900,
            PieceType.King => 20000,
            _ => 0
        };
    }

    // =========================================================
    // GET EASY MOVE
    // =========================================================

    public static Move? GetRandomMove(
        ChessGame game,
        PieceColor color)
    {
        if (game.SideToMove != color)
            return null;

        List<Move> legalMoves = GetLegalMoves(game, color);

        if (legalMoves.Count == 0)
            return null;

        Move? bestMove = null;
        int bestScore = int.MinValue;

        foreach (Move move in legalMoves)
        {
            Piece? movingPiece = game.Board.GetPiece(move.From);

            if (movingPiece == null)
                continue;

            Piece? capturedPiece = game.Board.GetPiece(move.To);

            int score = 0;

            // -------------------------------------------------
            // CAPTURE VALUE
            // -------------------------------------------------

            if (capturedPiece != null)
            {
                score += GetPieceValue(capturedPiece.Type);
            }

            // -------------------------------------------------
            // PROMOTION
            // -------------------------------------------------

            bool isPromotion =
                movingPiece.Type == PieceType.Pawn &&
                PawnPromotion.CanPromote(move.To, color);

            if (isPromotion)
            {
                score += 800;
            }

            // -------------------------------------------------
            // MAKE SEARCH MOVE
            // -------------------------------------------------

            PieceType? promotionType =
                isPromotion
                    ? PieceType.Queen
                    : null;

            if (!game.TryMoveForSearch(
                    move,
                    color,
                    promotionType))
            {
                continue;
            }

            try
            {
                // -------------------------------------------------
                // POSITION EVALUATION
                // -------------------------------------------------

                score += EvaluatePosition(game, color);

                // -------------------------------------------------
                // CHECK BONUS
                // -------------------------------------------------

                if (CheckDetector.IsInCheck(
                        game.Board,
                        game.SideToMove))
                {
                    score += 35;
                }

                // -------------------------------------------------
                // CHECKMATE BONUS
                // -------------------------------------------------

                if (CheckmateDetector.IsCheckmate(
                        game.Board,
                        game.SideToMove))
                {
                    score += 100000;
                }

                // -------------------------------------------------
                // PIECE SAFETY
                // -------------------------------------------------

                Piece? pieceAtDestination =
                    game.Board.GetPiece(move.To);

                if (pieceAtDestination != null &&
                    pieceAtDestination.Type != PieceType.King)
                {
                    int attackerValue =
                        GetCheapestLegalAttackerValue(
                            game,
                            move.To,
                            game.SideToMove
                        );

                    if (attackerValue != int.MaxValue)
                    {
                        int movingValue =
                            GetPieceValue(
                                pieceAtDestination.Type
                            );

                        if (attackerValue < movingValue)
                        {
                            score -= movingValue * 55 / 100;
                        }
                        else
                        {
                            score -= movingValue * 20 / 100;
                        }
                    }
                }
            }
            finally
            {
                game.UndoSearchMove();
            }

            // -------------------------------------------------
            // SMALL RANDOM VARIATION
            // -------------------------------------------------

            score += Random.Next(0, 16);

            if (score > bestScore)
            {
                bestScore = score;
                bestMove = move;
            }
        }

        return bestMove;
    }

    // =========================================================
    // GET LEGAL MOVES
    // =========================================================

    private static List<Move> GetLegalMoves(
        ChessGame game,
        PieceColor color)
    {
        List<Move> legalMoves = new List<Move>();

        for (int fromRow = 0;
             fromRow < Board.Size;
             fromRow++)
        {
            for (int fromColumn = 0;
                 fromColumn < Board.Size;
                 fromColumn++)
            {
                Position from = new Position(
                    fromRow,
                    fromColumn
                );

                Piece? piece = game.Board.GetPiece(from);

                if (piece == null || piece.Color != color)
                    continue;

                for (int toRow = 0;
                     toRow < Board.Size;
                     toRow++)
                {
                    for (int toColumn = 0;
                         toColumn < Board.Size;
                         toColumn++)
                    {
                        Position to = new Position(
                            toRow,
                            toColumn
                        );

                        if (from == to)
                            continue;

                        Piece? target = game.Board.GetPiece(to);

                        if (target != null &&
                            target.Type == PieceType.King &&
                            target.Color != color)
                        {
                            continue;
                        }

                        Move move = new Move(from, to);

                        bool isPromotion =
                            piece.Type == PieceType.Pawn &&
                            PawnPromotion.CanPromote(to, color);

                        PieceType? promotionType =
                            isPromotion
                                ? PieceType.Queen
                                : null;

                        if (game.TryMoveForSearch(
                                move,
                                color,
                                promotionType))
                        {
                            legalMoves.Add(move);

                            game.UndoSearchMove();
                        }
                    }
                }
            }
        }

        return legalMoves;
    }

    // =========================================================
    // POSITION EVALUATION
    // =========================================================

    private static int EvaluatePosition(
        ChessGame game,
        PieceColor perspective)
    {
        int score = 0;

        for (int row = 0;
             row < Board.Size;
             row++)
        {
            for (int column = 0;
                 column < Board.Size;
                 column++)
            {
                Piece? piece = game.Board.GetPiece(
                    new Position(row, column)
                );

                if (piece == null)
                    continue;

                int value = GetPieceValue(piece.Type);

                int positionalBonus =
                    GetPositionBonus(
                        piece,
                        row,
                        column
                    );

                int pieceScore = value + positionalBonus;

                if (piece.Color == perspective)
                {
                    score += pieceScore;
                }
                else
                {
                    score -= pieceScore;
                }
            }
        }

        // -----------------------------------------------------
        // KING SAFETY
        // -----------------------------------------------------

        if (CheckDetector.IsInCheck(
                game.Board,
                perspective))
        {
            score -= 100;
        }

        PieceColor opponent =
            GetOpponent(perspective);

        if (CheckDetector.IsInCheck(
                game.Board,
                opponent))
        {
            score += 100;
        }

        return score;
    }

    // =========================================================
    // POSITION BONUS
    // =========================================================

    private static int GetPositionBonus(
        Piece piece,
        int row,
        int column)
    {
        int centerDistance =
            Math.Abs(row - 3) +
            Math.Abs(column - 3);

        int centerBonus =
            Math.Max(0, 6 - centerDistance);

        switch (piece.Type)
        {
            case PieceType.Pawn:
            {
                int advancement =
                    piece.Color == PieceColor.White
                        ? 6 - row
                        : row - 1;

                return advancement * 8 +
                       centerBonus * 2;
            }

            case PieceType.Knight:
                return centerBonus * 8;

            case PieceType.Bishop:
                return centerBonus * 5;

            case PieceType.Rook:
                return centerBonus * 2;

            case PieceType.Queen:
                return centerBonus * 2;

            case PieceType.King:
                return -centerBonus * 3;

            default:
                return 0;
        }
    }

    // =========================================================
    // FIND CHEAPEST LEGAL ATTACKER
    // =========================================================

    private static int GetCheapestLegalAttackerValue(
        ChessGame game,
        Position target,
        PieceColor attackerColor)
    {
        int cheapestValue = int.MaxValue;

        for (int row = 0;
             row < Board.Size;
             row++)
        {
            for (int column = 0;
                 column < Board.Size;
                 column++)
            {
                Position from = new Position(row, column);

                Piece? attacker = game.Board.GetPiece(from);

                if (attacker == null ||
                    attacker.Color != attackerColor)
                {
                    continue;
                }

                if (from == target)
                    continue;

                Move captureMove = new Move(from, target);

                PieceType? promotionType = null;

                if (attacker.Type == PieceType.Pawn &&
                    PawnPromotion.CanPromote(
                        target,
                        attackerColor))
                {
                    promotionType = PieceType.Queen;
                }

                if (game.TryMoveForSearch(
                        captureMove,
                        attackerColor,
                        promotionType))
                {
                    game.UndoSearchMove();

                    int value = GetPieceValue(attacker.Type);

                    if (value < cheapestValue)
                    {
                        cheapestValue = value;
                    }
                }
            }
        }

        return cheapestValue;
    }

    // =========================================================
    // OPPONENT
    // =========================================================

    private static PieceColor GetOpponent(PieceColor color)
    {
        return color == PieceColor.White
            ? PieceColor.Black
            : PieceColor.White;
    }

    // =========================================================
    // RNG MOVE
    // PURE RANDOM LEGAL MOVE SELECTION
    // =========================================================

    public static Move? GetRNGMove(
        ChessGame game,
        PieceColor color)
    {
        if (game.SideToMove != color)
            return null;

        List<Move> legalMoves = new List<Move>();

        for (int fromRow = 0;
             fromRow < Board.Size;
             fromRow++)
        {
            for (int fromColumn = 0;
                 fromColumn < Board.Size;
                 fromColumn++)
            {
                Position from = new Position(
                    fromRow,
                    fromColumn
                );

                Piece? piece = game.Board.GetPiece(from);

                if (piece == null ||
                    piece.Color != color)
                {
                    continue;
                }

                for (int toRow = 0;
                     toRow < Board.Size;
                     toRow++)
                {
                    for (int toColumn = 0;
                         toColumn < Board.Size;
                         toColumn++)
                    {
                        Position to = new Position(
                            toRow,
                            toColumn
                        );

                        if (from == to)
                            continue;

                        Piece? target = game.Board.GetPiece(to);

                        if (target != null &&
                            target.Type == PieceType.King &&
                            target.Color != color)
                        {
                            continue;
                        }

                        Move move = new Move(from, to);

                        bool isPromotion =
                            piece.Type == PieceType.Pawn &&
                            PawnPromotion.CanPromote(to, color);

                        PieceType? promotionType =
                            isPromotion
                                ? PieceType.Queen
                                : null;

                        if (game.TryMoveForSearch(
                                move,
                                color,
                                promotionType))
                        {
                            legalMoves.Add(move);

                            game.UndoSearchMove();
                        }
                    }
                }
            }
        }

        if (legalMoves.Count == 0)
            return null;

        return legalMoves[
            Random.Shared.Next(legalMoves.Count)
        ];
    }
}