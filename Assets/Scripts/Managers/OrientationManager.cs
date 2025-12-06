using System;
using Interfaces;
using UnityEngine;
using Zenject;
using Screen = UnityEngine.Device.Screen;

namespace CardMatch.Managers
{
    public class OrientationManager: IOrientationManager, ITickable
    {
        public event Action<ScreenOrientation> OnOrientationChanged;
        public event Action<bool> OnPortraitModeChanged;

        private ScreenOrientation _currentOrientation;
        private bool _isPortrait;

        public bool IsPortrait => _isPortrait;
        public bool IsLandscape => !_isPortrait;
        public ScreenOrientation CurrentOrientation => _currentOrientation;

        public OrientationManager()
        {
            UpdateOrientation();
        }
        [Inject]
        public void Tick()
        {
            if (Screen.orientation != _currentOrientation)
            {
                UpdateOrientation();
            }
        }

        private void UpdateOrientation()
        {
            _currentOrientation = Screen.orientation;
            bool wasPortrait = _isPortrait;
            
            _isPortrait = Screen.height > Screen.width;

            OnOrientationChanged?.Invoke(_currentOrientation);
            
            if (wasPortrait != _isPortrait)
            {
                OnPortraitModeChanged?.Invoke(_isPortrait);
                Debug.Log($"[Orientation] Changed to: {(_isPortrait ? "Portrait" : "Landscape")}");
            }
        }

        public void LockOrientation(ScreenOrientation orientation)
        {
            Screen.orientation = orientation;
            Screen.autorotateToPortrait = false;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = false;
            Screen.autorotateToLandscapeRight = false;
        }

        public void UnlockOrientation()
        {
            Screen.orientation = ScreenOrientation.AutoRotation;
            Screen.autorotateToPortrait = true;
            Screen.autorotateToPortraitUpsideDown = true;
            Screen.autorotateToLandscapeLeft = true;
            Screen.autorotateToLandscapeRight = true;
        }
    }
}