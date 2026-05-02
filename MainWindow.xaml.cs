using System.Windows;
using ЛР_1.ViewModels;

namespace ЛР_1
{
    /// <summary>
    /// Code-behind главного окна.
    /// Единственная задача — создать MainViewModel и установить DataContext.
    /// Вся остальная логика находится в ViewModel (паттерн MVVM).
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Устанавливаем DataContext окна — все привязки {Binding ...}
            // в MainWindow.xaml будут искать свойства в MainViewModel.
            DataContext = new MainViewModel();
        }
    }
}