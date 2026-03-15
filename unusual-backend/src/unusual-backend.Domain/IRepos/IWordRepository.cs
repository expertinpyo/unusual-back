using unusual_backend.Domain.Entities;

namespace unusual_backend.Domain.Repositories
{
    public interface IWordRepository
    {
        Task<Word?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<List<Word>> GetByDeckAsync(Guid deckId, CancellationToken ct);
        Task<(List<Word> Items, int TotalCount)> GetByDeckPagedAsync(Guid deckId, int offset, int limit, string sortBy, bool ascending, CancellationToken ct);
        Task<List<Word>> GetUnstudiedByDeckAsync(Guid deckId, Guid userId, int take, CancellationToken ct);
        Task<int> CountByDeckAsync(Guid deckId, CancellationToken ct);
        Task AddAsync(Word word, CancellationToken ct);
        Task BulkAddAsync(IEnumerable<Word> words, CancellationToken ct);
        Task UpdateAsync(Word word, CancellationToken ct);
        Task DeleteAsync(Word word, CancellationToken ct);
    }
}
