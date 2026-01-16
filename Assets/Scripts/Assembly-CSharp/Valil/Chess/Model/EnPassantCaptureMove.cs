namespace Valil.Chess.Model
{
	public sealed class EnPassantCaptureMove : Move
	{
		public int Target
		{
			get
			{
				return Board.Position(Board.Rank(from), Board.File(to));
			}
		}

		internal EnPassantCaptureMove(BoardStatus before, int from, int to)
			: base(before, from, to)
		{
		}

		internal override void Make(Board board)
		{
			capture = board[Target];
			board[Target] = null;
			board[to] = board[from];
			board[from] = null;
			board.Status = after;
		}

		internal override void TakeBack(Board board)
		{
			board.Status = before;
			board[from] = board[to];
			board[Target] = capture;
			board[to] = null;
		}
	}
}
