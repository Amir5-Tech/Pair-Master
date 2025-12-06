using System;
using CardMatch.Core.Enums;

namespace Interfaces
{
    public interface IScoreManager
    {
        event Action<int> OnScoreChanged;
        event Action<int> OnComboChanged;
        int CurrentScore { get; }
        int CurrentCombo { get; }
        void ResetScore();
        void SetScore(int score);
        void AddMatchScore(Difficulty difficulty);
        void ResetCombo();
    }
}