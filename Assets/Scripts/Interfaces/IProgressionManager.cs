using System;
using System.Collections.Generic;
using CardMatch.Core.Enums;
using CardMatch.Models;

namespace CardMatch.Interfaces
{
    public interface IProgressionManager
    {
        event Action<UnlockableFeature> OnFeatureUnlocked;
        event Action<Difficulty, int> OnLevelCompleted;
        PlayerProgress Progress { get; }
        LevelData GetLevel(Difficulty difficulty, int levelNumber);
        List<LevelData> GetLevelsForDifficulty(Difficulty difficulty);
        void CompleteLevel(Difficulty difficulty, int levelNumber, int finalScore);
        int GetTotalCompletedLevels();
        void ForceUpdateProgress();
    }
}