using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.Models.DTOs
{
    /// <summary>
    /// DTO đại diện cho một bản sao cuốn sách (BookCopy) dùng hiển thị,
    /// kế thừa thực thể BookCopy và bổ sung tên vị trí lưu trữ.
    /// </summary>
    public class BookCopyDTO : BookCopy
    {
        /// <summary>
        /// Tên vị trí lưu trữ, ánh xạ từ cột "LocationName" của bảng Locations
        /// qua LEFT JOIN; null khi bản sao chưa gán vị trí.
        /// </summary>
        public string? LocationName { get; set; }
    }
}
