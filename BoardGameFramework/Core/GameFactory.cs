using BoardGameFramework.Games;

namespace BoardGameFramework.Core
{
    public class GameFactory
    {
        public BoardGame CreateGame(string gameType)
        {
            if (gameType == "1")
            {
                return new TicTacToeGame();
            }

            if (gameType == "2")
            {
                return new NumericalTicTacToeGame();
            }

            if (gameType == "3")
            {
                return new GomokuGame();
            }

            if (gameType == "4")
            {
                return new ConnectFourGame();
            }

            if (gameType == "5")
            {
                return new NotaktoGame();
            }

            return new TicTacToeGame();
        }

        public BoardGame CreateGameFromName(string gameType)
        {
            if (gameType == "TicTacToe")
            {
                return new TicTacToeGame();
            }

            if (gameType == "NumericalTicTacToe")
            {
                return new NumericalTicTacToeGame();
            }

            if (gameType == "Gomoku")
            {
                return new GomokuGame();
            }

            if (gameType == "ConnectFour")
            {
                return new ConnectFourGame();
            }

            if (gameType == "Notakto")
            {
                return new NotaktoGame();
            }

            return new TicTacToeGame();
        }
    }
}