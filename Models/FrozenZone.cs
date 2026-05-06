namespace SupermarketWarehouse.Models;

/// <summary>
/// Морозильна зона — зберігання при температурі від −25°C до −18°C.
/// Підходить для заморожених продуктів, морозива, риби глибокої заморозки.
/// </summary>
public class FrozenZone : StorageZone
{
    public FrozenZone()
    {
        ZoneName           = "Заморозка";
        MinTemp            = -25;
        MaxTemp            = -18;
        NormalTemperature  = -20;
        CurrentTemperature = -20;
        IconSymbol         = "❄️";
    }

    /// <summary>
    /// Перевіряє чи товар призначений для заморозки:
    /// категорія "Заморожене" або температура зберігання ≤ −18°C.
    /// </summary>
    public override bool ValidateProduct(PerishableProduct product) =>
        product.Category == "Заморожене" ||
        product.StorageTemperature <= -18;
}
