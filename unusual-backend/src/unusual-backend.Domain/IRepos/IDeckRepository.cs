using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using unusual_backend.Domain.Entities;

namespace unusual_backend.Domain.Repositories
{
    public interface IDeckRepository
    {
        Task<Deck?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<List<Deck>> GetByAuthorAsync(Guid authorId, CancellationToken ct);
        Task AddAsync(Deck deck, CancellationToken ct);
        Task UpdateAsync(Deck deck, CancellationToken ct);
        Task DeleteAsync(Deck deck, CancellationToken ct);
    }
}
