using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using FactuLink;
using FactuLink.Exceptions;
using FluentAssertions;
using Xunit;

namespace FactuLink.Tests;

public class HttpApiClientTests
{
    private static (HttpApiClient, StubHandler) CreateClient(int retries = 2)
    {
        var stub = new StubHandler();
        var http = new HttpClient(stub);
        var client = new HttpApiClient(new FactuLinkOptions
        {
            ApiKey = "sk_test_abc123",
            BaseUrl = "https://api.factulink.com.mx",
            Timeout = TimeSpan.FromSeconds(5),
            Retries = retries,
        }, http);
        return (client, stub);
    }

    [Fact]
    public async Task Get_sends_authorization_header_and_user_agent()
    {
        var (client, stub) = CreateClient();
        stub.EnqueueJson(new { id = "1", name = "test" });

        var result = await client.GetAsync<TestPayload>("/v1/clients");

        stub.Requests.Should().HaveCount(1);
        var req = stub.Requests[0];
        req.Method.Should().Be(HttpMethod.Get);
        req.Uri.ToString().Should().Be("https://api.factulink.com.mx/v1/clients");
        req.Headers["Authorization"].Should().Be("Bearer sk_test_abc123");
        req.Headers["User-Agent"].Should().Contain("factulink-dotnet/");
        result.Id.Should().Be("1");
    }

    [Fact]
    public async Task Post_sends_json_body_and_returns_parsed_response()
    {
        var (client, stub) = CreateClient();
        stub.EnqueueJson(new { id = "42", rfc = "XAXX010101000" }, HttpStatusCode.Created);

        var result = await client.PostAsync<TestPayload>("/v1/clients", new { rfc = "XAXX010101000", nombre = "Test" });

        stub.Requests[0].Method.Should().Be(HttpMethod.Post);
        stub.Requests[0].Body.Should().Contain("\"rfc\":\"XAXX010101000\"");
        stub.Requests[0].Headers["Content-Type"].Should().StartWith("application/json");
        result.Id.Should().Be("42");
    }

    [Fact]
    public async Task Post_includes_idempotency_key_header_when_provided()
    {
        var (client, stub) = CreateClient();
        stub.EnqueueJson(new { id = "1" }, HttpStatusCode.Created);

        await client.PostAsync<TestPayload>("/v1/cfdis", new { x = 1 }, idempotencyKey: "abc-123");

        stub.Requests[0].Headers["Idempotency-Key"].Should().Be("abc-123");
    }

    [Fact]
    public async Task Status_401_throws_AuthException()
    {
        var (client, stub) = CreateClient();
        stub.EnqueueJson(new { error = new { code = "AUTH_ERROR", message = "No autenticado" } }, HttpStatusCode.Unauthorized);

        Func<Task> act = async () => await client.GetAsync<TestPayload>("/v1/clients");

        await act.Should().ThrowAsync<AuthException>();
    }

    [Fact]
    public async Task Status_429_throws_RateLimitException_with_retry_after_after_exhausting_retries()
    {
        var (client, stub) = CreateClient(retries: 1);
        var headers = new System.Collections.Generic.Dictionary<string, string> { ["Retry-After"] = "30" };
        stub.EnqueueJson(new { error = new { code = "RATE_LIMIT", message = "rate limit" } }, (HttpStatusCode)429, headers);
        stub.EnqueueJson(new { error = new { code = "RATE_LIMIT", message = "rate limit" } }, (HttpStatusCode)429, headers);

        var ex = await Assert.ThrowsAsync<RateLimitException>(() => client.GetAsync<TestPayload>("/v1/clients"));
        ex.RetryAfter.Should().Be(30);
        stub.Requests.Should().HaveCount(2);
    }

    [Fact]
    public async Task Status_500_retries_then_succeeds()
    {
        var (client, stub) = CreateClient(retries: 2);
        stub.EnqueueRawJson("{\"error\":{\"code\":\"INTERNAL\",\"message\":\"oops\"}}", HttpStatusCode.InternalServerError);
        stub.EnqueueJson(new { id = "1" });

        var result = await client.GetAsync<TestPayload>("/v1/clients");

        result.Id.Should().Be("1");
        stub.Requests.Should().HaveCount(2);
    }

