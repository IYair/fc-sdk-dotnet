using System;

namespace FactuLink;

public sealed class FactuLinkOptions
{
    public string ApiKey { get; set; } = string.Empty;

    public string BaseUrl { get; set; } = "https://api.factulink.com.mx";

    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

    public int Retries { get; set; } = 2;
}
