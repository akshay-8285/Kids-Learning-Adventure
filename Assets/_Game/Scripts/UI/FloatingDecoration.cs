using UnityEngine;

namespace MathMonsterAdventure.UI
{
    /// <summary>
    /// Gentle looping float / twinkle / bob animation for decorative sparkles and title banners.
    /// </summary>
    public class FloatingDecoration : MonoBehaviour
    {
        [SerializeField] private float bobAmount = 8f;
        [SerializeField] private float bobSpeed = 1.8f;
        [SerializeField] private float pulseAmount = 0.08f;
        [SerializeField] private float pulseSpeed = 2.4f;
        [SerializeField] private float spinSpeed = 0f;
        [SerializeField] private float phaseOffset = 0f;

        private RectTransform rectTransform;
        private Vector2 basePosition;
        private Vector3 baseScale;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            basePosition = rectTransform.anchoredPosition;
            baseScale = rectTransform.localScale;
        }

        private void Update()
        {
            float t = Time.unscaledTime + phaseOffset;
            if (bobAmount != 0f)
            {
                rectTransform.anchoredPosition = basePosition + new Vector2(0f, Mathf.Sin(t * bobSpeed) * bobAmount);
            }
            if (pulseAmount != 0f)
            {
                float s = 1f + Mathf.Sin(t * pulseSpeed) * pulseAmount;
                rectTransform.localScale = baseScale * s;
            }
            if (spinSpeed != 0f)
            {
                rectTransform.Rotate(0f, 0f, spinSpeed * Time.unscaledDeltaTime);
            }
        }
    }
}
