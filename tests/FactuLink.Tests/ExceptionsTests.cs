using FactuLink.Exceptions;
using FluentAssertions;
using Xunit;

namespace FactuLink.Tests;

public class ExceptionsTests
{
    [Fact]
    public void AuthException_has_status_401_and_default_message()
    {
        var ex = new AuthException();
        ex.Status.Should().Be(401);
        ex.Code.Should().Be("AUTH_ERROR");
        ex.Message.Should().Be("No autenticado");
    }

    [Fact]
    public void RateLimitException_exposes_retry_after()
    {
        var ex = new RateLimitException(45);
        ex.Status.Should().Be(429);
        ex.RetryAfter.Should().Be(45);
        ex.Code.Should().Be("RATE_LIMIT");
        ex.Message.Should().Contain("45");
    }

    [Fact]
    public void ApiException_exposes_status_and_code_and_details()
    {
        using var doc = System.Text.Json.JsonDocument.Parse("[\"a\",\"b\"]");
        var details = new System.Collections.Generic.List<System.Text.Json.JsonElement>();
        foreach (var el in doc.RootElement.EnumerateArray()) details.Add(el.Clone());

        var ex = new ApiException(422, "VALIDATION_ERROR", "bad", details);

        ex.Status.Should().Be(422);
        ex.Code.Should().Be("VALIDATION_ERROR");
        ex.Details.Should().HaveCount(2);
    }

    [Fact]
    public void Exception_hierarchy_is_correct()
    {
        var auth = new AuthException();
        auth.Should().BeAssignableTo<ApiException>();
        auth.Should().BeAssignableTo<FactuLinkException>();

        var rate = new RateLimitException(10);
        rate.Should().BeAssignableTo<ApiException>();
        rate.Should().BeAssignableTo<FactuLinkException>();
    }
}
