using Azure;
using Azure.AI.ContentSafety;
using Azure.Identity;

namespace DocAssist.Console.Services;

// <summary>
/// Reference: https://learn.microsoft.com/en-us/azure/ai-services/content-safety/quickstart-text?pivots=programming-language-csharp&tabs=cli%2Cwindows
/// </summary>
public static class ContentSafetyChecker
{
    private static readonly string Endpoint =
        Environment.GetEnvironmentVariable("CONTENT_SAFETY_ENDPOINT")
        ?? throw new InvalidOperationException("CONTENT_SAFETY_ENDPOINT is not set.");

    private static readonly ContentSafetyClient Client = new ContentSafetyClient(
        new Uri(Endpoint),
        new DefaultAzureCredential()
    );

    public static async Task<bool> AnalyzeText(string text)
    {
        var request = new AnalyzeTextOptions(text);
        Response<AnalyzeTextResult> response;
        try
        {
            response = Client.AnalyzeText(request);
        }
        catch (RequestFailedException ex)
        {
            System.Console.WriteLine("Analyze text failed.\nStatus code: {0}, Error code: {1}, Error message: {2}", ex.Status, ex.ErrorCode, ex.Message);
            throw;
        }

        foreach (var result in response.Value.CategoriesAnalysis)
        {
            if (result.Severity >= 4)
            {
                System.Console.WriteLine($"Blocked: {result.Category} severity {result.Severity}");
                return false;
            }
        }

        return true;
    }
}