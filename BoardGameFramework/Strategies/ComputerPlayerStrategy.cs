using System;
using System.Collections.Generic;
using BoardGameFramework.Core;

namespace BoardGameFramework.Strategies
{
    public class ComputerPlayerStrategy : IPlayerStrategy
    {
        private Random random;

        public ComputerPlayerStrategy()
        {
            random = new Random();
        }

        public Move ChooseMove(BoardGame game, Player player)
        {
            Move winningMove = FindWinningMove(game, player);

            if (winningMove != null)
            {
                return winningMove;
            }

            return ChooseRandomMove(game, player);
        }

        private Move FindWinningMove(BoardGame game, Player player)
        {
            List<Move> validMoves = game.GetValidMovesForPlayer(player);

            foreach (Move move in validMoves)
            {
                game.ApplyMoveDirectly(move);

                Player winner = game.CheckWinner();

                game.RemoveMoveDirectly(move);

                if (winner != null && winner.PlayerNumber == player.PlayerNumber)
                {
                    return move;
                }
            }

            return null;
        }

        private Move ChooseRandomMove(BoardGame game, Player player)
        {
            List<Move> validMoves = game.GetValidMovesForPlayer(player);

            if (validMoves.Count == 0)
            {
                return null;
            }

            int index = random.Next(validMoves.Count);
            return validMoves[index];
        }
    }
}