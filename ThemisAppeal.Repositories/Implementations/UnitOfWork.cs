using System.Threading.Tasks;
using ThemisAppeal.Data;
using ThemisAppeal.Domain.Entities;
using ThemisAppeal.Repositories.Interfaces;

namespace ThemisAppeal.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ThemisContext _context;

        private IRepository<User> _users;
        private IRepository<LegalCase> _legalCases;
        private IRepository<Hearing> _hearings;
        private IRepository<Document> _documents;
        private IRepository<Judge> _judges;
        private IRepository<Courtroom> _courtrooms;
        private IRepository<CaseCategory> _caseCategories;

        public UnitOfWork(ThemisContext context)
        {
            _context = context;
        }

        public IRepository<User> Users =>
            _users ??= new Repository<User>(_context);

        public IRepository<LegalCase> LegalCases =>
            _legalCases ??= new Repository<LegalCase>(_context);

        public IRepository<Hearing> Hearings =>
            _hearings ??= new Repository<Hearing>(_context);

        public IRepository<Document> Documents =>
            _documents ??= new Repository<Document>(_context);

        public IRepository<Judge> Judges =>
            _judges ??= new Repository<Judge>(_context);

        public IRepository<Courtroom> Courtrooms =>
            _courtrooms ??= new Repository<Courtroom>(_context);

        public IRepository<CaseCategory> CaseCategories =>
            _caseCategories ??= new Repository<CaseCategory>(_context);

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
