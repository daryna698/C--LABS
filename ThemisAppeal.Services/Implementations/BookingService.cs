using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ThemisAppeal.Data; 
using ThemisAppeal.Domain.Entities;
using ThemisAppeal.Repositories.Interfaces;
using ThemisAppeal.Services.Interfaces;

namespace ThemisAppeal.Services.Implementations
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        // 1. Додаємо оголошення Factory
        private readonly IDbContextFactory<ThemisContext> _contextFactory;

        // 2. Додаємо Factory в конструктор
        public BookingService(IUnitOfWork unitOfWork, IDbContextFactory<ThemisContext> contextFactory)
        {
            _unitOfWork = unitOfWork;
            _contextFactory = contextFactory;
        }

        public async Task<IEnumerable<Courtroom>> GetAllCourtroomsAsync()
        {
            return await _unitOfWork.Courtrooms.GetAllAsync();
        }

        public async Task ScheduleHearingAsync(Hearing hearing)
        {
            // Викликаємо твій метод створення
            await CreateHearingAsync(hearing);
        }

        public async Task<bool> IsCourtroomAvailableAsync(int courtroomId, DateTime start, int durationMinutes)
        {
            var end = start.AddMinutes(durationMinutes);
            var allHearings = await _unitOfWork.Hearings.GetAllAsync();

            bool hasConflict = allHearings.Any(h =>
                h.CourtroomId == courtroomId &&
                start < h.EndTime &&
                end > h.StartTime);

            return !hasConflict;
        }

        public async Task CreateHearingAsync(Hearing hearing)
        {
            int duration = (int)(hearing.EndTime - hearing.StartTime).TotalMinutes;

            // Якщо тривалість 0 або менше (помилка вибору часу), ставимо мінімум 30 хв
            if (duration <= 0) duration = 30;

            bool isFree = await IsCourtroomAvailableAsync(hearing.CourtroomId, hearing.StartTime, duration);

            if (!isFree)
            {
                throw new InvalidOperationException("Цей зал вже зайнятий на вибраний час!");
            }

            await _unitOfWork.Hearings.AddAsync(hearing);
            await _unitOfWork.SaveAsync();
        }

        // 3. Тепер цей метод працюватиме, бо _contextFactory існує
        public async Task<List<Hearing>> GetAllHearingsAsync()
        {
            using (var context = _contextFactory.CreateDbContext())
            {
                return await context.Hearings
                    .Include(h => h.LegalCase)
                    .Include(h => h.Courtroom)
                    .OrderByDescending(h => h.StartTime)
                    .ToListAsync();
            }
        }
    }
}