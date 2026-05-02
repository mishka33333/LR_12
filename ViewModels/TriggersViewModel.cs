using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для вкладки «Триггеры» (ветка CommunityToolkit.Mvvm).
    /// 
    /// Предоставляет свойства, на основе которых срабатывают DataTrigger
    /// и MultiDataTrigger в XAML. Триггеры реагируют на значения этих свойств
    /// и меняют внешний вид элементов интерфейса.
    /// </summary>
    public partial class TriggersViewModel : ViewModelBase
    {
        /// <summary>
        /// Текущий статус: "Норма", "Внимание" или "Ошибка".
        /// Используется в DataTrigger для изменения фона и цвета текста.
        /// </summary>
        [ObservableProperty]
        private string _status = "Норма";

        /// <summary>
        /// Флаг активности. Используется в MultiDataTrigger
        /// совместно с IsHighPriority.
        /// </summary>
        [ObservableProperty]
        private bool _isActive;

        /// <summary>
        /// Флаг высокого приоритета. Когда IsActive=True И IsHighPriority=True
        /// одновременно — MultiDataTrigger меняет оформление панели.
        /// </summary>
        [ObservableProperty]
        private bool _isHighPriority;

        /// <summary>
        /// Температура (для дополнительных демонстраций).
        /// </summary>
        [ObservableProperty]
        private double _temperature = 36.6;

        /// <summary>
        /// Команда установки статуса. Принимает параметр string? (через CommandParameter в XAML).
        /// 
        /// Атрибут [RelayCommand] на методе с параметром генерирует
        /// свойство SetStatusCommand типа IRelayCommand&lt;string?&gt;.
        /// В XAML: Command="{Binding SetStatusCommand}" CommandParameter="Ошибка"
        /// </summary>
        [RelayCommand]
        private void SetStatus(string? status)
        {
            if (status != null) Status = status;
        }
    }
}
