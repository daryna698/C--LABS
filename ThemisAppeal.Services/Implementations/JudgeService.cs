using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ThemisAppeal.Domain.Entities;
using ThemisAppeal.Domain.Enums;
using ThemisAppeal.Repositories.Interfaces;
using ThemisAppeal.Services.Interfaces;

namespace ThemisAppeal.Services.Implementations
{
    public class JudgeService : IJudgeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public JudgeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // 1. Отримати всіх суддів
        public async Task<IEnumerable<Judge>> GetAllJudgesAsync()
        {
            return await _unitOfWork.Judges.GetAllAsync();
        }

        // 2. Новий метод: Знайти найкращого суддю за ID категорії (для кнопки "Авто")
        public async Task<Judge> GetBestJudgeForCategoryAsync(int categoryId)
        {
            // А. Отримуємо категорію
            var category = await _unitOfWork.CaseCategories.GetByIdAsync(categoryId);
            if (category == null)
                throw new Exception("Категорія справи не знайдена");

            // Б. Беремо всіх суддів
            var allJudges = await _unitOfWork.Judges.GetAllAsync();

            // В. Фільтруємо тих, хто підходить за спеціалізацією
            var suitableJudges = allJudges
                .Where(j => j.Specialization == category.Type)
                .ToList();

            if (!suitableJudges.Any())
                return null; // Якщо нікого не знайшли

            // Г. Сортуємо: хто має найменше активних справ
            var bestJudge = suitableJudges
                .OrderBy(j => j.Cases?.Count(c => c.Status != CaseStatus.Closed) ?? 0)
                .FirstOrDefault();

            return bestJudge;
        }

        public async Task<Judge> FindBestJudgeForCaseAsync(LegalCase legalCase)
        {
            return await GetBestJudgeForCategoryAsync(legalCase.CategoryId);
        }

        public async Task<IEnumerable<LegalCase>> GetAllCasesAsync()
        {
            return await _unitOfWork.LegalCases.GetAllAsync();
        }
    }
}