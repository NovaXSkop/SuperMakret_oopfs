namespace SupermarketWarehouse.Models;

/// <summary>
/// Зона контрольованої температури — від +13°C до +24°C.
/// Призначена для овочів, фруктів, бакалії.
/// </summary>
public class ControlledZone : StorageZone
{
    public ControlledZone()
    {
        ZoneName           = "Контрольована";
        MinTemp            = 13;
        MaxTemp            = 24;
        NormalTemperature  = 18;
        CurrentTemperature = 18;
        IconSymbol         = "🌿";
    }

    /// <summary>
    /// Перевіряє відповідність товару: овочі, фрукти, бакалія,
    /// або задана температура у діапазоні +13...+24°C.
    /// </summary>
    public override bool ValidateProduct(PerishableProduct product) =>
        product.Category is "Овочі" or "Фрукти" or "Бакалія" ||
        (product.StorageTemperature >= 13 && product.StorageTemperature <= 24);
}
