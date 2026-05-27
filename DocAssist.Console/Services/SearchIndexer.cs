using Azure.Identity;
using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using Azure.Search.Documents.Indexes.Models;
using Azure.Search.Documents.Models;
using DocAssist.Console.Models;

public static class SearchIndexer
{
    private static readonly string Endpoint = 
        Environment.GetEnvironmentVariable("SEARCH_ENDPOINT") 
        ?? throw new InvalidOperationException("SEARCH_ENDPOINT is not set.");
    
    private static readonly string IndexName = "fakecorp-docs";

    public static async Task CreateIndexAsync()
    {
        SearchIndexClient? indexClient = new SearchIndexClient(endpoint: new Uri(uriString: Endpoint), tokenCredential: new DefaultAzureCredential());

        var index = new SearchIndex(IndexName)
        {
            Fields =
            {
                new SimpleField("id", SearchFieldDataType.String) { IsKey = true },
                new SearchableField("content")
            }
        };

        await indexClient.CreateOrUpdateIndexAsync(index);
        Console.WriteLine("Index created.");
    }

    public static async Task UploadDocumentAsync(string content)
    {
        var searchClient = new SearchClient(new Uri(Endpoint), IndexName, new DefaultAzureCredential());

        var document = new
        {
            id = "1",
            content = content
        };

        await searchClient.UploadDocumentsAsync(new[] { document });
        Console.WriteLine("Document uploaded.");
    }

    // Performs a search query and returns the combined content of all matching documents.
    // Reference: https://learn.microsoft.com/en-us/azure/search/search-how-to-dotnet-sdk#example-application
    public static async Task<string> SearchAsync(string query)
    {
        SearchClient searchClient = new SearchClient(
                new Uri(Endpoint), 
                IndexName, 
                new DefaultAzureCredential());

        SearchResults<PharmacyDoc> results = await searchClient.SearchAsync<PharmacyDoc>(query);

        Console.WriteLine($"Query: {query}\n");
        string combinedResults = "";

        await foreach (SearchResult<PharmacyDoc> result in results.GetResultsAsync())
        {
            combinedResults += result.Document.Content + "\n\n";
        }

        return combinedResults;
    }
}