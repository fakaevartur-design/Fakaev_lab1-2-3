using VisualProgFakaev_lab1.Model;

namespace VisualProgFakaev_lab1.Helper
{
    // Помощник для поиска должности по Id
    public class FindRole
    {
        private int id;

        // Запоминаем, какой Id мы ищем
        public FindRole(int id)
        {
            this.id = id;
        }

        // Проверка Id должности
        public bool RolePredicate(Role role)
        {
            return role.Id == id;
        }
    }
}