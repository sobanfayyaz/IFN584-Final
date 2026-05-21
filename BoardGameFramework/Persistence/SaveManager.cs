using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using BoardGameFramework.Commands;
using BoardGameFramework.Core;

namespace BoardGameFramework.Persistence
{
    public class SaveManager
    {
        public void SaveAsJson(BoardGame game, string fileName, bool isHumanVsComputer)
        {
            GameState state = CreateGameState(game, isHumanVsComputer);

            string json = JsonSerializer.Serialize(state, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(fileName, json);
        }

        public GameState LoadFromJson(string fileName)
        {
            string json = File.ReadAllText(fileName);
            GameState state = JsonSerializer.Deserialize<GameState>(json);

            if (state == null)
            {
                throw new Exception("Unable to load JSON save file.");
            }

            return state;
        }

        public void SaveAsText(BoardGame game, string fileName, bool isHumanVsComputer)
        {
            GameState state = CreateGameState(game, isHumanVsComputer);

            using (StreamWriter writer = new StreamWriter(fileName))
            {
                writer.WriteLine(state.GameType);
                writer.WriteLine(state.CurrentPlayerIndex);
                writer.WriteLine(state.Rows);
                writer.WriteLine(state.Columns);
                writer.WriteLine(state.IsHumanVsComputer);

                writer.WriteLine(string.Join("|", state.BoardValues));

                writer.WriteLine(state.MoveHistoryData.Count);

                foreach (Move move in state.MoveHistoryData)
                {
                    writer.WriteLine(move.Row + "," + move.Column + "," + move.BoardIndex + "," + move.Value + "," + move.PlayerNumber);
                }
            }
        }

        public GameState LoadFromText(string fileName)
        {
            GameState state = new GameState();

            using (StreamReader reader = new StreamReader(fileName))
            {
                state.GameType = reader.ReadLine();
                state.CurrentPlayerIndex = int.Parse(reader.ReadLine());
                state.Rows = int.Parse(reader.ReadLine());
                state.Columns = int.Parse(reader.ReadLine());
                state.IsHumanVsComputer = bool.Parse(reader.ReadLine());

                string boardLine = reader.ReadLine();
                state.BoardValues = new List<string>(boardLine.Split('|'));

                int moveCount = int.Parse(reader.ReadLine());

                for (int i = 0; i < moveCount; i++)
                {
                    string line = reader.ReadLine();
                    string[] parts = line.Split(',');

                    Move move = new Move(
                        int.Parse(parts[0]),
                        int.Parse(parts[1]),
                        int.Parse(parts[2]),
                        parts[3],
                        int.Parse(parts[4])
                    );

                    state.MoveHistoryData.Add(move);
                }
            }

            return state;
        }

        private GameState CreateGameState(BoardGame game, bool isHumanVsComputer)
        {
            GameState state = new GameState();

            state.GameType = game.GameType;
            state.CurrentPlayerIndex = game.CurrentPlayerIndex;
            state.Rows = game.Board.Rows;
            state.Columns = game.Board.Columns;
            state.IsHumanVsComputer = isHumanVsComputer;
            state.BoardValues = game.GetSaveBoardValues();

            List<MoveCommand> commands = game.MoveHistory.GetExecutedCommandsInOrder();

            foreach (MoveCommand command in commands)
            {
                state.MoveHistoryData.Add(command.Move);
            }

            return state;
        }
    }
}