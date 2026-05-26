using Azure.Identity; 
using OpenAI;
using OpenAI.Responses;
using System.ClientModel.Primitives;
using DotNetEnv;

#pragma warning disable OPENAI001

Env.TraversePath().Load();

string deploymentName = Environment.GetEnvironmentVariable("DEPLOYMENT_NAME")
    ?? throw new InvalidOperationException("DEPLOYMENT_NAME environment variable is not set.");
string endpoint = Environment.GetEnvironmentVariable("OPENAI_ENDPOINT")
    ?? throw new InvalidOperationException("OPENAI_ENDPOINT environment variable is not set.");

BearerTokenPolicy tokenPolicy = new(
    new DefaultAzureCredential(),
    "https://ai.azure.com/.default");

var client = new ResponsesClient(tokenPolicy,
    new OpenAIClientOptions(){
        Endpoint = new Uri($"{endpoint}"),
    });

CreateResponseOptions options = new()
{
    InputItems =
    {
        ResponseItem.CreateUserMessageItem("What's the weather like in Marrakech in Celsius?"),
    },
    Model = deploymentName
};

ResponseResult response = client.CreateResponse(options);

Console.WriteLine($"[ASSISTANT]: {response.GetOutputText()}");