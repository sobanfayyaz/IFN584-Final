using BoardGameFramework.Core;

namespace BoardGameFramework.Commands
{
    public class MoveCommand : ICommand
    {
        private BoardGame game;
        private Move move;

        public Move Move
        {
            get { return move; }
        }

        public MoveCommand(BoardGame game, Move move)
        {
            this.game = game;
            this.move = move;
        }

        public void Execute()
        {
            game.ApplyMoveDirectly(move);
        }

        public void Undo()
        {
            game.RemoveMoveDirectly(move);
        }
    }
}