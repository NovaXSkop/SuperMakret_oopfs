namespace SupermarketWarehouse.Models;

/// <summary>
/// Холодильна зона — зберігання при температурі від +1°C до +3°C.
/// Призначена для м'яса, молочних продуктів, свіжої риби.
/// </summary>
public class ChilledZone : StorageZone
{
    public ChilledZone()
    {
        ZoneName           = "Охолоджена";
        MinTemp            = 1;
        MaxTemp            = 3;
        NormalTemperature  = 2;
        CurrentTemperature = 2;
        IconSymbol         = "🌡️";
    }

    /// <summary>
    /// Перевіряє відповідність товару: м'ясо, молочне або риба,
    /// або задана температура у діапазоні +1...+3°C.
    /// </summary>
    public override bool ValidateProduct(PerishableProduct product) =>
        product.Category is "М'ясо" or "Молочне" or "Риба" ||
        (product.StorageTemperature >= 1 && product.StorageTemperature <= 3);
}
