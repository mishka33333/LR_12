// ===================================================================
// Этот файл НЕ используется в ветке community-toolkit.
// ===================================================================
//
// В ветке master (ручная реализация) здесь находился собственный
// класс RelayCommand, реализующий интерфейс ICommand.
//
// В ветке community-toolkit команды создаются АВТОМАТИЧЕСКИ
// с помощью атрибута [RelayCommand] из пакета CommunityToolkit.Mvvm.
//
// Пример:
//   [RelayCommand]
//   private void UpdateValues() { ... }
//
// Генератор кода (source generator) на этапе компиляции автоматически
// создаст свойство UpdateValuesCommand типа IRelayCommand.
//
// Файл сохранён для совместимости структуры проекта между ветками.
// ===================================================================

using CommunityToolkit.Mvvm.Input;

namespace ЛР_1.ViewModels
{
    // RelayCommand и RelayCommand<T> предоставляются пакетом CommunityToolkit.Mvvm.
    // Импорт: using CommunityToolkit.Mvvm.Input;
    // Использование через атрибут [RelayCommand] на методах ViewModel.
}
