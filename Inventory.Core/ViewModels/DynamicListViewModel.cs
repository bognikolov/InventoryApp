using System.Reflection;

namespace Inventory.Core.ViewModels;

public class ColumnDescriptor
{
    public string PropertyName { get; set; } = string.Empty;
    public string Header { get; set; } = string.Empty;
    public bool IsVisible { get; set; } = true;
}

public class DynamicListViewModel<T> : BaseViewModel
{
    private List<T> _items = new();
    private T? _selectedItem;
    private List<ColumnDescriptor> _columns = new();

    public List<T> Items
    {
        get => _items;
        set => SetProperty(ref _items, value);
    }

    public T? SelectedItem
    {
        get => _selectedItem;
        set => SetProperty(ref _selectedItem, value);
    }

    public List<ColumnDescriptor> Columns
    {
        get => _columns;
        set => SetProperty(ref _columns, value);
    }

    public DynamicListViewModel()
    {
        BuildColumns();
    }

    public DynamicListViewModel(IEnumerable<string> visiblePropertyNames)
    {
        BuildColumns(visiblePropertyNames.ToHashSet());
    }

    private void BuildColumns(HashSet<string>? visibleNames = null)
    {
        var cols = typeof(T)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(p => new ColumnDescriptor
            {
                PropertyName = p.Name,
                Header = p.Name,
                IsVisible = visibleNames is null || visibleNames.Contains(p.Name)
            })
            .ToList();

        Columns = cols;
    }

    public void SetVisibleColumns(IEnumerable<string> propertyNames)
    {
        var names = propertyNames.ToHashSet();
        foreach (var col in Columns)
            col.IsVisible = names.Contains(col.PropertyName);

        OnPropertyChanged(nameof(Columns));
    }

    public void LoadItems(IEnumerable<T> items)
    {
        Items = items.ToList();
        SelectedItem = default;
    }

    public void ClearSelection()
    {
        SelectedItem = default;
    }

    public void Clear()
    {
        Items = new List<T>();
        SelectedItem = default;
    }

    public object? GetPropertyValue(T item, string propertyName)
    {
        return typeof(T).GetProperty(propertyName)?.GetValue(item);
    }
}
