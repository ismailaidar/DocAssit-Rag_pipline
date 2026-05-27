using Azure.AI.Projects;
using Azure.AI.Projects.Agents;
using Azure.AI.Extensions.OpenAI;
using Azure.Identity;
using OpenAI.Responses;
using DotNetEnv;
using DocAssist.Console.Services;

#pragma warning disable OPENAI001

Env.TraversePath().Load();

// string agentName = Environment.GetEnvironmentVariable("AGENT_NAME")
//     ?? throw new InvalidOperationException("AGENT_NAME environment variable is not set.");
// string endpoint = Environment.GetEnvironmentVariable("OPENAI_ENDPOINT")
//     ?? throw new InvalidOperationException("OPENAI_ENDPOINT environment variable is not set.");
// const string agentVersion = "1";

// AIProjectClient projectClient = new AIProjectClient(endpoint: new Uri(endpoint), 
//                                                     tokenProvider: new DefaultAzureCredential());

// AgentReference agentReference = new(name: agentName, version: agentVersion);

// // create response API
// ProjectResponsesClient responseClient = 
//     projectClient.ProjectOpenAIClient.GetProjectResponsesClientForAgent(agentReference);


// ResponseResult response =
//     await responseClient.CreateResponseAsync("What's the Weather like In Marrakech?");

// Console.WriteLine(response.GetOutputText());

await SearchIndexer.CreateIndexAsync();

string markdown = await DocumentExtractor.ExtractTextAsync("TheFakeCompanyCorp_QA.pdf");
await SearchIndexer.UploadDocumentAsync(markdown);
await SearchIndexer.SearchAsync("How to coordinate with a doctor?");