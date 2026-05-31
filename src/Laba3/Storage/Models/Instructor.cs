using System.ComponentModel.DataAnnotations;

namespace Storage.Models;

public class Instructor
{
    public int Id { get; set; }
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(150)]
    public string? Department { get; set; }
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
