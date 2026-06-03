using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ResponseTracker.DTOs;
using ResponseTracker.Services;

namespace ResponseTracker.Areas.Admin.Pages.Surveys;

public class EditModel(ISurveyService surveyService) : PageModel
{
    [BindProperty] public int Id { get; set; }
    [BindProperty] public string Title { get; set; } = string.Empty;
    [BindProperty] public string? Description { get; set; }
    [BindProperty] public bool IsActive { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var survey = await surveyService.GetByIdAsync(id);
        if (survey is null) return NotFound();
        Id = survey.Id;
        Title = survey.Title;
        Description = survey.Description;
        IsActive = survey.IsActive;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await surveyService.UpdateAsync(Id, new UpdateSurveyDto(Title, Description, IsActive));
        TempData["Success"] = "نظرسنجی ویرایش شد.";
        return RedirectToPage("Index");
    }
}
