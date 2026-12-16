using Microsoft.EntityFrameworkCore;

namespace AutoLog.Data;

/// <summary>
/// Jednostavna fabrika: svaka Blazor operacija dobija svoj kratkotrajni AppDbContext.
/// Opcije (SQLite konekcija) su singleton, pa je fabrika bezbedna kao singleton.
/// </summary>
public sealed class AppDbContextFactory : IDbContextFactory<AppDbContext>
{
    private readonly DbContextOptions<AppDbContext> _options;

    public AppDbContextFactory(DbContextOptions<AppDbContext> options)
    {
        _options = options;
    }

    public AppDbContext CreateDbContext() => new AppDbContext(_options);
}
