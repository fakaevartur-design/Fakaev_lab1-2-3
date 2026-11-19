using System.Windows;
using VisualProgFakaev_lab1.ViewModel;

namespace VisualProgFakaev_lab1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
