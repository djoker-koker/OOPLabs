using System.ComponentModel.DataAnnotations;

namespace Logic.DTOs.Instructors;

public class InstructorUpdateDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? Department { get; set; }
}
