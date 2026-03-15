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
                .OrderByDescending(x => x.FrontText)
                .ToListAsync(ct);

        public async Task<(List<Word> Items, int TotalCount)> GetByDeckPagedAsync(
            Guid deckId, int offset, int limit, string sortBy, bool ascending, CancellationToken ct)
        {
            var query = _db.Words.AsNoTracking().Where(x => x.DeckId == deckId);

            var totalCount = await query.CountAsync(ct);

            IOrderedQueryable<Word> ordered = sortBy?.ToLower() switch
            {
                "weight" => ascending ? query.OrderBy(x => x.Weight) : query.OrderByDescending(x => x.Weight),
                "fronttext" => ascending ? query.OrderBy(x => x.FrontText) : query.OrderByDescending(x => x.FrontText),
                _ => ascending ? query.OrderBy(x => x.CreatedAt) : query.OrderByDescending(x => x.CreatedAt),
            };

            var items = await ordered.Skip(offset).Take(limit).ToListAsync(ct);
            return (items, totalCount);
        }

        public Task<List<Word>> GetUnstudiedByDeckAsync(Guid deckId, Guid userId, int take, CancellationToken ct)
        {
            return _db.Words
                .AsNoTracking()
                .Where(w => w.DeckId == deckId
                    && !_db.StudyRecords.Any(sr => sr.WordId == w.Id && sr.UserId == userId))
                .OrderByDescending(w => w.Weight)
                .Take(take)
                .ToListAsync(ct);
        }

        public Task<int> CountByDeckAsync(Guid deckId, CancellationToken ct)
            => _db.Words.CountAsync(x => x.DeckId == deckId, ct);

        public async Task AddAsync(Word word, CancellationToken ct)
        {
            _db.Words.Add(word);
            await _db.SaveChangesAsync(ct);
        }

        public async Task BulkAddAsync(IEnumerable<Word> words, CancellationToken ct)
        {
            await _db.Words.AddRangeAsync(words, ct);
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
