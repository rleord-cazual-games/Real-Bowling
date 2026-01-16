using System;

namespace Valil.Chess.Model
{
	public class Board
	{
		public const int SideSquareNo = 8;

		public const int SquareNo = 64;

		public const int A1 = 56;

		public const int B1 = 57;

		public const int C1 = 58;

		public const int D1 = 59;

		public const int E1 = 60;

		public const int F1 = 61;

		public const int G1 = 62;

		public const int H1 = 63;

		public const int A8 = 0;

		public const int B8 = 1;

		public const int C8 = 2;

		public const int D8 = 3;

		public const int E8 = 4;

		public const int F8 = 5;

		public const int G8 = 6;

		public const int H8 = 7;

		private Piece[] squares;

		private BoardStatus status;

		public Piece this[int index]
		{
			get
			{
				return squares[index];
			}
			internal set
			{
				squares[index] = value;
			}
		}

		public BoardStatus Status
		{
			get
			{
				return status;
			}
			internal set
			{
				status = value;
			}
		}

		public Board(Piece[] squares, BoardStatus status)
		{
			this.squares = squares;
			this.status = status;
		}

		public static Board GetStartingBoard()
		{
			Piece[] array = new Piece[64];
			BoardStatus boardStatus = default(BoardStatus);
			array[0] = new BlackRook();
			array[1] = new BlackKnight();
			array[2] = new BlackBishop();
			array[3] = new BlackQueen();
			array[4] = new BlackKing();
			array[5] = new BlackBishop();
			array[6] = new BlackKnight();
			array[7] = new BlackRook();
			for (int i = 8; i < 16; i++)
			{
				array[i] = new BlackPawn();
			}
			for (int j = 48; j < 56; j++)
			{
				array[j] = new WhitePawn();
			}
			array[56] = new WhiteRook();
			array[57] = new WhiteKnight();
			array[58] = new WhiteBishop();
			array[59] = new WhiteQueen();
			array[60] = new WhiteKing();
			array[61] = new WhiteBishop();
			array[62] = new WhiteKnight();
			array[63] = new WhiteRook();
			boardStatus.WhiteTurn = true;
			bool flag = (boardStatus.BlackCouldCastleShort = true);
			flag = (boardStatus.BlackCouldCastleLong = flag);
			flag = (boardStatus.WhiteCouldCastleShort = flag);
			boardStatus.WhiteCouldCastleLong = flag;
			boardStatus.EnPassantTarget = null;
			boardStatus.Ply = 0;
			boardStatus.Moves = 1;
			return new Board(array, boardStatus);
		}

		public bool IsInStartingPosition()
		{
			if (!(squares[0] is BlackRook) || !(squares[1] is BlackKnight) || !(squares[2] is BlackBishop) || !(squares[3] is BlackQueen) || !(squares[4] is BlackKing) || !(squares[5] is BlackBishop) || !(squares[6] is BlackKnight) || !(squares[7] is BlackRook))
			{
				return false;
			}
			for (int i = 8; i < 16; i++)
			{
				if (!(squares[i] is BlackPawn))
				{
					return false;
				}
			}
			for (int j = 17; j < 48; j++)
			{
				if (squares[j] != null)
				{
					return false;
				}
			}
			for (int k = 48; k < 56; k++)
			{
				if (!(squares[k] is WhitePawn))
				{
					return false;
				}
			}
			if (!(squares[56] is WhiteRook) || !(squares[57] is WhiteKnight) || !(squares[58] is WhiteBishop) || !(squares[59] is WhiteQueen) || !(squares[60] is WhiteKing) || !(squares[61] is WhiteBishop) || !(squares[62] is WhiteKnight) || !(squares[63] is WhiteRook))
			{
				return false;
			}
			if (status.BlackTurn || !status.WhiteCouldCastleLong || !status.WhiteCouldCastleShort || !status.BlackCouldCastleLong || !status.BlackCouldCastleShort || status.EnPassantTarget.HasValue || status.Ply != 0 || status.Moves != 1)
			{
				return false;
			}
			return true;
		}

		public bool IsPathClear(int from, int to)
		{
			int num = Math.Sign(Rank(to) - Rank(from));
			int num2 = Math.Sign(File(to) - File(from));
			int num3 = Rank(from) + num;
			for (int i = File(from) + num2; num3 != Rank(to) || i != File(to); i += num2)
			{
				if (squares[Position(num3, i)] != null)
				{
					return false;
				}
				num3 += num;
			}
			return true;
		}

		public bool IsAttackedByWhite(int position)
		{
			for (int i = 0; i < 64; i++)
			{
				if (squares[i] is WhitePiece && squares[i].Attacks(this, i, position))
				{
					return true;
				}
			}
			return false;
		}

		public bool IsAttackedByBlack(int position)
		{
			for (int i = 0; i < 64; i++)
			{
				if (squares[i] is BlackPiece && squares[i].Attacks(this, i, position))
				{
					return true;
				}
			}
			return false;
		}

		public bool WhiteKingInCheck()
		{
			for (int i = 0; i < 64; i++)
			{
				if (squares[i] is WhiteKing)
				{
					return IsAttackedByBlack(i);
				}
			}
			return false;
		}

		public bool BlackKingInCheck()
		{
			for (int i = 0; i < 64; i++)
			{
				if (squares[i] is BlackKing)
				{
					return IsAttackedByWhite(i);
				}
			}
			return false;
		}

		public bool IsSideToMovePiece(int position)
		{
			return (status.WhiteTurn && squares[position] is WhitePiece) || (status.BlackTurn && squares[position] is BlackPiece);
		}

		public static int Rank(int position)
		{
			return position / 8;
		}

		public static int File(int position)
		{
			return position % 8;
		}

		public static int Position(int rank, int file)
		{
			return rank * 8 + file;
		}

		public static bool IsWhiteSquare(int position)
		{
			return ((File(position) + Rank(position)) & 1) == 0;
		}

		public override int GetHashCode()
		{
			return Utils.GetHash(this);
		}
	}
}
