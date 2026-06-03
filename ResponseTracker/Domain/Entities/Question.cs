namespace ResponseTracker.Domain.Entities;

public class Question
{
    public int Id { get; set; }
    public int SurveyId { get; set; }
    public string Text { get; set; } = string.Empty;
    public QuestionType Type { get; set; }
    public int Order { get; set; }
    public bool IsRequired { get; set; } = true;

    public Survey Survey { get; set; } = null!;
    public ICollection<Option> Options { get; set; } = new List<Option>();
    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
}

public enum QuestionType
{
    SingleChoice = 1,
    MultipleChoice = 2,
    Text = 3,
    StarRating = 4
}
