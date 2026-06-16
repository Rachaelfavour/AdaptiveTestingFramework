using System;
using System.Collections.Generic;
using System.Linq;
using AdaptiveTestingFramework.Models;

namespace AdaptiveTestingFramework.Engine
{
    public class PriorityEngine
    {
        // Clean stable weights (NO learning yet)
        public double FailureWeight { get; set; } = 0.5;
        public double ChangeWeight { get; set; } = 0.3;
        public double RecencyWeight { get; set; } = 0.2;

        public double CalculateScore(TestCase test)
        {
            double recency =
                test.LastRunDaysAgo == 0 ? 1.0 :
                1.0 / (test.LastRunDaysAgo + 1);

            return
                (test.FailureRate * FailureWeight) +
                (test.ChangeImpact * ChangeWeight) +
                (recency * RecencyWeight);
        }

        public List<(TestCase test, double score)> RankTests(List<TestCase> tests)
        {
            return tests
                .Select(t => (test: t, score: CalculateScore(t)))
                .OrderByDescending(x => x.score)
                .ToList();
        }
    }
}