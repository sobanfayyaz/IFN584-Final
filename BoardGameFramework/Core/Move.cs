namespace BoardGameFramework.Core
{
    public class Move
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public int BoardIndex { get; set; }
        public string Value { get; set; }
        public int PlayerNumber { get; set; }

        public Move()
        {
            Row = -1;
            Column = -1;
            BoardIndex = 0;
            Value = "";
            PlayerNumber = 0;
        }

        public Move(int row, int column, int boardIndex, string value, int playerNumber)
        {
            Row = row;
            Column = column;
            BoardIndex = boardIndex;
            Value = value;
            PlayerNumber = playerNumber;
        }
    }
}