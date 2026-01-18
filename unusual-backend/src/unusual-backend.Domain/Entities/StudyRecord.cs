using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unusual_backend.Domain.Entities
{
    public class StudyRecord
    {
        public Guid Id { get; private set; }

        public Guid UserId { get; private set; }
        public User User { get; private set; } = null!;

        public Guid WordId { get; private set; }
        public Word Word { get; private set; } = null!;

        public DateTime NextReviewDate { get; private set; }
        public int Interval { get; private set; } = 0;
        public double EaseFactor { get; private set; } = 2.5;
        public int RepetitionCount { get; private set; } = 0;

        public DateTime LastStudiedAt { get; private set; }

        protected StudyRecord() { }

        public StudyRecord(Guid userId, Guid wordId)
        {
            UserId = userId;
            WordId = wordId;

            NextReviewDate = DateTime.UtcNow;
            Interval = 0;
            EaseFactor = 2.5;
            RepetitionCount = 0;
            LastStudiedAt = DateTime.UtcNow;
        }

        // 필요 시 SM-2 알고리즘 같은걸 여기에서 업데이트하도록 확장 가능
        public void MarkStudied(DateTime nextReviewDate, int interval, double easeFactor, int repetitionCount)
        {
            NextReviewDate = nextReviewDate;
            Interval = interval;
            EaseFactor = easeFactor;
            RepetitionCount = repetitionCount;
            LastStudiedAt = DateTime.UtcNow;
        }
    }
}
