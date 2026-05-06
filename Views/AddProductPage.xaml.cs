using System.Windows.Controls;
using SupermarketWarehouse.ViewModels;

namespace SupermarketWarehouse.Views;

/// <summary>
/// Code-behind для AddProductPage.
/// Відповідно до принципу MVVM — тільки ініціалізація DataContext.
/// </summary>
public partial class AddProductPage : Page
{
    public AddProductPage(AddProductViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
