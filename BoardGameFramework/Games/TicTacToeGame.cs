using System;
using System.Collections.Generic;
using BoardGameFramework.Core;

namespace BoardGameFramework.Games
{
    public class TicTacToeGame : BoardGame
    {
        public TicTacToeGame()
        {
            GameType = "TicTacToe";
            board = new Board(3, 3);
        }

        public override bool IsValidMove(Move move)
        {
            return board.IsInsideBoard(move.Row, move.Column)
                && board.IsPositionEmpty(move.Row, move.Column);
        }

        public override Move CreateMove(string input, Player player)
        {
            int position;

            if (!int.TryParse(input, out position))
            {
                throw new ArgumentException("Please enter a number from 1 to 9.");
            }

            if (position < 1 || position > 9)
            {
                throw new ArgumentException("Position must be between 1 and 9.");
            }

            int row = (position - 1) / 3;
            int column = (position - 1) % 3;

            return new Move(row, column, 0, player.Symbol, player.PlayerNumber);
        }

        public override List<Move> GetValidMovesForPlayer(Player player)
        {
            List<Move> moves = new List<Move>();

            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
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
            string[,] values = new string[3, 3];

            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    values[r, c] = board.GetCell(r, c).Value;
                }
            }

            string winnerSymbol = "";

            for (int r = 0; r < 3; r++)
            {
                if (values[r, 0] != "" && values[r, 0] == values[r, 1] && values[r, 1] == values[r, 2])
                {
                    winnerSymbol = values[r, 0];
                }
            }

            for (int c = 0; c < 3; c++)
            {
                if (values[0, c] != "" && values[0, c] == values[1, c] && values[1, c] == values[2, c])
                {
                    winnerSymbol = values[0, c];
                }
            }

            if (values[0, 0] != "" && values[0, 0] == values[1, 1] && values[1, 1] == values[2, 2])
            {
                winnerSymbol = values[0, 0];
            }

            if (values[0, 2] != "" && values[0, 2] == values[1, 1] && values[1, 1] == values[2, 0])
            {
                winnerSymbol = values[0, 2];
            }

            if (winnerSymbol == "")
            {
                return null;
            }

            foreach (Player player in players)
            {
                if (player.Symbol == winnerSymbol)
                {
                    return player;
                }
            }

            return null;
        }
    }
}