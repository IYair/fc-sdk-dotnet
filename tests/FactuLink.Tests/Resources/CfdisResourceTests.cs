using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using FactuLink;
using FactuLink.Models;
using FactuLink.Resources;
using FluentAssertions;
using Xunit;

namespace FactuLink.Tests.Resources;

public class CfdisResourceTests
{
    private static (CfdisResource, StubHandler) Build()
    {
        var stub = new StubHandler();
        var http = new HttpClient(stub);
        var client = new HttpApiClient(new FactuLinkOptions { ApiKey = "sk_test_x", Timeout = TimeSpan.FromSeconds(5), Retries = 0 }, http);
        return (new CfdisResource(client), stub);
    }

    [Fact]
    public async Task Create_posts_to_cfdis_endpoint_and_passes_idempotency_key()
    {
        var (cfdis, stub) = Build();
        stub.EnqueueJson(new { id = "1", uuid = "abc", tipo = "I" }, HttpStatusCode.Created);

        var result = await cfdis.CreateAsync(new CreateCfdiParams
        {
            Tipo = "I",
            Receptor = new CfdiReceptor { Rfc = "XAXX010101000", Nombre = "X", RegimenFiscal = "601", DomicilioFiscal = "06600", UsoCfdi = "G03" },
            Conceptos = new System.Collections.Generic.List<CfdiConcepto>
            {
                new() { ClaveProdServ = "43211503", Descripcion = "Laptop", Cantidad = 1, ClaveUnidad = "H87", ValorUnitario = 15000 },
            },
        }, idempotencyKey: "key-1");

        result.Uuid.Should().Be("abc");
        stub.Requests[0].Uri.AbsolutePath.Should().Be("/api/v1/cfdis");
        stub.Requests[0].Headers["Idempotency-Key"].Should().Be("key-1");
        stub.Requests[0].Body.Should().Contain("\"clave_prod_serv\":\"43211503\"");
        stub.Requests[0].Body.Should().Contain("\"regimen_fiscal\":\"601\"");
    }

    [Fact]
    public async Task Get_calls_uuid_endpoint()
    {
        var (cfdis, stub) = Build();
        stub.EnqueueJson(new { id = "1", uuid = "u-1" });

        var result = await cfdis.GetAsync("u-1");

        result.Uuid.Should().Be("u-1");
        stub.Requests[0].Uri.AbsolutePath.Should().Be("/api/v1/cfdis/u-1");
    }

    [Fact]
    public async Task Cancel_posts_motivo_to_cancel_endpoint()
    {
        var (cfdis, stub) = Build();
        stub.EnqueueJson(new { id = "1", uuid = "u-1", estado = "cancelado" });

        await cfdis.CancelAsync("u-1", new CancelCfdiParams { Motivo = "02" });

        stub.Requests[0].Method.Should().Be(HttpMethod.Post);
        stub.Requests[0].Uri.AbsolutePath.Should().Be("/api/v1/cfdis/u-1/cancel");
        stub.Requests[0].Body.Should().Contain("\"motivo\":\"02\"");
    }

    [Fact]
    public async Task DownloadXml_returns_bytes()
    {
        var (cfdis, stub) = Build();
        var bytes = System.Text.Encoding.UTF8.GetBytes("<x/>");
        stub.EnqueueBytes(bytes, "application/xml");

        var result = await cfdis.DownloadXmlAsync("u-1");

        result.Should().Equal(bytes);
        stub.Requests[0].Uri.AbsolutePath.Should().Be("/api/v1/cfdis/u-1/xml");
    }

    [Fact]
    public async Task ListAutoPaginate_iterates_over_pages()
    {
        var (cfdis, stub) = Build();
        stub.EnqueueJson(new
        {
            data = new[] { new { id = "1", uuid = "a" }, new { id = "2", uuid = "b" } },
            pagination = new { has_more = true, next_cursor = "cur-2", limit = 2 },
        });
        stub.EnqueueJson(new
        {
            data = new[] { new { id = "3", uuid = "c" } },
            pagination = new { has_more = false, next_cursor = (string?)null, limit = 2 },
        });

        var collected = new System.Collections.Generic.List<string>();
        await foreach (var item in cfdis.ListAutoPaginateAsync(new CfdiListParams { Limit = 2 }))
        {
            collected.Add(item.Uuid);
        }

        collected.Should().Equal("a", "b", "c");
        stub.Requests.Should().HaveCount(2);
        stub.Requests[1].Uri.Query.Should().Contain("cursor=cur-2");
    }

    [Fact]
    public async Task ListAutoPaginate_does_not_mutate_input_params()
    {
        var (cfdis, stub) = Build();
        stub.EnqueueJson(new
        {
            data = new[] { new { id = "1", uuid = "a" } },
            pagination = new { has_more = true, next_cursor = "cur-2", limit = 1 },
        });
        stub.EnqueueJson(new
        {
            data = new[] { new { id = "2", uuid = "b" } },
            pagination = new { has_more = false, next_cursor = (string?)null, limit = 1 },
        });

        var input = new CfdiListParams { Limit = 1, Estado = "timbrado" };
        var inputCursorBefore = input.Cursor;
        var inputEstadoBefore = input.Estado;

        await foreach (var _ in cfdis.ListAutoPaginateAsync(input)) { /* drain */ }

        input.Cursor.Should().Be(inputCursorBefore, "input must not be mutated");
        input.Estado.Should().Be(inputEstadoBefore);
    }

    [Fact]
    public async Task List_passes_filters_as_query_params()
    {
        var (cfdis, stub) = Build();
        stub.EnqueueJson(new
        {
            data = System.Array.Empty<object>(),
            pagination = new { has_more = false, next_cursor = (string?)null, limit = 10 },
        });

        await cfdis.ListAsync(new CfdiListParams { Estado = "timbrado", Limit = 50 });

        var q = stub.Requests[0].Uri.Query;
        q.Should().Contain("estado=timbrado");
        q.Should().Contain("limit=50");
    }
}
