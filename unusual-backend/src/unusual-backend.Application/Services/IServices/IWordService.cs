using unusual_backend.Application.DTOs;

namespace unusual_backend.Application.Services.IServices
{
    public interface IWordService
    {
        Task<WordDTOs.DetailResponse?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<List<WordDTOs.DetailResponse>> GetWordsByDeckAsync(Guid deckId, CancellationToken ct);
        Task<WordDTOs.PagedResponse> GetWordsByDeckPagedAsync(Guid deckId, int offset, int limit, string sortBy, bool ascending, CancellationToken ct);
        Task<Guid> AddAsync(WordDTOs.CreateRequest word, CancellationToken ct);
        Task<List<Guid>> BulkAddAsync(List<WordDTOs.CreateRequest> words, CancellationToken ct);
        Task<bool> UpdateAsync(Guid wordId, WordDTOs.UpdateRequest req, CancellationToken ct);
        Task<bool> DeleteAsync(Guid wordId, CancellationToken ct);
    }
}
