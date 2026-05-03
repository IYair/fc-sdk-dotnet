using System;

namespace FactuLink.Exceptions;

public class FactuLinkException : Exception
{
    public FactuLinkException(string message) : base(message)
    {
    }

    public FactuLinkException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
