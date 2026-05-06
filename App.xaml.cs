using System.Windows;
using SupermarketWarehouse.Models;

namespace SupermarketWarehouse;

/// <summary>
/// Точка входу застосунку.
/// Ініціалізує WarehouseManager і завантажує тестові дані.
/// </summary>
public partial class App : Application
{
    // Глобальний екземпляр менеджера складу — доступний всім вікнам
    public WarehouseManager WarehouseManager { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        WarehouseManager = new WarehouseManager();
        LoadTestData();
    }

    /// <summary>
    /// Завантажує 8 тестових партій для демонстрації:
    /// 2 прострочені, 2 що закінчуються, 4 нормальні (різні зони).
    /// </summary>
    private void LoadTestData()
    {
        var batches = new PerishableProduct[]
        {
            // ── 2 ПРОСТРОЧЕНІ ТОВАРИ ─────────────────────────────────
            new()
            {
                Name           = "Молоко «Добряна» 2.5%",
                BatchNumber    = "ML-2024-001",
                Category       = "Молочне",
                Quantity       = 120,
                Price          = 38.50m,
                ProductionDate = DateTime.Now.AddDays(-15),
                ExpiryDate     = DateTime.Now.AddDays(-3),   // прострочено 3 дні тому
                StorageTemperature = 2
            },
            new()
            {
                Name           = "Куряча грудка охолоджена",
                BatchNumber    = "MT-2024-045",
                Category       = "М'ясо",
                Quantity       = 85,
                Price          = 189.90m,
                ProductionDate = DateTime.Now.AddDays(-8),
                ExpiryDate     = DateTime.Now.AddDays(-1),   // прострочено вчора
                StorageTemperature = 2
            },

            // ── 2 ТОВАРИ ЩО ЗАКІНЧУЮТЬСЯ (< 7 ДНІВ) ─────────────────
            new()
            {
                Name           = "Йогурт «Активія» полуничний",
                BatchNumber    = "YG-2024-112",
                Category       = "Молочне",
                Quantity       = 200,
                Price          = 28.75m,
                ProductionDate = DateTime.Now.AddDays(-10),
                ExpiryDate     = DateTime.Now.AddDays(4),    // залишилось 4 дні
                StorageTemperature = 2
            },
            new()
            {
                Name           = "Горбуша охолоджена пластована",
                BatchNumber    = "RB-2024-078",
                Category       = "Риба",
                Quantity       = 45,
                Price          = 285.00m,
                ProductionDate = DateTime.Now.AddDays(-5),
                ExpiryDate     = DateTime.Now.AddDays(2),    // залишилось 2 дні
                StorageTemperature = 2
            },

            // ── 4 НОРМАЛЬНІ ТОВАРИ (РІЗНІ ЗОНИ) ──────────────────────
            new()
            {
                Name           = "Піца «Маргарита» заморожена",
                BatchNumber    = "FZ-2024-201",
                Category       = "Заморожене",
                Quantity       = 60,
                Price          = 125.00m,
                ProductionDate = DateTime.Now.AddDays(-30),
                ExpiryDate     = DateTime.Now.AddDays(270),  // норма — 270 днів
                StorageTemperature = -20
            },
            new()
            {
                Name           = "Морозиво «Рудь» Пломбір",
                BatchNumber    = "IC-2024-305",
                Category       = "Заморожене",
                Quantity       = 150,
                Price          = 45.50m,
                ProductionDate = DateTime.Now.AddDays(-20),
                ExpiryDate     = DateTime.Now.AddDays(180),  // норма — 180 днів
                StorageTemperature = -18
            },
            new()
            {
                Name           = "Яблука Голден (Польща)",
                BatchNumber    = "VG-2024-089",
                Category       = "Овочі",
                Quantity       = 500,
                Price          = 35.00m,
                ProductionDate = DateTime.Now.AddDays(-3),
                ExpiryDate     = DateTime.Now.AddDays(21),   // норма — 21 день
                StorageTemperature = 18
            },
            new()
            {
                Name           = "Макарони «Чумак» Пенне 500г",
                BatchNumber    = "BK-2024-456",
                Category       = "Бакалія",
                Quantity       = 300,
                Price          = 49.90m,
                ProductionDate = DateTime.Now.AddDays(-60),
                ExpiryDate     = DateTime.Now.AddDays(300),  // норма — 300 днів
                StorageTemperature = 20
            }
        };

        // Додаємо всі тестові партії до складу через WarehouseManager
        foreach (var batch in batches)
            WarehouseManager.AddBatch(batch);
    }
}
