using System.Threading;
using System.Threading.Tasks;
using FactuLink.Models;

namespace FactuLink.Resources;

public sealed class ClientsResource
{
    private readonly HttpApiClient _client;

    public ClientsResource(HttpApiClient client)
    {
        _client = client;
    }

    public Task<Client> CreateAsync(CreateClientParams parameters, CancellationToken cancellationToken = default)
        => _client.PostAsync<Client>("/api/v1/clients", parameters, null, cancellationToken);

    public Task<PaginatedResponse<Client>> ListAsync(ClientListParams? parameters = null, CancellationToken cancellationToken = default)
        => _client.GetAsync<PaginatedResponse<Client>>("/api/v1/clients", parameters?.ToQuery(), cancellationToken);

    public Task<Client> GetAsync(string id, CancellationToken cancellationToken = default)
        => _client.GetAsync<Client>($"/api/v1/clients/{id}", null, cancellationToken);

    public Task<Client> UpdateAsync(string id, UpdateClientParams parameters, CancellationToken cancellationToken = default)
        => _client.PatchAsync<Client>($"/api/v1/clients/{id}", parameters, cancellationToken);

    public Task DeleteAsync(string id, CancellationToken cancellationToken = default)
        => _client.DeleteAsync($"/api/v1/clients/{id}", cancellationToken);
}
