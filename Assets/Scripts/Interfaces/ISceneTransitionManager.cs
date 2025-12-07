using System;
using CardMatch.Core.Enums;

namespace CardMatch.Interfaces
{
    public interface ISceneTransitionManager
    {
        event Action OnSceneLoadStarted;
        event Action OnSceneLoadCompleted;
        Difficulty SelectedDifficulty { get; }
        int SelectedLevel { get; }
        void LoadMenuScene();
        void LoadGameScene(Difficulty difficulty, int levelNumber);
        string CurrentScene { get; }
        
    }
}