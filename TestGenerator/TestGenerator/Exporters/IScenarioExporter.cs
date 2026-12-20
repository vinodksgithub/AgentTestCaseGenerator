using AgenticAI.Models;

namespace AgenticAI.Exporters;

public interface IScenarioExporter
{
    string FileExtension { get; }
    Task ExportAsync(IReadOnlyList<TestScenario> scenarios, string path);
}
