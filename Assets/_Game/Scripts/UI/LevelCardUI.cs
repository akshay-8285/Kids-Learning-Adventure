using System;
using UnityEngine;
using UnityEngine.UI;
using MathMonsterAdventure.Data;

namespace MathMonsterAdventure.UI
{
    /// <summary>
    /// Displays one selectable level card in the Level Selection screen.
    /// </summary>
    public class LevelCardUI : MonoBehaviour
    {
        [SerializeField] private Button cardButton;
        [SerializeField] private Image cardBackground;
        [SerializeField] private Text levelNumberText;
        [SerializeField] private Text levelTitleText;
        [SerializeField] private Text topicText;
        [SerializeField] private Text difficultyText;
        [SerializeField] private Image[] starIcons;
        [SerializeField] private GameObject lockOverlay;
        [SerializeField] private Sprite goldStarSprite;
        [SerializeField] private Sprite emptyStarSprite;
        [SerializeField] private Sprite unlockedCardSprite;
        [SerializeField] private Sprite lockedCardSprite;

        private LevelData boundLevel;
        private Action<LevelData> onClickCallback;

        public void Setup(LevelData level, int starsEarned, bool isUnlocked, Action<LevelData> onSelected)
        {
            boundLevel = level;
            onClickCallback = onSelected;

            if (levelNumberText != null)
            {
                levelNumberText.text = "LEVEL " + level.LevelId;
            }
            if (levelTitleText != null)
            {
                levelTitleText.text = level.LevelName;
            }
            if (topicText != null)
            {
                topicText.text = level.GetOperationLabel();
            }
            if (difficultyText != null)
            {
                difficultyText.text = level.Difficulty.ToString().ToUpper();
            }

            if (starIcons != null)
            {
                for (int i = 0; i < starIcons.Length; i++)
                {
                    if (starIcons[i] != null)
                    {
                        starIcons[i].sprite = (i < starsEarned) ? goldStarSprite : emptyStarSprite;
                        starIcons[i].gameObject.SetActive(isUnlocked);
                    }
                }
            }

            if (lockOverlay != null)
            {
                lockOverlay.SetActive(!isUnlocked);
            }

            if (cardBackground != null)
            {
                cardBackground.sprite = isUnlocked ? unlockedCardSprite : lockedCardSprite;
                cardBackground.color = isUnlocked ? level.AccentColor : Color.white;
            }

            if (cardButton != null)
            {
                cardButton.interactable = isUnlocked;
                cardButton.onClick.RemoveAllListeners();
                cardButton.onClick.AddListener(HandleClick);
            }
        }

        private void HandleClick()
        {
            if (boundLevel != null && onClickCallback != null)
            {
                onClickCallback.Invoke(boundLevel);
            }
        }
    }
}
