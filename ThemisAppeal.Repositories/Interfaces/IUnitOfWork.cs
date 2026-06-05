using ThemisAppeal.Domain.Entities;

namespace ThemisAppeal.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<User> Users { get; }
        IRepository<LegalCase> LegalCases { get; }
        IRepository<Hearing> Hearings { get; }
        IRepository<Document> Documents { get; }
        IRepository<Judge> Judges { get; }
        IRepository<Courtroom> Courtrooms { get; }
        IRepository<CaseCategory> CaseCategories { get; }
        Task<int> SaveAsync();

        Task<int> CompleteAsync();
    }
}