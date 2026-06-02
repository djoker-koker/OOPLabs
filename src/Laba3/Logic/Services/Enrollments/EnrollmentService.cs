using Logic.DTOs;
using Logic.DTOs.Enrollments;
using Logic.Exceptions;
using Microsoft.EntityFrameworkCore;
using Storage;
using Storage.Models;

namespace Logic.Services.Enrollments;

public class EnrollmentService : IEnrollmentService
{
    private readonly AppDbContext _db;

    public EnrollmentService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<EnrollmentDto>> GetAllAsync(int page, int pageSize, int? studentId, int? courseId, DateTime? fromDate, DateTime? toDate, string? grade)
    {
        IQueryable<Enrollment> query = _db.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course);

        if (studentId.HasValue)
            query = query.Where(e => e.StudentId == studentId.Value);
        if (courseId.HasValue)
            query = query.Where(e => e.CourseId == courseId.Value);
        if (fromDate.HasValue)
            query = query.Where(e => e.EnrollmentDate >= fromDate.Value);
        if (toDate.HasValue)
            query = query.Where(e => e.EnrollmentDate <= toDate.Value);
        if (!string.IsNullOrWhiteSpace(grade))
            query = query.Where(e => e.Grade == grade);

        var total = await query.CountAsync();
        var enrollments = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<EnrollmentDto>
        {
            Items = enrollments.Select(MapToDto).ToList(),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<EnrollmentDto> GetByIdAsync(int id)
    {
        var enrollment = await _db.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (enrollment == null)
            throw new NotFoundException($"Enrollment with ID {id} not found.");

        return MapToDto(enrollment);
    }

    public async Task<EnrollmentDto> CreateAsync(EnrollmentCreateDto dto)
    {
        var student = await _db.Students.FindAsync(dto.StudentId);
        if (student == null)
            throw new NotFoundException($"Student with ID {dto.StudentId} not found.");

        var course = await _db.Courses.FindAsync(dto.CourseId);
        if (course == null)
            throw new NotFoundException($"Course with ID {dto.CourseId} not found.");

        if (await _db.Enrollments.AnyAsync(e => e.StudentId == dto.StudentId && e.CourseId == dto.CourseId))
            throw new ConflictException($"Student already enrolled in this course.");

        var enrollment = new Enrollment
        {
            StudentId = dto.StudentId,
            CourseId = dto.CourseId,
            EnrollmentDate = dto.EnrollmentDate,
            Grade = dto.Grade
        };

        _db.Enrollments.Add(enrollment);
        await _db.SaveChangesAsync();

        return MapToDto(enrollment);
    }

    public async Task<EnrollmentDto> UpdateAsync(int id, EnrollmentUpdateDto dto)
    {
        var enrollment = await _db.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Course)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (enrollment == null)
            throw new NotFoundException($"Enrollment with ID {id} not found.");

        if (dto.EnrollmentDate.HasValue)
            enrollment.EnrollmentDate = dto.EnrollmentDate.Value;

        enrollment.Grade = dto.Grade; // может быть null

        await _db.SaveChangesAsync();
        return MapToDto(enrollment);
    }

    public async Task DeleteAsync(int id)
    {
        var enrollment = await _db.Enrollments.FindAsync(id);
        if (enrollment == null)
            throw new NotFoundException($"Enrollment with ID {id} not found.");

        _db.Enrollments.Remove(enrollment);
        await _db.SaveChangesAsync();
    }

    public async Task EnrollStudentAsync(int studentId, int courseId, DateTime? enrollmentDate)
    {
        var dto = new EnrollmentCreateDto
        {
            StudentId = studentId,
            CourseId = courseId,
            EnrollmentDate = enrollmentDate ?? DateTime.UtcNow
        };
        await CreateAsync(dto);
    }

    public async Task UnenrollStudentAsync(int studentId, int courseId)
    {
        var enrollment = await _db.Enrollments
            .FirstOrDefaultAsync(e => e.StudentId == studentId && e.CourseId == courseId);

        if (enrollment == null)
            throw new NotFoundException("Enrollment not found.");

        _db.Enrollments.Remove(enrollment);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateGradeAsync(int studentId, int courseId, string? grade)
    {
        var enrollment = await _db.Enrollments
            .FirstOrDefaultAsync(e => e.StudentId == studentId && e.CourseId == courseId);

        if (enrollment == null)
            throw new NotFoundException("Enrollment not found.");

        enrollment.Grade = grade;
        await _db.SaveChangesAsync();
    }

    private static EnrollmentDto MapToDto(Enrollment e)
    {
        return new EnrollmentDto
        {
            Id = e.Id,
            StudentId = e.StudentId,
            StudentName = e.Student.Name,
            CourseId = e.CourseId,
            CourseTitle = e.Course.Title,
            EnrollmentDate = e.EnrollmentDate,
            Grade = e.Grade
        };
    }
}
