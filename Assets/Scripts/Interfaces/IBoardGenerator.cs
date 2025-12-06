using CardMatch.Models;

namespace Interfaces
{
    public interface IBoardGenerator
    {
        BoardData GenerateFromLevel(LevelData levelData);
    }
}