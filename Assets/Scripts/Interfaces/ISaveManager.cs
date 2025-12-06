using CardMatch.Models;

namespace Interfaces
{
    public interface ISaveManager
    {
        void SaveProgress(PlayerProgress progress);
        PlayerProgress LoadProgress();
        void DeleteProgress();
    }
}