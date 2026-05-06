using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PropelIQ.Api.Data;

namespace PropelIQ.Tests.Fixtures;

/// <summary>
/// Creates an in-process test server that replaces the production DbContext
/// with one pointing at the TestContainers PostgreSQL instance.
/// </summary>
public sealed class WebApplicationFactoryFixture : WebApplicationFactory<Program>
{
    private readonly string _connectionString;

    public WebApplicationFactoryFixture(string connectionString)
    {
        _connectionString = connectionString;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the production DbContext registration
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (descriptor is not null) services.Remove(descriptor);

            // Register test DbContext using the TestContainers connection string
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(_connectionString));
        });
    }
}
