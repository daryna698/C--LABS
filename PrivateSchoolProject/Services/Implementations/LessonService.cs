using PrivateSchoolProject.Models;
using PrivateSchoolProject.Repositories.Interfaces;
using PrivateSchoolProject.Services.Interfaces;
using System.Collections.Generic;

namespace PrivateSchoolProject.Services.Implementations
{
    public class LessonService : ILessonService
    {
        private readonly ILessonRepository _lessonRepository;

        public LessonService(ILessonRepository lessonRepository)
        {
            _lessonRepository = lessonRepository;
        }

        public IEnumerable<Lesson> GetAllLessons()
        {
            return _lessonRepository.GetAll();
        }

        public void ScheduleLesson(Lesson lesson)
        {
            _lessonRepository.Add(lesson);
        }

        public void UpdateLesson(Lesson lesson)
        {
            _lessonRepository.Update(lesson);
        }

        public void CancelLesson(int id)
        {
            _lessonRepository.Delete(id);
        }
    }
}