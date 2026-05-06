namespace SupermarketWarehouse.Models;

/// <summary>
/// DTO-клас зі зведеною статистикою по всьому складу.
/// Використовується для відображення карток на Dashboard.
/// </summary>
public class WarehouseStats
{
    // Загальна кількість партій на складі
    public int TotalBatches { get; set; }

    // Кількість партій з терміном придатності < 7 днів
    public int ExpiringCount { get; set; }

    // Кількість прострочених партій
    public int ExpiredCount { get; set; }

    // Кількість активних зон (з товарами)
    public int ActiveZones { get; set; }

    // Розподіл товарів по зонах: ключ = назва зони, значення = кількість партій
    public Dictionary<string, int> ZoneDistribution { get; set; } = new();
}
