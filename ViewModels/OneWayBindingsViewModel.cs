using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для вкладки «Односторонние привязки» (ветка CommunityToolkit.Mvvm).
    /// 
    /// Демонстрирует два режима:
    ///   - OneWay: данные идут ТОЛЬКО от ViewModel → UI.
    ///     UI отображает значение, но ввод пользователя НЕ обновляет ViewModel.
    ///   - OneWayToSource: данные идут ТОЛЬКО от UI → ViewModel.
    ///     Пользователь вводит данные, но изменения ViewModel НЕ отображаются в UI.
    /// </summary>
    public partial class OneWayBindingsViewModel : ViewModelBase
    {
        /// <summary>
        /// Счётчик, увеличиваемый по нажатию кнопки.
        /// 
        /// Атрибут [NotifyPropertyChangedFor(nameof(CounterDisplay))] означает:
        /// при изменении Counter автоматически вызывается PropertyChanged
        /// и для вычисляемого свойства CounterDisplay.
        /// В ручной реализации для этого нужно было бы вызывать
        /// OnPropertyChanged(nameof(CounterDisplay)) в сеттере Counter.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CounterDisplay))]
        private int _counter;

        /// <summary>
        /// Вычисляемое (read-only) свойство — отображает текущее значение счётчика.
        /// Обновляется благодаря атрибуту [NotifyPropertyChangedFor] на поле _counter.
        /// Привязано в XAML с Mode=OneWay.
        /// </summary>
        public string CounterDisplay => $"Значение счётчика: {Counter}";

        /// <summary>
        /// Текст, который пользователь вводит в TextBox с Mode=OneWayToSource.
        /// Данные идут только UI → ViewModel, изменения из ViewModel не отображаются.
        /// </summary>
        [ObservableProperty]
        private string _sourceText = "";

        /// <summary>
        /// Информация о последнем полученном значении из UI.
        /// Привязано к TextBlock с Mode=OneWay (только чтение из ViewModel).
        /// </summary>
        [ObservableProperty]
        private string _displayInfo = "Нажмите кнопку для увеличения счётчика";

        /// <summary>
        /// Команда увеличения счётчика. Генерирует свойство IncrementCommand.
        /// </summary>
        [RelayCommand]
        private void Increment()
        {
            Counter++;
        }

        /// <summary>
        /// Команда программной установки текста. Генерирует свойство SetSourceTextCommand.
        /// Демонстрирует, что при OneWayToSource изменение VM.SourceText
        /// НЕ обновит TextBox в UI.
        /// </summary>
        [RelayCommand]
        private void SetSourceText()
        {
            SourceText = $"Установлено из VM ({DateTime.Now:HH:mm:ss})";
        }

        /// <summary>
        /// Частичный метод (partial method), автоматически вызываемый генератором кода
        /// при изменении свойства SourceText. Это аналог логики в сеттере из ручной реализации.
        /// 
        /// Имя метода формируется по шаблону: On{PropertyName}Changed.
        /// CommunityToolkit.Mvvm автоматически вызывает его после записи нового значения.
        /// </summary>
        partial void OnSourceTextChanged(string value)
        {
            DisplayInfo = $"ViewModel получил: «{value}»";
        }
    }
}
