using PrivateSchoolProject.Context;
using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;

namespace PrivateSchoolProject.Repositories.Implementations
{
    public class EventRepository : BaseRepository<Event>, IEventRepository
    {
        public EventRepository(SchoolDbContext context) : base(context) { }
        // Тут використовуємо стандартний GetAll з BaseRepository
    }
}