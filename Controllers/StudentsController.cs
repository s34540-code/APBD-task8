using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTO;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsController: ControllerBase
{
    private readonly UniversityTasksDbContext _context;

    public StudentsController(UniversityTasksDbContext context)
    {
        _context = context;
    }

    [HttpGet("{idStudent:int}/dashboard")]
    public async Task<IActionResult> GetStudentDashboard(int idStudent)
    {
        var studentDashboard = await _context.Students
            .AsNoTracking()
            .Where(s => s.StudentId == idStudent)
            .Select(s => new StudentDashboardDto(
                s.StudentId,
                s.IndexNumber,
                s.FullName,
                s.IsActive,
                s.Enrollments.Select(e => $"{e.Course.Name} ({e.Status})").ToList(),
                s.Submissions.Select(sub => $"{sub.Assignment.Title} - Status: {sub.Status}, Score: {(sub.Score.HasValue ? sub.Score.Value.ToString() : "N/A")}").ToList()
            ))
            .FirstOrDefaultAsync();
        
        if (studentDashboard == null)
        {
            return NotFound($"Student with ID {idStudent} does not exist.");
        }

        return Ok(studentDashboard);
    }
    
    
}