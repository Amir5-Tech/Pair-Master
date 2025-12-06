using System.Collections.Generic;
using CardMatch.Core.Enums;
using CardMatch.Core.SO;
using CardMatch.Models;
using Interfaces;
using UnityEngine;

namespace CardMatch.Services
{
    public class BoardGenerator: IBoardGenerator
    {
        public BoardData GenerateFromLevel(LevelData levelData)
        {
            int totalCards = levelData.rows * levelData.columns;
            int pairsNeeded = totalCards / 2;

            List<Card> cards = GenerateCardPairs(pairsNeeded);
            ShuffleCards(cards);

            return new BoardData
            {
                rows = levelData.rows,
                columns = levelData.columns,
                cards = cards
            };
        }

        private List<Card> GenerateCardPairs(int pairCount)
        {
            List<Card> cards = new List<Card>();
            Sprite backSprite = LoadBackSprite();

            for (int i = 0; i < pairCount; i++)
            {
                Sprite frontSprite = LoadFrontSprite(i);

                cards.Add(new Card(i * 2, i, frontSprite, backSprite));
                cards.Add(new Card(i * 2 + 1, i, frontSprite, backSprite));
            }

            return cards;
        }

        private void ShuffleCards(List<Card> cards)
        {
            for (int i = cards.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (cards[i], cards[j]) = (cards[j], cards[i]);
            }
        }

        private Sprite LoadBackSprite()
        {
            return Resources.Load<Sprite>("Sprites/CardBack");
        }

        private Sprite LoadFrontSprite(int index)
        {
            return Resources.Load<Sprite>($"Sprites/Card_{index}");
        }
    }
}