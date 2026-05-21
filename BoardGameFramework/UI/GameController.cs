using System;
using System.Collections.Generic;
using BoardGameFramework.Commands;
using BoardGameFramework.Core;
using BoardGameFramework.Persistence;
using BoardGameFramework.Strategies;

namespace BoardGameFramework.UI
{
    public class GameController
    {
        private BoardGame currentGame;
        private GameFactory factory;
        private ConsoleUI ui;
        private SaveManager saveManager;
        private bool isHumanVsComputer;

        public GameController()
        {
            factory = new GameFactory();
            ui = new ConsoleUI();
            saveManager = new SaveManager();
            isHumanVsComputer = false;
        }

        public void Run()
        {
            bool running = true;

            while (running)
            {
                ui.DisplayMainMenu();
                string choice = ui.ReadInput("Choose option: ");

                if (choice == "1")
                {
                    StartNewGame();
                }
                else if (choice == "2")
                {
                    LoadGame();
                }
                else if (choice == "3")
                {
                    running = false;
                }
                else
                {
                    ui.ShowMessage("Invalid option.");
                }
            }
        }

        public void StartNewGame()
        {
            Console.WriteLine("Choose game:");
            Console.WriteLine("1. Tic Tac Toe");
            Console.WriteLine("2. Numerical Tic Tac Toe");
            Console.WriteLine("3. Gomoku");
            Console.WriteLine("4. Connect Four");
            Console.WriteLine("5. Notakto");

            string gameChoice = ui.ReadInput("Game: ");
            currentGame = factory.CreateGame(gameChoice);

            Console.WriteLine("Choose mode:");
            Console.WriteLine("1. Human vs Human");
            Console.WriteLine("2. Human vs Computer");

            string mode = ui.ReadInput("Mode: ");
            isHumanVsComputer = mode == "2";

            AddPlayersToCurrentGame(isHumanVsComputer);

            GameLoop();
        }

        private void AddPlayersToCurrentGame(bool humanVsComputer)
        {
            string player2Symbol = "O";

            if (currentGame.GameType == "Notakto")
            {
                player2Symbol = "X";
            }

            Player player1 = new Player("Player 1", "X", 1, new HumanPlayerStrategy());
            Player player2;

            if (humanVsComputer)
            {
                player2 = new Player("Computer", player2Symbol, 2, new ComputerPlayerStrategy());
            }
            else
            {
                player2 = new Player("Player 2", player2Symbol, 2, new HumanPlayerStrategy());
            }

            currentGame.AddPlayer(player1);
            currentGame.AddPlayer(player2);
        }

        public void LoadGame()
        {
            Console.WriteLine("Load format:");
            Console.WriteLine("1. TXT");
            Console.WriteLine("2. JSON");

            string format = ui.ReadInput("Choose format: ");
            string fileName = ui.ReadInput("Enter file name: ");

            try
            {
                GameState state;

                if (format == "1")
                {
                    state = saveManager.LoadFromText(fileName);
                }
                else
                {
                    state = saveManager.LoadFromJson(fileName);
                }

                currentGame = factory.CreateGameFromName(state.GameType);
                isHumanVsComputer = state.IsHumanVsComputer;

                AddPlayersToCurrentGame(isHumanVsComputer);

                currentGame.LoadSaveBoardValues(state.BoardValues);
                currentGame.CurrentPlayerIndex = state.CurrentPlayerIndex;

                List<MoveCommand> commands = new List<MoveCommand>();

                foreach (Move move in state.MoveHistoryData)
                {
                    commands.Add(new MoveCommand(currentGame, move));
                }

                currentGame.MoveHistory.LoadExecutedCommands(commands);

                ui.ShowMessage("Game loaded successfully.");
                GameLoop();
            }
            catch (Exception ex)
            {
                ui.ShowMessage("Could not load game: " + ex.Message);
            }
        }

        private void GameLoop()
        {
            while (!currentGame.IsGameOver)
            {
                ui.DisplayGame(currentGame);

                Player currentPlayer = currentGame.Players[currentGame.CurrentPlayerIndex];

                if (currentPlayer.Strategy is ComputerPlayerStrategy)
                {
                    ui.ShowMessage("Computer is making a move...");
                    currentGame.PlayTurn();
                    continue;
                }

                string command = ui.ReadInput("Press Enter to play, or type help/undo/redo/save txt/save json/exit: ");

                if (command == "help")
                {
                    ui.DisplayHelp();
                }
                else if (command == "undo")
                {
                    if (!currentGame.UndoMove())
                    {
                        ui.ShowMessage("Nothing to undo.");
                    }
                }
                else if (command == "redo")
                {
                    if (!currentGame.RedoMove())
                    {
                        ui.ShowMessage("Nothing to redo.");
                    }
                }
                else if (command == "save txt")
                {
                    string fileName = ui.ReadInput("Enter TXT file name: ");
                    saveManager.SaveAsText(currentGame, fileName, isHumanVsComputer);
                    ui.ShowMessage("Game saved as TXT.");
                }
                else if (command == "save json")
                {
                    string fileName = ui.ReadInput("Enter JSON file name: ");
                    saveManager.SaveAsJson(currentGame, fileName, isHumanVsComputer);
                    ui.ShowMessage("Game saved as JSON.");
                }
                else if (command == "exit")
                {
                    break;
                }
                else
                {
                    currentGame.PlayTurn();
                }
            }

            ui.DisplayGame(currentGame);
        }
    }
}