using CardMatch.Core;
using CardMatch.Core.Enums;
using DG.Tweening;
using Interfaces;
using TMPro;
using UnityEngine;
using Zenject;

namespace CardMatch.Managers
{
    public class UIManager : MonoBehaviour
    {
        [Header("Panels")] [SerializeField] private RectTransform topPanel;
        [SerializeField] private RectTransform pausePanel;
        [SerializeField] private RectTransform victoryPanel;
        [SerializeField] private RectTransform gameOverPanel; 

        [Header("Game Over Panel")]
        [SerializeField] private TextMeshProUGUI gameOverScoreText; 
        
        [Header("Top Panel")] [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI comboText;
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private TextMeshProUGUI levelInfoText;

        [Header("Victory Panel")] [SerializeField]
        private TextMeshProUGUI finalScoreText;

        [SerializeField] private UnityEngine.UI.Image[] starImages;

        [Header("Layout Settings")] [SerializeField]
        private float topPanelPortraitHeight = 120f;

        [SerializeField] private float topPanelLandscapeHeight = 80f;

        private IOrientationManager _orientationManager;
        private bool _isPortrait;

        [Inject]
        public void Construct(IOrientationManager orientationManager)
        {
            _orientationManager = orientationManager;
        }

        private void Start()
        {
            if (_orientationManager != null)
            {
                _orientationManager.OnPortraitModeChanged += OnOrientationChanged;
                OnOrientationChanged(_orientationManager.IsPortrait);
            }

            HideAllPanels();
        }

        private void OnDestroy()
        {
            if (_orientationManager != null)
            {
                _orientationManager.OnPortraitModeChanged -= OnOrientationChanged;
            }
        }

        private void OnOrientationChanged(bool isPortrait)
        {
            _isPortrait = isPortrait;
            AdjustLayoutForOrientation();
        }
        public void ShowGameOverPanel()
        {
            if (gameOverPanel == null) return;

            gameOverPanel.gameObject.SetActive(true);
    
            if (gameOverScoreText != null)
            {
                gameOverScoreText.text = scoreText.text;
            }

            AnimatePanelIn(gameOverPanel);
            Debug.Log("[UIManager] Game Over panel shown");
        }

        private void AdjustLayoutForOrientation()
        {
            if (topPanel == null) return;

            float targetHeight = _isPortrait ? topPanelPortraitHeight : topPanelLandscapeHeight;
            topPanel.sizeDelta = new Vector2(topPanel.sizeDelta.x, targetHeight);

            float fontSize = _isPortrait ? 28 : 24;
            if (scoreText != null) scoreText.fontSize = fontSize;
            if (comboText != null) comboText.fontSize = fontSize - 4;
            if (timerText != null) timerText.fontSize = fontSize - 4;
        }

        public void UpdateScore(int score)
        {
            if (scoreText != null)
            {
                scoreText.text = $"Score: {score}";
                AnimateTextPulse(scoreText.transform);
            }
        }

        public void UpdateCombo(int combo)
        {
            if (comboText != null)
            {
                comboText.text = combo > 0 ? $"Combo: x{combo}" : "";
                if (combo > 0)
                {
                    AnimateTextPulse(comboText.transform);
                }
            }
        }

        public void UpdateTimer(float timeRemaining)
        {
            if (timerText == null) return;

            if (timeRemaining < 0)
            {
                // No time limit
                timerText.text = "Time: ∞";
                timerText.color = Color.white;
            }
            else
            {
                int seconds = Mathf.CeilToInt(timeRemaining);
                timerText.text = $"Time: {seconds}s";
                
                if (seconds <= 10)
                {
                    timerText.color = Color.red;
                }
                else if (seconds <= 30)
                {
                    timerText.color = Color.yellow;
                }
                else
                {
                    timerText.color = Color.white;
                }
            }
        }

        public void UpdateLevelInfo(string levelInfo)
        {
            if (levelInfoText != null)
            {
                levelInfoText.text = levelInfo;
            }
        }

        public void HandleGameStateChange(GameState state)
        {
            switch (state)
            {
                case GameState.Playing:
                    HideAllPanels();
                    break;
                case GameState.Paused:
                    ShowPausePanel();
                    break;
                case GameState.Victory:
                    break;
                case GameState.GameOver: 
                    ShowGameOverPanel();
                    break;
            }
        }

        public void ShowVictory(int finalScore, int stars)
        {
            if (victoryPanel == null) return;

            victoryPanel.gameObject.SetActive(true);

            if (finalScoreText != null)
            {
                finalScoreText.text = $"Final Score: {finalScore:N0}";
            }

            UpdateStars(stars);
            AnimatePanelIn(victoryPanel);
        }

        private void UpdateStars(int count)
        {
            if (starImages == null) return;

            for (int i = 0; i < starImages.Length; i++)
            {
                if (starImages[i] != null)
                {
                    starImages[i].enabled = i < count;

                    if (i < count)
                    {
                        starImages[i].transform.localScale = Vector3.zero;
                        starImages[i].transform.DOScale(1f, 0.5f)
                            .SetDelay(i * 0.2f)
                            .SetEase(Ease.OutBack);
                    }
                }
            }
        }

        private void ShowPausePanel()
        {
            if (pausePanel != null)
            {
                pausePanel.gameObject.SetActive(true);
                AnimatePanelIn(pausePanel);
            }
        }

        private void HideAllPanels()
        {
            if (pausePanel != null) pausePanel.gameObject.SetActive(false);
            if (victoryPanel != null) victoryPanel.gameObject.SetActive(false);
            if (gameOverPanel != null) gameOverPanel.gameObject.SetActive(false);
        }

        private void AnimatePanelIn(RectTransform panel)
        {
            panel.localScale = Vector3.zero;
            panel.DOScale(1f, Constants.UI_TRANSITION_DURATION)
                .SetEase(Ease.OutBack);
        }

        private void AnimateTextPulse(Transform textTransform)
        {
            textTransform.DOKill();
            textTransform.DOPunchScale(Vector3.one * 0.2f, 0.3f, 1, 0.5f);
        }
    }
}