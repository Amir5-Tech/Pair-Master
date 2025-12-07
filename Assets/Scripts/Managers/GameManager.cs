using System;
using CardMatch.Core;
using CardMatch.Core.Enums;
using CardMatch.Interfaces;
using CardMatch.Models;
using Interfaces;
using Unity.Burst.CompilerServices;
using UnityEngine;
using Zenject;


namespace CardMatch.Managers
{
    public class GameManager: IGameManager
    {
        public event Action<GameState> OnGameStateChanged;
        public event Action OnGameStarted;
        public event Action OnGameEnded;
        public event Action<int, int> OnLevelVictory;

        private GameState _currentState;
        private readonly IBoardManager _boardManager;
        private readonly IScoreManager _scoreManager;
        private readonly IProgressionManager _progressionManager;
       [Inject] private readonly ISceneTransitionManager _sceneManager;

        private LevelData _currentLevel;
        private float _levelStartTime;
        private int _matchesFound;
        private int _totalMatches;

        public GameState CurrentState => _currentState;
        public LevelData CurrentLevel => _currentLevel;
        [Inject]
        public GameManager(
            IBoardManager boardManager,
            IScoreManager scoreManager,
            IProgressionManager progressionManager)
        {
            _boardManager = boardManager;
            _scoreManager = scoreManager;
            _progressionManager = progressionManager;
        }
        [Inject]
        public void Initialize()
        {
            Debug.Log("[GameManager] Initializing...");
            ChangeState(GameState.Idle);
        
            // Subscribe to scene load event
            _sceneManager.OnSceneLoadCompleted += OnGameSceneLoaded;
        
            // Subscribe to board events
            _boardManager.OnMatchFound += OnMatchFound;
        
            Debug.Log("[GameManager] Initialization complete");
        }
        public void Dispose()
        {
            _sceneManager.OnSceneLoadCompleted -= OnGameSceneLoaded;
            _boardManager.OnMatchFound -= OnMatchFound;
        }

        private void OnGameSceneLoaded()
        {
            if (_sceneManager.CurrentScene.Equals(Constants.MENU_SCENE))
            {
                return;
            }

            Debug.Log($"[GameManager] OnGameSceneLoaded called: {_sceneManager.CurrentScene}");
            Debug.Log($"[GameManager] Selected Difficulty: {_sceneManager.SelectedDifficulty}");
            Debug.Log($"[GameManager] Selected Level: {_sceneManager.SelectedLevel}");
            // Check if we're loading into GameScene with a level selected
            if (_sceneManager.SelectedLevel > 0)
            {
                Debug.Log($"[GameManager] Auto-starting: {_sceneManager.SelectedDifficulty} - Level {_sceneManager.SelectedLevel}");
                StartLevel(_sceneManager.SelectedDifficulty, _sceneManager.SelectedLevel);
            }
            else
            {
                Debug.LogWarning("[GameManager] No level selected - game won't start automatically");
            }
        }


        public void StartLevel(Difficulty difficulty, int levelNumber)
        {
            Debug.Log($"[GameManager] StartLevel called: {difficulty} - Level {levelNumber}");
        
            _currentLevel = _progressionManager.GetLevel(difficulty, levelNumber);

            if (_currentLevel == null)
            {
                Debug.LogError($"[GameManager] Level not found: {difficulty} - {levelNumber}");
                return;
            }
        
            if (_currentLevel.isLocked)
            {
                Debug.LogError($"[GameManager] Level is locked: {difficulty} - {levelNumber}");
                return;
            }

            Debug.Log($"[GameManager] Level loaded: {_currentLevel.GetLevelTitle()}");
            Debug.Log($"[GameManager] Board size: {_currentLevel.rows}x{_currentLevel.columns}");

            _scoreManager.ResetScore();
            _matchesFound = 0;
            _totalMatches = _currentLevel.GetTotalCards() / 2;
            _levelStartTime = Time.time;

            Debug.Log($"[GameManager] Generating board with {_totalMatches} pairs...");
            _boardManager.GenerateBoard(_currentLevel);

            ChangeState(GameState.Playing);
            OnGameStarted?.Invoke();
        
            Debug.Log("[GameManager] Level started successfully!");
        }

        private void OnMatchFound()
        {
            _matchesFound++;
            _scoreManager.AddMatchScore(_currentLevel.difficulty);

            if (_matchesFound >= _totalMatches)
            {
                HandleVictory();
            }
        }

        private void HandleVictory()
        {
            ChangeState(GameState.Victory);

            int finalScore = _scoreManager.CurrentScore;
            float timeTaken = Time.time - _levelStartTime;

            if (_currentLevel.timeLimit > 0)
            {
                float timeRemaining = _currentLevel.timeLimit - timeTaken;
                if (timeRemaining > 0)
                {
                    int timeBonus = (int)(timeRemaining * 10);
                    finalScore += timeBonus;
                }
            }

            _progressionManager.CompleteLevel(
                _currentLevel.difficulty,
                _currentLevel.levelNumber,
                finalScore
            );

            int stars = CalculateStars(finalScore);
            
            OnLevelVictory?.Invoke(finalScore, stars);
            OnGameEnded?.Invoke();
        }

        private int CalculateStars(int score)
        {
            float ratio = (float)score / _currentLevel.targetScore;
            if (ratio >= 1.5f) return 3;
            if (ratio >= 1.0f) return 2;
            return 1;
        }

        public void PauseGame()
        {
            if (_currentState == GameState.Playing)
            {
                ChangeState(GameState.Paused);
            }
        }

        public void ResumeGame()
        {
            if (_currentState == GameState.Paused)
            {
                ChangeState(GameState.Playing);
            }
        }

        public void EndGame()
        {
            ChangeState(GameState.GameOver);
            _boardManager.LockBoard();
            OnGameEnded?.Invoke();
        }

        public void ReturnToMenu()
        {
            ChangeState(GameState.Idle);
            _sceneManager.LoadMenuScene();
        }

        public void RestartLevel()
        {
            StartLevel(_currentLevel.difficulty, _currentLevel.levelNumber);
        }

        private void ChangeState(GameState newState)
        {
            if (_currentState == newState) return;

            _currentState = newState;
            OnGameStateChanged?.Invoke(newState);
        }
    }
}