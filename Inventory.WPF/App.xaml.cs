using Inventory.Core.Data;
using Inventory.Core.ViewModels;
using Inventory.WPF.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using System.Windows;

namespace Inventory.WPF;

public partial class App : Application
{
    private ServiceProvider _serviceProvider = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var culture = CultureInfo.GetCultureInfo("de-DE");
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;

        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();

        EnsureDatabase(_serviceProvider.GetRequiredService<DatabaseSettings>());

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<DatabaseSettings>();
        services.AddSingleton<ProductViewModel>();
        services.AddSingleton<SupplierViewModel>();
        services.AddSingleton<ProductViewModelWrapper>();
        services.AddSingleton<SupplierViewModelWrapper>();
        services.AddSingleton<DatabaseSwitcherViewModel>();
        services.AddTransient<MainWindow>();
    }

    public static void EnsureDatabase(DatabaseSettings settings)
    {
        settings.EnsureStorageDirectory();
        using var context = InventoryDbContextFactory.CreateContext(settings);
        context.Database.EnsureCreated();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider.Dispose();
        base.OnExit(e);
    }
}
