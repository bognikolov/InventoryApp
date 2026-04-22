using Microsoft.EntityFrameworkCore;

namespace Inventory.Core.Data;

public enum DatabaseProvider
{
    SQLite,
    SqlServer
}

public static class InventoryDbContextFactory
{
    public static InventoryDbContext CreateContext(DatabaseSettings settings)
    {
        var builder = new DbContextOptionsBuilder<InventoryDbContext>();
        ApplyProvider(builder, settings.Provider, settings.ActiveConnectionString);
        return new InventoryDbContext(builder.Options);
    }

    public static void ApplyProvider(
        DbContextOptionsBuilder options,
        DatabaseProvider provider,
        string connectionString)
    {
        switch (provider)
        {
            case DatabaseProvider.SqlServer:
                options.UseSqlServer(connectionString);
                break;
            default:
                options.UseSqlite(connectionString);
                break;
        }
    }
}
