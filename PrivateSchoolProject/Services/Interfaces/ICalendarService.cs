using PrivateSchoolProject.Models;
using System.Collections.Generic;

namespace PrivateSchoolProject.Services.Interfaces
{
    public interface ICalendarService
    {
        IEnumerable<CalendarItem> GetFullSchedule();
    }
}