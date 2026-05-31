using System.ComponentModel.DataAnnotations;

namespace Logic.DTOs.Enrollments;

public class EnrollmentUpdateDto
{
    public DateTime? EnrollmentDate { get; set; }

    [MaxLength(2)]
    public string? Grade { get; set; }
}
