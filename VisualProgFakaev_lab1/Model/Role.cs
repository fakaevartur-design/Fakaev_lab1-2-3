using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace VisualProgFakaev_lab1.Model
{
    /// <summary>
    /// Класс должность сотрудника
    /// </summary>
    public class Role : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string nameRole;
        public string NameRole
        {
            get => nameRole;
            set
            {
                nameRole = value;
                OnPropertyChanged(nameof(NameRole));
            }
        }

        public Role()
        {
            this.Persons = new HashSet<Person>();
        }

        public Role(int id, string nameRole) : this()
        {
            this.Id = id;
            this.NameRole = nameRole;
        }

        public Role ShallowCopy()
        {
            return (Role)this.MemberwiseClone();
        }

        /// <summary>
        /// Коллекция Persons для связи с классом Person
        /// </summary>
        public virtual ICollection<Person> Persons { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
