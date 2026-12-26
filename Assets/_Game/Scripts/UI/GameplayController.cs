using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MathMonsterAdventure.Core;
using MathMonsterAdventure.Data;
using MathMonsterAdventure.Gameplay;
using MathMonsterAdventure.Pooling;

namespace MathMonsterAdventure.UI
{
    /// <summary>
    /// Runs the core Math Monster Adventure quiz loop using the active LevelData ScriptableObject.
    /// Handles questions, answer feedback, hints, scoring, star rewards, pooled effects, and level completion.
    /// </summary>
    public class GameplayController : MonoBehaviour
    {
        [Header("Level Configuration")]
        [SerializeField] private LevelData defaultLevel;
        [SerializeField] private List<LevelData> fallbackAllLevels = new List<LevelData>();
        [SerializeField] private string mainMenuSceneName = "MainMenu";

        [Header("Core Systems")]
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private ScreenTransition screenTransition;
        [SerializeField] private MonsterAnimator monsterAnimator;

        [Header("Object Pools")]
        [SerializeField] private ObjectPool starBurstPool;
        [SerializeField] private ObjectPool floatingScorePool;
        [SerializeField] private Transform effectsLayer;

        [Header("Top HUD")]
        [SerializeField] private Button homeButton;
        [SerializeField] private Button soundToggleButton;
        [SerializeField] private Image soundIconImage;
        [SerializeField] private Sprite soundOnSprite;
        [SerializeField] private Sprite soundOffSprite;
        [SerializeField] private Text levelTitleText;
        [SerializeField] private Text scoreText;
        [SerializeField] private Text coinsText;
        [SerializeField] private Text timerText;
        [SerializeField] private GameObject timerBadge;
        [SerializeField] private Image[] hudStarIcons;
        [SerializeField] private Sprite goldStarSprite;
        [SerializeField] private Sprite emptyStarSprite;

        [Header("Progress & Question Panel")]
        [SerializeField] private Image progressFillImage;
        [SerializeField] private Text progressLabelText;
        [SerializeField] private Text questionText;
        [SerializeField] private Text feedbackText;
        [SerializeField] private GameObject hintPanel;
        [SerializeField] private Text hintText;
        [SerializeField] private Button hintButton;

        [Header("Answer Buttons (4 Options)")]
        [SerializeField] private Button[] answerButtons;
        [SerializeField] private Image[] answerButtonImages;
        [SerializeField] private Text[] answerButtonTexts;
        [SerializeField] private Sprite[] answerButtonSprites;
        [SerializeField] private Sprite correctButtonSprite;
        [SerializeField] private Sprite wrongButtonSprite;

        [Header("Level Complete Popup")]
        [SerializeField] private GameObject completePanel;
        [SerializeField] private Text completeTitleText;
        [SerializeField] private Text completeSummaryText;
        [SerializeField] private Image[] completeStarIcons;
        [SerializeField] private Button nextLevelButton;
        [SerializeField] private Button replayButton;
        [SerializeField] private Button menuButton;

        private LevelData activeLevel;
        private MathQuestion currentQuestion;
        private int questionIndex;
        private int totalQuestions;
        private int score;
        private int wrongAttemptsTotal;
        private bool triedWrongThisQuestion;
        private bool inputLocked;
        private bool levelFinished;
        private float timeRemaining;
        private string lastPrompt = "";

        private readonly string[] happyPhrases =
        {
            "Awesome job!",
            "You got it!",
            "Super smart!",
            "Yay! Amazing!",
            "Math star!"
        };

        private readonly string[] tryAgainPhrases =
        {
            "Almost! Try again!",
            "Good try! You can do it!",
            "Oops! Have another go!",
            "Keep trying, friend!"
        };

