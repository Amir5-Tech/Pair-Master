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
        private string _currentScene;
        public Difficulty SelectedDifficulty => _selectedDifficulty;
        public int SelectedLevel => _selectedLevel;
        
        public string CurrentScene { get =>  _currentScene; }
        [Inject]
        public void Initialize()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            _currentScene =  Constants.MENU_SCENE;
        }

        public void LoadMenuScene()
        {
            Debug.Log("[SceneTransition] LoadMenuScene called");
            
            // Clear selected level when going back to menu
            _selectedDifficulty = default;
            _selectedLevel = 0;
            OnSceneLoadStarted?.Invoke();
            

            SceneManager.LoadScene(Constants.MENU_SCENE, LoadSceneMode.Single);
        }

        public void LoadGameScene(Difficulty difficulty, int levelNumber)
        {
            Debug.Log($"[SceneTransition] LoadGameScene called: {difficulty} - Level {levelNumber}");
            
            _selectedDifficulty = difficulty;
            _selectedLevel = levelNumber;
            Debug.Log($"[SceneTransition] Values set - Difficulty: {_selectedDifficulty}, Level: {_selectedLevel}");

            OnSceneLoadStarted?.Invoke();
            
            // Now load the scene
            Debug.Log($"[SceneTransition] Loading scene: {Constants.GAME_SCENE}");
            SceneManager.LoadScene(Constants.GAME_SCENE, LoadSceneMode.Single);
        }

       

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Debug.Log($"[SceneTransition] OnSceneLoaded: {scene.name}, Mode: {mode}");
            Debug.Log($"[SceneTransition] Current values - Difficulty: {_selectedDifficulty}, Level: {_selectedLevel}");
            _currentScene = scene.name;
            OnSceneLoadCompleted?.Invoke();
        }
    }
}