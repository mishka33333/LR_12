using CommunityToolkit.Mvvm.ComponentModel;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// Базовый класс для всех ViewModel приложения (ветка CommunityToolkit.Mvvm).
    /// 
    /// Наследуется от ObservableObject — класса из пакета CommunityToolkit.Mvvm,
    /// который уже содержит полную реализацию интерфейса INotifyPropertyChanged.
    /// 
    /// Благодаря этому нам НЕ нужно вручную писать:
    ///   - событие PropertyChanged
    ///   - метод OnPropertyChanged()
    ///   - вспомогательный метод SetProperty()
    /// Всё это уже реализовано в ObservableObject.
    /// 
    /// Класс абстрактный — создавать экземпляры напрямую нельзя,
    /// он служит только базой для конкретных ViewModel.
    /// </summary>
    public abstract class ViewModelBase : ObservableObject
    {
        // Тело класса пустое — вся функциональность унаследована от ObservableObject.
        // При необходимости сюда можно добавить общую логику для всех ViewModel.
    }
}
