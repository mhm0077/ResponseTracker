namespace ResponseTracker.Domain.Entities;

public class Answer
{
    public int Id { get; set; }
    public int ResponseId { get; set; }
    public int QuestionId { get; set; }
    public int? OptionId { get; set; }
    public string? TextValue { get; set; }

    public Response Response { get; set; } = null!;
    public Question Question { get; set; } = null!;
    public Option? Option { get; set; }
}
