#nullable enable
using System;
using System.Collections.Generic;
using CardMatch.Core.Enums;
using CardMatch.Models;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CardMatch.Views
{
    public class LevelSelectionView : MonoBehaviour
    {
        public event Action<Difficulty, int>? OnLevelSelected;
        public event Action? OnBackPressed;

        [Header("UI Elements")]
        [SerializeField] private Transform levelButtonContainer = null!;
        [SerializeField] private GameObject levelButtonPrefab = null!;
        [SerializeField] private Button backButton = null!;
        [SerializeField] private TextMeshProUGUI titleText = null!;

        private List<LevelButton> _levelButtons = new();
        private Difficulty _currentDifficulty;

        private void Awake()
        {
            if (backButton != null)
            {
                backButton.onClick.AddListener(() => OnBackPressed?.Invoke());
            }
        }

        private void OnDestroy()
        {
            if (backButton != null)
            {
                backButton.onClick.RemoveAllListeners();
            }
        }

        public void DisplayLevels(List<LevelData>? levels, Dictionary<string, int> earnedStars = null!)
        {
            ClearButtons();

            if (levels == null || levels.Count == 0) return;

            _currentDifficulty = levels[0].difficulty;
            
            if (titleText != null)
            {
                titleText.text = $"{_currentDifficulty} Difficulty";
            }

            foreach (var level in levels)
            {
                GameObject buttonObj = Instantiate(levelButtonPrefab, levelButtonContainer);
                LevelButton levelButton = buttonObj.GetComponent<LevelButton>();

                if (levelButton == null)
                {
                    continue;
                }
                int stars = 0;
                if (earnedStars != null)
                {
                    string key = $"{level.difficulty}_{level.levelNumber}";
                    stars = earnedStars.GetValueOrDefault(key, 0);
                }

                levelButton.Setup(level, stars);
                levelButton.OnClicked += () => HandleLevelSelected(level);
                _levelButtons.Add(levelButton);
            }
        }

        private void HandleLevelSelected(LevelData level)
        {
            OnLevelSelected?.Invoke(level.difficulty, level.levelNumber);
        }

        private void ClearButtons()
        {
            foreach (var button in _levelButtons)
            {
                if (button != null)
                {
                    Destroy(button.gameObject);
                }
            }
            _levelButtons.Clear();
        }

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}