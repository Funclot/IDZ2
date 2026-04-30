using IDZ2.Models;

namespace IDZ2.Repositories
{
    public class InMemoryEventRepository : IEventRepository
    {
        private readonly List<Event> _events;
        private int _nextId = 1;

        public InMemoryEventRepository()
        {
            _events = new List<Event>();
            SeedData();
        }

        private void SeedData()
        {
            // Тестовые данные (минимум 3 записи)
            Add(new Event
            {
                Title = "Конференция ASP.NET Core",
                Description = "Ежегодная конференция для разработчиков на ASP.NET Core",
                Location = "Москва, Крокус Экспо",
                StartDate = DateTime.Now.AddDays(30),
                EndDate = DateTime.Now.AddDays(31),
                MaxParticipants = 500,
                Price = 5000,
                Category = "Конференция"
            });

            Add(new Event
            {
                Title = "Хакатон AI Challenge",
                Description = "Соревнование по созданию решений с использованием искусственного интеллекта",
                Location = "Санкт-Петербург, Коворкинг 'Точка Кипения'",
                StartDate = DateTime.Now.AddDays(14),
                EndDate = DateTime.Now.AddDays(16),
                MaxParticipants = 200,
                Price = 0,
                Category = "Хакатон"
            });

            Add(new Event
            {
                Title = "Вебинар по Entity Framework",
                Description = "Бесплатный онлайн-вебинар: от основ до продвинутых техник",
                Location = "Онлайн (Zoom)",
                StartDate = DateTime.Now.AddDays(7),
                EndDate = DateTime.Now.AddDays(7).AddHours(2),
                MaxParticipants = 1000,
                Price = 0,
                Category = "Вебинар"
            });
        }

        public IEnumerable<Event> GetAll() => _events.OrderBy(e => e.StartDate);

        public Event? GetById(int id) => _events.FirstOrDefault(e => e.Id == id);

        public void Add(Event eventItem)
        {
            eventItem.Id = _nextId++;
            _events.Add(eventItem);
        }

        public void Update(Event eventItem)
        {
            var existing = GetById(eventItem.Id);
            if (existing != null)
            {
                existing.Title = eventItem.Title;
                existing.Description = eventItem.Description;
                existing.Location = eventItem.Location;
                existing.StartDate = eventItem.StartDate;
                existing.EndDate = eventItem.EndDate;
                existing.MaxParticipants = eventItem.MaxParticipants;
                existing.Price = eventItem.Price;
                existing.Category = eventItem.Category;
            }
        }

        public void Delete(int id)
        {
            var eventItem = GetById(id);
            if (eventItem != null)
                _events.Remove(eventItem);
        }

        public IEnumerable<Event> GetByCategory(string category) =>
            _events.Where(e => e.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

        public IEnumerable<Event> GetUpcomingEvents() =>
            _events.Where(e => e.StartDate > DateTime.Now).OrderBy(e => e.StartDate);

        public IEnumerable<Event> GetFreeEvents() =>
            _events.Where(e => e.Price == 0);
    }
}