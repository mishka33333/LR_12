using System.Collections.ObjectModel;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для вкладки «Двухсторонняя привязка» (ветка master — ручная реализация).
    /// 
    /// Каждое свойство реализовано с полным get/set + SetProperty.
    /// </summary>
    public class TwoWayBindingViewModel : ViewModelBase
    {
        private string _syncText = "Привет, WPF!";
        private double _numericValue = 25;
        private string _selectedColor = "Синий";

        /// <summary>
        /// Текст, синхронизируемый между двумя TextBox через ViewModel.
        /// Оба TextBox привязаны с Mode=TwoWay + UpdateSourceTrigger=PropertyChanged.
        /// </summary>
        public string SyncText
        {
            get => _syncText;
            set => SetProperty(ref _syncText, value);
        }

        /// <summary>
        /// Числовое значение для Slider/TextBox/ProgressBar.
        /// </summary>
        public double NumericValue
        {
            get => _numericValue;
            set => SetProperty(ref _numericValue, value);
        }

        /// <summary>
        /// Выбранный цвет из ComboBox.
        /// </summary>
        public string SelectedColor
        {
            get => _selectedColor;
            set => SetProperty(ref _selectedColor, value);
        }

        /// <summary>
        /// Список доступных цветов. ObservableCollection — не нужен SetProperty,
        /// т.к. сама коллекция не меняется (только её содержимое, и ObservableCollection
        /// сама уведомляет UI о добавлении/удалении элементов).
        /// </summary>
        public ObservableCollection<string> AvailableColors { get; } = new()
        {
            "Красный", "Синий", "Зелёный", "Жёлтый", "Фиолетовый"
        };
    }
}
