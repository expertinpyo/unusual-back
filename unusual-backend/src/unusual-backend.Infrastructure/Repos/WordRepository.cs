using Microsoft.EntityFrameworkCore;
using unusual_backend.Domain.Entities;
using unusual_backend.Domain.Repositories;
using unusual_backend.Infrastructure.Data;

namespace unusual_backend.Infrastructure.Repos
{
    public class WordRepository : IWordRepository
    {

        private readonly AppDbContext _db;

        public WordRepository(AppDbContext db)
        {
            _db = db;
        }
        public Task<Word?> GetByIdAsync(Guid id, CancellationToken ct)
            => _db.Words.FirstOrDefaultAsync(x => x.Id == id, ct);

        public Task<List<Word>> GetByDeckAsync(Guid deckId, CancellationToken ct)
            => _db.Words
                .Where(x => x.DeckId == deckId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(ct);

        public async Task AddAsync(Word word, CancellationToken ct)
        {
            _db.Words.Add(word);
            await _db.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(Word word, CancellationToken ct)
        {
            _db.Words.Update(word);
            await _db.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Word word, CancellationToken ct)
        {
            _db.Words.Remove(word);
            await _db.SaveChangesAsync(ct);
        }
    }
}
