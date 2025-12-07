#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using CardMatch.Controllers;
using CardMatch.Core.SO;
using CardMatch.Interfaces;
using CardMatch.Models;
using Cysharp.Threading.Tasks;
using Interfaces;
using UnityEngine;
using Zenject;

namespace CardMatch.Managers
{
    public class BoardManager: IBoardManager, IDisposable
    {
        public event Action OnMatchFound = delegate { };
        public event Action OnMismatch = delegate { };

        private readonly IBoardGenerator _boardGenerator;
        private readonly IMatchValidator _matchValidator;
        private readonly ICardFactory _cardFactory;
        private readonly GameConfig _config;

        private List<ICardController> _activeCards;
        private Transform _boardParent = null!;
        private CameraController _cameraController = null!;

        private readonly Vector2 _baseCardSize = new Vector2(1.2f, 1.6f);
        private readonly Vector2 _cardSpacing = new Vector2(0.15f, 0.15f);
        private CancellationTokenSource? _previewCancellation = null; 
        public BoardManager(
            IBoardGenerator boardGenerator,
            IMatchValidator matchValidator,
            ICardFactory cardFactory,
            GameConfig config)
        {
            _boardGenerator = boardGenerator;
            _matchValidator = matchValidator;
            _cardFactory = cardFactory;
            _activeCards = new List<ICardController>();
            _config = config;
            OnMatchFound = null!;
            OnMismatch = null!;
        }
        public void Initialize(CameraController cameraController)
        {
            _cameraController = cameraController;
            _matchValidator.OnMatchValidated += HandleMatchResult;
        }

        public void GenerateBoard(LevelData levelData)
        {
            ClearBoard();
            if (_boardParent == null)
            {
                _boardParent = new GameObject("Board").transform;
            }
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
            
            StartPreviewAsync().Forget();
        }

        private async UniTaskVoid StartPreviewAsync()
        {
            if (!_config.enablePreview)
            {
                foreach (var card in _activeCards)
                {
                    card.Unlock();
                }
                return;
            }
            
            _previewCancellation?.Cancel();
            _previewCancellation?.Dispose();

            _previewCancellation = new CancellationTokenSource();

            try
            {
                Debug.Log("[BoardManager] Starting card preview...");

                // Validate all cards before starting
                if (_activeCards.Count == 0)
                {
                    Debug.LogWarning("[BoardManager] No cards to preview");
                    return;
                }
                foreach (var card in _activeCards)
                {
                    if (card is { IsMatched: false })
                    {
                        card.Lock();
                    }
                }

                
                await UniTask.Delay(TimeSpan.FromSeconds(_config.previewDelay), cancellationToken: _previewCancellation.Token);

                Debug.Log("[BoardManager] Flipping cards to front...");

                // Flip to front (collect valid tasks only)
                var flipToFrontTasks = new List<UniTask>();
                foreach (var card in _activeCards)
                {
                    if (card != null && card.View != null && card.View.Transform != null)
                    {
                        flipToFrontTasks.Add(card.FlipAsync(true));
                    }
                }

                if (flipToFrontTasks.Count > 0)
                {
                    await UniTask.WhenAll(flipToFrontTasks);
                }
                
                await UniTask.Delay(TimeSpan.FromSeconds(_config.previewDuration), cancellationToken: _previewCancellation.Token);

                Debug.Log("[BoardManager] Flipping cards back...");
                var flipToBackTasks = new List<UniTask>();
                foreach (var card in _activeCards)
                {
                    if (card != null && card.View != null && card.View.Transform != null)
                    {
                        flipToBackTasks.Add(card.FlipAsync(false));
                    }
                }

                if (flipToBackTasks.Count > 0)
                {
                    await UniTask.WhenAll(flipToBackTasks);
                }
                await UniTask.Delay(TimeSpan.FromSeconds(_config.previewFlipDuration), cancellationToken: _previewCancellation.Token);

                foreach (var card in _activeCards)
                {
                    if (card != null && !card.IsMatched)
                    {
                        card.Unlock();
                    }
                }

                Debug.Log("[BoardManager] Preview complete!");
            }
            catch (OperationCanceledException)
            {
                Debug.Log("[BoardManager] Preview cancelled");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[BoardManager] Preview error: {ex.Message} {ex.StackTrace}");
            }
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
            try
            {
                await _matchValidator.ProcessCardSelection(card);
            }
            catch (Exception e)
            {
               Debug.LogError($"[BoardManager] Card click error: {e.Message} {e.StackTrace}");
            }
            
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
            // Cancel preview safely
            _previewCancellation?.Cancel();
            _previewCancellation?.Dispose();
            _previewCancellation = null;

            // Safely clear all active cards
            foreach (var card in _activeCards)
            {
                try
                {
                    if (card == null)
                    {
                        continue;
                    }

                   
                    card.OnCardClicked -= OnCardClicked;
                    
                    if (card.View != null && card.View.GameObject != null)
                    {
                        UnityEngine.Object.Destroy(card.View.GameObject);
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning($"[BoardManager] Error clearing card: {ex.Message}");
                }
            }
            _activeCards.Clear();
            if (_boardParent != null)
            {
                UnityEngine.Object.Destroy(_boardParent.gameObject);
                _boardParent = null!;
            }
        }

        public void LockBoard()
        {
            foreach (var card in _activeCards)
            {
                if (card is { IsMatched: false })
                {
                    card.Lock();
                }
            }
        }


        public void Dispose()
        {
            ClearBoard();
            _matchValidator.OnMatchValidated -= HandleMatchResult;
        }
    }
}