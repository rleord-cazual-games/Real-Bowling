namespace Valil.Chess.Model
{
	public class CancelMoveEventArgs : MoveEventArgs
	{
		private bool cancel;

		public bool Cancel
		{
			get
			{
				return cancel;
			}
			set
			{
				cancel = value;
			}
		}

		public CancelMoveEventArgs(Move move, int index)
			: base(move, index)
		{
		}
	}
}
