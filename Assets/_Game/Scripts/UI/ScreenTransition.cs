using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MathMonsterAdventure.UI
{
    /// <summary>
    /// Simple smooth fade overlay used when opening or changing scenes.
    /// </summary>
    public class ScreenTransition : MonoBehaviour
    {
        [SerializeField] private Image fadeImage;
        [SerializeField] private float fadeDuration = 0.28f;

        private bool isTransitioning;

        private void Awake()
        {
            if (fadeImage == null)
            {
                fadeImage = GetComponent<Image>();
            }
        }

        private void Start()
        {
            if (fadeImage != null)
            {
                fadeImage.raycastTarget = false;
                StartCoroutine(FadeRoutine(1f, 0f));
            }
        }

        public void LoadSceneWithFade(string sceneName)
        {
            if (isTransitioning)
            {
                return;
            }

            StartCoroutine(TransitionRoutine(sceneName));
        }

        private IEnumerator TransitionRoutine(string sceneName)
        {
            isTransitioning = true;
            if (fadeImage != null)
            {
                fadeImage.raycastTarget = true;
                yield return FadeRoutine(0f, 1f);
            }
            SceneManager.LoadScene(sceneName);
        }

        private IEnumerator FadeRoutine(float fromAlpha, float toAlpha)
        {
            float elapsed = 0f;
            Color color = fadeImage.color;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(elapsed / fadeDuration);
                color.a = Mathf.Lerp(fromAlpha, toAlpha, p);
                fadeImage.color = color;
                yield return null;
            }

            color.a = toAlpha;
            fadeImage.color = color;
        }
    }
}
