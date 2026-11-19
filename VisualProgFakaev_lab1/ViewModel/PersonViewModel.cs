using System;
using System.Collections.Generic;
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
    public class PersonViewModel : INotifyPropertyChanged
    {
        // 1. ДВЕ КОЛЛЕКЦИИ:
        // База данных (хранит число RoleId)
        private static ObservableCollection<Person> listPerson;
        public ObservableCollection<Person> ListPerson
        {
            get => listPerson;
            set
            {
                listPerson = value;
                OnPropertyChanged(nameof(ListPerson));
            }
        }

        // Коллекция для экрана (хранит текст RoleName)
        private static ObservableCollection<PersonDPO> listPersonDpo;
        public ObservableCollection<PersonDPO> ListPersonDpo
        {
            get => listPersonDpo;
            set
            {
                listPersonDpo = value;
                OnPropertyChanged(nameof(ListPersonDpo));
            }
        }

        // 2. СТАТИЧЕСКИЙ КОНСТРУКТОР: начальные тестовые данные
        static PersonViewModel()
        {
            listPerson = new ObservableCollection<Person>
                {
                    new Person { Id = 1, RoleId = 1, FirstName = "Иван", LastName = "Иванов", Birthday = new DateTime(1980, 02, 28) },
                    new Person { Id = 2, RoleId = 2, FirstName = "Петр", LastName = "Петров", Birthday = new DateTime(1981, 03, 20) },
                    new Person { Id = 3, RoleId = 3, FirstName = "Виктор", LastName = "Викторов", Birthday = new DateTime(1982, 04, 15) },
                    new Person { Id = 4, RoleId = 3, FirstName = "Сидор", LastName = "Сидоров", Birthday = new DateTime(1983, 05, 10) }
                };

            // Превращаем Person в PersonDPO для показа на экране
            listPersonDpo = new ObservableCollection<PersonDPO>();
            foreach (var person in listPerson)
            {
                // Ищем название роли по её Id с помощью нашего FindRole:
                FindRole finder = new FindRole(person.RoleId);
                List<Role> roles = RoleViewModel.Roles.ToList();
                Role foundRole = roles.Find(finder.RolePredicate);

                string roleName = foundRole != null ? foundRole.NameRole : "Не указана";

                listPersonDpo.Add(new PersonDPO
                {
                    Id = person.Id,
                    RoleName = roleName,
                    FirstName = person.FirstName,
                    LastName = person.LastName,
                    Birthday = person.Birthday
                });
            }
        }

        public PersonViewModel() { }

        // 3. Выделенный сотрудник в таблице
        private PersonDPO selectedPersonDpo;
        public PersonDPO SelectedPersonDpo
        {
            get => selectedPersonDpo;
            set
            {
                selectedPersonDpo = value;
                OnPropertyChanged(nameof(SelectedPersonDpo));
            }
        }

        // 4. Поиск максимального Id
        public int MaxId()
        {
            int max = 0;
            foreach (var p in listPerson)
            {
                if (max < p.Id) max = p.Id;
            }
            return max;
        }

        // КОМАНДЫ (КНОПКИ)

        // КОМАНДА 1: ДОБАВИТЬ СОТРУДНИКА
        private RelayCommand addPerson;
        public RelayCommand AddPerson
        {
            get
            {
                return addPerson ?? (addPerson = new RelayCommand(obj =>
                {
                    WindowNewEmployee wnPerson = new WindowNewEmployee
                    {
                        Title = "Новый сотрудник"
                    };

                    int newId = MaxId() + 1;
                    PersonDPO per = new PersonDPO
                    {
                        Id = newId,
                        Birthday = DateTime.Now
                    };

                    wnPerson.DataContext = per;
                    // Заполняем выпадающий список должностями из RoleViewModel:
                    wnPerson.CbRole.ItemsSource = RoleViewModel.Roles;
                    if (RoleViewModel.Roles.Count > 0)
                    {
                        wnPerson.CbRole.SelectedIndex = 0;
                    }

                    if (wnPerson.ShowDialog() == true)
                    {
                        Role selectedRole = (Role)wnPerson.CbRole.SelectedItem;
                        per.RoleName = selectedRole.NameRole;

                        // Добавляем в коллекцию для экрана:
                        ListPersonDpo.Add(per);

                        // И синхронно добавляем в базу:
                        Person p = new Person(per.Id, selectedRole.Id, per.FirstName, per.LastName, per.Birthday);
                        ListPerson.Add(p);

                        SelectedPersonDpo = per;
                    }
                }));
            }
        }

        // КОМАНДА 2: РЕДАКТИРОВАТЬ СОТРУДНИКА
        private RelayCommand editPerson;
        public RelayCommand EditPerson
        {
            get
            {
                return editPerson ?? (editPerson = new RelayCommand(obj =>
                {
                    WindowNewEmployee wnPerson = new WindowNewEmployee
                    {
                        Title = "Редактирование данных сотрудника"
                    };

                    // Делаем клон-черновик:
                    PersonDPO tempPerson = SelectedPersonDpo.ShallowCopy();
                    wnPerson.DataContext = tempPerson;
                    wnPerson.CbRole.ItemsSource = RoleViewModel.Roles;

                    // Выбираем в выпадающем списке текущую роль сотрудника:
                    foreach (Role r in RoleViewModel.Roles)
                    {
                        if (r.NameRole == tempPerson.RoleName)
                        {
                            wnPerson.CbRole.SelectedItem = r;
                            break;
                        }
                    }

                    if (wnPerson.ShowDialog() == true)
                    {
                        Role selectedRole = (Role)wnPerson.CbRole.SelectedItem;

                        // 1. Обновляем экранную модель:
                        SelectedPersonDpo.RoleName = selectedRole.NameRole;
                        SelectedPersonDpo.FirstName = tempPerson.FirstName;
                        SelectedPersonDpo.LastName = tempPerson.LastName;
                        SelectedPersonDpo.Birthday = tempPerson.Birthday;

                        // 2. Обновляем базовую модель:
                        FindPerson finder = new FindPerson(SelectedPersonDpo.Id);
                        Person p = ListPerson.ToList().Find(finder.PersonPredicate);
                        if (p != null)
                        {
                            p.RoleId = selectedRole.Id;
                            p.FirstName = tempPerson.FirstName;
                            p.LastName = tempPerson.LastName;
                            p.Birthday = tempPerson.Birthday;
                        }
                    }
                },
                (obj) => SelectedPersonDpo != null && ListPersonDpo.Count > 0));
            }
        }

        // КОМАНДА 3: УДАЛИТЬ СОТРУДНИКА
        private RelayCommand deletePerson;
        public RelayCommand DeletePerson
        {
            get
            {
                return deletePerson ?? (deletePerson = new RelayCommand(obj =>
                {
                    PersonDPO person = SelectedPersonDpo;
                    MessageBoxResult result = MessageBox.Show(
                        "Удалить данные по сотруднику:\n" + person.LastName + " " + person.FirstName + "?",
                        "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);

                    if (result == MessageBoxResult.OK)
                    {
                        // Удаляем с экрана:
                        ListPersonDpo.Remove(person);

                        // Удаляем из базы:
                        FindPerson finder = new FindPerson(person.Id);
                        Person p = ListPerson.ToList().Find(finder.PersonPredicate);
                        if (p != null)
                        {
                            ListPerson.Remove(p);
                        }
                    }
                },
                (obj) => SelectedPersonDpo != null && ListPersonDpo.Count > 0));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}