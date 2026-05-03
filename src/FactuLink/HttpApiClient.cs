using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FactuLink.Exceptions;

namespace FactuLink;

public class HttpApiClient : IDisposable
{
    internal const string SdkVersion = "0.2.0";
    private const string DefaultBaseUrl = "https://api.factulink.com.mx";

    private static readonly HashSet<int> RetryableStatus = new()
    {
        429, 500, 502, 503, 504,
    };

    internal static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
    };

    private readonly HttpClient _http;
    private readonly bool _ownsHttpClient;
    private readonly string _apiKey;
    private readonly string _baseUrl;
    private readonly TimeSpan _timeout;
    private readonly int _maxRetries;

    public HttpApiClient(FactuLinkOptions options) : this(options, null)
    {
    }

    public HttpApiClient(FactuLinkOptions options, HttpClient? httpClient)
    {
        if (options is null) throw new ArgumentNullException(nameof(options));
        if (string.IsNullOrWhiteSpace(options.ApiKey))
            throw new ArgumentException("ApiKey requerido", nameof(options));

        _apiKey = options.ApiKey;
        _baseUrl = (string.IsNullOrEmpty(options.BaseUrl) ? DefaultBaseUrl : options.BaseUrl).TrimEnd('/');
        _timeout = options.Timeout > TimeSpan.Zero ? options.Timeout : TimeSpan.FromSeconds(30);
        _maxRetries = options.Retries < 0 ? 0 : options.Retries;

        if (httpClient is null)
        {
            _http = new HttpClient();
            _ownsHttpClient = true;
        }
        else
        {
            _http = httpClient;
            _ownsHttpClient = false;
        }
    }

    public Task<T> GetAsync<T>(string path, IDictionary<string, string>? query = null, CancellationToken cancellationToken = default)
        => ExecuteAsync<T>(HttpMethod.Get, path, contentFactory: null, query, idempotencyKey: null, ReadJsonAsync<T>, cancellationToken);

    public Task<T> PostAsync<T>(string path, object? body = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)
        => ExecuteAsync<T>(HttpMethod.Post, path, JsonContentFactory(body), query: null, idempotencyKey, ReadJsonAsync<T>, cancellationToken);

    public Task<T> PatchAsync<T>(string path, object? body = null, CancellationToken cancellationToken = default)
        => ExecuteAsync<T>(new HttpMethod("PATCH"), path, JsonContentFactory(body), query: null, idempotencyKey: null, ReadJsonAsync<T>, cancellationToken);

    public Task DeleteAsync(string path, CancellationToken cancellationToken = default)
        => ExecuteAsync<object?>(HttpMethod.Delete, path, contentFactory: null, query: null, idempotencyKey: null, NoContentAsync, cancellationToken);

    public Task<byte[]> GetRawAsync(string path, CancellationToken cancellationToken = default)
        => ExecuteAsync<byte[]>(HttpMethod.Get, path, contentFactory: null, query: null, idempotencyKey: null, ReadBytesAsync, cancellationToken);

    public Task<T> PostMultipartAsync<T>(string path, MultipartFormDataContent content, CancellationToken cancellationToken = default)
    {
        if (content is null) throw new ArgumentNullException(nameof(content));
        // The caller-owned MultipartFormDataContent cannot be safely re-sent across retries
        // (its boundary stream is already consumed). Disable retries for this single call.
        return ExecuteAsync<T>(HttpMethod.Post, path, () => content, query: null, idempotencyKey: null, ReadJsonAsync<T>, cancellationToken, ownsContent: false, retriesOverride: 0);
    }

    private static Func<HttpContent?>? JsonContentFactory(object? body)
    {
        if (body is null) return null;
        return () =>
        {
            var json = JsonSerializer.Serialize(body, JsonOptions);
            return new StringContent(json, Encoding.UTF8, "application/json");
        };
    }

    private async Task<TResult> ExecuteAsync<TResult>(
        HttpMethod method,
        string path,
        Func<HttpContent?>? contentFactory,
        IDictionary<string, string>? query,
        string? idempotencyKey,
        Func<HttpResponseMessage, CancellationToken, Task<TResult>> readBody,
        CancellationToken cancellationToken,
        bool ownsContent = true,
        int? retriesOverride = null)
    {
        var url = BuildUrl(path, query);
        Exception? lastError = null;
        var maxRetries = retriesOverride ?? _maxRetries;

        for (var attempt = 0; attempt <= maxRetries; attempt++)
        {
            if (attempt > 0)
            {
                var backoffMs = Math.Min(1000 * (int)Math.Pow(2, attempt - 1), 10_000);
                await Task.Delay(backoffMs, cancellationToken).ConfigureAwait(false);
            }

            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(_timeout);

            var attemptContent = contentFactory?.Invoke();

            try
            {
                using var request = new HttpRequestMessage(method, url);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
                request.Headers.UserAgent.ParseAdd($"factulink-dotnet/{SdkVersion}");
                if (!string.IsNullOrEmpty(idempotencyKey))
                {
                    request.Headers.TryAddWithoutValidation("Idempotency-Key", idempotencyKey);
                }
                request.Content = attemptContent;

                HttpResponseMessage response;
                try
                {
                    response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cts.Token).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                {
                    throw new TimeoutException($"Request timed out after {_timeout.TotalSeconds}s");
                }

                // Detach so `using var request` does not dispose attemptContent — we manage it in `finally`.
                request.Content = null;

                using (response)
                {
                    var statusCode = (int)response.StatusCode;

                    if (!response.IsSuccessStatusCode)
                    {
                        if (RetryableStatus.Contains(statusCode) && attempt < maxRetries)
                        {
                            lastError = await BuildErrorAsync(response, cts.Token).ConfigureAwait(false);
                            continue;
                        }
                        throw await BuildErrorAsync(response, cts.Token).ConfigureAwait(false);
                    }

                    // Read body under the linked CTS so timeout covers full response.
                    return await readBody(response, cts.Token).ConfigureAwait(false);
                }
            }
            finally
            {
                if (ownsContent)
                {
                    attemptContent?.Dispose();
                }
            }
        }

        throw lastError ?? new FactuLinkException("Unexpected retry-loop exit without error");
    }

    private static async Task<T> ReadJsonAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.StatusCode == HttpStatusCode.NoContent || response.Content is null)
        {
            return default!;
        }

