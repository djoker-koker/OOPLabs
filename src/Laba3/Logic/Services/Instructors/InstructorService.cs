using Logic.DTOs;
using Logic.DTOs.Instructors;
using Logic.Exceptions;
using Microsoft.EntityFrameworkCore;
using Storage;
using Storage.Models;

namespace Logic.Services.Instructors;

public class InstructorService : IInstructorService
{
    private readonly AppDbContext _db;

    public InstructorService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResult<InstructorDto>> GetAllAsync(int page, int pageSize, string? nameFilter, string? departmentFilter)
    {
        IQueryable<Instructor> query = _db.Instructors.Include(i => i.Courses);

        if (!string.IsNullOrWhiteSpace(nameFilter))
            query = query.Where(i => i.Name.Contains(nameFilter));
        if (!string.IsNullOrWhiteSpace(departmentFilter))
            query = query.Where(i => i.Department != null && i.Department.Contains(departmentFilter));

        var total = await query.CountAsync();
        var instructors = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<InstructorDto>
        {
            Items = instructors.Select(MapToDto).ToList(),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<InstructorDto> GetByIdAsync(int id)
    {
        var instructor = await _db.Instructors
            .Include(i => i.Courses)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (instructor == null)
            throw new NotFoundException($"Instructor with ID {id} not found.");

        return MapToDto(instructor);
    }

    public async Task<InstructorDto> CreateAsync(InstructorCreateDto dto)
    {
        var instructor = new Instructor
        {
            Name = dto.Name,
            Department = dto.Department
        };

        _db.Instructors.Add(instructor);
        await _db.SaveChangesAsync();

        return MapToDto(instructor);
    }

    public async Task<InstructorDto> UpdateAsync(int id, InstructorUpdateDto dto)
    {
        var instructor = await _db.Instructors.FindAsync(id);
        if (instructor == null)
            throw new NotFoundException($"Instructor with ID {id} not found.");

        instructor.Name = dto.Name;
        instructor.Department = dto.Department;

        await _db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var instructor = await _db.Instructors
            .Include(i => i.Courses)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (instructor == null)
            throw new NotFoundException($"Instructor with ID {id} not found.");

        if (instructor.Courses.Any())
            throw new ConflictException("Cannot delete instructor who has assigned courses. Reassign or delete courses first.");

        _db.Instructors.Remove(instructor);
        await _db.SaveChangesAsync();
    }

    private static InstructorDto MapToDto(Instructor i)
    {
        return new InstructorDto
        {
            Id = i.Id,
            Name = i.Name,
            Department = i.Department,
            Courses = i.Courses.Select(c => new CourseSummaryDto
            {
                CourseId = c.Id,
                Title = c.Title,
                Credits = c.Credits
            }).ToList()
        };
    }
}
