namespace BoardGameFramework.Core
{
    public class Cell
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public string Value { get; set; }

        public Cell()
        {
            Row = 0;
            Column = 0;
            Value = "";
        }

        public Cell(int row, int column)
        {
            Row = row;
            Column = column;
            Value = "";
        }

        public bool IsEmpty()
        {
            return Value == "";
        }
    }
}