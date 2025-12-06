using CardMatch.Core.Enums;

namespace CardMatch.Models
{
    [System.Serializable]
    public class LevelData
    {
        public Difficulty difficulty;
        public int levelNumber;
        public int rows;
        public int columns;
        public int targetScore;
        public float timeLimit;
        public UnlockableFeature unlockedFeature;
        public bool isLocked;

        public string GetLevelTitle()
        {
            return $"{difficulty} - Level {levelNumber}";
        }

        public int GetTotalCards()
        {
            return rows * columns;
        }

        public int GetTotalPairs()
        {
            return GetTotalCards() / 2;
        }
    }
}