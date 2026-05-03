using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FactuLink.Models;

namespace FactuLink.Resources;

public sealed class ApiKeysResource
{
    private readonly HttpApiClient _client;

    public ApiKeysResource(HttpApiClient client)
    {
        _client = client;
    }

    public Task<ApiKeyWithSecret> CreateAsync(CreateApiKeyParams parameters, CancellationToken cancellationToken = default)
        => _client.PostAsync<ApiKeyWithSecret>("/api/v1/api-keys", parameters, null, cancellationToken);

    public async Task<IReadOnlyList<ApiKey>> ListAsync(CancellationToken cancellationToken = default)
    {
        var result = await _client.GetAsync<List<ApiKey>>("/api/v1/api-keys", null, cancellationToken).ConfigureAwait(false);
        return result ?? new List<ApiKey>();
    }

    public Task RevokeAsync(string id, CancellationToken cancellationToken = default)
        => _client.DeleteAsync($"/api/v1/api-keys/{id}", cancellationToken);
}
