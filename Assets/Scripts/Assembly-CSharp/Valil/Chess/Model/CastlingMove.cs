namespace Valil.Chess.Model
{
	public sealed class CastlingMove : Move
	{
		private Move rookMove;

		public Move RookMove
		{
			get
			{
				return rookMove;
			}
		}

		internal CastlingMove(BoardStatus before, int from, int to, Move rookMove)
			: base(before, from, to)
		{
			this.rookMove = rookMove;
		}

		internal override void Make(Board board)
		{
			rookMove.Make(board);
			base.Make(board);
		}

		internal override void TakeBack(Board board)
		{
			rookMove.TakeBack(board);
			base.TakeBack(board);
		}
	}
}