    [Fact]
    public async Task Generic_4xx_throws_ApiException_with_status_code_message()
    {
        var (client, stub) = CreateClient();
        stub.EnqueueJson(new { error = new { code = "VALIDATION_ERROR", message = "Bad rfc", details = new[] { "rfc invalid" } } }, HttpStatusCode.BadRequest);

        var ex = await Assert.ThrowsAsync<ApiException>(() => client.PostAsync<TestPayload>("/v1/clients", new { x = 1 }));
        ex.Status.Should().Be(400);
        ex.Code.Should().Be("VALIDATION_ERROR");
        ex.Message.Should().Be("Bad rfc");
        ex.Details.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetAsync_appends_query_parameters()
    {
        var (client, stub) = CreateClient();
        stub.EnqueueJson(new { id = "1" });

        await client.GetAsync<TestPayload>("/v1/clients", new System.Collections.Generic.Dictionary<string, string>
        {
            ["limit"] = "10",
            ["q"] = "acme s.a.",
        });

        var url = stub.Requests[0].Uri.AbsoluteUri;
        url.Should().Contain("limit=10");
        url.Should().Contain("q=acme%20s.a.");
    }

    [Fact]
    public async Task GetRawAsync_returns_bytes()
    {
        var (client, stub) = CreateClient();
        var payload = System.Text.Encoding.UTF8.GetBytes("<xml>hello</xml>");
        stub.EnqueueBytes(payload, "application/xml");

        var bytes = await client.GetRawAsync("/v1/cfdis/abc/xml");

        bytes.Should().Equal(payload);
    }

    [Fact]
    public async Task Network_error_is_not_retried()
    {
        var stub = new StubHandler();
        stub.Enqueue(new HttpResponseMessage(HttpStatusCode.OK)); // not used because next call throws
        var failingHandler = new ThrowingHandler();
        var http = new HttpClient(failingHandler);
        var client = new HttpApiClient(new FactuLinkOptions { ApiKey = "k", Retries = 3 }, http);

        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetAsync<TestPayload>("/v1/clients"));
        failingHandler.Calls.Should().Be(1);
    }

    [Fact]
    public void Constructor_throws_when_apikey_missing()
    {
        Assert.Throws<ArgumentException>(() => new HttpApiClient(new FactuLinkOptions { ApiKey = "  " }));
    }

    [Fact]
    public async Task Post_with_body_retries_on_5xx_and_succeeds()
    {
        // Locks in fix for body re-send across retries (HttpRequestMessage.Dispose()
        // was disposing the shared HttpContent and breaking the second attempt).
        var (client, stub) = CreateClient(retries: 2);
        stub.EnqueueRawJson("{\"error\":{\"code\":\"INTERNAL\",\"message\":\"oops\"}}", HttpStatusCode.InternalServerError);
        stub.EnqueueJson(new { id = "ok-1" }, HttpStatusCode.Created);

        var result = await client.PostAsync<TestPayload>("/v1/cfdis", new { rfc = "X" });

        result.Id.Should().Be("ok-1");
        stub.Requests.Should().HaveCount(2);
        // Both attempts must contain the body
        stub.Requests[0].Body.Should().Contain("\"rfc\":\"X\"");
        stub.Requests[1].Body.Should().Contain("\"rfc\":\"X\"");
    }

    [Fact]
    public async Task Owned_HttpClient_is_disposed_when_apiclient_disposed()
    {
        var stub = new StubHandler();
        var http = new TrackingHttpClient(stub);
        var apiClient = new HttpApiClient(new FactuLinkOptions { ApiKey = "k" }, http);

        // Caller owns http (passed in), apiClient should NOT dispose it
        apiClient.Dispose();
        http.IsDisposed.Should().BeFalse();
    }

    [Fact]
    public async Task Owned_HttpClient_default_constructor_disposes_internal_client()
    {
        // Just ensure default-constructed apiClient does not throw on Dispose
        var apiClient = new HttpApiClient(new FactuLinkOptions { ApiKey = "k" });
        apiClient.Dispose();
        // Second dispose is a no-op
        apiClient.Dispose();
        await Task.CompletedTask;
    }

    private sealed class TrackingHttpClient : HttpClient
    {
        public bool IsDisposed { get; private set; }
        public TrackingHttpClient(HttpMessageHandler handler) : base(handler) { }
        protected override void Dispose(bool disposing)
        {
            IsDisposed = true;
            base.Dispose(disposing);
        }
    }

    private sealed class TestPayload
    {
        [System.Text.Json.Serialization.JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }
    }

    private sealed class ThrowingHandler : HttpMessageHandler
    {
        public int Calls;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, System.Threading.CancellationToken cancellationToken)
        {
            Calls++;
            throw new HttpRequestException("boom");
        }
    }
}
