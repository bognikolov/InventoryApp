using Inventory.Core.ViewModels;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Inventory.WPF.Controls;

public partial class DynamicListControl : UserControl
{
    public static readonly DependencyProperty ListViewModelProperty =
        DependencyProperty.Register(
            nameof(ListViewModel),
            typeof(object),
            typeof(DynamicListControl),
            new PropertyMetadata(null, OnListViewModelChanged));

    public object? ListViewModel
    {
        get => GetValue(ListViewModelProperty);
        set => SetValue(ListViewModelProperty, value);
    }

    private static void OnListViewModelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not DynamicListControl control) return;

        if (e.OldValue is INotifyPropertyChanged oldVm)
            oldVm.PropertyChanged -= control.OnViewModelPropertyChanged;

        if (e.NewValue is null)
        {
            control.MainDataGrid.ItemsSource = null;
            control.MainDataGrid.Columns.Clear();
            return;
        }

        if (e.NewValue is INotifyPropertyChanged newVm)
            newVm.PropertyChanged += control.OnViewModelPropertyChanged;

        control.ApplyItemsSource(e.NewValue);

        control.MainDataGrid.SetBinding(DataGrid.SelectedItemProperty, new Binding(nameof(DynamicListViewModel<object>.SelectedItem))
        {
            Source = e.NewValue,
            Mode = BindingMode.TwoWay
        });
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(DynamicListViewModel<object>.Items))
            ApplyItemsSource(sender!);
    }

    private void ApplyItemsSource(object vm)
    {
        var itemsProp = vm.GetType().GetProperty(nameof(DynamicListViewModel<object>.Items));
        MainDataGrid.ItemsSource = itemsProp?.GetValue(vm) as System.Collections.IEnumerable;
    }

    public DynamicListControl()
    {
        InitializeComponent();
    }

    private void OnAutoGeneratingColumn(object? sender, DataGridAutoGeneratingColumnEventArgs e)
    {
        if (ListViewModel is null) return;

        var columnsProp = ListViewModel.GetType().GetProperty(nameof(DynamicListViewModel<object>.Columns));
        if (columnsProp?.GetValue(ListViewModel) is not IEnumerable<ColumnDescriptor> columns) return;

        var descriptor = columns.FirstOrDefault(c => c.PropertyName == e.PropertyName);

        if (descriptor is null || !descriptor.IsVisible)
        {
            e.Cancel = true;
            return;
        }

        e.Column.Header = descriptor.Header;

        if (e.PropertyType == typeof(decimal) || e.PropertyType == typeof(decimal?))
        {
            if (e.Column is DataGridTextColumn textCol)
            {
                var binding = new Binding(e.PropertyName) { StringFormat = "F2" };
                textCol.Binding = binding;
            }
        }
    }
}