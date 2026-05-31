namespace Logic.DTOs.Courses;

public class CourseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Credits { get; set; }
    public int InstructorId { get; set; }
    public string InstructorName { get; set; } = string.Empty;
    public string? InstructorDepartment { get; set; }
    public List<EnrollmentDetailsDto> Enrollments { get; set; } = new();
}
