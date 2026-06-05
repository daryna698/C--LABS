using ThemisAppeal.Domain.Entities;

namespace ThemisAppeal.Services.Interfaces
{
    public interface IJudgeService
    {
        // Метод, який знайде ідеального суддю для справи
        Task<Judge> FindBestJudgeForCaseAsync(LegalCase legalCase);
        Task<IEnumerable<LegalCase>> GetAllCasesAsync();
        Task<IEnumerable<Judge>> GetAllJudgesAsync();
        Task<Judge> GetBestJudgeForCategoryAsync(int categoryId);
    }
}