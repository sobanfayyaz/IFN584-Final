using BoardGameFramework.UI;

namespace BoardGameFramework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GameController controller = new GameController();
            controller.Run();
        }
    }
}