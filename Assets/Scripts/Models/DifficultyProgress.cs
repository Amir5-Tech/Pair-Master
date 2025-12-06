using System.Collections.Generic;

namespace CardMatch.Models
{
    [System.Serializable]
    public class DifficultyProgress
    {
        public List<int> completedLevels = new List<int>();
        public Dictionary<string, int> levelScores = new Dictionary<string, int>();
        public Dictionary<string, int> levelStars = new Dictionary<string, int>();
    }
}