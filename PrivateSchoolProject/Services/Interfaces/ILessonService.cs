using PrivateSchoolProject.Models;
using System.Collections.Generic;

namespace PrivateSchoolProject.Services.Interfaces
{
    public interface ILessonService
    {
        IEnumerable<Lesson> GetAllLessons();
        void ScheduleLesson(Lesson lesson);
        void UpdateLesson(Lesson lesson);
        void CancelLesson(int id);
    }
}