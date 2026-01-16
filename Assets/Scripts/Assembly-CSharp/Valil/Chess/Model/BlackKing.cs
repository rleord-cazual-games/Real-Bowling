using System;

namespace Valil.Chess.Model
{
	public sealed class BlackKing : BlackPiece, IKing
	{
		public override bool MightMove(Board board, int from, int to)
		{
			return base.MightMove(board, from, to) && ((Math.Abs(Board.Rank(from) - Board.Rank(to)) <= 1 && Math.Abs(Board.File(from) - Board.File(to)) <= 1) || CanCastleLong(board, from, to) || CanCastleShort(board, from, to));
		}

		public override bool Attacks(Board board, int from, int to)
		{
			return base.MightMove(board, from, to) && Math.Abs(Board.Rank(from) - Board.Rank(to)) <= 1 && Math.Abs(Board.File(from) - Board.File(to)) <= 1;
		}

		public bool CanCastleLong(Board board, int from, int to)
		{
			return from == 4 && to == 2 && board.Status.BlackCouldCastleLong && board.IsPathClear(0, 4) && !board.IsAttackedByWhite(4) && !board.IsAttackedByWhite(3) && !board.IsAttackedByWhite(2);
		}

		public bool CanCastleShort(Board board, int from, int to)
		{
			return from == 4 && to == 6 && board.Status.BlackCouldCastleShort && board.IsPathClear(4, 7) && !board.IsAttackedByWhite(4) && !board.IsAttackedByWhite(5) && !board.IsAttackedByWhite(6);
		}

		internal override Move GenerateMove(Board board, int from, int to)
		{
			Move move;
			if (CanCastleLong(board, from, to))
			{
				move = new CastlingMove(board.Status, 4, 2, new Move(board.Status, 0, 3));
				move.ChangeSideToMove();
				move.MakeBlackLongCastlingUnavail();
				move.MakeBlackShortCastlingUnavail();
				move.SetEnPassantTarget(null);
				move.IncrementPly();
				move.IncrementMoves();
				return move;
			}
			if (CanCastleShort(board, from, to))
			{
				move = new CastlingMove(board.Status, 4, 6, new Move(board.Status, 7, 5));
				move.ChangeSideToMove();
				move.MakeBlackLongCastlingUnavail();
				move.MakeBlackShortCastlingUnavail();
				move.SetEnPassantTarget(null);
				move.IncrementPly();
				move.IncrementMoves();
				return move;
			}
			move = base.GenerateMove(board, from, to);
			if (move != null)
			{
				move.MakeBlackLongCastlingUnavail();
				move.MakeBlackShortCastlingUnavail();
				return move;
			}
			return null;
		}
	}
}
