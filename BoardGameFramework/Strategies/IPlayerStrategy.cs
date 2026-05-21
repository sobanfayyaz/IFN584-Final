using BoardGameFramework.Core;

namespace BoardGameFramework.Strategies
{
    public interface IPlayerStrategy
    {
        Move ChooseMove(BoardGame game, Player player);
    }
}