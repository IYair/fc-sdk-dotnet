using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using FactuLink;
using FactuLink.Models;
using FactuLink.Resources;
using FluentAssertions;
using Xunit;

namespace FactuLink.Tests.Resources;

public class CertificatesResourceTests
{
    private static (CertificatesResource, StubHandler) Build()
    {
        var stub = new StubHandler();
        var http = new HttpClient(stub);
        var client = new HttpApiClient(new FactuLinkOptions { ApiKey = "k", Timeout = TimeSpan.FromSeconds(5), Retries = 0 }, http);
        return (new CertificatesResource(client), stub);
    }

    [Fact]
    public async Task Upload_sends_multipart_request_with_cer_key_and_password()
    {
        var (certs, stub) = Build();
        stub.EnqueueJson(new { id = "csd_1", numero_certificado = "1234", rfc = "X", vigente_desde = "", vigente_hasta = "", estado = "active", es_default = true }, HttpStatusCode.Created);

        var result = await certs.UploadAsync(new UploadCertificateParams
        {
            Cer = new byte[] { 1, 2, 3 },
            Key = new byte[] { 4, 5, 6 },
            Password = "secret123",
        });

        result.Id.Should().Be("csd_1");
        var req = stub.Requests[0];
        req.Method.Should().Be(HttpMethod.Post);
        req.Uri.AbsolutePath.Should().Be("/api/v1/csds");
        req.Headers.Should().ContainKey("Content-Type");
        req.Headers["Content-Type"].Should().StartWith("multipart/form-data");
        // Body should contain field names + password
        req.Body.Should().Contain("name=cer");
        req.Body.Should().Contain("name=key");
        req.Body.Should().Contain("name=password");
        req.Body.Should().Contain("secret123");
    }
}
