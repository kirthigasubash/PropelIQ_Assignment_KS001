using Testcontainers.PostgreSql;

namespace PropelIQ.Tests.Fixtures;

/// <summary>
/// Spins up an isolated PostgreSQL 15 container for integration tests.
/// Implements IAsyncLifetime so xUnit manages container lifecycle.
/// </summary>
public sealed class PostgreSqlFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder()
        .WithImage("postgres:15-alpine")
        .WithDatabase("propeliq_test")
        .WithUsername("testuser")
        .WithPassword("testpass")
        .Build();

    public string ConnectionString => _container.GetConnectionString();

    public Task InitializeAsync() => _container.StartAsync();

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();
}
