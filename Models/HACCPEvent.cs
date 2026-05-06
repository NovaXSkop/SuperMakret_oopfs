namespace SupermarketWarehouse.Models;

/// <summary>
/// Запис у журналі HACCP (Hazard Analysis and Critical Control Points).
/// Фіксує кожне температурне відхилення на складі.
/// </summary>
public class HACCPEvent
{
    // Час реєстрації події
    public DateTime Timestamp { get; set; } = DateTime.Now;

    // Назва зони де зафіксовано відхилення
    public string ZoneName { get; set; } = string.Empty;

    // Опис відхилення (наприклад: "+3.2°C від норми")
    public string Deviation { get; set; } = string.Empty;

    // Рекомендована коригуюча дія
    public string Action { get; set; } = string.Empty;

    // Поточний статус зони після відхилення
    public string Status { get; set; } = string.Empty;

    // HEX-колір статусу для підсвічування рядка в журналі
    public string StatusColor { get; set; } = "#00D4AA";

    // Відформатований час для відображення в таблиці
    public string TimestampDisplay => Timestamp.ToString("HH:mm:ss dd.MM");
}
