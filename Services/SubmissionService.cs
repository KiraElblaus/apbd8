namespace APBD_TASK_7.Services;
using Microsoft.EntityFrameworkCore;
using APBD_TASK_7.Data;
using APBD_TASK_7.DTOs;
using APBD_TASK_7.Models;

public class SubmissionService
{
    private readonly UniversityTasksDbContext _context;

    public SubmissionService(UniversityTasksDbContext context)
    {
        _context = context;
    }

    public async Task<string> CreateSubmissionAsync(CreateSubmissionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.RepositoryUrl) || !dto.RepositoryUrl.StartsWith("https://"))
            return "Repository URL must start with https://";

        var student = await _context.Students.FindAsync(dto.StudentId);
        if (student == null || !student.IsActive)
            return "Student does not exist or is inactive.";

        var assignment = await _context.Assignments.FindAsync(dto.AssignmentId);
        if (assignment == null || !assignment.IsPublished)
            return "Assignment does not exist or is not published.";

        var enrollment = await _context.Enrollments
            .FirstOrDefaultAsync(e => e.StudentId == dto.StudentId && e.CourseId == assignment.CourseId);
        if (enrollment == null || (enrollment.Status != "Active" && enrollment.Status != "Completed"))
            return "Student is not actively enrolled in the course for this assignment.";

        var duplicate = await _context.Submissions
            .AnyAsync(s => s.StudentId == dto.StudentId && s.AssignmentId == dto.AssignmentId);
        if (duplicate)
            return "Student has already submitted this assignment.";

        var submission = new Submission
        {
            AssignmentId = dto.AssignmentId,
            StudentId = dto.StudentId,
            RepositoryUrl = dto.RepositoryUrl,
            Status = assignment.DueDate < DateTime.UtcNow ? "Late" : "Submitted"
        };

        _context.Submissions.Add(submission);
        await _context.SaveChangesAsync();
        return null; 
    }

    public async Task<string> GradeSubmissionAsync(int idSubmission, GradeSubmissionDto dto)
    {
        var submission = await _context.Submissions
            .Include(s => s.Assignment)
            .FirstOrDefaultAsync(s => s.SubmissionId == idSubmission);

        if (submission == null) return "Submission not found.";
        if (dto.Score < 0 || dto.Score > submission.Assignment.MaxPoints)
            return $"Score must be between 0 and {submission.Assignment.MaxPoints}.";
        
        submission.Score = dto.Score;
        submission.Feedback = dto.Feedback;
        submission.Status = "Graded";

        await _context.SaveChangesAsync();
        return null;
    }

    public async Task<string> DeleteSubmissionAsync(int idSubmission)
    {
        var submission = await _context.Submissions.FindAsync(idSubmission);
        if (submission == null) return "Submission not found.";
        if (submission.Status == "Graded") return "Cannot delete a graded submission.";

        _context.Submissions.Remove(submission);
        await _context.SaveChangesAsync();
        return null;
    }
}