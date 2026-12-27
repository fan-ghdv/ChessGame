using ChessGame.Core.Models;

namespace ChessGame.Core.Game;

public static class ChessAINormal
{
    // =========================================================
    // SETTINGS
    // =========================================================

    private const int SearchDepth = 2;

    private const int CheckmateScore = 1000000;

    private const int Infinity = 2000000;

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
    // GET MOVE
    // =========================================================

    public static Move? GetMove(
        ChessGame game,
        PieceColor color)
    {
        if (game.SideToMove != color)
            return null;

        List<Move> legalMoves = GetLegalMoves(
            game,
            color
        );

        if (legalMoves.Count == 0)
            return null;

        legalMoves = OrderMoves(
            game,
            legalMoves,
            color
        );

        Move? bestMove = null;

        int bestScore = -Infinity;

        int alpha = -Infinity;
        int beta = Infinity;

        // =====================================================
        // SEARCH ROOT MOVES
        // =====================================================

        foreach (Move move in legalMoves)
        {
            Piece? movingPiece =
                game.Board.GetPiece(move.From);

            if (movingPiece == null)
                continue;

            PieceType? promotionType =
                IsPromotion(movingPiece, move, color)
                    ? PieceType.Queen
                    : null;

            if (!game.TryMoveForSearch(
                    move,
                    color,
                    promotionType))
            {
                continue;
            }

            int score;

            try
            {
                score = Search(
                    game,
                    SearchDepth - 1,
                    alpha,
                    beta,
                    color
                );
            }
            finally
            {
                game.UndoSearchMove();
            }

            score += Random.Next(0, 3);

            if (score > bestScore)
            {
                bestScore = score;
                bestMove = move;
            }

            alpha = Math.Max(alpha, bestScore);
        }

        return bestMove;
    }

    // =========================================================
    // MINIMAX + ALPHA-BETA
    // =========================================================

    private static int Search(
        ChessGame game,
        int depth,
        int alpha,
        int beta,
        PieceColor aiColor)
    {
        // =====================================================
        // CHECK TERMINAL STATE
        // =====================================================

        PieceColor currentColor = game.SideToMove;

        bool isCheck = CheckDetector.IsInCheck(
            game.Board,
            currentColor
        );

        List<Move> legalMoves = GetLegalMoves(
            game,
            currentColor
        );

        // =====================================================
        // CHECKMATE / STALEMATE
        // =====================================================

        if (legalMoves.Count == 0)
        {
            if (isCheck)
            {
                if (currentColor == aiColor)
                {
                    return -CheckmateScore;
                }

                return CheckmateScore;
            }

            return 0;
        }

        legalMoves = OrderMoves(
            game,
            legalMoves,
            currentColor
        );

        // =====================================================
        // DEPTH LIMIT
        // =====================================================

        if (depth <= 0)
        {
            return EvaluatePosition(
                game,
                aiColor
            );
        }

        // =====================================================
        // MAXIMIZING PLAYER
        // =====================================================

        if (currentColor == aiColor)
        {
            int maxScore = -Infinity;

            foreach (Move move in legalMoves)
            {
                Piece? movingPiece =
                    game.Board.GetPiece(move.From);

                if (movingPiece == null)
                    continue;

                PieceType? promotionType =
                    IsPromotion(movingPiece, move, currentColor)
                        ? PieceType.Queen
                        : null;

                if (!game.TryMoveForSearch(
                        move,
                        currentColor,
                        promotionType))
                {
                    continue;
                }

                int score;

                try
                {
                    score = Search(
                        game,
                        depth - 1,
                        alpha,
                        beta,
                        aiColor
                    );
                }
                finally
                {
                    game.UndoSearchMove();
                }

                maxScore = Math.Max(maxScore, score);

                alpha = Math.Max(alpha, maxScore);

                // -------------------------------------------------
                // ALPHA-BETA PRUNING
                // -------------------------------------------------

                if (beta <= alpha)
                    break;
            }

            return maxScore;
        }

        // =====================================================
        // MINIMIZING PLAYER
        // =====================================================

        else
        {
            int minScore = Infinity;

            foreach (Move move in legalMoves)
            {
                Piece? movingPiece =
                    game.Board.GetPiece(move.From);

                if (movingPiece == null)
                    continue;

                PieceType? promotionType =
                    IsPromotion(movingPiece, move, currentColor)
                        ? PieceType.Queen
                        : null;

                if (!game.TryMoveForSearch(
                        move,
                        currentColor,
                        promotionType))
                {
                    continue;
                }

                int score;

                try
                {
                    score = Search(
                        game,
                        depth - 1,
                        alpha,
                        beta,
                        aiColor
                    );
                }
                finally
                {
                    game.UndoSearchMove();
                }

                minScore = Math.Min(minScore, score);

                beta = Math.Min(beta, minScore);

                // -------------------------------------------------
                // ALPHA-BETA PRUNING
                // -------------------------------------------------

                if (beta <= alpha)
                    break;
            }

            return minScore;
        }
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

                        // Never capture the opponent's King.
                        if (target != null &&
                            target.Type == PieceType.King &&
                            target.Color != color)
                        {
                            continue;
                        }

                        Move move = new Move(from, to);

                        PieceType? promotionType =
                            IsPromotion(piece, move, color)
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
    // PROMOTION CHECK
    // =========================================================

    private static bool IsPromotion(
        Piece piece,
        Move move,
        PieceColor color)
    {
        return piece.Type == PieceType.Pawn &&
               PawnPromotion.CanPromote(
                   move.To,
                   color
               );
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

                int positionBonus =
                    GetPositionBonus(
                        piece,
                        row,
                        column
                    );

                int pieceScore = value + positionBonus;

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

        // =====================================================
        // KING SAFETY
        // =====================================================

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
            Math.Min(
                Math.Abs(row - 3),
                Math.Abs(row - 4)
            )
            +
            Math.Min(
                Math.Abs(column - 3),
                Math.Abs(column - 4)
            );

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

                int score =
                    advancement * 8;

                if (column == 3 || column == 4)
                {
                    score += advancement * 10;
                }

                score += centerBonus * 2;

                if (advancement >= 4)
                {
                    score += 25;
                }

                return score;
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
            {
                int homeRow =
                    piece.Color == PieceColor.White
                        ? 7
                        : 0;

                int score =
                    -centerBonus * 3;

                if (row == homeRow &&
                    (column == 2 || column == 6))
                {
                    score += 30;
                }

                return score;
            }

            default:
                return 0;
        }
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
    // MOVE ORDERING
    // =========================================================

    private static List<Move> OrderMoves(
        ChessGame game,
        List<Move> moves,
        PieceColor color)
    {
        return moves
            .OrderByDescending(move =>
            {
                Piece? movingPiece =
                    game.Board.GetPiece(move.From);

                Piece? capturedPiece =
                    game.Board.GetPiece(move.To);

                if (movingPiece == null)
                    return int.MinValue;

                int score = 0;

                if (capturedPiece != null)
                {
                    score +=
                        GetPieceValue(capturedPiece.Type) * 10 -
                        GetPieceValue(movingPiece.Type);
                }

                if (IsPromotion(movingPiece, move, color))
                {
                    score += 9000;
                }

                score += GetPositionBonus(
                    movingPiece,
                    move.To.Row,
                    move.To.Column
                );

                return score;
            })
            .ToList();
    }
}