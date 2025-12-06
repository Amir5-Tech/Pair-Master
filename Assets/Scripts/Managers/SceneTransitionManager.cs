using System;
using CardMatch.Core;
using CardMatch.Core.Enums;
using CardMatch.Interfaces;
using UnityEngine;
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
            Debug.Log("[SceneTransition] LoadMenuScene called");
            
            // Clear selected level when going back to menu
            _selectedDifficulty = default;
            _selectedLevel = 0;
            OnSceneLoadStarted?.Invoke();

            if (SceneManager.GetSceneByName(Constants.GAME_SCENE).isLoaded)
            {
                Debug.Log("[SceneTransition] Unloading GameScene");
                SceneManager.UnloadSceneAsync(Constants.GAME_SCENE);
            }

            SceneManager.LoadScene(Constants.MENU_SCENE, LoadSceneMode.Single);
        }

        public void LoadGameScene(Difficulty difficulty, int levelNumber)
        {
            Debug.Log($"[SceneTransition] LoadGameScene called: {difficulty} - Level {levelNumber}");
            
            // SET VALUES FIRST - BEFORE loading scene
            _selectedDifficulty = difficulty;
            _selectedLevel = levelNumber;
            Debug.Log($"[SceneTransition] Values set - Difficulty: {_selectedDifficulty}, Level: {_selectedLevel}");

            OnSceneLoadStarted?.Invoke();
            
            // Now load the scene
            Debug.Log($"[SceneTransition] Loading scene: {Constants.GAME_SCENE}");
            SceneManager.LoadSceneAsync(Constants.GAME_SCENE, LoadSceneMode.Single);
        }

        public void UnloadGameScene()
        {
            Debug.Log("[SceneTransition] UnloadGameScene called");
            
            if (SceneManager.GetSceneByName(Constants.GAME_SCENE).isLoaded)
            {
                _selectedDifficulty = default;
                _selectedLevel = 0;
                SceneManager.UnloadSceneAsync(Constants.GAME_SCENE);
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Debug.Log($"[SceneTransition] OnSceneLoaded: {scene.name}, Mode: {mode}");
            Debug.Log($"[SceneTransition] Current values - Difficulty: {_selectedDifficulty}, Level: {_selectedLevel}");
            
            OnSceneLoadCompleted?.Invoke();

            if (scene.name == Constants.GAME_SCENE)
            {
                Debug.Log("[SceneTransition] Setting GameScene as active");
                SceneManager.SetActiveScene(scene);
            }
        }
    }
}