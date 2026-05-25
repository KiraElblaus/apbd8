namespace APBD_TASK_7.Controllers;
using Microsoft.AspNetCore.Mvc;
using APBD_TASK_7.DTOs;
using APBD_TASK_7.Services;

[ApiController]
[Route("api/[controller]")]
public class SubmissionsController : ControllerBase
{
    private readonly SubmissionService _submissionService;

    public SubmissionsController(SubmissionService submissionService)
    {
        _submissionService = submissionService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateSubmission([FromBody] CreateSubmissionDto dto)
    {
        var error = await _submissionService.CreateSubmissionAsync(dto);
        if (error != null)
        {
            if (error.Contains("already submitted")) return Conflict(error);
            return BadRequest(error);
        }
        return StatusCode(201);
    }

    [HttpPut("{idSubmission}/grade")]
    public async Task<IActionResult> GradeSubmission(int idSubmission, [FromBody] GradeSubmissionDto dto)
    {
        var error = await _submissionService.GradeSubmissionAsync(idSubmission, dto);
        if (error != null)
        {
            if (error.Contains("not found")) return NotFound(error);
            return BadRequest(error);
        }
        return Ok();
    }

    [HttpDelete("{idSubmission}")]
    public async Task<IActionResult> DeleteSubmission(int idSubmission)
    {
        var error = await _submissionService.DeleteSubmissionAsync(idSubmission);
        if (error != null)
        {
            if (error.Contains("not found")) return NotFound(error);
            return BadRequest(error);
        }
        return NoContent();
    }
}