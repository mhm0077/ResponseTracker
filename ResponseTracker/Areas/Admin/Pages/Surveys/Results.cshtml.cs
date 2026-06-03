using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ResponseTracker.DTOs;
using ResponseTracker.Services;

namespace ResponseTracker.Areas.Admin.Pages.Surveys;

public class ResultsModel(IResponseService responseService) : PageModel
{
    public SurveyResultDto? Results { get; set; }

    public async Task<IActionResult> OnGetAsync(int surveyId)
    {
        Results = await responseService.GetResultsAsync(surveyId);
        return Page();
    }
}
