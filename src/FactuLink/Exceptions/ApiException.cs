using System.Collections.Generic;
using System.Text.Json;

namespace FactuLink.Exceptions;

public class ApiException : FactuLinkException
{
    public int Status { get; }

    public string Code { get; }

    public IReadOnlyList<JsonElement> Details { get; }

    public ApiException(int status, string code, string message, IReadOnlyList<JsonElement>? details = null)
        : base(message)
    {
        Status = status;
        Code = code;
        Details = details ?? new List<JsonElement>();
    }
}
