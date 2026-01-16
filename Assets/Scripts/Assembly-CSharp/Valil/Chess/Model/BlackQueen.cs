using System;

namespace Valil.Chess.Model
{
	public sealed class BlackQueen : BlackPiece, IQueen
	{
		public override bool MightMove(Board board, int from, int to)
		{
			return base.MightMove(board, from, to) && (Board.File(from) == Board.File(to) || Board.Rank(from) == Board.Rank(to) || Math.Abs(Board.File(from) - Board.File(to)) == Math.Abs(Board.Rank(from) - Board.Rank(to))) && board.IsPathClear(from, to);
		}
	}
}
