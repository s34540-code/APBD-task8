namespace WebApplication1.DTO;


public record SubmissionDto(int IdSubmission, string StudentName, string AssignmentTitle, 
    string RepositoryUrl, 
    string Status, int? Score, string? Feedback);