using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MathMonsterAdventure.Core;
using MathMonsterAdventure.Data;
using MathMonsterAdventure.Gameplay;

namespace MathMonsterAdventure.UI
{
    /// <summary>
    /// Controls the Main Menu scene and its Level Selection popup.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("Core References")]
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private ScreenTransition screenTransition;
        [SerializeField] private MonsterAnimator mascotAnimator;
        [SerializeField] private string gameplaySceneName = "Gameplay";

        [Header("Level Assets")]
        [SerializeField] private List<LevelData> levels = new List<LevelData>();

        [Header("Main Menu UI")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button levelSelectButton;
        [SerializeField] private Button soundToggleButton;
        [SerializeField] private Image soundIconImage;
        [SerializeField] private Sprite soundOnSprite;
        [SerializeField] private Sprite soundOffSprite;
        [SerializeField] private Text totalStarsText;
        [SerializeField] private Text totalCoinsText;

        [Header("Level Select Popup")]
        [SerializeField] private GameObject levelSelectPanel;
        [SerializeField] private Button closeLevelSelectButton;
        [SerializeField] private LevelCardUI[] levelCards;

        private void Start()
        {
            // Keep our ordered list of LevelData assets available to the Gameplay scene.
            GameProgress.AllLevels = new List<LevelData>(levels);

            if (playButton != null)
            {
                playButton.onClick.AddListener(OnPlayPressed);
            }
            if (levelSelectButton != null)
            {
                levelSelectButton.onClick.AddListener(OpenLevelSelect);
            }
            if (closeLevelSelectButton != null)
            {
                closeLevelSelectButton.onClick.AddListener(CloseLevelSelect);
            }
            if (soundToggleButton != null)
            {
                soundToggleButton.onClick.AddListener(OnSoundTogglePressed);
            }

            if (levelSelectPanel != null)
            {
                levelSelectPanel.SetActive(false);
            }

            if (mascotAnimator != null)
            {
                mascotAnimator.SetIdle();
            }

            RefreshHud();
            RefreshLevelCards();
        }

        private void RefreshHud()
        {
            if (totalStarsText != null)
            {
                int earned = GameProgress.GetTotalStars(levels);
                int maxStars = levels.Count * 3;
                totalStarsText.text = earned + " / " + maxStars;
            }

            if (totalCoinsText != null)
            {
                totalCoinsText.text = GameProgress.GetCoins().ToString();
            }

            if (soundIconImage != null && audioManager != null)
            {
                soundIconImage.sprite = audioManager.IsMuted ? soundOffSprite : soundOnSprite;
            }
        }

        private void RefreshLevelCards()
        {
            if (levelCards == null)
            {
                return;
            }

            for (int i = 0; i < levelCards.Length; i++)
            {
                if (levelCards[i] == null)
                {
                    continue;
                }

                if (i < levels.Count && levels[i] != null)
                {
                    LevelData level = levels[i];
                    int stars = GameProgress.GetStars(level.LevelId);
                    bool unlocked = GameProgress.IsLevelUnlocked(level.LevelId);
                    levelCards[i].gameObject.SetActive(true);
                    levelCards[i].Setup(level, stars, unlocked, StartLevel);
                }
                else
                {
                    levelCards[i].gameObject.SetActive(false);
                }
            }
        }

        private void OnPlayPressed()
        {
            if (levels == null || levels.Count == 0)
            {
                return;
            }

            // Pick the highest unlocked level that doesn't have 3 stars yet, or fallback to Level 1.
            LevelData levelToPlay = levels[0];
            for (int i = 0; i < levels.Count; i++)
            {
                LevelData lvl = levels[i];
                if (lvl != null && GameProgress.IsLevelUnlocked(lvl.LevelId))
                {
                    levelToPlay = lvl;
                    if (GameProgress.GetStars(lvl.LevelId) == 0)
                    {
                        break;
                    }
                }
            }

            StartLevel(levelToPlay);
        }

        private void StartLevel(LevelData level)
        {
            GameProgress.SelectedLevel = level;
            if (screenTransition != null)
            {
                screenTransition.LoadSceneWithFade(gameplaySceneName);
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(gameplaySceneName);
            }
        }

        public void OpenLevelSelect()
        {
            RefreshLevelCards();
            if (levelSelectPanel != null)
            {
                levelSelectPanel.SetActive(true);
            }
            if (mascotAnimator != null)
            {
                mascotAnimator.PlayHappyReaction(0.65f);
            }
        }

        public void CloseLevelSelect()
        {
            if (levelSelectPanel != null)
            {
                levelSelectPanel.SetActive(false);
            }
        }

        private void OnSoundTogglePressed()
        {
            if (audioManager != null)
            {
                audioManager.ToggleSound();
                RefreshHud();
            }
        }
    }
}
