namespace SupermarketWarehouse.Models;

/// <summary>
/// Швидкопсувний продовольчий товар із терміном придатності.
/// Успадковується від Product — демонструє принцип успадкування ООП.
/// </summary>
public class PerishableProduct : Product
{
    // Дата виробництва
    public DateTime ProductionDate { get; set; }

    // Термін придатності
    public DateTime ExpiryDate { get; set; }

    // Номер партії (GS1)
    public string BatchNumber { get; set; } = string.Empty;

    // Температура зберігання в градусах Цельсія
    public double StorageTemperature { get; set; }

    // Назва зони зберігання (заповнюється автоматично при додаванні)
    public string StorageZoneName { get; set; } = string.Empty;

    // ──────────────────────────────────────────────────
    // Обчислювані властивості для прив'язки до UI (WPF Binding)
    // ──────────────────────────────────────────────────

    /// <summary>Перевіряє чи товар прострочений.</summary>
    public bool IsExpired() => DateTime.Now > ExpiryDate;

    /// <summary>Повертає кількість днів до кінця терміну придатності.</summary>
    public int DaysUntilExpiry() => (ExpiryDate - DateTime.Now).Days;

    /// <summary>
    /// Перевіряє чи товар можна відвантажити з урахуванням мінімального
    /// залишку терміну придатності (принцип FEFO).
    /// </summary>
    public bool IsAvailableForShipment(int minDays) =>
        !IsExpired() && DaysUntilExpiry() >= minDays;

    /// <summary>Текстовий статус товару для відображення в UI.</summary>
    public string GetStatus()
    {
        if (IsExpired()) return "Прострочено";
        if (DaysUntilExpiry() < 7) return "Закінчується";
        return "Норма";
    }

    /// <summary>HEX-колір статусу для підсвічування рядка в таблиці.</summary>
    public string GetStatusColor()
    {
        if (IsExpired()) return "#FF4444";
        if (DaysUntilExpiry() < 7) return "#FFB800";
        return "#00D4AA";
    }

    // Обчислювані властивості — зручні аліаси для прив'язки через {Binding}
    public string Status => GetStatus();
    public int DaysLeft => DaysUntilExpiry();
    public bool Expired => IsExpired();

    /// <summary>
    /// Перевизначення абстрактного методу базового класу.
    /// Повертає інформацію про умови зберігання цього товару.
    /// </summary>
    public override string GetStorageInfo() =>
        $"Зона: {StorageZoneName} | Температура: {StorageTemperature:+0;-0;0}°C | " +
        $"Придатний до: {ExpiryDate:dd.MM.yyyy}";
}
