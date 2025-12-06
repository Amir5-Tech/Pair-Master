using System;
using CardMatch.Core;
using CardMatch.Core.Enums;
using CardMatch.Interfaces;
using UnityEngine.SceneManagement;
using Zenject;

namespace CardMatch.Managers
{
    public class SceneTransitionManager: ISceneTransitionManager, IInitializable
    {
        public event Action OnSceneLoadStarted;
        public event Action OnSceneLoadCompleted;

        private Difficulty _selectedDifficulty;
        private int _selectedLevel;

        public Difficulty SelectedDifficulty => _selectedDifficulty;
        public int SelectedLevel => _selectedLevel;
        [Inject]
        public void Initialize()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        public void LoadMenuScene()
        {
            OnSceneLoadStarted?.Invoke();

            if (SceneManager.GetSceneByName(Constants.GAME_SCENE).isLoaded)
            {
                SceneManager.UnloadSceneAsync(Constants.GAME_SCENE);
            }

            SceneManager.LoadScene(Constants.MENU_SCENE, LoadSceneMode.Single);
        }

        public void LoadGameScene(Difficulty difficulty, int levelNumber)
        {
            _selectedDifficulty = difficulty;
            _selectedLevel = levelNumber;

            OnSceneLoadStarted?.Invoke();
            SceneManager.LoadScene(Constants.GAME_SCENE, LoadSceneMode.Additive);
        }

        public void UnloadGameScene()
        {
            if (SceneManager.GetSceneByName(Constants.GAME_SCENE).isLoaded)
            {
                SceneManager.UnloadSceneAsync(Constants.GAME_SCENE);
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            OnSceneLoadCompleted?.Invoke();

            if (scene.name == Constants.GAME_SCENE)
            {
                SceneManager.SetActiveScene(scene);
            }
        }
    }
}