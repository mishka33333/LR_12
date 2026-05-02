using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ЛР_1.Localization;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel главного окна (ветка LR_2/xaml-resource-dictionary).
    ///
    /// Логика смены языка делегируется статическому LanguageService,
    /// который заменяет словарь ресурсов в App.Resources.MergedDictionaries.
    /// Все {DynamicResource ...} в XAML обновляются автоматически без
    /// необходимости в INotifyPropertyChanged — это ключевое преимущество подхода.
    /// </summary>
    public partial class MainViewModel : ViewModelBase
    {
        public ObservableCollection<LanguageItem> AvailableLanguages { get; } = new()
        {
            new LanguageItem("ru", "🇷🇺 Русский"),
            new LanguageItem("en", "🇬🇧 English"),
        };

        [ObservableProperty]
        private LanguageItem _selectedLanguage;

        public MainViewModel()
        {
            _selectedLanguage = AvailableLanguages[0];
        }

        /// <summary>
        /// При смене языка вызываем LanguageService.SetLanguage().
        /// DynamicResource-привязки в XAML обновляются автоматически.
        /// </summary>
        partial void OnSelectedLanguageChanged(LanguageItem value)
        {
            if (value is null) return;

            LanguageService.SetLanguage(value.CultureName);

            // Локализованный MessageBox — строки берутся из нового словаря
            MessageBox.Show(
                LanguageService.Get("Msg_LangChanged") +
                LanguageService.Get(value.CultureName == "ru" ? "Lang_Russian" : "Lang_English"),
                LanguageService.Get("Msg_LangChangedTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }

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
