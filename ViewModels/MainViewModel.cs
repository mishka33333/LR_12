namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel главного окна (ветка master — ручная реализация).
    /// 
    /// Каждое свойство вручную реализует паттерн get/set с вызовом SetProperty,
    /// который уведомляет UI через INotifyPropertyChanged.
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private string _title = "ЛР-1 — Привязки данных и триггеры WPF";

        /// <summary>
        /// Заголовок окна. Привязан в MainWindow.xaml: Title="{Binding Title}".
        /// 
        /// Сеттер вызывает SetProperty из ViewModelBase:
        /// 1. Сравнивает старое и новое значение
        /// 2. Если отличается — записывает и вызывает PropertyChanged
        /// 3. WPF обновляет заголовок окна
        /// </summary>
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }
    }
}
