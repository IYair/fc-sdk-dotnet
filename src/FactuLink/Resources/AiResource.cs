using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using FactuLink.Models;

namespace FactuLink.Resources;

public sealed class AiResource
{
    private readonly HttpApiClient _client;

    public AiResource(HttpApiClient client)
    {
        _client = client;
    }

    public Task<AiInvoicePreview> CreateFromTextAsync(string text, bool? confirm = null, CancellationToken cancellationToken = default)
        => _client.PostAsync<AiInvoicePreview>("/api/v1/ai/invoice-from-text", new InvoiceFromTextBody(text, confirm), null, cancellationToken);

    public Task<Cfdi> ConfirmInvoiceAsync(string confirmationToken, CancellationToken cancellationToken = default)
        => _client.PostAsync<Cfdi>("/api/v1/ai/invoice-from-text/confirm", new ConfirmInvoiceBody(confirmationToken), null, cancellationToken);

    public Task<AiCopilotResponse> CopilotAsync(string message, string? conversationId = null, CancellationToken cancellationToken = default)
        => _client.PostAsync<AiCopilotResponse>("/api/v1/ai/copilot", new CopilotBody(message, conversationId), null, cancellationToken);

    private sealed class InvoiceFromTextBody
    {
        public InvoiceFromTextBody(string text, bool? confirm)
        {
            Text = text;
            Confirm = confirm;
        }

        [JsonPropertyName("text")]
        public string Text { get; }

        [JsonPropertyName("confirm")]
        public bool? Confirm { get; }
    }

    private sealed class ConfirmInvoiceBody
    {
        public ConfirmInvoiceBody(string confirmationToken)
        {
            ConfirmationToken = confirmationToken;
        }

        [JsonPropertyName("confirmation_token")]
        public string ConfirmationToken { get; }
    }

    private sealed class CopilotBody
    {
        public CopilotBody(string message, string? conversationId)
        {
            Message = message;
            ConversationId = conversationId;
        }

        [JsonPropertyName("message")]
        public string Message { get; }

        [JsonPropertyName("conversation_id")]
        public string? ConversationId { get; }
    }
}
