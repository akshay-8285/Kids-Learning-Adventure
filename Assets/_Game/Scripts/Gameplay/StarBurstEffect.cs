using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using MathMonsterAdventure.Pooling;

namespace MathMonsterAdventure.Gameplay
{
    /// <summary>
    /// Pooled flying star particle effect.
    /// Pops outward with spin and gravity, shrinks smoothly, and returns to the ObjectPool.
    /// </summary>
    [RequireComponent(typeof(PooledObject))]
    public class StarBurstEffect : MonoBehaviour
    {
        [SerializeField] private Image starImage;
        [SerializeField] private float duration = 0.85f;
        [SerializeField] private float gravity = 420f;

        private PooledObject pooledObject;
        private RectTransform rectTransform;
        private Coroutine burstRoutine;

        private void Awake()
        {
            pooledObject = GetComponent<PooledObject>();
            rectTransform = GetComponent<RectTransform>();
            if (starImage == null)
            {
                starImage = GetComponent<Image>();
            }
        }

        public void Launch(Vector2 velocity, float spinSpeed, float startScale, Color tint)
        {
            if (starImage != null)
            {
                starImage.color = tint;
            }

            if (burstRoutine != null)
            {
                StopCoroutine(burstRoutine);
            }
            burstRoutine = StartCoroutine(BurstRoutine(velocity, spinSpeed, startScale));
        }

        private IEnumerator BurstRoutine(Vector2 velocity, float spinSpeed, float startScale)
        {
            Vector2 currentVelocity = velocity;
            Vector3 startPos = rectTransform.position;
            Vector2 offset = Vector2.zero;
            float elapsed = 0f;
            float angle = Random.Range(0f, 360f);

            while (elapsed < duration)
            {
                float dt = Time.unscaledDeltaTime;
                elapsed += dt;
                float p = Mathf.Clamp01(elapsed / duration);

                currentVelocity.y -= gravity * dt;
                offset += currentVelocity * dt;
                angle += spinSpeed * dt;

                rectTransform.position = startPos + new Vector3(offset.x, offset.y, 0f);
                rectTransform.localEulerAngles = new Vector3(0f, 0f, angle);

                float scaleCurve = p < 0.2f
                    ? Mathf.Lerp(0.3f, startScale, p / 0.2f)
                    : Mathf.Lerp(startScale, 0f, (p - 0.2f) / 0.8f);
                rectTransform.localScale = Vector3.one * scaleCurve;

                yield return null;
            }

            rectTransform.localScale = Vector3.one;
            rectTransform.localEulerAngles = Vector3.zero;
            burstRoutine = null;
            pooledObject.ReturnToPool();
        }
    }
}
