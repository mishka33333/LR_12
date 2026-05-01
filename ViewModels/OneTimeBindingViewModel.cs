using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel для демонстрации одноразовой привязки (CommunityToolkit.Mvvm).
    /// </summary>
    public partial class OneTimeBindingViewModel : ViewModelBase
    {
        [ObservableProperty]
        private string _initialText = "Начальный текст (OneTime)";

        [ObservableProperty]
        private string _initialDate = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

        [ObservableProperty]
        private double _initialValue = 42;

        [ObservableProperty]
        private int _updateCount;

        [RelayCommand]
        private void UpdateValues()
        {
            UpdateCount++;
            InitialText = $"Обновлённый текст №{UpdateCount}";
            InitialDate = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            InitialValue = Random.Shared.Next(1, 100);
        }
    }
}
