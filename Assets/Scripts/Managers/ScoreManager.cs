using System;
using CardMatch.Core.Enums;
using CardMatch.Core.SO;
using Interfaces;

namespace CardMatch.Managers
{
    public class ScoreManager: IScoreManager
    {
        public event Action<int> OnScoreChanged;
        public event Action<int> OnComboChanged;

        private int _currentScore;
        private int _currentCombo;
        private readonly GameConfig _config;

        public int CurrentScore => _currentScore;
        public int CurrentCombo => _currentCombo;

        public ScoreManager(GameConfig config)
        {
            _config = config;
        }

        public void ResetScore()
        {
            _currentScore = 0;
            _currentCombo = 0;
            OnScoreChanged?.Invoke(_currentScore);
            OnComboChanged?.Invoke(_currentCombo);
        }

        public void SetScore(int score)
        {
            _currentScore = score;
            OnScoreChanged?.Invoke(_currentScore);
        }

        public void AddMatchScore(Difficulty difficulty)
        {
            _currentCombo++;

            int baseScore = _config.BaseMatchScore;
            int comboBonus = _currentCombo * _config.ComboMultiplier;
            float difficultyMultiplier = _config.GetSettings(difficulty).scoreMultiplier;

            int earnedScore = (int)((baseScore + comboBonus) * difficultyMultiplier);
            _currentScore += earnedScore;

            OnScoreChanged?.Invoke(_currentScore);
            OnComboChanged?.Invoke(_currentCombo);
        }

        public void ResetCombo()
        {
            _currentCombo = 0;
            OnComboChanged?.Invoke(_currentCombo);
        }
    }
}