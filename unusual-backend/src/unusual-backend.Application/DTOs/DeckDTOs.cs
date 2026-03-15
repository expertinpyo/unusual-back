namespace unusual_backend.Application.DTOs
{
    public static class DeckDTOs
    {
        public class Basic
        {
            public Guid AuthorId { get; init; } // Remove soon
            public string Title { get; init; } = "";
            public string? Description { get; init; }

            public bool IsPublic { get; init; }
            public string LangCode { get; init; } = "en-US";
            public int DailyStudyLimit { get; init; } = 20;
        }

        public sealed class DetailResponse : Basic
        {
            public Guid Id { get; init; }
            public int WordCount { get; init; }
            public DateTime CreatedAt { get; init; }
            public DateTime UpdatedAt { get; init; }
        }

        public sealed class CreateResponse
        {
            public Guid Id { get; init; }
        }

        public sealed class CreateRequest : Basic
        {
        }

        public sealed class UpdateRequest : Basic
        {
        }

        public sealed class StudyProgress
        {
            public Guid DeckId { get; init; }
            public int TotalWords { get; init; }
            public int StudiedWords { get; init; }
            public int DueWords { get; init; }
            public int NewStudiedToday { get; init; }
            public int ReviewsDoneToday { get; init; }
            public int DailyStudyLimit { get; init; }
            public string Status { get; init; } = "not_started"; // not_started, in_progress, completed
        }
    }
}
