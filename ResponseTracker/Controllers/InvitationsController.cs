using Microsoft.AspNetCore.Mvc;
using ResponseTracker.DTOs;
using ResponseTracker.Services;

namespace ResponseTracker.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvitationsController(IInvitationService invitationService) : ControllerBase
{
    private string BaseUrl => $"{Request.Scheme}://{Request.Host}";

    [HttpPost]
    public async Task<ActionResult<InvitationDto>> Create(CreateInvitationDto dto)
    {
        var invitation = await invitationService.CreateAsync(dto, BaseUrl);
        return Ok(invitation);
    }

    [HttpGet]
    public async Task<ActionResult<List<InvitationDto>>> GetAll() =>
        Ok(await invitationService.GetAllAsync(BaseUrl));

    [HttpGet("by-survey/{surveyId}")]
    public async Task<ActionResult<List<InvitationDto>>> GetBySurvey(int surveyId) =>
        Ok(await invitationService.GetBySurveyAsync(surveyId, BaseUrl));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await invitationService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}
