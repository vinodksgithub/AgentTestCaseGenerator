using AgenticAI.Models;
using System.Text;

namespace AgenticAI.Exporters;

public sealed class MarkdownExporter : IScenarioExporter
{
    public string FileExtension => ".md";

    public async Task ExportAsync(IReadOnlyList<TestScenario> scenarios, string path)
    {
        var sb = new StringBuilder();
        sb.AppendLine("# Test Scenarios").AppendLine();
        sb.AppendLine($"Total scenarios: {scenarios.Count}").AppendLine();

        foreach (TestScenario s in scenarios)
        {
            sb.AppendLine($"## {s.Id}: {s.Title}");
            sb.AppendLine($"- **Requirement:** {s.RequirementRef}");
            sb.AppendLine($"- **Type:** {s.Type}");
            sb.AppendLine($"- **Priority:** {s.Priority}");
            sb.AppendLine($"- **Preconditions:** {s.Preconditions}").AppendLine();

            sb.AppendLine("**Steps:**");
            for (int i = 0; i < s.Steps.Count; i++)
                sb.AppendLine($"{i + 1}. {s.Steps[i]}");

            sb.AppendLine().AppendLine($"**Expected result:** {s.ExpectedResult}").AppendLine();
        }

        await File.WriteAllTextAsync(path, sb.ToString());
    }
}
