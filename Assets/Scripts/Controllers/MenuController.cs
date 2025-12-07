using System;
using CardMatch.Core.Enums;
using CardMatch.Interfaces;
using CardMatch.Models;
using CardMatch.Views;
using UnityEngine;
using Zenject;
using AudioType = UnityEngine.AudioType;

namespace CardMatch.Controllers
{
    public class MenuController : MonoBehaviour
    {
        [SerializeField] private MenuView menuView;
        [SerializeField] private LevelSelectionView levelSelectionView;

        private ISceneTransitionManager _sceneManager;
        private IProgressionManager _progressionManager;

        [Inject]
        public void Construct(
            ISceneTransitionManager sceneManager,
            IProgressionManager progressionManager)
        {
            _sceneManager = sceneManager;
            _progressionManager = progressionManager;
        }

        private void Start()
        {
            if (menuView != null)
            {
                menuView.OnDifficultySelected += ShowLevelSelection;
            }

            if (levelSelectionView != null)
            {
                levelSelectionView.OnLevelSelected += StartLevel;
                levelSelectionView.OnBackPressed += ShowMainMenu;
            }
            
            ShowMainMenu();
           
        }

        private void OnEnable()
        {
            DisplayPlayerStats();
        }

        private void OnDestroy()
        {
            if (menuView != null)
            {
                menuView.OnDifficultySelected -= ShowLevelSelection;
            }

            if (levelSelectionView != null)
            {
                levelSelectionView.OnLevelSelected -= StartLevel;
                levelSelectionView.OnBackPressed -= ShowMainMenu;
            }
        }

        private void ShowMainMenu()
        {
            if (menuView != null) menuView.Show();
            if (levelSelectionView != null) levelSelectionView.Hide();
        }

        private void ShowLevelSelection(Difficulty difficulty)
        {
            var levels = _progressionManager.GetLevelsForDifficulty(difficulty);
            
            // Get earned stars for each level
            var earnedStars = new System.Collections.Generic.Dictionary<string, int>();
            var progress = _progressionManager.Progress;
            foreach (var level in levels)
            {
                int stars = progress.GetStarsForLevel(difficulty, level.levelNumber);
                earnedStars[$"{difficulty}_{level.levelNumber}"] = stars;
            }

            levelSelectionView.DisplayLevels(levels, earnedStars);
            
            if (menuView != null) menuView.Hide();
            if (levelSelectionView != null) levelSelectionView.Show();
        }

        private void StartLevel(Difficulty difficulty, int levelNumber)
        {
            if (!_progressionManager.Progress.IsLevelUnlocked(difficulty, levelNumber))
            {
                Debug.LogWarning($"[MenuController] Level {difficulty}-{levelNumber} is locked!");
                return;
            }

            _sceneManager.LoadGameScene(difficulty, levelNumber);
        }

        private void DisplayPlayerStats()
        {
            _progressionManager.ForceUpdateProgress();
            PlayerProgress progress = _progressionManager.Progress;
            int totalCompleted = _progressionManager.GetTotalCompletedLevels();
            
            if (menuView != null)
            {
                menuView.UpdateStats(
                    totalCompleted,
                    progress.TotalScore,
                    progress.UnlockedFeatures.Count
                );
            }
        }
    }
}