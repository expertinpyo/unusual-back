using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unusual_backend.Domain.Entities
{
    public class Deck
    {
        public Guid Id { get; private set; }

        public Guid AuthorId { get; private set; }
        public User Author { get; private set; } = null!;

        public string Title { get; private set; } = string.Empty;
        public string? Description { get; private set; }

        public bool IsPublic { get; private set; } = false;
        public string LangCode { get; private set; } = "en-US";

        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        public ICollection<Word> Words { get; private set; } = new List<Word>();

        protected Deck() { }

        public Deck(Guid authorId, string title, string? description, string langCode = "en-US", bool isPublic = false)
        {
            AuthorId = authorId;
            SetTitle(title);

            Description = description;
            LangCode = string.IsNullOrWhiteSpace(langCode) ? "en-US" : langCode.Trim();
            IsPublic = isPublic;

            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Update(string title, string? description, string langCode, bool isPublic)
        {
            SetTitle(title);
            Description = description;
            LangCode = string.IsNullOrWhiteSpace(langCode) ? "en-US" : langCode.Trim();
            IsPublic = isPublic;
            UpdatedAt = DateTime.UtcNow;
        }

        private void SetTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required.");

            if (title.Length > 100)
                throw new ArgumentException("Title must be <= 100 chars.");

            Title = title.Trim();
        }
    }
}
