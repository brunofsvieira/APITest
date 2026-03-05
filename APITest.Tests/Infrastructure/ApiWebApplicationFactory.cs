using APITest.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace APITest.Tests.Infrastructure;

/// <summary>
/// Application factory for HTTP integration tests.
/// </summary>
public class ApiWebApplicationFactory(string databaseName) : WebApplicationFactory<Program>
{
    /// <summary>
    /// Reconfigures services to use an isolated in-memory database per test.
    /// </summary>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll(typeof(DbContextOptions<AppDbContext>));

            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase(databaseName));
        });
    }
}
