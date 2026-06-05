using System;
using System.Collections.Generic; // Для IEnumerable
using System.Threading.Tasks;
using ThemisAppeal.Domain.Entities;

namespace ThemisAppeal.Services.Interfaces
{
    public interface IBookingService
    {
        // Перевірка (вже була)
        Task<bool> IsCourtroomAvailableAsync(int courtroomId, DateTime start, int durationMinutes);

        // 1. Отримати список залів (щоб вибрати у вікні)
        Task<IEnumerable<Courtroom>> GetAllCourtroomsAsync();

        // 2. Створити засідання
        Task CreateHearingAsync(Hearing hearing);
        Task<List<Hearing>> GetAllHearingsAsync();
    }
}