namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для вкладки «Привязка по умолчанию» (ветка master — ручная реализация).
    /// 
    /// Каждое свойство реализовано полностью вручную:
    /// приватное поле + публичное свойство с get/set + вызов SetProperty.
    /// </summary>
    public class DefaultBindingViewModel : ViewModelBase
    {
        private string _userName = "Пользователь";
        private double _sliderValue = 50;
        private bool _isVisible = true;

        /// <summary>
        /// Имя пользователя. Полная ручная реализация:
        /// get возвращает значение, set вызывает SetProperty (сравнение + PropertyChanged).
        /// </summary>
        public string UserName
        {
            get => _userName;
            set => SetProperty(ref _userName, value);
        }

        /// <summary>
        /// Значение слайдера. Привязано к Slider и ProgressBar.
        /// </summary>
        public double SliderValue
        {
            get => _sliderValue;
            set => SetProperty(ref _sliderValue, value);
        }

        /// <summary>
        /// Флаг видимости панели. Привязан к CheckBox и DataTrigger.
        /// </summary>
        public bool IsVisible
        {
            get => _isVisible;
            set => SetProperty(ref _isVisible, value);
        }
    }
}