        private void Start()
        {
            if (GameProgress.AllLevels == null || GameProgress.AllLevels.Count == 0)
            {
                GameProgress.AllLevels = new List<LevelData>(fallbackAllLevels);
            }

            activeLevel = GameProgress.SelectedLevel != null ? GameProgress.SelectedLevel : defaultLevel;
            if (activeLevel == null && fallbackAllLevels.Count > 0)
            {
                activeLevel = fallbackAllLevels[0];
            }

            WireButtons();
            RefreshSoundIcon();
            StartLevel();
        }

        private void Update()
        {
            if (levelFinished || activeLevel == null || activeLevel.TimeLimitSeconds <= 0f)
            {
                return;
            }

            timeRemaining -= Time.deltaTime;
            if (timeRemaining <= 0f)
            {
                timeRemaining = 0f;
                UpdateTimerUI();
                FinishLevel();
                return;
            }
            UpdateTimerUI();
        }

        private void WireButtons()
        {
            if (homeButton != null) homeButton.onClick.AddListener(GoToMainMenu);
            if (soundToggleButton != null) soundToggleButton.onClick.AddListener(OnSoundTogglePressed);
            if (hintButton != null) hintButton.onClick.AddListener(OnHintPressed);
            if (nextLevelButton != null) nextLevelButton.onClick.AddListener(OnNextLevelPressed);
            if (replayButton != null) replayButton.onClick.AddListener(StartLevel);
            if (menuButton != null) menuButton.onClick.AddListener(GoToMainMenu);

            if (answerButtons != null)
            {
                for (int i = 0; i < answerButtons.Length; i++)
                {
                    int capturedIndex = i;
                    if (answerButtons[i] != null)
                    {
                        answerButtons[i].onClick.AddListener(() => OnAnswerSelected(capturedIndex));
                    }
                }
            }
        }

        public void StartLevel()
        {
            if (activeLevel == null)
            {
                Debug.LogError("GameplayController has no LevelData assigned!");
                return;
            }

            questionIndex = 0;
            totalQuestions = activeLevel.NumberOfQuestions;
            score = 0;
            wrongAttemptsTotal = 0;
            triedWrongThisQuestion = false;
            inputLocked = false;
            levelFinished = false;
            lastPrompt = "";
            timeRemaining = activeLevel.TimeLimitSeconds;

            if (completePanel != null) completePanel.SetActive(false);
            if (hintPanel != null) hintPanel.SetActive(false);

            if (levelTitleText != null)
            {
                levelTitleText.text = "Lv." + activeLevel.LevelId + "  " + activeLevel.LevelName;
            }

            if (timerBadge != null)
            {
                timerBadge.SetActive(activeLevel.TimeLimitSeconds > 0f);
            }
            UpdateTimerUI();
            UpdateScoreHud();
            UpdateHudStars(0);

            ShowNextQuestion();
        }

        private void ShowNextQuestion()
        {
            if (questionIndex >= totalQuestions)
            {
                FinishLevel();
                return;
            }

            triedWrongThisQuestion = false;
            inputLocked = false;

            currentQuestion = QuestionGenerator.GenerateQuestion(activeLevel, lastPrompt);
            lastPrompt = currentQuestion.GetPromptText();

            if (questionText != null)
            {
                questionText.text = lastPrompt;
            }
            if (feedbackText != null)
            {
                feedbackText.text = "Pick the right number!";
                feedbackText.color = new Color(0.24f, 0.20f, 0.40f, 1f);
            }
            if (hintPanel != null)
            {
                hintPanel.SetActive(false);
            }

            UpdateProgressUI();

            // Reset the 4 answer buttons with their bright candy colors.
            for (int i = 0; i < answerButtons.Length; i++)
            {
                if (answerButtons[i] != null)
                {
                    answerButtons[i].interactable = true;
                }
                if (answerButtonImages != null && i < answerButtonImages.Length && answerButtonImages[i] != null && answerButtonSprites != null && answerButtonSprites.Length > 0)
                {
                    answerButtonImages[i].sprite = answerButtonSprites[i % answerButtonSprites.Length];
                    answerButtonImages[i].color = Color.white;
                }
                if (answerButtonTexts != null && i < answerButtonTexts.Length && answerButtonTexts[i] != null && i < currentQuestion.Options.Length)
                {
                    answerButtonTexts[i].text = currentQuestion.Options[i].ToString();
                }
            }

            if (monsterAnimator != null)
            {
                monsterAnimator.SetThinking();
            }
        }

