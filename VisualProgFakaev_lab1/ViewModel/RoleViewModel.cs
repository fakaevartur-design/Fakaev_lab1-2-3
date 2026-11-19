using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using VisualProgFakaev_lab1.Helper;
using VisualProgFakaev_lab1.Model;
using VisualProgFakaev_lab1.View;

namespace VisualProgFakaev_lab1.ViewModel
{
    public class RoleViewModel : INotifyPropertyChanged
    {
        // 1. Статический список в памяти (чтобы данные не стирались при закрытии окон)
        private static ObservableCollection<Role> listRole;
        public ObservableCollection<Role> ListRole
        {
            get => listRole;
            set
            {
                listRole = value;
                OnPropertyChanged(nameof(ListRole));
            }
        }

        // Общий доступ к списку должностей (понадобится для сотрудников в выпадающем списке)
         public static ObservableCollection<Role> Roles => listRole;

        // 2. Статический конструктор: наполняем список стартовыми данными один раз
        static RoleViewModel()
        {
            listRole = new ObservableCollection<Role>
                {
                    new Role { Id = 1, NameRole = "Директор" },
                    new Role { Id = 2, NameRole = "Бухгалтер" },
                    new Role { Id = 3, NameRole = "Менеджер" }
                };
        }

        public RoleViewModel() { }

        // 3. Какая строка сейчас выделена в таблице
        private Role selectedRole;
        public Role SelectedRole
        {
            get => selectedRole;
            set
            {
                selectedRole = value;
                OnPropertyChanged(nameof(SelectedRole));
            }
        }

            // 4. Поиск максимального Id (чтобы дать новой должности номер 4, 5 и т.д.)
            public int MaxId()
        {
            int max = 0;
            foreach (var r in listRole)
            {
                if (max < r.Id)
                {
                    max = r.Id;
                }
            }
            return max;
        }

        // КОМАНДЫ (КНОПКИ)

        // КОМАНДА 1: ДОБАВИТЬ ДОЛЖНОСТЬ
        private RelayCommand addRole;
        public RelayCommand AddRole
        {
            get
            {
                return addRole ?? (addRole = new RelayCommand(obj =>
                {
                    // 1. Создаем всплывающее окно
                    WindowNewRole wnRole = new WindowNewRole
                    {
                        Title = "Новая должность"
                    };

                    // 2. Генерируем новый Id
                    int newId = MaxId() + 1;
                    Role role = new Role { Id = newId };

                    // 3. Отдаем эту пустую роль в окно
                    wnRole.DataContext = role;

                    // 4. Ждем, что нажмет пользователь
                    if (wnRole.ShowDialog() == true)
                    {
                        ListRole.Add(role);       // Сохранить нажато -> добавляем в таблицу
                            SelectedRole = role;      // Выделяем новую строку
                        }
                }));
            }
        }

        // КОМАНДА 2: РЕДАКТИРОВАТЬ ДОЛЖНОСТЬ
        private RelayCommand editRole;
        public RelayCommand EditRole
        {
            get
            {
                return editRole ?? (editRole = new RelayCommand(obj =>
                {
                    WindowNewRole wnRole = new WindowNewRole
                    {
                        Title = "Редактирование должности"
                    };

                    // Создаем ЧЕРНОВИК через ShallowCopy, который мы разбирали!
                    Role role = SelectedRole;
                    Role tempRole = role.ShallowCopy();
                    wnRole.DataContext = tempRole; // в окно отдаем черновик

                        if (wnRole.ShowDialog() == true)
                    {
                        // Если нажали "Сохранить" -> переносим текст из черновика
                            role.NameRole = tempRole.NameRole;
                    }
                    // Если нажали "Отмена" -> черновик просто исчезает, оригинал цел!
                    },
                // УСЛОВИЕ ДОСТУПНОСТИ: активно, только если в таблице ВЫБРАНА строка!
                (obj) => SelectedRole != null && ListRole.Count > 0));
            }
        }

        // КОМАНДА 3: УДАЛИТЬ ДОЛЖНОСТЬ
        private RelayCommand deleteRole;
        public RelayCommand DeleteRole
        {
            get
            {
                return deleteRole ?? (deleteRole = new
                RelayCommand(obj =>
                {
                    Role role = SelectedRole;
                    MessageBoxResult result = MessageBox.Show(
                        "Удалить данные по должности: " +
                        role.NameRole + "?",
                        "Предупреждение", MessageBoxButton.OKCancel,
                        MessageBoxImage.Warning);

                    if (result == MessageBoxResult.OK)
                    {
                        ListRole.Remove(role); // Удаляем из списка
                    }
                },
                // УСЛОВИЕ ДОСТУПНОСТИ: активно, только если ВЫБРАНА строка!
                (obj) => SelectedRole != null && ListRole.Count > 0));
            }
        }

        // Уведомление об изменении свойств (для SelectedRole)
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName]
            string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new
            PropertyChangedEventArgs(propertyName));
        }
    }
}