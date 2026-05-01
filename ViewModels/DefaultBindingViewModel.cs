namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации привязки по умолчанию.
    /// </summary>
    public class DefaultBindingViewModel : ViewModelBase
    {
        private string _userName = "Пользователь";
        private double _sliderValue = 50;
        private bool _isVisible = true;

        public string UserName
        {
            get => _userName;
            set => SetProperty(ref _userName, value);
        }

        public double SliderValue
        {
            get => _sliderValue;
            set => SetProperty(ref _sliderValue, value);
        }

        public bool IsVisible
        {
            get => _isVisible;
            set => SetProperty(ref _isVisible, value);
        }
    }
}
