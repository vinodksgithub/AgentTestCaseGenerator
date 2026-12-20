using AgenticAI.Models;
using System.Text;

namespace AgenticAI.Exporters;

/// <summary>CSV that opens cleanly in Excel (UTF-8 with BOM).</summary>
public sealed class CsvExporter : IScenarioExporter
{
    public string FileExtension => ".csv";

    public async Task ExportAsync(IReadOnlyList<TestScenario> scenarios, string path)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id,RequirementRef,Title,Type,Priority,Preconditions,Steps,ExpectedResult");

        foreach (TestScenario s in scenarios)
        {
            string steps = string.Join("\n", s.Steps.Select((step, i) => $"{i + 1}. {step}"));

            sb.AppendLine(string.Join(",",
                Escape(s.Id), Escape(s.RequirementRef), Escape(s.Title), Escape(s.Type),
                Escape(s.Priority), Escape(s.Preconditions), Escape(steps), Escape(s.ExpectedResult)));
        }

        await File.WriteAllTextAsync(path, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    private static string Escape(string value) => $"\"{value.Replace("\"", "\"\"")}\"";
}
