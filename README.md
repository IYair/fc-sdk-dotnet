# FactuLink (.NET SDK)

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-Standard%202.0%20%7C%208.0-512BD4.svg)](https://dotnet.microsoft.com)

SDK oficial de [FactuLink](https://factulink.com.mx) para .NET. Facturación electrónica CFDI 4.0 conforme al Anexo 20 del SAT (México), con tipos nativos, async/await, `IAsyncEnumerable` para auto-paginación y excepciones tipadas.

## Instalación

```bash
dotnet add package FactuLink
```

Compatible con **.NET Standard 2.0** (.NET Framework 4.6.1+, Mono, Xamarin, Unity) y **.NET 8+**.

## Quickstart

```csharp
using FactuLink;
using FactuLink.Models;

using var fc = new FactuLinkClient(new FactuLinkOptions
{
    ApiKey = "sk_test_...",
});

// Emitir un CFDI
var cfdi = await fc.Cfdis.CreateAsync(new CreateCfdiParams
{
    Tipo = "I",
    Receptor = new CfdiReceptor
    {
        Rfc = "XAXX010101000",
        Nombre = "Cliente de Prueba",
        RegimenFiscal = "601",
        DomicilioFiscal = "06600",
        UsoCfdi = "G03",
    },
    Conceptos =
    {
        new CfdiConcepto
        {
            ClaveProdServ = "43211503",
            Descripcion = "Laptop",
            Cantidad = 1,
            ClaveUnidad = "H87",
            ValorUnitario = 15000m,
        },
    },
});

Console.WriteLine(cfdi.Uuid);

// Descargar PDF
var pdfBytes = await fc.Cfdis.DownloadPdfAsync(cfdi.Uuid);
await File.WriteAllBytesAsync($"{cfdi.Uuid}.pdf", pdfBytes);
```

## Recursos disponibles

| Recurso | Métodos |
|---------|---------|
| `fc.Cfdis` | `CreateAsync`, `ListAsync`, `GetAsync`, `CancelAsync`, `DownloadXmlAsync`, `DownloadPdfAsync`, `SatStatusAsync`, `ValidateAsync`, `ListAutoPaginateAsync` |
| `fc.Clients` | `CreateAsync`, `ListAsync`, `GetAsync`, `UpdateAsync`, `DeleteAsync` |
| `fc.Certificates` | `UploadAsync`, `ListAsync`, `GetAsync`, `UpdateAsync`, `DeleteAsync` |
| `fc.Catalogs` | `ProductsAsync`, `UnitsAsync`, `TaxRegimesAsync`, `CfdiUsagesAsync`, `PaymentFormsAsync`, `PaymentMethodsAsync`, `CurrenciesAsync`, `CountriesAsync` |
| `fc.Webhooks` | `CreateAsync`, `ListAsync`, `UpdateAsync`, `DeleteAsync`, `DeliveriesAsync`, `TestAsync` |
| `fc.Ai` | `CreateFromTextAsync`, `ConfirmInvoiceAsync`, `CopilotAsync` |
| `fc.ApiKeys` | `CreateAsync`, `ListAsync`, `RevokeAsync` |

## Paginación automática

Usa `IAsyncEnumerable<T>` — itera con `await foreach`:

```csharp
await foreach (var cfdi in fc.Cfdis.ListAutoPaginateAsync(new CfdiListParams { Estado = "timbrado" }))
{
    Console.WriteLine(cfdi.Uuid);
}
```

## Manejo de errores

```csharp
using FactuLink.Exceptions;

try
{
    await fc.Cfdis.CreateAsync(parameters);
}
catch (RateLimitException ex)
{
    Console.WriteLine($"Retry after {ex.RetryAfter}s");
}
catch (AuthException)
{
    Console.WriteLine("API key inválida");
}
catch (ApiException ex)
{
    Console.WriteLine($"{ex.Code}: {ex.Message}");
    foreach (var detail in ex.Details) Console.WriteLine(detail.ToString());
}
```

Jerarquía: `RateLimitException` y `AuthException` heredan de `ApiException`, que hereda de `FactuLinkException`.

## Configuración

```csharp
var fc = new FactuLinkClient(new FactuLinkOptions
{
    ApiKey  = "sk_live_...",                       // Requerido
    BaseUrl = "https://api.factulink.com.mx",      // Default
    Timeout = TimeSpan.FromSeconds(30),            // Default 30s
    Retries = 2,                                   // Default 2 reintentos en 429/5xx con backoff exp
});
```

### Inyectar tu propio HttpClient

Útil para `IHttpClientFactory`, proxies, handlers personalizados:

```csharp
var http = httpClientFactory.CreateClient("factulink");
var fc = new FactuLinkClient(new FactuLinkOptions { ApiKey = "..." }, http);
```

Cuando pasas tu propio `HttpClient`, el SDK no lo dispone (lo administras tú).

## Ambientes

- **Sandbox** — usa API Keys con prefijo `sk_test_...`. Las llamadas usan MockPAC y no consumen folios reales.
- **Producción** — usa API Keys con prefijo `sk_live_...`. Las llamadas timbran con el PAC real (Finkok).

El mismo `BaseUrl` (`https://api.factulink.com.mx`) atiende ambos ambientes — el prefijo de la API Key determina cuál usar.

## Cancellation

Todos los métodos aceptan `CancellationToken` opcional:

```csharp
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
var cfdi = await fc.Cfdis.GetAsync(uuid, cts.Token);
```

## Idempotency

Para evitar duplicados en POST `Cfdis.CreateAsync`:

```csharp
await fc.Cfdis.CreateAsync(parameters, idempotencyKey: Guid.NewGuid().ToString());
```

## Documentación

- **Portal de developers:** [docs.factulink.com.mx](https://docs.factulink.com.mx) (próximamente)
- **OpenAPI spec:** [openapi.json](https://docs.factulink.com.mx/openapi.json)
- **SDK Node.js (TypeScript):** [@factulink/node](https://github.com/IYair/fc-sdk-node)

## Reportar bugs y feature requests

Abre un issue en [github.com/IYair/fc-sdk-dotnet/issues](https://github.com/IYair/fc-sdk-dotnet/issues). Incluye:

- Versión del paquete `FactuLink`
- Versión de .NET (`dotnet --version`)
- Snippet mínimo reproducible
- Mensaje de error completo (sin tu API Key)

## Contribuir

```bash
dotnet restore
dotnet build
dotnet test
```

Sigue [Conventional Commits](https://www.conventionalcommits.org) (`fix(client):`, `feat(webhooks):`, etc.).

## Licencia

[MIT](LICENSE) © 2026 Yair Chan and FactuLink contributors
