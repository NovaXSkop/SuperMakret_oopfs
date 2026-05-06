using System.Windows.Input;

namespace SupermarketWarehouse.ViewModels;

/// <summary>
/// Реалізація інтерфейсу ICommand для прив'язки дій кнопок у MVVM.
/// Дозволяє передавати lambda-функції замість окремих класів команд.
/// </summary>
public class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;
    private readonly Func<object?, bool>? _canExecute;

    // Конструктор з параметром (використовується для команд з аргументами)
    public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
    {
        _execute    = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    // Зручний конструктор без параметра
    public RelayCommand(Action execute, Func<bool>? canExecute = null)
        : this(_ => execute(), canExecute == null ? null : _ => canExecute())
    { }

    /// <summary>
    /// CommandManager.RequerySuggested автоматично сповіщає UI
    /// про потребу перевірити CanExecute після кожної дії користувача.
    /// </summary>
    public event EventHandler? CanExecuteChanged
    {
        add    => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

    public void Execute(object? parameter) => _execute(parameter);

    // Ручне примусове оновлення стану кнопки
    public void RaiseCanExecuteChanged() => CommandManager.InvalidateRequerySuggested();
}
