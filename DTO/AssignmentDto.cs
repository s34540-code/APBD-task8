namespace WebApplication1.DTO;


public record AssignmentDto(int IdAssignment, string Title, DateTime DueDate, 
    int MaxPoints, bool IsPublished, int SubmissionCount);