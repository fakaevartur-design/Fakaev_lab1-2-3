using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using VisualProgFakaev_lab1.Helper;
using VisualProgFakaev_lab1.Model;
using VisualProgFakaev_lab1.View;

namespace VisualProgFakaev_lab1.ViewModel
{
    public class RoleViewModel : INotifyPropertyChanged
    {
        // Список должностей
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

        // Общий доступ к списку ролей (для ComboBox в сотрудниках)
        public static ObservableCollection<Role> Roles => listRole ?? (listRole = new RoleViewModel().GetRoles());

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

        public RoleViewModel()
        {
            ListRole = GetRoles();
        }

        // Загрузка должностей из базы данных с помощью Entity Framework
        public ObservableCollection<Role> GetRoles()
        {
            try
            {
                using (var context = new CompanyEntities())
                {
                    var query = from role in context.Roles
                                orderby role.NameRole
                                select role;
                    return new ObservableCollection<Role>(query.ToList());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе данных:\n" + ex.Message, "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
                return new ObservableCollection<Role>();
            }
        }

        // КОМАНДА 1: ДОБАВИТЬ ДОЛЖНОСТЬ
        private RelayCommand addRole;
        public RelayCommand AddRole
        {
            get
            {
                return addRole ?? (addRole = new RelayCommand(obj =>
                {
                    Role newRole = new Role();
                    WindowNewRole wnRole = new WindowNewRole
                    {
                        Title = "Новая должность",
                        DataContext = newRole
                    };

                    if (wnRole.ShowDialog() == true)
                    {
                        using (var context = new CompanyEntities())
                        {
                            try
                            {
                                context.Roles.Add(newRole);
                                context.SaveChanges();

                                ListRole.Clear();
                                foreach (var r in GetRoles()) ListRole.Add(r);
                                SelectedRole = newRole;
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("\nОшибка добавления данных!\n" + ex.Message, "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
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
                    Role editRole = SelectedRole;
                    Role tempRole = editRole.ShallowCopy();

                    WindowNewRole wnRole = new WindowNewRole
                    {
                        Title = "Редактирование должности",
                        DataContext = tempRole
                    };

                    if (wnRole.ShowDialog() == true)
                    {
                        using (var context = new CompanyEntities())
                        {
                            Role role = context.Roles.Find(editRole.Id);
                            if (role != null)
                            {
                                if (role.NameRole != tempRole.NameRole)
                                {
                                    role.NameRole = tempRole.NameRole.Trim();
                                }

                                try
                                {
                                    context.SaveChanges();
                                    ListRole.Clear();
                                    foreach (var r in GetRoles()) ListRole.Add(r);
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show("\nОшибка редактирования данных!\n" + ex.Message, "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                            }
                        }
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
                    using (var context = new CompanyEntities())
                    {
                        Role delRole = context.Roles.Find(role.Id);
                        if (delRole != null)
                        {
                            MessageBoxResult result = MessageBox.Show(
                                "Удалить данные по должности: " + delRole.NameRole + "?",
                                "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);

                            if (result == MessageBoxResult.OK)
                            {
                                try
                                {
                                    context.Roles.Remove(delRole);
                                    context.SaveChanges();
                                    ListRole.Remove(role);
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show("\nОшибка удаления данных!\n" + ex.Message, "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                            }
                        }
                    }
                },
                (obj) => SelectedRole != null && ListRole.Count > 0));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
