using System;
using System.Threading;
using UnityEngine;
using Cysharp.Threading.Tasks;

namespace CardMatch.Controllers
{
    public class CameraController : MonoBehaviour
    {
        [Header("Camera Settings")]
        [SerializeField] private Camera _gameCamera;
        [SerializeField] private float _paddingPercent = 0.1f;

        private const float BaseOrthoSize = 6f;

        private float _currentAspectRatio;
        private int _cachedWidth;
        private int _cachedHeight;

        private void Awake()
        {
            if (_gameCamera == null)
            {
                _gameCamera = Camera.main;
            }
            CacheScreen();
            UpdateCameraForScreen();
        }

        private void Start()
        {
             MonitorScreenChangesAsync(this.GetCancellationTokenOnDestroy()).Forget();
        }

        private async UniTask MonitorScreenChangesAsync(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                if (_cachedWidth != Screen.width || _cachedHeight != Screen.height)
                {
                    CacheScreen();
                    UpdateCameraForScreen();
                }
                await UniTask.Delay(200, cancellationToken: token);
            }
        }

        private void CacheScreen()
        {
            _cachedWidth = Screen.width;
            _cachedHeight = Screen.height;
            _currentAspectRatio = (float)_cachedWidth / _cachedHeight;
        }

        public void AdjustCameraForBoard(int rows, int columns, Vector2 cardSize, Vector2 spacing)
        {
            float boardWidth = columns * (cardSize.x + spacing.x) - spacing.x;
            float boardHeight = rows * (cardSize.y + spacing.y) - spacing.y;

            boardWidth *= 1f + _paddingPercent;
            boardHeight *= 1f + _paddingPercent;

            float heightSize = boardHeight * 0.5f;
            float widthSize = (boardWidth * 0.5f) / _currentAspectRatio;

            float requiredSize = Mathf.Max(heightSize, widthSize);

            _gameCamera.orthographicSize = requiredSize;

            Debug.Log($"[Camera] Board {rows}x{columns}, Size={requiredSize:F2}, Aspect={_currentAspectRatio:F2}");
        }

        private void UpdateCameraForScreen()
        {
            if (_currentAspectRatio < 0.6f)
            {
                _gameCamera.orthographicSize = BaseOrthoSize * 1.2f;
            }
            else if (_currentAspectRatio > 2.0f)
            {
                _gameCamera.orthographicSize = BaseOrthoSize * 0.8f;
            }
            else
            {
                _gameCamera.orthographicSize = BaseOrthoSize;
            }
        }
    }
}
