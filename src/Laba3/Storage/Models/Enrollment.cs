using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Storage.Models;

public class Enrollment
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTime EnrollmentDate { get; set; }
    [MaxLength(2)]
    public string? Grade { get; set; }
    [ForeignKey(nameof(StudentId))]
    public Student Student { get; set; } = null!;
    [ForeignKey(nameof(CourseId))]
    public Course Course { get; set; } = null!;
}
