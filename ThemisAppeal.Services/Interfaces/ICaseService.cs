using System.Collections.Generic;
using System.Threading.Tasks;
using ThemisAppeal.Domain.Entities;

namespace ThemisAppeal.Services.Interfaces
{
    public interface ICaseService
    {
        Task<IEnumerable<LegalCase>> GetAllCasesAsync();
        Task<IEnumerable<CaseCategory>> GetCategoriesAsync();
        Task AddCaseAsync(LegalCase newCase);
        Task UpdateCaseAsync(LegalCase legalCase);
        Task DeleteCaseAsync(int id);
    }
}