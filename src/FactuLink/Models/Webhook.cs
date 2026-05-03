using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FactuLink.Models;

public sealed class WebhookEndpoint
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("events")]
    public IReadOnlyList<string> Events { get; set; } = new List<string>();

    [JsonPropertyName("estado")]
    public string Estado { get; set; } = string.Empty;

    [JsonPropertyName("consecutive_failures")]
    public int ConsecutiveFailures { get; set; }

    [JsonPropertyName("created_at")]
    public string CreatedAt { get; set; } = string.Empty;
}

public sealed class CreateWebhookParams
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("events")]
    public IList<string> Events { get; set; } = new List<string>();
}

public sealed class UpdateWebhookParams
{
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("events")]
    public IList<string>? Events { get; set; }

    [JsonPropertyName("estado")]
    public string? Estado { get; set; }
}

public sealed class WebhookDelivery
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("endpoint_id")]
    public string EndpointId { get; set; } = string.Empty;

    [JsonPropertyName("event_type")]
    public string EventType { get; set; } = string.Empty;

    [JsonPropertyName("payload")]
    public System.Text.Json.JsonElement Payload { get; set; }

    [JsonPropertyName("response_code")]
    public int? ResponseCode { get; set; }

    [JsonPropertyName("response_body")]
    public string? ResponseBody { get; set; }

    [JsonPropertyName("attempts")]
    public int Attempts { get; set; }

    [JsonPropertyName("estado")]
    public string Estado { get; set; } = string.Empty;

    [JsonPropertyName("created_at")]
    public string CreatedAt { get; set; } = string.Empty;
}

public sealed class WebhookTestResult
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }
}
