using System;
using CardMatch.Core.Enums;
using CardMatch.Models;
using Zenject;

namespace CardMatch.Interfaces
{
    public interface IGameManager: IInitializable, IDisposable
    {
        event Action<GameState> OnGameStateChanged;
        event Action OnGameStarted;
        event Action OnGameEnded;
        event Action<int, int> OnLevelVictory; // score, stars

        GameState CurrentState { get; }
        LevelData CurrentLevel { get; }

        void StartLevel(Difficulty difficulty, int levelNumber);
        void PauseGame();
        void ResumeGame();
        void EndGame();
        void ReturnToMenu();
        void RestartLevel();
    }
}