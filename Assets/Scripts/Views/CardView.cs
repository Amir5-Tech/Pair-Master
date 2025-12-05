#nullable enable
using System;
using UnityEngine;

namespace CardMatch.Views
{
    public class CardView : MonoBehaviour,ICardView
    {
        public event Action<ICardView> OnClicked;

        [Header("Sprite Faces")]
        [SerializeField] private SpriteRenderer frontRenderer;
        [SerializeField] private SpriteRenderer backRenderer;

        [Header("Collider")]
        [SerializeField] private BoxCollider2D clickCollider;

        private bool _isInteractable = true;
        
        public Transform Transform => transform;
        public GameObject GameObject => gameObject;

        public void SetFrontSprite(Sprite sprite)
        {
            if (frontRenderer != null)
            {
                frontRenderer.sprite = sprite;
            }
        }

        public void SetBackSprite(Sprite sprite)
        {
            if (backRenderer != null)
            {
                backRenderer.sprite = sprite;
            }
        }

        public void ShowFront()
        {
            if (frontRenderer != null) frontRenderer.gameObject.SetActive(true);
            if (backRenderer != null) backRenderer.gameObject.SetActive(false);
        }

        public void ShowBack()
        {
            if (frontRenderer != null) frontRenderer.gameObject.SetActive(false);
            if (backRenderer != null) backRenderer.gameObject.SetActive(true);
        }

        public void SetInteractable(bool interactable)
        {
            _isInteractable = interactable;
        }

        public void SetPosition(Vector3 position)
        {
            transform.position = position;
        }

        public void SetScale(Vector3 scale)
        {
            transform.localScale = scale;
        }

        public void Destroy()
        {
            Destroy(gameObject);
        }


        private void OnMouseDown()
        {
            if (_isInteractable)
            {
                OnClicked?.Invoke(this);
            }
        }

       
    }
}