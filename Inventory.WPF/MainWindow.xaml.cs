using Inventory.WPF.ViewModels;
using System.Windows;

namespace Inventory.WPF;

public partial class MainWindow : Window
{
    public MainWindow(
        DatabaseSwitcherViewModel switcherViewModel,
        ProductViewModelWrapper productWrapper,
        SupplierViewModelWrapper supplierWrapper)
    {
        InitializeComponent();

        DataContext = switcherViewModel;
        ProductViewInstance.DataContext = productWrapper;
        SupplierViewInstance.DataContext = supplierWrapper;
    }
}
