using System.Windows.Input;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для вкладки «Триггеры» (ветка master — ручная реализация).
    /// 
    /// Все свойства реализованы с полным get/set.
    /// Команда SetStatusCommand создаётся как RelayCommand&lt;string&gt;
    /// (обобщённая версия с параметром).
    /// </summary>
    public class TriggersViewModel : ViewModelBase
    {
        private string _status = "Норма";
        private bool _isActive;
        private bool _isHighPriority;
        private double _temperature = 36.6;

        /// <summary>Статус для DataTrigger: "Норма", "Внимание", "Ошибка".</summary>
        public string Status
        {
            get => _status;
            set => SetProperty(ref _status, value);
        }

        /// <summary>Флаг активности для MultiDataTrigger.</summary>
        public bool IsActive
        {
            get => _isActive;
            set => SetProperty(ref _isActive, value);
        }

        /// <summary>Флаг приоритета для MultiDataTrigger.</summary>
        public bool IsHighPriority
        {
            get => _isHighPriority;
            set => SetProperty(ref _isHighPriority, value);
        }

        public double Temperature
        {
            get => _temperature;
            set => SetProperty(ref _temperature, value);
        }

        /// <summary>
        /// Команда с параметром. В XAML: CommandParameter="Ошибка".
        /// Используется RelayCommand&lt;string&gt; (наша обобщённая реализация).
        /// В ветке community-toolkit: [RelayCommand] на методе SetStatus(string?).
        /// </summary>
        public ICommand SetStatusCommand { get; }

        public TriggersViewModel()
        {
            // Лямбда принимает string? параметр из CommandParameter
            SetStatusCommand = new RelayCommand<string>(status =>
            {
                if (status != null) Status = status;
            });
        }
    }
}
