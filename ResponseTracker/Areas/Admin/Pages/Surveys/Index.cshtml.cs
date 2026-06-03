using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ResponseTracker.DTOs;
using ResponseTracker.Services;

namespace ResponseTracker.Areas.Admin.Pages.Surveys;

public class IndexModel(ISurveyService surveyService) : PageModel
{
    public List<SurveyDto> Surveys { get; set; } = new();

    public async Task OnGetAsync() =>
        Surveys = await surveyService.GetAllAsync();

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        await surveyService.DeleteAsync(id);
        TempData["Success"] = "نظرسنجی حذف شد.";
        return RedirectToPage();
    }
}
