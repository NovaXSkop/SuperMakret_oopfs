using System.Collections.ObjectModel;
using System.Windows.Input;
using SupermarketWarehouse.Models;

namespace SupermarketWarehouse.ViewModels;

/// <summary>
/// ViewModel для сторінки контролю HACCP.
/// Управляє моніторингом температур і журналом подій.
/// HACCP = Hazard Analysis and Critical Control Points.
/// </summary>
public class HACCPViewModel : BaseViewModel
{
    private readonly WarehouseManager _manager;
    private readonly Random _random = new();

    // Колекція зон для відображення температурних карток
    public ObservableCollection<StorageZone> Zones { get; }

    // Журнал подій HACCP (новіші події — першими)
    public ObservableCollection<HACCPEvent> EventLog { get; }

    // ── Команди ──
    public ICommand SimulateDeviationCommand { get; }

    public HACCPViewModel(WarehouseManager manager)
    {
        _manager = manager;
        Zones    = new ObservableCollection<StorageZone>(manager.Zones);
        EventLog = new ObservableCollection<HACCPEvent>();

        SimulateDeviationCommand = new RelayCommand(SimulateDeviation);
    }

    /// <summary>
    /// Симулює випадкове температурне відхилення в одній із зон.
    /// Додає запис у журнал HACCP і оновлює колір картки зони.
    /// </summary>
    private void SimulateDeviation(object? _)
    {
        // Вибираємо випадкову зону
        var zone = Zones[_random.Next(Zones.Count)];

        // Генеруємо відхилення від −6°C до +6°C відносно нормальної температури зони
        double deviation = Math.Round((_random.NextDouble() * 12) - 6, 1);
        zone.CurrentTemperature = Math.Round(zone.NormalTemperature + deviation, 1);

        // Оновлюємо статус зони (Норма / Попередження / Критично)
        zone.UpdateStatus();

        // Визначаємо рекомендовану корегуючу дію
        string action = zone.StatusText switch
        {
            "Попередження" => "Перевірити холодильне обладнання",
            "Критично"     => "🚨 ТЕРМІНОВА перевірка! Можлива евакуація товарів!",
            _              => "Продовжити моніторинг"
        };

        // Формуємо запис журналу
        var haccpEvent = new HACCPEvent
        {
            Timestamp  = DateTime.Now,
            ZoneName   = zone.ZoneName,
            Deviation  = $"{deviation:+0.0;-0.0;0.0}°C → зараз {zone.CurrentTemperature:+0.0;-0.0;0.0}°C",
            Action     = action,
            Status     = zone.StatusText,
            StatusColor = zone.StatusColor
        };

        // Новіші події відображаються першими (Insert на початок)
        EventLog.Insert(0, haccpEvent);
    }
}
