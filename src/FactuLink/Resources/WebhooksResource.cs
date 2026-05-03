using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FactuLink.Models;

namespace FactuLink.Resources;

public sealed class WebhooksResource
{
    private readonly HttpApiClient _client;

    public WebhooksResource(HttpApiClient client)
    {
        _client = client;
    }

    public Task<WebhookEndpoint> CreateAsync(CreateWebhookParams parameters, CancellationToken cancellationToken = default)
        => _client.PostAsync<WebhookEndpoint>("/api/v1/webhooks", parameters, null, cancellationToken);

    public async Task<IReadOnlyList<WebhookEndpoint>> ListAsync(CancellationToken cancellationToken = default)
    {
        var result = await _client.GetAsync<List<WebhookEndpoint>>("/api/v1/webhooks", null, cancellationToken).ConfigureAwait(false);
        return result ?? new List<WebhookEndpoint>();
    }

    public Task<WebhookEndpoint> UpdateAsync(string id, UpdateWebhookParams parameters, CancellationToken cancellationToken = default)
        => _client.PatchAsync<WebhookEndpoint>($"/api/v1/webhooks/{id}", parameters, cancellationToken);

    public Task DeleteAsync(string id, CancellationToken cancellationToken = default)
        => _client.DeleteAsync($"/api/v1/webhooks/{id}", cancellationToken);

    public async Task<IReadOnlyList<WebhookDelivery>> DeliveriesAsync(string id, CancellationToken cancellationToken = default)
    {
        var result = await _client.GetAsync<List<WebhookDelivery>>($"/api/v1/webhooks/{id}/deliveries", null, cancellationToken).ConfigureAwait(false);
        return result ?? new List<WebhookDelivery>();
    }

    public Task<WebhookTestResult> TestAsync(string id, CancellationToken cancellationToken = default)
        => _client.PostAsync<WebhookTestResult>($"/api/v1/webhooks/{id}/test", null, null, cancellationToken);
}
