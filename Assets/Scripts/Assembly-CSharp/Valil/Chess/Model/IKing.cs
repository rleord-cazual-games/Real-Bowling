namespace Valil.Chess.Model
{
	public interface IKing
	{
		bool CanCastleLong(Board board, int from, int to);

		bool CanCastleShort(Board board, int from, int to);
	}
}
