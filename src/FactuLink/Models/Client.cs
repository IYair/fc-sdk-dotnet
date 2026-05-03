using System.Text.Json.Serialization;

namespace FactuLink.Models;

public sealed class Client
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("rfc")]
    public string Rfc { get; set; } = string.Empty;

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("regimen_fiscal")]
    public string RegimenFiscal { get; set; } = string.Empty;

    [JsonPropertyName("domicilio_fiscal")]
    public string DomicilioFiscal { get; set; } = string.Empty;

    [JsonPropertyName("uso_cfdi")]
    public string UsoCfdi { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("created_at")]
    public string CreatedAt { get; set; } = string.Empty;
}

public sealed class CreateClientParams
{
    [JsonPropertyName("rfc")]
    public string Rfc { get; set; } = string.Empty;

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [JsonPropertyName("regimen_fiscal")]
    public string RegimenFiscal { get; set; } = string.Empty;

    [JsonPropertyName("domicilio_fiscal")]
    public string DomicilioFiscal { get; set; } = string.Empty;

    [JsonPropertyName("uso_cfdi")]
    public string UsoCfdi { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string? Email { get; set; }
}

public sealed class UpdateClientParams
{
    [JsonPropertyName("rfc")]
    public string? Rfc { get; set; }

    [JsonPropertyName("nombre")]
    public string? Nombre { get; set; }

    [JsonPropertyName("regimen_fiscal")]
    public string? RegimenFiscal { get; set; }

    [JsonPropertyName("domicilio_fiscal")]
    public string? DomicilioFiscal { get; set; }

    [JsonPropertyName("uso_cfdi")]
    public string? UsoCfdi { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }
}
