namespace Valil.Chess.Model
{
	public sealed class BlackRook : BlackPiece, IRook
	{
		public override bool MightMove(Board board, int from, int to)
		{
			return base.MightMove(board, from, to) && (Board.File(from) == Board.File(to) || Board.Rank(from) == Board.Rank(to)) && board.IsPathClear(from, to);
		}

		internal override Move GenerateMove(Board board, int from, int to)
		{
			Move move = base.GenerateMove(board, from, to);
			if (move != null)
			{
				switch (from)
				{
				case 0:
					move.MakeBlackLongCastlingUnavail();
					break;
				case 7:
					move.MakeBlackShortCastlingUnavail();
					break;
				}
				return move;
			}
			return null;
		}
	}
}
