using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FactuLink.Models;

public sealed class Cfdi
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("uuid")]
    public string Uuid { get; set; } = string.Empty;

    [JsonPropertyName("tipo")]
    public string Tipo { get; set; } = string.Empty;

    [JsonPropertyName("serie")]
    public string? Serie { get; set; }

    [JsonPropertyName("folio")]
    public long? Folio { get; set; }

    [JsonPropertyName("subtotal")]
    public decimal Subtotal { get; set; }

    [JsonPropertyName("total")]
    public decimal Total { get; set; }

    [JsonPropertyName("estado")]
    public string Estado { get; set; } = string.Empty;

    [JsonPropertyName("receptor_rfc")]
    public string ReceptorRfc { get; set; } = string.Empty;

    [JsonPropertyName("receptor_nombre")]
    public string ReceptorNombre { get; set; } = string.Empty;

    [JsonPropertyName("fecha_emision")]
    public string FechaEmision { get; set; } = string.Empty;

    [JsonPropertyName("fecha_timbrado")]
    public string? FechaTimbrado { get; set; }

    [JsonPropertyName("created_at")]
    public string CreatedAt { get; set; } = string.Empty;
}

public sealed class CreateCfdiParams
{
    [JsonPropertyName("tipo")]
    public string Tipo { get; set; } = "I";

    [JsonPropertyName("receptor")]
    public CfdiReceptor Receptor { get; set; } = new();

    [JsonPropertyName("conceptos")]
    public IList<CfdiConcepto> Conceptos { get; set; } = new List<CfdiConcepto>();

    [JsonPropertyName("serie")]
    public string? Serie { get; set; }

    [JsonPropertyName("forma_pago")]
    public string? FormaPago { get; set; }

    [JsonPropertyName("metodo_pago")]
    public string? MetodoPago { get; set; }

    [JsonPropertyName("moneda")]
    public string? Moneda { get; set; }

    [JsonPropertyName("tipo_cambio")]
    public decimal? TipoCambio { get; set; }

    [JsonPropertyName("condiciones_de_pago")]
    public string? CondicionesDePago { get; set; }
}

public sealed class CfdiReceptor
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
}

public sealed class CfdiConcepto
{
    [JsonPropertyName("clave_prod_serv")]
    public string ClaveProdServ { get; set; } = string.Empty;

    [JsonPropertyName("descripcion")]
    public string Descripcion { get; set; } = string.Empty;

    [JsonPropertyName("cantidad")]
    public decimal Cantidad { get; set; }

    [JsonPropertyName("clave_unidad")]
    public string ClaveUnidad { get; set; } = string.Empty;

    [JsonPropertyName("valor_unitario")]
    public decimal ValorUnitario { get; set; }

    [JsonPropertyName("objeto_impuesto")]
    public string? ObjetoImpuesto { get; set; }
}

public sealed class CancelCfdiParams
{
    [JsonPropertyName("motivo")]
    public string Motivo { get; set; } = "02";

    [JsonPropertyName("sustitucion")]
    public string? Sustitucion { get; set; }
}

public sealed class SatStatus
{
    [JsonPropertyName("estado")]
    public string Estado { get; set; } = string.Empty;

    [JsonPropertyName("es_cancelable")]
    public string EsCancelable { get; set; } = string.Empty;

    [JsonPropertyName("estatus_cancelacion")]
    public string? EstatusCancelacion { get; set; }
}

public sealed class CfdiValidationResult
{
    [JsonPropertyName("valid")]
    public bool Valid { get; set; }

    [JsonPropertyName("errors")]
    public IReadOnlyList<string> Errors { get; set; } = new List<string>();
}
