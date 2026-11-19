using System.Windows;
using VisualProgFakaev_lab1.ViewModel;

namespace VisualProgFakaev_lab1.View
{
    public partial class WindowEmployee : Window
    {
        public WindowEmployee()
        {
            InitializeComponent();
            DataContext = new PersonViewModel();
        }
    }
}