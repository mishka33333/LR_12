using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации триггеров (CommunityToolkit.Mvvm).
    /// </summary>
    public partial class TriggersViewModel : ViewModelBase
    {
        [ObservableProperty]
        private string _status = "Норма";

        [ObservableProperty]
        private bool _isActive;

        [ObservableProperty]
        private bool _isHighPriority;

        [ObservableProperty]
        private double _temperature = 36.6;

        [RelayCommand]
        private void SetStatus(string? status)
        {
            if (status != null) Status = status;
        }
    }
}
