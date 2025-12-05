namespace CardMatch.Core
{
    [System.Serializable]
    public class DifficultySettings
    {
        public int rows = 2;
        public int columns = 2;
        public float scoreMultiplier = 1.0f;
        public bool hasTimeLimit = false;
        public float timeLimit = 60f;
    }
}