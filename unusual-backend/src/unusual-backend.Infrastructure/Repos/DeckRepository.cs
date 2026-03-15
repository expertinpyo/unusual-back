using Microsoft.EntityFrameworkCore;
using unusual_backend.Domain.Entities;
using unusual_backend.Domain.Repositories;
using unusual_backend.Infrastructure.Data;

namespace unusual_backend.Infrastructure.Repos
{
    public class DeckRepository : IDeckRepository
    {
        private readonly AppDbContext _db;

        public DeckRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<Deck?> GetByIdAsync(Guid id, CancellationToken ct)
            => _db.Decks.Include(d => d.Words).FirstOrDefaultAsync(x => x.Id == id, ct);

        public Task<List<Deck>> GetByAuthorAsync(Guid authorId, CancellationToken ct)
            => _db.Decks
                .Include(d => d.Words)
                .Where(x => x.AuthorId == authorId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(ct);

        public async Task AddAsync(Deck deck, CancellationToken ct)
        {
            _db.Decks.Add(deck);
            await _db.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(Deck deck, CancellationToken ct)
        {
            _db.Decks.Update(deck);
            await _db.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Deck deck, CancellationToken ct)
        {
            _db.Decks.Remove(deck);
            await _db.SaveChangesAsync(ct);
        }
    }
}
