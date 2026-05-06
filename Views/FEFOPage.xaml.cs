using System.Windows.Controls;
using SupermarketWarehouse.ViewModels;

namespace SupermarketWarehouse.Views;

/// <summary>
/// Code-behind для FEFOPage.
/// Відповідно до принципу MVVM — тільки ініціалізація DataContext.
/// </summary>
public partial class FEFOPage : Page
{
    public FEFOPage(FEFOViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
