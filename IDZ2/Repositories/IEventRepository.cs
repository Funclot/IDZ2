using IDZ2.Models;

namespace IDZ2.Repositories
{
    public interface IEventRepository
    {
        // Базовые CRUD
        IEnumerable<Event> GetAll();
        Event? GetById(int id);
        void Add(Event eventItem);
        void Update(Event eventItem);
        void Delete(int id);

        // Дополнительные методы для фильтрации
        IEnumerable<Event> GetByCategory(string category);
        IEnumerable<Event> GetUpcomingEvents(); // предстоящие мероприятия
        IEnumerable<Event> GetFreeEvents();     // бесплатные мероприятия
    }
}