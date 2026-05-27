using System.Text.Json.Serialization;

namespace DocAssist.Console.Models;

class PharmacyDoc
{
    [JsonPropertyName("id")]
    public string Id { get; set; }
    [JsonPropertyName("content")]
    public string Content { get; set; }
}