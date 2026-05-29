using Azure.AI.Projects;
using Azure.AI.Projects.Agents;
using Azure.AI.Extensions.OpenAI;
using Azure.Identity;
using OpenAI.Responses;
using DotNetEnv;
using DocAssist.Console.Services;

#pragma warning disable OPENAI001

Env.TraversePath().Load();

string agentName = Environment.GetEnvironmentVariable("AGENT_NAME")
    ?? throw new InvalidOperationException("AGENT_NAME environment variable is not set.");
string endpoint = Environment.GetEnvironmentVariable("OPENAI_ENDPOINT")
    ?? throw new InvalidOperationException("OPENAI_ENDPOINT environment variable is not set.");
const string agentVersion = "1";

AIProjectClient projectClient = new AIProjectClient(endpoint: new Uri(endpoint),
                                                    tokenProvider: new DefaultAzureCredential());

AgentReference agentReference = new AgentReference(name: agentName, version: agentVersion);

// create response API
ProjectResponsesClient responseClient =
    projectClient.ProjectOpenAIClient.GetProjectResponsesClientForAgent(agentReference);

await SearchIndexer.CreateIndexAsync();

string markdown = await DocumentExtractor.ExtractTextAsync("TheFakeCompanyCorp_QA.pdf");
await SearchIndexer.UploadDocumentAsync(markdown);

Console.WriteLine("Ask me anything about TheFakeCompanyCorp!");
string input = Console.ReadLine() ?? string.Empty;

// add memory
string? previousResponseId = null;

while (!string.IsNullOrWhiteSpace(input))
{
  if (!await ContentSafetyChecker.AnalyzeText(input))
  {
      Console.WriteLine("Your message was flagged. Please rephrase.\n");
      input = Console.ReadLine() ?? string.Empty;
      continue;
  }

  string chunks = await SearchIndexer.SearchAsync(input);

  // Feed model with retrieved chunks + user's question
  string systemPrompt = $"""
    You are a helpful assistant for TheFakeCompanyCorp specialty pharmacy.
    Answer the user's question based ONLY on the following document content.
    If the answer is not in the content, say "I don't have that information."
    Document content:
    {chunks}
    """;

  var inputItems = new List<ResponseItem>
  {
      ResponseItem.CreateSystemMessageItem(systemPrompt),
      ResponseItem.CreateUserMessageItem(input)
  };
  ResponseResult response =
    await responseClient.CreateResponseAsync(inputItems, previousResponseId: previousResponseId);

  previousResponseId = response.Id;

  var outputText = response.GetOutputText();
  if (!await ContentSafetyChecker.AnalyzeText(outputText))
  {
      Console.WriteLine("Your message was flagged. Please rephrase.\n");
      input = Console.ReadLine() ?? string.Empty;
      continue;
  }
  
  Console.WriteLine($"\nAnswer: {outputText}\n");

  input = Console.ReadLine() ?? string.Empty;
}

