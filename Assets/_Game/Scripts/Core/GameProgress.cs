using System.Collections.Generic;
using UnityEngine;
using MathMonsterAdventure.Data;

namespace MathMonsterAdventure.Core
{
    /// <summary>
    /// Stores the currently selected level and saves simple local progress
    /// using PlayerPrefs (no personal data is ever collected).
    /// </summary>
    public static class GameProgress
    {
        private const string StarsKeyPrefix = "MMA_LevelStars_";
        private const string CoinsKey = "MMA_TotalCoins";
        private const string SoundMutedKey = "MMA_SoundMuted";

        public static LevelData SelectedLevel { get; set; }
        public static List<LevelData> AllLevels { get; set; } = new List<LevelData>();

        public static int GetStars(int levelId)
        {
            return PlayerPrefs.GetInt(StarsKeyPrefix + levelId, 0);
        }

        public static void SaveBestStars(int levelId, int starsEarned)
        {
            int clamped = Mathf.Clamp(starsEarned, 0, 3);
            int previousBest = GetStars(levelId);
            if (clamped > previousBest)
            {
                PlayerPrefs.SetInt(StarsKeyPrefix + levelId, clamped);
                PlayerPrefs.Save();
            }
        }

        public static bool IsLevelUnlocked(int levelId)
        {
            // Level 1 is always unlocked. Higher levels unlock after earning at least 1 star on the previous level.
            if (levelId <= 1)
            {
                return true;
            }

            return GetStars(levelId - 1) > 0;
        }

        public static int GetTotalStars(IReadOnlyList<LevelData> levels)
        {
            if (levels == null)
            {
                return 0;
            }

            int total = 0;
            for (int i = 0; i < levels.Count; i++)
            {
                if (levels[i] != null)
                {
                    total += GetStars(levels[i].LevelId);
                }
            }
            return total;
        }

        public static int GetCoins()
        {
            return PlayerPrefs.GetInt(CoinsKey, 0);
        }

        public static void AddCoins(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            PlayerPrefs.SetInt(CoinsKey, GetCoins() + amount);
            PlayerPrefs.Save();
        }

        public static bool IsSoundMuted()
        {
            return PlayerPrefs.GetInt(SoundMutedKey, 0) == 1;
        }

        public static void SetSoundMuted(bool muted)
        {
            PlayerPrefs.SetInt(SoundMutedKey, muted ? 1 : 0);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Finds the next level after the given level ID, or null if this was the final level.
        /// </summary>
        public static LevelData GetNextLevel(LevelData current)
        {
            if (current == null || AllLevels == null || AllLevels.Count == 0)
            {
                return null;
            }

            for (int i = 0; i < AllLevels.Count; i++)
            {
                if (AllLevels[i] != null && AllLevels[i].LevelId == current.LevelId + 1)
                {
                    return AllLevels[i];
                }
            }
            return null;
        }
    }
}
