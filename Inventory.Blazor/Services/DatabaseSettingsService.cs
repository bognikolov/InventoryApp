using Inventory.Core.Data;

namespace Inventory.Blazor.Services;

public class DatabaseSettingsService
{
    public DatabaseSettings Settings { get; } = new();

    public event Action? OnChanged;

    public void NotifyChanged() => OnChanged?.Invoke();
}
