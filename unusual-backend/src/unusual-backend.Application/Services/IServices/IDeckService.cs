using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using unusual_backend.Application.DTOs;

namespace unusual_backend.Application.Services.IServices
{
    public interface IDeckService
    {
        Task<List<DeckDTOs.DetailResponse>> GetDecksByAuthorAsync(Guid authorId, CancellationToken ct);
        Task<DeckDTOs.DetailResponse> GetByIdAsync(Guid deckId, CancellationToken ct);
        Task<Guid> AddAsync(DeckDTOs.CreateRequest req, CancellationToken ct);
        Task<bool> UpdateAsync(Guid deckId, DeckDTOs.UpdateRequest req, CancellationToken ct);
        Task<bool> DeleteAsync(Guid deckId, CancellationToken ct);
    }
}
