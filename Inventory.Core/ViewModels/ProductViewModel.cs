using Inventory.Core.Data;
using Inventory.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Core.ViewModels;

public class ProductViewModel : BaseViewModel
{
    private readonly DatabaseSettings _settings;
    private string _searchText = string.Empty;
    private Product? _editingItem;

    public DynamicListViewModel<Product> List { get; } = new(["Name", "Price", "Qty"]);

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public Product? EditingItem
    {
        get => _editingItem;
        set => SetProperty(ref _editingItem, value);
    }

    public ProductViewModel(DatabaseSettings settings)
    {
        _settings = settings;
    }

    public async Task LoadAsync()
    {
        using var context = InventoryDbContextFactory.CreateContext(_settings);
        var query = context.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchText))
            query = query.Where(p => EF.Functions.Like(p.Name, $"%{SearchText}%"));

        List.LoadItems(await query.ToListAsync());
    }

    public void AddNew()
    {
        EditingItem = new Product();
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
            context.Products.Add(EditingItem);
        else
            context.Products.Update(EditingItem);

        await context.SaveChangesAsync();
        EditingItem = null;
        await LoadAsync();
    }

    public async Task DeleteAsync(Product product)
    {
        using var context = InventoryDbContextFactory.CreateContext(_settings);
        context.Products.Remove(product);
        await context.SaveChangesAsync();
        await LoadAsync();
    }
}
