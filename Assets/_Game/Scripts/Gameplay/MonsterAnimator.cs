using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MathMonsterAdventure.Gameplay
{
    public enum MonsterMood
    {
        Idle,
        Thinking,
        Happy,
        Celebrating
    }

    /// <summary>
    /// Smoothly animates Momo the Monster's expressions and playful bounces
    /// using UI transforms and expression sprites.
    /// </summary>
    public class MonsterAnimator : MonoBehaviour
    {
        [Header("Monster Visuals")]
        [SerializeField] private Image monsterImage;
        [SerializeField] private RectTransform monsterRect;
        [SerializeField] private Sprite idleSprite;
        [SerializeField] private Sprite thinkingSprite;
        [SerializeField] private Sprite happySprite;
        [SerializeField] private Sprite celebrateSprite;

        [Header("Idle Motion Settings")]
        [SerializeField] private float breatheSpeed = 2.4f;
        [SerializeField] private float breatheAmount = 0.035f;
        [SerializeField] private float bobHeight = 10f;

        private Vector3 baseScale = Vector3.one;
        private Vector2 baseAnchoredPosition;
        private MonsterMood currentMood = MonsterMood.Idle;
        private Coroutine activeReaction;

        private void Awake()
        {
            if (monsterImage == null)
            {
                monsterImage = GetComponent<Image>();
            }
            if (monsterRect == null)
            {
                monsterRect = GetComponent<RectTransform>();
            }

            baseScale = monsterRect.localScale;
            baseAnchoredPosition = monsterRect.anchoredPosition;
            ApplySpriteForMood(MonsterMood.Idle);
        }

        private void Update()
        {
            if (activeReaction != null)
            {
                return;
            }

            // Gentle continuous idle breathing and subtle tilt so Momo always feels alive!
            float t = Time.unscaledTime * breatheSpeed;
            if (currentMood == MonsterMood.Thinking)
            {
                float tilt = Mathf.Sin(t * 0.9f) * 4.5f;
                float bob = Mathf.Sin(t * 0.8f) * (bobHeight * 0.4f);
                monsterRect.localEulerAngles = new Vector3(0f, 0f, tilt);
                monsterRect.anchoredPosition = baseAnchoredPosition + new Vector2(0f, bob);
                monsterRect.localScale = baseScale;
            }
            else
            {
                float squash = Mathf.Sin(t) * breatheAmount;
                float bob = Mathf.Abs(Mathf.Sin(t * 0.5f)) * bobHeight;
                float tilt = Mathf.Sin(t * 0.45f) * 2.2f;
                monsterRect.localScale = new Vector3(baseScale.x * (1f - squash), baseScale.y * (1f + squash), 1f);
                monsterRect.anchoredPosition = baseAnchoredPosition + new Vector2(0f, bob);
                monsterRect.localEulerAngles = new Vector3(0f, 0f, tilt);
            }
        }

        public void SetIdle()
        {
            StopReaction();
            currentMood = MonsterMood.Idle;
            ApplySpriteForMood(currentMood);
            ResetPose();
        }

        public void SetThinking()
        {
            StopReaction();
            currentMood = MonsterMood.Thinking;
            ApplySpriteForMood(currentMood);
            ResetPose();
        }

        public void PlayHappyReaction(float duration = 0.9f)
        {
            StopReaction();
            currentMood = MonsterMood.Happy;
            ApplySpriteForMood(currentMood);
            activeReaction = StartCoroutine(BounceRoutine(duration, 46f, 2, 10f));
        }

        public void PlayEncourageShake(float duration = 0.48f)
        {
            StopReaction();
            currentMood = MonsterMood.Thinking;
            ApplySpriteForMood(currentMood);
            activeReaction = StartCoroutine(WobbleRoutine(duration));
        }

        public void PlayCelebration(float duration = 1.6f)
        {
            StopReaction();
            currentMood = MonsterMood.Celebrating;
            ApplySpriteForMood(currentMood);
            activeReaction = StartCoroutine(BounceRoutine(duration, 72f, 3, 14f, true));
        }

        private IEnumerator BounceRoutine(float duration, float jumpHeight, int hops, float swayAngle, bool stayCelebrating = false)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(elapsed / duration);
                float wave = Mathf.Abs(Mathf.Sin(p * Mathf.PI * hops));
                float scalePop = 1f + wave * 0.14f;
                float sway = Mathf.Sin(p * Mathf.PI * hops * 2f) * swayAngle * (1f - p * 0.35f);

                monsterRect.anchoredPosition = baseAnchoredPosition + new Vector2(0f, wave * jumpHeight);
                monsterRect.localScale = baseScale * scalePop;
                monsterRect.localEulerAngles = new Vector3(0f, 0f, sway);
                yield return null;
            }

            ResetPose();
            activeReaction = null;

            if (!stayCelebrating)
            {
                currentMood = MonsterMood.Thinking;
                ApplySpriteForMood(currentMood);
            }
        }

        private IEnumerator WobbleRoutine(float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(elapsed / duration);
                float fade = 1f - p;
                float shiftX = Mathf.Sin(p * Mathf.PI * 6f) * 14f * fade;
                float angle = Mathf.Sin(p * Mathf.PI * 6f) * 6f * fade;
                monsterRect.anchoredPosition = baseAnchoredPosition + new Vector2(shiftX, 0f);
                monsterRect.localEulerAngles = new Vector3(0f, 0f, angle);
                yield return null;
            }

            ResetPose();
            activeReaction = null;
        }

        private void ApplySpriteForMood(MonsterMood mood)
        {
            if (monsterImage == null)
            {
                return;
            }

            switch (mood)
            {
                case MonsterMood.Thinking:
                    monsterImage.sprite = thinkingSprite != null ? thinkingSprite : idleSprite;
                    break;
                case MonsterMood.Happy:
                    monsterImage.sprite = happySprite != null ? happySprite : (celebrateSprite != null ? celebrateSprite : idleSprite);
                    break;
                case MonsterMood.Celebrating:
                    monsterImage.sprite = celebrateSprite != null ? celebrateSprite : idleSprite;
                    break;
                default:
                    monsterImage.sprite = idleSprite;
                    break;
            }
        }

        private void StopReaction()
        {
            if (activeReaction != null)
            {
                StopCoroutine(activeReaction);
                activeReaction = null;
            }
        }

        private void ResetPose()
        {
            monsterRect.localScale = baseScale;
            monsterRect.anchoredPosition = baseAnchoredPosition;
            monsterRect.localEulerAngles = Vector3.zero;
        }
    }
}
