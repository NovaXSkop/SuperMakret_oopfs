using System.Windows;
using System.Windows.Controls;
using SupermarketWarehouse.Models;
using SupermarketWarehouse.ViewModels;
using SupermarketWarehouse.Views;

namespace SupermarketWarehouse;

/// <summary>
/// Головне вікно застосунку.
/// Відповідає за навігацію між сторінками та зберігання ViewModel'ів.
/// Мінімальний code-behind — вся логіка у ViewModel'ах (принцип MVVM).
/// </summary>
public partial class MainWindow : Window
{
    // ViewModel'и для кожної сторінки (один екземпляр на весь час роботи)
    private readonly DashboardViewModel  _dashboardVm;
    private readonly AddProductViewModel _addProductVm;
    private readonly FEFOViewModel       _fefoVm;
    private readonly HACCPViewModel      _haccpVm;

    public MainWindow()
    {
        InitializeComponent();

        // Отримуємо глобальний WarehouseManager з App
        var manager = ((App)Application.Current).WarehouseManager;

        // Ініціалізуємо всі ViewModel'и
        _dashboardVm  = new DashboardViewModel(manager);
        _addProductVm = new AddProductViewModel(manager, _dashboardVm);
        _fefoVm       = new FEFOViewModel(manager);
        _haccpVm      = new HACCPViewModel(manager);

        // При старті показуємо Dashboard
        MainFrame.Navigate(new DashboardPage(_dashboardVm));
    }

    // ── Обробники навігації ──────────────────────────────────────────

    private void BtnDashboard_Click(object sender, RoutedEventArgs e)
    {
        SetActiveNav(BtnDashboard);
        _dashboardVm.Refresh();  // Оновлюємо дані перед показом
        MainFrame.Navigate(new DashboardPage(_dashboardVm));
    }

    private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
    {
        SetActiveNav(BtnAddProduct);
        MainFrame.Navigate(new AddProductPage(_addProductVm));
    }

    private void BtnFEFO_Click(object sender, RoutedEventArgs e)
    {
        SetActiveNav(BtnFEFO);
        MainFrame.Navigate(new FEFOPage(_fefoVm));
    }

    private void BtnHACCP_Click(object sender, RoutedEventArgs e)
    {
        SetActiveNav(BtnHACCP);
        MainFrame.Navigate(new HACCPPage(_haccpVm));
    }

    /// <summary>
    /// Скидає всі кнопки до неактивного стилю,
    /// потім встановлює активний стиль для вибраної.
    /// </summary>
    private void SetActiveNav(Button active)
    {
        var inactive = FindResource("NavButtonStyle")       as Style;
        var selected = FindResource("NavButtonActiveStyle") as Style;

        BtnDashboard.Style  = inactive;
        BtnAddProduct.Style = inactive;
        BtnFEFO.Style       = inactive;
        BtnHACCP.Style      = inactive;

        active.Style = selected;
    }
}
