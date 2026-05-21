using System;
using System.Collections.Generic;
using BoardGameFramework.Commands;

namespace BoardGameFramework.Core
{
    public abstract class BoardGame
    {
        protected List<Player> players;
        protected int currentPlayerIndex;
        protected MoveHistory moveHistory;
        protected bool isGameOver;
        protected Board board;

        public string GameType { get; protected set; }

        public Board Board
        {
            get { return board; }
        }

        public List<Player> Players
        {
            get { return players; }
        }

        public int CurrentPlayerIndex
        {
            get { return currentPlayerIndex; }
            set { currentPlayerIndex = value; }
        }

        public MoveHistory MoveHistory
        {
            get { return moveHistory; }
        }

        public bool IsGameOver
        {
            get { return isGameOver; }
        }

        public BoardGame()
        {
            players = new List<Player>();
            moveHistory = new MoveHistory();
            currentPlayerIndex = 0;
            isGameOver = false;
            GameType = "";
        }

        public virtual void AddPlayer(Player player)
        {
            players.Add(player);
        }

        public virtual void PlayTurn()
        {
            Player currentPlayer = players[currentPlayerIndex];

            Console.WriteLine();
            Console.WriteLine(currentPlayer.Name + "'s turn (" + currentPlayer.Symbol + ")");

            Move move = currentPlayer.Strategy.ChooseMove(this, currentPlayer);

            if (move == null)
            {
                Console.WriteLine("No valid moves available.");
                isGameOver = true;
                return;
            }

            if (!IsValidMove(move))
            {
                Console.WriteLine("Invalid move.");
                return;
            }

            MoveCommand command = new MoveCommand(this, move);
            moveHistory.ExecuteCommand(command);

            Player winner = CheckWinner();

            if (winner != null)
            {
                isGameOver = true;
                Console.WriteLine();
                Console.WriteLine("Winner: " + winner.Name);
                return;
            }

            if (IsDraw())
            {
                isGameOver = true;
                Console.WriteLine();
                Console.WriteLine("Game ended in a draw.");
                return;
            }

            SwitchTurn();
        }

        public virtual void ApplyMoveDirectly(Move move)
        {
            board.PlaceValue(move.Row, move.Column, move.Value);
        }

        public virtual void RemoveMoveDirectly(Move move)
        {
            board.ClearCell(move.Row, move.Column);
        }

        public virtual bool UndoMove()
        {
            bool result = moveHistory.Undo();

            if (result)
            {
                SwitchTurn();
            }

            return result;
        }

        public virtual bool RedoMove()
        {
            bool result = moveHistory.Redo();

            if (result)
            {
                SwitchTurn();
            }

            return result;
        }

        public virtual bool IsDraw()
        {
            return board.IsFull() && CheckWinner() == null;
        }

        protected void SwitchTurn()
        {
            currentPlayerIndex = (currentPlayerIndex + 1) % players.Count;
        }

        public virtual List<string> GetSaveBoardValues()
        {
            return board.GetBoardValues();
        }

        public virtual void LoadSaveBoardValues(List<string> values)
        {
            board.SetBoardValues(values);
        }

        public abstract bool IsValidMove(Move move);
        public abstract Player CheckWinner();
        public abstract Move CreateMove(string input, Player player);
        public abstract List<Move> GetValidMovesForPlayer(Player player);
    }
}