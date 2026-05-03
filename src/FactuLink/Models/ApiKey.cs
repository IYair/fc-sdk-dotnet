using System.Text.Json.Serialization;

namespace FactuLink.Models;

public class ApiKey
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("prefix")]
    public string Prefix { get; set; } = string.Empty;

    [JsonPropertyName("created_at")]
    public string CreatedAt { get; set; } = string.Empty;

    [JsonPropertyName("last_used_at")]
    public string? LastUsedAt { get; set; }
}

public sealed class ApiKeyWithSecret : ApiKey
{
    [JsonPropertyName("key")]
    public string Key { get; set; } = string.Empty;
}

public sealed class CreateApiKeyParams
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}
