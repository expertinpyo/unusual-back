using unusual_backend.Domain.Entities;

namespace unusual_backend.Domain.Repositories
{
    public interface ILanguageRepository
    {
        Task<List<Language>> GetAllAsync(CancellationToken ct);
    }
}