        private void OnAnswerSelected(int optionIndex)
        {
            if (inputLocked || levelFinished || currentQuestion == null)
            {
                return;
            }

            int chosenValue = currentQuestion.Options[optionIndex];
            RectTransform btnRect = answerButtons[optionIndex].GetComponent<RectTransform>();

            if (chosenValue == currentQuestion.CorrectAnswer)
            {
                HandleCorrectAnswer(optionIndex, btnRect);
            }
            else
            {
                HandleWrongAnswer(optionIndex, btnRect);
            }
        }

        private void HandleCorrectAnswer(int optionIndex, RectTransform buttonRect)
        {
            inputLocked = true;

            int points = triedWrongThisQuestion ? 10 : 20;
            int coinsEarned = triedWrongThisQuestion ? 2 : 5;
            score += points;
            GameProgress.AddCoins(coinsEarned);

            if (answerButtonImages[optionIndex] != null && correctButtonSprite != null)
            {
                answerButtonImages[optionIndex].sprite = correctButtonSprite;
                answerButtonImages[optionIndex].color = Color.white;
            }

            // Lock all buttons briefly while celebrating this answer (keep winning button bright!).
            for (int i = 0; i < answerButtons.Length; i++)
            {
                answerButtons[i].interactable = false;
                if (i != optionIndex && answerButtonImages != null && i < answerButtonImages.Length && answerButtonImages[i] != null)
                {
                    answerButtonImages[i].color = new Color(1f, 1f, 1f, 0.55f);
                }
            }

            if (feedbackText != null)
            {
                feedbackText.text = happyPhrases[Random.Range(0, happyPhrases.Length)];
                feedbackText.color = new Color(0.11f, 0.62f, 0.28f, 1f);
            }

            if (audioManager != null)
            {
                audioManager.PlayCorrect();
            }

            if (monsterAnimator != null)
            {
                monsterAnimator.PlayHappyReaction(0.95f);
            }

            Vector3 burstPos = buttonRect != null ? buttonRect.position : transform.position;
            SpawnStarBurst(burstPos, 10);
            SpawnFloatingText(burstPos + new Vector3(0f, 35f, 0f), "+" + points, new Color(1f, 0.85f, 0.15f, 1f));

            questionIndex++;
            UpdateScoreHud();
            UpdateProgressUI();
            UpdateHudStars(CalculateEarnedStars());

            StartCoroutine(AdvanceAfterDelay(1.05f));
        }

        private void HandleWrongAnswer(int optionIndex, RectTransform buttonRect)
        {
            triedWrongThisQuestion = true;
            wrongAttemptsTotal++;

            if (answerButtonImages[optionIndex] != null && wrongButtonSprite != null)
            {
                answerButtonImages[optionIndex].sprite = wrongButtonSprite;
                answerButtonImages[optionIndex].color = new Color(1f, 1f, 1f, 0.72f);
            }
            if (answerButtons[optionIndex] != null)
            {
                answerButtons[optionIndex].interactable = false;
            }

            if (feedbackText != null)
            {
                feedbackText.text = tryAgainPhrases[Random.Range(0, tryAgainPhrases.Length)];
                feedbackText.color = new Color(0.84f, 0.36f, 0.16f, 1f);
            }

            if (audioManager != null)
            {
                audioManager.PlayWrong();
            }

            if (monsterAnimator != null)
            {
                monsterAnimator.PlayEncourageShake(0.45f);
            }

            if (buttonRect != null)
            {
                StartCoroutine(ShakeButtonRoutine(buttonRect));
            }
        }

