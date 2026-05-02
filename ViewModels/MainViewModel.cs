using CommunityToolkit.Mvvm.ComponentModel;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel главного окна приложения (ветка CommunityToolkit.Mvvm).
    /// 
    /// Класс помечен как partial — это ОБЯЗАТЕЛЬНО при использовании атрибутов
    /// [ObservableProperty], т.к. генератор кода (source generator) создаёт
    /// вторую «половину» класса с публичными свойствами.
    /// </summary>
    public partial class MainViewModel : ViewModelBase
    {
        /// <summary>
        /// Приватное поле для заголовка окна.
        /// 
        /// Атрибут [ObservableProperty] автоматически генерирует публичное свойство «Title»:
        ///   public string Title
        ///   {
        ///       get => _title;
        ///       set => SetProperty(ref _title, value);  // с вызовом PropertyChanged
        ///   }
        /// 
        /// Имя свойства формируется из имени поля: _title → Title (убирается _ и первая буква заглавная).
        /// </summary>
        [ObservableProperty]
        private string _title = "ЛР-1 — Привязки данных и триггеры WPF";
    }
}
