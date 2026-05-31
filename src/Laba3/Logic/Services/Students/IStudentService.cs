using Logic.DTOs;
using Logic.DTOs.Students;

namespace Logic.Services.Students;

public interface IStudentService
{
    Task<PagedResult<StudentDto>> GetAllAsync(int page, int pageSize, string? nameFilter, DateTime? enrolledAfter);
    Task<StudentDto> GetByIdAsync(int id);
    Task<StudentDto> CreateAsync(StudentCreateDto dto);
    Task<StudentDto> UpdateAsync(int id, StudentUpdateDto dto);
    Task DeleteAsync(int id);
}
