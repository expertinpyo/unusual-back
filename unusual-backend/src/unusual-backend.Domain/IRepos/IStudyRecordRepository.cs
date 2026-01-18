using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using unusual_backend.Domain.Entities;

namespace unusual_backend.Domain.Repositories
{
    public interface IStudyRecordRepository
    {
        Task<StudyRecord?> GetAsync(Guid userId, Guid wordId, CancellationToken ct);
        Task<List<StudyRecord>> GetDueListAsync(Guid userId, DateTime nowUtc, int take, CancellationToken ct);
        Task AddAsync(StudyRecord record, CancellationToken ct);
        Task UpdateAsync(StudyRecord record, CancellationToken ct);
        Task InsertOrUpdateAsync(StudyRecord record, CancellationToken ct);
    }
}
