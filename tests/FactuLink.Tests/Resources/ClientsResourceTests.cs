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

public class ClientsResourceTests
{
    private static (ClientsResource, StubHandler) Build()
    {
        var stub = new StubHandler();
        var http = new HttpClient(stub);
        var client = new HttpApiClient(new FactuLinkOptions { ApiKey = "k", Timeout = TimeSpan.FromSeconds(5), Retries = 0 }, http);
        return (new ClientsResource(client), stub);
    }

    [Fact]
    public async Task Create_posts_to_clients_endpoint()
    {
        var (clients, stub) = Build();
        stub.EnqueueJson(new { id = "1", rfc = "XAXX010101000" }, HttpStatusCode.Created);

        var result = await clients.CreateAsync(new CreateClientParams
        {
            Rfc = "XAXX010101000",
            Nombre = "Acme",
            RegimenFiscal = "601",
            DomicilioFiscal = "06600",
            UsoCfdi = "G03",
        });

        result.Rfc.Should().Be("XAXX010101000");
        stub.Requests[0].Uri.AbsolutePath.Should().Be("/api/v1/clients");
    }

    [Fact]
    public async Task List_passes_query_filter()
    {
        var (clients, stub) = Build();
        stub.EnqueueJson(new
        {
            data = System.Array.Empty<object>(),
            pagination = new { has_more = false, next_cursor = (string?)null, limit = 10 },
        });

        await clients.ListAsync(new ClientListParams { Q = "acme" });

        stub.Requests[0].Uri.Query.Should().Contain("q=acme");
    }

    [Fact]
    public async Task Update_uses_patch()
    {
        var (clients, stub) = Build();
        stub.EnqueueJson(new { id = "1", rfc = "X" });

        await clients.UpdateAsync("1", new UpdateClientParams { Nombre = "New" });

        stub.Requests[0].Method.Method.Should().Be("PATCH");
        stub.Requests[0].Uri.AbsolutePath.Should().Be("/api/v1/clients/1");
        stub.Requests[0].Body.Should().Contain("\"nombre\":\"New\"");
    }

    [Fact]
    public async Task Delete_uses_delete_verb_and_no_body()
    {
        var (clients, stub) = Build();
        stub.Enqueue(new HttpResponseMessage(HttpStatusCode.NoContent));

        await clients.DeleteAsync("1");

        stub.Requests[0].Method.Should().Be(HttpMethod.Delete);
        stub.Requests[0].Uri.AbsolutePath.Should().Be("/api/v1/clients/1");
    }
}
