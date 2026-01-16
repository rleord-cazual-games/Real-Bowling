namespace Valil.Chess.Model
{
	public class Move
	{
		protected BoardStatus before;

		protected BoardStatus after;

		protected int from;

		protected int to;

		protected Piece capture;

		public BoardStatus Before
		{
			get
			{
				return before;
			}
		}

		public BoardStatus After
		{
			get
			{
				return after;
			}
		}

		public int From
		{
			get
			{
				return from;
			}
		}

		public int To
		{
			get
			{
				return to;
			}
		}

		internal Piece Capture
		{
			get
			{
				return capture;
			}
		}

		public bool HasCapture
		{
			get
			{
				return capture != null;
			}
		}

		internal Move(BoardStatus before, int from, int to)
		{
			this.before = before;
			after = before;
			this.from = from;
			this.to = to;
		}

		internal virtual void Make(Board board)
		{
			capture = board[to];
			board[to] = board[from];
			board[from] = null;
			board.Status = after;
		}

		internal virtual void TakeBack(Board board)
		{
			board.Status = before;
			board[from] = board[to];
			board[to] = capture;
		}

		internal void ChangeSideToMove()
		{
			after.WhiteTurn = after.BlackTurn;
		}

		internal void IncrementPly()
		{
			after.Ply++;
		}

		internal void ResetPly()
		{
			after.Ply = 0;
		}

		internal void IncrementMoves()
		{
			after.Moves++;
		}

		internal void SetEnPassantTarget(int? ep)
		{
			after.EnPassantTarget = ep;
		}

		internal void MakeWhiteShortCastlingUnavail()
		{
			after.WhiteCouldCastleShort = false;
		}

		internal void MakeWhiteLongCastlingUnavail()
		{
			after.WhiteCouldCastleLong = false;
		}

		internal void MakeBlackShortCastlingUnavail()
		{
			after.BlackCouldCastleShort = false;
		}

		internal void MakeBlackLongCastlingUnavail()
		{
			after.BlackCouldCastleLong = false;
		}
	}
}
