using CommunityToolkit.Mvvm.ComponentModel;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для вкладки «Привязка по умолчанию» (ветка CommunityToolkit.Mvvm).
    /// 
    /// Демонстрирует привязку данных в режиме Default — режим привязки
    /// выбирается WPF автоматически в зависимости от элемента:
    ///   - TextBox.Text → по умолчанию TwoWay
    ///   - TextBlock.Text → по умолчанию OneWay
    ///   - Slider.Value → по умолчанию TwoWay
    /// 
    /// Каждое поле с атрибутом [ObservableProperty] автоматически
    /// превращается в публичное свойство с уведомлением об изменении.
    /// </summary>
    public partial class DefaultBindingViewModel : ViewModelBase
    {
        /// <summary>
        /// Поле для имени пользователя. Генерируется свойство UserName.
        /// Привязано к TextBox (TwoWay по умолчанию) и TextBlock (OneWay по умолчанию).
        /// </summary>
        [ObservableProperty]
        private string _userName = "Пользователь";

        /// <summary>
        /// Поле для значения слайдера. Генерируется свойство SliderValue.
        /// Привязано к Slider (TwoWay) и ProgressBar (OneWay).
        /// </summary>
        [ObservableProperty]
        private double _sliderValue = 50;

        /// <summary>
        /// Поле для управления видимостью панели. Генерируется свойство IsVisible.
        /// Привязано к CheckBox (TwoWay) и через DataTrigger управляет видимостью Border.
        /// </summary>
        [ObservableProperty]
        private bool _isVisible = true;
    }
}
