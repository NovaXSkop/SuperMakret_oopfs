using System.Collections.ObjectModel;
using System.Windows.Input;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using SupermarketWarehouse.Models;

namespace SupermarketWarehouse.ViewModels;

/// <summary>
/// ViewModel для головної сторінки Dashboard.
/// Надає статистику, список всіх партій та дані для кругової діаграми.
/// </summary>
public class DashboardViewModel : BaseViewModel
{
    private readonly WarehouseManager _manager;

    // ── Статистика ──
    private WarehouseStats _stats = new();
    public WarehouseStats Stats
    {
        get => _stats;
        set => SetProperty(ref _stats, value);
    }

    // ── Список партій для DataGrid ──
    private ObservableCollection<PerishableProduct> _products = new();
    public ObservableCollection<PerishableProduct> Products
    {
        get => _products;
        set => SetProperty(ref _products, value);
    }

    // ── Дані для кругової діаграми LiveCharts ──
    private ISeries[] _pieSeries = Array.Empty<ISeries>();
    public ISeries[] PieSeries
    {
        get => _pieSeries;
        private set => SetProperty(ref _pieSeries, value);
    }

    // ── Команди ──
    public ICommand RefreshCommand { get; }

    public DashboardViewModel(WarehouseManager manager)
    {
        _manager = manager;
        RefreshCommand = new RelayCommand(Refresh);
        Refresh();
    }

    /// <summary>
    /// Оновлює всі дані Dashboard: статистику, список партій і діаграму.
    /// Викликається при переключенні на вкладку Dashboard.
    /// </summary>
    public void Refresh()
    {
        Stats    = _manager.GetStatistics();
        Products = new ObservableCollection<PerishableProduct>(_manager.GetAllProducts());
        UpdatePieChart();
    }

    /// <summary>
    /// Формує серії даних для кругової діаграми розподілу по зонах.
    /// Нульові значення замінюються на 0.01, щоб діаграма не ламалась.
    /// </summary>
    private void UpdatePieChart()
    {
        Stats.ZoneDistribution.TryGetValue("Заморозка",      out int frozen);
        Stats.ZoneDistribution.TryGetValue("Охолоджена",     out int chilled);
        Stats.ZoneDistribution.TryGetValue("Контрольована",  out int controlled);

        PieSeries = new ISeries[]
        {
            new PieSeries<double>
            {
                Name   = "Заморозка",
                Values = new double[] { frozen > 0 ? frozen : 0.01 },
                Fill   = new SolidColorPaint(SKColor.Parse("#4A90D9")),
                Stroke = null,
                DataLabelsSize  = 14,
                DataLabelsPaint = new SolidColorPaint(SKColors.White)
            },
            new PieSeries<double>
            {
                Name   = "Охолоджена",
                Values = new double[] { chilled > 0 ? chilled : 0.01 },
                Fill   = new SolidColorPaint(SKColor.Parse("#00D4AA")),
                Stroke = null,
                DataLabelsSize  = 14,
                DataLabelsPaint = new SolidColorPaint(SKColors.White)
            },
            new PieSeries<double>
            {
                Name   = "Контрольована",
                Values = new double[] { controlled > 0 ? controlled : 0.01 },
                Fill   = new SolidColorPaint(SKColor.Parse("#FFB800")),
                Stroke = null,
                DataLabelsSize  = 14,
                DataLabelsPaint = new SolidColorPaint(SKColors.White)
            }
        };
    }
}
