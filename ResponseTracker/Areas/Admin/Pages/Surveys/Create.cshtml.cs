using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ResponseTracker.DTOs;
using ResponseTracker.Services;

namespace ResponseTracker.Areas.Admin.Pages.Surveys;

public class CreateModel(ISurveyService surveyService) : PageModel
{
    [BindProperty] public string Title { get; set; } = string.Empty;
    [BindProperty] public string? Description { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        var survey = await surveyService.CreateAsync(new CreateSurveyDto(Title, Description));
        TempData["Success"] = "نظرسنجی ایجاد شد. حالا سوال‌ها را اضافه کنید.";
        return RedirectToPage("Questions", new { surveyId = survey.Id });
    }
}
