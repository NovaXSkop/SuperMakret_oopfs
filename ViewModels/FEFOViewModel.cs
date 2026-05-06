using System.Collections.ObjectModel;
using System.Windows.Input;
using SupermarketWarehouse.Models;

namespace SupermarketWarehouse.ViewModels;

/// <summary>
/// ViewModel для сторінки замовлень із FEFO-сортуванням.
/// FEFO = First Expired, First Out — спочатку відвантажувати товари,
/// які першими закінчаться за терміном придатності.
/// </summary>
public class FEFOViewModel : BaseViewModel
{
    private readonly WarehouseManager _manager;

    // ── Поля ──
    private int _minShelfLifeDays = 3;
    public int MinShelfLifeDays
    {
        get => _minShelfLifeDays;
        set => SetProperty(ref _minShelfLifeDays, value);
    }

    private ObservableCollection<FEFOItem> _sortedBatches = new();
    public ObservableCollection<FEFOItem> SortedBatches
    {
        get => _sortedBatches;
        set => SetProperty(ref _sortedBatches, value);
    }

    private string _statusText = "Натисніть «СФОРМУВАТИ ЗАМОВЛЕННЯ» для аналізу партій";
    public string StatusText
    {
        get => _statusText;
        set => SetProperty(ref _statusText, value);
    }

    // ── Команди ──
    public ICommand GenerateCommand { get; }

    public FEFOViewModel(WarehouseManager manager)
    {
        _manager        = manager;
        GenerateCommand = new RelayCommand(GenerateFEFO);
    }

    /// <summary>
    /// Формує список партій для відвантаження за принципом FEFO.
    /// Сортує за датою закінчення терміну (найраніші — першими).
    /// </summary>
    private void GenerateFEFO(object? _)
    {
        var items = _manager
            .GetFEFOList(MinShelfLifeDays)
            .Where(p => p.IsAvailableForShipment(MinShelfLifeDays))
            .Select((p, index) => new FEFOItem
            {
                Priority    = index + 1,
                Name        = p.Name,
                BatchNumber = p.BatchNumber,
                ExpiryDate  = p.ExpiryDate,
                DaysLeft    = p.DaysUntilExpiry(),
                Quantity    = p.Quantity,
                StorageZone = p.StorageZoneName,
                IsFirst     = index == 0  // Перша партія — пріоритетна
            })
            .ToList();

        SortedBatches = new ObservableCollection<FEFOItem>(items);

        StatusText = items.Count > 0
            ? $"✅ Відібрано {items.Count} партій для відвантаження за принципом FEFO"
            : $"⚠️ Немає партій з залишком ≥ {MinShelfLifeDays} днів для відвантаження";
    }
}

/// <summary>
/// DTO-клас рядка FEFO-таблиці для відображення в DataGrid.
/// </summary>
public class FEFOItem
{
    // Порядковий номер пріоритету відвантаження
    public int Priority { get; set; }

    public string Name { get; set; } = string.Empty;
    public string BatchNumber { get; set; } = string.Empty;

    // Дата закінчення терміну придатності
    public DateTime ExpiryDate { get; set; }

    // Залишок у днях
    public int DaysLeft { get; set; }

    // Кількість одиниць
    public int Quantity { get; set; }

    // Зона зберігання
    public string StorageZone { get; set; } = string.Empty;

    // Прапорець для виділення першого рядка (найпріоритетніша партія)
    public bool IsFirst { get; set; }

    // Відформатована дата для DataGrid
    public string ExpiryDateDisplay => ExpiryDate.ToString("dd.MM.yyyy");
}
