using AgenticAI.Agents;
using AgenticAI.Configuration;
using AgenticAI.Exporters;
using AgenticAI.Models;
using AgenticAI.Services;
using Microsoft.Agents.AI;

namespace AgenticAI;

internal class Program
{
    static async Task<int> Main(string[] args)
    {
        try
        {
            AppSettings settings = AppSettings.Load(args);

            Console.WriteLine($"Reading {settings.InputPath} ...");
            string requirements = new DocumentReader().Read(settings.InputPath);

            if (string.IsNullOrWhiteSpace(requirements))
            {
                Console.Error.WriteLine("The requirements document is empty or has no readable text.");
                return 1;
            }

            AIAgent agent = TestScenarioAgentFactory.Create(settings);
            var generator = new TestScenarioGenerator(agent);

            List<TestScenario> scenarios = await generator.GenerateAsync(requirements, Console.WriteLine);

            Directory.CreateDirectory(settings.OutputFolder);
            string baseName = Path.GetFileNameWithoutExtension(settings.InputPath) + "-test-scenarios";

            IScenarioExporter[] exporters = { new MarkdownExporter(), new CsvExporter() };
            foreach (IScenarioExporter exporter in exporters)
            {
                string file = Path.Combine(settings.OutputFolder, baseName + exporter.FileExtension);
                await exporter.ExportAsync(scenarios, file);
                Console.WriteLine($"Saved: {file}");
            }

            Console.WriteLine($"\nScenarios generated: {scenarios.Count}");
            Console.WriteLine($"Input tokens : {generator.TotalUsage.InputTokenCount}");
            Console.WriteLine($"Output tokens: {generator.TotalUsage.OutputTokenCount}");
            Console.WriteLine($"Total tokens : {generator.TotalUsage.TotalTokenCount}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }
}
