using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SupermarketWarehouse.ViewModels;

/// <summary>
/// Базовий клас для всіх ViewModel'ів.
/// Реалізує INotifyPropertyChanged — основний механізм прив'язки WPF.
/// Всі ViewModel'и успадковуються від цього класу (принцип DRY + ООП).
/// </summary>
public abstract class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Встановлює нове значення поля і сповіщає UI про зміну.
    /// [CallerMemberName] автоматично підставляє ім'я властивості, що викликала метод.
    /// </summary>
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        // Не оновлюємо, якщо значення не змінилось (оптимізація)
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
