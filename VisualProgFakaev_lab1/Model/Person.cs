using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace VisualProgFakaev_lab1.Model
{
    /// <summary>
    /// Класс сотрудник
    /// </summary>
    public class Person : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private int roleId;
        public int RoleId
        {
            get => roleId;
            set
            {
                roleId = value;
                OnPropertyChanged(nameof(RoleId));
            }
        }

        private string firstName;
        public string FirstName
        {
            get => firstName;
            set
            {
                firstName = value;
                OnPropertyChanged(nameof(FirstName));
            }
        }

        private string lastName;
        public string LastName
        {
            get => lastName;
            set
            {
                lastName = value;
                OnPropertyChanged(nameof(LastName));
            }
        }

        private DateTime birthday;
        public DateTime Birthday
        {
            get => birthday;
            set
            {
                birthday = value;
                OnPropertyChanged(nameof(Birthday));
            }
        }

        private Role role;
        /// <summary>
        /// Класс должности для связи с сущностью Role
        /// </summary>
        public virtual Role Role
        {
            get => role;
            set
            {
                role = value;
                OnPropertyChanged(nameof(Role));
            }
        }

        public Person() { }

        public Person(int id, int roleId, string firstName, string lastName, DateTime birthday)
        {
            this.Id = id;
            this.RoleId = roleId;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Birthday = birthday;
        }

        public Person ShallowCopy()
        {
            return (Person)this.MemberwiseClone();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