        private void OnHintPressed()
        {
            if (levelFinished || currentQuestion == null)
            {
                return;
            }

            if (hintPanel != null)
            {
                bool show = !hintPanel.activeSelf;
                hintPanel.SetActive(show);
                if (show)
                {
                    if (hintText != null)
                    {
                        hintText.text = currentQuestion.HintText;
                    }
                    if (audioManager != null)
                    {
                        audioManager.PlayHint();
                    }
                    if (monsterAnimator != null)
                    {
                        monsterAnimator.PlayHappyReaction(0.55f);
                    }
                }
            }
        }

        private IEnumerator AdvanceAfterDelay(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            ShowNextQuestion();
        }

        private IEnumerator ShakeButtonRoutine(RectTransform target)
        {
            Vector2 startPos = target.anchoredPosition;
            float elapsed = 0f;
            float duration = 0.32f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(elapsed / duration);
                float offsetX = Mathf.Sin(p * Mathf.PI * 5f) * 14f * (1f - p);
                target.anchoredPosition = startPos + new Vector2(offsetX, 0f);
                yield return null;
            }
            target.anchoredPosition = startPos;
        }

        private int CalculateEarnedStars()
        {
            int maxStars = activeLevel != null ? activeLevel.RewardStars : 3;
            if (questionIndex == 0)
            {
                return 0;
            }
            if (wrongAttemptsTotal == 0)
            {
                return maxStars;
            }
            if (wrongAttemptsTotal <= 2)
            {
                return Mathf.Max(1, maxStars - 1);
            }
            return 1;
        }

        private void FinishLevel()
        {
            levelFinished = true;
            inputLocked = true;

            int earnedStars = questionIndex > 0 ? CalculateEarnedStars() : 1;
            GameProgress.SaveBestStars(activeLevel.LevelId, earnedStars);
            GameProgress.AddCoins(earnedStars * 10);

            if (audioManager != null)
            {
                audioManager.PlayLevelComplete();
            }

            if (monsterAnimator != null)
            {
                monsterAnimator.PlayCelebration(1.8f);
            }

            if (effectsLayer != null)
            {
                SpawnStarBurst(effectsLayer.position, 22);
            }

            if (completePanel != null)
            {
                completePanel.SetActive(true);
            }
            if (completeTitleText != null)
            {
                completeTitleText.text = "Level " + activeLevel.LevelId + " Complete!";
            }
            if (completeSummaryText != null)
            {
                completeSummaryText.text = "Score: " + score + "   •   " + earnedStars + " Stars!";
            }

            LevelData next = GameProgress.GetNextLevel(activeLevel);
            if (nextLevelButton != null)
            {
                nextLevelButton.gameObject.SetActive(next != null);
            }

            UpdateScoreHud();
            StartCoroutine(AnimateCompleteStars(earnedStars));
        }

