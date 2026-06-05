using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using ThemisAppeal.Data;
using ThemisAppeal.Domain.Entities;
using ThemisAppeal.Services.Interfaces;

namespace ThemisAppeal.Services.Implementations
{
    public class CaseService : ICaseService
    {
        private readonly ThemisContext _context;

        // Тут ми використовуємо Context напряму для швидкості, 
        // але по-хорошому треба через UnitOfWork (якщо встигнемо - переробимо)
        public CaseService(ThemisContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LegalCase>> GetAllCasesAsync()
        {
            // Завантажуємо справи разом з іменами суддів та категоріями (Include)
            return await _context.LegalCases
                .Include(c => c.Judge)
                .Include(c => c.Category)
                .ToListAsync();
        }
        public async Task<IEnumerable<CaseCategory>> GetCategoriesAsync()
        {
            return await _context.CaseCategories.ToListAsync();
        }

        public async Task AddCaseAsync(LegalCase newCase)
        {
            _context.LegalCases.Add(newCase);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateCaseAsync(LegalCase legalCase)
        {
            _context.LegalCases.Update(legalCase);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCaseAsync(int id)
        {
            var caseToDelete = await _context.LegalCases.FindAsync(id);
            if (caseToDelete != null)
            {
                _context.LegalCases.Remove(caseToDelete);
                await _context.SaveChangesAsync();
            }
        }
    }
}