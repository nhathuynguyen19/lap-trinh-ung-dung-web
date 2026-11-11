using System;

namespace SLib23T1080025.Models.Entities
{
    /// <summary>
    /// Thực thể đại diện cho bảng Members (Độc giả / Bạn đọc).
    /// </summary>
    public class Member
    {
        /// <summary>
        /// Khóa chính (PK, Identity): Định danh duy nhất cho độc giả.
        /// </summary>
        public int MemberId { get; set; }

        /// <summary>
        /// Mã thẻ độc giả (Bắt buộc, duy nhất, tối đa 30 ký tự, ví dụ: 'DG00001').
        /// </summary>
        public string MemberCode { get; set; } = string.Empty;

        /// <summary>
        /// Khóa ngoại (FK): Tham chiếu đến MemberTypeId của bảng MemberTypes.
        /// </summary>
        public int MemberTypeId { get; set; }

        /// <summary>
        /// Họ và tên độc giả (Bắt buộc, tối đa 200 ký tự).
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Ngày tháng năm sinh của độc giả (Tùy chọn).
        /// </summary>
        public DateOnly? DateOfBirth { get; set; }

        /// <summary>
        /// Giới tính ('Male', 'Female', 'Other' hoặc null).
        /// </summary>
        public string? Gender { get; set; }

        /// <summary>
        /// Email liên hệ (Tùy chọn, tối đa 254 ký tự).
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Số điện thoại liên hệ (Tùy chọn, tối đa 20 ký tự).
        /// </summary>
        public string? Phone { get; set; }

        /// <summary>
        /// Địa chỉ cư trú / liên lạc (Tùy chọn, tối đa 300 ký tự).
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Cơ quan / Trường học / Đơn vị công tác (Tùy chọn, tối đa 200 ký tự).
        /// </summary>
        public string? Organization { get; set; }

        /// <summary>
        /// Ngày đăng ký thẻ độc giả.
        /// </summary>
        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Ngày hết hạn thẻ độc giả (Tùy chọn, nếu có phải >= RegisteredAt).
        /// </summary>
        public DateOnly? ExpiredAt { get; set; }

        /// <summary>
        /// Trạng thái thẻ độc giả ('Active', 'Suspended', 'Expired', 'Closed'). Mặc định: 'Active'.
        /// </summary>
        public string MemberStatus { get; set; } = "Active";

        /// <summary>
        /// Ghi chú về độc giả (Tùy chọn, tối đa 500 ký tự).
        /// </summary>
        public string? Notes { get; set; }
    }
}
