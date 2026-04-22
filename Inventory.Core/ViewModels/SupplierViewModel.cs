using Inventory.Core.Data;
using Inventory.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Core.ViewModels;

public class SupplierViewModel : BaseViewModel
{
    private readonly DatabaseSettings _settings;
    private string _searchText = string.Empty;
    private Supplier? _editingItem;

    public DynamicListViewModel<Supplier> List { get; } = new(["Company", "Phone"]);

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public Supplier? EditingItem
    {
        get => _editingItem;
        set => SetProperty(ref _editingItem, value);
    }

    public SupplierViewModel(DatabaseSettings settings)
    {
        _settings = settings;
    }

    public async Task LoadAsync()
    {
        using var context = InventoryDbContextFactory.CreateContext(_settings);
        var query = context.Suppliers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchText))
            query = query.Where(s => EF.Functions.Like(s.Company, $"%{SearchText}%"));

        List.LoadItems(await query.ToListAsync());
    }

    public void AddNew()
    {
        EditingItem = new Supplier();
    }

    public void CancelEdit()
    {
        EditingItem = null;
    }

    public async Task SaveAsync()
    {
        if (EditingItem is null)
            return;

        using var context = InventoryDbContextFactory.CreateContext(_settings);

        if (EditingItem.Id == 0)
            context.Suppliers.Add(EditingItem);
        else
            context.Suppliers.Update(EditingItem);

        await context.SaveChangesAsync();
        EditingItem = null;
        await LoadAsync();
    }

    public async Task DeleteAsync(Supplier supplier)
    {
        using var context = InventoryDbContextFactory.CreateContext(_settings);
        context.Suppliers.Remove(supplier);
        await context.SaveChangesAsync();
        await LoadAsync();
    }
}
