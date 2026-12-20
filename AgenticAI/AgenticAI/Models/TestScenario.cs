namespace AgenticAI.Models;

public sealed class TestScenario
{
    public string Id { get; set; } = "";
    public string RequirementRef { get; set; } = "";
    public string Title { get; set; } = "";
    public string Type { get; set; } = "Functional";   // Functional, Negative, Boundary, Security, Performance, Usability
    public string Priority { get; set; } = "Medium";   // High, Medium, Low
    public string Preconditions { get; set; } = "";
    public List<string> Steps { get; set; } = new();
    public string ExpectedResult { get; set; } = "";
}
