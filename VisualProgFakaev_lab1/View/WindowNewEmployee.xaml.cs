using System.Windows;
using VisualProgFakaev_lab1.Model;

namespace VisualProgFakaev_lab1.View
{
    public partial class WindowNewEmployee : Window
    {
        public WindowNewEmployee()
        {
            InitializeComponent();
        }

        // Переключение видимости календаря при изменении видимости текстового поля
        private void tbBirthday_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (tbBirthday.Visibility == Visibility.Hidden)
            {
                ClBirthday.Visibility = Visibility.Visible;
            }
            else
            {
                ClBirthday.Visibility = Visibility.Hidden;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is PersonDPO person)
            {
                if (string.IsNullOrWhiteSpace(person.LastName))
                {
                    MessageBox.Show("Пожалуйста, введите фамилию сотрудника.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(person.FirstName))
                {
                    MessageBox.Show("Пожалуйста, введите имя сотрудника.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (CbRole.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите должность сотрудника.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
