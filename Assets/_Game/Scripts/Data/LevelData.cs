using UnityEngine;

namespace MathMonsterAdventure.Data
{
    public enum MathOperation
    {
        Addition,
        Subtraction,
        Mixed
    }

    public enum LevelDifficulty
    {
        Easy,
        Medium,
        Advanced
    }

    /// <summary>
    /// Stores the settings for one playable math level.
    /// Create new levels from Assets -> Create -> Math Monster Adventure -> Level Data.
    /// </summary>
    [CreateAssetMenu(fileName = "Level_New", menuName = "Math Monster Adventure/Level Data")]
    public class LevelData : ScriptableObject
    {
        [Header("Basic Info")]
        [SerializeField] private int levelId = 1;
        [SerializeField] private string levelName = "Sunny Addition";
        [SerializeField] private LevelDifficulty difficulty = LevelDifficulty.Easy;

        [Header("Question Settings")]
        [SerializeField] private MathOperation enabledOperations = MathOperation.Addition;
        [SerializeField] private int minNumber = 1;
        [SerializeField] private int maxNumber = 5;
        [SerializeField] private int numberOfQuestions = 5;

        [Header("Optional Timer (0 = No Timer)")]
        [SerializeField] private float timeLimitSeconds = 0f;

        [Header("Rewards & Visual Theme")]
        [SerializeField] private int rewardStars = 3;
        [SerializeField] private Color accentColor = new Color(0.24f, 0.78f, 0.45f, 1f);

        public int LevelId => levelId;
        public string LevelName => levelName;
        public LevelDifficulty Difficulty => difficulty;
        public MathOperation EnabledOperations => enabledOperations;
        public int MinNumber => minNumber;
        public int MaxNumber => maxNumber;
        public int NumberOfQuestions => Mathf.Max(1, numberOfQuestions);
        public float TimeLimitSeconds => Mathf.Max(0f, timeLimitSeconds);
        public int RewardStars => Mathf.Clamp(rewardStars, 1, 3);
        public Color AccentColor => accentColor;

        /// <summary>
        /// Friendly short label describing the math topic for kids and parents.
        /// </summary>
        public string GetOperationLabel()
        {
            switch (enabledOperations)
            {
                case MathOperation.Addition:
                    return "Addition (+)";
                case MathOperation.Subtraction:
                    return "Subtraction (-)";
                default:
                    return "Mixed (+ / -)";
            }
        }
    }
}
