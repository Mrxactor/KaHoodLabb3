using System.Windows;
using System.Windows.Controls;

namespace KaHoodLabb3.Views
{
    // Huvudmenyn i appen.
    // Knapparna här byter vy via metoder i MainWindow.
    // Ingen ny vy skapas → appen fryser inte.
    public partial class MenuView : UserControl
    {
        private readonly MainWindow mainWindow;

        public MenuView(MainWindow window)
        {
            InitializeComponent();
            mainWindow = window;
        }

        private void PlayClick(object sender, RoutedEventArgs e)
        {
            mainWindow.ShowPlay();
        }

        private void CreateClick(object sender, RoutedEventArgs e)
        {
            mainWindow.ShowCreate();
        }

        private void EditClick(object sender, RoutedEventArgs e)
        {
            mainWindow.ShowEdit();
        }

        private void ExitClick(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
