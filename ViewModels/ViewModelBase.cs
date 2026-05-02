using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// Базовый класс для всех ViewModel приложения (ветка master — ручная реализация).
    /// 
    /// Реализует интерфейс INotifyPropertyChanged ВРУЧНУЮ — без внешних библиотек.
    /// Этот интерфейс обязателен для работы привязок WPF:
    /// когда свойство меняется, ViewModel вызывает событие PropertyChanged,
    /// и WPF автоматически обновляет привязанные элементы UI.
    /// </summary>
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        /// <summary>
        /// Событие, уведомляющее UI об изменении свойства.
        /// WPF подписывается на это событие для каждого свойства с привязкой.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Вызывает событие PropertyChanged для указанного свойства.
        /// 
        /// [CallerMemberName] автоматически подставляет имя вызывающего свойства,
        /// поэтому из сеттера можно вызвать просто OnPropertyChanged() без параметра.
        /// </summary>
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Вспомогательный метод: обновляет поле и вызывает PropertyChanged,
        /// только если новое значение отличается от текущего.
        /// 
        /// Возвращает true, если значение изменилось (полезно для дополнительной логики в сеттере).
        /// 
        /// Пример использования:
        ///   private string _name;
        ///   public string Name
        ///   {
        ///       get => _name;
        ///       set => SetProperty(ref _name, value);
        ///   }
        /// </summary>
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            // Если значение не изменилось — ничего не делаем
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;
            // Записываем новое значение в поле
            field = value;
            // Уведомляем UI об изменении
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
