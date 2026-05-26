



using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTO;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class SubmissionService
{
    private readonly UniversityTasksDbContext _context;

    public SubmissionService(UniversityTasksDbContext context)
    {
        _context = context;
    }

    public async Task<Submission> CreateSubmissionAsync(CreateSubmissionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.RepositoryUrl) || !dto.RepositoryUrl.StartsWith("https://"))
        {
            throw new ArgumentException("Repository URL cannot be blank and must start with 'https://'.");
        }

        var student = await _context.Students.AsNoTracking().FirstOrDefaultAsync(s => s.StudentId == dto.StudentId);
        if (student == null) throw new KeyNotFoundException("Student not found.");
        if (!student.IsActive) throw new InvalidOperationException("Student is not active.");

        var assignment = await _context.Assignments.AsNoTracking().FirstOrDefaultAsync(a => a.AssignmentId == dto.AssignmentId);
        if (assignment == null) throw new KeyNotFoundException("Assignment not found.");
        if (!assignment.IsPublished) throw new InvalidOperationException("Assignment is not published.");

        var isEnrolled = await _context.Enrollments.AsNoTracking()
            .AnyAsync(e => e.StudentId == dto.StudentId && 
                           e.CourseId == assignment.CourseId && 
                           (e.Status == "Active" || e.Status == "Completed"));
        if (!isEnrolled) throw new InvalidOperationException("Student must be actively enrolled or completed the course.");

        var alreadySubmitted = await _context.Submissions.AsNoTracking()
            .AnyAsync(s => s.AssignmentId == dto.AssignmentId && s.StudentId == dto.StudentId);
        if (alreadySubmitted) throw new InvalidOperationException("CONFLICT: Student has already submitted this assignment.");

        string status = assignment.IsOverdue(DateTime.Now) ? "Late" : "Submitted"; 
        
        var newSubmission = new Submission
        {
            AssignmentId = dto.AssignmentId,
            StudentId = dto.StudentId,
            RepositoryUrl = dto.RepositoryUrl,
            SubmittedAt = DateTime.Now,
            Status = status
        };

        _context.Submissions.Add(newSubmission);
        await _context.SaveChangesAsync();
        return newSubmission;
    }

    public async Task GradeSubmissionAsync(int idSubmission, GradeSubmissionDto dto)
    {
        var submission = await _context.Submissions
            .Include(s => s.Assignment)
            .FirstOrDefaultAsync(s => s.SubmissionId == idSubmission);

        if (submission == null) throw new KeyNotFoundException("Submission not found.");

        if (dto.Score < 0 || dto.Score > submission.Assignment.MaxPoints)
        {
            throw new ArgumentException($"Score must be between 0 and {submission.Assignment.MaxPoints}.");
        }

        submission.Score = dto.Score;
        submission.Feedback = dto.Feedback;
        submission.Status = "Graded";

        await _context.SaveChangesAsync();
    }

    public async Task DeleteSubmissionAsync(int idSubmission)
    {
        var submission = await _context.Submissions.FindAsync(idSubmission);
        if (submission == null) throw new KeyNotFoundException("Submission not found.");

        if (submission.Status == "Graded")
        {
            throw new InvalidOperationException("A graded submission cannot be deleted.");
        }

        _context.Submissions.Remove(submission);
        await _context.SaveChangesAsync();
    }
}