using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unusual_backend.Application.DTOs
{
    public static class StudyRecordDTOs
    {
        public sealed class Item
        {
            public Guid Id { get; init; }
            public Guid UserId { get; init; }
            public Guid WordId { get; init; }

            public DateTime NextReviewDate { get; init; }
            public int Interval { get; init; }
            public double EaseFactor { get; init; }
            public int RepetitionCount { get; init; }
            public DateTime LastStudiedAt { get; init; }
        }

        public sealed class DueItem
        {
            public Guid StudyRecordId { get; init; }
            public Guid WordId { get; init; }
            public Guid DeckId { get; init; }

            public DateTime NextReviewDate { get; init; }

            public string FrontText { get; init; } = "";
            public string? FrontExample { get; init; }
            public string BackText { get; init; } = "";
            public string? BackExample { get; init; }

            public string? HintText { get; init; }
            public int Weight { get; init; }
            public bool IsNew { get; init; }

            // SM-2 state
            public int RepetitionCount { get; init; }
            public double EaseFactor { get; init; }
            public int CurrentInterval { get; init; }

            // Projected intervals in minutes
            public int ProjectedAgainMinutes { get; init; }
            public int ProjectedHardMinutes { get; init; }
            public int ProjectedNormalMinutes { get; init; }
            public int ProjectedEasyMinutes { get; init; }
        }

        public sealed class UpdateRequest
        {
            public Guid UserId { get; set; }
            public Guid WordId { get; set; }
            public int Quality { get; set; } // 0=Again, 1=Hard, 2=Normal, 3=Easy
        }
    }
}
