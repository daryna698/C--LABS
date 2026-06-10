using PrivateSchoolProject.Models;
using System.Collections.Generic;

namespace PrivateSchoolProject.Services.Interfaces
{
    public interface IEventService
    {
        IEnumerable<Event> GetAllEvents();
        void CreateEvent(Event ev);
        void UpdateEvent(Event ev);
        void DeleteEvent(int id);
    }
}