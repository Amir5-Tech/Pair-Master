#nullable  enable
using System;
using System.Collections.Generic;
using CardMatch.Core.Enums;
using CardMatch.Models;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CardMatch.Views
{
    public class LevelButton : MonoBehaviour
    {
        public event Action? OnClicked;

        [Header("UI References")]
        [SerializeField] private Button button= null!;
        [SerializeField] private TextMeshProUGUI levelNumberText= null!;
        [SerializeField] private TextMeshProUGUI targetScoreText= null!;
        [SerializeField] private List<Image> stars = new();
        [SerializeField] private GameObject lockedOverlay = null!;
        [SerializeField] private Image unlockIconImage= null!;

        private LevelData _levelData = new();

        private void Awake()
        {
            if (button != null)
            {
                button.onClick.AddListener(HandleClick);
            }
        }

        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(HandleClick);
            }
        }

        public void Setup(LevelData levelData, int earnedStars = 0)
        {
            _levelData = levelData;
            if (levelNumberText != null)
            {
                levelNumberText.text = $"Level {levelData.levelNumber}";
            }
            
            if (targetScoreText != null)
            {
                targetScoreText.text = $"Target: {levelData.targetScore}";
            }
            
            UpdateStars(earnedStars);
            SetLockedState(levelData.isLocked);
            
            if (unlockIconImage != null)
            {
                unlockIconImage.gameObject.SetActive(
                    levelData.unlockedFeature != UnlockableFeature.None
                );
            }
            if (button != null)
            {
                button.interactable = !levelData.isLocked;
            }
        }

        private void UpdateStars(int count)
        {
            if (stars.Count == 0) return;

            for (int i = 0; i < stars.Count; i++)
            {
                if (stars[i] != null)
                {
                    stars[i].enabled = i < count;
                }
            }
        }

        private void SetLockedState(bool isLocked)
        {
            if (lockedOverlay != null)
            {
                lockedOverlay.SetActive(isLocked);
            }
        }

        private void HandleClick()
        {
            if (_levelData is { isLocked: false })
            {
                OnClicked?.Invoke();
            }
        }
    }
}