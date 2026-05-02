using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для вкладки «Двухсторонняя привязка» (ветка CommunityToolkit.Mvvm).
    /// 
    /// Демонстрирует привязку Mode=TwoWay — изменения в UI обновляют
    /// свойство в ViewModel, и наоборот — изменения в ViewModel отражаются в UI.
    /// Два TextBox, привязанные к одному свойству, синхронизируются через ViewModel.
    /// </summary>
    public partial class TwoWayBindingViewModel : ViewModelBase
    {
        /// <summary>
        /// Текст, синхронизируемый между двумя TextBox.
        /// Оба TextBox привязаны к SyncText с Mode=TwoWay и UpdateSourceTrigger=PropertyChanged,
        /// поэтому ввод в любом из них мгновенно отражается во втором.
        /// </summary>
        [ObservableProperty]
        private string _syncText = "Привет, WPF!";

        /// <summary>
        /// Числовое значение, связанное со Slider, TextBox и ProgressBar.
        /// Slider и TextBox привязаны с Mode=TwoWay — можно менять значение из обоих.
        /// ProgressBar привязан с Mode=OneWay — только отображает значение.
        /// </summary>
        [ObservableProperty]
        private double _numericValue = 25;

        /// <summary>
        /// Выбранный цвет в ComboBox. Привязан с Mode=TwoWay.
        /// При выборе элемента из списка значение записывается в ViewModel.
        /// </summary>
        [ObservableProperty]
        private string _selectedColor = "Синий";

        /// <summary>
        /// Коллекция доступных цветов для ComboBox.
        /// ObservableCollection уведомляет UI при добавлении/удалении элементов.
        /// Свойство только для чтения (get;), поэтому [ObservableProperty] не нужен.
        /// </summary>
        public ObservableCollection<string> AvailableColors { get; } = new()
        {
            "Красный", "Синий", "Зелёный", "Жёлтый", "Фиолетовый"
        };
    }
}
