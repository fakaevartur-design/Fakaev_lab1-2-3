using VisualProgFakaev_lab1.Model;

namespace VisualProgFakaev_lab1.Helper
{
    // Помощник для поиска сотрудника Id
    public class FindPerson
    {
        private int id;

        public FindPerson(int id)
        {
            this.id = id;
        }

        // Проверка Id сотрудника
        public bool PersonPredicate(Person person)
        {
            return person.Id == id;
        }
    }
}