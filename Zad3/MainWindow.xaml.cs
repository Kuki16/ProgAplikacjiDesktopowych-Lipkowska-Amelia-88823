using System.Windows;

namespace Zad3
{
    /// <summary>
    /// Zadanie 3: Data binding i INotifyPropertyChanged.
    /// DataContext ustawiony na instancję Osoba - wszystkie bindingi odnoszą się do niej.
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new Osoba();
        }
    }
}
