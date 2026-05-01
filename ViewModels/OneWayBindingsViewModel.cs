using System.Windows.Input;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации односторонних привязок (OneWay, OneWayToSource).
    /// </summary>
    public class OneWayBindingsViewModel : ViewModelBase
    {
        private int _counter;
        private string _sourceText = "";
        private string _displayInfo = "Нажмите кнопку для увеличения счётчика";

        public int Counter
        {
            get => _counter;
            set
            {
                if (SetProperty(ref _counter, value))
                    OnPropertyChanged(nameof(CounterDisplay));
            }
        }

        public string CounterDisplay => $"Значение счётчика: {Counter}";

        public string SourceText
        {
            get => _sourceText;
            set
            {
                if (SetProperty(ref _sourceText, value))
                    DisplayInfo = $"ViewModel получил: «{value}»";
            }
        }

        public string DisplayInfo
        {
            get => _displayInfo;
            set => SetProperty(ref _displayInfo, value);
        }

        public ICommand IncrementCommand { get; }
        public ICommand SetSourceTextCommand { get; }

        public OneWayBindingsViewModel()
        {
            IncrementCommand = new RelayCommand(() => Counter++);
            SetSourceTextCommand = new RelayCommand(
                () => SourceText = $"Установлено из VM ({DateTime.Now:HH:mm:ss})");
        }
    }
}
