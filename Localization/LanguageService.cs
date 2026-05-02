using System.Windows;

namespace ЛР_1.Localization
{
    /// <summary>
    /// Сервис локализации (подход: XAML ResourceDictionary).
    ///
    /// Принцип работы:
    ///   1. В папке Languages/ хранятся словари ru.xaml и en.xaml,
    ///      каждый содержит набор строк типа sys:String с одинаковыми x:Key.
    ///   2. App.xaml изначально подключает ru.xaml через MergedDictionaries.
    ///   3. При вызове SetLanguage() этот сервис:
    ///        a) находит текущий языковой словарь в App.Resources.MergedDictionaries
    ///        b) удаляет его
    ///        c) добавляет новый словарь нужного языка
    ///   4. Поскольку в XAML используется DynamicResource (не StaticResource),
    ///      все текстовые элементы автоматически перечитывают значения из нового словаря.
    ///
    /// Ключевое отличие от RESX-подхода:
    ///   - Строки хранятся прямо в XAML-файлах, а не в .resx.
    ///   - Не нужен INotifyPropertyChanged — DynamicResource сам отслеживает изменения.
    ///   - Переключение языка — просто замена словаря в коллекции MergedDictionaries.
    /// </summary>
    public static class LanguageService
    {
        // Префикс URI для словарей в папке Languages/
        private const string DictUriPrefix = "Languages/";

        // Имена файлов словарей
        private static readonly Dictionary<string, string> _langFiles = new()
        {
            ["ru"] = "ru.xaml",
            ["en"] = "en.xaml",
        };

        // Текущий код языка
        private static string _currentLang = "ru";
        public static string CurrentLanguage => _currentLang;

        /// <summary>
        /// Меняет язык приложения, заменяя словарь ресурсов в App.Resources.
        /// </summary>
        /// <param name="cultureName">Код культуры: "ru" или "en"</param>
        public static void SetLanguage(string cultureName)
        {
            if (!_langFiles.ContainsKey(cultureName)) return;
            if (cultureName == _currentLang) return;

            _currentLang = cultureName;

            // Формируем URI нового словаря
            var newDictUri = new Uri(
                $"pack://application:,,,/Languages/{_langFiles[cultureName]}",
                UriKind.Absolute);

            var appDicts = Application.Current.Resources.MergedDictionaries;

            // Ищем и удаляем текущий языковой словарь
            // Определяем его по тому, что Source содержит "Languages/"
            var existing = appDicts
                .FirstOrDefault(d => d.Source?.OriginalString.Contains(DictUriPrefix) == true);

            if (existing != null)
                appDicts.Remove(existing);

            // Загружаем и добавляем новый словарь
            var newDict = new ResourceDictionary { Source = newDictUri };
            appDicts.Add(newDict);
        }

        /// <summary>
        /// Читает строку из текущих ресурсов приложения.
        /// Используется в code-behind для строк MessageBox.
        /// </summary>
        public static string Get(string key) =>
            Application.Current.Resources[key] as string ?? $"[{key}]";
    }
}
