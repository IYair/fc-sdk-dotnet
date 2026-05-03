using System.Collections.Generic;

namespace FactuLink.Models;

public class ListParams
{
    public int? Limit { get; set; }

    public string? Cursor { get; set; }

    public IDictionary<string, string?> Extra { get; } = new Dictionary<string, string?>();

    public virtual IDictionary<string, string> ToQuery()
    {
        var q = new Dictionary<string, string>();
        if (Limit.HasValue) q["limit"] = Limit.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        if (!string.IsNullOrEmpty(Cursor)) q["cursor"] = Cursor!;
        foreach (var kv in Extra)
        {
            if (!string.IsNullOrEmpty(kv.Value)) q[kv.Key] = kv.Value!;
        }
        return q;
    }
}

public sealed class ClientListParams : ListParams
{
    public string? Q { get; set; }

    public override IDictionary<string, string> ToQuery()
    {
        var q = base.ToQuery();
        if (!string.IsNullOrEmpty(Q)) q["q"] = Q!;
        return q;
    }
}

public sealed class CfdiListParams : ListParams
{
    public string? Estado { get; set; }
    public string? ReceptorRfc { get; set; }
    public string? FechaDesde { get; set; }
    public string? FechaHasta { get; set; }

    public override IDictionary<string, string> ToQuery()
    {
        var q = base.ToQuery();
        if (!string.IsNullOrEmpty(Estado)) q["estado"] = Estado!;
        if (!string.IsNullOrEmpty(ReceptorRfc)) q["receptor_rfc"] = ReceptorRfc!;
        if (!string.IsNullOrEmpty(FechaDesde)) q["fecha_desde"] = FechaDesde!;
        if (!string.IsNullOrEmpty(FechaHasta)) q["fecha_hasta"] = FechaHasta!;
        return q;
    }
}
