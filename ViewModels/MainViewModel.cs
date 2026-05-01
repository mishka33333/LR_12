namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel главного окна.
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private string _title = "ЛР-1 — Привязки данных и триггеры WPF";

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }
    }
}
