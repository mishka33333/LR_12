using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using LocalizationLib;

namespace ЛР_1.ViewModels
{
    /// <summary>
    /// ViewModel главного окна (ветка LR_2/external-library).
    ///
    /// Использует TranslationProvider из внешней библиотеки LocalizationLib.
    /// Подход идентичен RESX-ветке по механизму (INotifyPropertyChanged + индексатор),
    /// но переводы хранятся в отдельной DLL-сборке, а не в .resx-файлах.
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

        partial void OnSelectedLanguageChanged(LanguageItem value)
        {
            if (value is null) return;

            TranslationProvider.Instance.SetLanguage(value.CultureName);

            // Локализованный MessageBox — строки из внешней библиотеки
            var tp = TranslationProvider.Instance;
            string langName = value.CultureName == "ru"
                ? tp["Lang_Russian"]
                : tp["Lang_English"];

            MessageBox.Show(
                tp["Msg_LangChanged"] + langName,
                tp["Msg_LangChangedTitle"],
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
