using System.Net;
using PropelIQ.Tests.Fixtures;

namespace PropelIQ.Tests.Integration;

/// <summary>
/// Integration tests for the /health endpoint using a live TestContainers PostgreSQL instance.
/// Tag: Category=Integration — excluded from the unit-test CI gate, run separately.
/// Skip if TestContainers cannot pull the postgres image (CI environments without Docker).
/// </summary>
[Trait("Category", "Integration")]
public sealed class HealthIntegrationTests
    : IClassFixture<PostgreSqlFixture>, IAsyncLifetime
{
    private readonly PostgreSqlFixture _db;
    private WebApplicationFactoryFixture _factory = null!;
    private HttpClient _client = null!;

    public HealthIntegrationTests(PostgreSqlFixture db)
    {
        _db = db;
    }

    public Task InitializeAsync()
    {
        _factory = new WebApplicationFactoryFixture(_db.ConnectionString);
        _client = _factory.CreateClient();
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
    }

    [Fact]
    public async Task GetHealth_ReturnsOk()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetHealth_ResponseContainsHealthyStatus()
    {
        var response = await _client.GetAsync("/health");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Contains("healthy", body, StringComparison.OrdinalIgnoreCase);
    }
}
