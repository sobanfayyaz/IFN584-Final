using System;
using System.Collections.Generic;
using BoardGameFramework.Core;

namespace BoardGameFramework.Games
{
    public class NumericalTicTacToeGame : BoardGame
    {
        private int targetSum;
        private List<int> usedNumbers;

        public NumericalTicTacToeGame()
        {
            GameType = "NumericalTicTacToe";
            board = new Board(3, 3);
            targetSum = 15;
            usedNumbers = new List<int>();
        }

        public override bool IsValidMove(Move move)
        {
            int number;

            if (!int.TryParse(move.Value, out number))
            {
                return false;
            }

            if (number < 1 || number > 9)
            {
                return false;
            }

            if (usedNumbers.Contains(number))
            {
                return false;
            }

            if (move.PlayerNumber == 1 && number % 2 == 0)
            {
                return false;
            }

            if (move.PlayerNumber == 2 && number % 2 != 0)
            {
                return false;
            }

            return board.IsInsideBoard(move.Row, move.Column)
                && board.IsPositionEmpty(move.Row, move.Column);
        }

        public override Move CreateMove(string input, Player player)
        {
            string[] parts = input.Split(',');

            if (parts.Length != 2)
            {
                throw new ArgumentException("Use format: position,number. Example: 1,5");
            }

            int position;
            int number;

            if (!int.TryParse(parts[0], out position))
            {
                throw new ArgumentException("Position must be a number from 1 to 9.");
            }

            if (!int.TryParse(parts[1], out number))
            {
                throw new ArgumentException("Move value must be a number from 1 to 9.");
            }

            if (position < 1 || position > 9)
            {
                throw new ArgumentException("Position must be between 1 and 9.");
            }

            int row = (position - 1) / 3;
            int column = (position - 1) % 3;

            return new Move(row, column, 0, number.ToString(), player.PlayerNumber);
        }

        public override void ApplyMoveDirectly(Move move)
        {
            base.ApplyMoveDirectly(move);

            int number;
            if (int.TryParse(move.Value, out number))
            {
                if (!usedNumbers.Contains(number))
                {
                    usedNumbers.Add(number);
                }
            }
        }

        public override void RemoveMoveDirectly(Move move)
        {
            base.RemoveMoveDirectly(move);

            int number;
            if (int.TryParse(move.Value, out number))
            {
                usedNumbers.Remove(number);
            }
        }

        public override List<Move> GetValidMovesForPlayer(Player player)
        {
            List<Move> moves = new List<Move>();

            for (int position = 1; position <= 9; position++)
            {
                int row = (position - 1) / 3;
                int column = (position - 1) % 3;

                if (board.IsPositionEmpty(row, column))
                {
                    for (int number = 1; number <= 9; number++)
                    {
                        Move move = new Move(row, column, 0, number.ToString(), player.PlayerNumber);

                        if (IsValidMove(move))
                        {
                            moves.Add(move);
                        }
                    }
                }
            }

            return moves;
        }

        public override Player CheckWinner()
        {
            int[,] values = new int[3, 3];

            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    int value;
                    int.TryParse(board.GetCell(r, c).Value, out value);
                    values[r, c] = value;
                }
            }

            for (int r = 0; r < 3; r++)
            {
                if (values[r, 0] + values[r, 1] + values[r, 2] == targetSum &&
                    values[r, 0] != 0 && values[r, 1] != 0 && values[r, 2] != 0)
                {
                    return FindPlayerByNumberType(values[r, 0]);
                }
            }

            for (int c = 0; c < 3; c++)
            {
                if (values[0, c] + values[1, c] + values[2, c] == targetSum &&
                    values[0, c] != 0 && values[1, c] != 0 && values[2, c] != 0)
                {
                    return FindPlayerByNumberType(values[0, c]);
                }
            }

            if (values[0, 0] + values[1, 1] + values[2, 2] == targetSum &&
                values[0, 0] != 0 && values[1, 1] != 0 && values[2, 2] != 0)
            {
                return FindPlayerByNumberType(values[0, 0]);
            }

            if (values[0, 2] + values[1, 1] + values[2, 0] == targetSum &&
                values[0, 2] != 0 && values[1, 1] != 0 && values[2, 0] != 0)
            {
                return FindPlayerByNumberType(values[0, 2]);
            }

            return null;
        }

        private Player FindPlayerByNumberType(int number)
        {
            int playerNumber = number % 2 == 0 ? 2 : 1;

            foreach (Player player in players)
            {
                if (player.PlayerNumber == playerNumber)
                {
                    return player;
                }
            }

            return null;
        }
    }
}