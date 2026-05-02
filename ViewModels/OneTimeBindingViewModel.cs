using System.Windows.Input;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для вкладки «Одноразовая привязка» (ветка master — ручная реализация).
    /// 
    /// Команда UpdateValuesCommand создаётся в конструкторе
    /// как экземпляр RelayCommand — нашей собственной реализации ICommand.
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

        /// <summary>
        /// Команда для кнопки «Обновить значения».
        /// Тип ICommand — интерфейс WPF, к которому привязывается Button.Command.
        /// Инициализируется в конструкторе через new RelayCommand(...).
        /// </summary>
        public ICommand UpdateValuesCommand { get; }

        /// <summary>
        /// Конструктор: создаём команду вручную, передавая метод как делегат.
        /// В ветке community-toolkit это заменяется атрибутом [RelayCommand].
        /// </summary>
        public OneTimeBindingViewModel()
        {
            UpdateValuesCommand = new RelayCommand(UpdateValues);
        }

        /// <summary>
        /// Обновляет все свойства. OneTime-привязки в UI НЕ обновятся,
        /// OneWay-привязки — обновятся.
        /// </summary>
        private void UpdateValues()
        {
            UpdateCount++;
            InitialText = $"Обновлённый текст №{UpdateCount}";
            InitialDate = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            InitialValue = Random.Shared.Next(1, 100);
        }
    }
}
