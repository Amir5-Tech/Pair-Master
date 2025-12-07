using CardMatch.Core;
using CardMatch.Core.Enums;
using CardMatch.Interfaces;
using CardMatch.Managers;
using Interfaces;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace CardMatch.Controllers
{
    public class GameController: MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private UIManager uiManager;

        [Header("Pause Buttons")]
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button pauseMenuButton;

        [Header("Victory Buttons")]
        [SerializeField] private Button nextLevelButton;
        [SerializeField] private Button victoryMenuButton;
        
        [Header("Game Over Buttons")] 
        [SerializeField] private Button gameOverRestartButton;
        [SerializeField] private Button gameOverMenuButton;

        private IGameManager _gameManager;
        private IScoreManager _scoreManager;
        private IBoardManager _boardManager;
        private IProgressionManager _progressionManager;

        private float _currentTime;
        private bool _isTimerActive;

        public bool IsTimerActive
        {
            get => _isTimerActive;
            set =>_isTimerActive = value;
        }

        [Inject]
        public void Construct(
            IGameManager gameManager,
            IScoreManager scoreManager,
            IBoardManager boardManager,
            IProgressionManager progressionManager)
        {
            _gameManager = gameManager;
            _scoreManager = scoreManager;
            _boardManager = boardManager;
            _progressionManager = progressionManager;
        }

        private void Awake()
        {
            InitializeBoardManager();
            SetupEventListeners();
            SetupButtonListeners();
            
        }

        private void Update()
        {
            if (!_isTimerActive || _gameManager.CurrentLevel == null)
            {
                return;
            }

            // Check if this level has a time limit enabled
            var currentLevel = _gameManager.CurrentLevel;
    
            if (currentLevel.timeLimit > 0)
            {
                _currentTime += Time.deltaTime;
                float remaining = currentLevel.timeLimit - _currentTime;
                
                if (remaining > 0)
                {
                    uiManager.UpdateTimer(remaining);
                }
                else
                {
                
                    _isTimerActive = false;
                    _gameManager.EndGame();
                    
                }
            }
            else
            {
                uiManager.UpdateTimer(-1);
            }
        }

        private void OnDestroy()
        {
            _gameManager.Dispose();
            RemoveEventListeners();
            RemoveButtonListeners();
        }

        private void InitializeBoardManager()
        {
            var cameraController = Camera.main?.GetComponent<CameraController>();
            if (cameraController != null)
            {
                _boardManager.Initialize(cameraController);
            }
        }

        private void SetupEventListeners()
        {
            _gameManager.OnGameStateChanged += HandleGameStateChanged;
            _gameManager.OnGameStarted += HandleGameStarted;
            _gameManager.OnLevelVictory += HandleLevelVictory;
            _scoreManager.OnScoreChanged += uiManager.UpdateScore;
            _scoreManager.OnComboChanged += uiManager.UpdateCombo;
        }

        private void RemoveEventListeners()
        {
            if (_gameManager != null)
            {
                _gameManager.OnGameStateChanged -= HandleGameStateChanged;
                _gameManager.OnGameStarted -= HandleGameStarted;
                _gameManager.OnLevelVictory -= HandleLevelVictory;
            }

            if (_scoreManager != null)
            {
                _scoreManager.OnScoreChanged -= uiManager.UpdateScore;
                _scoreManager.OnComboChanged -= uiManager.UpdateCombo;
            }
        }

        private void SetupButtonListeners()
        {
            if (pauseButton != null)
            {
                pauseButton.onClick.AddListener(() => _gameManager.PauseGame());
            }

            if (resumeButton != null)
            {
                resumeButton.onClick.AddListener(() => _gameManager.ResumeGame());
            }

            if (restartButton != null)
            {
                restartButton.onClick.AddListener(() => _gameManager.RestartLevel());
            }

            if (pauseMenuButton != null)
            {
                pauseMenuButton.onClick.AddListener(() => _gameManager.ReturnToMenu());
            }

            if (nextLevelButton != null)
            {
                nextLevelButton.onClick.AddListener(LoadNextLevel);
            }

            if (victoryMenuButton != null)
            {
                victoryMenuButton.onClick.AddListener(() => _gameManager.ReturnToMenu());
            }

            if (gameOverRestartButton != null)
            {
                gameOverRestartButton.onClick.AddListener(() => _gameManager.RestartLevel());
            }

            if (gameOverMenuButton != null)
            {
                gameOverMenuButton.onClick.AddListener(() => _gameManager.ReturnToMenu());
            }

        }

        private void RemoveButtonListeners()
        {
            if (pauseButton != null) pauseButton.onClick.RemoveAllListeners();
            if (resumeButton != null) resumeButton.onClick.RemoveAllListeners();
            if (restartButton != null) restartButton.onClick.RemoveAllListeners();
            if (nextLevelButton != null) nextLevelButton.onClick.RemoveAllListeners();
            if (pauseMenuButton != null) pauseMenuButton.onClick.RemoveAllListeners();
            if (victoryMenuButton != null) victoryMenuButton.onClick.RemoveAllListeners();
            if (gameOverMenuButton != null) gameOverMenuButton.onClick.RemoveAllListeners();
            if (gameOverRestartButton != null) gameOverRestartButton.onClick.RemoveAllListeners();
        }


        private void HandleGameStateChanged(GameState state)
        {
            uiManager.HandleGameStateChange(state);

            switch (state)
            {
                case GameState.Playing:
                    IsTimerActive = true;
                    break;
                case GameState.Paused:
                case GameState.Victory:
                case GameState.GameOver:
                    IsTimerActive = false;
                    break;
            }
        }

        private void HandleGameStarted()
        {
            _currentTime = 0f;
            IsTimerActive = true;

            if (_gameManager.CurrentLevel != null)
            {
                uiManager.UpdateLevelInfo(_gameManager.CurrentLevel.GetLevelTitle());
            }
        }

        private void HandleLevelVictory(int score, int stars)
        {
            IsTimerActive = false;
            uiManager.ShowVictory(score, stars);
        }

        private void LoadNextLevel()
        {
            if (_gameManager.CurrentLevel == null) return;

            var currentLevel = _gameManager.CurrentLevel;
            int nextLevel = currentLevel.levelNumber + 1;

            if (nextLevel <= Constants.LEVELS_PER_DIFFICULTY)
            {
                var nextLevelData = _progressionManager.GetLevel(currentLevel.difficulty, nextLevel);
                
                if (nextLevelData is { isLocked: false })
                {
                    _gameManager.StartLevel(currentLevel.difficulty, nextLevel);
                }
                else
                {
                    _gameManager.ReturnToMenu();
                }
            }
            else
            {
                _gameManager.ReturnToMenu();
            }
        }
    }
}