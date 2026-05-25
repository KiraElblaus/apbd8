namespace APBD_TASK_7.DTOs;

public class SubmissionDto
{
    public int IdSubmission { get; set; }
    public string StudentName { get; set; }
    public string AssignmentTitle { get; set; }
    public string RepositoryUrl { get; set; }
    public string Status { get; set; }
    public int? Score { get; set; }
    public string Feedback { get; set; }
}