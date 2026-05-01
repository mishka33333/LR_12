using System.Windows.Input;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации одноразовой привязки (OneTime).
    /// </summary>
    public class OneTimeBindingViewModel : ViewModelBase
    {
        private string _initialText = "Начальный текст (OneTime)";
        private string _initialDate = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        private double _initialValue = 42;
        private int _updateCount;

        public string InitialText
        {
            get => _initialText;
            set => SetProperty(ref _initialText, value);
        }

        public string InitialDate
        {
            get => _initialDate;
            set => SetProperty(ref _initialDate, value);
        }

        public double InitialValue
        {
            get => _initialValue;
            set => SetProperty(ref _initialValue, value);
        }

        public int UpdateCount
        {
            get => _updateCount;
            set => SetProperty(ref _updateCount, value);
        }

        public ICommand UpdateValuesCommand { get; }

        public OneTimeBindingViewModel()
        {
            UpdateValuesCommand = new RelayCommand(UpdateValues);
        }

        private void UpdateValues()
        {
            UpdateCount++;
            InitialText = $"Обновлённый текст №{UpdateCount}";
            InitialDate = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            InitialValue = Random.Shared.Next(1, 100);
        }
    }
}
