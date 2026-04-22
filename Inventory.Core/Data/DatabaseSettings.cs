using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Inventory.Core.Data;

public class DatabaseSettings : INotifyPropertyChanged
{
    private DatabaseProvider _provider = DatabaseProvider.SQLite;
    private string _sqliteConnectionString = $"Data Source={Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "InventoryApp", "inventory.db")}";

    public string SqlServerConnectionString { get; } = "Server=(localdb)\\mssqllocaldb;Database=InventoryDb;Trusted_Connection=True;";

    public DatabaseProvider Provider
    {
        get => _provider;
        set
        {
            if (_provider == value) return;
            _provider = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ActiveConnectionString));
        }
    }

    public string SqliteConnectionString
    {
        get => _sqliteConnectionString;
        set
        {
            if (_sqliteConnectionString == value) return;
            _sqliteConnectionString = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ActiveConnectionString));
        }
    }

    public string ActiveConnectionString => Provider switch
    {
        DatabaseProvider.SqlServer => SqlServerConnectionString,
        _ => SqliteConnectionString
    };

    public void EnsureStorageDirectory()
    {
        if (Provider != DatabaseProvider.SQLite) return;
        var path = Path.GetDirectoryName(
            _sqliteConnectionString.Replace("Data Source=", "", StringComparison.OrdinalIgnoreCase).Trim());
        if (!string.IsNullOrWhiteSpace(path))
            Directory.CreateDirectory(path);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
