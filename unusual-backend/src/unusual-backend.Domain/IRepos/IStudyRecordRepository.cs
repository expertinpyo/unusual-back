using unusual_backend.Domain.Entities;

namespace unusual_backend.Domain.Repositories
{
    public interface IStudyRecordRepository
    {
        Task<StudyRecord?> GetAsync(Guid userId, Guid wordId, CancellationToken ct);
        Task<List<StudyRecord>> GetDueListAsync(Guid userId, DateTime nowUtc, int take, CancellationToken ct);
        Task<List<StudyRecord>> GetDueListByDeckAsync(Guid userId, Guid deckId, DateTime nowUtc, int take, CancellationToken ct);
        Task<List<StudyRecord>> GetAllDueByDeckAsync(Guid userId, Guid deckId, DateTime nowUtc, CancellationToken ct);
        Task<int> CountStudiedByDeckAsync(Guid userId, Guid deckId, CancellationToken ct);
        Task<int> CountStudiedTodayByDeckAsync(Guid userId, Guid deckId, DateTime todayUtcStart, CancellationToken ct);
        Task<int> CountNewStudiedTodayByDeckAsync(Guid userId, Guid deckId, DateTime todayUtcStart, CancellationToken ct);
        Task<int> CountReviewsDoneTodayByDeckAsync(Guid userId, Guid deckId, DateTime todayUtcStart, CancellationToken ct);
        Task<int> CountDueByDeckAsync(Guid userId, Guid deckId, DateTime nowUtc, CancellationToken ct);
        Task AddAsync(StudyRecord record, CancellationToken ct);
        Task UpdateAsync(StudyRecord record, CancellationToken ct);
        Task InsertOrUpdateAsync(StudyRecord record, CancellationToken ct);
    }
}
