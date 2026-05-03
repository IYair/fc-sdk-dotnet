using System.Text.Json.Serialization;

namespace FactuLink.Models;

public sealed class CatalogItem
{
    [JsonPropertyName("clave")]
    public string Clave { get; set; } = string.Empty;

    [JsonPropertyName("descripcion")]
    public string Descripcion { get; set; } = string.Empty;
}
