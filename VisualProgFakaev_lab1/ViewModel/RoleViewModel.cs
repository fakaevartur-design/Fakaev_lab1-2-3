using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.IO;
using Newtonsoft.Json;
using VisualProgFakaev_lab1.Helper;
using VisualProgFakaev_lab1.Model;
using VisualProgFakaev_lab1.View;
using System;



namespace VisualProgFakaev_lab1.ViewModel
{
    public class RoleViewModel : INotifyPropertyChanged
    {
        // 1. Путь к файлу JSON (сохраняем напрямую в проект, чтобы сразу видеть в Visual Studio, и дублируем в bin\Debug)
        private static string GetFilePath()
        {
            string projectPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\DataModels\RoleData.json"));
            if (File.Exists(projectPath)) return projectPath;
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"DataModels\RoleData.json");
        }
        private readonly string path = GetFilePath();

        public string Error { get; set; }
        private string _jsonRoles = string.Empty;

        // 2. Список должностей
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

        // Общий доступ к списку ролей (для выпадающего списка в сотрудниках)
        public static ObservableCollection<Role> Roles => listRole ?? (listRole = new RoleViewModel().LoadRole());

        // Выбранная в таблице должность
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

        // 3. Конструктор: при создании загружаем данные из JSON-файла!
        public RoleViewModel()
        {
            ListRole = LoadRole();
        }

        // Чтение из JSON (Десериализация)
        public ObservableCollection<Role> LoadRole()
        {
            try
            {
                if (File.Exists(path))
                {
                    _jsonRoles = File.ReadAllText(path);
                    if (!string.IsNullOrEmpty(_jsonRoles))
                    {
                        listRole = JsonConvert.DeserializeObject<ObservableCollection<Role>>(_jsonRoles);
                        return listRole;
                    }
                }
            }
            catch (Exception ex)
            {
                Error = "Ошибка чтения JSON: " + ex.Message;
            }

            return new ObservableCollection<Role>();
        }

        // Запись в JSON (Сериализация)
        private void SaveChanges(ObservableCollection<Role> roles)
        {
            try
            {
                // Formatting.Indented делает красивый JSON с отступами, а не в одну строчку
                var jsonRole = JsonConvert.SerializeObject(roles, Formatting.Indented);
                File.WriteAllText(path, jsonRole);

                // Синхронизируем с bin\Debug
                string binPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"DataModels\RoleData.json");
                if (path != binPath && File.Exists(binPath))
                {
                    File.WriteAllText(binPath, jsonRole);
                }
            }
            catch (IOException e)
            {
                Error = "Ошибка записи json файла:\n" + e.Message;
                MessageBox.Show(Error, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        // Поиск максимального Id
        public int MaxId()
        {
            int max = 0;
            if (listRole != null)
            {
                foreach (var r in listRole)
                {
                    if (max < r.Id) max = r.Id;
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
                    WindowNewRole wnRole = new WindowNewRole { Title = "Новая должность" };
                    int newId = MaxId() + 1;
                    Role role = new Role { Id = newId };
                    wnRole.DataContext = role;

                    if (wnRole.ShowDialog() == true)
                    {
                        ListRole.Add(role);
                        SaveChanges(ListRole); // <-- СОХРАНЯЕМ В ФАЙЛ JSON!
                        SelectedRole = role;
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
                    WindowNewRole wnRole = new WindowNewRole { Title = "Редактирование должности" };
                    Role role = SelectedRole;
                    Role tempRole = role.ShallowCopy();
                    wnRole.DataContext = tempRole;

                    if (wnRole.ShowDialog() == true)
                    {
                        role.NameRole = tempRole.NameRole;
                        SaveChanges(ListRole); // <-- СОХРАНЯЕМ В ФАЙЛ JSON!
                    }
                },
                (obj) => SelectedRole != null && ListRole.Count > 0));
            }
        }

        // КОМАНДА 3: УДАЛИТЬ ДОЛЖНОСТЬ
        private RelayCommand deleteRole;
        public RelayCommand DeleteRole
        {
            get
            {
                return deleteRole ?? (deleteRole = new RelayCommand(obj =>
                {
                    Role role = SelectedRole;
                    MessageBoxResult result = MessageBox.Show(
                        "Удалить данные по должности: " + role.NameRole + "?",
                        "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);

                    if (result == MessageBoxResult.OK)
                    {
                        ListRole.Remove(role);
                        SaveChanges(ListRole); // <-- СОХРАНЯЕМ В ФАЙЛ JSON!
                    }
                },
                (obj) => SelectedRole != null && ListRole.Count > 0));
            }
        }

        // Уведомление об изменении свойств (для SelectedRole)
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}