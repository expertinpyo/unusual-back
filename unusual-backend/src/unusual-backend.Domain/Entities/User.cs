using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unusual_backend.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }

        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;

        public string TargetLanguage { get; private set; } = "en";

        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        // Navigation
        public ICollection<Deck> Decks { get; private set; } = new List<Deck>();
        public ICollection<StudyRecord> StudyRecords { get; private set; } = new List<StudyRecord>();

        protected User() { }

        public User(string email, string passwordHash, string targetLanguage = "en")
        {
            Id = Guid.NewGuid();
            SetEmail(email);
            PasswordHash = passwordHash;
            TargetLanguage = targetLanguage;

            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateTargetLanguage(string lang)
        {
            if (string.IsNullOrWhiteSpace(lang))
                throw new ArgumentException("Target Language is required.");

            TargetLanguage = lang.Trim();
            UpdatedAt = DateTime.UtcNow;
        }

        private void SetEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");

            Email = email.Trim().ToLowerInvariant();
        }
    }
}
