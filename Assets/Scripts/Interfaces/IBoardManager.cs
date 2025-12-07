using System;
using CardMatch.Controllers;
using CardMatch.Models;

namespace CardMatch.Interfaces
{
    public interface IBoardManager
    {
        event Action OnMatchFound;
        event Action OnMismatch;
        void Initialize(CameraController cameraController);
        void GenerateBoard(LevelData levelData);
        void ClearBoard();
        void LockBoard();
       
    }
}