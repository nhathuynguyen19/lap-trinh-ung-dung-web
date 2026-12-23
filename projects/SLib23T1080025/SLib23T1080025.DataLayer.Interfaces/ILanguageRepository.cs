using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.DataLayer.Interfaces
{
    /// <summary>
    /// Giao diện hợp đồng thao tác dữ liệu cho thực thể Ngôn ngữ sách (Languages).
    /// </summary>
    public interface ILanguageRepository : ICommonRepository<Language>
    {
        Task<IEnumerable<LanguageDTO>> SearchAsync(string? search, string? sort);
        Task<int> UsageCountAsync(int id);
        Task<int> SecondaryUsageCountAsync(int id);
    }
}
