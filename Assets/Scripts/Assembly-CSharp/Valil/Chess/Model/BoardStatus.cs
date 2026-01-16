namespace Valil.Chess.Model
{
	public struct BoardStatus
	{
		private bool whiteTurn;

		private bool whiteCouldCastleShort;

		private bool whiteCouldCastleLong;

		private bool blackCouldCastleShort;

		private bool blackCouldCastleLong;

		private int? enPassantTarget;

		private int ply;

		private int moves;

		public bool WhiteTurn
		{
			get
			{
				return whiteTurn;
			}
			set
			{
				whiteTurn = value;
			}
		}

		public bool BlackTurn
		{
			get
			{
				return !whiteTurn;
			}
			set
			{
				whiteTurn = !value;
			}
		}

		public bool WhiteCouldCastleShort
		{
			get
			{
				return whiteCouldCastleShort;
			}
			set
			{
				whiteCouldCastleShort = value;
			}
		}

		public bool WhiteCouldCastleLong
		{
			get
			{
				return whiteCouldCastleLong;
			}
			set
			{
				whiteCouldCastleLong = value;
			}
		}

		public bool BlackCouldCastleShort
		{
			get
			{
				return blackCouldCastleShort;
			}
			set
			{
				blackCouldCastleShort = value;
			}
		}

		public bool BlackCouldCastleLong
		{
			get
			{
				return blackCouldCastleLong;
			}
			set
			{
				blackCouldCastleLong = value;
			}
		}

		public int? EnPassantTarget
		{
			get
			{
				return enPassantTarget;
			}
			set
			{
				enPassantTarget = value;
			}
		}

		public int Ply
		{
			get
			{
				return ply;
			}
			set
			{
				ply = value;
			}
		}

		public int Moves
		{
			get
			{
				return moves;
			}
			set
			{
				moves = value;
			}
		}
	}
}
