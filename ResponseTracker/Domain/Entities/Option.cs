namespace ResponseTracker.Domain.Entities;

public class Option
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public string Text { get; set; } = string.Empty;
    public int Order { get; set; }

    public Question Question { get; set; } = null!;
}
