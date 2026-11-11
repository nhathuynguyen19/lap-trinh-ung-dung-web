using System.ComponentModel.DataAnnotations;
namespace SLib23T1080025.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho bảng MemberTypes (Loại độc giả / Chính sách độc giả).
    /// </summary>
    public class MemberType
    {
        /// <summary>
        /// Khóa chính (PK, Identity): Định danh duy nhất cho loại độc giả.
        /// </summary>
        public int MemberTypeId { get; set; }

        /// <summary>
        /// Tên loại độc giả (Bắt buộc, duy nhất, tối đa 100 ký tự, ví dụ: 'Sinh viên', 'Giảng viên', 'Khách').
        /// </summary>
        [StringLength(100, ErrorMessage = "Tối đa 100 ký tự.")]
        [Required(ErrorMessage = "Không được để trống.")]
        public string TypeName { get; set; } = string.Empty;

        /// <summary>
        /// Số lượng sách tối đa được mượn cùng lúc (Mặc định: 3, phải >= 0).
        /// </summary>
        public int MaxActiveLoans { get; set; } = 3;

        /// <summary>
        /// Số ngày tối đa cho mỗi lần mượn (Mặc định: 14, phải > 0).
        /// </summary>
        public int LoanPeriodDays { get; set; } = 14;

        /// <summary>
        /// Số lần tối đa được phép gia hạn một lượt mượn (Mặc định: 0, phải >= 0).
        /// </summary>
        public int MaxRenewals { get; set; } = 0;

        /// <summary>
        /// Trạng thái hoạt động (Mặc định: true).
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
