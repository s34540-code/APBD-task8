using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTO;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController:ControllerBase
{
    
    private readonly UniversityTasksDbContext _context;

    public CoursesController(UniversityTasksDbContext context)
    {
        _context = context;
    }



    [HttpGet]
    public async Task<IActionResult> GetCourses([FromQuery] bool activeOnly = true)
    {
        var query = _context.Courses.AsNoTracking();


        if (activeOnly)
        {
            query = query.Where(c => c.IsActive == true);
        }

        var courses = await query.Select(
            c => new CourseDto(
                c.CourseId,
                c.Code,
                c.Name,
                c.Credits,
                c.Assignments.Count)).ToListAsync();
        
        
        return Ok(courses);

    }


    [HttpGet("{idCourse:int}/assignments")]
    public async Task<IActionResult> GetCourseAssignments(int idCourse,
        [FromQuery] bool publishedOnly = true)
    {
        var course = await _context.Courses.AnyAsync(c => c.CourseId == idCourse);

        if (!course)
        {
            return NotFound($"Course with id {idCourse} not found");
        }
        
        var query = _context.Assignments.
            AsNoTracking().Where(a => a.CourseId == idCourse);

        if (publishedOnly)
        {
            query = query.Where(a => a.IsPublished == true);
        }
        
        var assingments = await query.
            Select(a => new AssignmentDto(
                a.AssignmentId,
                a.Title,
                a.DueDate,
                a.MaxPoints,
                a.IsPublished,
                a.Submissions.Count)).ToListAsync();
        
        
        return Ok(assingments);
    }
    
}