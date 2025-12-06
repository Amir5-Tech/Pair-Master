using CardMatch.Controllers;
using CardMatch.Core.SO;
using CardMatch.Interfaces;
using CardMatch.Models;
using CardMatch.Views;
using UnityEngine;
using Zenject;

namespace CardMatch.Factories
{
    public class CardFactory: ICardFactory
    {
        private readonly DiContainer _container;
        private readonly GameObject _cardPrefab;
        private readonly GameConfig _config;

        public CardFactory(
            DiContainer container,
            [Inject(Id = "CardPrefab")] GameObject cardPrefab,
            GameConfig config)
        {
            _container = container;
            _cardPrefab = cardPrefab;
            _config = config;
        }

        public ICardController Create(Card model, Transform parent)
        {
            // Instantiate CardView prefab
            ICardView view = _container.InstantiatePrefabForComponent<CardView>(
                _cardPrefab,
                parent
            );

            // Create controller with interface reference
            ICardController controller = new CardController(
                model,
                view,
                _config
            );

            return controller;
        }
    }
}