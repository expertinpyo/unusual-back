using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        }

        public sealed class DetailResponse : Basic
        {
            public Guid Id { get; init; }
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
    }
}