        private IEnumerator AnimateCompleteStars(int earnedStars)
        {
            if (completeStarIcons == null)
            {
                yield break;
            }

            for (int i = 0; i < completeStarIcons.Length; i++)
            {
                if (completeStarIcons[i] != null)
                {
                    completeStarIcons[i].sprite = emptyStarSprite;
                    completeStarIcons[i].transform.localScale = Vector3.one;
                }
            }

            yield return new WaitForSecondsRealtime(0.25f);

            for (int i = 0; i < earnedStars && i < completeStarIcons.Length; i++)
            {
                Image star = completeStarIcons[i];
                if (star == null)
                {
                    continue;
                }

                star.sprite = goldStarSprite;
                if (audioManager != null)
                {
                    audioManager.PlayStar();
                }

                float elapsed = 0f;
                float dur = 0.28f;
                while (elapsed < dur)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float p = Mathf.Clamp01(elapsed / dur);
                    float scale = p < 0.6f ? Mathf.Lerp(0.4f, 1.3f, p / 0.6f) : Mathf.Lerp(1.3f, 1.0f, (p - 0.6f) / 0.4f);
                    star.transform.localScale = Vector3.one * scale;
                    yield return null;
                }
                star.transform.localScale = Vector3.one;
                yield return new WaitForSecondsRealtime(0.12f);
            }
        }

        private void SpawnStarBurst(Vector3 worldPos, int count)
        {
            if (starBurstPool == null)
            {
                return;
            }

            Color[] colors =
            {
                new Color(1f, 0.90f, 0.22f, 1f),
                new Color(1f, 0.72f, 0.20f, 1f),
                new Color(1f, 0.98f, 0.70f, 1f),
                new Color(0.45f, 0.95f, 0.85f, 1f)
            };

            for (int i = 0; i < count; i++)
            {
                GameObject obj = starBurstPool.GetObject(worldPos, effectsLayer);
                if (obj == null)
                {
                    continue;
                }
                StarBurstEffect effect = obj.GetComponent<StarBurstEffect>();
                if (effect != null)
                {
                    float angle = Random.Range(0f, Mathf.PI * 2f);
                    float speed = Random.Range(160f, 390f);
                    Vector2 vel = new Vector2(Mathf.Cos(angle) * speed, Mathf.Sin(angle) * speed + 140f);
                    float spin = Random.Range(-360f, 360f);
                    float scale = Random.Range(0.75f, 1.25f);
                    effect.Launch(vel, spin, scale, colors[i % colors.Length]);
                }
            }
        }

        private void SpawnFloatingText(Vector3 worldPos, string msg, Color color)
        {
            if (floatingScorePool == null)
            {
                return;
            }

            GameObject obj = floatingScorePool.GetObject(worldPos, effectsLayer);
            if (obj == null)
            {
                return;
            }
            FloatingScoreEffect fx = obj.GetComponent<FloatingScoreEffect>();
            if (fx != null)
            {
                fx.Play(msg, color);
            }
        }

        private void UpdateScoreHud()
        {
            if (scoreText != null)
            {
                scoreText.text = score.ToString();
            }
            if (coinsText != null)
            {
                coinsText.text = GameProgress.GetCoins().ToString();
            }
        }

        private void UpdateProgressUI()
        {
            if (progressFillImage != null)
            {
                float ratio = totalQuestions > 0 ? (float)questionIndex / totalQuestions : 0f;
                progressFillImage.fillAmount = Mathf.Clamp01(ratio);
            }
            if (progressLabelText != null)
            {
                int displayNum = Mathf.Min(questionIndex + 1, totalQuestions);
                progressLabelText.text = "Question " + displayNum + " / " + totalQuestions;
            }
        }

        private void UpdateHudStars(int stars)
        {
            if (hudStarIcons == null)
            {
                return;
            }
            for (int i = 0; i < hudStarIcons.Length; i++)
            {
                if (hudStarIcons[i] != null)
                {
                    hudStarIcons[i].sprite = i < stars ? goldStarSprite : emptyStarSprite;
                }
            }
        }

        private void UpdateTimerUI()
        {
            if (timerText == null)
            {
                return;
            }
            int secs = Mathf.CeilToInt(Mathf.Max(0f, timeRemaining));
            timerText.text = secs + "s";
        }

        private void OnNextLevelPressed()
        {
            LevelData next = GameProgress.GetNextLevel(activeLevel);
            if (next != null)
            {
                activeLevel = next;
                GameProgress.SelectedLevel = next;
                StartLevel();
            }
            else
            {
                GoToMainMenu();
            }
        }

        private void OnSoundTogglePressed()
        {
            if (audioManager != null)
            {
                audioManager.ToggleSound();
                RefreshSoundIcon();
            }
        }

        private void RefreshSoundIcon()
        {
            if (soundIconImage != null && audioManager != null)
            {
                soundIconImage.sprite = audioManager.IsMuted ? soundOffSprite : soundOnSprite;
            }
        }

        private void GoToMainMenu()
        {
            if (screenTransition != null)
            {
                screenTransition.LoadSceneWithFade(mainMenuSceneName);
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(mainMenuSceneName);
            }
        }
    }
}
