#nullable enable
using System.Collections.Generic;
using CardMatch.Core.Enums;
using UnityEngine;

namespace CardMatch.Models
{
    [System.Serializable]
    public class PlayerProgress
    {
        private Dictionary<Difficulty, DifficultyProgress> _progressByDifficulty = new()
        {
            { Difficulty.Easy, new DifficultyProgress() },
            { Difficulty.Medium, new DifficultyProgress() },
            { Difficulty.Hard, new DifficultyProgress() }
        };
        private List<UnlockableFeature> _unlockedFeatures = new();
        private int _totalScore = 0;

        public List<UnlockableFeature> UnlockedFeatures => _unlockedFeatures;

        public Dictionary<Difficulty, DifficultyProgress> ProgressByDifficulty => _progressByDifficulty;

        public int TotalScore
        {
            get => _totalScore;
             set => _totalScore = value;
        }

        public int GetCompletedLevels(Difficulty difficulty)
        {
            return _progressByDifficulty[difficulty].completedLevels.Count;
        }

        public bool IsLevelUnlocked(Difficulty difficulty, int levelNumber)
        {
            if (levelNumber == 1)
            {
                return true;
            }
            
            DifficultyProgress progress = _progressByDifficulty[difficulty];
            return progress.completedLevels.Contains(levelNumber - 1);
        }

        public void CompleteLevel(Difficulty difficulty, int levelNumber, int score, int stars)
        {
            DifficultyProgress progress = _progressByDifficulty[difficulty];
            
            if (!progress.completedLevels.Contains(levelNumber))
            {
                progress.completedLevels.Add(levelNumber);
            }

            string levelKey = $"{difficulty}_{levelNumber}";
            if (!progress.levelScores.ContainsKey(levelKey) || 
                score > progress.levelScores[levelKey])
            {
                progress.levelScores[levelKey] = score;
                progress.levelStars[levelKey] = stars;
            }
            _totalScore = TotalScore + score;
        }

        public bool HasFeature(UnlockableFeature feature)
        {
            return UnlockedFeatures.Contains(feature);
        }

        public int GetStarsForLevel(Difficulty difficulty, int levelNumber)
        {
            string levelKey = $"{difficulty}_{levelNumber}";
            DifficultyProgress progress = _progressByDifficulty[difficulty];
            
            return progress.levelStars.GetValueOrDefault(levelKey, 0);
        }

        public int GetHighScoreForLevel(Difficulty difficulty, int levelNumber)
        {
            string levelKey = $"{difficulty}_{levelNumber}"; 
            DifficultyProgress progress = _progressByDifficulty[difficulty];
            
            return progress.levelScores.GetValueOrDefault(levelKey, 0);
        }
    }
}