#if NET5_0_OR_GREATER
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        var result = await JsonSerializer.DeserializeAsync<T>(stream, JsonOptions, cancellationToken).ConfigureAwait(false);
#else
        var bytes = await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
        if (bytes.Length == 0) return default!;
        var result = JsonSerializer.Deserialize<T>(bytes, JsonOptions);
#endif
        return result!;
    }

    private static async Task<byte[]> ReadBytesAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
#if NET5_0_OR_GREATER
        return await response.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
#else
        return await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
#endif
    }

    private static Task<object?> NoContentAsync(HttpResponseMessage response, CancellationToken cancellationToken)
        => Task.FromResult<object?>(null);

    private static async Task<ApiException> BuildErrorAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var status = (int)response.StatusCode;

        if (status == 401)
        {
            return new AuthException();
        }

        if (status == 429)
        {
            var retryAfter = 60;
            if (response.Headers.TryGetValues("Retry-After", out var values))
            {
                foreach (var v in values)
                {
                    if (int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed))
                    {
                        retryAfter = parsed;
                        break;
                    }
                }
            }
            return new RateLimitException(retryAfter);
        }

        var code = "API_ERROR";
        var message = $"HTTP {status}";
        IReadOnlyList<JsonElement> details = Array.Empty<JsonElement>();

        try
        {
#if NET5_0_OR_GREATER
            var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken).ConfigureAwait(false);
#else
            var text = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            using var doc = JsonDocument.Parse(text);
#endif
            if (doc.RootElement.TryGetProperty("error", out var err))
            {
                if (err.TryGetProperty("code", out var codeEl) && codeEl.ValueKind == JsonValueKind.String)
                {
                    code = codeEl.GetString() ?? code;
                }
                if (err.TryGetProperty("message", out var msgEl) && msgEl.ValueKind == JsonValueKind.String)
                {
                    message = msgEl.GetString() ?? message;
                }
                if (err.TryGetProperty("details", out var detEl) && detEl.ValueKind == JsonValueKind.Array)
                {
                    var list = new List<JsonElement>(detEl.GetArrayLength());
                    foreach (var item in detEl.EnumerateArray())
                    {
                        list.Add(item.Clone());
                    }
                    details = list;
                }
            }
        }
        catch
        {
            // ignore JSON parse errors
        }

        return new ApiException(status, code, message, details);
    }

    private string BuildUrl(string path, IDictionary<string, string>? query)
    {
        var sb = new StringBuilder(_baseUrl);
        if (!path.StartsWith("/", StringComparison.Ordinal)) sb.Append('/');
        sb.Append(path);

        if (query is { Count: > 0 })
        {
            sb.Append('?');
            var first = true;
            foreach (var kv in query)
            {
                if (!first) sb.Append('&');
                sb.Append(Uri.EscapeDataString(kv.Key));
                sb.Append('=');
                sb.Append(Uri.EscapeDataString(kv.Value ?? string.Empty));
                first = false;
            }
        }

        return sb.ToString();
    }

    public void Dispose()
    {
        if (_ownsHttpClient)
        {
            _http.Dispose();
        }
    }
}
