#nullable enable
using System;
using System.Collections.Generic;
using CardMatch.Core;
using CardMatch.Core.Enums;
using CardMatch.Interfaces;
using CardMatch.Models;
using Interfaces;
using UnityEngine;
using Zenject;

namespace CardMatch.Managers
{
    public class ProgressionManager: IProgressionManager, IInitializable
    {
        public event Action<UnlockableFeature>? OnFeatureUnlocked;
        public event Action<Difficulty, int>? OnLevelCompleted;

        private PlayerProgress? _progress;
        private readonly ISaveManager _saveManager;
        private Dictionary<string, LevelData>? _levelDatabase;

        public PlayerProgress? Progress => _progress;

        public ProgressionManager(ISaveManager saveManager)
        {
            _saveManager = saveManager;
        }
        [Inject]
        public void Initialize()
        {
            ForceUpdateProgress();
        }

        private void InitializeLevelDatabase()
        {
            _levelDatabase = new Dictionary<string, LevelData>();

            // Easy Levels
            for (int i = 1; i <= Constants.LEVELS_PER_DIFFICULTY; i++)
            {
                int rows = 2 + (i / 3);
                int cols = 2 + (i / 4);

                var level = new LevelData
                {
                    difficulty = Difficulty.Easy,
                    levelNumber = i,
                    rows = Math.Min(rows, 4),
                    columns = Math.Min(cols, 3),
                    targetScore = 500 + (i * 100),
                    timeLimit = 0,
                    unlockedFeature = i == 3 ? UnlockableFeature.ComboBonus : UnlockableFeature.None,
                    isLocked = _progress != null && !_progress.IsLevelUnlocked(Difficulty.Easy, i)
                };

                _levelDatabase[$"Easy_{i}"] = level;
            }

            // Medium Levels
            for (int i = 1; i <= Constants.LEVELS_PER_DIFFICULTY; i++)
            {
                var level = new LevelData
                {
                    difficulty = Difficulty.Medium,
                    levelNumber = i,
                    rows = 4,
                    columns = 4 + (i > 5 ? 1 : 0),
                    targetScore = 1000 + (i * 200),
                    timeLimit = 180f - (i * 5), 
                    unlockedFeature = i == 2 ? UnlockableFeature.TimeChallenge : 
                        i == 5 ? UnlockableFeature.HintSystem : UnlockableFeature.None,
                    isLocked = _progress != null && !_progress.IsLevelUnlocked(Difficulty.Medium, i)
                };
                
                _levelDatabase[$"Medium_{i}"] = level;
            }

            // Hard Levels 
            for (int i = 1; i <= Constants.LEVELS_PER_DIFFICULTY; i++)
            {
                var level = new LevelData
                {
                    difficulty = Difficulty.Hard,
                    levelNumber = i,
                    rows = 5 + (i > 5 ? 1 : 0),
                    columns = 6,
                    targetScore = 2000 + (i * 300),
                    timeLimit = 240f - (i * 8),
                    unlockedFeature = i == 3 ? UnlockableFeature.PowerUps : 
                        i == 5 ? UnlockableFeature.LeaderBoard : UnlockableFeature.None,
                    isLocked = _progress != null && !_progress.IsLevelUnlocked(Difficulty.Hard, i)
                };
                
                _levelDatabase[$"Hard_{i}"] = level;
            }
        }

        public LevelData? GetLevel(Difficulty difficulty, int levelNumber)
        {
            string key = $"{difficulty}_{levelNumber}";
            return _levelDatabase!.GetValueOrDefault(key, null);
        }

        public List<LevelData> GetLevelsForDifficulty(Difficulty difficulty)
        {
            var levels = new List<LevelData>();
            for (int i = 1; i <= Constants.LEVELS_PER_DIFFICULTY; i++)
            {
                var level = GetLevel(difficulty, i);
                if (level == null)
                {
                    continue;
                }

                if (_progress != null)
                {
                    level.isLocked = !_progress.IsLevelUnlocked(difficulty, i);
                }
                levels.Add(level);
            }
            return levels;
        }

        public void CompleteLevel(Difficulty difficulty, int levelNumber, int finalScore)
        {
    
            int stars = CalculateStars(difficulty, levelNumber, finalScore);
            _progress?.CompleteLevel(difficulty, levelNumber, finalScore, stars);

            var level = GetLevel(difficulty, levelNumber);
            if (level != null && level.unlockedFeature != UnlockableFeature.None)
            {
                UnlockFeature(level.unlockedFeature);
            }
            
            int nextLevelNumber = levelNumber + 1;
            if (nextLevelNumber <= Constants.LEVELS_PER_DIFFICULTY)
            {
                var nextLevel = GetLevel(difficulty, nextLevelNumber);
                if (nextLevel != null)
                {
                    nextLevel.isLocked = false;
                }
            }

            OnLevelCompleted?.Invoke(difficulty, levelNumber);
            SaveProgress();
        }

        private int CalculateStars(Difficulty difficulty, int levelNumber, int score)
        {
            var level = GetLevel(difficulty, levelNumber);
            if (level == null) return 1;

            float ratio = (float)score / level.targetScore;
            return ratio switch
            {
                >= 1.5f => 3,
                >= 1.0f => 2,
                _ => 1
            };
        }

        private void UnlockFeature(UnlockableFeature feature)
        {
            if (_progress != null && _progress.UnlockedFeatures.Contains(feature))
            {
                return;
            }
            _progress?.UnlockedFeatures.Add(feature);
            OnFeatureUnlocked?.Invoke(feature);
        }

        private void LoadProgress()
        {
            _progress = _saveManager.LoadProgress();
            if (_progress != null)
            {
                return;
            }
            _progress = new PlayerProgress();
            SaveProgress();
        }

        private void SaveProgress()
        {
            _saveManager.SaveProgress(_progress);
        }

        public int GetTotalCompletedLevels()
        {
            int total = 0;
            if (_progress == null)
            {
                return total;
            }
            foreach (var kvp in _progress.ProgressByDifficulty)
            {
                total += kvp.Value.completedLevels.Count;
            }
            return total;
        }

        public void ForceUpdateProgress()
        {
            LoadProgress();
            InitializeLevelDatabase();
        }
    }
}