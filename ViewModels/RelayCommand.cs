using System.Windows.Input;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// Собственная реализация ICommand для привязки команд в MVVM (без внешних библиотек).
    /// 
    /// ICommand — интерфейс WPF, позволяющий привязывать действия (кнопки, меню)
    /// к методам ViewModel без обработчиков событий в code-behind.
    /// 
    /// В XAML используется так:
    ///   Command="{Binding MyCommand}"
    /// 
    /// Вариант без параметра.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;         // Действие, выполняемое при вызове команды
        private readonly Func<bool>? _canExecute; // Условие доступности (может быть null)

        /// <summary>
        /// CanExecuteChanged привязан к CommandManager.RequerySuggested.
        /// WPF автоматически перепроверяет CanExecute при изменении состояния UI
        /// (фокус, ввод и т.д.).
        /// </summary>
        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        /// <summary>
        /// Конструктор. execute — обязательный делегат действия.
        /// canExecute — опциональная проверка доступности.
        /// </summary>
        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>Проверяет, можно ли выполнить команду. Если canExecute не задан — всегда true.</summary>
        public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

        /// <summary>Выполняет команду (вызывает делегат _execute).</summary>
        public void Execute(object? parameter) => _execute();
    }

    /// <summary>
    /// Обобщённая (generic) реализация ICommand с параметром типа T.
    /// 
    /// Используется когда команде нужно передать значение из XAML:
    ///   Command="{Binding SetStatusCommand}" CommandParameter="Ошибка"
    /// 
    /// Здесь T = string, и метод Execute получит "Ошибка" как параметр.
    /// </summary>
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T?> _execute;
        private readonly Func<T?, bool>? _canExecute;

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public RelayCommand(Action<T?> execute, Func<T?, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke((T?)parameter) ?? true;
        public void Execute(object? parameter) => _execute((T?)parameter);
    }
}
