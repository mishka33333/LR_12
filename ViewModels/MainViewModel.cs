using CommunityToolkit.Mvvm.ComponentModel;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel главного окна (CommunityToolkit.Mvvm).
    /// </summary>
    public partial class MainViewModel : ViewModelBase
    {
        [ObservableProperty]
        private string _title = "ЛР-1 — Привязки данных и триггеры WPF";
    }
}
