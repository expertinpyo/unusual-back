using unusual_backend.Application.DTOs;

namespace unusual_backend.Application.Services.IServices
{
    public interface IDeckService
    {
        Task<List<DeckDTOs.DetailResponse>> GetDecksByAuthorAsync(Guid userId, CancellationToken ct);
        Task<DeckDTOs.DetailResponse> GetByIdAsync(Guid deckId, CancellationToken ct);
        Task<Guid> AddAsync(Guid userId, DeckDTOs.CreateRequest req, CancellationToken ct);
        Task<bool> UpdateAsync(Guid deckId, DeckDTOs.UpdateRequest req, CancellationToken ct);
        Task<bool> DeleteAsync(Guid deckId, CancellationToken ct);
        Task<List<DeckDTOs.StudyProgress>> GetStudyProgressAsync(Guid userId, CancellationToken ct);
    }
}
