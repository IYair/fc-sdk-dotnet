using System.Text.Json.Serialization;

namespace FactuLink.Models;

public sealed class Certificate
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("numero_certificado")]
    public string NumeroCertificado { get; set; } = string.Empty;

    [JsonPropertyName("rfc")]
    public string Rfc { get; set; } = string.Empty;

    [JsonPropertyName("vigente_desde")]
    public string VigenteDesde { get; set; } = string.Empty;

    [JsonPropertyName("vigente_hasta")]
    public string VigenteHasta { get; set; } = string.Empty;

    [JsonPropertyName("estado")]
    public string Estado { get; set; } = string.Empty;

    [JsonPropertyName("es_default")]
    public bool EsDefault { get; set; }
}

public sealed class UploadCertificateParams
{
    public byte[] Cer { get; set; } = System.Array.Empty<byte>();

    public byte[] Key { get; set; } = System.Array.Empty<byte>();

    public string Password { get; set; } = string.Empty;
}

public sealed class UpdateCertificateParams
{
    [JsonPropertyName("es_default")]
    public bool? EsDefault { get; set; }
}
