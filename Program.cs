using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;
using AdaptiveTestingFramework;
using AdaptiveTestingFramework.Engine;
using AdaptiveTestingFramework.Models;

var rand = new Random();

var tests = new List<TestCase>
{
    new TestCase { Name = "LoginTest", FailureRate = 0.2, ExecutionTime = 12, LastRunDaysAgo = 2, ChangeImpact = 0.9, FaultProbability = 0.7 },
    new TestCase { Name = "CheckoutTest", FailureRate = 0.1, ExecutionTime = 25, LastRunDaysAgo = 10, ChangeImpact = 0.7, FaultProbability = 0.5 },
    new TestCase { Name = "SearchTest", FailureRate = 0.05, ExecutionTime = 8, LastRunDaysAgo = 20, ChangeImpact = 0.4, FaultProbability = 0.2 }
};

var userProfiles = JsonSerializer.Deserialize<List<UserProfile>>(
    File.ReadAllText("userprofiles.json")
)!;

var historyFile = "testhistory.json";
var history = File.Exists(historyFile)
    ? JsonSerializer.Deserialize<List<TestHistory>>(File.ReadAllText(historyFile))!
    : new List<TestHistory>();

var engine = new PriorityEngine();

var modelScores = new List<double>();
var baselineScores = new List<double>();

foreach (var userProfile in userProfiles)
{
    Console.WriteLine($"\nUSER PROFILE: {userProfile.FocusArea}\n");

    var adjustedTests = tests.Select(t =>
    {
        if (userProfile.HighRiskUsage)
            t.ChangeImpact *= 1.2;

        if (t.Name.Contains(userProfile.FocusArea))
            t.FailureRate *= 1.5;

        var past = history.FirstOrDefault(h => h.TestName == t.Name);
        if (past != null)
            t.ChangeImpact += past.LastScore * 0.1;

        return t;
    }).ToList();

    // -----------------------------
    // MODEL
    // -----------------------------
    var ranked = engine.RankTests(adjustedTests);

    double modelApfd = CalculateAPFD(ranked, rand);
    modelScores.Add(modelApfd);

    Console.WriteLine("MODEL APFD:");
    Console.WriteLine(modelApfd.ToString("F4"));

    // -----------------------------
    // BASELINE (RANDOM)
    // -----------------------------
    var randomRank = adjustedTests.OrderBy(x => rand.Next()).ToList();

    double baselineApfd = CalculateAPFD(
        randomRank.Select((t, i) => (test: t, score: 0.0)).ToList(),
        rand
    );

    baselineScores.Add(baselineApfd);

    Console.WriteLine("BASELINE APFD:");
    Console.WriteLine(baselineApfd.ToString("F4"));

    // -----------------------------
    // MEMORY UPDATE
    // -----------------------------
    foreach (var item in ranked)
    {
        bool passed = item.score < 0.6;

        var existing = history.FirstOrDefault(h => h.TestName == item.test.Name);

        if (existing == null)
        {
            history.Add(new TestHistory
            {
                TestName = item.test.Name,
                LastScore = item.score,
                Passed = passed,
                RunCount = 1
            });
        }
        else
        {
            existing.LastScore = item.score;
            existing.Passed = passed;
            existing.RunCount++;
        }
    }
}

// Save history
File.WriteAllText(
    historyFile,
    JsonSerializer.Serialize(history, new JsonSerializerOptions
    {
        WriteIndented = true
    })
);

// -----------------------------
// STATISTICS
// -----------------------------
Console.WriteLine("\n==============================");
Console.WriteLine("STATISTICAL RESULTS");
Console.WriteLine("==============================");

PrintStats("MODEL", modelScores);
PrintStats("BASELINE", baselineScores);

// -----------------------------
// FUNCTIONS
// -----------------------------
double CalculateAPFD(List<(TestCase test, double score)> ranked, Random rand)
{
    var faulty = ranked
        .Select((t, i) => new { Test = t, Index = i + 1 })
        .Where(x => rand.NextDouble() < x.Test.test.FaultProbability)
        .ToList();

    int n = ranked.Count;
    int m = faulty.Count;

    if (m == 0) return 0;

    double sum = faulty.Sum(f => f.Index);

    return 1.0 - (sum / (double)(n * m)) + (1.0 / (2 * n));
}

void PrintStats(string label, List<double> data)
{
    double mean = data.Average();
    double variance = data.Select(x => Math.Pow(x - mean, 2)).Average();
    double std = Math.Sqrt(variance);

    double ci95 = 1.96 * (std / Math.Sqrt(data.Count));

    Console.WriteLine($"\n{label} RESULTS");
    Console.WriteLine($"Mean: {mean:F4}");
    Console.WriteLine($"Std Dev: {std:F4}");
    Console.WriteLine($"95% CI: ±{ci95:F4}");
}
