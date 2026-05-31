using System.ComponentModel.DataAnnotations;

namespace Logic.DTOs.Enrollments;

public class EnrollmentCreateDto
{
    [Required]
    public int StudentId { get; set; }

    [Required]
    public int CourseId { get; set; }

    public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;
    public string? Grade { get; set; }
}
