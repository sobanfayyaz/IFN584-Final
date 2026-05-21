using BoardGameFramework.Strategies;

namespace BoardGameFramework.Core
{
    public class Player
    {
        public string Name { get; set; }
        public string Symbol { get; set; }
        public int PlayerNumber { get; set; }
        public IPlayerStrategy Strategy { get; set; }

        public Player(string name, string symbol, int playerNumber, IPlayerStrategy strategy)
        {
            Name = name;
            Symbol = symbol;
            PlayerNumber = playerNumber;
            Strategy = strategy;
        }
    }
}