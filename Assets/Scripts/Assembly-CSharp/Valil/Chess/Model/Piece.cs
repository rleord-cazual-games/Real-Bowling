namespace Valil.Chess.Model
{
	public abstract class Piece
	{
		public const int TypesNo = 12;

		public abstract bool MightMove(Board board, int from, int to);

		public virtual bool Attacks(Board board, int from, int to)
		{
			return MightMove(board, from, to);
		}

		internal virtual Move GenerateMove(Board board, int from, int to)
		{
			if (!MightMove(board, from, to))
			{
				return null;
			}
			Move move = new Move(board.Status, from, to);
			move.ChangeSideToMove();
			move.SetEnPassantTarget(null);
			if (board[to] == null)
			{
				move.IncrementPly();
			}
			else
			{
				move.ResetPly();
				if (board[to] is WhiteRook)
				{
					switch (to)
					{
					case 56:
						move.MakeWhiteLongCastlingUnavail();
						break;
					case 63:
						move.MakeWhiteShortCastlingUnavail();
						break;
					}
				}
				else if (board[to] is BlackRook)
				{
					switch (to)
					{
					case 0:
						move.MakeBlackLongCastlingUnavail();
						break;
					case 7:
						move.MakeBlackShortCastlingUnavail();
						break;
					}
				}
			}
			return move;
		}
	}
}
