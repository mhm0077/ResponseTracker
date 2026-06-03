using Microsoft.EntityFrameworkCore;
using ResponseTracker.Data;
using ResponseTracker.Domain.Entities;
using ResponseTracker.DTOs;

namespace ResponseTracker.Services;

public enum TokenState { Valid, Used, Expired, NotFound }

public interface IInvitationService
{
    Task<InvitationDto> CreateAsync(CreateInvitationDto dto, string baseUrl);
    Task<List<InvitationDto>> GetAllAsync(string baseUrl);
    Task<List<InvitationDto>> GetBySurveyAsync(int surveyId, string baseUrl);
    Task<PublicSurveyDto?> GetPublicSurveyByTokenAsync(string token);
    Task<TokenState> GetTokenStateAsync(string token);
    Task<bool> DeleteAsync(int id);
}

public class InvitationService(SurveyDbContext db) : IInvitationService
{
    public async Task<InvitationDto> CreateAsync(CreateInvitationDto dto, string baseUrl)
    {
        var token = Guid.NewGuid().ToString("N");

        var invitation = new SurveyInvitation
        {
            SurveyId = dto.SurveyId,
            PhoneNumber = dto.PhoneNumber,
            CustomerName = dto.CustomerName,
            PurchaseInfo = dto.PurchaseInfo,
            Token = token,
            ExpiresAt = dto.ExpiresInDays.HasValue
                ? DateTime.UtcNow.AddDays(dto.ExpiresInDays.Value)
                : null
        };

        db.SurveyInvitations.Add(invitation);
        await db.SaveChangesAsync();

        await db.Entry(invitation).Reference(x => x.Survey).LoadAsync();

        return MapToDto(invitation, baseUrl);
    }

    public async Task<List<InvitationDto>> GetAllAsync(string baseUrl)
    {
        var invitations = await db.SurveyInvitations
            .Include(x => x.Survey)
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return invitations.Select(i => MapToDto(i, baseUrl)).ToList();
    }

    public async Task<List<InvitationDto>> GetBySurveyAsync(int surveyId, string baseUrl)
    {
        var invitations = await db.SurveyInvitations
            .Include(x => x.Survey)
            .Where(x => x.SurveyId == surveyId)
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return invitations.Select(i => MapToDto(i, baseUrl)).ToList();
    }

    public async Task<PublicSurveyDto?> GetPublicSurveyByTokenAsync(string token)
    {
        var invitation = await db.SurveyInvitations
            .Include(x => x.Survey)
                .ThenInclude(s => s.Questions)
                    .ThenInclude(q => q.Options)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Token == token);

        if (invitation is null) return null;
        if (invitation.ExpiresAt.HasValue && invitation.ExpiresAt < DateTime.UtcNow) return null;
        if (!invitation.Survey.IsActive) return null;

        var questions = invitation.Survey.Questions
            .OrderBy(q => q.Order)
            .Select(q => new QuestionDto(
                q.Id, q.Text, q.Type, q.Order, q.IsRequired,
                q.Options.OrderBy(o => o.Order).Select(o => new OptionDto(o.Id, o.Text, o.Order)).ToList()))
            .ToList();

        return new PublicSurveyDto(
            invitation.Survey.Title,
            invitation.Survey.Description,
            invitation.CustomerName,
            invitation.PurchaseInfo,
            questions);
    }

    public async Task<TokenState> GetTokenStateAsync(string token)
    {
        var inv = await db.SurveyInvitations.AsNoTracking().FirstOrDefaultAsync(x => x.Token == token);
        if (inv is null) return TokenState.NotFound;
        if (inv.IsUsed) return TokenState.Used;
        if (inv.ExpiresAt.HasValue && inv.ExpiresAt < DateTime.UtcNow) return TokenState.Expired;
        return TokenState.Valid;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var invitation = await db.SurveyInvitations.FindAsync(id);
        if (invitation is null) return false;
        db.SurveyInvitations.Remove(invitation);
        await db.SaveChangesAsync();
        return true;
    }

    private static InvitationDto MapToDto(SurveyInvitation i, string baseUrl) => new(
        i.Id,
        i.PhoneNumber,
        i.CustomerName,
        i.PurchaseInfo,
        i.Survey?.Title ?? string.Empty,
        i.Token,
        $"{baseUrl.TrimEnd('/')}/s/{i.Token}",
        i.CreatedAt,
        i.ExpiresAt,
        i.IsUsed);
}
