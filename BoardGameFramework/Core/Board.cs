using System;
using System.Collections.Generic;

namespace BoardGameFramework.Core
{
    public class Board
    {
        private int rows;
        private int columns;
        private Cell[,] cells;

        public int Rows
        {
            get { return rows; }
        }

        public int Columns
        {
            get { return columns; }
        }

        public Board(int rows, int columns)
        {
            if (rows <= 0 || columns <= 0)
            {
                throw new ArgumentException("Rows and columns must be greater than zero.");
            }

            this.rows = rows;
            this.columns = columns;
            cells = new Cell[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    cells[r, c] = new Cell(r, c);
                }
            }
        }

        public Cell GetCell(int row, int column)
        {
            if (!IsInsideBoard(row, column))
            {
                throw new ArgumentException("Position is outside the board.");
            }

            return cells[row, column];
        }

        public void PlaceValue(int row, int column, string value)
        {
            if (!IsInsideBoard(row, column))
            {
                throw new ArgumentException("Position is outside the board.");
            }

            cells[row, column].Value = value;
        }

        public void ClearCell(int row, int column)
        {
            if (!IsInsideBoard(row, column))
            {
                throw new ArgumentException("Position is outside the board.");
            }

            cells[row, column].Value = "";
        }

        public bool IsPositionEmpty(int row, int column)
        {
            if (!IsInsideBoard(row, column))
            {
                return false;
            }

            return cells[row, column].IsEmpty();
        }

        public bool IsFull()
        {
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    if (cells[r, c].IsEmpty())
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public bool IsInsideBoard(int row, int column)
        {
            return row >= 0 && row < rows && column >= 0 && column < columns;
        }

        public List<string> GetBoardValues()
        {
            List<string> values = new List<string>();

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    values.Add(cells[r, c].Value);
                }
            }

            return values;
        }

        public void SetBoardValues(List<string> values)
        {
            if (values.Count != rows * columns)
            {
                throw new ArgumentException("Invalid board data.");
            }

            int index = 0;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    cells[r, c].Value = values[index];
                    index++;
                }
            }
        }
    }
}