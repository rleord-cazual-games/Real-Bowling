namespace Valil.Chess.Model
{
	public sealed class WhiteRook : WhitePiece, IRook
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
				case 56:
					move.MakeWhiteLongCastlingUnavail();
					break;
				case 63:
					move.MakeWhiteShortCastlingUnavail();
					break;
				}
				return move;
			}
			return null;
		}
	}
}
