using System;
using UnityEngine;

namespace CardMatch.Interfaces
{
    public interface ICardView
    {
        event Action<ICardView> OnClicked;
        void SetFrontSprite(Sprite sprite);
        void SetBackSprite(Sprite sprite);
        void ShowFront();
        void ShowBack();
        void SetInteractable(bool interactable);
        Transform Transform { get; }
        void SetPosition(Vector3 position);
        void SetScale(Vector3 scale);
        GameObject GameObject { get; }
        void Destroy();
    }
}