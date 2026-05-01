using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации двухсторонней привязки (CommunityToolkit.Mvvm).
    /// </summary>
    public partial class TwoWayBindingViewModel : ViewModelBase
    {
        [ObservableProperty]
        private string _syncText = "Привет, WPF!";

        [ObservableProperty]
        private double _numericValue = 25;

        [ObservableProperty]
        private string _selectedColor = "Синий";

        public ObservableCollection<string> AvailableColors { get; } = new()
        {
            "Красный", "Синий", "Зелёный", "Жёлтый", "Фиолетовый"
        };
    }
}
