namespace WebApplication1.DTO;

public record CourseDto(int IdCourse, string Code, string Name, 
    int Credits, int AssignmentCount);