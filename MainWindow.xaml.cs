using System.Windows;
using KaHoodLabb3.Views;

namespace KaHoodLabb3
{
    public partial class MainWindow : Window
    {
        private readonly MenuView _menuView;
        private readonly PlayView _playView;
        private readonly CreateView _createView;
        private readonly EditView _editView;

        public MainWindow()
        {
            InitializeComponent();

            _menuView = new MenuView(this);
            _playView = new PlayView(this);
            _createView = new CreateView(this);
            _editView = new EditView(this);

            ShowMenu();
        }

        public void ShowMenu() => MainContent.Content = _menuView;
        public void ShowPlay() => MainContent.Content = _playView;
        public void ShowCreate() => MainContent.Content = _createView;
        public void ShowEdit() => MainContent.Content = _editView;
    }
}
