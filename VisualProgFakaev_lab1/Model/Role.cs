using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace VisualProgFakaev_lab1.Model
{
    public class Role
    {
        // Номер должностиp
        public int Id { get; set; }

        // Название должности
        public string NameRole { get; set; }

        // Пустой конструктор
        public Role() { }

        // Конструктор, чтобы быстро заполнить данные
        public Role(int id, string nameRole)
        {
            this.Id = id;
            this.NameRole = nameRole;
        }
        public Role ShallowCopy()
        {
            return (Role)this.MemberwiseClone();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName]
            string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new
            PropertyChangedEventArgs(propertyName));
        }
    }
}