using System;
using System.Reflection;

namespace Valil.Chess.Model
{
	public sealed class PromotionMove : Move
	{
		private Piece promotionPiece;

		private Piece promotedPiece;

		internal Type PromotionType
		{
			get
			{
				return (promotionPiece == null) ? null : promotionPiece.GetType();
			}
			set
			{
				if (value == null)
				{
					promotionPiece = null;
					return;
				}
				Type[] interfaces = value.GetInterfaces();
				ConstructorInfo constructor = value.GetConstructor(Type.EmptyTypes);
				if ((Array.IndexOf(interfaces, typeof(IQueen)) > -1 || Array.IndexOf(interfaces, typeof(IRook)) > -1 || Array.IndexOf(interfaces, typeof(IKnight)) > -1 || Array.IndexOf(interfaces, typeof(IBishop)) > -1) && ((before.WhiteTurn && value.IsSubclassOf(typeof(WhitePiece))) || (before.BlackTurn && value.IsSubclassOf(typeof(BlackPiece)))) && constructor != null)
				{
					promotionPiece = constructor.Invoke(null) as Piece;
				}
				else
				{
					promotionPiece = ((!before.WhiteTurn) ? ((Piece)new BlackQueen()) : ((Piece)new WhiteQueen()));
				}
			}
		}

		internal PromotionMove(BoardStatus before, int from, int to)
			: base(before, from, to)
		{
		}

		internal void SetCapture(Piece piece)
		{
			capture = piece;
		}

		internal override void Make(Board board)
		{
			if (promotionPiece != null)
			{
				board[to] = promotionPiece;
				promotedPiece = board[from];
				board[from] = null;
				board.Status = after;
				return;
			}
			throw new InvalidOperationException("Resources.NoPromotionMsg");
		}

		internal override void TakeBack(Board board)
		{
			board.Status = before;
			board[from] = promotedPiece;
			board[to] = capture;
		}
	}
}
