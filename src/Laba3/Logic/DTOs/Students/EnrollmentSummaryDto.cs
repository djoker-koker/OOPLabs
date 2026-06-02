namespace Logic.DTOs.Students;

public class EnrollmentSummaryDto
{
    public int EnrollmentId { get; set; }
    public int CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public DateTime EnrollmentDate { get; set; }
    public string? Grade { get; set; }
}
