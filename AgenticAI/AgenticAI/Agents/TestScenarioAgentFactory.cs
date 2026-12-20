using AgenticAI.Configuration;
using Microsoft.Agents.AI;
using OpenAI;
using System.ClientModel;
using OpenAI.Chat;

namespace AgenticAI.Agents;

/// <summary>Builds the agent that turns requirements into test scenarios.</summary>
public static class TestScenarioAgentFactory
{
    private const string Instructions = """
        You are a senior QA engineer. You are given a software requirements document, or one part of it,
        and you write test scenarios for it.

        Rules:
        - Cover every distinct requirement: happy path, negative cases, boundary values, input validation,
          error handling, security, and non-functional aspects when the document mentions them.
        - Put the requirement ID or section name in "requirementRef" (use "N/A" if there is none).
        - Do not invent features that are not in the document. If something is ambiguous, write a scenario
          for the stated behaviour and note the assumption in "preconditions".
        - "type" must be one of: Functional, Negative, Boundary, Security, Performance, Usability.
        - "priority" must be one of: High, Medium, Low.
        - Keep steps short and actionable. Keep expected results specific and verifiable.
        - Respond with ONLY a JSON array. No markdown fences, no commentary.

        Each array element must look like this:
        {
          "id": "TC-001",
          "requirementRef": "REQ-12",
          "title": "Login succeeds with valid credentials",
          "type": "Functional",
          "priority": "High",
          "preconditions": "User account exists and is active",
          "steps": ["Open the login page", "Enter a valid username and password", "Click Login"],
          "expectedResult": "User lands on the dashboard"
        }
        """;

    public static AIAgent Create(AppSettings settings)
    {
        var client = new OpenAIClient(new ApiKeyCredential(settings.ApiKey));

        return client
            .GetChatClient(settings.Model)
            .AsAIAgent(instructions: Instructions, name: "TestScenarioWriter");
    }
}
