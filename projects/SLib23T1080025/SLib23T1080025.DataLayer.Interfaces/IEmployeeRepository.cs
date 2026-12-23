using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;
namespace SLib23T1080025.DataLayer.Interfaces;
public interface IEmployeeRepository
{
    Task<EmployeeSearchResult> SearchAsync(string? keyword, bool? isWorking, int page, int pageSize);
    Task<EmployeeDTO?> GetAsync(int id);
    Task<EmployeeDTO?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email, int? excludingEmployeeId);
    Task<int> AddAsync(Employee data);
    Task<bool> UpdateProfileAsync(Employee data);
    Task<bool> UpdatePasswordHashAsync(int id, string passwordHash);
    Task<bool> SetWorkingAsync(int id, bool isWorking);
    Task<bool> IsUsedAsync(int id);
    Task<bool> DeleteAsync(int id);
}
