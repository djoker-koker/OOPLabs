using Logic.DTOs.Enrollments;
using Logic.Services.Enrollments;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/enrollments")]
public class EnrollmentsController : ControllerBase
{
    private readonly IEnrollmentService _enrollmentService;

    public EnrollmentsController(IEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10,
        [FromQuery] int? studentId = null, [FromQuery] int? courseId = null,
        [FromQuery] DateTime? fromDate = null, [FromQuery] DateTime? toDate = null,
        [FromQuery] string? grade = null)
    {
        var result = await _enrollmentService.GetAllAsync(page, pageSize, studentId, courseId, fromDate, toDate, grade);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _enrollmentService.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EnrollmentCreateDto dto)
    {
        var result = await _enrollmentService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] EnrollmentUpdateDto dto)
    {
        var result = await _enrollmentService.UpdateAsync(id, dto);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _enrollmentService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPost("/api/students/{studentId}/courses/{courseId}")]
    public async Task<IActionResult> EnrollStudent(int studentId, int courseId)
    {
        await _enrollmentService.EnrollStudentAsync(studentId, courseId, null);
        return NoContent();
    }

    [HttpDelete("/api/students/{studentId}/courses/{courseId}")]
    public async Task<IActionResult> UnenrollStudent(int studentId, int courseId)
    {
        await _enrollmentService.UnenrollStudentAsync(studentId, courseId);
        return NoContent();
    }

    [HttpPut("/api/students/{studentId}/courses/{courseId}")]
    public async Task<IActionResult> UpdateGrade(int studentId, int courseId, [FromBody] string? grade)
    {
        await _enrollmentService.UpdateGradeAsync(studentId, courseId, grade);
        return NoContent();
    }
}
