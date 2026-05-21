using System;
using BoardGameFramework.Core;
using BoardGameFramework.Games;

namespace BoardGameFramework.UI
{
    public class ConsoleUI
    {
        public void DisplayMainMenu()
        {
            Console.WriteLine("=================================");
            Console.WriteLine(" IFN584 Board Game Framework");
            Console.WriteLine("=================================");
            Console.WriteLine("1. New Game");
            Console.WriteLine("2. Load Game");
            Console.WriteLine("3. Exit");
        }

        public void DisplayBoard(Board board)
        {
            Console.WriteLine();

            for (int r = 0; r < board.Rows; r++)
            {
                for (int c = 0; c < board.Columns; c++)
                {
                    string value = board.GetCell(r, c).Value;

                    if (value == "")
                    {
                        value = " ";
                    }

                    Console.Write("| " + value + " ");
                }

                Console.WriteLine("|");
            }

            Console.WriteLine();
        }

        public void DisplayGame(BoardGame game)
        {
            if (game is NotaktoGame)
            {
                NotaktoGame notakto = (NotaktoGame)game;

                for (int i = 0; i < notakto.Boards.Boards.Count; i++)
                {
                    Console.WriteLine("Board " + (i + 1));
                    DisplayBoard(notakto.Boards.GetBoard(i));
                }
            }
            else
            {
                DisplayBoard(game.Board);
            }
        }

        public void DisplayHelp()
        {
            Console.WriteLine("Available commands:");
            Console.WriteLine("- Enter a number to make a move.");
            Console.WriteLine("- For Numerical Tic Tac Toe use: position,number");
            Console.WriteLine("- For Gomoku use: row,column");
            Console.WriteLine("- For Notakto use: board,position. Example: 1,5");
            Console.WriteLine("- undo : undo previous move");
            Console.WriteLine("- redo : redo previous move");
            Console.WriteLine("- save txt : save game as plain text");
            Console.WriteLine("- save json : save game as JSON");
            Console.WriteLine("- help : show help menu");
            Console.WriteLine("- exit : exit current game");
        }

        public string ReadInput(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }

        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }
    }
}