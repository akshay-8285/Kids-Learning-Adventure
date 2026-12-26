using System.Collections.Generic;
using UnityEngine;
using MathMonsterAdventure.Data;

namespace MathMonsterAdventure.Gameplay
{
    /// <summary>
    /// Generates age-appropriate addition and subtraction questions from a LevelData asset.
    /// Ensures subtraction answers are never negative and always provides 4 unique choices.
    /// </summary>
    public static class QuestionGenerator
    {
        public static MathQuestion GenerateQuestion(LevelData level, string previousPrompt = "")
        {
            int min = Mathf.Max(0, level.MinNumber);
            int max = Mathf.Max(min + 1, level.MaxNumber);

            int a = 0;
            int b = 0;
            string symbol = "+";
            int answer = 0;

            // Try up to 10 times so we don't repeat the exact same question twice in a row.
            for (int attempt = 0; attempt < 10; attempt++)
            {
                bool useAddition = PickUseAddition(level.EnabledOperations);
                if (useAddition)
                {
                    a = Random.Range(min, max + 1);
                    b = Random.Range(min, max + 1);
                    symbol = "+";
                    answer = a + b;
                }
                else
                {
                    // Make sure the first number is always >= the second number (no negative results!).
                    int x = Random.Range(min, max + 1);
                    int y = Random.Range(min, max + 1);
                    a = Mathf.Max(x, y);
                    b = Mathf.Min(x, y);
                    symbol = "-";
                    answer = a - b;
                }

                string candidatePrompt = a + "  " + symbol + "  " + b + "  =  ?";
                if (candidatePrompt != previousPrompt)
                {
                    break;
                }
            }

            int[] options = BuildFourUniqueOptions(answer);
            string hint = BuildFriendlyHint(a, b, symbol, answer);
            return new MathQuestion(a, b, symbol, answer, options, hint);
        }

        private static bool PickUseAddition(MathOperation operation)
        {
            switch (operation)
            {
                case MathOperation.Addition:
                    return true;
                case MathOperation.Subtraction:
                    return false;
                default:
                    return Random.value >= 0.5f;
            }
        }

        private static int[] BuildFourUniqueOptions(int correctAnswer)
        {
            List<int> choices = new List<int>(4) { correctAnswer };
            int[] offsets = { -3, -2, -1, 1, 2, 3, 4 };

            int safetyCounter = 0;
            while (choices.Count < 4 && safetyCounter < 40)
            {
                safetyCounter++;
                int offset = offsets[Random.Range(0, offsets.Length)];
                int wrongOption = correctAnswer + offset;
                if (wrongOption >= 0 && !choices.Contains(wrongOption))
                {
                    choices.Add(wrongOption);
                }
            }

            // Fallback if answer is near zero and we still need options.
            int extra = 0;
            while (choices.Count < 4)
            {
                if (!choices.Contains(extra))
                {
                    choices.Add(extra);
                }
                extra++;
            }

            // Fisher-Yates shuffle so the correct answer moves around randomly.
            for (int i = choices.Count - 1; i > 0; i--)
            {
                int swapIdx = Random.Range(0, i + 1);
                int temp = choices[i];
                choices[i] = choices[swapIdx];
                choices[swapIdx] = temp;
            }

            return choices.ToArray();
        }

        private static string BuildFriendlyHint(int a, int b, string symbol, int answer)
        {
            if (symbol == "+")
            {
                int start = Mathf.Max(a, b);
                int steps = Mathf.Min(a, b);
                if (steps == 0)
                {
                    return "Adding 0 keeps " + start + " the same!";
                }
                return "Start at " + start + " and count UP " + steps + "!";
            }
            else
            {
                if (b == 0)
                {
                    return "Taking away 0 leaves " + a + "!";
                }
                return "Start at " + a + " and count BACK " + b + "!";
            }
        }
    }
}
