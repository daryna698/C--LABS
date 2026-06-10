using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using PrivateSchoolProject.Services.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace PrivateSchoolProject.Services.Implementations
{
    public class CalendarService : ICalendarService
    {
        private readonly IAssessmentRepository _assessmentRepo;
        private readonly IEventRepository _eventRepo;

        public CalendarService(IAssessmentRepository assessmentRepo, IEventRepository eventRepo)
        {
            _assessmentRepo = assessmentRepo;
            _eventRepo = eventRepo;
        }

        public IEnumerable<CalendarItem> GetFullSchedule()
        {
            var calendar = new List<CalendarItem>();

            // 1. Контрольні та Завдання
            var assessments = _assessmentRepo?.GetAll() ?? new List<Assessment>();

            foreach (var a in assessments)
            {
                // Визначаємо колір
                string color = "Black";
                if (a.Type == "Екзамен" || a.Type == "Контрольна робота") color = "#D32F2F"; // Червоний
                else if (a.Type == "Лабораторна") color = "#1976D2"; // Синій
                else color = "#388E3C"; // Зелений

                // === ОСЬ ТУТ МАГІЯ: Додаємо назву класу ===
                string subjectInfo = a.Subject != null ? a.Subject.SubjectName : "Інше";
                string classInfo = a.Class != null ? $" ({a.Class.ClassName})" : " (Всі)";

                calendar.Add(new CalendarItem
                {
                    Date = a.Deadline,
                    Time = a.Deadline.ToString("ddd"),
                    Title = a.Title,
                    Type = a.Type,
                    Description = subjectInfo + classInfo, // <--- "Алгебра (10-А)"
                    Color = color
                });
            }

            // 2. Події
            var events = _eventRepo?.GetAll() ?? new List<Event>();
            foreach (var e in events)
            {
                calendar.Add(new CalendarItem
                {
                    Date = e.DateStart,
                    Time = e.DateStart.ToString("HH:mm"),
                    Title = e.EventName,
                    Type = "Подія",
                    Description = e.EventType ?? "Загальне",
                    Color = "#FF9800"
                });
            }

            return calendar.OrderBy(x => x.Date).ToList();
        }
    }
}