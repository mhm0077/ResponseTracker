namespace ResponseTracker.Domain.Entities;

public class SurveyInvitation
{
    public int Id { get; set; }
    public int SurveyId { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string? CustomerName { get; set; }
    public string? PurchaseInfo { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAt { get; set; }
    public bool IsUsed { get; set; } = false;

    public Survey Survey { get; set; } = null!;
    public Response? Response { get; set; }
}
