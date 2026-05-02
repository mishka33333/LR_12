using System.ComponentModel;
using System.Globalization;
using System.Resources;
using System.Windows;

namespace ЛР_1.Localization
{
    /// <summary>
    /// Менеджер локализации (подход RESX).
    /// 
    /// Реализует паттерн Singleton и интерфейс INotifyPropertyChanged.
    /// 
    /// Принцип работы:
    ///   1. Хранит ResourceManager, загружающий строки из Strings.resx / Strings.en.resx.
    ///   2. Предоставляет индексатор this[string key], через который XAML-привязки
    ///      читают переведённые строки:
    ///         Text="{Binding [AppTitle], Source={x:Static loc:LocalizationManager.Instance}}"
    ///   3. При смене языка вызывает PropertyChanged("Item[]") — WPF автоматически
    ///      перечитывает ВСЕ индексерные привязки, обновляя весь интерфейс без перезапуска.
    /// </summary>
    public class LocalizationManager : INotifyPropertyChanged
    {
        // ── Singleton ──────────────────────────────────────────────────────────
        private static readonly LocalizationManager _instance = new();
        public static LocalizationManager Instance => _instance;
        private LocalizationManager() { }

        // ── ResourceManager ────────────────────────────────────────────────────
        // Базовое имя ресурса формируется как «<Namespace>.<FileName без расширения>».
        private readonly ResourceManager _rm =
            new("ЛР_1.Resources.Strings", typeof(LocalizationManager).Assembly);

        // ── Текущая культура ───────────────────────────────────────────────────
        private CultureInfo _culture = new("ru");
        public CultureInfo CurrentCulture
        {
            get => _culture;
            private set
            {
                if (Equals(_culture, value)) return;
                _culture = value;
                // Уведомляем WPF об изменении индексатора —
                // "Item[]" — специальное имя, которое заставляет WPF обновить
                // все привязки через индексатор этого объекта.
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Item[]"));
            }
        }

        // ── Индексатор ─────────────────────────────────────────────────────────
        /// <summary>
        /// Возвращает переведённую строку по ключу для текущей культуры.
        /// Используется в XAML как: {Binding [KeyName], Source={x:Static loc:LM.Instance}}
        /// </summary>
        public string this[string key] =>
            _rm.GetString(key, _culture) ?? $"[{key}]";

        // ── Смена языка ────────────────────────────────────────────────────────
        /// <summary>
        /// Устанавливает новый язык интерфейса.
        /// Вызов CurrentCulture.set автоматически обновляет все привязки в UI.
        /// </summary>
        public void SetLanguage(string cultureName)
        {
            CurrentCulture = new CultureInfo(cultureName);
        }

        // ── INotifyPropertyChanged ─────────────────────────────────────────────
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
