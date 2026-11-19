using System.Windows;
using VisualProgFakaev_lab1.ViewModel;

namespace VisualProgFakaev_lab1.View
{
    public partial class WindowRole : Window
    {
        public WindowRole()
        {
            InitializeComponent();
            DataContext = new RoleViewModel();
        }
    }
}