using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using ResponseTracker.Data;
using ResponseTracker.Domain.Entities;
using ResponseTracker.DTOs;
using ResponseTracker.Hubs;

namespace ResponseTracker.Services;

public interface IResponseService
{
    Task<(ResponseDto? response, string? error)> SubmitByTokenAsync(string token, List<SubmitAnswerDto> answers);
    Task<ResponseDto> SubmitAsync(int surveyId, SubmitResponseDto dto);
    Task<List<ResponseDto>> GetBySurveyAsync(int surveyId);
    Task<SurveyResultDto?> GetResultsAsync(int surveyId);
}

public class ResponseService(SurveyDbContext db, IHubContext<SurveyHub> hubContext) : IResponseService
{
    public async Task<(ResponseDto? response, string? error)> SubmitByTokenAsync(string token, List<SubmitAnswerDto> answers)
    {
        var invitation = await db.SurveyInvitations
            .Include(x => x.Survey)
            .FirstOrDefaultAsync(x => x.Token == token);

        if (invitation is null) return (null, "لینک نظرسنجی معتبر نیست.");
        if (invitation.IsUsed) return (null, "این نظرسنجی قبلاً تکمیل شده است.");
        if (invitation.ExpiresAt.HasValue && invitation.ExpiresAt < DateTime.UtcNow)
            return (null, "لینک نظرسنجی منقضی شده است.");
        if (!invitation.Survey.IsActive) return (null, "این نظرسنجی فعال نیست.");

        var response = new Response
        {
            SurveyId = invitation.SurveyId,
            InvitationId = invitation.Id,
            RespondentName = invitation.CustomerName,
            Answers = answers.Select(a => new Answer
            {
                QuestionId = a.QuestionId,
                OptionId = a.OptionId,
                TextValue = a.TextValue
            }).ToList()
        };

        invitation.IsUsed = true;
        db.Responses.Add(response);

        // ذخیره اعلان در دیتابیس
        var notification = new Domain.Entities.Notification
        {
            Message = $"{invitation.CustomerName ?? "ناشناس"} نظرسنجی را تکمیل کرد",
            SubMessage = invitation.Survey.Title,
            SurveyId = invitation.SurveyId
        };
        db.Notifications.Add(notification);

        await db.SaveChangesAsync();

        // ارسال اعلان real-time به ادمین
        await hubContext.Clients.Group("admins").SendAsync("NewResponse", new
        {
            id = notification.Id,
            surveyId = invitation.SurveyId,
            surveyTitle = invitation.Survey.Title,
            respondentName = invitation.CustomerName ?? "ناشناس",
            phoneNumber = invitation.PhoneNumber,
            submittedAt = response.SubmittedAt
        });

        return (MapToDto(response), null);
    }

    public async Task<ResponseDto> SubmitAsync(int surveyId, SubmitResponseDto dto)
    {
        var response = new Response
        {
            SurveyId = surveyId,
            RespondentName = dto.RespondentName,
            Answers = dto.Answers.Select(a => new Answer
            {
                QuestionId = a.QuestionId,
                OptionId = a.OptionId,
                TextValue = a.TextValue
            }).ToList()
        };
        db.Responses.Add(response);
        await db.SaveChangesAsync();
        return MapToDto(response);
    }

    public async Task<List<ResponseDto>> GetBySurveyAsync(int surveyId)
    {
        var responses = await db.Responses
            .Include(r => r.Answers)
            .Where(r => r.SurveyId == surveyId)
            .AsNoTracking()
            .ToListAsync();
        return responses.Select(MapToDto).ToList();
    }

    public async Task<SurveyResultDto?> GetResultsAsync(int surveyId)
    {
        var survey = await db.Surveys
            .Include(s => s.Questions).ThenInclude(q => q.Options)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == surveyId);
        if (survey is null) return null;

        var totalResponses = await db.Responses.CountAsync(r => r.SurveyId == surveyId);

        var answers = await db.Answers
            .Where(a => a.Response.SurveyId == surveyId)
            .AsNoTracking()
            .ToListAsync();

        var questionResults = survey.Questions.OrderBy(q => q.Order).Select(q =>
        {
            var questionAnswers = answers.Where(a => a.QuestionId == q.Id).ToList();
            var optionResults = q.Options.OrderBy(o => o.Order).Select(o =>
            {
                var count = questionAnswers.Count(a => a.OptionId == o.Id);
                var pct = totalResponses > 0 ? Math.Round((double)count / totalResponses * 100, 1) : 0;
                return new OptionResultDto(o.Id, o.Text, count, pct);
            }).ToList();

            return new QuestionResultDto(q.Id, q.Text, optionResults,
                questionAnswers.Count(a => a.TextValue != null));
        }).ToList();

        return new SurveyResultDto(survey.Id, survey.Title, totalResponses, questionResults);
    }

    private static ResponseDto MapToDto(Response r) => new(
        r.Id, r.RespondentName, r.SubmittedAt,
        r.Answers.Select(a => new AnswerDto(a.QuestionId, a.OptionId, a.TextValue)).ToList());
}
