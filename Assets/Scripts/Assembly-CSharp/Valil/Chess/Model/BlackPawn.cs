using System;

namespace Valil.Chess.Model
{
	public sealed class BlackPawn : BlackPiece, IPawn
	{
		public override bool MightMove(Board board, int from, int to)
		{
			return (to == from + 8 && board[to] == null) || (Board.Rank(to) == Board.Rank(from) + 1 && Math.Abs(Board.File(to) - Board.File(from)) == 1 && board[to] is WhitePiece) || IsTwoSquaresMove(board, from, to) || IsEnPassantCaptureMove(board, from, to);
		}

		public override bool Attacks(Board board, int from, int to)
		{
			return Board.Rank(to) == Board.Rank(from) + 1 && Math.Abs(Board.File(to) - Board.File(from)) == 1 && !(board[to] is BlackPiece);
		}

		public bool IsTwoSquaresMove(Board board, int from, int to)
		{
			return Board.Rank(from) == 1 && Board.Rank(to) == 3 && Board.File(from) == Board.File(to) && board[from + 8] == null && board[from + 16] == null;
		}

		public bool IsEnPassantCaptureMove(Board board, int from, int to)
		{
			return board.Status.EnPassantTarget.HasValue && to == board.Status.EnPassantTarget.Value && Board.Rank(from) == 4 && Board.Rank(board.Status.EnPassantTarget.Value) == 5 && Math.Abs(Board.File(from) - Board.File(to)) == 1;
		}

		internal override Move GenerateMove(Board board, int from, int to)
		{
			Move move;
			if (IsEnPassantCaptureMove(board, from, to))
			{
				move = new EnPassantCaptureMove(board.Status, from, to);
				move.ChangeSideToMove();
				move.SetEnPassantTarget(null);
				move.ResetPly();
				move.IncrementMoves();
				move.Make(board);
				bool flag = !board.BlackKingInCheck();
				move.TakeBack(board);
				return (!flag) ? null : move;
			}
			move = base.GenerateMove(board, from, to);
			if (move != null)
			{
				move.ResetPly();
				if (IsTwoSquaresMove(board, from, to))
				{
					move.SetEnPassantTarget(to - 8);
				}
				if (Board.Rank(to) == 7)
				{
					move = new PromotionMove(board.Status, from, to);
					move.ChangeSideToMove();
					move.SetEnPassantTarget(null);
					move.ResetPly();
					move.IncrementMoves();
					(move as PromotionMove).SetCapture(board[to]);
				}
				return move;
			}
			return null;
		}
	}
}
