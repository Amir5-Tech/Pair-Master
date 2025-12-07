#nullable enable
using System;
using CardMatch.Interfaces;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CardMatch.Views
{
    public class CardView : MonoBehaviour,ICardView
    {
        public event Action<ICardView> OnClicked = delegate { };

        [Header("Sprite Faces")]
        [SerializeField] private SpriteRenderer frontRenderer = null!;
        [SerializeField] private SpriteRenderer backRenderer = null!;
        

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
            if (IsPointerOverUI())
            {
                return;
            }
            if (_isInteractable)
            {
                OnClicked?.Invoke(this);
            }
        }
        private bool IsPointerOverUI()
        {
#if UNITY_ANDROID || UNITY_IOS
        if (Input.touchCount > 0)
            return EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId);
#endif

            return EventSystem.current.IsPointerOverGameObject();
        }

       
    }
}