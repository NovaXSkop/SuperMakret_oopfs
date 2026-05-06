namespace SupermarketWarehouse.Models;

/// <summary>
/// Абстрактний базовий клас для всіх товарів на складі.
/// Демонструє принцип абстракції ООП.
/// </summary>
public abstract class Product
{
    // Унікальний ідентифікатор товару
    public Guid Id { get; set; } = Guid.NewGuid();

    // Назва товару
    public string Name { get; set; } = string.Empty;

    // Ціна за одиницю в гривнях
    public decimal Price { get; set; }

    // Кількість одиниць у партії
    public int Quantity { get; set; }

    // Категорія товару (М'ясо, Молочне, Заморожене тощо)
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Абстрактний метод — кожна підкатегорія товарів
    /// повертає специфічну інформацію про умови зберігання.
    /// Демонструє поліморфізм ООП.
    /// </summary>
    public abstract string GetStorageInfo();

    public override string ToString() => $"{Name} [{Category}] — {Quantity} шт. × {Price:C}";
}
