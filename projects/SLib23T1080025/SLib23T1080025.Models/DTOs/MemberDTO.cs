using SLib23T1080025.Models.Entities;

namespace SLib23T1080025.Models.DTOs
{
    /// <summary>
    /// DTO đại diện cho thông tin thành viên đưa về giao diện, kế thừa thực thể Member
    /// và bổ sung tên loại thành viên.
    /// </summary>
    public class MemberDTO : Member
    {
        /// <summary>
        /// Tên loại thành viên (độc giả), ánh xạ từ cột TypeName của bảng MemberTypes qua LEFT JOIN.
        /// </summary>
        public string? MemberTypeName { get; set; }

        /// <summary>Số cuốn đang mượn chưa trả.</summary>
        public int ActiveLoanCount { get; set; }

        /// <summary>Số cuốn đang mượn đã quá hạn.</summary>
        public int OverdueLoanCount { get; set; }
    }
}
