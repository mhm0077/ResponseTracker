using Microsoft.AspNetCore.Mvc;
using ResponseTracker.DTOs;
using ResponseTracker.Services;

namespace ResponseTracker.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SurveysController(ISurveyService surveyService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<SurveyDto>>> GetAll() => Ok(await surveyService.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<SurveyDto>> GetById(int id)
    {
        var survey = await surveyService.GetByIdAsync(id);
        return survey is null ? NotFound() : Ok(survey);
    }

    [HttpPost]
    public async Task<ActionResult<SurveyDto>> Create(CreateSurveyDto dto)
    {
        var created = await surveyService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<SurveyDto>> Update(int id, UpdateSurveyDto dto)
    {
        var updated = await surveyService.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await surveyService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{surveyId}/questions")]
    public async Task<ActionResult<QuestionDto>> AddQuestion(int surveyId, CreateQuestionDto dto)
    {
        var question = await surveyService.AddQuestionAsync(surveyId, dto);
        return Ok(question);
    }

    [HttpDelete("questions/{questionId}")]
    public async Task<IActionResult> DeleteQuestion(int questionId)
    {
        var deleted = await surveyService.DeleteQuestionAsync(questionId);
        return deleted ? NoContent() : NotFound();
    }
}
