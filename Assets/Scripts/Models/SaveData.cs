using System.Globalization;
using CardMatch.Core.Enums;

namespace CardMatch.Models
{
    [System.Serializable]
    public class SaveData
    {
        public Difficulty currentDifficulty;
        public int currentLevel;
        public int currentScore;
        public string timestamp = System.DateTime.Now.ToString(CultureInfo.InvariantCulture);
        public string progressJson;
    }
}