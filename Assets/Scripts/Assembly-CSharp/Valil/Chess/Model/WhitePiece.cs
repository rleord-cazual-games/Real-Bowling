namespace Valil.Chess.Model
{
	public abstract class WhitePiece : Piece
	{
		internal override Move GenerateMove(Board board, int from, int to)
		{
			Move move = base.GenerateMove(board, from, to);
			if (move != null)
			{
				move.Make(board);
				bool flag = !board.WhiteKingInCheck();
				move.TakeBack(board);
				return (!flag) ? null : move;
			}
			return null;
		}

		public override bool MightMove(Board board, int from, int to)
		{
			return from != to && !(board[to] is WhitePiece);
		}
	}
}
