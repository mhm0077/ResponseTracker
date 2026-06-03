namespace ResponseTracker.Domain.Entities;

public class Response
{
    public int Id { get; set; }
    public int SurveyId { get; set; }
    public int? InvitationId { get; set; }
    public string? RespondentName { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    public Survey Survey { get; set; } = null!;
    public SurveyInvitation? Invitation { get; set; }
    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
}
