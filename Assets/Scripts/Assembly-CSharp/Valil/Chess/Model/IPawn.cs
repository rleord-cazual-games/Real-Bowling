namespace Valil.Chess.Model
{
	public interface IPawn
	{
		bool IsTwoSquaresMove(Board board, int from, int to);

		bool IsEnPassantCaptureMove(Board board, int from, int to);
	}
}
