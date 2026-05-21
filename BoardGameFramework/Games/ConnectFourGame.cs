using System;
using System.Collections.Generic;
using BoardGameFramework.Core;

namespace BoardGameFramework.Games
{
    public class ConnectFourGame : BoardGame
    {
        private int winLength;

        public ConnectFourGame()
        {
            GameType = "ConnectFour";
            board = new Board(6, 7);
            winLength = 4;
        }

        public override bool IsValidMove(Move move)
        {
            return move.Column >= 0
                && move.Column < board.Columns
                && GetLowestAvailableRow(move.Column) != -1;
        }

        public override Move CreateMove(string input, Player player)
        {
            int column;

            if (!int.TryParse(input, out column))
            {
                throw new ArgumentException("Enter a column number from 1 to 7.");
            }

            column = column - 1;

            int row = GetLowestAvailableRow(column);

            if (row == -1)
            {
                throw new ArgumentException("That column is full.");
            }

            return new Move(row, column, 0, player.Symbol, player.PlayerNumber);
        }

        public int GetLowestAvailableRow(int column)
        {
            if (column < 0 || column >= board.Columns)
            {
                return -1;
            }

            for (int row = board.Rows - 1; row >= 0; row--)
            {
                if (board.IsPositionEmpty(row, column))
                {
                    return row;
                }
            }

            return -1;
        }

        public override List<Move> GetValidMovesForPlayer(Player player)
        {
            List<Move> moves = new List<Move>();

            for (int column = 0; column < board.Columns; column++)
            {
                int row = GetLowestAvailableRow(column);

                if (row != -1)
                {
                    moves.Add(new Move(row, column, 0, player.Symbol, player.PlayerNumber));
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