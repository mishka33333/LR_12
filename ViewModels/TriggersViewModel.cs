using System.Windows.Input;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации триггеров.
    /// </summary>
    public class TriggersViewModel : ViewModelBase
    {
        private string _status = "Норма";
        private bool _isActive;
        private bool _isHighPriority;
        private double _temperature = 36.6;

        public string Status
        {
            get => _status;
            set => SetProperty(ref _status, value);
        }

        public bool IsActive
        {
            get => _isActive;
            set => SetProperty(ref _isActive, value);
        }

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

        public ICommand SetStatusCommand { get; }

        public TriggersViewModel()
        {
            SetStatusCommand = new RelayCommand<string>(status =>
            {
                if (status != null) Status = status;
            });
        }
    }
}
