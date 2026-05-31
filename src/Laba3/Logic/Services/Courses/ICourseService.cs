using Logic.DTOs;
using Logic.DTOs.Courses;

namespace Logic.Services.Courses;

public interface ICourseService
{
    Task<PagedResult<CourseDto>> GetAllAsync(int page, int pageSize, int? instructorIdFilter, int? minCredits);
    Task<CourseDto> GetByIdAsync(int id);
    Task<CourseDto> CreateAsync(CourseCreateDto dto);
    Task<CourseDto> UpdateAsync(int id, CourseUpdateDto dto);
    Task DeleteAsync(int id);
}
