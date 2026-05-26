namespace WebApplication1.DTO;

public record CreateSubmissionDto(
    int AssignmentId,
    int StudentId,
    string RepositoryUrl
);