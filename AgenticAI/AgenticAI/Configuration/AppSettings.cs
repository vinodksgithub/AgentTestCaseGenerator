namespace AgenticAI.Configuration;

/// <summary>
/// Reads settings from environment variables and command-line arguments.
/// Usage: AgenticAI.exe &lt;requirements-file&gt; [output-folder]
/// </summary>
public sealed record AppSettings(string ApiKey, string Model, string InputPath, string OutputFolder)
{
    public static AppSettings Load(string[] args)
    {
        string apiKey="";//= Environment.GetEnvironmentVariable("OPENAI_API_KEY")
           // ?? throw new InvalidOperationException("Environment variable OPENAI_API_KEY is not set.");

        apiKey = "";

        string model = Environment.GetEnvironmentVariable("OPENAI_MODEL") ?? "gpt-6-luna";

        if (args.Length == 0)
            throw new ArgumentException("Usage: AgenticAI <requirements-file (.txt/.md/.docx/.pdf)> [output-folder]");

        string input = Path.GetFullPath(args[0]);

        string output = args.Length > 1
            ? Path.GetFullPath(args[1])
            : Path.Combine(Path.GetDirectoryName(input)!, "output");

        return new AppSettings(apiKey, model, input, output);
    }
}
