using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using unusual_backend.Domain.Entities;

namespace unusual_backend.Domain.Repositories
{
    public interface IWordRepository
    {
        Task<Word?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<List<Word>> GetByDeckAsync(Guid deckId, CancellationToken ct);
        Task AddAsync(Word word, CancellationToken ct);
        Task UpdateAsync(Word word, CancellationToken ct);
        Task DeleteAsync(Word word, CancellationToken ct);
    }
}
