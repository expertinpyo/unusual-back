using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unusual_backend.Domain.Entities
{
    public class Word
    {
        public Guid Id { get; private set; }

        public Guid DeckId { get; private set; }
        public Deck Deck { get; private set; } = null!;

        public string FrontText { get; private set; } = string.Empty;
        public string? FrontExample { get; private set; }

        public string BackText { get; private set; } = string.Empty;
        public string? BackExample { get; private set; }

        public string? HintText { get; private set; }

        public int Weight { get; private set; } = 1;

        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        public ICollection<StudyRecord> StudyRecords { get; private set; } = new List<StudyRecord>();

        protected Word() { }

        public Word(Guid deckId, string frontText, string backText, string? hintText = null, string? frontExample = null, string? backExample = null, int weight = 1)
        {
            Id = Guid.NewGuid();
            DeckId = deckId;
            SetFront(frontText);
            SetBack(backText);

            HintText = hintText;
            FrontExample = frontExample;
            BackExample = backExample;
            Weight = weight;

            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Update(string frontText, string backText, string? hintText, string? frontExample, string? backExample, int weight = 1)
        {
            SetFront(frontText);
            SetBack(backText);

            HintText = hintText;
            FrontExample = frontExample;
            BackExample = backExample;
            Weight = weight;
            UpdatedAt = DateTime.UtcNow;
        }

        private void SetFront(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("FrontText is required.");
            if (text.Length > 100) throw new ArgumentException("FrontText must be <= 100 chars.");
            FrontText = text.Trim();
        }

        private void SetBack(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("BackText is required.");
            if (text.Length > 100) throw new ArgumentException("BackText must be <= 100 chars.");
            BackText = text.Trim();
        }
    }
}
