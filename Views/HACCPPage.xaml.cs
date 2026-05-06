using System.Windows.Controls;
using SupermarketWarehouse.ViewModels;

namespace SupermarketWarehouse.Views;

/// <summary>
/// Code-behind для HACCPPage.
/// Відповідно до принципу MVVM — тільки ініціалізація DataContext.
/// </summary>
public partial class HACCPPage : Page
{
    public HACCPPage(HACCPViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
