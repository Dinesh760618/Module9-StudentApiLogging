
using Microsoft.AspNetCore.Mvc;
using Module9_StudentApiLogging.Models;

namespace Module9_StudentApiLogging.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly ILogger<StudentsController> _logger;

    private static readonly List<Student> students = new()
    {
        new Student { Id = 1, Name = "Arjun", Department = "ECE" },
        new Student { Id = 2, Name = "Priya", Department = "CSE" },
        new Student { Id = 3, Name = "Karthik", Department = "IT" }
    };

    public StudentsController(ILogger<StudentsController> logger)
    {
        _logger = logger;
    }

    [HttpGet("{id}")]
    public IActionResult GetStudentById(int id)
    {
        try
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                _logger.LogWarning("Student with ID {StudentId} was not found", id);
                return NotFound(new { message = "Student not found" });
            }

            _logger.LogInformation("Student with ID {StudentId} was successfully retrieved", id);

            return Ok(student);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unexpected error occurred while retrieving student with ID {StudentId}", id);
            return StatusCode(500, new { message = "An internal server error occurred" });
        }
    }

    [HttpGet("test-error")]
    public IActionResult TestError()
    {
        try
        {
            throw new InvalidOperationException("Simulated unexpected error");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unexpected error occurred during the test operation");
            return StatusCode(500, new { message = "An internal server error occurred" });
        }
    }
}
