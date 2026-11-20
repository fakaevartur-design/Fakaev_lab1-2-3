using System.Data.Entity;
using VisualProgFakaev_lab1.Model;

namespace VisualProgFakaev_lab1
{
    public class CompanyEntities : DbContext
    {
        // Контекст настроен для использования строки подключения "CompanyEntities" из App.config
        public CompanyEntities() : base("name=CompanyEntities")
        {
        }

        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<Person> Persons { get; set; }
    }
}
