using UnityEngine;

namespace CardMatch.Models
{
    public class Card
    {
        public int Id { get; private set; }
        public int PairId { get; private set; }
        public Sprite FrontSprite { get; private set; }
        public Sprite BackSprite { get; private set; }
        public bool IsFlipped { get; set; }
        public bool IsMatched { get; set; }

        public Card(int id, int pairId, Sprite frontSprite, Sprite backSprite)
        {
            Id = id;
            PairId = pairId;
            FrontSprite = frontSprite;
            BackSprite = backSprite;
            IsFlipped = false;
            IsMatched = false;
        }

        public bool IsPairWith(Card other)
        {
            return other != null && PairId == other.PairId && Id != other.Id;
        }
    }
}