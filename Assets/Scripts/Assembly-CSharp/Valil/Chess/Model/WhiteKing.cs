using System;

namespace Valil.Chess.Model
{
	public sealed class WhiteKing : WhitePiece, IKing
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
			return from == 60 && to == 58 && board.Status.WhiteCouldCastleLong && board.IsPathClear(56, 60) && !board.IsAttackedByBlack(60) && !board.IsAttackedByBlack(59) && !board.IsAttackedByBlack(58);
		}

		public bool CanCastleShort(Board board, int from, int to)
		{
			return from == 60 && to == 62 && board.Status.WhiteCouldCastleShort && board.IsPathClear(60, 63) && !board.IsAttackedByBlack(60) && !board.IsAttackedByBlack(61) && !board.IsAttackedByBlack(62);
		}

		internal override Move GenerateMove(Board board, int from, int to)
		{
			Move move;
			if (CanCastleLong(board, from, to))
			{
				move = new CastlingMove(board.Status, 60, 58, new Move(board.Status, 56, 59));
				move.ChangeSideToMove();
				move.MakeWhiteLongCastlingUnavail();
				move.MakeWhiteShortCastlingUnavail();
				move.SetEnPassantTarget(null);
				move.IncrementPly();
				return move;
			}
			if (CanCastleShort(board, from, to))
			{
				move = new CastlingMove(board.Status, 60, 62, new Move(board.Status, 63, 61));
				move.ChangeSideToMove();
				move.MakeWhiteLongCastlingUnavail();
				move.MakeWhiteShortCastlingUnavail();
				move.SetEnPassantTarget(null);
				move.IncrementPly();
				return move;
			}
			move = base.GenerateMove(board, from, to);
			if (move != null)
			{
				move.MakeWhiteLongCastlingUnavail();
				move.MakeWhiteShortCastlingUnavail();
				return move;
			}
			return null;
		}
	}
}
