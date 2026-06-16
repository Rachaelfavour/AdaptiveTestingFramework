namespace AdaptiveTestingFramework.Models
{
    public class TestCase
    {
        public string Name { get; set; } = string.Empty;

        public double FailureRate { get; set; }

        public int ExecutionTime { get; set; }

        public int LastRunDaysAgo { get; set; }

        public double ChangeImpact { get; set; }

        // NEW: mutation-style fault probability
        public double FaultProbability { get; set; }
    }
}