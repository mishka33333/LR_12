using System.Windows.Input;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для вкладки «Односторонние привязки» (ветка master — ручная реализация).
    /// 
    /// Здесь видно ключевое отличие от CommunityToolkit:
    /// - Каждое свойство требует полного get/set с SetProperty
    /// - Команды создаются явно в конструкторе через new RelayCommand(...)
    /// - Зависимое свойство CounterDisplay обновляется вызовом OnPropertyChanged вручную
    /// </summary>
    public class OneWayBindingsViewModel : ViewModelBase
    {
        private int _counter;
        private string _sourceText = "";
        private string _displayInfo = "Нажмите кнопку для увеличения счётчика";

        /// <summary>
        /// Счётчик. В сеттере после SetProperty вручную вызываем
        /// OnPropertyChanged(nameof(CounterDisplay)) для обновления
        /// вычисляемого свойства.
        /// 
        /// В ветке community-toolkit это делает атрибут
        /// [NotifyPropertyChangedFor(nameof(CounterDisplay))].
        /// </summary>
        public int Counter
        {
            get => _counter;
            set
            {
                if (SetProperty(ref _counter, value))
                    OnPropertyChanged(nameof(CounterDisplay)); // Обновляем зависимое свойство
            }
        }

        /// <summary>
        /// Вычисляемое (read-only) свойство. Не имеет сеттера,
        /// обновляется через OnPropertyChanged в сеттере Counter.
        /// </summary>
        public string CounterDisplay => $"Значение счётчика: {Counter}";

        /// <summary>
        /// Текст от пользователя (OneWayToSource).
        /// В сеттере при изменении обновляем DisplayInfo.
        /// В ветке community-toolkit это делает partial-метод OnSourceTextChanged.
        /// </summary>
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

        /// <summary>
        /// Команды — свойства типа ICommand, инициализируемые в конструкторе.
        /// В XAML: Command="{Binding IncrementCommand}"
        /// </summary>
        public ICommand IncrementCommand { get; }
        public ICommand SetSourceTextCommand { get; }

        /// <summary>
        /// Конструктор: создаём все команды вручную через new RelayCommand.
        /// В ветке community-toolkit достаточно пометить метод атрибутом [RelayCommand].
        /// </summary>
        public OneWayBindingsViewModel()
        {
            IncrementCommand = new RelayCommand(() => Counter++);
            SetSourceTextCommand = new RelayCommand(
                () => SourceText = $"Установлено из VM ({DateTime.Now:HH:mm:ss})");
        }
    }
}
