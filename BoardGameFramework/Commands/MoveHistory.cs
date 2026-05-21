using System.Collections.Generic;

namespace BoardGameFramework.Commands
{
    public class MoveHistory
    {
        private Stack<MoveCommand> undoStack;
        private Stack<MoveCommand> redoStack;

        public MoveHistory()
        {
            undoStack = new Stack<MoveCommand>();
            redoStack = new Stack<MoveCommand>();
        }

        public void ExecuteCommand(MoveCommand command)
        {
            command.Execute();
            undoStack.Push(command);
            redoStack.Clear();
        }

        public bool Undo()
        {
            if (undoStack.Count == 0)
            {
                return false;
            }

            MoveCommand command = undoStack.Pop();
            command.Undo();
            redoStack.Push(command);
            return true;
        }

        public bool Redo()
        {
            if (redoStack.Count == 0)
            {
                return false;
            }

            MoveCommand command = redoStack.Pop();
            command.Execute();
            undoStack.Push(command);
            return true;
        }

        public List<MoveCommand> GetExecutedCommandsInOrder()
        {
            List<MoveCommand> reversed = new List<MoveCommand>(undoStack);
            reversed.Reverse();
            return reversed;
        }

        public void LoadExecutedCommands(List<MoveCommand> commands)
        {
            undoStack.Clear();
            redoStack.Clear();

            foreach (MoveCommand command in commands)
            {
                undoStack.Push(command);
            }
        }
    }
}