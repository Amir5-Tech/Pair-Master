using System;
using CardMatch.Models;
using CardMatch.Views;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace CardMatch.Interfaces

{
    public interface ICardController : IDisposable
    {
        // Events
        event Action<ICardController> OnCardClicked;

        // Properties
        Card Model { get; }
        ICardView View { get; }
        bool IsFlipped { get; }
        bool IsMatched { get; }
        bool IsLocked { get; }


        UniTask FlipAsync(bool showFront);
        void SetMatched();
        void Lock();
        void Unlock();
        void SetPosition(Vector3 position);
        void SetScale(Vector3 scale);
    }
}
