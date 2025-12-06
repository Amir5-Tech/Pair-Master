using System;
using CardMatch.Core.Enums;
using CardMatch.Interfaces;
using CardMatch.Models;
using Interfaces;
using UnityEngine;
using Zenject;


namespace CardMatch.Managers
{
    public class GameManager: IGameManager, IInitializable, IDisposable
    {
        public event Action<GameState> OnGameStateChanged;
        public event Action OnGameStarted;
        public event Action OnGameEnded;
        public event Action<int, int> OnLevelVictory;

        private GameState _currentState;
        private readonly IBoardManager _boardManager;
        private readonly IScoreManager _scoreManager;
        private readonly IProgressionManager _progressionManager;
        private readonly ISceneTransitionManager _sceneManager;

        private LevelData _currentLevel;
        private float _levelStartTime;
        private int _matchesFound;
        private int _totalMatches;

        public GameState CurrentState => _currentState;
        public LevelData CurrentLevel => _currentLevel;

        public GameManager(
            IBoardManager boardManager,
            IScoreManager scoreManager,
            IProgressionManager progressionManager,
            ISceneTransitionManager sceneManager)
        {
            _boardManager = boardManager;
            _scoreManager = scoreManager;
            _progressionManager = progressionManager;
            _sceneManager = sceneManager;
        }
        [Inject]
        public void Initialize()
        {
            ChangeState(GameState.Idle);
            _sceneManager.OnSceneLoadCompleted += OnGameSceneLoaded;
            _boardManager.OnMatchFound += OnMatchFound;
        }

        public void Dispose()
        {
            _sceneManager.OnSceneLoadCompleted -= OnGameSceneLoaded;
            _boardManager.OnMatchFound -= OnMatchFound;
        }

        private void OnGameSceneLoaded()
        {
            if (_sceneManager.SelectedDifficulty != default)
            {
                StartLevel(_sceneManager.SelectedDifficulty, _sceneManager.SelectedLevel);
            }
        }

        public void StartLevel(Difficulty difficulty, int levelNumber)
        {
            _currentLevel = _progressionManager.GetLevel(difficulty, levelNumber);

            if (_currentLevel == null || _currentLevel.isLocked)
            {
                Debug.LogError($"[GameManager] Level {difficulty}-{levelNumber} not available");
                return;
            }

            _scoreManager.ResetScore();
            _matchesFound = 0;
            _totalMatches = _currentLevel.GetTotalCards() / 2;
            _levelStartTime = Time.time;

            _boardManager.GenerateBoard(_currentLevel);

            ChangeState(GameState.Playing);
            OnGameStarted?.Invoke();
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