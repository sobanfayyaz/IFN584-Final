using System;
using System.Collections.Generic;
using BoardGameFramework.Core;

namespace BoardGameFramework.Games
{
    public class GomokuGame : BoardGame
    {
        private int winLength;

        public GomokuGame()
        {
            GameType = "Gomoku";
            board = new Board(15, 15);
            winLength = 5;
        }

        public override bool IsValidMove(Move move)
        {
            return board.IsInsideBoard(move.Row, move.Column)
                && board.IsPositionEmpty(move.Row, move.Column);
        }

        public override Move CreateMove(string input, Player player)
        {
            string[] parts = input.Split(',');

            if (parts.Length != 2)
            {
                throw new ArgumentException("Use format: row,column. Example: 8,8");
            }

            int row;
            int column;

            if (!int.TryParse(parts[0], out row))
            {
                throw new ArgumentException("Row must be a number.");
            }

            if (!int.TryParse(parts[1], out column))
            {
                throw new ArgumentException("Column must be a number.");
            }

            row = row - 1;
            column = column - 1;

            return new Move(row, column, 0, player.Symbol, player.PlayerNumber);
        }

        public override List<Move> GetValidMovesForPlayer(Player player)
        {
            List<Move> moves = new List<Move>();

            for (int r = 0; r < board.Rows; r++)
            {
                for (int c = 0; c < board.Columns; c++)
                {
                    if (board.IsPositionEmpty(r, c))
                    {
                        moves.Add(new Move(r, c, 0, player.Symbol, player.PlayerNumber));
                    }
                }
            }

            return moves;
        }

        public override Player CheckWinner()
        {
            for (int r = 0; r < board.Rows; r++)
            {
                for (int c = 0; c < board.Columns; c++)
                {
                    string value = board.GetCell(r, c).Value;

                    if (value != "")
                    {
                        if (HasLineFrom(r, c, 0, 1, value) ||
                            HasLineFrom(r, c, 1, 0, value) ||
                            HasLineFrom(r, c, 1, 1, value) ||
                            HasLineFrom(r, c, 1, -1, value))
                        {
                            return FindPlayerBySymbol(value);
                        }
                    }
                }
            }

            return null;
        }

        private bool HasLineFrom(int startRow, int startColumn, int rowDirection, int columnDirection, string value)
        {
            for (int i = 0; i < winLength; i++)
            {
                int row = startRow + i * rowDirection;
                int column = startColumn + i * columnDirection;

                if (!board.IsInsideBoard(row, column))
                {
                    return false;
                }

                if (board.GetCell(row, column).Value != value)
                {
                    return false;
                }
            }

            return true;
        }

        private Player FindPlayerBySymbol(string symbol)
        {
            foreach (Player player in players)
            {
                if (player.Symbol == symbol)
                {
                    return player;
                }
            }

            return null;
        }
    }
}