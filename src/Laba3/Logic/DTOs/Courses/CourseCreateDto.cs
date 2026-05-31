using System.ComponentModel.DataAnnotations;

namespace Logic.DTOs.Courses;

public class CourseCreateDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Range(1, 10)]
    public int Credits { get; set; } = 3;

    [Required]
    public int InstructorId { get; set; }
}
