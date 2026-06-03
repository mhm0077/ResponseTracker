using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ResponseTracker.Domain.Entities;
using ResponseTracker.DTOs;
using ResponseTracker.Services;

namespace ResponseTracker.Areas.Admin.Pages.Surveys;

public class QuestionsModel(ISurveyService surveyService) : PageModel
{
    public SurveyDto? Survey { get; set; }

    public async Task<IActionResult> OnGetAsync(int surveyId)
    {
        Survey = await surveyService.GetByIdAsync(surveyId);
        return Survey is null ? NotFound() : Page();
    }

    public async Task<IActionResult> OnPostAddQuestionAsync(
        int surveyId,
        string questionText,
        QuestionType questionType,
        int order,
        bool isRequired,
        string? optionsText)
    {
        var options = new List<CreateOptionDto>();

        if (questionType != QuestionType.Text && !string.IsNullOrWhiteSpace(optionsText))
        {
            options = optionsText
                .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(x => !string.IsNullOrEmpty(x))
                .Select((text, idx) => new CreateOptionDto(text, idx + 1))
                .ToList();
        }

        await surveyService.AddQuestionAsync(surveyId, new CreateQuestionDto(
            questionText, questionType, order, isRequired, options));

        TempData["Success"] = "سوال اضافه شد.";
        return RedirectToPage(new { surveyId });
    }

    public async Task<IActionResult> OnPostDeleteQuestionAsync(int questionId, int surveyId)
    {
        await surveyService.DeleteQuestionAsync(questionId);
        TempData["Success"] = "سوال حذف شد.";
        return RedirectToPage(new { surveyId });
    }
}
