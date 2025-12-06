using UnityEngine;

namespace CardMatch.Controllers
{
    public class CameraController : MonoBehaviour
    {
      [Header("Camera Settings")]
        [SerializeField] private Camera _gameCamera;
        [SerializeField] private float _paddingPercent = 0.1f;
        
        private float _baseOrthographicSize = 6f;
        private float _currentAspectRatio;

        private void Start()
        {
            if (_gameCamera == null)
                _gameCamera = Camera.main;
                
            UpdateCameraForScreen();
        }

        private void Update()
        {
            float newAspect = (float)Screen.width / Screen.height;
            if (Mathf.Abs(newAspect - _currentAspectRatio) > 0.01f)
            {
                _currentAspectRatio = newAspect;
                UpdateCameraForScreen();
            }
        }

        public void AdjustCameraForBoard(int rows, int columns, Vector2 cardSize, Vector2 spacing)
        {
            float boardWidth = (columns * cardSize.x) + ((columns - 1) * spacing.x);
            float boardHeight = (rows * cardSize.y) + ((rows - 1) * spacing.y);

            boardWidth *= (1f + _paddingPercent);
            boardHeight *= (1f + _paddingPercent);

            float aspectRatio = (float)Screen.width / Screen.height;

            float heightSize = boardHeight / 2f;
            float widthSize = (boardWidth / 2f) / aspectRatio;

            float requiredSize = Mathf.Max(heightSize, widthSize);

            _gameCamera.orthographicSize = requiredSize;
            
            Debug.Log($"[Camera] Adjusted for {rows}x{columns} | Size: {requiredSize:F2} | Aspect: {aspectRatio:F2}");
        }

        private void UpdateCameraForScreen()
        {
            _currentAspectRatio = (float)Screen.width / Screen.height;
            
            if (_currentAspectRatio < 0.6f)
            {
                _gameCamera.orthographicSize = _baseOrthographicSize * 1.2f;
            }
            else if (_currentAspectRatio > 2.0f)
            {
                _gameCamera.orthographicSize = _baseOrthographicSize * 0.8f;
            }
            else
            {
                _gameCamera.orthographicSize = _baseOrthographicSize;
            }
        }

        public bool IsPortrait()
        {
            return Screen.height > Screen.width;
        }

        public bool IsLandscape()
        {
            return Screen.width > Screen.height;
        }
    }
}