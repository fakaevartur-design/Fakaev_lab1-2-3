using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Newtonsoft.Json;
using VisualProgFakaev_lab1.Helper;
using VisualProgFakaev_lab1.Model;
using VisualProgFakaev_lab1.View;

namespace VisualProgFakaev_lab1.ViewModel
{
    public class PersonViewModel : INotifyPropertyChanged
    {
        // 1. Путь к файлу PersonData.json (сохраняем в проект для отображения в Visual Studio и дублируем в bin\Debug)
        private static string GetFilePath()
        {
            string projectPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\DataModels\PersonData.json"));
            if (File.Exists(projectPath)) return projectPath;
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"DataModels\PersonData.json");
        }
        private readonly string path = GetFilePath();

        public string Error { get; set; }
        private string _jsonPersons = string.Empty;

        // Настройки для сериализации/десериализации формата даты "dd.MM.yyyy"
        private readonly JsonSerializerSettings jsonSettings = new JsonSerializerSettings
        {
            DateFormatString = "dd.MM.yyyy",
            Formatting = Formatting.Indented
        };

        // 2. ДВЕ КОЛЛЕКЦИИ:
        // Базовая коллекция (хранит Id, RoleId, FirstName, LastName, Birthday)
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

        // Коллекция для экрана DPO (хранит текстовое название RoleName)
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

        // 4. Конструктор: загрузка из JSON и формирование списка для экрана
        public PersonViewModel()
        {
            ListPerson = LoadPerson();
            ListPersonDpo = GetListPersonDpo();
        }

        // Чтение из JSON (Десериализация)
        public ObservableCollection<Person> LoadPerson()
        {
            try
            {
                if (File.Exists(path))
                {
                    _jsonPersons = File.ReadAllText(path);
                    if (!string.IsNullOrEmpty(_jsonPersons))
                    {
                        listPerson = JsonConvert.DeserializeObject<ObservableCollection<Person>>(_jsonPersons, jsonSettings);
                        return listPerson;
                    }
                }
            }
            catch (Exception ex)
            {
                Error = "Ошибка чтения JSON: " + ex.Message;
            }

            return new ObservableCollection<Person>();
        }

        // Формирование экранной коллекции PersonDPO по данным Person и ролям
        public ObservableCollection<PersonDPO> GetListPersonDpo()
        {
            var dpos = new ObservableCollection<PersonDPO>();
            if (listPerson != null)
            {
                foreach (var person in listPerson)
                {
                    FindRole finder = new FindRole(person.RoleId);
                    List<Role> roles = RoleViewModel.Roles != null ? RoleViewModel.Roles.ToList() : new List<Role>();
                    Role foundRole = roles.Find(finder.RolePredicate);

                    string roleName = foundRole != null ? foundRole.NameRole : "Не указана";

                    dpos.Add(new PersonDPO
                    {
                        Id = person.Id,
                        RoleName = roleName,
                        FirstName = person.FirstName,
                        LastName = person.LastName,
                        Birthday = person.Birthday
                    });
                }
            }
            return dpos;
        }

        // Запись в JSON (Сериализация)
        private void SaveChanges(ObservableCollection<Person> persons)
        {
            try
            {
                var jsonPerson = JsonConvert.SerializeObject(persons, jsonSettings);
                File.WriteAllText(path, jsonPerson);

                // Синхронизируем с bin\Debug
                string binPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"DataModels\PersonData.json");
                if (path != binPath && File.Exists(binPath))
                {
                    File.WriteAllText(binPath, jsonPerson);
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
            if (listPerson != null)
            {
                foreach (var p in listPerson)
                {
                    if (max < p.Id) max = p.Id;
                }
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
                    wnPerson.CbRole.ItemsSource = RoleViewModel.Roles;
                    if (RoleViewModel.Roles != null && RoleViewModel.Roles.Count > 0)
                    {
                        wnPerson.CbRole.SelectedIndex = 0;
                    }

                    if (wnPerson.ShowDialog() == true)
                    {
                        Role selectedRole = (Role)wnPerson.CbRole.SelectedItem;
                        per.RoleName = selectedRole != null ? selectedRole.NameRole : "Не указана";

                        // Добавляем в коллекцию для экрана:
                        ListPersonDpo.Add(per);

                        // И синхронно добавляем в базовый список:
                        Person p = new Person(per.Id, selectedRole != null ? selectedRole.Id : 0, per.FirstName, per.LastName, per.Birthday);
                        ListPerson.Add(p);

                        // Сохраняем в JSON-файл:
                        SaveChanges(ListPerson);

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
                    if (RoleViewModel.Roles != null)
                    {
                        foreach (Role r in RoleViewModel.Roles)
                        {
                            if (r.NameRole == tempPerson.RoleName)
                            {
                                wnPerson.CbRole.SelectedItem = r;
                                break;
                            }
                        }
                    }

                    if (wnPerson.ShowDialog() == true)
                    {
                        Role selectedRole = (Role)wnPerson.CbRole.SelectedItem;

                        // 1. Обновляем экранную модель:
                        SelectedPersonDpo.RoleName = selectedRole != null ? selectedRole.NameRole : "Не указана";
                        SelectedPersonDpo.FirstName = tempPerson.FirstName;
                        SelectedPersonDpo.LastName = tempPerson.LastName;
                        SelectedPersonDpo.Birthday = tempPerson.Birthday;

                        // 2. Обновляем базовую модель:
                        FindPerson finder = new FindPerson(SelectedPersonDpo.Id);
                        Person p = ListPerson.ToList().Find(finder.PersonPredicate);
                        if (p != null)
                        {
                            p.RoleId = selectedRole != null ? selectedRole.Id : 0;
                            p.FirstName = tempPerson.FirstName;
                            p.LastName = tempPerson.LastName;
                            p.Birthday = tempPerson.Birthday;
                        }

                        // 3. Сохраняем в JSON-файл:
                        SaveChanges(ListPerson);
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

                        // Сохраняем в JSON-файл:
                        SaveChanges(ListPerson);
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
