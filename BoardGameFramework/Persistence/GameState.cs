using System.Collections.Generic;
using BoardGameFramework.Core;

namespace BoardGameFramework.Persistence
{
    public class GameState
    {
        public string GameType { get; set; }
        public int CurrentPlayerIndex { get; set; }
        public int Rows { get; set; }
        public int Columns { get; set; }
        public bool IsHumanVsComputer { get; set; }
        public List<string> BoardValues { get; set; }
        public List<Move> MoveHistoryData { get; set; }

        public GameState()
        {
            GameType = "";
            CurrentPlayerIndex = 0;
            Rows = 0;
            Columns = 0;
            IsHumanVsComputer = false;
            BoardValues = new List<string>();
            MoveHistoryData = new List<Move>();
        }
    }
}