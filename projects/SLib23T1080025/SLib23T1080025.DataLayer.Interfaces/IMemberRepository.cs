using System.Threading.Tasks;
using SLib23T1080025.Models.DTOs;
using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.DataLayer.Interfaces
{
    /// <summary>
    /// Giao diện hợp đồng thao tác dữ liệu cho thực thể Thành viên (Members).
    /// Giao diện này KHÔNG kế thừa ICommonRepository và chỉ định các method cụ thể cho tính năng thành viên.
    /// </summary>
    public interface IMemberRepository
    {
        /// <summary>
        /// Tìm/lọc thành viên theo tên (contains), loại thành viên và trạng thái, có phân trang.
        /// </summary>
        Task<MemberSearchResult> SearchAsync(string? name, int? memberTypeId, string? status, int page, int pageSize);

        /// <summary>
        /// Lấy thông tin chi tiết một thành viên kèm tên loại thành viên theo id.
        /// </summary>
        Task<MemberDTO?> GetAsync(int id);

        /// <summary>
        /// Hồ sơ chi tiết kèm chính sách mượn, sách đang mượn và toàn bộ lịch sử.
        /// </summary>
        Task<MemberDetailsDTO?> GetDetailsAsync(int id);

        /// <summary>
        /// Thêm mới một thành viên. Trả về khóa chính vừa sinh.
        /// </summary>
        Task<int> AddAsync(Member data);

        /// <summary>
        /// Cập nhật chỉ các trường hồ sơ (profile), không bao gồm trạng thái/hết hạn/đăng ký.
        /// </summary>
        Task<bool> UpdateProfileAsync(Member data);

        /// <summary>
        /// Cập nhật trạng thái thẻ thành viên.
        /// </summary>
        Task<bool> UpdateStatusAsync(int id, string status);

        /// <summary>
        /// Cập nhật ngày hết hạn và trạng thái thẻ thành viên.
        /// </summary>
        Task<bool> UpdateExpiryAndStatusAsync(int id, DateOnly expiry, string status);

        /// <summary>
        /// Kiểm tra thành viên có đang được tham chiếu từ bảng Loans hay không.
        /// </summary>
        Task<bool> IsUsedAsync(int id);

        /// <summary>
        /// Xóa cứng một thành viên theo id.
        /// </summary>
        Task<bool> DeleteAsync(int id);
    }
}
