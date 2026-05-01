using CommunityToolkit.Mvvm.ComponentModel;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации привязки по умолчанию (CommunityToolkit.Mvvm).
    /// </summary>
    public partial class DefaultBindingViewModel : ViewModelBase
    {
        [ObservableProperty]
        private string _userName = "Пользователь";

        [ObservableProperty]
        private double _sliderValue = 50;

        [ObservableProperty]
        private bool _isVisible = true;
    }
}
