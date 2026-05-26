namespace WebApplication1.DTO;


public record StudentDashboardDto(int IdStudent, string IndexNumber, string FullName, bool IsActive, 
    List<string> Enrollments, List<string> Submissions);