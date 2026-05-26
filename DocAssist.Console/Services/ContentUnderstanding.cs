using Azure;
using Azure.AI.ContentUnderstanding;
using Azure.Identity;
using System.Net.Mime;
using DotNetEnv;

namespace DocAssist.Console.Services;
public static class DocumentExtractor
{
    public static async Task<string> ExtractTextAsync(string filePath)
    {
        Env.TraversePath().Load();
        string endpoint = Environment.GetEnvironmentVariable("CONTENT_UNDERSTANDING_ENDPOINT")
            ?? throw new InvalidOperationException("CONTENT_UNDERSTANDING_ENDPOINT is not set.");

        ContentUnderstandingClient client = new(new Uri(endpoint), new DefaultAzureCredential());

        BinaryData fileData = BinaryData.FromBytes(await File.ReadAllBytesAsync(filePath));

        Operation<AnalysisResult> operation = await client.AnalyzeBinaryAsync(
            WaitUntil.Started,
            "prebuilt-documentSearch",
            fileData,
            contentType: MediaTypeNames.Application.Pdf);

        while (!operation.HasCompleted)
        {
            await Task.Delay(TimeSpan.FromSeconds(3));
            await operation.UpdateStatusAsync();
        }

        AnalysisResult result = operation.Value;
        return result.Contents[0].Markdown;
    }
}