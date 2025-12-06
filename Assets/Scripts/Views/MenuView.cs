#nullable enable
using System;
using CardMatch.Core.Enums;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace CardMatch.Views
{
    public class MenuView : MonoBehaviour
    {
        public event Action<Difficulty>? OnDifficultySelected;

        [Header("Buttons")]
        [SerializeField] private Button easyButton = null!;
        [SerializeField] private Button mediumButton = null!;
        [SerializeField] private Button hardButton = null!;

        [Header("Stats Display")]
        [SerializeField] private TextMeshProUGUI levelsCompletedText = null!;
        [SerializeField] private TextMeshProUGUI totalScoreText = null!;
        [SerializeField] private TextMeshProUGUI featuresUnlockedText = null!;

        private void Awake()
        {
            if (easyButton != null)
                easyButton.onClick.AddListener(() => OnDifficultySelected?.Invoke(Difficulty.Easy));
            
            if (mediumButton != null)
                mediumButton.onClick.AddListener(() => OnDifficultySelected?.Invoke(Difficulty.Medium));
            
            if (hardButton != null)
                hardButton.onClick.AddListener(() => OnDifficultySelected?.Invoke(Difficulty.Hard));
        }

        private void OnDestroy()
        {
            if (easyButton != null) easyButton.onClick.RemoveAllListeners();
            if (mediumButton != null) mediumButton.onClick.RemoveAllListeners();
            if (hardButton != null) hardButton.onClick.RemoveAllListeners();
        }

        public void UpdateStats(int levelsCompleted, int totalScore, int featuresUnlocked)
        {
            if (levelsCompletedText != null)
                levelsCompletedText.text = $"Levels Completed: {levelsCompleted}/30";
            
            if (totalScoreText != null)
                totalScoreText.text = $"Total Score: {totalScore:N0}";
            
            if (featuresUnlockedText != null)
                featuresUnlockedText.text = $"Features Unlocked: {featuresUnlocked}/5";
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