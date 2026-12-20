using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Chat;
using System;
using System.ClientModel;   // ApikeyCredential
using System.Threading.Tasks;

namespace AgenticAI
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
           ?? throw new InvalidOperationException("Environment variable OPENAI_API_KEY is not set.");

            OpenAIClient client = new OpenAIClient(new ApiKeyCredential(apiKey));
            
            ChatClientAgent agent = client.GetChatClient("gpt-6-luna").AsAIAgent();

            AgentResponse response = await agent.RunAsync("Write a note about Jayanagara in Bengaluru - less then 50 words");

            Console.WriteLine("" + response);
            
            if (response.Usage is { } usage)
            {
              Console.WriteLine($"Prompt Tokens: {usage.InputTokenCount}");
              Console.WriteLine($"Completion Tokens: {usage.OutputTokenCount}");
              Console.WriteLine($"Total Tokens: {usage.TotalTokenCount}");
             }

            await foreach (AgentResponseUpdate resp in agent.RunStreamingAsync("Name 5 animals from India "))
            {
                Console.Write(resp);
            }

        }
    }
}
