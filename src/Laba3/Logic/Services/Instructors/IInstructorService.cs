using Logic.DTOs;
using Logic.DTOs.Instructors;

namespace Logic.Services.Instructors;

public interface IInstructorService
{
    Task<PagedResult<InstructorDto>> GetAllAsync(int page, int pageSize, string? nameFilter, string? departmentFilter);
    Task<InstructorDto> GetByIdAsync(int id);
    Task<InstructorDto> CreateAsync(InstructorCreateDto dto);
    Task<InstructorDto> UpdateAsync(int id, InstructorUpdateDto dto);
    Task DeleteAsync(int id);
}
