using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FactuLink.Models;

public sealed class AiInvoicePreview
{
    [JsonPropertyName("preview")]
    public JsonElement Preview { get; set; }

    [JsonPropertyName("confidence")]
    public double Confidence { get; set; }

    [JsonPropertyName("warnings")]
    public IReadOnlyList<string> Warnings { get; set; } = new List<string>();

    [JsonPropertyName("confirmation_token")]
    public string ConfirmationToken { get; set; } = string.Empty;
}

public sealed class AiCopilotResponse
{
    [JsonPropertyName("answer")]
    public string Answer { get; set; } = string.Empty;

    [JsonPropertyName("sources")]
    public IReadOnlyList<AiCopilotSource> Sources { get; set; } = new List<AiCopilotSource>();

    [JsonPropertyName("conversation_id")]
    public string ConversationId { get; set; } = string.Empty;

    [JsonPropertyName("disclaimer")]
    public string Disclaimer { get; set; } = string.Empty;
}

public sealed class AiCopilotSource
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("reference")]
    public string Reference { get; set; } = string.Empty;
}
