using System.Collections.Generic;

namespace BoardGameFramework.Core
{
    public class MultiBoard
    {
        private List<Board> boards;

        public List<Board> Boards
        {
            get { return boards; }
        }

        public MultiBoard(int boardCount, int rows, int columns)
        {
            boards = new List<Board>();

            for (int i = 0; i < boardCount; i++)
            {
                boards.Add(new Board(rows, columns));
            }
        }

        public Board GetBoard(int index)
        {
            return boards[index];
        }

        public bool IsFull()
        {
            foreach (Board board in boards)
            {
                if (!board.IsFull())
                {
                    return false;
                }
            }

            return true;
        }
    }
}