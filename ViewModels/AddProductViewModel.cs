using System.Windows.Input;
using SupermarketWarehouse.Models;

namespace SupermarketWarehouse.ViewModels;

/// <summary>
/// ViewModel для форми додавання нового товару на склад.
/// Містить всі поля форми, валідацію та логіку збереження.
/// </summary>
public class AddProductViewModel : BaseViewModel
{
    private readonly WarehouseManager _manager;
    private readonly DashboardViewModel _dashboardVm;

    // ── Поля форми ──────────────────────────────────────────────
    private string _name = string.Empty;
    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    private string _batchNumber = string.Empty;
    public string BatchNumber
    {
        get => _batchNumber;
        set => SetProperty(ref _batchNumber, value);
    }

    private string _category = "М'ясо";
    public string Category
    {
        get => _category;
        set
        {
            SetProperty(ref _category, value);
            // Автоматично оновлюємо зону та температуру при зміні категорії
            AutoFillZoneAndTemp();
        }
    }

    private int _quantity = 1;
    public int Quantity
    {
        get => _quantity;
        set => SetProperty(ref _quantity, value);
    }

    private decimal _price;
    public decimal Price
    {
        get => _price;
        set => SetProperty(ref _price, value);
    }

    private DateTime _productionDate = DateTime.Today;
    public DateTime ProductionDate
    {
        get => _productionDate;
        set => SetProperty(ref _productionDate, value);
    }

    private DateTime _expiryDate = DateTime.Today.AddDays(30);
    public DateTime ExpiryDate
    {
        get => _expiryDate;
        set => SetProperty(ref _expiryDate, value);
    }

    private string _storageZone = "Охолоджена";
    public string StorageZone
    {
        get => _storageZone;
        set => SetProperty(ref _storageZone, value);
    }

    private double _storageTemperature = 2;
    public double StorageTemperature
    {
        get => _storageTemperature;
        set
        {
            SetProperty(ref _storageTemperature, value);
            OnPropertyChanged(nameof(TemperatureLabel));
        }
    }

    // Відображення значення слайдера температури
    public string TemperatureLabel =>
        $"{StorageTemperature:+0;-0;0}°C";

    // ── Повідомлення валідації ──────────────────────────────────
    private string _message = string.Empty;
    public string Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    private bool _isMessageVisible;
    public bool IsMessageVisible
    {
        get => _isMessageVisible;
        set => SetProperty(ref _isMessageVisible, value);
    }

    private bool _isError;
    public bool IsError
    {
        get => _isError;
        set => SetProperty(ref _isError, value);
    }

    // Список категорій для ComboBox
    public string[] Categories { get; } =
    {
        "М'ясо", "Молочне", "Заморожене", "Овочі", "Фрукти", "Риба", "Бакалія"
    };

    // ── Команди ──
    public ICommand AddCommand { get; }

    public AddProductViewModel(WarehouseManager manager, DashboardViewModel dashboardVm)
    {
        _manager     = manager;
        _dashboardVm = dashboardVm;
        AddCommand   = new RelayCommand(AddProduct, CanAdd);
        AutoFillZoneAndTemp();
    }

    /// <summary>
    /// Автоматично заповнює поля "Зона" та "Температура"
    /// залежно від обраної категорії товару.
    /// </summary>
    private void AutoFillZoneAndTemp()
    {
        switch (Category)
        {
            case "Заморожене":
                StorageZone        = "Заморозка";
                StorageTemperature = -20;
                break;
            case "М'ясо":
            case "Молочне":
            case "Риба":
                StorageZone        = "Охолоджена";
                StorageTemperature = 2;
                break;
            case "Овочі":
            case "Фрукти":
            case "Бакалія":
                StorageZone        = "Контрольована";
                StorageTemperature = 18;
                break;
        }
    }

    private bool CanAdd(object? _) =>
        !string.IsNullOrWhiteSpace(Name) &&
        !string.IsNullOrWhiteSpace(BatchNumber) &&
        Quantity > 0;

    /// <summary>
    /// Валідує форму і додає товар до складу через WarehouseManager.
    /// </summary>
    private void AddProduct(object? _)
    {
        // ── Валідація ──
        if (ExpiryDate.Date < DateTime.Today)
        {
            ShowMessage("❌ Термін придатності вже минув! Товар не може бути доданий.", isError: true);
            return;
        }
        if (ExpiryDate <= ProductionDate)
        {
            ShowMessage("❌ Термін придатності не може бути раніше дати виробництва!", isError: true);
            return;
        }

        // ── Формування об'єкту ──
        var product = new PerishableProduct
        {
            Name               = Name,
            BatchNumber        = BatchNumber,
            Category           = Category,
            Quantity           = Quantity,
            Price              = Price,
            ProductionDate     = ProductionDate,
            ExpiryDate         = ExpiryDate,
            StorageTemperature = StorageTemperature
        };

        // ── Збереження через менеджер ──
        bool added = _manager.AddBatch(product);

        if (added)
        {
            ShowMessage($"✅ Товар «{Name}» (партія {BatchNumber}) успішно додано до зони «{StorageZone}»!", isError: false);
            _dashboardVm.Refresh(); // Оновлюємо Dashboard
            ClearForm();
        }
        else
        {
            ShowMessage("❌ Не вдалося додати товар. Перевірте категорію або температурний режим.", isError: true);
        }
    }

    private void ShowMessage(string text, bool isError)
    {
        Message          = text;
        IsError          = isError;
        IsMessageVisible = true;
    }

    private void ClearForm()
    {
        Name           = string.Empty;
        BatchNumber    = string.Empty;
        Quantity       = 1;
        Price          = 0;
        ProductionDate = DateTime.Today;
        ExpiryDate     = DateTime.Today.AddDays(30);
    }
}
