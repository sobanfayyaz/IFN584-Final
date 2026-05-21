namespace BoardGameFramework.Commands
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }
}