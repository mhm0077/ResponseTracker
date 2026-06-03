using Microsoft.EntityFrameworkCore;
using ResponseTracker.Data;
using ResponseTracker.Domain.Entities;
using ResponseTracker.DTOs;

namespace ResponseTracker.Services;

public interface ISurveyService
{
    Task<List<SurveyDto>> GetAllAsync();
    Task<SurveyDto?> GetByIdAsync(int id);
    Task<SurveyDto> CreateAsync(CreateSurveyDto dto);
    Task<SurveyDto?> UpdateAsync(int id, UpdateSurveyDto dto);
    Task<bool> DeleteAsync(int id);
    Task<QuestionDto> AddQuestionAsync(int surveyId, CreateQuestionDto dto);
    Task<bool> DeleteQuestionAsync(int questionId);
}

public class SurveyService(SurveyDbContext db) : ISurveyService
{
    public async Task<List<SurveyDto>> GetAllAsync()
    {
        var surveys = await db.Surveys
            .Include(s => s.Questions).ThenInclude(q => q.Options)
            .AsNoTracking()
            .ToListAsync();
        return surveys.Select(MapToDto).ToList();
    }

    public async Task<SurveyDto?> GetByIdAsync(int id)
    {
        var survey = await db.Surveys
            .Include(s => s.Questions).ThenInclude(q => q.Options)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);
        return survey is null ? null : MapToDto(survey);
    }

    public async Task<SurveyDto> CreateAsync(CreateSurveyDto dto)
    {
        var survey = new Survey { Title = dto.Title, Description = dto.Description };
        db.Surveys.Add(survey);
        await db.SaveChangesAsync();
        return MapToDto(survey);
    }

    public async Task<SurveyDto?> UpdateAsync(int id, UpdateSurveyDto dto)
    {
        var survey = await db.Surveys.Include(s => s.Questions).ThenInclude(q => q.Options).FirstOrDefaultAsync(s => s.Id == id);
        if (survey is null) return null;

        survey.Title = dto.Title;
        survey.Description = dto.Description;
        survey.IsActive = dto.IsActive;
        await db.SaveChangesAsync();
        return MapToDto(survey);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var survey = await db.Surveys.Include(s => s.Questions).FirstOrDefaultAsync(s => s.Id == id);
        if (survey is null) return false;

        // اول جواب‌های مرتبط با سوال‌های این نظرسنجی حذف می‌شن
        var questionIds = survey.Questions.Select(q => q.Id).ToList();
        await db.Answers.Where(a => questionIds.Contains(a.QuestionId)).ExecuteDeleteAsync();

        db.Surveys.Remove(survey);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<QuestionDto> AddQuestionAsync(int surveyId, CreateQuestionDto dto)
    {
        var question = new Question
        {
            SurveyId = surveyId,
            Text = dto.Text,
            Type = dto.Type,
            Order = dto.Order,
            IsRequired = dto.IsRequired,
            Options = dto.Options.Select(o => new Option { Text = o.Text, Order = o.Order }).ToList()
        };
        db.Questions.Add(question);
        await db.SaveChangesAsync();
        return MapQuestionToDto(question);
    }

    public async Task<bool> DeleteQuestionAsync(int questionId)
    {
        var question = await db.Questions.FindAsync(questionId);
        if (question is null) return false;

        // اول جواب‌های این سوال حذف می‌شن
        await db.Answers.Where(a => a.QuestionId == questionId).ExecuteDeleteAsync();

        db.Questions.Remove(question);
        await db.SaveChangesAsync();
        return true;
    }

    private static SurveyDto MapToDto(Survey s) => new(
        s.Id, s.Title, s.Description, s.CreatedAt, s.IsActive,
        s.Questions.OrderBy(q => q.Order).Select(MapQuestionToDto).ToList());

    private static QuestionDto MapQuestionToDto(Question q) => new(
        q.Id, q.Text, q.Type, q.Order, q.IsRequired,
        q.Options.OrderBy(o => o.Order).Select(o => new OptionDto(o.Id, o.Text, o.Order)).ToList());
}
