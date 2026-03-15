namespace unusual_backend.Application.DTOs
{
    public static class WordDTOs
    {
        public class Basic
        {
            public Guid DeckId { get; init; }

            public string FrontText { get; init; } = "";
            public string? FrontExample { get; init; }

            public string BackText { get; init; } = "";
            public string? BackExample { get; init; }

            public int Weight { get; init; } = 1;
        }

        public sealed class DetailResponse : Basic
        {
            public Guid Id { get; init; }
            public string? HintText { get; init; }
            public DateTime CreatedAt { get; init; }
            public DateTime UpdatedAt { get; init; }
        }

        public sealed class CreateRequest : Basic
        {
            public string? HintText { get; init; }
        }

        public sealed class UpdateRequest : Basic
        {
            public string? HintText { get; init; }
        }

        public sealed class BulkCreateRequest
        {
            public List<CreateRequest> Words { get; init; } = new();
        }

        public sealed class PagedResponse
        {
            public List<DetailResponse> Items { get; init; } = new();
            public int TotalCount { get; init; }
            public int Offset { get; init; }
            public int Limit { get; init; }
        }
    }
}
