using System;
using System.Net.Http;
using System.Threading.Tasks;
using FactuLink;
using FactuLink.Resources;
using FluentAssertions;
using Xunit;

namespace FactuLink.Tests.Resources;

public class CatalogsResourceTests
{
    private static (CatalogsResource, StubHandler) Build()
    {
        var stub = new StubHandler();
        var http = new HttpClient(stub);
        var client = new HttpApiClient(new FactuLinkOptions { ApiKey = "k", Timeout = TimeSpan.FromSeconds(5), Retries = 0 }, http);
        return (new CatalogsResource(client), stub);
    }

    [Fact]
    public async Task Products_calls_productos_with_q()
    {
        var (catalogs, stub) = Build();
        stub.EnqueueJson(new[] { new { clave = "43211503", descripcion = "Laptop" } });

        var result = await catalogs.ProductsAsync("laptop");

        result.Should().HaveCount(1);
        stub.Requests[0].Uri.AbsolutePath.Should().Be("/api/v1/catalogs/productos");
        stub.Requests[0].Uri.Query.Should().Contain("q=laptop");
    }

    [Fact]
    public async Task TaxRegimes_calls_regimenes_with_no_query()
    {
        var (catalogs, stub) = Build();
        stub.EnqueueJson(new[] { new { clave = "601", descripcion = "PM" } });

        await catalogs.TaxRegimesAsync();

        stub.Requests[0].Uri.AbsolutePath.Should().Be("/api/v1/catalogs/regimenes");
        stub.Requests[0].Uri.Query.Should().BeEmpty();
    }

    [Fact]
    public async Task Units_supports_optional_query()
    {
        var (catalogs, stub) = Build();
        stub.EnqueueJson(System.Array.Empty<object>());
        stub.EnqueueJson(System.Array.Empty<object>());

        await catalogs.UnitsAsync();
        await catalogs.UnitsAsync("kg");

        stub.Requests[0].Uri.Query.Should().BeEmpty();
        stub.Requests[1].Uri.Query.Should().Contain("q=kg");
    }
}
