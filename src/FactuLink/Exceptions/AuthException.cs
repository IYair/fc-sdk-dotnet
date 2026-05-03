namespace FactuLink.Exceptions;

public sealed class AuthException : ApiException
{
    public AuthException(string message = "No autenticado")
        : base(401, "AUTH_ERROR", message)
    {
    }
}
