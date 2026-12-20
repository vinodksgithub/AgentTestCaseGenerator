using AgenticAI.Models;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using System.Text.Json;

namespace AgenticAI.Services;

/// <summary>Sends requirement text to the agent and parses the returned scenarios.</summary>
public sealed class TestScenarioGenerator
{
    private const int MaxAttempts = 2;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly AIAgent _agent;

    public TestScenarioGenerator(AIAgent agent) => _agent = agent;

    /// <summary>Token usage accumulated across all calls.</summary>
    public UsageDetails TotalUsage { get; } = new();

    public async Task<List<TestScenario>> GenerateAsync(
        string requirements,
        Action<string>? progress = null,
        CancellationToken ct = default)
    {
        IReadOnlyList<string> chunks = TextChunker.Split(requirements);
        var all = new List<TestScenario>();

        for (int i = 0; i < chunks.Count; i++)
        {
            progress?.Invoke($"Generating scenarios for part {i + 1} of {chunks.Count}...");
            all.AddRange(await GenerateForChunkAsync(chunks[i], i + 1, chunks.Count, ct));
        }

        return Normalize(all);
    }

    private async Task<List<TestScenario>> GenerateForChunkAsync(string chunk, int part, int total, CancellationToken ct)
    {
        string prompt = $"Requirements document (part {part} of {total}):\n\n{chunk}\n\nWrite the test scenarios as a JSON array.";

        for (int attempt = 1; ; attempt++)
        {
            AgentResponse response = await _agent.RunAsync(prompt, cancellationToken: ct);

            if (response.Usage is { } usage)
                TotalUsage.Add(usage);

            try
            {
                string json = ExtractJsonArray(response.Text);
                return JsonSerializer.Deserialize<List<TestScenario>>(json, JsonOptions) ?? new();
            }
            catch (JsonException) when (attempt < MaxAttempts)
            {
                // The model returned malformed JSON; ask again.
            }
        }
    }

    // Tolerates stray text or ```json fences around the array.
    private static string ExtractJsonArray(string text)
    {
        int start = text.IndexOf('[');
        int end = text.LastIndexOf(']');
        if (start < 0 || end <= start)
            throw new JsonException("No JSON array found in the model response.");
        return text[start..(end + 1)];
    }

    // Remove duplicates across chunks and renumber the IDs.
    private static List<TestScenario> Normalize(List<TestScenario> scenarios)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var result = scenarios.Where(s => seen.Add(s.Title.Trim())).ToList();

        for (int i = 0; i < result.Count; i++)
            result[i].Id = $"TC-{i + 1:000}";

        return result;
    }
}
