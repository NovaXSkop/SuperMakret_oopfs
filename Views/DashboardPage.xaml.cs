using System.Windows.Controls;
using SupermarketWarehouse.ViewModels;

namespace SupermarketWarehouse.Views;

/// <summary>
/// Code-behind для DashboardPage.
/// Відповідно до принципу MVVM — тільки ініціалізація DataContext.
/// </summary>
public partial class DashboardPage : Page
{
    public DashboardPage(DashboardViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
