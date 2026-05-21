using System;
using System.Collections.Generic;
using BoardGameFramework.Core;

namespace BoardGameFramework.Games
{
    public class NotaktoGame : BoardGame
    {
        private MultiBoard boards;

        public MultiBoard Boards
        {
            get { return boards; }
        }

        public NotaktoGame()
        {
            GameType = "Notakto";
            boards = new MultiBoard(3, 3, 3);
            board = boards.GetBoard(0);
        }

        public override bool IsValidMove(Move move)
        {
            if (move.BoardIndex < 0 || move.BoardIndex >= boards.Boards.Count)
            {
                return false;
            }

            Board selectedBoard = boards.GetBoard(move.BoardIndex);

            return selectedBoard.IsInsideBoard(move.Row, move.Column)
                && selectedBoard.IsPositionEmpty(move.Row, move.Column);
        }

        public override Move CreateMove(string input, Player player)
        {
            string[] parts = input.Split(',');

            if (parts.Length != 2)
            {
                throw new ArgumentException("Use format: board,position. Example: 1,5");
            }

            int boardNumber;
            int position;

            if (!int.TryParse(parts[0], out boardNumber))
            {
                throw new ArgumentException("Board number must be 1, 2, or 3.");
            }

            if (!int.TryParse(parts[1], out position))
            {
                throw new ArgumentException("Position must be a number from 1 to 9.");
            }

            if (boardNumber < 1 || boardNumber > 3)
            {
                throw new ArgumentException("Board number must be 1, 2, or 3.");
            }

            if (position < 1 || position > 9)
            {
                throw new ArgumentException("Position must be between 1 and 9.");
            }

            int row = (position - 1) / 3;
            int column = (position - 1) % 3;
            int boardIndex = boardNumber - 1;

            return new Move(row, column, boardIndex, "X", player.PlayerNumber);
        }

        public override void ApplyMoveDirectly(Move move)
        {
            Board selectedBoard = boards.GetBoard(move.BoardIndex);
            selectedBoard.PlaceValue(move.Row, move.Column, "X");
        }

        public override void RemoveMoveDirectly(Move move)
        {
            Board selectedBoard = boards.GetBoard(move.BoardIndex);
            selectedBoard.ClearCell(move.Row, move.Column);
        }

        public override List<Move> GetValidMovesForPlayer(Player player)
        {
            List<Move> moves = new List<Move>();

            for (int boardIndex = 0; boardIndex < boards.Boards.Count; boardIndex++)
            {
                Board selectedBoard = boards.GetBoard(boardIndex);

                for (int r = 0; r < selectedBoard.Rows; r++)
                {
                    for (int c = 0; c < selectedBoard.Columns; c++)
                    {
                        if (selectedBoard.IsPositionEmpty(r, c))
                        {
                            moves.Add(new Move(r, c, boardIndex, "X", player.PlayerNumber));
                        }
                    }
                }
            }

            return moves;
        }

        public override Player CheckWinner()
        {
            bool allBoardsHaveLine = true;

            foreach (Board currentBoard in boards.Boards)
            {
                if (!BoardHasThreeInRow(currentBoard))
                {
                    allBoardsHaveLine = false;
                }
            }

            if (!allBoardsHaveLine)
            {
                return null;
            }

            int losingPlayerIndex = currentPlayerIndex;
            int winningPlayerIndex = (losingPlayerIndex + 1) % players.Count;

            return players[winningPlayerIndex];
        }

        public override bool IsDraw()
        {
            return boards.IsFull() && CheckWinner() == null;
        }

        private bool BoardHasThreeInRow(Board currentBoard)
        {
            for (int r = 0; r < 3; r++)
            {
                if (currentBoard.GetCell(r, 0).Value == "X" &&
                    currentBoard.GetCell(r, 1).Value == "X" &&
                    currentBoard.GetCell(r, 2).Value == "X")
                {
                    return true;
                }
            }

            for (int c = 0; c < 3; c++)
            {
                if (currentBoard.GetCell(0, c).Value == "X" &&
                    currentBoard.GetCell(1, c).Value == "X" &&
                    currentBoard.GetCell(2, c).Value == "X")
                {
                    return true;
                }
            }

            if (currentBoard.GetCell(0, 0).Value == "X" &&
                currentBoard.GetCell(1, 1).Value == "X" &&
                currentBoard.GetCell(2, 2).Value == "X")
            {
                return true;
            }

            if (currentBoard.GetCell(0, 2).Value == "X" &&
                currentBoard.GetCell(1, 1).Value == "X" &&
                currentBoard.GetCell(2, 0).Value == "X")
            {
                return true;
            }

            return false;
        }

        public override List<string> GetSaveBoardValues()
        {
            List<string> values = new List<string>();

            foreach (Board currentBoard in boards.Boards)
            {
                values.AddRange(currentBoard.GetBoardValues());
            }

            return values;
        }

        public override void LoadSaveBoardValues(List<string> values)
        {
            if (values.Count != 27)
            {
                throw new ArgumentException("Invalid Notakto board data.");
            }

            int index = 0;

            for (int boardIndex = 0; boardIndex < boards.Boards.Count; boardIndex++)
            {
                List<string> boardValues = new List<string>();

                for (int i = 0; i < 9; i++)
                {
                    boardValues.Add(values[index]);
                    index++;
                }

                boards.GetBoard(boardIndex).SetBoardValues(boardValues);
            }
        }
    }
}