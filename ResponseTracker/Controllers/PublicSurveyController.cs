using Microsoft.AspNetCore.Mvc;
using ResponseTracker.DTOs;
using ResponseTracker.Services;

namespace ResponseTracker.Controllers;

/// <summary>
/// Endpoints عمومی برای مشتری — دسترسی با token
/// </summary>
[ApiController]
[Route("api/s")]
public class PublicSurveyController(IInvitationService invitationService, IResponseService responseService) : ControllerBase
{
    [HttpGet("{token}")]
    public async Task<ActionResult<PublicSurveyDto>> GetSurvey(string token)
    {
        var survey = await invitationService.GetPublicSurveyByTokenAsync(token);
        if (survey is null) return NotFound(new { message = "لینک نظرسنجی معتبر نیست یا منقضی شده است." });
        return Ok(survey);
    }

    [HttpPost("{token}/submit")]
    public async Task<ActionResult<ResponseDto>> Submit(string token, List<SubmitAnswerDto> answers)
    {
        var (response, error) = await responseService.SubmitByTokenAsync(token, answers);
        if (error is not null) return BadRequest(new { message = error });
        return Ok(response);
    }
}
