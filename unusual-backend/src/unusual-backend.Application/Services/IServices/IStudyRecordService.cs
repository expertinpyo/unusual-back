using unusual_backend.Application.DTOs;

namespace unusual_backend.Application.Services.IServices
{
    public interface IStudyRecordService
    {
        Task<StudyRecordDTOs.Item?> GetAsync(Guid userId, Guid wordId, CancellationToken ct);
        Task<List<StudyRecordDTOs.DueItem>> GetDueListAsync(Guid userId, int take, CancellationToken ct);
        Task<Guid> UpsertAsync(StudyRecordDTOs.UpdateRequest req, CancellationToken ct);
        Task<List<StudyRecordDTOs.DueItem>> GetStudyQueueAsync(Guid userId, Guid deckId, int limit, CancellationToken ct);
    }
}
