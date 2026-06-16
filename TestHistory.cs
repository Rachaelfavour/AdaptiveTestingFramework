namespace AdaptiveTestingFramework.Models
{
    public class TestHistory
    {
        public string TestName { get; set; } = string.Empty;

        // predicted score
        public double LastScore { get; set; }

        // REAL outcome (this is what learning uses)
        public bool Passed { get; set; }

        public int RunCount { get; set; }
    }
}