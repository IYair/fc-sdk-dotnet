using System;
using System.Net.Http;
using FactuLink.Resources;

namespace FactuLink;

public sealed class FactuLinkClient : IDisposable
{
    private readonly HttpApiClient _http;

    public CfdisResource Cfdis { get; }
    public ClientsResource Clients { get; }
    public CertificatesResource Certificates { get; }
    public CatalogsResource Catalogs { get; }
    public WebhooksResource Webhooks { get; }
    public AiResource Ai { get; }
    public ApiKeysResource ApiKeys { get; }

    public FactuLinkClient(FactuLinkOptions options) : this(options, null)
    {
    }

    public FactuLinkClient(FactuLinkOptions options, HttpClient? httpClient)
    {
        _http = new HttpApiClient(options, httpClient);
        Cfdis = new CfdisResource(_http);
        Clients = new ClientsResource(_http);
        Certificates = new CertificatesResource(_http);
        Catalogs = new CatalogsResource(_http);
        Webhooks = new WebhooksResource(_http);
        Ai = new AiResource(_http);
        ApiKeys = new ApiKeysResource(_http);
    }

    public FactuLinkClient(string apiKey)
        : this(new FactuLinkOptions { ApiKey = apiKey })
    {
    }

    public void Dispose()
    {
        _http.Dispose();
    }
}
