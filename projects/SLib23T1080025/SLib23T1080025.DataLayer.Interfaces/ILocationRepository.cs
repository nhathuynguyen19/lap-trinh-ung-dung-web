using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.DataLayer.Interfaces
{
    /// <summary>
    /// Giao diện hợp đồng thao tác dữ liệu cho thực thể Vị trí kho sách (Locations).
    /// </summary>
    public interface ILocationRepository : ICommonRepository<Location>
    {
        Task<IEnumerable<LocationDTO>> SearchAsync(string? search, string? sort);
        Task<int> UsageCountAsync(int id);
        Task<int> SecondaryUsageCountAsync(int id);
    }
}
