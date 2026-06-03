using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ResponseTracker.DTOs;
using ResponseTracker.Services;

namespace ResponseTracker.Areas.Admin.Pages.Invitations;

public class IndexModel(
    IInvitationService invitationService,
    ISurveyService surveyService,
    ISmsService smsService) : PageModel
{
    public List<InvitationDto> Invitations { get; set; } = new();
    public List<SurveyDto> Surveys { get; set; } = new();
    public int? FilterSurveyId { get; set; }

    public async Task OnGetAsync(int? surveyId)
    {
        FilterSurveyId = surveyId;
        Surveys = await surveyService.GetAllAsync();
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        Invitations = surveyId.HasValue
            ? await invitationService.GetBySurveyAsync(surveyId.Value, baseUrl)
            : await invitationService.GetAllAsync(baseUrl);
    }

    public async Task<IActionResult> OnPostCreateAsync(
        string phoneNumber,
        string? customerName,
        string? purchaseInfo,
        int surveyId,
        int? expiresInDays)
    {
        if (surveyId <= 0)
        {
            TempData["Error"] = "لطفاً یک نظرسنجی انتخاب کنید.";
            return RedirectToPage();
        }

        var surveyExists = (await surveyService.GetByIdAsync(surveyId)) is not null;
        if (!surveyExists)
        {
            TempData["Error"] = "نظرسنجی انتخاب‌شده وجود ندارد.";
            return RedirectToPage();
        }

        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var invitation = await invitationService.CreateAsync(
            new CreateInvitationDto(phoneNumber, customerName, purchaseInfo, surveyId, expiresInDays),
            baseUrl);

        var smsText = BuildSmsText(invitation, customerName, purchaseInfo);
        var (success, msg) = await smsService.SendAsync(phoneNumber, smsText);

        TempData[success ? "Success" : "Error"] = success
            ? $"لینک ایجاد و SMS به {phoneNumber} ارسال شد."
            : $"لینک ایجاد شد ولی ارسال SMS ناموفق بود: {msg}";

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostResendSmsAsync(int id)
    {
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var invitations = await invitationService.GetAllAsync(baseUrl);
        var inv = invitations.FirstOrDefault(x => x.Id == id);
        if (inv is null) return NotFound();

        var smsText = BuildSmsText(inv, inv.CustomerName, inv.PurchaseInfo);
        var (success, msg) = await smsService.SendAsync(inv.PhoneNumber, smsText);

        TempData[success ? "Success" : "Error"] = success
            ? $"SMS مجدداً به {inv.PhoneNumber} ارسال شد."
            : $"ارسال SMS ناموفق: {msg}";

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        await invitationService.DeleteAsync(id);
        TempData["Success"] = "دعوت‌نامه حذف شد.";
        return RedirectToPage();
    }

    private static string BuildSmsText(InvitationDto inv, string? customerName, string? purchaseInfo)
    {
        var greeting = !string.IsNullOrEmpty(customerName) ? $"{customerName} عزیز،" : "مشتری عزیز،";
        var purchase = !string.IsNullOrEmpty(purchaseInfo) ? $" برای {purchaseInfo}" : string.Empty;
        return $"{greeting} از خرید شما{purchase} ممنونیم. لطفاً نظر خود را با ما در میان بگذارید:\n{inv.SurveyLink}";
    }
}
