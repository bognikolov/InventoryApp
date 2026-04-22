using Inventory.Core.Models;
using Inventory.Core.ViewModels;
using Inventory.WPF.Commands;
using System.Windows.Input;

namespace Inventory.WPF.ViewModels;

public class SupplierViewModelWrapper : BaseViewModel
{
    public SupplierViewModel CoreVM { get; }

    public ICommand SearchCommand { get; }
    public ICommand ClearCommand { get; }
    public ICommand AddNewCommand { get; }
    public ICommand EditSelectedCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand DeleteCommand { get; }

    public SupplierViewModelWrapper(SupplierViewModel coreVm)
    {
        CoreVM = coreVm;

        SearchCommand = new AsyncRelayCommand(CoreVM.LoadAsync);

        ClearCommand = new RelayCommand(() => CoreVM.SearchText = string.Empty);

        AddNewCommand = new RelayCommand(() => CoreVM.AddNew());

        EditSelectedCommand = new RelayCommand(
            () =>
            {
                if (CoreVM.List.SelectedItem is not Supplier selected)
                    return;
                CoreVM.EditingItem = new Supplier
                {
                    Id = selected.Id,
                    Company = selected.Company,
                    Phone = selected.Phone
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
                if (CoreVM.List.SelectedItem is Supplier selected)
                    await CoreVM.DeleteAsync(selected);
            },
            () => CoreVM.List.SelectedItem is not null);

        _ = CoreVM.LoadAsync();
    }
}
