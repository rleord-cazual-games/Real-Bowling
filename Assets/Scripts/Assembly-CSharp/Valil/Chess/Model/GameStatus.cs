namespace Valil.Chess.Model
{
	public enum GameStatus
	{
		Normal = 0,
		Check = 1,
		Checkmate = 2,
		Stalemate = 3,
		Draw50Move = 4,
		DrawInsufficientMaterial = 5,
		DrawRepetition = 6
	}
}
