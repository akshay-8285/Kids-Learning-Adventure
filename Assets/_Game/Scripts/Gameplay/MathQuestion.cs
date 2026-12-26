namespace MathMonsterAdventure.Gameplay
{
    /// <summary>
    /// Holds all data for a single math question shown to the child.
    /// </summary>
    public class MathQuestion
    {
        public int FirstNumber { get; }
        public int SecondNumber { get; }
        public string OperatorSymbol { get; }
        public int CorrectAnswer { get; }
        public int[] Options { get; }
        public string HintText { get; }

        public MathQuestion(int first, int second, string symbol, int answer, int[] options, string hint)
        {
            FirstNumber = first;
            SecondNumber = second;
            OperatorSymbol = symbol;
            CorrectAnswer = answer;
            Options = options;
            HintText = hint;
        }

        public string GetPromptText()
        {
            return FirstNumber + "  " + OperatorSymbol + "  " + SecondNumber + "  =  ?";
        }
    }
}
