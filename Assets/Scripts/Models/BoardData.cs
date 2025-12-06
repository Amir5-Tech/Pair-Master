using System.Collections.Generic;

namespace CardMatch.Models
{
    [System.Serializable]
    public class BoardData
    {
        public int rows;
        public int columns;
        public List<Card> cards;
    }
}