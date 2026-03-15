using Microsoft.EntityFrameworkCore;
using unusual_backend.Domain.Entities;
using unusual_backend.Domain.Repositories;
using unusual_backend.Infrastructure.Data;

namespace unusual_backend.Infrastructure.Repos
{
    public class LanguageRepository : ILanguageRepository
    {
        private readonly AppDbContext _db;

        public LanguageRepository(AppDbContext db) => _db = db;

        public async Task<List<Language>> GetAllAsync(CancellationToken ct)
            => await _db.Languages.OrderBy(l => l.Name).ToListAsync(ct);
    }
}
