using System;
using CardMatch.Core.SO;
using CardMatch.Interfaces;
using CardMatch.Models;
using CardMatch.Views;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace CardMatch.Controllers
{
    public class CardController:ICardController
    {
        public event Action<ICardController> OnCardClicked;

        private readonly Card _model;
        private readonly ICardView _view;
        
        private readonly GameConfig _config;

        private bool _isFlipping;
        private bool _isLocked;

        #region ICardController Properties

        public Card Model => _model;
        public ICardView View => _view;
        public bool IsFlipped => _model.IsFlipped;
        public bool IsMatched => _model.IsMatched;
        public bool IsLocked => _isLocked;

        #endregion

        #region Constructor

        public CardController(
            Card model,
            ICardView view,
            GameConfig config)
        {
            _model = model ?? throw new ArgumentNullException(nameof(model));
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _config = config ?? throw new ArgumentNullException(nameof(config));

            Initialize();
        }

        #endregion

        #region Initialization

        private void Initialize()
        {
            // Setup view
            _view.SetBackSprite(_model.BackSprite);
            _view.SetFrontSprite(_model.FrontSprite);
            _view.ShowBack();
            _view.SetInteractable(true);

            // Subscribe to view events
            _view.OnClicked += HandleViewClicked;

            Debug.Log($"[CardController] Initialized card {_model.Id} (Pair: {_model.PairId})");
        }

        #endregion

        #region Event Handlers

        private void HandleViewClicked(ICardView view)
        {
            if (CanBeClicked())
            {
                OnCardClicked?.Invoke(this);
            }
        }

        private bool CanBeClicked()
        {
            return !_isLocked && !_isFlipping && !_model.IsMatched && !_model.IsFlipped;
        }

        #endregion

        #region ICardController Implementation

        public async UniTask FlipAsync(bool showFront)
        {
            if (_isFlipping)
            {
                Debug.LogWarning($"[CardController] Card {_model.Id} is already flipping");
                return;
            }

            _isFlipping = true;
            _model.IsFlipped = showFront;
            float flipDuration = _config.FlipDuration;
            Transform cardTransform = _view.Transform;

            try
            {
                // Rotate to 90 degrees (perpendicular - hide sprite)
                await cardTransform.DORotate(new Vector3(0, 90, 0), flipDuration / 2)
                    .SetEase(Ease.InOutQuad)
                    .AsyncWaitForCompletion();

                // Switch sprite at 90 degrees
                if (showFront)
                    _view.ShowFront();
                else
                    _view.ShowBack();

                // Rotate to final position
                await cardTransform.DORotate(new Vector3(0, showFront ? 180 : 0, 0), flipDuration / 2)
                    .SetEase(Ease.InOutQuad)
                    .AsyncWaitForCompletion();

               
            }
            catch (Exception ex)
            {
                Debug.LogError($"[CardController] Flip animation error: {ex.Message}");
            }
            finally
            {
                _isFlipping = false;
            }
        }

        public void SetMatched()
        {
            _model.IsMatched = true;
            _isLocked = true;
            _view.SetInteractable(false);

            // Optional: Match animation
            Transform cardTransform = _view.Transform;
            if (cardTransform != null)
            {
                cardTransform.DOScale(cardTransform.localScale * 1.15f, 0.2f)
                    .SetLoops(2, LoopType.Yoyo)
                    .SetEase(Ease.OutQuad);
            }

            Debug.Log($"[CardController] Card {_model.Id} marked as matched");
        }

        public void Lock()
        {
            _isLocked = true;
            _view.SetInteractable(false);
        }

        public void Unlock()
        {
            if (!_model.IsMatched)
            {
                _isLocked = false;
                _view.SetInteractable(true);
            }
        }

        public void SetPosition(Vector3 position)
        {
            _view.SetPosition(position);
        }

        public void SetScale(Vector3 scale)
        {
            _view.SetScale(scale);
        }

        #endregion

        #region IDisposable

        public void Dispose()
        {
            // Unsubscribe from view events
            if (_view != null)
            {
                _view.OnClicked -= HandleViewClicked;
            }

            // Kill any active tweens
            if (_view?.Transform != null)
            {
                _view.Transform.DOKill();
            }

            Debug.Log($"[CardController] Disposed card {_model.Id}");
        }

        #endregion
    }
    
}