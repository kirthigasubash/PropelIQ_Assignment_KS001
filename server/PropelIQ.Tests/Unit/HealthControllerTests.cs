using Microsoft.AspNetCore.Mvc;
using PropelIQ.Api.Controllers;

namespace PropelIQ.Tests.Unit;

[Trait("Category", "Unit")]
public sealed class HealthControllerTests
{
    private readonly HealthController _sut = new();

    [Fact]
    public void Get_ReturnsOkStatusCode()
    {
        var result = _sut.Get();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, ok.StatusCode);
    }

    [Fact]
    public void Get_ResponseBodyContainsStatusHealthy()
    {
        var result = (OkObjectResult)_sut.Get();

        var body = result.Value!;
        var statusProp = body.GetType().GetProperty("status");
        Assert.NotNull(statusProp);
        Assert.Equal("healthy", statusProp.GetValue(body));
    }

    [Fact]
    public void Get_ResponseBodyContainsTimestamp()
    {
        var result = (OkObjectResult)_sut.Get();

        var body = result.Value!;
        var tsProp = body.GetType().GetProperty("timestamp");
        Assert.NotNull(tsProp);
        Assert.IsType<DateTime>(tsProp.GetValue(body));
    }
}
