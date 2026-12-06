using Microsoft.EntityFrameworkCore;
using Portchain.BerthManagement.Platform.u20241f027.PortCalls.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using Portchain.BerthManagement.Platform.u20241f027.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using Portchain.BerthManagement.Platform.u20241f027.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using Portchain.BerthManagement.Platform.u20241f027.Terminals.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

namespace Portchain.BerthManagement.Platform.u20241f027.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>
/// Main Entity Framework Core database context for the Portchain Berth Management Platform.
/// </summary>
/// <remarks>César Alejandro Alca Morán</remarks>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        builder.AddInterceptors(new AuditableEntityInterceptor());
        base.OnConfiguring(builder);
    }

    /// <summary>Configures bounded context mappings via Fluent API and applies snake_case naming.</summary>
    /// <param name="builder">EF Core model builder.</param>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyTerminalsConfiguration();
        builder.ApplyPortCallsConfiguration();
        builder.UseSnakeCaseNamingConvention();
    }
}
