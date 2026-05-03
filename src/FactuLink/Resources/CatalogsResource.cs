using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FactuLink.Models;

namespace FactuLink.Resources;

public sealed class CatalogsResource
{
    private readonly HttpApiClient _client;

    public CatalogsResource(HttpApiClient client)
    {
        _client = client;
    }

    public Task<IReadOnlyList<CatalogItem>> ProductsAsync(string query, CancellationToken cancellationToken = default)
        => GetCatalogAsync("/api/v1/catalogs/productos", new Dictionary<string, string> { ["q"] = query }, cancellationToken);

    public Task<IReadOnlyList<CatalogItem>> UnitsAsync(string? query = null, CancellationToken cancellationToken = default)
    {
        var q = string.IsNullOrEmpty(query) ? null : new Dictionary<string, string> { ["q"] = query! };
        return GetCatalogAsync("/api/v1/catalogs/unidades", q, cancellationToken);
    }

    public Task<IReadOnlyList<CatalogItem>> TaxRegimesAsync(CancellationToken cancellationToken = default)
        => GetCatalogAsync("/api/v1/catalogs/regimenes", null, cancellationToken);

    public Task<IReadOnlyList<CatalogItem>> CfdiUsagesAsync(CancellationToken cancellationToken = default)
        => GetCatalogAsync("/api/v1/catalogs/usos-cfdi", null, cancellationToken);

    public Task<IReadOnlyList<CatalogItem>> PaymentFormsAsync(CancellationToken cancellationToken = default)
        => GetCatalogAsync("/api/v1/catalogs/formas-pago", null, cancellationToken);

    public Task<IReadOnlyList<CatalogItem>> PaymentMethodsAsync(CancellationToken cancellationToken = default)
        => GetCatalogAsync("/api/v1/catalogs/metodos-pago", null, cancellationToken);

    public Task<IReadOnlyList<CatalogItem>> CurrenciesAsync(CancellationToken cancellationToken = default)
        => GetCatalogAsync("/api/v1/catalogs/monedas", null, cancellationToken);

    public Task<IReadOnlyList<CatalogItem>> CountriesAsync(CancellationToken cancellationToken = default)
        => GetCatalogAsync("/api/v1/catalogs/paises", null, cancellationToken);

    private async Task<IReadOnlyList<CatalogItem>> GetCatalogAsync(string path, IDictionary<string, string>? query, CancellationToken cancellationToken)
    {
        var result = await _client.GetAsync<List<CatalogItem>>(path, query, cancellationToken).ConfigureAwait(false);
        return result ?? new List<CatalogItem>();
    }
}
