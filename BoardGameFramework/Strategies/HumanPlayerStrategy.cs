using System;
using BoardGameFramework.Core;

namespace BoardGameFramework.Strategies
{
    public class HumanPlayerStrategy : IPlayerStrategy
    {
        public Move ChooseMove(BoardGame game, Player player)
        {
            while (true)
            {
                Console.Write("Enter move: ");
                string input = Console.ReadLine();

                try
                {
                    Move move = game.CreateMove(input, player);
                    return move;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Invalid move input: " + ex.Message);
                }
            }
        }
    }
}