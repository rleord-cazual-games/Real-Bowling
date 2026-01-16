using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Valil.Chess.Model
{
	public class Game
	{
		public const int MeanHistoryLength = 50;

		public const int MaxPossibleMoves = 50;

		private Board currentBoard;

		private int currentBoardIndex;

		private List<Move> moveHistory;

		private GameStatus status;

		private List<Move> possibleMoves;

		private Dictionary<int, int> historyHashes;

		private PromotionHandler promote;

		public PromotionHandler Promote
		{
			get
			{
				return promote;
			}
			set
			{
				promote = value;
			}
		}

		public bool IsLast
		{
			get
			{
				return currentBoardIndex == moveHistory.Count;
			}
		}

		public bool IsFirst
		{
			get
			{
				return currentBoardIndex == 0;
			}
		}

		public bool IsEnded
		{
			get
			{
				return status != GameStatus.Normal && status != GameStatus.Check;
			}
		}

		public bool IsInitialized
		{
			get
			{
				return currentBoard != null;
			}
		}

		public Board CurrentBoard
		{
			get
			{
				return currentBoard;
			}
			internal set
			{
				moveHistory.Clear();
				historyHashes.Clear();
				currentBoard = value;
				currentBoardIndex = 0;
				GenerateMoves();
				AddHistoryHash();
				SetStatus();
			}
		}

		internal List<Move> PossibleMoves
		{
			get
			{
				return possibleMoves;
			}
		}

		public GameStatus Status
		{
			get
			{
				return status;
			}
		}

		public Move RepetitiveMoveCandidate
		{
			get
			{
				return (currentBoardIndex < 7 || moveHistory[currentBoardIndex - 1].From != moveHistory[currentBoardIndex - 5].From || moveHistory[currentBoardIndex - 1].To != moveHistory[currentBoardIndex - 5].To || moveHistory[currentBoardIndex - 2].From != moveHistory[currentBoardIndex - 6].From || moveHistory[currentBoardIndex - 2].To != moveHistory[currentBoardIndex - 6].To || moveHistory[currentBoardIndex - 3].From != moveHistory[currentBoardIndex - 7].From || moveHistory[currentBoardIndex - 3].To != moveHistory[currentBoardIndex - 7].To) ? null : GetMove(moveHistory[currentBoardIndex - 4].From, moveHistory[currentBoardIndex - 4].To, null);
			}
		}

		public event EventHandler<CancelMoveEventArgs> Moving;

		public event EventHandler<MoveEventArgs> Moved;

		public event EventHandler<CancelMoveEventArgs> GoingForward;

		public event EventHandler<MoveEventArgs> GoneForward;

		public event EventHandler<CancelMoveEventArgs> GoingBack;

		public event EventHandler<MoveEventArgs> GoneBack;

		public event EventHandler<CancelEventArgs> Modifying;

		public event EventHandler Modified;

		public event EventHandler<CancelEventArgs> Loading;

		public event EventHandler BoardConfigurationLoaded;

		public event EventHandler GameBoardConfigurationLoaded;

		public event EventHandler GameMoveSectionLoaded;

		public Game()
		{
			moveHistory = new List<Move>(50);
			possibleMoves = new List<Move>(50);
			historyHashes = new Dictionary<int, int>(50);
		}

		public Game(IContainer container)
			: this()
		{
		}

		protected virtual void OnMoving(CancelMoveEventArgs e)
		{
			if (this.Moving != null)
			{
				this.Moving(this, e);
			}
		}

		protected virtual void OnMoved(MoveEventArgs e)
		{
			if (this.Moved != null)
			{
				this.Moved(this, e);
			}
		}

		protected virtual void OnGoingForward(CancelMoveEventArgs e)
		{
			if (this.GoingForward != null)
			{
				this.GoingForward(this, e);
			}
		}

		protected virtual void OnGoneForward(MoveEventArgs e)
		{
			if (this.GoneForward != null)
			{
				this.GoneForward(this, e);
			}
		}

		protected virtual void OnGoingBack(CancelMoveEventArgs e)
		{
			if (this.GoingBack != null)
			{
				this.GoingBack(this, e);
			}
		}

		protected virtual void OnGoneBack(MoveEventArgs e)
		{
			if (this.GoneBack != null)
			{
				this.GoneBack(this, e);
			}
		}

		protected virtual void OnModifying(CancelEventArgs e)
		{
			if (this.Modifying != null)
			{
				this.Modifying(this, e);
			}
		}

		protected virtual void OnModified(EventArgs e)
		{
			if (this.Modified != null)
			{
				this.Modified(this, e);
			}
		}

		protected internal virtual void OnLoading(CancelEventArgs e)
		{
			if (this.Loading != null)
			{
				this.Loading(this, e);
			}
		}

		protected internal virtual void OnBoardConfigurationLoaded(EventArgs e)
		{
			if (this.BoardConfigurationLoaded != null)
			{
				this.BoardConfigurationLoaded(this, e);
			}
		}

		protected internal virtual void OnGameBoardConfigurationLoaded(EventArgs e)
		{
			if (this.GameBoardConfigurationLoaded != null)
			{
				this.GameBoardConfigurationLoaded(this, e);
			}
		}

		protected internal virtual void OnGameMoveSectionLoaded(EventArgs e)
		{
			if (this.GameMoveSectionLoaded != null)
			{
				this.GameMoveSectionLoaded(this, e);
			}
		}

		public Move GetMove(int from, int to, Type promotionType)
		{
			foreach (Move possibleMove in PossibleMoves)
			{
				if (possibleMove.From == from && possibleMove.To == to)
				{
					if (possibleMove is PromotionMove)
					{
						(possibleMove as PromotionMove).PromotionType = promotionType;
					}
					return possibleMove;
				}
			}
			return null;
		}

		public void Make(Move move)
		{
			if (move == null)
			{
				throw new ArgumentNullException("move", "Resources.NullMoveMsg");
			}
			bool flag = false;
			foreach (Move possibleMove in PossibleMoves)
			{
				if (move.From == possibleMove.From && move.To == possibleMove.To)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				throw new ArgumentException("Resources.IllegalMoveMsg", "move");
			}
			CancelMoveEventArgs e = new CancelMoveEventArgs(move, currentBoardIndex - 1);
			OnMoving(e);
			if (!e.Cancel)
			{
				if (!IsLast)
				{
					moveHistory.RemoveRange(currentBoardIndex, moveHistory.Count - currentBoardIndex);
				}
				if (move is PromotionMove && (move as PromotionMove).PromotionType == null && Promote != null)
				{
					(move as PromotionMove).PromotionType = Promote();
				}
				move.Make(currentBoard);
				AddHistoryHash();
				GenerateMoves();
				SetStatus();
				currentBoardIndex++;
				moveHistory.Add(move);
				OnMoved(new MoveEventArgs(move, currentBoardIndex - 1));
			}
		}

		public void Next()
		{
			if (!IsLast)
			{
				Move move = moveHistory[currentBoardIndex];
				CancelMoveEventArgs e = new CancelMoveEventArgs(move, currentBoardIndex - 1);
				OnGoingForward(e);
				if (!e.Cancel)
				{
					move.Make(currentBoard);
					AddHistoryHash();
					GenerateMoves();
					SetStatus();
					currentBoardIndex++;
					OnGoneForward(new MoveEventArgs(move, currentBoardIndex - 1));
				}
			}
		}

		public void Previous()
		{
			if (!IsFirst)
			{
				Move move = moveHistory[currentBoardIndex - 1];
				CancelMoveEventArgs e = new CancelMoveEventArgs(move, currentBoardIndex - 1);
				OnGoingBack(e);
				if (!e.Cancel)
				{
					RemoveHistoryHash();
					move.TakeBack(currentBoard);
					GenerateMoves();
					SetStatus();
					currentBoardIndex--;
					OnGoneBack(new MoveEventArgs(move, currentBoardIndex - 1));
				}
			}
		}

		public void GoToLast()
		{
			CancelEventArgs e = new CancelEventArgs();
			OnModifying(e);
			if (!e.Cancel)
			{
				while (!IsLast)
				{
					moveHistory[currentBoardIndex++].Make(currentBoard);
					AddHistoryHash();
					GenerateMoves();
					SetStatus();
				}
				OnModified(EventArgs.Empty);
			}
		}

		public void GoToFirst()
		{
			CancelEventArgs e = new CancelEventArgs();
			OnModifying(e);
			if (!e.Cancel)
			{
				while (!IsFirst)
				{
					RemoveHistoryHash();
					moveHistory[--currentBoardIndex].TakeBack(currentBoard);
					GenerateMoves();
					SetStatus();
				}
				OnModified(EventArgs.Empty);
			}
		}

		private void GenerateMoves()
		{
			possibleMoves.Clear();
			for (int i = 0; i < 64; i++)
			{
				if (!currentBoard.IsSideToMovePiece(i))
				{
					continue;
				}
				for (int j = 0; j < 64; j++)
				{
					Move move = currentBoard[i].GenerateMove(currentBoard, i, j);
					if (move != null)
					{
						possibleMoves.Add(move);
					}
				}
			}
		}

		private void SetStatus()
		{
			if (possibleMoves.Count == 0)
			{
				status = ((!IsCheck()) ? GameStatus.Stalemate : GameStatus.Checkmate);
			}
			else if (IsDrawInsufficientMaterial())
			{
				status = GameStatus.DrawInsufficientMaterial;
			}
			else if (currentBoard.Status.Ply >= 100)
			{
				status = GameStatus.Draw50Move;
			}
			else if (historyHashes.ContainsValue(3))
			{
				status = GameStatus.DrawRepetition;
			}
			else
			{
				status = (IsCheck() ? GameStatus.Check : GameStatus.Normal);
			}
		}

		private void AddHistoryHash()
		{
			int hash = Utils.GetHash(currentBoard);
			historyHashes[hash] = ((!historyHashes.ContainsKey(hash)) ? 1 : (historyHashes[hash] + 1));
		}

		private void RemoveHistoryHash()
		{
			int hashCode = currentBoard.GetHashCode();
			int num = historyHashes[hashCode];
			if (num > 1)
			{
				historyHashes[hashCode] = num - 1;
			}
			else
			{
				historyHashes.Remove(hashCode);
			}
		}

		public Dictionary<Type, int> GetCapturedPieces()
		{
			Dictionary<Type, int> dictionary = new Dictionary<Type, int>(10);
			for (int i = 0; i < currentBoardIndex; i++)
			{
				Piece capture;
				if ((capture = moveHistory[i].Capture) != null)
				{
					Type type = capture.GetType();
					dictionary[type] = ((!dictionary.ContainsKey(type)) ? 1 : (dictionary[type] + 1));
				}
			}
			return dictionary;
		}

		private bool IsCheck()
		{
			return (!currentBoard.Status.WhiteTurn) ? currentBoard.BlackKingInCheck() : currentBoard.WhiteKingInCheck();
		}

		private bool IsDrawInsufficientMaterial()
		{
			bool flag2;
			bool flag3;
			bool flag4;
			bool flag5;
			bool flag6;
			bool flag = (flag2 = (flag3 = (flag4 = (flag5 = (flag6 = false)))));
			for (int i = 0; i < 64; i++)
			{
				if (currentBoard[i] == null)
				{
					continue;
				}
				if (currentBoard[i] is WhiteKnight)
				{
					if (flag)
					{
						return false;
					}
					flag = true;
				}
				else if (currentBoard[i] is WhiteBishop)
				{
					if (flag2)
					{
						return false;
					}
					flag2 = true;
					flag3 = Board.IsWhiteSquare(i);
				}
				else if (currentBoard[i] is BlackKnight)
				{
					if (flag4)
					{
						return false;
					}
					flag4 = true;
				}
				else if (currentBoard[i] is BlackBishop)
				{
					if (flag5)
					{
						return false;
					}
					flag5 = true;
					flag6 = Board.IsWhiteSquare(i);
				}
				else if (!(currentBoard[i] is IKing))
				{
					return false;
				}
			}
			if (!flag2 && !flag5 && !flag && !flag4)
			{
				return true;
			}
			if ((flag5 && !flag2 && !flag && !flag4) || (flag2 && !flag5 && !flag4 && !flag))
			{
				return true;
			}
			if ((flag4 && !flag && !flag2 && !flag5) || (flag && !flag4 && !flag5 && !flag2))
			{
				return true;
			}
			if (flag2 && flag5 && !flag && !flag4 && flag6 == flag3)
			{
				return true;
			}
			return false;
		}
	}
}
