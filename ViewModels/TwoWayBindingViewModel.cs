using System.Collections.ObjectModel;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации двухсторонней привязки.
    /// </summary>
    public class TwoWayBindingViewModel : ViewModelBase
    {
        private string _syncText = "Привет, WPF!";
        private double _numericValue = 25;
        private string _selectedColor = "Синий";

        public string SyncText
        {
            get => _syncText;
            set => SetProperty(ref _syncText, value);
        }

        public double NumericValue
        {
            get => _numericValue;
            set => SetProperty(ref _numericValue, value);
        }

        public string SelectedColor
        {
            get => _selectedColor;
            set => SetProperty(ref _selectedColor, value);
        }

        public ObservableCollection<string> AvailableColors { get; } = new()
        {
            "Красный", "Синий", "Зелёный", "Жёлтый", "Фиолетовый"
        };
    }
}
