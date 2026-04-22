using Inventory.Core.Models;
using Inventory.Core.ViewModels;
using Inventory.WPF.Commands;
using System.Windows.Input;

namespace Inventory.WPF.ViewModels;

public class ProductViewModelWrapper : BaseViewModel
{
    public ProductViewModel CoreVM { get; }

    public ICommand SearchCommand { get; }
    public ICommand ClearCommand { get; }
    public ICommand AddNewCommand { get; }
    public ICommand EditSelectedCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand DeleteCommand { get; }

    public ProductViewModelWrapper(ProductViewModel coreVm)
    {
        CoreVM = coreVm;

        SearchCommand = new AsyncRelayCommand(CoreVM.LoadAsync);

        ClearCommand = new RelayCommand(() => CoreVM.SearchText = string.Empty);

        AddNewCommand = new RelayCommand(() => CoreVM.AddNew());

        EditSelectedCommand = new RelayCommand(
            () =>
            {
                if (CoreVM.List.SelectedItem is not Product selected)
                    return;
                CoreVM.EditingItem = new Product
                {
                    Id = selected.Id,
                    Name = selected.Name,
                    Price = selected.Price,
                    Qty = selected.Qty
                };
            },
            () => CoreVM.List.SelectedItem is not null);

        SaveCommand = new AsyncRelayCommand(
            async () => await CoreVM.SaveAsync(),
            () => CoreVM.EditingItem is not null);

        CancelCommand = new RelayCommand(
            () => CoreVM.CancelEdit(),
            () => CoreVM.EditingItem is not null);

        DeleteCommand = new AsyncRelayCommand(
            async () =>
            {
                if (CoreVM.List.SelectedItem is Product selected)
                    await CoreVM.DeleteAsync(selected);
            },
            () => CoreVM.List.SelectedItem is not null);

        _ = CoreVM.LoadAsync();
    }
}
