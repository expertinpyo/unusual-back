using unusual_backend.Application.DTOs;
using unusual_backend.Domain.Entities;

namespace unusual_backend.Application.Mapper
{
    public static class StudyRecordMapper
    {
        public static StudyRecordDTOs.Item ToItem(this StudyRecord sr) => new()
        {
            Id = sr.Id,
            UserId = sr.UserId,
            WordId = sr.WordId,
            NextReviewDate = sr.NextReviewDate,
            Interval = sr.Interval,
            EaseFactor = sr.EaseFactor,
            RepetitionCount = sr.RepetitionCount,
            LastStudiedAt = sr.LastStudiedAt
        };

        public static StudyRecordDTOs.DueItem ToDueItem(this StudyRecord sr) => new()
        {
            StudyRecordId = sr.Id,
            WordId = sr.WordId,
            DeckId = sr.Word.DeckId,
            NextReviewDate = sr.NextReviewDate,
            FrontText = sr.Word.FrontText,
            FrontExample = sr.Word.FrontExample,
            BackText = sr.Word.BackText,
            BackExample = sr.Word.BackExample,
            HintText = sr.Word.HintText,
            Weight = sr.Word.Weight,
            IsNew = false,
            RepetitionCount = sr.RepetitionCount,
            EaseFactor = sr.EaseFactor,
            CurrentInterval = sr.Interval,
            ProjectedAgainMinutes = sr.ProjectIntervalMinutes(0),
            ProjectedHardMinutes = sr.ProjectIntervalMinutes(1),
            ProjectedNormalMinutes = sr.ProjectIntervalMinutes(2),
            ProjectedEasyMinutes = sr.ProjectIntervalMinutes(3)
        };

        public static StudyRecordDTOs.DueItem WordToDueItem(this Word w) => new()
        {
            StudyRecordId = Guid.Empty,
            WordId = w.Id,
            DeckId = w.DeckId,
            NextReviewDate = DateTime.UtcNow,
            FrontText = w.FrontText,
            FrontExample = w.FrontExample,
            BackText = w.BackText,
            BackExample = w.BackExample,
            HintText = w.HintText,
            Weight = w.Weight,
            IsNew = true,
            RepetitionCount = 0,
            EaseFactor = 2.5,
            CurrentInterval = 0,
            ProjectedAgainMinutes = 1,
            ProjectedHardMinutes = 1440,
            ProjectedNormalMinutes = 1440,
            ProjectedEasyMinutes = (int)(1440 * 1.3)
        };
    }
}
