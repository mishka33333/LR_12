using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации односторонних привязок (CommunityToolkit.Mvvm).
    /// </summary>
    public partial class OneWayBindingsViewModel : ViewModelBase
    {
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CounterDisplay))]
        private int _counter;

        public string CounterDisplay => $"Значение счётчика: {Counter}";

        [ObservableProperty]
        private string _sourceText = "";

        [ObservableProperty]
        private string _displayInfo = "Нажмите кнопку для увеличения счётчика";

        [RelayCommand]
        private void Increment()
        {
            Counter++;
        }

        [RelayCommand]
        private void SetSourceText()
        {
            SourceText = $"Установлено из VM ({DateTime.Now:HH:mm:ss})";
        }

        partial void OnSourceTextChanged(string value)
        {
            DisplayInfo = $"ViewModel получил: «{value}»";
        }
    }
}
