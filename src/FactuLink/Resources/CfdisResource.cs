using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FactuLink.Models;

namespace FactuLink.Resources;

public sealed class CfdisResource
{
    private readonly HttpApiClient _client;

    public CfdisResource(HttpApiClient client)
    {
        _client = client;
    }

    public Task<Cfdi> CreateAsync(CreateCfdiParams parameters, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => _client.PostAsync<Cfdi>("/api/v1/cfdis", parameters, idempotencyKey, cancellationToken);

    public Task<PaginatedResponse<Cfdi>> ListAsync(CfdiListParams? parameters = null, CancellationToken cancellationToken = default)
        => _client.GetAsync<PaginatedResponse<Cfdi>>("/api/v1/cfdis", parameters?.ToQuery(), cancellationToken);

    public Task<Cfdi> GetAsync(string uuid, CancellationToken cancellationToken = default)
        => _client.GetAsync<Cfdi>($"/api/v1/cfdis/{uuid}", null, cancellationToken);

    public Task<Cfdi> CancelAsync(string uuid, CancelCfdiParams parameters, CancellationToken cancellationToken = default)
        => _client.PostAsync<Cfdi>($"/api/v1/cfdis/{uuid}/cancel", parameters, null, cancellationToken);

    public Task<byte[]> DownloadXmlAsync(string uuid, CancellationToken cancellationToken = default)
        => _client.GetRawAsync($"/api/v1/cfdis/{uuid}/xml", cancellationToken);

    public Task<byte[]> DownloadPdfAsync(string uuid, CancellationToken cancellationToken = default)
        => _client.GetRawAsync($"/api/v1/cfdis/{uuid}/pdf", cancellationToken);

    public Task<SatStatus> SatStatusAsync(string uuid, CancellationToken cancellationToken = default)
        => _client.GetAsync<SatStatus>($"/api/v1/cfdis/{uuid}/sat-status", null, cancellationToken);

    public Task<CfdiValidationResult> ValidateAsync(CreateCfdiParams parameters, CancellationToken cancellationToken = default)
        => _client.PostAsync<CfdiValidationResult>("/api/v1/cfdis/validate", parameters, null, cancellationToken);

    public async IAsyncEnumerable<Cfdi> ListAutoPaginateAsync(
        CfdiListParams? parameters = null,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        string? cursor = parameters?.Cursor;

        while (true)
        {
            var pageParams = CloneWithCursor(parameters, cursor);
            var page = await ListAsync(pageParams, cancellationToken).ConfigureAwait(false);
            foreach (var item in page.Data)
            {
                yield return item;
            }
            if (!page.Pagination.HasMore || string.IsNullOrEmpty(page.Pagination.NextCursor))
            {
                yield break;
            }
            cursor = page.Pagination.NextCursor;
        }
    }

    private static CfdiListParams CloneWithCursor(CfdiListParams? source, string? cursor)
    {
        var copy = new CfdiListParams
        {
            Cursor = cursor,
            Limit = source?.Limit,
            Estado = source?.Estado,
            ReceptorRfc = source?.ReceptorRfc,
            FechaDesde = source?.FechaDesde,
            FechaHasta = source?.FechaHasta,
        };
        if (source is not null)
        {
            foreach (var kv in source.Extra) copy.Extra[kv.Key] = kv.Value;
        }
        return copy;
    }
}
