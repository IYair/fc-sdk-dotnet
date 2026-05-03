using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FactuLink.Models;

public sealed class PaginatedResponse<T>
{
    [JsonPropertyName("data")]
    public IReadOnlyList<T> Data { get; set; } = new List<T>();

    [JsonPropertyName("pagination")]
    public Pagination Pagination { get; set; } = new();
}

public sealed class Pagination
{
    [JsonPropertyName("has_more")]
    public bool HasMore { get; set; }

    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; set; }

    [JsonPropertyName("limit")]
    public int Limit { get; set; }
}
