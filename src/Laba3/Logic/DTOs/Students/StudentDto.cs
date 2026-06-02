namespace Logic.DTOs.Students;

public class StudentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime EnrollmentDate { get; set; }
    public List<EnrollmentSummaryDto> Enrollments { get; set; } = new();
}
