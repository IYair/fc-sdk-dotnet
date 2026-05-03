using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using FactuLink.Models;

namespace FactuLink.Resources;

public sealed class CertificatesResource
{
    private readonly HttpApiClient _client;

    public CertificatesResource(HttpApiClient client)
    {
        _client = client;
    }

    public async Task<Certificate> UploadAsync(UploadCertificateParams parameters, CancellationToken cancellationToken = default)
    {
        using var content = new MultipartFormDataContent();

        var cerContent = new ByteArrayContent(parameters.Cer);
        cerContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        content.Add(cerContent, "cer", "cert.cer");

        var keyContent = new ByteArrayContent(parameters.Key);
        keyContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        content.Add(keyContent, "key", "cert.key");

        content.Add(new StringContent(parameters.Password), "password");

        return await _client.PostMultipartAsync<Certificate>("/api/v1/csds", content, cancellationToken).ConfigureAwait(false);
    }

    public Task<PaginatedResponse<Certificate>> ListAsync(CancellationToken cancellationToken = default)
        => _client.GetAsync<PaginatedResponse<Certificate>>("/api/v1/csds", null, cancellationToken);

    public Task<Certificate> GetAsync(string id, CancellationToken cancellationToken = default)
        => _client.GetAsync<Certificate>($"/api/v1/csds/{id}", null, cancellationToken);

    public Task<Certificate> UpdateAsync(string id, UpdateCertificateParams parameters, CancellationToken cancellationToken = default)
        => _client.PatchAsync<Certificate>($"/api/v1/csds/{id}", parameters, cancellationToken);

    public Task DeleteAsync(string id, CancellationToken cancellationToken = default)
        => _client.DeleteAsync($"/api/v1/csds/{id}", cancellationToken);
}
