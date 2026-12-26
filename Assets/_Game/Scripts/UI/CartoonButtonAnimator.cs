using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using MathMonsterAdventure.Core;

namespace MathMonsterAdventure.UI
{
    /// <summary>
    /// Adds playful cartoon hover, press, and bounce animations to any UI Button.
    /// Safe for both mouse and touch screens.
    /// </summary>
    public class CartoonButtonAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private float hoverScale = 1.07f;
        [SerializeField] private float pressScale = 0.92f;
        [SerializeField] private float animSpeed = 14f;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private bool playClickSound = true;

        private Vector3 baseScale;
        private float targetScale = 1f;
        private Button button;

        private void Awake()
        {
            baseScale = transform.localScale;
            button = GetComponent<Button>();
            if (audioManager == null)
            {
                audioManager = FindFirstObjectByType<AudioManager>();
            }
        }

        private void OnEnable()
        {
            targetScale = 1f;
            transform.localScale = baseScale;
        }

        private void Update()
        {
            Vector3 desired = baseScale * targetScale;
            transform.localScale = Vector3.Lerp(transform.localScale, desired, Time.unscaledDeltaTime * animSpeed);
        }

        public void SetAudioManager(AudioManager manager)
        {
            audioManager = manager;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (IsInteractable())
            {
                targetScale = hoverScale;
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            targetScale = 1f;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (IsInteractable())
            {
                targetScale = pressScale;
                if (playClickSound && audioManager != null)
                {
                    audioManager.PlayClick();
                }
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (IsInteractable())
            {
                targetScale = hoverScale;
            }
            else
            {
                targetScale = 1f;
            }
        }

        private bool IsInteractable()
        {
            return button == null || button.interactable;
        }
    }
}
