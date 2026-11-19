using System.Windows;
using VisualProgFakaev_lab1.Model;

namespace VisualProgFakaev_lab1.View
{
    public partial class WindowNewRole : Window
    {
        public WindowNewRole()
        {
            InitializeComponent();
        }

        // Пользователь нажал кнопку "Сохранить"
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем: заполнено ли название?
            if (DataContext is Role role)
            {
                if (string.IsNullOrWhiteSpace(role.NameRole))
                {
                    MessageBox.Show("Пожалуйста, введите наименование должности.",
                        "Предупреждение",MessageBoxButton.OK, MessageBoxImage.Warning);
                    return; // прерываем и не закрываем окно
                }
            }

            // Успешло сохранено
            DialogResult = true;
        }

        // Пользователь нажал кнопку "Отмена"
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            // Ничего не сохраняем
            DialogResult = false;
        }
    }
}