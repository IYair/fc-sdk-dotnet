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

public class WebhooksResourceTests
{
    private static (WebhooksResource, StubHandler) Build()
    {
        var stub = new StubHandler();
        var http = new HttpClient(stub);
        var client = new HttpApiClient(new FactuLinkOptions { ApiKey = "k", Timeout = TimeSpan.FromSeconds(5), Retries = 0 }, http);
        return (new WebhooksResource(client), stub);
    }

    [Fact]
    public async Task Create_posts_url_and_events()
    {
        var (webhooks, stub) = Build();
        stub.EnqueueJson(new { id = "wh_1", url = "https://x", events = new[] { "cfdi.timbrado" }, estado = "ACTIVO", consecutive_failures = 0, created_at = "now" }, HttpStatusCode.Created);

        var endpoint = await webhooks.CreateAsync(new CreateWebhookParams
        {
            Url = "https://x",
            Events = new System.Collections.Generic.List<string> { "cfdi.timbrado" },
        });

        endpoint.Id.Should().Be("wh_1");
        stub.Requests[0].Body.Should().Contain("\"url\":\"https://x\"");
        stub.Requests[0].Body.Should().Contain("\"events\":[\"cfdi.timbrado\"]");
    }

    [Fact]
    public async Task Update_uses_patch()
    {
        var (webhooks, stub) = Build();
        stub.EnqueueJson(new { id = "wh_1", url = "https://y", events = System.Array.Empty<string>(), estado = "PAUSADO", consecutive_failures = 0, created_at = "now" });

        await webhooks.UpdateAsync("wh_1", new UpdateWebhookParams { Estado = "PAUSADO" });

        stub.Requests[0].Method.Method.Should().Be("PATCH");
        stub.Requests[0].Uri.AbsolutePath.Should().Be("/api/v1/webhooks/wh_1");
    }

    [Fact]
    public async Task Test_posts_to_test_endpoint()
    {
        var (webhooks, stub) = Build();
        stub.EnqueueJson(new { success = true });

        var result = await webhooks.TestAsync("wh_1");

        result.Success.Should().BeTrue();
        stub.Requests[0].Uri.AbsolutePath.Should().Be("/api/v1/webhooks/wh_1/test");
        stub.Requests[0].Method.Should().Be(HttpMethod.Post);
    }
}
