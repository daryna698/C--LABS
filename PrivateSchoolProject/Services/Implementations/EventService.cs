using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using PrivateSchoolProject.Services.Interfaces;
using System.Collections.Generic;

namespace PrivateSchoolProject.Services.Implementations
{
    public class EventService : IEventService
    {
        private readonly IEventRepository _eventRepository;

        public EventService(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        public IEnumerable<Event> GetAllEvents()
        {
            return _eventRepository.GetAll();
        }

        public void CreateEvent(Event ev)
        {
            _eventRepository.Add(ev);
        }

        public void UpdateEvent(Event ev)
        {
            _eventRepository.Update(ev);
        }

        public void DeleteEvent(int id)
        {
            _eventRepository.Delete(id);
        }
    }
}