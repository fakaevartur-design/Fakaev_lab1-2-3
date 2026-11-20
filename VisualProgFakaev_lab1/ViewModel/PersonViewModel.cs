using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.Entity;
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
        // Коллекция сотрудников из базы данных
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

        // Выбранный сотрудник в таблице
        private Person selectedPerson;
        public Person SelectedPerson
        {
            get => selectedPerson;
            set
            {
                selectedPerson = value;
                OnPropertyChanged(nameof(SelectedPerson));
            }
        }

        public PersonViewModel()
        {
            ListPerson = GetPersons();
        }

        // Загрузка сотрудников из БД (Include("Role") сразу подгружает связанную должность)
        public ObservableCollection<Person> GetPersons()
        {
            try
            {
                using (var context = new CompanyEntities())
                {
                    var query = context.Persons.Include(p => p.Role).OrderBy(p => p.LastName).ThenBy(p => p.FirstName);
                    return new ObservableCollection<Person>(query.ToList());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе данных:\n" + ex.Message, "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
                return new ObservableCollection<Person>();
            }
        }

        // КОМАНДА 1: ДОБАВИТЬ СОТРУДНИКА
        private RelayCommand addPerson;
        public RelayCommand AddPerson
        {
            get
            {
                return addPerson ?? (addPerson = new RelayCommand(obj =>
                {
                    Person newPerson = new Person
                    {
                        Birthday = DateTime.Now
                    };

                    WindowNewEmployee wnPerson = new WindowNewEmployee
                    {
                        Title = "Новый сотрудник",
                        DataContext = newPerson
                    };

                    wnPerson.CbRole.ItemsSource = RoleViewModel.Roles;
                    if (RoleViewModel.Roles != null && RoleViewModel.Roles.Count > 0)
                    {
                        wnPerson.CbRole.SelectedIndex = 0;
                    }

                    if (wnPerson.ShowDialog() == true)
                    {
                        using (var context = new CompanyEntities())
                        {
                            try
                            {
                                context.Persons.Add(newPerson);
                                context.SaveChanges();

                                ListPerson.Clear();
                                foreach (var p in GetPersons()) ListPerson.Add(p);
                                SelectedPerson = newPerson;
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

        // КОМАНДА 2: РЕДАКТИРОВАТЬ СОТРУДНИКА
        private RelayCommand editPerson;
        public RelayCommand EditPerson
        {
            get
            {
                return editPerson ?? (editPerson = new RelayCommand(obj =>
                {
                    Person editPerson = SelectedPerson;
                    Person tempPerson = editPerson.ShallowCopy();

                    WindowNewEmployee wnPerson = new WindowNewEmployee
                    {
                        Title = "Редактирование данных сотрудника",
                        DataContext = tempPerson
                    };

                    wnPerson.CbRole.ItemsSource = RoleViewModel.Roles;
                    wnPerson.CbRole.SelectedValue = tempPerson.RoleId;

                    if (wnPerson.ShowDialog() == true)
                    {
                        using (var context = new CompanyEntities())
                        {
                            Person person = context.Persons.Find(editPerson.Id);
                            if (person != null)
                            {
                                if (person.RoleId != tempPerson.RoleId) person.RoleId = tempPerson.RoleId;
                                if (person.FirstName != tempPerson.FirstName) person.FirstName = tempPerson.FirstName;
                                if (person.LastName != tempPerson.LastName) person.LastName = tempPerson.LastName;
                                if (person.Birthday != tempPerson.Birthday) person.Birthday = tempPerson.Birthday;

                                try
                                {
                                    context.SaveChanges();
                                    ListPerson.Clear();
                                    foreach (var p in GetPersons()) ListPerson.Add(p);
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show("\nОшибка редактирования данных!\n" + ex.Message, "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                            }
                        }
                    }
                },
                (obj) => SelectedPerson != null && ListPerson.Count > 0));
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
                    Person delPerson = SelectedPerson;
                    using (var context = new CompanyEntities())
                    {
                        Person person = context.Persons.Find(delPerson.Id);
                        if (person != null)
                        {
                            MessageBoxResult result = MessageBox.Show(
                                "Удалить данные по сотруднику:\n" + person.LastName + " " + person.FirstName + "?",
                                "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);

                            if (result == MessageBoxResult.OK)
                            {
                                try
                                {
                                    context.Persons.Remove(person);
                                    context.SaveChanges();
                                    ListPerson.Remove(delPerson);
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show("\nОшибка удаления данных!\n" + ex.Message, "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                            }
                        }
                    }
                },
                (obj) => SelectedPerson != null && ListPerson.Count > 0));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
