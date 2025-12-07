using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CardMatch.Core.Enums;
using CardMatch.Core.SO;
using CardMatch.Interfaces;
using Cysharp.Threading.Tasks;
using Interfaces;

namespace CardMatch.Services
{
    public class MatchValidator: IMatchValidator
    {
        public event Action<bool> OnMatchValidated;
        private readonly IScoreManager _scoreManager;
        private readonly GameConfig _config;

        private List<ICardController> _selectedCards;
        private bool _isProcessing;
        private Difficulty _currentDifficulty;

        public MatchValidator(
            IScoreManager scoreManager,
            GameConfig config)
        {
            _scoreManager = scoreManager;
            _config = config;
            _selectedCards = new List<ICardController>();
            OnMatchValidated = null;
        }

        public void SetCurrentDifficulty(Difficulty difficulty)
        {
            _currentDifficulty = difficulty;
        }

        public async UniTask<bool> ProcessCardSelection(ICardController card)
        {
            if (_isProcessing || card == null)
                return false;

            _isProcessing = true;
            _selectedCards.Add(card);

            await card.FlipAsync(true);

            if (_selectedCards.Count < 2)
            {
                _isProcessing = false;
                return false;
            }

            bool isMatch = CheckMatch(_selectedCards[0], _selectedCards[1]);

            await Task.Delay((int)(_config.MatchDelay * 1000));

            if (isMatch)
            {
                await HandleMatch();
            }
            else
            {
                await HandleMismatch();
            }

            _selectedCards.Clear();
            _isProcessing = false;

            OnMatchValidated?.Invoke(isMatch);
            return isMatch;
        }

        private bool CheckMatch(ICardController card1, ICardController card2)
        {
            return card1.Model.IsPairWith(card2.Model);
        }

        private async UniTask HandleMatch()
        {
            foreach (var card in _selectedCards)
            {
                card.SetMatched();
            }
            
            _scoreManager?.AddMatchScore(_currentDifficulty);
            await UniTask.CompletedTask;
        }

        private async UniTask HandleMismatch()
        {
            _scoreManager?.ResetCombo();
            foreach (var card in _selectedCards)
            {
                await card.FlipAsync(false);
            }
        }
    }
}