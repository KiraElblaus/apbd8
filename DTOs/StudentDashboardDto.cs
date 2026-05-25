namespace APBD_TASK_7.DTOs;

public class StudentDashboardDto
{
    public int IdStudent { get; set; }
    public string IndexNumber { get; set; }
    public string FullName { get; set; }
    public bool IsActive { get; set; }
    public List<string> EnrolledCourses { get; set; } = new();
    public List<SubmissionDto> Submissions { get; set; } = new();
}