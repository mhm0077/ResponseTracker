using Microsoft.AspNetCore.Mvc;
using ResponseTracker.DTOs;
using ResponseTracker.Services;

namespace ResponseTracker.Controllers;

[ApiController]
[Route("api/surveys/{surveyId}/responses")]
public class ResponsesController(IResponseService responseService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ResponseDto>> Submit(int surveyId, SubmitResponseDto dto)
    {
        var response = await responseService.SubmitAsync(surveyId, dto);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<List<ResponseDto>>> GetBySurvey(int surveyId) =>
        Ok(await responseService.GetBySurveyAsync(surveyId));

    [HttpGet("results")]
    public async Task<ActionResult<SurveyResultDto>> GetResults(int surveyId)
    {
        var results = await responseService.GetResultsAsync(surveyId);
        return results is null ? NotFound() : Ok(results);
    }
}
