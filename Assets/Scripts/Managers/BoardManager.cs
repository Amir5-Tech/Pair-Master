using System;
using System.Collections.Generic;
using CardMatch.Controllers;
using CardMatch.Interfaces;
using CardMatch.Models;
using Interfaces;
using UnityEngine;

namespace CardMatch.Managers
{
    public class BoardManager: IBoardManager
    {
        public event Action OnMatchFound;
        public event Action OnMismatch;

        private readonly IBoardGenerator _boardGenerator;
        private readonly IMatchValidator _matchValidator;
        private readonly ICardFactory _cardFactory;

        private List<ICardController> _activeCards;
        private Transform _boardParent;
        private CameraController _cameraController;

        private Vector2 _baseCardSize = new Vector2(1.2f, 1.6f);
        private Vector2 _cardSpacing = new Vector2(0.15f, 0.15f);

        public BoardManager(
            IBoardGenerator boardGenerator,
            IMatchValidator matchValidator,
            ICardFactory cardFactory)
        {
            _boardGenerator = boardGenerator;
            _matchValidator = matchValidator;
            _cardFactory = cardFactory;
            _activeCards = new List<ICardController>();
        }

        public void Initialize(CameraController cameraController)
        {
            _cameraController = cameraController;

            if (_boardParent == null)
            {
                _boardParent = new GameObject("Board").transform;
            }
        }

        public void GenerateBoard(LevelData levelData)
        {
            ClearBoard();

            var boardData = _boardGenerator.GenerateFromLevel(levelData);
            Vector3 cardScale = CalculateResponsiveCardScale(boardData.rows, boardData.columns);

            SpawnCards(boardData, cardScale);

            if (_cameraController != null)
            {
                _cameraController.AdjustCameraForBoard(
                    boardData.rows,
                    boardData.columns,
                    _baseCardSize,
                    _cardSpacing
                );
            }

            _matchValidator.OnMatchValidated += HandleMatchResult;
        }

        private void SpawnCards(BoardData boardData, Vector3 cardScale)
        {
            bool isPortrait = Screen.height > Screen.width;

            for (int i = 0; i < boardData.cards.Count; i++)
            {
                Card cardData = boardData.cards[i];

                ICardController controller = _cardFactory.Create(cardData, _boardParent);

                controller.SetPosition(CalculateCardPosition(i, boardData, isPortrait));
                controller.SetScale(cardScale);
                controller.OnCardClicked += OnCardClicked;

                _activeCards.Add(controller);
            }
        }

        private Vector3 CalculateResponsiveCardScale(int rows, int columns)
        {
            float aspectRatio = (float)Screen.width / Screen.height;
            bool isPortrait = aspectRatio < 1f;

            float scaleX = 7f / columns;
            float scaleY = 9f / rows;

            if (isPortrait)
            {
                scaleX *= 0.9f;
                scaleY *= 1.1f;
            }
            else
            {
                scaleX *= 1.1f;
                scaleY *= 0.9f;
            }

            float finalScale = Mathf.Min(scaleX, scaleY);
            return Vector3.one * Mathf.Clamp(finalScale, 0.3f, 1.2f);
        }

        private Vector3 CalculateCardPosition(int index, BoardData boardData, bool isPortrait)
        {
            int row = index / boardData.columns;
            int col = index % boardData.columns;

            float totalWidth = (boardData.columns * _baseCardSize.x) +
                              ((boardData.columns - 1) * _cardSpacing.x);
            float totalHeight = (boardData.rows * _baseCardSize.y) +
                               ((boardData.rows - 1) * _cardSpacing.y);

            float startX = -totalWidth / 2f + _baseCardSize.x / 2f;
            float startY = totalHeight / 2f - _baseCardSize.y / 2f;

            float offsetY = isPortrait ? 1.5f : 0f;

            float x = startX + col * (_baseCardSize.x + _cardSpacing.x);
            float y = startY - row * (_baseCardSize.y + _cardSpacing.y) + offsetY;

            return new Vector3(x, y, 0);
        }

        private async void OnCardClicked(ICardController card)
        {
            await _matchValidator.ProcessCardSelection(card);
        }

        private void HandleMatchResult(bool isMatch)
        {
            if (isMatch)
            {
                OnMatchFound?.Invoke();
            }
            else
            {
                OnMismatch?.Invoke();
            }
        }

        public void ClearBoard()
        {
            foreach (var card in _activeCards)
            {
                card.OnCardClicked -= OnCardClicked;
                card.Dispose();

                if (card.View?.GameObject != null)
                {
                    UnityEngine.Object.Destroy(card.View.GameObject);
                }
            }
            _activeCards.Clear();
        }

        public void Dispose()
        {
            ClearBoard();
            _matchValidator.OnMatchValidated -= HandleMatchResult;
        }
    }
}