using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.DataLayer.Interfaces
{
    /// <summary>
    /// Giao diện hợp đồng thao tác dữ liệu cho thực thể Nhà xuất bản (Publishers).
    /// </summary>
    public interface IPublisherRepository : ICommonRepository<Publisher>
    {
        Task<IEnumerable<PublisherDTO>> SearchAsync(string? search, string? sort);
        Task<int> UsageCountAsync(int id);
        Task<int> SecondaryUsageCountAsync(int id);
    }
}
