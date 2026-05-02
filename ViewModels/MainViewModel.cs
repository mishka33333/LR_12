using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ЛР_1.Localization;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel главного окна приложения (ветка LR_2/resx).
    ///
    /// Расширяет исходный MainViewModel логикой переключения языка:
    ///   - AvailableLanguages — список языков для ComboBox
    ///   - SelectedLanguage — двусторонняя привязка к выбранному языку
    ///   - При смене SelectedLanguage вызывается LocalizationManager.SetLanguage()
    ///
    /// Заголовок окна (AppTitle) тоже локализован через LocalizationManager.
    /// </summary>
    public partial class MainViewModel : ViewModelBase
    {
        // ── Доступные языки для ComboBox ───────────────────────────────────────
        public ObservableCollection<LanguageItem> AvailableLanguages { get; } = new()
        {
            new LanguageItem("ru",  "🇷🇺 Русский"),
            new LanguageItem("en",  "🇬🇧 English"),
        };

        // ── Выбранный язык ─────────────────────────────────────────────────────
        [ObservableProperty]
        private LanguageItem _selectedLanguage;

        public MainViewModel()
        {
            // По умолчанию — русский (первый элемент)
            _selectedLanguage = AvailableLanguages[0];
        }

        // ── Реакция на смену SelectedLanguage ──────────────────────────────────
        /// <summary>
        /// Partial-метод CommunityToolkit: вызывается автоматически после
        /// присвоения нового значения свойству SelectedLanguage.
        /// Здесь меняем культуру через LocalizationManager.
        /// </summary>
        partial void OnSelectedLanguageChanged(LanguageItem value)
        {
            if (value is null) return;

            LocalizationManager.Instance.SetLanguage(value.CultureName);

            // Демонстрация переведённого MessageBox (требование задания):
            // хотя бы одно строковое сообщение должно быть локализовано динамически.
            var lm = LocalizationManager.Instance;
            string langName = value.CultureName == "ru"
                ? lm["Lang_Russian"]
                : lm["Lang_English"];

            MessageBox.Show(
                lm["Msg_LangChanged"] + langName,
                lm["Msg_LangChangedTitle"],
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }

    /// <summary>
    /// Модель элемента языка для ComboBox.
    /// CultureName используется при вызове LocalizationManager.SetLanguage().
    /// DisplayName отображается в ComboBox.
    /// </summary>
    public class LanguageItem
    {
        public string CultureName { get; }
        public string DisplayName { get; }

        public LanguageItem(string cultureName, string displayName)
        {
            CultureName = cultureName;
            DisplayName = displayName;
        }

        public override string ToString() => DisplayName;
    }
}
