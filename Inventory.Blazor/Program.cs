using Inventory.Blazor.Components;
using Inventory.Blazor.Services;
using Inventory.Core.Data;
using Inventory.Core.ViewModels;
using System.Globalization;

var culture = CultureInfo.GetCultureInfo("de-DE");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<DatabaseSettingsService>();
builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<DatabaseSettingsService>().Settings);

builder.Services.AddScoped<ProductViewModel>();
builder.Services.AddScoped<SupplierViewModel>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var settings = scope.ServiceProvider.GetRequiredService<DatabaseSettings>();
    settings.EnsureStorageDirectory();
    using var context = InventoryDbContextFactory.CreateContext(settings);
    context.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
