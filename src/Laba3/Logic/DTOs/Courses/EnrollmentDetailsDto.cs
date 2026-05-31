namespace Logic.DTOs.Courses;

public class EnrollmentDetailsDto
{
    public int EnrollmentId { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string StudentEmail { get; set; } = string.Empty;
    public DateTime EnrollmentDate { get; set; }
    public string? Grade { get; set; }
}
