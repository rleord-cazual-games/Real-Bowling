using System;

namespace Valil.Chess.Model
{
	public class MoveEventArgs : EventArgs
	{
		private Move move;

		private int index;

		public Move Move
		{
			get
			{
				return move;
			}
		}

		public int Index
		{
			get
			{
				return index;
			}
		}

		public MoveEventArgs(Move move, int index)
		{
			this.move = move;
			this.index = index;
		}
	}
}
