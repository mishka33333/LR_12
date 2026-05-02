using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для вкладки «Одноразовая привязка» (ветка CommunityToolkit.Mvvm).
    /// 
    /// Демонстрирует привязку Mode=OneTime — значение считывается из ViewModel
    /// один раз при инициализации. Дальнейшие изменения свойств в ViewModel
    /// НЕ отражаются в UI-элементах с OneTime-привязкой.
    /// 
    /// Для сравнения рядом размещены элементы с Mode=OneWay,
    /// которые обновляются при каждом изменении свойства.
    /// </summary>
    public partial class OneTimeBindingViewModel : ViewModelBase
    {
        /// <summary>
        /// Текст, который считывается один раз при загрузке вкладки.
        /// TextBlock с Mode=OneTime не обновится при изменении этого свойства.
        /// </summary>
        [ObservableProperty]
        private string _initialText = "Начальный текст (OneTime)";

        /// <summary>
        /// Дата/время создания ViewModel. Фиксируется при инициализации.
        /// </summary>
        [ObservableProperty]
        private string _initialDate = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

        /// <summary>
        /// Числовое значение, начальное = 42.
        /// </summary>
        [ObservableProperty]
        private double _initialValue = 42;

        /// <summary>
        /// Счётчик нажатий кнопки «Обновить». Показывает, сколько раз
        /// были изменены значения в ViewModel.
        /// </summary>
        [ObservableProperty]
        private int _updateCount;

        /// <summary>
        /// Команда обновления значений в ViewModel.
        /// 
        /// Атрибут [RelayCommand] автоматически генерирует свойство UpdateValuesCommand
        /// типа IRelayCommand. В XAML оно привязывается как:
        ///   Command="{Binding UpdateValuesCommand}"
        /// 
        /// Имя команды формируется из имени метода: UpdateValues → UpdateValuesCommand.
        /// </summary>
        [RelayCommand]
        private void UpdateValues()
        {
            UpdateCount++;
            InitialText = $"Обновлённый текст №{UpdateCount}";
            InitialDate = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            InitialValue = Random.Shared.Next(1, 100);
            // После вызова: OneTime-привязки НЕ обновятся, OneWay-привязки — обновятся.
        }
    }
}
