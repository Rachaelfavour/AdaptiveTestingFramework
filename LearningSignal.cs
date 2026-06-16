namespace AdaptiveTestingFramework.Models
{
    public class LearningSignal
    {
        public string TestName { get; set; } = string.Empty;

        // Positive or negative feedback from execution outcome
        public double OutcomeScore { get; set; }
    }
}