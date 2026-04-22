using Inventory.Core.Data;
using Inventory.Core.ViewModels;
using Inventory.WPF.Commands;
using System.Windows;
using System.Windows.Input;

namespace Inventory.WPF.ViewModels;

public class DatabaseSwitcherViewModel : BaseViewModel
{
    private readonly DatabaseSettings _settings;
    private readonly ProductViewModel _productVm;
    private readonly SupplierViewModel _supplierVm;
    private DatabaseProvider _pendingProvider;

    public DatabaseSettings Settings => _settings;

    public bool IsSQLite
    {
        get => _pendingProvider == DatabaseProvider.SQLite;
        set
        {
            if (!value) return;
            _pendingProvider = DatabaseProvider.SQLite;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsSqlServer));
            Application.Current.Dispatcher.InvokeAsync(CommandManager.InvalidateRequerySuggested);
        }
    }

    public bool IsSqlServer
    {
        get => _pendingProvider == DatabaseProvider.SqlServer;
        set
        {
            if (!value) return;
            _pendingProvider = DatabaseProvider.SqlServer;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsSQLite));
            Application.Current.Dispatcher.InvokeAsync(CommandManager.InvalidateRequerySuggested);
        }
    }

    public ICommand ApplyCommand { get; }

    public DatabaseSwitcherViewModel(
        DatabaseSettings settings,
        ProductViewModel productVm,
        SupplierViewModel supplierVm)
    {
        _settings = settings;
        _productVm = productVm;
        _supplierVm = supplierVm;
        _pendingProvider = settings.Provider;

        ApplyCommand = new AsyncRelayCommand(
            async () =>
            {
                _settings.Provider = _pendingProvider;
                App.EnsureDatabase(_settings);
                await _productVm.LoadAsync();
                await _supplierVm.LoadAsync();
            },
            () => _pendingProvider != _settings.Provider);
    }
}