using Logic.DTOs;
using Logic.DTOs.Courses;
using Logic.Exceptions;
using Microsoft.EntityFrameworkCore;
using Storage;
using Storage.Models;

namespace Logic.Services.Courses;

public class CourseService : ICourseService
{
    private readonly AppDbContext _db;

    public CourseService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<CourseDto>> GetAllAsync(int page, int pageSize, int? instructorIdFilter, int? minCredits)
    {
        IQueryable<Course> query = _db.Courses
            .Include(c => c.Instructor)
            .Include(c => c.Enrollments).ThenInclude(e => e.Student);

        if (instructorIdFilter.HasValue)
            query = query.Where(c => c.InstructorId == instructorIdFilter.Value);
        if (minCredits.HasValue)
            query = query.Where(c => c.Credits >= minCredits.Value);

        var total = await query.CountAsync();
        var courses = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<CourseDto>
        {
            Items = courses.Select(MapToDto).ToList(),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<CourseDto> GetByIdAsync(int id)
    {
        var course = await _db.Courses
            .Include(c => c.Instructor)
            .Include(c => c.Enrollments).ThenInclude(e => e.Student)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
            throw new NotFoundException($"Course with ID {id} not found.");

        return MapToDto(course);
    }

    public async Task<CourseDto> CreateAsync(CourseCreateDto dto)
    {
        var instructor = await _db.Instructors.FindAsync(dto.InstructorId);
        if (instructor == null)
            throw new NotFoundException($"Instructor with ID {dto.InstructorId} not found.");

        var course = new Course
        {
            Title = dto.Title,
            Credits = dto.Credits,
            InstructorId = dto.InstructorId
        };

        _db.Courses.Add(course);
        await _db.SaveChangesAsync();

        // загрузим связанные данные для возврата
        return await GetByIdAsync(course.Id);
    }

    public async Task<CourseDto> UpdateAsync(int id, CourseUpdateDto dto)
    {
        var course = await _db.Courses.FindAsync(id);
        if (course == null)
            throw new NotFoundException($"Course with ID {id} not found.");

        if (dto.InstructorId.HasValue)
        {
            var instructor = await _db.Instructors.FindAsync(dto.InstructorId.Value);
            if (instructor == null)
                throw new NotFoundException($"Instructor with ID {dto.InstructorId.Value} not found.");
            course.InstructorId = dto.InstructorId.Value;
        }

        course.Title = dto.Title;
        course.Credits = dto.Credits;

        await _db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var course = await _db.Courses
            .Include(c => c.Enrollments)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
            throw new NotFoundException($"Course with ID {id} not found.");

        if (course.Enrollments.Any())
            throw new ConflictException("Cannot delete course with active enrollments.");

        _db.Courses.Remove(course);
        await _db.SaveChangesAsync();
    }

    private static CourseDto MapToDto(Course c)
    {
        return new CourseDto
        {
            Id = c.Id,
            Title = c.Title,
            Credits = c.Credits,
            InstructorId = c.InstructorId,
            InstructorName = c.Instructor.Name,
            InstructorDepartment = c.Instructor.Department,
            Enrollments = c.Enrollments.Select(e => new EnrollmentDetailsDto
            {
                EnrollmentId = e.Id,
                StudentId = e.StudentId,
                StudentName = e.Student.Name,
                StudentEmail = e.Student.Email,
                EnrollmentDate = e.EnrollmentDate,
                Grade = e.Grade
            }).ToList()
        };
    }
}
