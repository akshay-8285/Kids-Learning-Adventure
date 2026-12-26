using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using MathMonsterAdventure.Pooling;

namespace MathMonsterAdventure.Gameplay
{
    /// <summary>
    /// Pooled floating score text (for example "+10" or "Awesome!").
    /// Rises smoothly, fades out, and returns itself to the ObjectPool.
    /// </summary>
    [RequireComponent(typeof(PooledObject))]
    public class FloatingScoreEffect : MonoBehaviour
    {
        [SerializeField] private Text labelText;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private float riseDistance = 120f;
        [SerializeField] private float duration = 1.0f;

        private PooledObject pooledObject;
        private RectTransform rectTransform;
        private Coroutine playRoutine;

        private void Awake()
        {
            pooledObject = GetComponent<PooledObject>();
            rectTransform = GetComponent<RectTransform>();
            if (labelText == null)
            {
                labelText = GetComponentInChildren<Text>();
            }
            if (canvasGroup == null)
            {
                canvasGroup = GetComponent<CanvasGroup>();
                if (canvasGroup == null)
                {
                    canvasGroup = gameObject.AddComponent<CanvasGroup>();
                }
            }
        }

        public void Play(string message, Color textColor)
        {
            if (labelText != null)
            {
                labelText.text = message;
                labelText.color = textColor;
            }

            if (playRoutine != null)
            {
                StopCoroutine(playRoutine);
            }
            playRoutine = StartCoroutine(AnimateRoutine());
        }

        private IEnumerator AnimateRoutine()
        {
            Vector3 startPos = rectTransform.position;
            Vector3 endPos = startPos + new Vector3(0f, riseDistance, 0f);
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(elapsed / duration);
                float easeOut = 1f - Mathf.Pow(1f - p, 3f);

                rectTransform.position = Vector3.Lerp(startPos, endPos, easeOut);
                float pop = p < 0.2f ? Mathf.Lerp(0.5f, 1.25f, p / 0.2f) : Mathf.Lerp(1.25f, 1.0f, (p - 0.2f) / 0.8f);
                rectTransform.localScale = Vector3.one * pop;

                if (canvasGroup != null)
                {
                    canvasGroup.alpha = p < 0.55f ? 1f : Mathf.Lerp(1f, 0f, (p - 0.55f) / 0.45f);
                }
                yield return null;
            }

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
            }
            rectTransform.localScale = Vector3.one;
            playRoutine = null;
            pooledObject.ReturnToPool();
        }
    }
}
