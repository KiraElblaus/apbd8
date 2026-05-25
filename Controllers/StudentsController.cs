namespace APBD_TASK_7.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APBD_TASK_7.Data;
using APBD_TASK_7.DTOs;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly UniversityTasksDbContext _context;

    public StudentsController(UniversityTasksDbContext context)
    {
        _context = context;
    }

    [HttpGet("{idStudent}/dashboard")]
    public async Task<IActionResult> GetDashboard(int idStudent)
    {
        var student = await _context.Students
            .AsNoTracking()
            .Where(s => s.StudentId == idStudent)
            .Select(s => new StudentDashboardDto
            {
                IdStudent = s.StudentId,
                IndexNumber = s.IndexNumber,
                FullName = s.FirstName + " " + s.LastName,
                IsActive = s.IsActive,
                EnrolledCourses = s.Enrollments.Select(e => e.Course.Name).ToList(),
                Submissions = s.Submissions.Select(sub => new SubmissionDto
                {
                    IdSubmission = sub.SubmissionId,
                    AssignmentTitle = sub.Assignment.Title,
                    RepositoryUrl = sub.RepositoryUrl,
                    Status = sub.Status,
                    Score = sub.Score,
                    Feedback = sub.Feedback
                }).ToList()
            })
            .FirstOrDefaultAsync();

        if (student == null) return NotFound();

        return Ok(student);
    }
}