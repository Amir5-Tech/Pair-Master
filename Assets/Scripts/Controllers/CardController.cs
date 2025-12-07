using System;
using System.Threading;
using CardMatch.Core.SO;
using CardMatch.Interfaces;
using CardMatch.Models;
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
        private bool _isDisposed;
        private CancellationTokenSource _disposeCts;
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
            _disposeCts = new CancellationTokenSource();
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
            if (_isDisposed || _isFlipping)
            {
                return;
            }

            _isFlipping = true;
            _model.IsFlipped = showFront;
            float flipDuration = _config.FlipDuration;
           
            try
            {
                Transform cardTransform = _view.Transform;
                if (cardTransform == null)
                {
                    _isFlipping = false;
                    return;
                }

                
                cardTransform.DOKill(complete: false);
                await cardTransform.DORotate(new Vector3(0, 90, 0), flipDuration / 2)
                    .SetEase(Ease.InOutQuad)
                    .SetLink(cardTransform.gameObject)
                    .WithCancellation(_disposeCts.Token);
                if (_isDisposed || cardTransform == null)
                {
                    return;
                }
                // Switch sprite at 90 degrees
                if (showFront)
                {  _view.ShowFront();}
                else
                { _view.ShowBack();}

                // Rotate to final position
                await cardTransform.DORotate(new Vector3(0, showFront ? 180 : 0, 0), flipDuration / 2)
                    .SetEase(Ease.InOutQuad)
                    .SetLink(cardTransform.gameObject)
                    .WithCancellation(_disposeCts.Token);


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
            if (_isDisposed)
            {
                return;
            }
            _model.IsMatched = true;
            _isLocked = true;
            _view.SetInteractable(false);
            
            Transform cardTransform = _view.Transform;
            if (cardTransform != null)
            {
                _view.Transform.DOKill();
                cardTransform.DOScale(cardTransform.localScale * 1.15f, 0.2f)
                    .SetLoops(2, LoopType.Yoyo)
                    .SetEase(Ease.OutQuad)
                    .SetLink(cardTransform.gameObject)
                    .OnKill(() => {
                        if (_view?.Transform != null)
                        {
                            _view.Transform.localScale = Vector3.one;
                        }
                    });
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
            if (_isDisposed)
            {
                return;
            }
            _disposeCts?.Cancel();
            _disposeCts?.Dispose();
            _isDisposed = true;
            if (_view != null)
            {
                _view.OnClicked -= HandleViewClicked;
            }

            
            if (_view != null && _view.Transform != null)
            {
                _view?.Destroy();
            }

            Debug.Log($"[CardController] Disposed card {_model.Id}");
        }

        #endregion
    }
    
}