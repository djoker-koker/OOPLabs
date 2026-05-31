using Logic.DTOs;
using Logic.DTOs.Enrollments;

namespace Logic.Services.Enrollments;

public interface IEnrollmentService
{
    Task<PagedResult<EnrollmentDto>> GetAllAsync(int page, int pageSize, int? studentId, int? courseId, DateTime? fromDate, DateTime? toDate, string? grade);
    Task<EnrollmentDto> GetByIdAsync(int id);
    Task<EnrollmentDto> CreateAsync(EnrollmentCreateDto dto);
    Task<EnrollmentDto> UpdateAsync(int id, EnrollmentUpdateDto dto);
    Task DeleteAsync(int id);
    // Дополнительные методы для удобства
    Task EnrollStudentAsync(int studentId, int courseId, DateTime? enrollmentDate);
    Task UnenrollStudentAsync(int studentId, int courseId);
    Task UpdateGradeAsync(int studentId, int courseId, string? grade);
}
