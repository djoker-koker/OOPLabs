using Logic.DTOs;
using Logic.DTOs.Students;
using Logic.Exceptions;
using Microsoft.EntityFrameworkCore;
using Storage;
using Storage.Models;

namespace Logic.Services.Students;

public class StudentService : IStudentService
{
    private readonly AppDbContext _db;

    public StudentService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<StudentDto>> GetAllAsync(int page, int pageSize, string? nameFilter, DateTime? enrolledAfter)
    {
        IQueryable<Student> query = _db.Students.Include(s => s.Enrollments).ThenInclude(e => e.Course).ThenInclude(c => c.Instructor);

        if (!string.IsNullOrWhiteSpace(nameFilter))
            query = query.Where(s => s.Name.Contains(nameFilter));
        if (enrolledAfter.HasValue)
            query = query.Where(s => s.EnrollmentDate >= enrolledAfter.Value);

        var total = await query.CountAsync();
        var students = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<StudentDto>
        {
            Items = students.Select(MapToDto).ToList(),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<StudentDto> GetByIdAsync(int id)
    {
        var student = await _db.Students
            .Include(s => s.Enrollments).ThenInclude(e => e.Course).ThenInclude(c => c.Instructor)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null)
            throw new NotFoundException($"Student with ID {id} not found.");

        return MapToDto(student);
    }

    public async Task<StudentDto> CreateAsync(StudentCreateDto dto)
    {
        if (await _db.Students.AnyAsync(s => s.Email == dto.Email))
            throw new ConflictException($"Email '{dto.Email}' is already in use.");

        var student = new Student
        {
            Name = dto.Name,
            Email = dto.Email,
            EnrollmentDate = dto.EnrollmentDate
        };

        _db.Students.Add(student);
        await _db.SaveChangesAsync();

        return MapToDto(student);
    }

    public async Task<StudentDto> UpdateAsync(int id, StudentUpdateDto dto)
    {
        var student = await _db.Students.FindAsync(id);
        if (student == null)
            throw new NotFoundException($"Student with ID {id} not found.");

        if (await _db.Students.AnyAsync(s => s.Email == dto.Email && s.Id != id))
            throw new ConflictException($"Email '{dto.Email}' is already in use.");

        student.Name = dto.Name;
        student.Email = dto.Email;
        if (dto.EnrollmentDate.HasValue)
            student.EnrollmentDate = dto.EnrollmentDate.Value;

        await _db.SaveChangesAsync();

        // Загрузим связанные данные
        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var student = await _db.Students
            .Include(s => s.Enrollments)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null)
            throw new NotFoundException($"Student with ID {id} not found.");

        if (student.Enrollments.Any())
            throw new ConflictException($"Cannot delete student with active enrollments.");

        _db.Students.Remove(student);
        await _db.SaveChangesAsync();
    }

    private static StudentDto MapToDto(Student s)
    {
        return new StudentDto
        {
            Id = s.Id,
            Name = s.Name,
            Email = s.Email,
            EnrollmentDate = s.EnrollmentDate,
            Enrollments = s.Enrollments.Select(e => new EnrollmentSummaryDto
            {
                EnrollmentId = e.Id,
                CourseId = e.CourseId,
                CourseTitle = e.Course.Title,
                InstructorName = e.Course.Instructor.Name,
                EnrollmentDate = e.EnrollmentDate,
                Grade = e.Grade
            }).ToList()
        };
    }
}
