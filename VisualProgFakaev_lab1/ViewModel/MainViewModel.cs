using System.Windows;
using VisualProgFakaev_lab1.Helper;
using VisualProgFakaev_lab1.View;

namespace VisualProgFakaev_lab1.ViewModel
{
    /// <summary>
    /// Модель представления для главного окна (управление навигацией по программе)
    /// </summary>
    public class MainViewModel
    {
        // 1. Команда открытия окна "Сотрудники"
        private RelayCommand openEmployee;
        public RelayCommand OpenEmployee
        {
            get
            {
                return openEmployee ?? (openEmployee = new RelayCommand(obj =>
                {
                    WindowEmployee wnEmployee = new WindowEmployee();
                    wnEmployee.ShowDialog();
                }));
            }
        }
        public RelayCommand OpenEmployeeWindow => OpenEmployee;

        // 2. Команда открытия окна "Должности"
        private RelayCommand openRole;
        public RelayCommand OpenRole
        {
            get
            {
                return openRole ?? (openRole = new RelayCommand(obj =>
                {
                    WindowRole wnRole = new WindowRole();
                    wnRole.ShowDialog();
                }));
            }
        }
        public RelayCommand OpenRoleWindow => OpenRole;

        // 3. Команда выхода из программы
        private RelayCommand exitApp;
        public RelayCommand ExitApp
        {
            get
            {
                return exitApp ?? (exitApp = new RelayCommand(obj =>
                {
                    Application.Current.Shutdown();
                }));
            }
        }
    }
}
