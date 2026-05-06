namespace SupermarketWarehouse.Models;

/// <summary>
/// Центральний менеджер складу — фасад для роботи з усіма зонами.
/// Реалізує бізнес-логіку: додавання партій, FEFO-сортування,
/// отримання сповіщень та статистики.
/// </summary>
public class WarehouseManager
{
    // Список усіх температурних зон складу
    public List<StorageZone> Zones { get; private set; }

    public WarehouseManager()
    {
        // Ініціалізація трьох стандартних зон продовольчого складу
        Zones = new List<StorageZone>
        {
            new FrozenZone(),
            new ChilledZone(),
            new ControlledZone()
        };
    }

    /// <summary>
    /// Автоматично визначає зону зберігання за категорією товару
    /// і додає партію до відповідної зони.
    /// </summary>
    public bool AddBatch(PerishableProduct product)
    {
        // Вибір зони за категорією продукту
        StorageZone? targetZone = product.Category switch
        {
            "Заморожене"            => Zones.OfType<FrozenZone>().FirstOrDefault(),
            "М'ясо" or "Молочне"
                or "Риба"           => Zones.OfType<ChilledZone>().FirstOrDefault(),
            "Овочі" or "Фрукти"
                or "Бакалія"        => Zones.OfType<ControlledZone>().FirstOrDefault(),
            // Якщо категорія невідома — шукаємо зону за діапазоном температури
            _                       => Zones.FirstOrDefault(z => z.ValidateProduct(product))
        };

        if (targetZone == null) return false;
        return targetZone.AddProduct(product);
    }

    /// <summary>
    /// Повертає список партій, відсортованих за принципом FEFO
    /// (First Expired — First Out): спочатку ті, що закінчуються раніше.
    /// </summary>
    /// <param name="minShelfLifeDays">Мінімальний залишок терміну для відвантаження.</param>
    public List<PerishableProduct> GetFEFOList(int minShelfLifeDays = 0) =>
        Zones
            .SelectMany(z => z.Products)
            .Where(p => p.IsAvailableForShipment(minShelfLifeDays))
            .OrderBy(p => p.ExpiryDate)
            .ToList();

    /// <summary>
    /// Повертає список товарів з попередженням:
    /// термін придатності закінчується менш ніж через 7 днів.
    /// </summary>
    public List<PerishableProduct> GetExpiryAlerts() =>
        Zones
            .SelectMany(z => z.Products)
            .Where(p => p.DaysUntilExpiry() < 7 && !p.IsExpired())
            .OrderBy(p => p.ExpiryDate)
            .ToList();

    /// <summary>Повертає всі партії з усіх зон.</summary>
    public List<PerishableProduct> GetAllProducts() =>
        Zones.SelectMany(z => z.Products).ToList();

    /// <summary>
    /// Збирає зведену статистику по складу для відображення на Dashboard.
    /// </summary>
    public WarehouseStats GetStatistics()
    {
        var all = GetAllProducts();

        var stats = new WarehouseStats
        {
            TotalBatches   = all.Count,
            ExpiringCount  = all.Count(p => p.DaysUntilExpiry() < 7 && !p.IsExpired()),
            ExpiredCount   = all.Count(p => p.IsExpired()),
            ActiveZones    = Zones.Count(z => z.Products.Count > 0)
        };

        foreach (var zone in Zones)
            stats.ZoneDistribution[zone.ZoneName] = zone.Products.Count;

        return stats;
    }
}
