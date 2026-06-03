using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ResponseTracker.DTOs;
using ResponseTracker.Services;

namespace ResponseTracker.Pages.S;

public class IndexModel(IInvitationService invitationService, IResponseService responseService) : PageModel
{
    [BindProperty(SupportsGet = true)] public string Token { get; set; } = string.Empty;

    public PublicSurveyDto? Survey { get; set; }
    public bool Submitted { get; set; }
    public bool AlreadyUsed { get; set; }
    public bool IsExpired { get; set; }

    public async Task OnGetAsync()
    {
        var result = await invitationService.GetPublicSurveyByTokenAsync(Token);
        if (result is null)
        {
            // تشخیص علت: used یا expired
            var state = await invitationService.GetTokenStateAsync(Token);
            AlreadyUsed = state == TokenState.Used;
            IsExpired = state == TokenState.Expired;
            return;
        }
        Survey = result;
    }

    public async Task<IActionResult> OnPostAsync(List<AnswerInput> answers)
    {
        var mapped = answers
            .Where(a => a.QuestionId > 0 && (a.OptionId.HasValue || !string.IsNullOrWhiteSpace(a.TextValue)))
            .Select(a => new SubmitAnswerDto(a.QuestionId, a.OptionId, a.TextValue))
            .ToList();

        var (response, error) = await responseService.SubmitByTokenAsync(Token, mapped);

        if (error is not null)
        {
            AlreadyUsed = error.Contains("قبلاً");
            IsExpired = error.Contains("منقضی");
            if (!AlreadyUsed && !IsExpired)
                Survey = await invitationService.GetPublicSurveyByTokenAsync(Token);
            return Page();
        }

        Submitted = true;
        return Page();
    }
}

public class AnswerInput
{
    public int QuestionId { get; set; }
    public int? OptionId { get; set; }
    public string? TextValue { get; set; }
}
