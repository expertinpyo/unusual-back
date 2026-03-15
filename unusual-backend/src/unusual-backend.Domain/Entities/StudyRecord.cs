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
        public DateTime CreatedAt { get; private set; }

        protected StudyRecord() { }

        public StudyRecord(Guid userId, Guid wordId)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            WordId = wordId;

            NextReviewDate = DateTime.UtcNow;
            Interval = 0;
            EaseFactor = 2.5;
            RepetitionCount = 0;
            LastStudiedAt = DateTime.UtcNow;
            CreatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Apply SM-2 algorithm. quality: 0=Again, 1=Hard, 2=Normal, 3=Easy
        /// </summary>
        public void ApplySm2(int quality)
        {
            if (quality < 0 || quality > 3) throw new ArgumentOutOfRangeException(nameof(quality));

            LastStudiedAt = DateTime.UtcNow;

            // Update EaseFactor
            double efDelta = quality switch
            {
                0 => -0.2,
                1 => -0.14,
                2 => 0.0,
                3 => 0.10,
                _ => 0.0
            };
            EaseFactor = Math.Max(1.3, EaseFactor + efDelta);

            // Calculate new interval (in days, stored as int)
            int newIntervalMinutes = CalculateIntervalMinutes(quality);

            if (quality == 0) RepetitionCount = 0;
            else RepetitionCount++;

            Interval = newIntervalMinutes >= 1440 ? newIntervalMinutes / 1440 : 0;
            NextReviewDate = DateTime.UtcNow.AddMinutes(newIntervalMinutes);
        }

        /// <summary>
        /// Project the interval in minutes for a given quality without modifying state.
        /// </summary>
        public int ProjectIntervalMinutes(int quality)
        {
            if (quality < 0 || quality > 3) throw new ArgumentOutOfRangeException(nameof(quality));
            return CalculateIntervalMinutes(quality);
        }

        private int CalculateIntervalMinutes(int quality)
        {
            return quality switch
            {
                // Again: 1 minute, reset
                0 => 1,
                // Hard: current interval × 1.2 (minimum 1 day = 1440 min)
                1 => Math.Max(1440, (int)(Interval * 1440 * 1.2)),
                // Normal: SM-2 standard
                2 => RepetitionCount switch
                {
                    0 => 1440,          // first review → 1 day
                    1 => 1440 * 6,      // second review → 6 days
                    _ => (int)(Interval * 1440 * EaseFactor)
                },
                // Easy: SM-2 + 1.3× bonus
                3 => RepetitionCount switch
                {
                    0 => (int)(1440 * 1.3),
                    1 => (int)(1440 * 6 * 1.3),
                    _ => (int)(Interval * 1440 * EaseFactor * 1.3)
                },
                _ => 0
            };
        }
    }
}
