using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SupermarketWarehouse.Models;

/// <summary>
/// Абстрактний клас температурної зони зберігання продуктів.
/// Демонструє принцип абстракції та інкапсуляції ООП.
/// Реалізує INotifyPropertyChanged для оновлення UI при зміні температури (HACCP).
/// </summary>
public abstract class StorageZone : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    // ── Поля зберігання для властивостей зі сповіщенням ──
    private double _currentTemperature;
    private string _statusText = "Норма";
    private string _statusColor = "#00D4AA";

    // Назва зони
    public string ZoneName { get; set; } = string.Empty;

    // Мінімальна допустима температура
    public double MinTemp { get; set; }

    // Максимальна допустима температура
    public double MaxTemp { get; set; }

    // Нормальна робоча температура (базова для симуляцій)
    public double NormalTemperature { get; set; }

    // Текстова іконка для UI
    public string IconSymbol { get; set; } = "🌡️";

    /// <summary>Поточна температура в зоні (з оновленням UI).</summary>
    public double CurrentTemperature
    {
        get => _currentTemperature;
        set
        {
            _currentTemperature = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CurrentTemperatureDisplay));
        }
    }

    /// <summary>Відформатоване значення температури для відображення в UI.</summary>
    public string CurrentTemperatureDisplay =>
        $"{CurrentTemperature:+0.0;-0.0;0.0}°C";

    /// <summary>Текстовий статус зони (Норма / Попередження / Критично).</summary>
    public string StatusText
    {
        get => _statusText;
        set { _statusText = value; OnPropertyChanged(); }
    }

    /// <summary>HEX-колір статусу зони.</summary>
    public string StatusColor
    {
        get => _statusColor;
        set { _statusColor = value; OnPropertyChanged(); }
    }

    // Колекція товарів у зоні (ObservableCollection для автооновлення UI)
    public ObservableCollection<PerishableProduct> Products { get; set; } = new();

    // ──────────────────────────────────────────────────
    // Абстрактні та віртуальні методи
    // ──────────────────────────────────────────────────

    /// <summary>
    /// Абстрактний метод — кожна зона перевіряє відповідність товару
    /// своїм температурним умовам. Демонструє поліморфізм.
    /// </summary>
    public abstract bool ValidateProduct(PerishableProduct product);

    /// <summary>
    /// Додає товар до зони після валідації.
    /// Повертає true якщо товар успішно доданий.
    /// </summary>
    public bool AddProduct(PerishableProduct product)
    {
        if (!ValidateProduct(product)) return false;
        product.StorageZoneName = ZoneName;
        Products.Add(product);
        return true;
    }

    /// <summary>
    /// Повертає список товарів, термін яких закінчується
    /// через вказану кількість днів.
    /// </summary>
    public List<PerishableProduct> GetExpiringProducts(int days) =>
        Products.Where(p => p.DaysUntilExpiry() <= days && !p.IsExpired()).ToList();

    /// <summary>
    /// Оновлює статус зони залежно від поточної температури.
    /// Використовується після симуляції відхилення (HACCP).
    /// </summary>
    public void UpdateStatus()
    {
        // Допустимий діапазон ± 2°C від нормативного
        if (CurrentTemperature < MinTemp - 2 || CurrentTemperature > MaxTemp + 2)
        {
            StatusText = "Критично";
            StatusColor = "#FF4444";
        }
        else if (CurrentTemperature < MinTemp || CurrentTemperature > MaxTemp)
        {
            StatusText = "Попередження";
            StatusColor = "#FFB800";
        }
        else
        {
            StatusText = "Норма";
            StatusColor = "#00D4AA";
        }
    }

    protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
