using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace FactuLink.Tests;

internal sealed class CapturedRequest
{
    public HttpMethod Method { get; init; } = HttpMethod.Get;
    public Uri Uri { get; init; } = new("http://placeholder");
    public Dictionary<string, string> Headers { get; init; } = new();
    public string? Body { get; init; }
}

internal sealed class StubHandler : HttpMessageHandler
{
    private readonly Queue<Func<HttpRequestMessage, HttpResponseMessage>> _responders = new();
    public List<CapturedRequest> Requests { get; } = new();

    public void Enqueue(HttpResponseMessage response)
    {
        _responders.Enqueue(_ => response);
    }

    public void EnqueueJson(object body, HttpStatusCode status = HttpStatusCode.OK, IDictionary<string, string>? headers = null)
    {
        var json = JsonSerializer.Serialize(body);
        var resp = new HttpResponseMessage(status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        };
        if (headers is not null)
        {
            foreach (var kv in headers)
            {
                resp.Headers.TryAddWithoutValidation(kv.Key, kv.Value);
            }
        }
        Enqueue(resp);
    }

    public void EnqueueRawJson(string json, HttpStatusCode status = HttpStatusCode.OK, IDictionary<string, string>? headers = null)
    {
        var resp = new HttpResponseMessage(status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        };
        if (headers is not null)
        {
            foreach (var kv in headers)
            {
                resp.Headers.TryAddWithoutValidation(kv.Key, kv.Value);
            }
        }
        Enqueue(resp);
    }

    public void EnqueueBytes(byte[] data, string contentType = "application/octet-stream", HttpStatusCode status = HttpStatusCode.OK)
    {
        var content = new ByteArrayContent(data);
        content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);
        var resp = new HttpResponseMessage(status) { Content = content };
        Enqueue(resp);
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var captured = new CapturedRequest
        {
            Method = request.Method,
            Uri = request.RequestUri ?? new Uri("http://placeholder"),
            Body = request.Content is null ? null : await request.Content.ReadAsStringAsync().ConfigureAwait(false),
        };
        foreach (var h in request.Headers)
        {
            captured.Headers[h.Key] = string.Join(",", h.Value);
        }
        if (request.Content is not null)
        {
            foreach (var h in request.Content.Headers)
            {
                captured.Headers[h.Key] = string.Join(",", h.Value);
            }
        }
        Requests.Add(captured);

        if (_responders.Count == 0)
        {
            throw new InvalidOperationException("StubHandler has no more responses queued");
        }
        var responder = _responders.Dequeue();
        return responder(request);
    }
}
